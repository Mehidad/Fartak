using System;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Attachment.Events
{
    // پیوند پیوستِ بارگذاری‌شده (entity_type=upload) به موجودیت نهایی — مثل عکس‌های گزارش بازدید
    public sealed record AttachmentLinkedEvent(
        long attachmentId,
        string entityType,
        long entityId) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
