using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord.Events
{
    // ثبت/تغییر مرکز جمع‌آوری
    public sealed record HarvestRecordCenterSetEvent(
        long harvestRecordId,
        long caseId,
        string? oldCenterTitle,
        string? newCenterTitle) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
