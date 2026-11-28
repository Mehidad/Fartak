using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Settlement
{
    // خطاهای تجمع تسویه
    public static class SettlementErrors
    {
        public static readonly Error NullReference = Error.Create(
            "Settlement.NullReference",
            "شناسهٔ تسویه ارسال نشده است.");

        public static readonly Error CaseNotSpecified = Error.Create(
            "Settlement.CaseNotSpecified",
            "برای تسویه باید پرونده مشخص باشد.");

        public static readonly Error InvalidGrossSale = Error.Create(
            "Settlement.InvalidGrossSale",
            "جمع ناخالص فروش نمی‌تواند منفی باشد.");

        public static readonly Error InvalidTotalCosts = Error.Create(
            "Settlement.InvalidTotalCosts",
            "جمع هزینه‌ها نمی‌تواند منفی باشد.");

        public static readonly Error InvalidCommission = Error.Create(
            "Settlement.InvalidCommission",
            "کارمزد نمی‌تواند منفی باشد.");

        public static readonly Error SettlementTypeNotSpecified = Error.Create(
            "Settlement.SettlementTypeNotSpecified",
            "نوع تسویه باید مشخص باشد.");

        public static readonly Error StatusNotSpecified = Error.Create(
            "Settlement.StatusNotSpecified",
            "وضعیت تسویه باید مشخص باشد.");

        public static readonly Error SameStatus = Error.Create(
            "Settlement.SameStatus",
            "وضعیت جدید تسویه با وضعیت فعلی یکسان است.");

        public static readonly Error AlreadySettled = Error.Create(
            "Settlement.AlreadySettled",
            "این تسویه قبلاً پرداخت شده است و قابل تغییر نیست.");

        public static readonly Error SettledAtInFuture = Error.Create(
            "Settlement.SettledAtInFuture",
            "زمان پرداخت تسویه نمی‌تواند در آینده باشد.");
    }
}
