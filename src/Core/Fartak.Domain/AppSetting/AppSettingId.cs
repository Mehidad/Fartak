using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.AppSetting
{
    // شناسهٔ تنظیم سراسری (جدول app_settings) — کلید رشته‌ای است، نه عدد؛
    // PK جدول خودِ key است (varchar(60)) و ستون id عددی نداریم.
    public sealed record AppSettingId
    {
        public string Value { get; }

        private AppSettingId(string value) => Value = value;

        public static AppSettingId From(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainValidationException(ErrorCodes.InvalidId, "AppSettingId must be non-empty.");
            return new AppSettingId(value);
        }

        public static AppSettingId Empty => new(string.Empty);

        public override string ToString() => Value;
    }
}
