using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Reminder.Events
{
    // تنظیم/تعویض ارجاع یادآور به موجودیت مبدأ
    public sealed record ReminderRefEntitySetEvent(
        long reminderId,
        long userId,
        string? oldRefEntityType,
        long? oldRefEntityId,
        string? newRefEntityType,
        long? newRefEntityId) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
