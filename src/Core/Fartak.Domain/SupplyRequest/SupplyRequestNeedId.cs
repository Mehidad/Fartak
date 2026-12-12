using System;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    // شناسه یک ردیف از جدول supply_request_needs (نیازهای انتخاب‌شده در فرم درخواست نهاده)
    public sealed record SupplyRequestNeedId
    {
        public long Value { get; }

        private SupplyRequestNeedId(long value) => Value = value;

        public static SupplyRequestNeedId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SupplyRequestNeedId must be positive.");
            return new SupplyRequestNeedId(value);
        }

        public static SupplyRequestNeedId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
