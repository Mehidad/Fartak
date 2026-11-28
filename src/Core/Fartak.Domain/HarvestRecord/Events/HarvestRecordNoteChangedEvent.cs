using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord.Events
{
    // تغییر یادداشت رکورد برداشت
    public sealed record HarvestRecordNoteChangedEvent(
        long harvestRecordId,
        long caseId,
        string? oldNote,
        string? newNote) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
