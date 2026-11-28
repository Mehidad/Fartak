using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord.Events
{
    // ثبت رکورد وزن‌کشی برداشت (PHASE-2)
    public sealed record HarvestRecordCreatedEvent(
        long harvestRecordId,
        long caseId,
        DateTime weighedAt,
        string? centerTitle,
        decimal? grossKg,
        decimal? tareKg,
        decimal? netKg,
        decimal? moisturePct,
        string? gradeTitle,
        long? recordedBy,
        string? note) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
