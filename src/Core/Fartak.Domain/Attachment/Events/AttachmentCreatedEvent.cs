using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Attachment.Events
{
    // بارگذاری پیوست جدید برای یک موجودیت
    public sealed record AttachmentCreatedEvent(
        long attachmentId,
        string entityType,
        long entityId,
        string filePath,
        string? originalName,
        string? mimeType,
        long? sizeBytes,
        string? gps,
        DateTime? takenAt,
        long? uploadedBy) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
