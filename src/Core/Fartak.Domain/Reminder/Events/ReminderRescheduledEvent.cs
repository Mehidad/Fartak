using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Reminder.Events
{
    // تغییر زمان سررسید یادآور
    public sealed record ReminderRescheduledEvent(
        long reminderId,
        long userId,
        DateTime oldDueAt,
        DateTime newDueAt) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
