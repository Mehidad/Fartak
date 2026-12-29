using System;
using System.Collections.Generic;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    public static class SupplyRequestErrors
    {
        public static Error NotFound(long id) => Error.Create(
            code: "SupplyRequest.NotFound",
            message: $"درخواست نهاده با شناسه {id} یافت نشد.",
            details: new Dictionary<string, object> { ["SupplyRequestId"] = id });

        public static Error NotOwner(long userId) => Error.Create(
            code: "SupplyRequest.NotOwner",
            message: "این درخواست متعلق به شما نیست.",
            details: new Dictionary<string, object> { ["UserId"] = userId });

        public static Error NullTrackingCode() => Error.Create(
            code: "SupplyRequest.NullTrackingCode",
            message: "کد رهگیری درخواست ارسال نشده است.");

        public static Error NullStatus() => Error.Create(
            code: "SupplyRequest.NullStatus",
            message: "شناسه وضعیت درخواست ارسال نشده است.");

        public static Error InvalidArea() => Error.Create(
            code: "SupplyRequest.InvalidArea",
            message: "مساحت زمین نمی‌تواند عدد منفی باشد.");

        public static Error WheatAreaGreaterThanTotal() => Error.Create(
            code: "SupplyRequest.WheatAreaGreaterThanTotal",
            message: "سطح زیر کشت گندم نمی‌تواند از مساحت کل زمین بیشتر باشد.");

        public static Error AlreadySubmitted(long id) => Error.Create(
            code: "SupplyRequest.AlreadySubmitted",
            message: "این درخواست قبلاً ثبت شده و قابل تغییر نیست.",
            details: new Dictionary<string, object> { ["SupplyRequestId"] = id });

        public static Error AlreadyCanceled(long id) => Error.Create(
            code: "SupplyRequest.AlreadyCanceled",
            message: "این درخواست قبلاً لغو شده است.",
            details: new Dictionary<string, object> { ["SupplyRequestId"] = id });

        public static Error IncompleteForm(string reason) => Error.Create(
            code: "SupplyRequest.IncompleteForm",
            message: $"برای ثبت نهایی، فرم کامل نیست: {reason}");

        public static Error EmptyNeeds(long id) => Error.Create(
            code: "SupplyRequest.EmptyNeeds",
            message: "حداقل یک مورد از «چه کمکی از فراتک نیاز دارید؟» را انتخاب کنید.",
            details: new Dictionary<string, object> { ["SupplyRequestId"] = id });

        public static Error DuplicateNeed(long lookupId) => Error.Create(
            code: "SupplyRequest.DuplicateNeed",
            message: "یک نوع نیاز بیش از یک بار انتخاب شده است.",
            details: new Dictionary<string, object> { ["LookupId"] = lookupId });

        public static Error InvalidNeed(long lookupId) => Error.Create(
            code: "SupplyRequest.InvalidNeed",
            message: "شناسه نوع نیاز نامعتبر است.",
            details: new Dictionary<string, object> { ["LookupId"] = lookupId });

        public static Error TooManyNeeds(int max) => Error.Create(
            code: "SupplyRequest.TooManyNeeds",
            message: $"حداکثر {max} مورد نیاز قابل انتخاب است.");

        public static Error InvalidLookup(long lookupId, string domain) => Error.Create(
            code: "SupplyRequest.InvalidLookup",
            message: "مقدار انتخاب‌شده در فرم معتبر نیست یا غیرفعال شده است.",
            details: new Dictionary<string, object> { ["LookupId"] = lookupId, ["Domain"] = domain });

        // ---------- تخصص‌های موردنیاز ----------

        public static Error EmptySpecializations(long id) => Error.Create(
            code: "SupplyRequest.EmptySpecializations",
            message: "برای ثبت نهایی، حداقل یک «تخصص موردنیاز» را انتخاب کنید تا کارشناس مناسب به شما معرفی شود.",
            details: new Dictionary<string, object> { ["SupplyRequestId"] = id });

        public static Error DuplicateSpecialization(long lookupId) => Error.Create(
            code: "SupplyRequest.DuplicateSpecialization",
            message: "یک تخصص بیش از یک بار انتخاب شده است.",
            details: new Dictionary<string, object> { ["LookupId"] = lookupId });

        public static Error InvalidSpecialization(long lookupId) => Error.Create(
            code: "SupplyRequest.InvalidSpecialization",
            message: "شناسه تخصص نامعتبر است.",
            details: new Dictionary<string, object> { ["LookupId"] = lookupId });

        public static Error TooManySpecializations(int max) => Error.Create(
            code: "SupplyRequest.TooManySpecializations",
            message: $"حداکثر {max} تخصص قابل انتخاب است.");

        // ---------- لوکیشن مزرعه ----------

        public static Error InvalidLatitude(decimal value) => Error.Create(
            code: "SupplyRequest.InvalidLatitude",
            message: "عرض جغرافیایی مزرعه باید عددی بین -۹۰ و ۹۰ باشد.",
            details: new Dictionary<string, object> { ["Latitude"] = value });

        public static Error InvalidLongitude(decimal value) => Error.Create(
            code: "SupplyRequest.InvalidLongitude",
            message: "طول جغرافیایی مزرعه باید عددی بین -۱۸۰ و ۱۸۰ باشد.",
            details: new Dictionary<string, object> { ["Longitude"] = value });

        public static Error IncompleteLocation() => Error.Create(
            code: "SupplyRequest.IncompleteLocation",
            message: "برای ثبت مکان مزرعه، هم عرض و هم طول جغرافیایی لازم است.");

        // ---------- تخصیص کارشناس ----------

        public static Error InvalidExpert() => Error.Create(
            code: "SupplyRequest.InvalidExpert",
            message: "شناسه کارشناس برای تخصیص نامعتبر است.");

        public static Error NotSubmittedYet(long id) => Error.Create(
            code: "SupplyRequest.NotSubmittedYet",
            message: "فقط درخواست ثبت‌شده قابل تخصیص است؛ ابتدا فرم باید ثبت نهایی شود.",
            details: new Dictionary<string, object> { ["SupplyRequestId"] = id });

        public static Error ExpertNotFound(long userId) => Error.Create(
            code: "SupplyRequest.ExpertNotFound",
            message: "کارشناس موردنظر یافت نشد یا پروفایل کارشناس ندارد.",
            details: new Dictionary<string, object> { ["UserId"] = userId });

        public static Error ExpertNotActive(long userId) => Error.Create(
            code: "SupplyRequest.ExpertNotActive",
            message: "کارشناس موردنظر غیرفعال است؛ تخصیص پروندهٔ جدید به او مجاز نیست.",
            details: new Dictionary<string, object> { ["UserId"] = userId });

        public static Error ExpertAtCapacity(long userId, int maxActiveCases) => Error.Create(
            code: "SupplyRequest.ExpertAtCapacity",
            message: $"ظرفیت پروندهٔ کارشناس پر است (حداکثر {maxActiveCases} پروندهٔ فعال).",
            details: new Dictionary<string, object> { ["UserId"] = userId, ["MaxActiveCases"] = maxActiveCases });

        // ---------- عنوان مزرعه ----------

        public static Error FarmTitleTooLong(int length) => Error.Create(
            code: "SupplyRequest.FarmTitleTooLong",
            message: $"نام مزرعه نمی‌تواند بیش از ۱۲۰ کاراکتر باشد (ورودی: {length}).",
            details: new Dictionary<string, object> { ["Length"] = length });

        // ---------- گزارش بازدید مزرعه ----------

        public static Error NullVisitReference() => Error.Create(
            code: "SupplyRequest.NullVisitReference",
            message: "شناسه بازدید یا کارشناس ثبت‌کننده ارسال نشده است.");

        public static Error VisitAlreadyExists(long visitId) => Error.Create(
            code: "SupplyRequest.VisitAlreadyExists",
            message: "گزارش بازدید با این شناسه قبلاً ثبت شده است.",
            details: new Dictionary<string, object> { ["VisitId"] = visitId });

        public static Error VisitScheduledInPast(DateTime scheduledAtUtc) => Error.Create(
            code: "SupplyRequest.VisitScheduledInPast",
            message: "زمان بازدید انتخاب‌شده نمی‌تواند در گذشته باشد.",
            details: new Dictionary<string, object> { ["ScheduledAtUtc"] = scheduledAtUtc });

        public static Error InvalidVisitKind(string? visitKind) => Error.Create(
            code: "SupplyRequest.InvalidVisitKind",
            message: "نوع بازدید باید «in_person» (حضوری) یا «phone» (تلفنی) باشد.",
            details: new Dictionary<string, object> { ["VisitKind"] = visitKind ?? string.Empty });

        public static Error TooManyChecklistItems(int max) => Error.Create(
            code: "SupplyRequest.TooManyChecklistItems",
            message: $"حداکثر {max} آیتم چک‌لیست برای هر بازدید قابل ثبت است.");

        public static Error DuplicateChecklistKey(string key) => Error.Create(
            code: "SupplyRequest.DuplicateChecklistKey",
            message: $"آیتم چک‌لیست «{key}» بیش از یک بار ارسال شده است؛ برای هر کلید فقط یک آیتم مجاز است.",
            details: new Dictionary<string, object> { ["Key"] = key });

        public static Error InvalidVisitChecklistItem() => Error.Create(
            code: "SupplyRequest.InvalidVisitChecklistItem",
            message: "شناسه آیتم چک‌لیست بازدید نامعتبر است.");

        public static Error InvalidVisitChecklistKey() => Error.Create(
            code: "SupplyRequest.InvalidVisitChecklistKey",
            message: "کلید آیتم چک‌لیست بازدید ارسال نشده است.");

        public static Error VisitChecklistKeyTooLong(int length) => Error.Create(
            code: "SupplyRequest.VisitChecklistKeyTooLong",
            message: $"کلید آیتم چک‌لیست نمی‌تواند بیش از {SupplyRequestVisitChecklistItem.MaxKeyLength} کاراکتر باشد (ورودی: {length}).",
            details: new Dictionary<string, object> { ["Length"] = length });

        public static Error InvalidVisitCondition(string? condition) => Error.Create(
            code: "SupplyRequest.InvalidVisitCondition",
            message: "وضعیت آیتم چک‌لیست باید یکی از کدهای good، medium، bad یا تهی باشد.",
            details: new Dictionary<string, object> { ["Condition"] = condition ?? string.Empty });

        public static Error InvalidVisitPhoto() => Error.Create(
            code: "SupplyRequest.InvalidVisitPhoto",
            message: "عکس بازدید نامعتبر است؛ هر عکس باید دادهٔ base64 یا نشانی فایل بارگذاری‌شده داشته باشد.");

        public static Error VisitPhotoTooLarge(long maxBytes, string fileName) => Error.Create(
            code: "SupplyRequest.VisitPhotoTooLarge",
            message: $"حجم عکس «{fileName}» بیش از حد مجاز است (حداکثر {maxBytes / (1024 * 1024)} مگابایت).",
            details: new Dictionary<string, object> { ["FileName"] = fileName, ["MaxBytes"] = maxBytes });

        public static Error TooManyVisitPhotos(int max) => Error.Create(
            code: "SupplyRequest.TooManyVisitPhotos",
            message: $"حداکثر {max} عکس برای هر بازدید قابل ثبت است.");

        public static Error VisitPhotoNotFound(string url) => Error.Create(
            code: "SupplyRequest.VisitPhotoNotFound",
            message: "فایل عکس ارسال‌شده یافت نشد؛ ابتدا آن را با سرویس آپلود بارگذاری کنید.",
            details: new Dictionary<string, object> { ["Url"] = url });
    }
}
