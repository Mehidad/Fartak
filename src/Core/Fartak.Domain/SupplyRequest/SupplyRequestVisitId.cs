using System;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    // شناسه یک ردیف از جدول supply_request_visits (گزارش بازدید مزرعهٔ کارشناس)
    public sealed record SupplyRequestVisitId
    {
        public long Value { get; }

        private SupplyRequestVisitId(long value) => Value = value;

        public static SupplyRequestVisitId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SupplyRequestVisitId must be positive.");
            return new SupplyRequestVisitId(value);
        }

        public static SupplyRequestVisitId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
