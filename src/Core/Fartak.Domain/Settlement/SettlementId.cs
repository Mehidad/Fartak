using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Settlement
{
    // شناسه یک ردیف از جدول settlements (تسویهٔ نهایی با کشاورز — PHASE-2)
    public sealed record SettlementId
    {
        public long Value { get; }

        private SettlementId(long value) => Value = value;

        public static SettlementId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SettlementId must be positive.");
            return new SettlementId(value);
        }

        public static SettlementId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
