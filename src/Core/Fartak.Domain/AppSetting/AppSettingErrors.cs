using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.AppSetting
{
    // خطاهای تجمع تنظیمات سراسری
    public static class AppSettingErrors
    {
        public static readonly Error NullReference = Error.Create(
            "AppSetting.NullReference",
            "شناسهٔ تنظیم ارسال نشده است.");

        public static readonly Error KeyNotSpecified = Error.Create(
            "AppSetting.KeyNotSpecified",
            "کلید تنظیم باید مشخص باشد.");

        public static Error KeyTooLong(int length)
            => Error.Create(
                code: "AppSetting.KeyTooLong",
                message: "کلید تنظیم نمی‌تواند بیش از ۶۰ نویسه باشد.",
                details: new Dictionary<string, object>
                {
                    ["Length"] = length,
                    ["MaxLength"] = AppSetting.MaxKeyLength
                });

        public static readonly Error ValueNotSpecified = Error.Create(
            "AppSetting.ValueNotSpecified",
            "مقدار تنظیم باید مشخص باشد.");

        public static readonly Error ValueUnchanged = Error.Create(
            "AppSetting.ValueUnchanged",
            "مقدار جدید تنظیم با مقدار فعلی یکسان است.");
    }
}
