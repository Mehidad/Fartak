using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord.Events
{
    // ثبت درجهٔ کیفی نهایی وزن‌کشی
    public sealed record HarvestRecordGradeSetEvent(
        long harvestRecordId,
        long caseId,
        string? oldGradeTitle,
        string? newGradeTitle) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
