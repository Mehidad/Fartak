using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord.Events
{
    // اصلاح وزن‌های وزن‌کشی — نال بلافاصله بازمحاسبه می‌شود
    public sealed record HarvestRecordWeightsSetEvent(
        long harvestRecordId,
        long caseId,
        decimal? oldGrossKg,
        decimal? oldTareKg,
        decimal? oldNetKg,
        decimal? newGrossKg,
        decimal? newTareKg,
        decimal? newNetKg) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
