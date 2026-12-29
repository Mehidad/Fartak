using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Attachment
{
    // خطاهای تجمع پیوست
    public static class AttachmentErrors
    {
        public static readonly Error NullReference = Error.Create(
            "Attachment.NullReference",
            "شناسهٔ پیوست ارسال نشده است.");

        public static readonly Error EntityTypeNotSpecified = Error.Create(
            "Attachment.EntityTypeNotSpecified",
            "نوع موجودیت مرجع پیوست باید مشخص باشد.");

        public static Error EntityTypeTooLong(int length)
            => Error.Create(
                code: "Attachment.EntityTypeTooLong",
                message: "نوع موجودیت مرجع نمی‌تواند بیش از ۴۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Attachment.MaxEntityTypeLength
                });

        public static readonly Error InvalidEntityId = Error.Create(
            "Attachment.InvalidEntityId",
            "شناسهٔ موجودیت مرجع باید مثبت باشد.");

        public static readonly Error FilePathNotSpecified = Error.Create(
            "Attachment.FilePathNotSpecified",
            "مسیر فایل پیوست باید مشخص باشد.");

        public static Error FilePathTooLong(int length)
            => Error.Create(
                code: "Attachment.FilePathTooLong",
                message: "مسیر فایل پیوست نمی‌تواند بیش از ۴۰۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Attachment.MaxFilePathLength
                });

        public static Error OriginalNameTooLong(int length)
            => Error.Create(
                code: "Attachment.OriginalNameTooLong",
                message: "نام اصلی فایل نمی‌تواند بیش از ۲۰۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Attachment.MaxOriginalNameLength
                });

        public static Error MimeTypeTooLong(int length)
            => Error.Create(
                code: "Attachment.MimeTypeTooLong",
                message: "نوع MIME فایل نمی‌تواند بیش از ۱۰۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Attachment.MaxMimeTypeLength
                });

        public static readonly Error InvalidSizeBytes = Error.Create(
            "Attachment.InvalidSizeBytes",
            "حجم فایل نمی‌تواند منفی باشد.");

        public static readonly Error TakenAtInFuture = Error.Create(
            "Attachment.TakenAtInFuture",
            "زمان ثبت‌شدن فایل نمی‌تواند در آینده باشد.");

        public static Error AlreadyLinked(string entityType, long entityId) => Error.Create(
            code: "Attachment.AlreadyLinked",
            message: "این پیوست قبلاً به یک موجودیت دیگر پیوند خورده و قابل جابه‌جایی نیست.",
            details: new Dictionary<string, object> { ["EntityType"] = entityType, ["EntityId"] = entityId });
    }
}
