using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Case;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.Settlement.Events;
using Fartak.Domain.User;

namespace Fartak.Domain.Settlement
{
    // تسویه (جدول settlements) — PHASE-2؛ بستن حساب هر پرونده با فرمول اسکیما:
    // خالص پرداختی به کشاورز = ناخالص فروش − هزینه‌ها − کارمزد.
    // FarmerShareRial invariant خودِ تجمع است و پس از هر تغییر ورودی‌ها بازمحاسبه می‌شود
    // — همان الگوی total_estimated_cost_rial در PlanVersion؛ تریگر DB فقط پشتیبان است.
    // اگر هزینه‌ها از فروش بیشتر شود، خالص منفی می‌شود (طلب کشاورز از پلتفرم) —
    // اسکیما CHECK منفی‌نبودن ندارد؛ سیاست پذیرش/عدم پذیرش در لایه Application تصمیم‌گیری می‌شود.
    //
    // یکتایی case_id (UNIQUE در اسکیما — یک تسویه برای هر پرونده) بین چند تجمع است
    // → در Application با کنترل تکرار تضمین می‌شود.
    //
    // گارد دامنه‌ای: پس از ثبت زمان پرداخت (SettledAt)، اصلاح ارقام یا ثبت مجدد پرداخت
    // ممکن نیست (AlreadySettled) — تاریخ‌ها متعلق به دامنه‌اند و به seed lookup وابسته نیستند.
    // چرخهٔ حیات با lookup مدیریت می‌شود (domain=settlement_status) — الگوی Payment.
    //
    // طبق قاعده timestamp/is_active: UpdatedAt نگه می‌شود (created_at دارد)؛
    // is_active نداریم → Activate/Deactivate ندارد.
    public sealed class Settlement : AggregateRoot<SettlementId>
    {
        public CaseId CaseId { get; private set; }                   // پروندهٔ تسویه‌شونده (UNIQUE — یک تسویه برای هر پرونده)
        public long GrossSaleRial { get; private set; }              // جمع ناخالص فروش سهم پرونده (ریال) — >= 0
        public long TotalCostsRial { get; private set; }             // جمع هزینه‌ها شامل اقلام تحویلی معوق (ریال) — >= 0
        public long CommissionRial { get; private set; }             // کارمزد فرتاک (ریال) — >= 0
        public long FarmerShareRial { get; private set; }            // خالص پرداختی = ناخالص − هزینه‌ها − کارمزد (بازمحاسبهٔ دامنه)
        public LookupId SettlementTypeId { get; private set; }       // lookup: settlement_type
        public LookupId StatusId { get; private set; }               // lookup: settlement_status
        public DateTime? SettledAt { get; private set; }             // زمان پرداخت به کشاورز
        public UserId? CreatedBy { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Settlement() { } // برای EF Core

        private Settlement(
            SettlementId id,
            CaseId caseId,
            long grossSaleRial,
            long totalCostsRial,
            long commissionRial,
            LookupId settlementTypeId,
            LookupId statusId,
            UserId? createdBy)
            : base(id)
        {
            CaseId = caseId;
            GrossSaleRial = grossSaleRial;
            TotalCostsRial = totalCostsRial;
            CommissionRial = commissionRial;
            FarmerShareRial = ComputeFarmerShare(grossSaleRial, totalCostsRial, commissionRial);
            SettlementTypeId = settlementTypeId;
            StatusId = statusId;
            CreatedBy = createdBy;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Settlement> Create(
            SettlementId id,
            CaseId caseId,
            long grossSaleRial,
            long totalCostsRial,
            long commissionRial,
            LookupId settlementTypeId,
            LookupId statusId,
            UserId? createdBy = null)
        {
            if (id is null)
                return Result.Failure<Settlement>(SettlementErrors.NullReference);

            if (caseId == CaseId.Empty)
                return Result.Failure<Settlement>(SettlementErrors.CaseNotSpecified);

            if (grossSaleRial < 0)
                return Result.Failure<Settlement>(SettlementErrors.InvalidGrossSale);

            if (totalCostsRial < 0)
                return Result.Failure<Settlement>(SettlementErrors.InvalidTotalCosts);

            if (commissionRial < 0)
                return Result.Failure<Settlement>(SettlementErrors.InvalidCommission);

            if (settlementTypeId == LookupId.Empty)
                return Result.Failure<Settlement>(SettlementErrors.SettlementTypeNotSpecified);

            if (statusId == LookupId.Empty)
                return Result.Failure<Settlement>(SettlementErrors.StatusNotSpecified);

            var settlement = new Settlement(
                id, caseId, grossSaleRial, totalCostsRial, commissionRial,
                settlementTypeId, statusId, createdBy);

            settlement.AddDomainEvent(new SettlementCreatedEvent(
                id.Value,
                caseId.Value,
                grossSaleRial,
                totalCostsRial,
                commissionRial,
                settlement.FarmerShareRial,
                settlementTypeId.Value,
                statusId.Value,
                createdBy?.Value));

            return Result.Success(settlement);
        }

        // بازمحاسبهٔ ارقام تسویه از روی جمع فروش/هزینه/کارمزد جدید —
        // خالص کشاورز بلافاصله در دامنه بازمحاسبه می‌شود؛ پس از پرداخت ممکن نیست
        public Result Recalculate(long newGrossSaleRial, long newTotalCostsRial, long newCommissionRial)
        {
            if (SettledAt is not null)
                return Result.Failure(SettlementErrors.AlreadySettled);

            if (newGrossSaleRial < 0)
                return Result.Failure(SettlementErrors.InvalidGrossSale);

            if (newTotalCostsRial < 0)
                return Result.Failure(SettlementErrors.InvalidTotalCosts);

            if (newCommissionRial < 0)
                return Result.Failure(SettlementErrors.InvalidCommission);

            if (newGrossSaleRial == GrossSaleRial
                && newTotalCostsRial == TotalCostsRial
                && newCommissionRial == CommissionRial)
                return Result.Success();

            var oldGrossSaleRial = GrossSaleRial;
            var oldTotalCostsRial = TotalCostsRial;
            var oldCommissionRial = CommissionRial;
            var oldFarmerShareRial = FarmerShareRial;

            GrossSaleRial = newGrossSaleRial;
            TotalCostsRial = newTotalCostsRial;
            CommissionRial = newCommissionRial;
            FarmerShareRial = ComputeFarmerShare(newGrossSaleRial, newTotalCostsRial, newCommissionRial);

            AddDomainEvent(new SettlementRecalculatedEvent(
                Id.Value,
                CaseId.Value,
                oldGrossSaleRial,
                oldTotalCostsRial,
                oldCommissionRial,
                oldFarmerShareRial,
                GrossSaleRial,
                TotalCostsRial,
                CommissionRial,
                FarmerShareRial));

            return Result.Success();
        }

        // گذار وضعیت تسویه — اعتبارسنجی ماشین وضعیت با کد lookup در لایه Application؛
        // پس از پرداخت گذار وضعیت فقط از مسیر ثبت‌شدهٔ رسمی ممکن است
        public Result ChangeStatus(LookupId newStatusId)
        {
            if (newStatusId == LookupId.Empty)
                return Result.Failure(SettlementErrors.StatusNotSpecified);

            if (newStatusId == StatusId)
                return Result.Failure(SettlementErrors.SameStatus);

            var oldStatusId = StatusId;
            StatusId = newStatusId;

            AddDomainEvent(new SettlementStatusChangedEvent(
                Id.Value,
                CaseId.Value,
                oldStatusId.Value,
                newStatusId.Value));

            return Result.Success();
        }

        // ثبت پرداخت نهایی به کشاورز — یک‌بار برای همیشه؛ دوباره‌کاری یا اصلاح ممکن نیست
        public Result MarkSettled(DateTime settledAtUtc)
        {
            if (SettledAt is not null)
                return Result.Failure(SettlementErrors.AlreadySettled);

            if (settledAtUtc > DateTime.UtcNow)
                return Result.Failure(SettlementErrors.SettledAtInFuture);

            SettledAt = settledAtUtc;

            AddDomainEvent(new SettlementMarkedSettledEvent(
                Id.Value,
                CaseId.Value,
                FarmerShareRial,
                settledAtUtc));

            return Result.Success();
        }

        // فرمول اسکیما: خالص پرداختی به کشاورز = ناخالص فروش − هزینه‌ها − کارمزد
        private static long ComputeFarmerShare(long grossSaleRial, long totalCostsRial, long commissionRial)
            => grossSaleRial - totalCostsRial - commissionRial;
    }
}
