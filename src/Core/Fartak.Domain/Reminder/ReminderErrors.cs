using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Reminder
{
    // خطاهای تجمع یادآور
    public static class ReminderErrors
    {
        public static readonly Error NullReference = Error.Create(
            "Reminder.NullReference",
            "شناسهٔ یادآور ارسال نشده است.");

        public static readonly Error RecipientNotSpecified = Error.Create(
            "Reminder.RecipientNotSpecified",
            "برای ثبت یادآور باید گیرنده مشخص باشد.");

        public static readonly Error TypeNotSpecified = Error.Create(
            "Reminder.TypeNotSpecified",
            "نوع یادآور باید مشخص باشد.");

        public static readonly Error StatusNotSpecified = Error.Create(
            "Reminder.StatusNotSpecified",
            "وضعیت یادآور باید مشخص باشد.");

        public static readonly Error DueAtInPast = Error.Create(
            "Reminder.DueAtInPast",
            "زمان سررسید یادآور نمی‌تواند در گذشته باشد.");

        public static readonly Error SameStatus = Error.Create(
            "Reminder.SameStatus",
            "وضعیت جدید یادآور با وضعیت فعلی یکسان است.");

        public static readonly Error RefEntityIncomplete = Error.Create(
            "Reminder.RefEntityIncomplete",
            "نوع و شناسهٔ موجودیت مرجع باید با هم ارسال یا با هم خالی باشند.");

        public static Error RefEntityTypeTooLong(int length)
            => Error.Create(
                code: "Reminder.RefEntityTypeTooLong",
                message: "نوع موجودیت مرجع نمی‌تواند بیش از ۴۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Reminder.MaxRefEntityTypeLength
                });
    }
}
