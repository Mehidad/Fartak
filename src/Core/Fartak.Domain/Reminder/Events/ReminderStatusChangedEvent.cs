using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Reminder.Events
{
    // تغییر وضعیت یادآور (lookup: reminder_status)
    public sealed record ReminderStatusChangedEvent(
        long reminderId,
        long userId,
        long oldStatusId,
        long newStatusId) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
