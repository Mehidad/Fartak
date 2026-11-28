using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Case;
using Fartak.Domain.Framework;
using Fartak.Domain.Sale.Events;

namespace Fartak.Domain.Sale
{
    // فروش تجمیعی (جدول sales) + فرزندش تخصیص‌ها (sale_allocations) — PHASE-2؛
    // فروش لات‌محور است، نه per پرونده: یک لات محصول از چند پرونده جمع می‌شود و
    // سهم هر پرونده با تخصیص (sale_allocations) ثبت می‌گردد؛ تسویهٔ هر پرونده (تجمع Settlement)
    // از روی سهم و هزینه‌های همان پرونده بسته می‌شود.
    //
    // یکتایی lot_code بین چند تجمع است → در Application با کنترل تکرار تضمین می‌شود
    // (الگوی batch_code). جمع تخصیص‌ها در برابر کل لات در لایه Application کنترل می‌شود.
    //
    // طبق قاعده timestamp/is_active: UpdatedAt نگه می‌شود (created_at دارد)؛
    // is_active نداریم → Activate/Deactivate ندارد؛ وضعیت lookup نداریم —
    // فروش پس از ثبت فقط اصلاح‌پذیر است تا پیش از بسته‌شدن تسویه‌ها (کنترل در Application).
    public sealed class Sale : AggregateRoot<SaleId>
    {
        public const int MaxLotCodeLength = 30;         // varchar(30) NOT NULL UNIQUE
        public const int MaxBuyerTitleLength = 150;     // varchar(150)
        public const int MaxGradeTitleLength = 60;      // varchar(60)
        public const int MaxNoteLength = 2000;          // note از نوع text
        public const int WeightScale = 2;               // numeric(12,2) در sale_allocations

        private readonly List<SaleAllocation> _allocations = new();

        public string LotCode { get; private set; }               // کد لات (یکتا)
        public string? BuyerTitle { get; private set; }           // خریدار محصول
        public DateTime SoldAt { get; private set; }              // تاریخ فروش (date)
        public long? PricePerKgRial { get; private set; }         // قیمت هر کیلوگرم (ریال) — >= 0
        public long? TotalRial { get; private set; }              // ناخالص فروش کل لات (ریال) — >= 0
        public string? GradeTitle { get; private set; }           // درجهٔ کیفی تجمیعی لات
        public string? Note { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public IReadOnlyCollection<SaleAllocation> Allocations => _allocations.AsReadOnly();

        private Sale() { } // برای EF Core

        private Sale(
            SaleId id,
            string lotCode,
            string? buyerTitle,
            DateTime soldAt,
            long? pricePerKgRial,
            long? totalRial,
            string? gradeTitle,
            string? note)
            : base(id)
        {
            LotCode = lotCode;
            BuyerTitle = buyerTitle;
            SoldAt = soldAt;
            PricePerKgRial = pricePerKgRial;
            TotalRial = totalRial;
            GradeTitle = gradeTitle;
            Note = note;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Sale> Create(
            SaleId id,
            string lotCode,
            DateTime soldAtUtc,
            string? buyerTitle = null,
            long? pricePerKgRial = null,
            long? totalRial = null,
            string? gradeTitle = null,
            string? note = null)
        {
            if (id is null)
                return Result.Failure<Sale>(SaleErrors.NullReference);

            if (string.IsNullOrWhiteSpace(lotCode))
                return Result.Failure<Sale>(SaleErrors.LotCodeNotSpecified);

            var trimmedLotCode = lotCode.Trim();
            if (trimmedLotCode.Length > MaxLotCodeLength)
                return Result.Failure<Sale>(SaleErrors.LotCodeTooLong(trimmedLotCode.Length));

            if (soldAtUtc.Date > DateTime.UtcNow.Date)
                return Result.Failure<Sale>(SaleErrors.SoldAtInFuture);

            if (pricePerKgRial is not null && pricePerKgRial.Value < 0)
                return Result.Failure<Sale>(SaleErrors.InvalidPrice);

            if (totalRial is not null && totalRial.Value < 0)
                return Result.Failure<Sale>(SaleErrors.InvalidTotal);

            var normalizedBuyerTitle = buyerTitle?.Trim();
            if (normalizedBuyerTitle is not null && normalizedBuyerTitle.Length > MaxBuyerTitleLength)
                return Result.Failure<Sale>(SaleErrors.BuyerTitleTooLong(normalizedBuyerTitle.Length));

            var normalizedGradeTitle = gradeTitle?.Trim();
            if (normalizedGradeTitle is not null && normalizedGradeTitle.Length > MaxGradeTitleLength)
                return Result.Failure<Sale>(SaleErrors.GradeTitleTooLong(normalizedGradeTitle.Length));

            var trimmedNote = note?.Trim();
            if (trimmedNote is not null && trimmedNote.Length > MaxNoteLength)
                return Result.Failure<Sale>(SaleErrors.NoteTooLong);

            var sale = new Sale(
                id, trimmedLotCode, normalizedBuyerTitle, soldAtUtc,
                pricePerKgRial, totalRial, normalizedGradeTitle, trimmedNote);

            sale.AddDomainEvent(new SaleCreatedEvent(
                id.Value,
                sale.LotCode,
                sale.BuyerTitle,
                sale.SoldAt,
                sale.PricePerKgRial,
                sale.TotalRial,
                sale.GradeTitle,
                sale.Note));

            return Result.Success(sale);
        }

        // تخصیص سهم وزنی/مبلغی پرونده از لات — هر پرونده در هر لات فقط یک‌بار
        public Result AddAllocation(
            SaleAllocationId saleAllocationId,
            CaseId caseId,
            decimal allocatedKg,
            long? allocatedRial = null,
            string? note = null)
        {
            if (saleAllocationId is null)
                return Result.Failure(SaleErrors.AllocationNullReference);

            if (caseId == CaseId.Empty)
                return Result.Failure(SaleErrors.AllocationCaseNotSpecified);

            if (allocatedKg <= 0)
                return Result.Failure(SaleErrors.InvalidAllocatedKg);

            if (allocatedRial is not null && allocatedRial.Value < 0)
                return Result.Failure(SaleErrors.InvalidAllocatedRial);

            if (_allocations.Any(a => a.CaseId == caseId))
                return Result.Failure(SaleErrors.AllocationCaseDuplicated(caseId.Value));

            var trimmedNote = note?.Trim();
            if (trimmedNote is not null && trimmedNote.Length > MaxNoteLength)
                return Result.Failure(SaleErrors.AllocationNoteTooLong);

            var allocation = SaleAllocation.Create(saleAllocationId, caseId, allocatedKg, allocatedRial, trimmedNote);
            _allocations.Add(allocation);

            AddDomainEvent(new SaleAllocationAddedEvent(
                Id.Value,
                allocation.Id.Value,
                allocation.CaseId.Value,
                allocation.AllocatedKg,
                allocation.AllocatedRial,
                allocation.Note));

            return Result.Success();
        }

        // حذف تخصیص — تا پیش از بسته‌شدن تسویهٔ همان پرونده (کنترل در Application)
        public Result RemoveAllocation(SaleAllocationId saleAllocationId)
        {
            var allocation = FindAllocation(saleAllocationId);
            if (allocation is null)
                return Result.Failure(SaleErrors.AllocationNotFound(saleAllocationId?.Value ?? 0));

            _allocations.Remove(allocation);

            AddDomainEvent(new SaleAllocationRemovedEvent(
                Id.Value,
                allocation.Id.Value,
                allocation.CaseId.Value));

            return Result.Success();
        }

        // اصلاح سهم وزنی تخصیص
        public Result UpdateAllocationKg(SaleAllocationId saleAllocationId, decimal newAllocatedKg)
        {
            var allocation = FindAllocation(saleAllocationId);
            if (allocation is null)
                return Result.Failure(SaleErrors.AllocationNotFound(saleAllocationId?.Value ?? 0));

            if (newAllocatedKg <= 0)
                return Result.Failure(SaleErrors.InvalidAllocatedKg);

            var oldAllocatedKg = allocation.AllocatedKg;
            allocation.SetKg(newAllocatedKg);

            AddDomainEvent(new SaleAllocationUpdatedEvent(
                Id.Value,
                allocation.Id.Value,
                allocation.CaseId.Value,
                oldAllocatedKg,
                allocation.AllocatedKg,
                allocation.AllocatedRial));

            return Result.Success();
        }

        // اصلاح سهم مبلغی تخصیص — با null قابل پاک‌سازی است
        public Result UpdateAllocationRial(SaleAllocationId saleAllocationId, long? newAllocatedRial)
        {
            var allocation = FindAllocation(saleAllocationId);
            if (allocation is null)
                return Result.Failure(SaleErrors.AllocationNotFound(saleAllocationId?.Value ?? 0));

            if (newAllocatedRial is not null && newAllocatedRial.Value < 0)
                return Result.Failure(SaleErrors.InvalidAllocatedRial);

            var oldAllocatedKg = allocation.AllocatedKg;
            var oldAllocatedRial = allocation.AllocatedRial;
            allocation.SetRial(newAllocatedRial);

            AddDomainEvent(new SaleAllocationUpdatedEvent(
                Id.Value,
                allocation.Id.Value,
                allocation.CaseId.Value,
                oldAllocatedKg,
                allocation.AllocatedKg,
                allocation.AllocatedRial));

            return Result.Success();
        }

        // به‌روزرسانی قیمت هر کیلوگرم — با null قابل پاک‌سازی است
        public Result UpdatePrice(long? newPricePerKgRial)
        {
            if (newPricePerKgRial is not null && newPricePerKgRial.Value < 0)
                return Result.Failure(SaleErrors.InvalidPrice);

            if (newPricePerKgRial == PricePerKgRial)
                return Result.Success();

            var oldPricePerKgRial = PricePerKgRial;
            PricePerKgRial = newPricePerKgRial;

            AddDomainEvent(new SalePricingUpdatedEvent(
                Id.Value,
                oldPricePerKgRial,
                newPricePerKgRial,
                TotalRial));

            return Result.Success();
        }

        // به‌روزرسانی ناخالص فروش کل لات — با null قابل پاک‌سازی است
        public Result UpdateTotal(long? newTotalRial)
        {
            if (newTotalRial is not null && newTotalRial.Value < 0)
                return Result.Failure(SaleErrors.InvalidTotal);

            if (newTotalRial == TotalRial)
                return Result.Success();

            var oldTotalRial = TotalRial;
            TotalRial = newTotalRial;

            AddDomainEvent(new SaleTotalUpdatedEvent(
                Id.Value,
                oldTotalRial,
                newTotalRial));

            return Result.Success();
        }

        // به‌روزرسانی خریدار لات — با null قابل پاک‌سازی است
        public Result SetBuyer(string? buyerTitle)
        {
            var normalizedBuyerTitle = buyerTitle?.Trim();
            if (normalizedBuyerTitle is not null && normalizedBuyerTitle.Length > MaxBuyerTitleLength)
                return Result.Failure(SaleErrors.BuyerTitleTooLong(normalizedBuyerTitle.Length));

            if (normalizedBuyerTitle == BuyerTitle)
                return Result.Success();

            var oldBuyerTitle = BuyerTitle;
            BuyerTitle = normalizedBuyerTitle;

            AddDomainEvent(new SaleBuyerSetEvent(
                Id.Value,
                oldBuyerTitle,
                normalizedBuyerTitle));

            return Result.Success();
        }

        // به‌روزرسانی درجهٔ کیفی تجمیعی لات — با null قابل پاک‌سازی است
        public Result SetGrade(string? gradeTitle)
        {
            var normalizedGradeTitle = gradeTitle?.Trim();
            if (normalizedGradeTitle is not null && normalizedGradeTitle.Length > MaxGradeTitleLength)
                return Result.Failure(SaleErrors.GradeTitleTooLong(normalizedGradeTitle.Length));

            if (normalizedGradeTitle == GradeTitle)
                return Result.Success();

            var oldGradeTitle = GradeTitle;
            GradeTitle = normalizedGradeTitle;

            AddDomainEvent(new SaleGradeSetEvent(
                Id.Value,
                oldGradeTitle,
                normalizedGradeTitle));

            return Result.Success();
        }

        public Result SetNote(string? note)
        {
            var trimmedNote = note?.Trim();
            if (trimmedNote is not null && trimmedNote.Length > MaxNoteLength)
                return Result.Failure(SaleErrors.NoteTooLong);

            var oldNote = Note;
            Note = trimmedNote;

            AddDomainEvent(new SaleNoteChangedEvent(
                Id.Value,
                oldNote,
                trimmedNote));

            return Result.Success();
        }

        private SaleAllocation? FindAllocation(SaleAllocationId? saleAllocationId)
            => saleAllocationId is null
                ? null
                : _allocations.FirstOrDefault(a => a.Id.Value == saleAllocationId.Value);
    }
}
