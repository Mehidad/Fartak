using System;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    // شناسه یک ردیف از جدول supply_request_visit_checklist_items (آیتم چک‌لیست بازدید)
    public sealed record SupplyRequestVisitChecklistItemId
    {
        public long Value { get; }

        private SupplyRequestVisitChecklistItemId(long value) => Value = value;

        public static SupplyRequestVisitChecklistItemId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SupplyRequestVisitChecklistItemId must be positive.");
            return new SupplyRequestVisitChecklistItemId(value);
        }

        public static SupplyRequestVisitChecklistItemId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
