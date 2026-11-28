using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale
{
    // شناسه یک ردیف از جدول sale_allocations (سهم هر پرونده از فروش تجمیعی — PHASE-2)
    public sealed record SaleAllocationId
    {
        public long Value { get; }

        private SaleAllocationId(long value) => Value = value;

        public static SaleAllocationId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SaleAllocationId must be positive.");
            return new SaleAllocationId(value);
        }

        public static SaleAllocationId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
