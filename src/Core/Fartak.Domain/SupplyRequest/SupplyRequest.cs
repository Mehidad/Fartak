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
    // + تخصص‌های موردنیاز (supply_request_specializations)
    // سندِ «فرم درخواست نهاده — سطح ۱» مطابق فیگما:
    //   بخش ۱ اطلاعات کشاورز (اسنپ‌شات نمایشی)، بخش ۲ مشخصات زمین و کشت،
    //   بخش ۳ وضعیت منابع زمین، بخش ۴ نیازهای چندانتخابی + توضیحات تکمیلی.
    //
    // چرخهٔ حیات با lookup مدیریت می‌شود (domain=supply_request_status) — الگوی ProcurementBatch؛
    // کد وضعیت در Application از جدول lookups حل می‌شود و تجمع فقط LookupId نگه می‌دارد.
    // تا Submit شدن (SubmittedAt تهی) همه‌چیز قابل ویرایش است؛ پس از ثبت فقط لغو و تخصیص کارشناس ممکن است.
    //
    // تخصیص کارشناس: پس از Submit، لایهٔ Application بهترین کارشناس را مچ می‌کند (تخصص > امتیاز > فاصله)
    // و با AssignExpert ثبت می‌کند؛ ادمین هم می‌تواند دستی تخصیص دهد یا کارشناس را عوض کند.
    // لوکیشن مزرعه (Latitude/Longitude) برای فاکتور «فاصلهٔ کارشناس تا مزرعه» است و اختیاری است.
    public sealed class SupplyRequest : AggregateRoot<SupplyRequestId>
    {

        public const int MaxTrackingCodeLength = 30;
        public const int MaxLandAddressLength = 500;
        public const int MaxExtraNoteLength = 1000;
        public const int MaxNeeds = 8;
        public const int MaxSpecializations = 5;
        public const int MaxAssignmentNoteLength = 500;
        public const int MaxFarmTitleLength = 120;

        private readonly List<SupplyRequestNeed> _needs = new();
        private readonly List<SupplyRequestSpecialization> _specializations = new();
        private readonly List<SupplyRequestVisit> _visits = new();

        public UserId FarmerId { get; private set; }               // کشاورز درخواست‌کننده
        public string TrackingCode { get; private set; }           // کد رهگیری نمایشی (یکتا)
        public LookupId StatusId { get; private set; }             // lookup: supply_request_status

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

        // نام/مستعار مزرعه و تاریخ کاشت — اختیاری؛ پنل کارشناس در جزئیات پرونده نشان می‌دهد
        public string? FarmTitle { get; private set; }
        public DateTime? PlantedAt { get; private set; }

        // لوکیشن مزرعه (بخش ۲ فرم — اختیاری) — مبنای محاسبهٔ فاصلهٔ کارشناس تا مزرعه
        public decimal? Latitude { get; private set; }
        public decimal? Longitude { get; private set; }

        // تخصیص کارشناس (پس از Submit) — AssignmentScore امتیاز مچ هنگام تخصیص است
        // (شفافیت برای ادمین: چرا این کارشناس انتخاب شد)؛ تخصیص مجدد مقادیر را بازنویسی می‌کند.
        public UserId? AssignedExpertId { get; private set; }
        public DateTime? AssignedAt { get; private set; }
        public LookupId? AssignmentSourceId { get; private set; }  // lookup: assignment_source (auto/manual)
        public decimal? AssignmentScore { get; private set; }      // امتیاز کل مچ (۰..۱۰۰) یا تهی برای تخصیص دستی
        public string? AssignmentNote { get; private set; }

        public DateTime? SubmittedAt { get; private set; }         // زمان ثبت نهایی
        public DateTime? CanceledAt { get; private set; }          // زمان لغو
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // زمان بازدید برنامه‌ریزی‌شدهٔ فعلی — با ثبت گزارش بازدید یا تغییر زمان (PATCH) ست می‌شود
        public DateTime? NextVisitAtUtc { get; private set; }

        public IReadOnlyCollection<SupplyRequestNeed> Needs => _needs.AsReadOnly();
        public IReadOnlyCollection<SupplyRequestSpecialization> Specializations => _specializations.AsReadOnly();
        public IReadOnlyCollection<SupplyRequestVisit> Visits => _visits.AsReadOnly();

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
        // بخش ۱ فرم (اطلاعات هویتی کشاورز) اینجا ذخیره نمی‌شود — منبع حقیقتش پروفایل کشاورز است
        public static Result<SupplyRequest> Create(
            SupplyRequestId id,
            UserId farmerId,
            string trackingCode,
            LookupId draftStatusId,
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
            IEnumerable<(SupplyRequestNeedId Id, LookupId NeedTypeId)>? needs,
            decimal? latitude = null,
            decimal? longitude = null,
            IEnumerable<LookupId>? specializations = null,
            string? farmTitle = null,
            DateTime? plantedAtUtc = null)
        {
            if (id is null || id.Value <= 0 || farmerId is null || farmerId.Value <= 0)
                return Result.Failure<SupplyRequest>(Error.NullValue);

            if (string.IsNullOrWhiteSpace(trackingCode))
                return Result.Failure<SupplyRequest>(SupplyRequestErrors.NullTrackingCode());

            if (draftStatusId is null || draftStatusId.Value <= 0)
                return Result.Failure<SupplyRequest>(SupplyRequestErrors.NullStatus());

            var request = new SupplyRequest(id, farmerId, trackingCode.Trim(), draftStatusId);

            var applyResult = request.ApplyForm(
                totalAreaHectares, wheatAreaHectares, landOwnershipId, varietyId, landAddress,
                soilTestStatusId, waterSourceId, waterAccessId, irrigationTypeId, extraNote,
                latitude, longitude, farmTitle, plantedAtUtc);
            if (applyResult.IsFailure)
                return Result.Failure<SupplyRequest>(applyResult.Error);

            var needsResult = request.ReplaceNeeds(needs?.ToList());
            if (needsResult.IsFailure)
                return Result.Failure<SupplyRequest>(needsResult.Error);

            var specializationsResult = request.ReplaceSpecializations(specializations?.ToList());
            if (specializationsResult.IsFailure)
                return Result.Failure<SupplyRequest>(specializationsResult.Error);

            return Result.Success(request);
        }

        // ویرایش پیش‌نویس — تا قبل از ثبت نهایی آزاد است (ذخیرهٔ خودکار فرم هم از همین مسیر می‌رود)
        public Result UpdateDraft(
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
            IReadOnlyList<(SupplyRequestNeedId Id, LookupId NeedTypeId)>? needs,
            decimal? latitude = null,
            decimal? longitude = null,
            IReadOnlyList<LookupId>? specializations = null,
            string? farmTitle = null,
            DateTime? plantedAtUtc = null)
        {
            if (SubmittedAt is not null)
                return Result.Failure(SupplyRequestErrors.AlreadySubmitted(Id.Value));

            var applyResult = ApplyForm(
                totalAreaHectares, wheatAreaHectares, landOwnershipId, varietyId, landAddress,
                soilTestStatusId, waterSourceId, waterAccessId, irrigationTypeId, extraNote,
                latitude, longitude, farmTitle, plantedAtUtc);
            if (applyResult.IsFailure)
                return Result.Failure(applyResult.Error);

            var needsResult = ReplaceNeeds(needs);
            if (needsResult.IsFailure)
                return Result.Failure(needsResult.Error);

            var specializationsResult = ReplaceSpecializations(specializations);
            if (specializationsResult.IsFailure)
                return Result.Failure(specializationsResult.Error);

            return Result.Success();
        }

        // ثبت نهایی — «ثبت درخواست و ادامه»: فرم باید کامل باشد؛ پس از این، مچ‌کردن کارشناس انجام می‌شود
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

            // تخصص موردنیاز — شرط مچ‌کردن کارشناس؛ کشاورز باید حداقل یک تخصص کلی انتخاب کند
            if (_specializations.Count == 0)
                return Result.Failure(SupplyRequestErrors.EmptySpecializations(Id.Value));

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

        // تخصیص کارشناس — خودکار (مچ سیستم) یا دستی (ادمین)؛ تخصیص مجدد با کارشناس دیگر هم مجاز است
        // تا وقتی درخواست لغو نشده باشد. امتیاز مچ و یادداشت برای شفافیت ادمین نگه داشته می‌شوند.
        public Result AssignExpert(
            UserId expertId,
            LookupId assignedStatusId,
            LookupId? assignmentSourceId,
            decimal? matchScore,
            string? note)
        {
            if (expertId is null || expertId.Value <= 0)
                return Result.Failure(SupplyRequestErrors.InvalidExpert());

            if (assignedStatusId is null || assignedStatusId.Value <= 0)
                return Result.Failure(SupplyRequestErrors.NullStatus());

            if (CanceledAt is not null)
                return Result.Failure(SupplyRequestErrors.AlreadyCanceled(Id.Value));

            if (SubmittedAt is null)
                return Result.Failure(SupplyRequestErrors.NotSubmittedYet(Id.Value));

            AssignedExpertId = expertId;
            AssignedAt = DateTime.UtcNow;
            AssignmentSourceId = assignmentSourceId;
            AssignmentScore = matchScore;
            AssignmentNote = Normalize(note);
            StatusId = assignedStatusId;
            UpdatedAt = AssignedAt.Value;

            return Result.Success();
        }

        // ثبت گزارش بازدید مزرعه توسط کارشناس — گزارش + «زمان بازدید بعدی» را یک‌جا ثبت می‌کند:
        //   ۱) ردیف بازدید تازه با چک‌لیست‌ها به تجمع اضافه می‌شود
        //   ۲) NextVisitAtUtc پرونده = زمان بازدید انتخابی
        //   ۳) وضعیت پرونده به کد «reporting» (تکمیل گزارش) می‌رود
        // گذار وضعیت در Application حل می‌شود (LookupId reportingStatusId اینجا فقط ست می‌شود).
        public Result<SupplyRequestVisit> RecordVisitReport(
            SupplyRequestVisitId visitId,
            LookupId reportingStatusId,
            DateTime scheduledAtUtc,
            string visitKind,
            string? growthStageCode,
            string? growthStageTitle,
            string? statusNotes,
            string? visitNeedKeysJson,
            string? reviewNotes,
            string? checklistNotes,
            IReadOnlyList<(SupplyRequestVisitChecklistItemId Id, string Key, bool Checked, string? ConditionCode)>? checklistItems)
        {
            if (reportingStatusId is null || reportingStatusId.Value <= 0)
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.NullStatus());

            if (CanceledAt is not null)
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.AlreadyCanceled(Id.Value));

            if (SubmittedAt is null)
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.NotSubmittedYet(Id.Value));

            if (AssignedExpertId is null)
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.InvalidExpert());

            if (_visits.Any(v => v.Id.Value == visitId.Value))
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.VisitAlreadyExists(visitId.Value));

            var visitResult = SupplyRequestVisit.Create(
                visitId,
                AssignedExpertId,
                scheduledAtUtc,
                visitKind,
                growthStageCode,
                growthStageTitle,
                statusNotes,
                visitNeedKeysJson,
                reviewNotes,
                checklistNotes,
                checklistItems);
            if (visitResult.IsFailure)
                return Result.Failure<SupplyRequestVisit>(visitResult.Error);

            var visit = visitResult.Value;
            _visits.Add(visit);

            NextVisitAtUtc = visit.ScheduledAtUtc;
            StatusId = reportingStatusId;
            UpdatedAt = DateTime.UtcNow;

            return Result.Success(visit);
        }

        // تغییر/ثبت زمان بازدید پیش‌رو (PATCH visit-schedule یا انتخاب زمان در پنل کارشناس):
        // فقط زمان جابه‌جا می‌شود؛ اگر وضعیت فعلی «assigned» باشد، Application وضعیت تازهٔ
        // «visit_scheduled» را می‌فرستد تا گام‌های پنل درست نمایش داده شود.
        public Result RescheduleVisit(DateTime newScheduledAtUtc, LookupId? newStatusId)
        {
            if (CanceledAt is not null)
                return Result.Failure(SupplyRequestErrors.AlreadyCanceled(Id.Value));

            if (SubmittedAt is null)
                return Result.Failure(SupplyRequestErrors.NotSubmittedYet(Id.Value));

            var now = DateTime.UtcNow;
            if (newScheduledAtUtc < now.AddMinutes(-SupplyRequestVisit.PastToleranceMinutes))
                return Result.Failure(SupplyRequestErrors.VisitScheduledInPast(newScheduledAtUtc));

            // آخرین گزارش ثبت‌شده اگر وجود داشته باشد، زمان آن هم هم‌گام می‌شود
            var latestVisit = _visits.OrderByDescending(v => v.CreatedAt).FirstOrDefault();
            if (latestVisit is not null)
            {
                var visitReschedule = latestVisit.Reschedule(newScheduledAtUtc);
                if (visitReschedule.IsFailure)
                    return visitReschedule;
            }

            NextVisitAtUtc = newScheduledAtUtc;
            if (newStatusId is not null && newStatusId.Value > 0)
                StatusId = newStatusId;

            UpdatedAt = now;
            return Result.Success();
        }

        // اعمال فیلدهای فرم — بین Create و UpdateDraft مشترک است
        private Result ApplyForm(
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
            decimal? latitude = null,
            decimal? longitude = null,
            string? farmTitle = null,
            DateTime? plantedAtUtc = null)
        {
            if ((totalAreaHectares.HasValue && totalAreaHectares.Value < 0) ||
                (wheatAreaHectares.HasValue && wheatAreaHectares.Value < 0))
                return Result.Failure(SupplyRequestErrors.InvalidArea());

            if (totalAreaHectares.HasValue && wheatAreaHectares.HasValue &&
                wheatAreaHectares.Value > totalAreaHectares.Value)
                return Result.Failure(SupplyRequestErrors.WheatAreaGreaterThanTotal());

            // لوکیشن مزرعه — اختیاری؛ اما اگر ثبت شود هر دو مختصه لازم است
            if (latitude.HasValue != longitude.HasValue)
                return Result.Failure(SupplyRequestErrors.IncompleteLocation());

            if (latitude.HasValue && (latitude.Value < -90m || latitude.Value > 90m))
                return Result.Failure(SupplyRequestErrors.InvalidLatitude(latitude.Value));

            if (longitude.HasValue && (longitude.Value < -180m || longitude.Value > 180m))
                return Result.Failure(SupplyRequestErrors.InvalidLongitude(longitude.Value));

            var normalizedFarmTitle = Normalize(farmTitle);
            if (normalizedFarmTitle is not null && normalizedFarmTitle.Length > MaxFarmTitleLength)
                return Result.Failure(SupplyRequestErrors.FarmTitleTooLong(normalizedFarmTitle.Length));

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
            Latitude = latitude;
            Longitude = longitude;
            FarmTitle = normalizedFarmTitle;
            PlantedAt = plantedAtUtc;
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

        private Result ReplaceSpecializations(IReadOnlyList<LookupId>? specializationIds)
        {
            var rows = specializationIds ?? new List<LookupId>();

            if (rows.Count > MaxSpecializations)
                return Result.Failure(SupplyRequestErrors.TooManySpecializations(MaxSpecializations));

            var seen = new HashSet<long>();
            foreach (var row in rows)
            {
                if (row is null || row.Value <= 0)
                    return Result.Failure(SupplyRequestErrors.InvalidSpecialization(row?.Value ?? 0));

                if (!seen.Add(row.Value))
                    return Result.Failure(SupplyRequestErrors.DuplicateSpecialization(row.Value));
            }

            _specializations.Clear();
            foreach (var row in rows)
                _specializations.Add(SupplyRequestSpecialization.Create(row));

            return Result.Success();
        }

        private static string? Normalize(string? value)
        {
            var trimmed = value?.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }
    }
}
