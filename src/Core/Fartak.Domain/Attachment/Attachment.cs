using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Attachment.Events;
using Fartak.Domain.Framework;
using Fartak.Domain.User;

namespace Fartak.Domain.Attachment
{
    // پیوست عمومی (جدول attachments) — سناریو ۲۰ هندوور: عکس بازدید، گزارش آزمایش،
    // رضایت‌نامهٔ تحویل، گواهی تسویه و ...؛ ارجاع عمومی به هر موجودیت
    // با (EntityType + EntityId) — همان الگوی ارجاع عمومی Notification.
    //
    // پیوست write-once است (الگوی Notification): فایل پس از بارگذاری تغییرناپذیر است؛
    // ویرایش/حذف فایل فیزیکی وظیفهٔ زیرساخت است. gps (jsonb آزاد — EXIF عکس)
    // و taken_at از استخراج EXIF پیش از Create در لایه Application می‌آیند.
    //
    // طبق قاعده timestamp/is_active: اسکیما فقط created_at دارد و updated_at ندارد
    // → فقط CreatedAt نگه می‌شود؛ بدون UpdatedAt؛ بدون Activate/Deactivate.
    public sealed class Attachment : AggregateRoot<AttachmentId>
    {
        public const int MaxEntityTypeLength = 40;      // varchar(40) NOT NULL
        public const int MaxFilePathLength = 400;       // varchar(400) NOT NULL
        public const int MaxOriginalNameLength = 200;   // varchar(200)
        public const int MaxMimeTypeLength = 100;       // varchar(100)

        // کد نوع پیوستِ «بارگذاری‌شده ولی هنوز به موجودیتی پیوند نخورده» — با LinkToEntity پیوند می‌خورد
        public const string UnlinkedEntityType = "upload";

        public string EntityType { get; private set; }            // field_visit / visit_answer / soil_test / case / settlement ...
        public long EntityId { get; private set; }                // شناسهٔ موجودیت مرجع
        public string FilePath { get; private set; }              // مسیر فایل (مسیر ذخیره‌سازی)
        public string? OriginalName { get; private set; }         // نام اصلی فایل کاربر
        public string? MimeType { get; private set; }             // نوع MIME
        public long? SizeBytes { get; private set; }              // حجم فایل — >= 0
        public string? Gps { get; private set; }                  // jsonb — EXIF GPS عکس (اعتبارسنجی ساختار در Application)
        public DateTime? TakenAt { get; private set; }            // زمان ثبت‌شدن عکس از EXIF
        public UserId? UploadedBy { get; private set; }           // بارگذاری‌کننده
        public DateTime CreatedAt { get; private set; }

        private Attachment() { } // برای EF Core

        private Attachment(
            AttachmentId id,
            string entityType,
            long entityId,
            string filePath,
            string? originalName,
            string? mimeType,
            long? sizeBytes,
            string? gps,
            DateTime? takenAt,
            UserId? uploadedBy)
            : base(id)
        {
            EntityType = entityType;
            EntityId = entityId;
            FilePath = filePath;
            OriginalName = originalName;
            MimeType = mimeType;
            SizeBytes = sizeBytes;
            Gps = gps;
            TakenAt = takenAt;
            UploadedBy = uploadedBy;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Attachment> Create(
            AttachmentId id,
            string entityType,
            long entityId,
            string filePath,
            string? originalName = null,
            string? mimeType = null,
            long? sizeBytes = null,
            string? gps = null,
            DateTime? takenAtUtc = null,
            UserId? uploadedBy = null)
        {
            if (id is null)
                return Result.Failure<Attachment>(AttachmentErrors.NullReference);

            if (string.IsNullOrWhiteSpace(entityType))
                return Result.Failure<Attachment>(AttachmentErrors.EntityTypeNotSpecified);

            var trimmedEntityType = entityType.Trim();
            if (trimmedEntityType.Length > MaxEntityTypeLength)
                return Result.Failure<Attachment>(AttachmentErrors.EntityTypeTooLong(trimmedEntityType.Length));

            if (entityId <= 0)
                return Result.Failure<Attachment>(AttachmentErrors.InvalidEntityId);

            if (string.IsNullOrWhiteSpace(filePath))
                return Result.Failure<Attachment>(AttachmentErrors.FilePathNotSpecified);

            var trimmedFilePath = filePath.Trim();
            if (trimmedFilePath.Length > MaxFilePathLength)
                return Result.Failure<Attachment>(AttachmentErrors.FilePathTooLong(trimmedFilePath.Length));

            var trimmedOriginalName = originalName?.Trim();
            if (trimmedOriginalName is not null && trimmedOriginalName.Length > MaxOriginalNameLength)
                return Result.Failure<Attachment>(AttachmentErrors.OriginalNameTooLong(trimmedOriginalName.Length));

            var trimmedMimeType = mimeType?.Trim();
            if (trimmedMimeType is not null && trimmedMimeType.Length > MaxMimeTypeLength)
                return Result.Failure<Attachment>(AttachmentErrors.MimeTypeTooLong(trimmedMimeType.Length));

            if (sizeBytes is not null && sizeBytes.Value < 0)
                return Result.Failure<Attachment>(AttachmentErrors.InvalidSizeBytes);

            if (takenAtUtc is not null && takenAtUtc.Value > DateTime.UtcNow)
                return Result.Failure<Attachment>(AttachmentErrors.TakenAtInFuture);

            var attachment = new Attachment(
                id, trimmedEntityType, entityId, trimmedFilePath,
                trimmedOriginalName, trimmedMimeType, sizeBytes,
                NormalizeGps(gps), takenAtUtc, uploadedBy);

            attachment.AddDomainEvent(new AttachmentCreatedEvent(
                id.Value,
                attachment.EntityType,
                entityId,
                attachment.FilePath,
                attachment.OriginalName,
                attachment.MimeType,
                sizeBytes,
                attachment.Gps,
                takenAtUtc,
                uploadedBy?.Value));

            return Result.Success(attachment);
        }

        private static string? NormalizeGps(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        // پیوند پیوستِ بارگذاری‌شده (entity_type=upload — هنوز به موجودیتی وصل نیست) به موجودیت نهایی
        // (مثلاً عکس آپلودشده با POST /api/uploads/photos که هنگام ثبت گزارش بازدید به آن پرونده وصل می‌شود).
        // خودِ فایل تغییرناپذیر می‌ماند — فقط ارجاع (EntityType + EntityId) یک‌بار و برای همیشه ست می‌شود.
        public Result LinkToEntity(string entityType, long entityId)
        {
            if (EntityType != UnlinkedEntityType)
                return Result.Failure(AttachmentErrors.AlreadyLinked(EntityType, EntityId));

            if (string.IsNullOrWhiteSpace(entityType))
                return Result.Failure(AttachmentErrors.EntityTypeNotSpecified);

            var trimmedEntityType = entityType.Trim();
            if (trimmedEntityType.Length > MaxEntityTypeLength)
                return Result.Failure(AttachmentErrors.EntityTypeTooLong(trimmedEntityType.Length));

            if (entityId <= 0)
                return Result.Failure(AttachmentErrors.InvalidEntityId);

            EntityType = trimmedEntityType;
            EntityId = entityId;

            AddDomainEvent(new AttachmentLinkedEvent(Id.Value, EntityType, EntityId));
            return Result.Success();
        }
    }
}
