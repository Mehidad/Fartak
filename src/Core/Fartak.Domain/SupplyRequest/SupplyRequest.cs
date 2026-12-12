using System;
using System.Collections.Generic;
using System.Linq;
using Fartak.Domain.Catalog;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.Region;
using Fartak.Domain.SupplyRequest.Events;
using Fartak.Domain.User;

namespace Fartak.Domain.SupplyRequest
{
    // درخواست نهادهٔ کشاورز (جدول supply_requests) + ردیف‌های نیاز (supply_request_needs)
    // سندِ «فرم درخواست نهاده — سطح ۱» مطابق فیگما:
    //   بخش ۱ اطلاعات کشاورز (اسنپ‌شات نمایشی)، بخش ۲ مشخصات زمین و کشت،
    //   بخش ۳ وضعیت منابع زمین، بخش ۴ نیازهای چندانتخابی + توضیحات تکمیلی.
    //
    // چرخهٔ حیات با lookup مدیریت می‌شود (domain=supply_request_status) — الگوی ProcurementBatch؛
    // کد وضعیت در Application از جدول lookups حل می‌شود و تجمع فقط LookupId نگه می‌دارد.
    // تا Submit شدن (SubmittedAt تهی) همه‌چیز قابل ویرایش است؛ پس از ثبت فقط لغو ممکن است.
    public sealed class SupplyRequest : AggregateRoot<SupplyRequestId>
    {
        public const int MaxFullNameLength = 150;
        public const int MaxNationalIdLength = 10;
        public const int MaxMobileLength = 15;
        public const int MaxTrackingCodeLength = 30;
        public const int MaxLandAddressLength = 500;
        public const int MaxExtraNoteLength = 1000;
        public const int MaxNeeds = 8;

        private readonly List<SupplyRequestNeed> _needs = new();

        public UserId FarmerId { get; private set; }               // کشاورز درخواست‌کننده
        public string TrackingCode { get; private set; }           // کد رهگیری نمایشی (یکتا)
        public LookupId StatusId { get; private set; }             // lookup: supply_request_status
        public string? FarmerFullName { get; private set; }        // اسنپ‌شات بخش ۱ (نمایشی)
        public string? NationalId { get; private set; }
        public string? Mobile { get; private set; }
        public RegionId? RegionId { get; private set; }            // استان / شهرستان
        public decimal? TotalAreaHectares { get; private set; }    // مساحت کل زمین (هکتار)
        public decimal? WheatAreaHectares { get; private set; }    // سطح زیر کشت گندم (هکتار)
        public LookupId? LandOwnershipId { get; private set; }     // مالکیت زمین
        public VarietyId? VarietyId { get; private set; }          // رقم گندم (اختیاری)
        public string? LandAddress { get; private set; }           // نشانی دقیق زمین
        public LookupId? SoilTestStatusId { get; private set; }    // وضعیت آزمون خاک
        public LookupId? WaterSourceId { get; private set; }       // منبع آب
        public LookupId? WaterAccessId { get; private set; }       // کیفیت دسترسی به آب
        public LookupId? IrrigationTypeId { get; private set; }    // روش آبیاری
        public string? ExtraNote { get; private set; }             // توضیحات تکمیلی
        public DateTime? SubmittedAt { get; private set; }         // زمان ثبت نهایی
        public DateTime? CanceledAt { get; private set; }          // زمان لغو
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public IReadOnlyCollection<SupplyRequestNeed> Needs => _needs.AsReadOnly();

        private SupplyRequest() { } // برای EF Core

        private SupplyRequest(SupplyRequestId id, UserId farmerId, string trackingCode, LookupId statusId)
            : base(id)
        {
            FarmerId = farmerId;
            TrackingCode = trackingCode;
            StatusId = statusId;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = CreatedAt;
        }

        // ساخت درخواست به‌صورت «پیش‌نویس»؛ ثبت نهایی با Submit انجام می‌شود
        public static Result<SupplyRequest> Create(
            SupplyRequestId id,
            UserId farmerId,
            string trackingCode,
            LookupId draftStatusId,
            string? farmerFullName,
            string? nationalId,
            string? mobile,
            RegionId? regionId,
            decimal? totalAreaHectares,
            decimal? wheatAreaHectares,
            LookupId? landOwnershipId,
            VarietyId? varietyId,
            string? landAddress,
            LookupId? soilTestStatusId,
            LookupId? waterSourceId,
            LookupId? waterAccessId,
            LookupId? irrigationTypeId,
            string? extraNote,
            IEnumerable<(SupplyRequestNeedId Id, LookupId NeedTypeId)>? needs)
        {
            if (id is null || id.Value <= 0 || farmerId is null || farmerId.Value <= 0)
                return Result.Failure<SupplyRequest>(Error.NullValue);

            if (string.IsNullOrWhiteSpace(trackingCode))
                return Result.Failure<SupplyRequest>(SupplyRequestErrors.NullTrackingCode());

            if (draftStatusId is null || draftStatusId.Value <= 0)
                return Result.Failure<SupplyRequest>(SupplyRequestErrors.NullStatus());

            var request = new SupplyRequest(id, farmerId, trackingCode.Trim(), draftStatusId);

            var applyResult = request.ApplyForm(
                farmerFullName, nationalId, mobile, regionId,
                totalAreaHectares, wheatAreaHectares, landOwnershipId, varietyId, landAddress,
                soilTestStatusId, waterSourceId, waterAccessId, irrigationTypeId, extraNote);
            if (applyResult.IsFailure)
                return Result.Failure<SupplyRequest>(applyResult.Error);

            var needsResult = request.ReplaceNeeds(needs?.ToList());
            if (needsResult.IsFailure)
                return Result.Failure<SupplyRequest>(needsResult.Error);

            return Result.Success(request);
        }

        // ویرایش پیش‌نویس — تا قبل از ثبت نهایی آزاد است (ذخیرهٔ خودکار فرم هم از همین مسیر می‌رود)
        public Result UpdateDraft(
            string? farmerFullName,
            string? nationalId,
            string? mobile,
            RegionId? regionId,
            decimal? totalAreaHectares,
            decimal? wheatAreaHectares,
            LookupId? landOwnershipId,
            VarietyId? varietyId,
            string? landAddress,
            LookupId? soilTestStatusId,
            LookupId? waterSourceId,
            LookupId? waterAccessId,
            LookupId? irrigationTypeId,
            string? extraNote,
            IReadOnlyList<(SupplyRequestNeedId Id, LookupId NeedTypeId)>? needs)
        {
            if (SubmittedAt is not null)
                return Result.Failure(SupplyRequestErrors.AlreadySubmitted(Id.Value));

            var applyResult = ApplyForm(
                farmerFullName, nationalId, mobile, regionId,
                totalAreaHectares, wheatAreaHectares, landOwnershipId, varietyId, landAddress,
                soilTestStatusId, waterSourceId, waterAccessId, irrigationTypeId, extraNote);
            if (applyResult.IsFailure)
                return Result.Failure(applyResult.Error);

            var needsResult = ReplaceNeeds(needs);
            if (needsResult.IsFailure)
                return Result.Failure(needsResult.Error);

            return Result.Success();
        }

        // ثبت نهایی — «ثبت درخواست و ادامه»: فرم باید کامل باشد
        public Result Submit(LookupId submittedStatusId)
        {
            if (submittedStatusId is null || submittedStatusId.Value <= 0)
                return Result.Failure(SupplyRequestErrors.NullStatus());

            if (SubmittedAt is not null)
                return Result.Failure(SupplyRequestErrors.AlreadySubmitted(Id.Value));

            if (CanceledAt is not null)
                return Result.Failure(SupplyRequestErrors.AlreadyCanceled(Id.Value));

            if (!TotalAreaHectares.HasValue || TotalAreaHectares.Value <= 0 ||
                !WheatAreaHectares.HasValue || WheatAreaHectares.Value <= 0)
                return Result.Failure(SupplyRequestErrors.IncompleteForm(
                    "مساحت کل زمین و سطح زیر کشت گندم باید بزرگ‌تر از صفر باشند."));

            if (WheatAreaHectares.Value > TotalAreaHectares.Value)
                return Result.Failure(SupplyRequestErrors.WheatAreaGreaterThanTotal());

            if (_needs.Count == 0)
                return Result.Failure(SupplyRequestErrors.EmptyNeeds(Id.Value));

            if (string.IsNullOrWhiteSpace(LandAddress))
                return Result.Failure(SupplyRequestErrors.IncompleteForm("نشانی دقیق زمین را وارد کنید."));

            if (LandOwnershipId is null || SoilTestStatusId is null ||
                WaterSourceId is null || WaterAccessId is null || IrrigationTypeId is null)
                return Result.Failure(SupplyRequestErrors.IncompleteForm(
                    "مالکیت زمین و وضعیت منابع (آزمون خاک، منبع آب، کیفیت دسترسی، روش آبیاری) را کامل انتخاب کنید."));

            StatusId = submittedStatusId;
            SubmittedAt = DateTime.UtcNow;
            UpdatedAt = SubmittedAt.Value;

            AddDomainEvent(new SupplyRequestSubmittedEvent(
                Id.Value, FarmerId.Value, TrackingCode, SubmittedAt.Value));

            return Result.Success();
        }

        // لغو درخواست
        public Result Cancel(LookupId canceledStatusId)
        {
            if (canceledStatusId is null || canceledStatusId.Value <= 0)
                return Result.Failure(SupplyRequestErrors.NullStatus());

            if (CanceledAt is not null)
                return Result.Failure(SupplyRequestErrors.AlreadyCanceled(Id.Value));

            StatusId = canceledStatusId;
            CanceledAt = DateTime.UtcNow;
            UpdatedAt = CanceledAt.Value;

            return Result.Success();
        }

        // اعمال فیلدهای فرم — بین Create و UpdateDraft مشترک است
        private Result ApplyForm(
            string? farmerFullName,
            string? nationalId,
            string? mobile,
            RegionId? regionId,
            decimal? totalAreaHectares,
            decimal? wheatAreaHectares,
            LookupId? landOwnershipId,
            VarietyId? varietyId,
            string? landAddress,
            LookupId? soilTestStatusId,
            LookupId? waterSourceId,
            LookupId? waterAccessId,
            LookupId? irrigationTypeId,
            string? extraNote)
        {
            if ((totalAreaHectares.HasValue && totalAreaHectares.Value < 0) ||
                (wheatAreaHectares.HasValue && wheatAreaHectares.Value < 0))
                return Result.Failure(SupplyRequestErrors.InvalidArea());

            if (totalAreaHectares.HasValue && wheatAreaHectares.HasValue &&
                wheatAreaHectares.Value > totalAreaHectares.Value)
                return Result.Failure(SupplyRequestErrors.WheatAreaGreaterThanTotal());

            FarmerFullName = Normalize(farmerFullName);
            NationalId = Normalize(nationalId);
            Mobile = Normalize(mobile);
            RegionId = regionId;
            TotalAreaHectares = totalAreaHectares;
            WheatAreaHectares = wheatAreaHectares;
            LandOwnershipId = landOwnershipId;
            VarietyId = varietyId;
            LandAddress = Normalize(landAddress);
            SoilTestStatusId = soilTestStatusId;
            WaterSourceId = waterSourceId;
            WaterAccessId = waterAccessId;
            IrrigationTypeId = irrigationTypeId;
            ExtraNote = Normalize(extraNote);
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }

        private Result ReplaceNeeds(IReadOnlyList<(SupplyRequestNeedId Id, LookupId NeedTypeId)>? needs)
        {
            var rows = needs ?? new List<(SupplyRequestNeedId Id, LookupId NeedTypeId)>();

            if (rows.Count > MaxNeeds)
                return Result.Failure(SupplyRequestErrors.TooManyNeeds(MaxNeeds));

            var seen = new HashSet<long>();
            foreach (var row in rows)
            {
                if (row.Id is null || row.Id.Value <= 0 || row.NeedTypeId is null || row.NeedTypeId.Value <= 0)
                    return Result.Failure(SupplyRequestErrors.InvalidNeed(row.NeedTypeId?.Value ?? 0));

                if (!seen.Add(row.NeedTypeId.Value))
                    return Result.Failure(SupplyRequestErrors.DuplicateNeed(row.NeedTypeId.Value));
            }

            _needs.Clear();
            foreach (var row in rows)
                _needs.Add(SupplyRequestNeed.Create(row.Id, row.NeedTypeId));

            return Result.Success();
        }

        private static string? Normalize(string? value)
        {
            var trimmed = value?.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }
    }
}
