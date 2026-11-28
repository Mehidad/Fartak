using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale
{
    // شناسه یک ردیف از جدول sales (فروش تجمیعی لات‌محور — PHASE-2)
    public sealed record SaleId
    {
        public long Value { get; }

        private SaleId(long value) => Value = value;

        public static SaleId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SaleId must be positive.");
            return new SaleId(value);
        }

        public static SaleId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
