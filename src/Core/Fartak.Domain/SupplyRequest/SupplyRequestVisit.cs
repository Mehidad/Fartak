using System;
using System.Collections.Generic;
using System.Linq;
using Fartak.Domain.Framework;
using Fartak.Domain.User;

namespace Fartak.Domain.SupplyRequest
{
    // گزارش یک بازدید مزرعه (جدول supply_request_visits) + آیتم‌های چک‌لیست آن
    // (جدول supply_request_visit_checklist_items) — فرزندِ تجمع SupplyRequest.
    //
    // هر رکورد = یک گزارش بازدید انجام‌شده + «زمان بازدید بعدی» که کارشناس هنگام ثبت گزارش
    // انتخاب می‌کند (ScheduledAtUtc) و همزمان روی پروندهٔ مادر (NextVisitAtUtc) کپی می‌شود.
    //
    // عکس‌های بازدید در تجمع attachments با entity_type=supply_request_visit نگه داشته می‌شود و اینجا نیست؛
    // مرحلهٔ رشد به‌صورت کد + عنوان فارسیِ همان لحظه ذخیره می‌شود (کد از فرانت کارشناس می‌آید تا
    // افزودن مرحلهٔ تازه به جدول lookups نیاز به تغییر بک‌اند نداشته باشد).
    public sealed class SupplyRequestVisit : Entity<SupplyRequestVisitId>
    {
        public const int MaxGrowthStageCodeLength = 50;
        public const int MaxGrowthStageTitleLength = 120;
        public const int MaxVisitKindLength = 20;
        public const int MaxStatusNotesLength = 1000;
        public const int MaxVisitNeedKeysLength = 500;
        public const int MaxReviewNotesLength = 2000;
        public const int MaxChecklistNotesLength = 2000;
        public const int MaxChecklistItems = 20;

        // تلورانس ساعت برای «گذشته» — اختلاف ساعت سرور/کلاینت کمی بخشیده می‌شود
        public const int PastToleranceMinutes = 1;

        public UserId ExpertId { get; private set; }         // کارشناس ثبت‌کنندهٔ گزارش
        public DateTime VisitedAtUtc { get; private set; }   // زمان ثبت گزارش (الان)
        public DateTime ScheduledAtUtc { get; private set; } // زمان بازدید بعدی انتخاب‌شده
        public string VisitKind { get; private set; }        // in_person | phone
        public string? GrowthStageCode { get; private set; } // مثل germination / tillering
        public string? GrowthStageTitle { get; private set; } // متن فارسی همان لحظه
        public string? StatusNotes { get; private set; }     // توضیح وضعیت کلی مزرعه
        public string? VisitNeedKeysJson { get; private set; } // کلیدهای «هدف بازدید» — JSON آرایهٔ رشته
        public string? ReviewNotes { get; private set; }     // بررسی و جمع‌بندی کارشناس
        public string? ChecklistNotes { get; private set; }  // یادداشت چک‌لیست
        public DateTime CreatedAt { get; private set; }

        private readonly List<SupplyRequestVisitChecklistItem> _checklistItems = new();
        public IReadOnlyCollection<SupplyRequestVisitChecklistItem> ChecklistItems => _checklistItems.AsReadOnly();

        private SupplyRequestVisit() { } // برای EF Core

        private SupplyRequestVisit(
            SupplyRequestVisitId id,
            UserId expertId,
            DateTime visitedAtUtc,
            DateTime scheduledAtUtc,
            string visitKind,
            string? growthStageCode,
            string? growthStageTitle,
            string? statusNotes,
            string? visitNeedKeysJson,
            string? reviewNotes,
            string? checklistNotes)
            : base(id)
        {
            ExpertId = expertId;
            VisitedAtUtc = visitedAtUtc;
            ScheduledAtUtc = scheduledAtUtc;
            VisitKind = visitKind;
            GrowthStageCode = growthStageCode;
            GrowthStageTitle = growthStageTitle;
            StatusNotes = statusNotes;
            VisitNeedKeysJson = visitNeedKeysJson;
            ReviewNotes = reviewNotes;
            ChecklistNotes = checklistNotes;
            CreatedAt = DateTime.UtcNow;
        }

        // ساخت گزارش بازدید — فقط از متد RecordVisitReport تجمع SupplyRequest صدا زده می‌شود
        internal static Result<SupplyRequestVisit> Create(
            SupplyRequestVisitId id,
            UserId expertId,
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
            if (id is null || id.Value <= 0 || expertId is null || expertId.Value <= 0)
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.NullVisitReference());

            if (string.IsNullOrWhiteSpace(visitKind))
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.InvalidVisitKind(visitKind));

            var trimmedVisitKind = visitKind.Trim();
            if (trimmedVisitKind.Length > MaxVisitKindLength)
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.InvalidVisitKind(trimmedVisitKind));

            // زمان بازدید بعدی نباید در گذشته باشد (سند پنل کارشناس)
            if (scheduledAtUtc < DateTime.UtcNow.AddMinutes(-PastToleranceMinutes))
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.VisitScheduledInPast(scheduledAtUtc));

            var rows = checklistItems ?? new List<(SupplyRequestVisitChecklistItemId Id, string Key, bool Checked, string? ConditionCode)>();
            if (rows.Count > MaxChecklistItems)
                return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.TooManyChecklistItems(MaxChecklistItems));

            var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in rows)
            {
                if (!seenKeys.Add(row.Key))
                    return Result.Failure<SupplyRequestVisit>(SupplyRequestErrors.DuplicateChecklistKey(row.Key));
            }

            var visit = new SupplyRequestVisit(
                id,
                expertId,
                DateTime.UtcNow,
                scheduledAtUtc,
                trimmedVisitKind,
                Normalize(growthStageCode, MaxGrowthStageCodeLength),
                Normalize(growthStageTitle, MaxGrowthStageTitleLength),
                Normalize(statusNotes, MaxStatusNotesLength),
                Normalize(visitNeedKeysJson, MaxVisitNeedKeysLength),
                Normalize(reviewNotes, MaxReviewNotesLength),
                Normalize(checklistNotes, MaxChecklistNotesLength));

            foreach (var row in rows)
            {
                var itemResult = SupplyRequestVisitChecklistItem.Create(row.Id, row.Key, row.Checked, row.ConditionCode);
                if (itemResult.IsFailure)
                    return Result.Failure<SupplyRequestVisit>(itemResult.Error);

                visit._checklistItems.Add(itemResult.Value);
            }

            return Result.Success(visit);
        }

        // جابه‌جایی زمان بازدید بعدی این گزارش (PATCH visit-schedule) — فقط زمان، نه محتوای گزارش
        internal Result Reschedule(DateTime newScheduledAtUtc)
        {
            if (newScheduledAtUtc < DateTime.UtcNow.AddMinutes(-PastToleranceMinutes))
                return Result.Failure(SupplyRequestErrors.VisitScheduledInPast(newScheduledAtUtc));

            ScheduledAtUtc = newScheduledAtUtc;
            return Result.Success();
        }

        private static string? Normalize(string? value, int maxLength)
        {
            var trimmed = value?.Trim();
            if (string.IsNullOrEmpty(trimmed))
                return null;

            return trimmed.Length > maxLength ? trimmed[..maxLength] : trimmed;
        }
    }
}
