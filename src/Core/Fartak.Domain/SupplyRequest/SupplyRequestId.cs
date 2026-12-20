using System;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    // شناسه یک ردیف از جدول supply_requests (درخواست نهادهٔ کشاورز)
    public sealed record SupplyRequestId
    {
        public long Value { get; }

        private SupplyRequestId(long value) => Value = value;

        public static SupplyRequestId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SupplyRequestId must be positive.");
            return new SupplyRequestId(value);
        }

        public static SupplyRequestId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
