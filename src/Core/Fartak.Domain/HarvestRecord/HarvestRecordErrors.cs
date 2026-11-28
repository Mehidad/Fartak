using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.HarvestRecord
{
    // خطاهای تجمع رکورد برداشت
    public static class HarvestRecordErrors
    {
        public static readonly Error NullReference = Error.Create(
            "HarvestRecord.NullReference",
            "شناسهٔ رکورد برداشت ارسال نشده است.");

        public static readonly Error CaseNotSpecified = Error.Create(
            "HarvestRecord.CaseNotSpecified",
            "برای ثبت برداشت باید پرونده مشخص باشد.");

        public static readonly Error WeighedAtInFuture = Error.Create(
            "HarvestRecord.WeighedAtInFuture",
            "زمان وزن‌کشی نمی‌تواند در آینده باشد.");

        public static readonly Error InvalidWeight = Error.Create(
            "HarvestRecord.InvalidWeight",
            "وزن ثبت‌شده نمی‌تواند منفی باشد.");

        public static readonly Error NetLessThanTare = Error.Create(
            "HarvestRecord.NetLessThanTare",
            "وزن نال نمی‌تواند کمتر از وزن تار باشد.");

        public static readonly Error NetMismatch = Error.Create(
            "HarvestRecord.NetMismatch",
            "وزن نال با تفاضل وزن خام و تار همخوان نیست.");

        public static readonly Error InvalidMoisture = Error.Create(
            "HarvestRecord.InvalidMoisture",
            "درصد رطوبت باید بین ۰ تا ۱۰۰ باشد.");

        public static Error CenterTitleTooLong(int length)
            => Error.Create(
                code: "HarvestRecord.CenterTitleTooLong",
                message: "نام مرکز جمع‌آوری نمی‌تواند بیش از ۱۵۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = HarvestRecord.MaxCenterTitleLength
                });

        public static Error GradeTitleTooLong(int length)
            => Error.Create(
                code: "HarvestRecord.GradeTitleTooLong",
                message: "درجهٔ کیفی نمی‌تواند بیش از ۶۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = HarvestRecord.MaxGradeTitleLength
                });

        public static readonly Error NoteTooLong = Error.Create(
            "HarvestRecord.NoteTooLong",
            "یادداشت برداشت نمی‌تواند بیش از ۲۰۰۰ نویسه باشد.",
            new Dictionary<string, object> { ["MaxLength"] = HarvestRecord.MaxNoteLength });

        public static readonly Error GradeUnchanged = Error.Create(
            "HarvestRecord.GradeUnchanged",
            "درجهٔ کیفی جدید با درجهٔ فعلی یکسان است.");

        public static readonly Error CenterUnchanged = Error.Create(
            "HarvestRecord.CenterUnchanged",
            "نام مرکز جمع‌آوری با مقدار فعلی یکسان است.");

        public static readonly Error WeightsUnchanged = Error.Create(
            "HarvestRecord.WeightsUnchanged",
            "وزن‌های جدید با وزن‌های فعلی یکسان است.");
    }
}
