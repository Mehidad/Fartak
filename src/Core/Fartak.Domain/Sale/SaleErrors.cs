using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale
{
    // خطاهای تجمع فروش — شامل خطاهای تخصیص‌ها (sale_allocations)
    public static class SaleErrors
    {
        public static readonly Error NullReference = Error.Create(
            "Sale.NullReference",
            "شناسهٔ فروش ارسال نشده است.");

        public static readonly Error LotCodeNotSpecified = Error.Create(
            "Sale.LotCodeNotSpecified",
            "کد لات فروش باید مشخص باشد.");

        public static Error LotCodeTooLong(int length)
            => Error.Create(
                code: "Sale.LotCodeTooLong",
                message: "کد لات فروش نمی‌تواند بیش از ۳۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Sale.MaxLotCodeLength
                });

        public static readonly Error SoldAtInFuture = Error.Create(
            "Sale.SoldAtInFuture",
            "تاریخ فروش نمی‌تواند در آینده باشد.");

        public static readonly Error InvalidPrice = Error.Create(
            "Sale.InvalidPrice",
            "قیمت هر کیلوگرم نمی‌تواند منفی باشد.");

        public static readonly Error InvalidTotal = Error.Create(
            "Sale.InvalidTotal",
            "مبلغ کل فروش نمی‌تواند منفی باشد.");

        public static Error BuyerTitleTooLong(int length)
            => Error.Create(
                code: "Sale.BuyerTitleTooLong",
                message: "نام خریدار نمی‌تواند بیش از ۱۵۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Sale.MaxBuyerTitleLength
                });

        public static Error GradeTitleTooLong(int length)
            => Error.Create(
                code: "Sale.GradeTitleTooLong",
                message: "درجهٔ کیفی لات نمی‌تواند بیش از ۶۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = Sale.MaxGradeTitleLength
                });

        public static readonly Error NoteTooLong = Error.Create(
            "Sale.NoteTooLong",
            "یادداشت فروش نمی‌تواند بیش از ۲۰۰۰ نویسه باشد.",
            new Dictionary<string, object> { ["MaxLength"] = Sale.MaxNoteLength });

        // ─── خطاهای تخصیص (sale_allocations) ───

        public static readonly Error AllocationNullReference = Error.Create(
            "Sale.AllocationNullReference",
            "شناسه تخصیص یا پرونده ارسال نشده است.");

        public static readonly Error AllocationCaseNotSpecified = Error.Create(
            "Sale.AllocationCaseNotSpecified",
            "برای تخصیص باید پرونده مشخص باشد.");

        public static readonly Error InvalidAllocatedKg = Error.Create(
            "Sale.InvalidAllocatedKg",
            "مقدار تخصیص باید بزرگ‌تر از صفر باشد.");

        public static readonly Error InvalidAllocatedRial = Error.Create(
            "Sale.InvalidAllocatedRial",
            "مبلغ تخصیص نمی‌تواند منفی باشد.");

        public static Error AllocationCaseDuplicated(long caseId)
            => Error.Create(
                code: "Sale.AllocationCaseDuplicated",
                message: "این پرونده قبلاً در همین فروش تجمیعی تخصیص یافته است.",
                details: new Dictionary<string, object> { ["CaseId"] = caseId });

        public static Error AllocationNotFound(long saleAllocationId)
            => Error.Create(
                code: "Sale.AllocationNotFound",
                message: "تخصیص موردنظر در این فروش یافت نشد.",
                details: new Dictionary<string, object> { ["SaleAllocationId"] = saleAllocationId });

        public static readonly Error AllocationNoteTooLong = Error.Create(
            "Sale.AllocationNoteTooLong",
            "یادداشت تخصیص نمی‌تواند بیش از ۲۰۰۰ نویسه باشد.",
            new Dictionary<string, object> { ["MaxLength"] = Sale.MaxNoteLength });
    }
}
