using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord
{
    // شناسه یک ردیف از جدول harvest_records (وزن‌کشی برداشت در مرکز جمع‌آوری)
    public sealed record HarvestRecordId
    {
        public long Value { get; }

        private HarvestRecordId(long value) => Value = value;

        public static HarvestRecordId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "HarvestRecordId must be positive.");
            return new HarvestRecordId(value);
        }

        public static HarvestRecordId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
