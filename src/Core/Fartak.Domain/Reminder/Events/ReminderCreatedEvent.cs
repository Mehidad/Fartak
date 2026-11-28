using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Reminder.Events
{
    // ثبت یادآور جدید برای کاربر
    public sealed record ReminderCreatedEvent(
        long reminderId,
        long userId,
        long? caseId,
        long reminderTypeId,
        long statusId,
        DateTime dueAt,
        string? refEntityType,
        long? refEntityId) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
