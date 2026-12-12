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
    }
}
