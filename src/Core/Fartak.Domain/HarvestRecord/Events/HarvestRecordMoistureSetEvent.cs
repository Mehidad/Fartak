using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord.Events
{
    // ثبت/اصلاح درصد رطوبت
    public sealed record HarvestRecordMoistureSetEvent(
        long harvestRecordId,
        long caseId,
        decimal? oldMoisturePct,
        decimal? newMoisturePct) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
