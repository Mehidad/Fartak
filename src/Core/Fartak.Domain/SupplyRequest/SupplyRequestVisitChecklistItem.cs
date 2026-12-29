using System;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    // یک آیتم چک‌لیست گزارش بازدید مزرعه (جدول supply_request_visit_checklist_items)
    // فرزندِ SupplyRequestVisit — کلید آیتم را فرانت کارشناس می‌فرستد (مثل seed_condition، pests، ...)
    // و وضعیت کیفی مشاهده‌شده یکی از کدهای good/medium/bad یا تهی است.
    // فرزندِ فرزند در تجمع SupplyRequest — بدون رخداد دامنه مستقل؛ ثبت/ویرایش فقط در لحظهٔ ثبت گزارش.
    public sealed class SupplyRequestVisitChecklistItem : Entity<SupplyRequestVisitChecklistItemId>
    {
        public const int MaxKeyLength = 50;
        public const int MaxConditionLength = 20;

        public string Key { get; private set; }          // کلید آیتم چک‌لیست (مثل pests)
        public bool Checked { get; private set; }        // بررسی‌شده؟
        public string? ConditionCode { get; private set; } // good | medium | bad | تهی

        private SupplyRequestVisitChecklistItem() { } // برای EF Core

        private SupplyRequestVisitChecklistItem(
            SupplyRequestVisitChecklistItemId id, string key, bool checkedState, string? conditionCode)
            : base(id)
        {
            Key = key;
            Checked = checkedState;
            ConditionCode = conditionCode;
        }

        // فقط در لحظهٔ ثبت گزارش بازدید، از تجمع والد (SupplyRequestVisit) صدا زده می‌شود
        internal static Result<SupplyRequestVisitChecklistItem> Create(
            SupplyRequestVisitChecklistItemId id, string key, bool checkedState, string? conditionCode)
        {
            if (id is null || id.Value <= 0)
                return Result.Failure<SupplyRequestVisitChecklistItem>(
                    SupplyRequestErrors.InvalidVisitChecklistItem());

            var trimmedKey = key?.Trim();
            if (string.IsNullOrWhiteSpace(trimmedKey))
                return Result.Failure<SupplyRequestVisitChecklistItem>(
                    SupplyRequestErrors.InvalidVisitChecklistKey());

            if (trimmedKey.Length > MaxKeyLength)
                return Result.Failure<SupplyRequestVisitChecklistItem>(
                    SupplyRequestErrors.VisitChecklistKeyTooLong(trimmedKey.Length));

            var trimmedCondition = conditionCode?.Trim();
            if (trimmedCondition is not null && trimmedCondition.Length > MaxConditionLength)
                return Result.Failure<SupplyRequestVisitChecklistItem>(
                    SupplyRequestErrors.InvalidVisitCondition(trimmedCondition));

            return Result.Success(new SupplyRequestVisitChecklistItem(id, trimmedKey, checkedState, trimmedCondition));
        }
    }
}
