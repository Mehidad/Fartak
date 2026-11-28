using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.AppSetting.Events;
using Fartak.Domain.Framework;

namespace Fartak.Domain.AppSetting
{
    // تنظیم سراسری (جدول app_settings) — تنظیمات مدیریتی سیستم:
    // کارمزد پیش‌فرض، ساعت SLA، مبنای کارمزد و ...
    //
    // کلید تنظیم (key varchar(60)) خودِ PK جدول است — تجمع با AppSettingId رشته‌ای شناسایی
    // می‌شود و ستون id عددی ندارد؛ مقدار jsonb NOT NULL است و ساختارش در لایه Application
    // اعتبارسنجی می‌شود (الگوی Meta).
    //
    // طبق قاعده timestamp/is_active: اسکیما فقط updated_at دارد و created_at ندارد
    // → فقط UpdatedAt نگه می‌شود؛ بدون CreatedAt؛ بدون Activate/Deactivate.
    // تغییر مقدار با UpdatedAt جدید ثبت می‌شود؛ یکتایی کلید توسط PK تضمین شده است.
    public sealed class AppSetting : AggregateRoot<AppSettingId>
    {
        public const int MaxKeyLength = 60;             // varchar(60) PRIMARY KEY

        public string Key => Id.Value;                            // کلید تنظیم (PK جدول)
        public string ValueJson { get; private set; }             // مقدار jsonb (اعتبارسنجی ساختار در Application)
        public DateTime UpdatedAt { get; private set; }

        private AppSetting() { } // برای EF Core

        private AppSetting(
            AppSettingId id,
            string valueJson)
            : base(id)
        {
            ValueJson = valueJson;
            UpdatedAt = DateTime.UtcNow;
        }

        public static Result<AppSetting> Create(
            AppSettingId id,
            string valueJson)
        {
            if (id is null)
                return Result.Failure<AppSetting>(AppSettingErrors.NullReference);

            if (id == AppSettingId.Empty || string.IsNullOrWhiteSpace(id.Value))
                return Result.Failure<AppSetting>(AppSettingErrors.KeyNotSpecified);

            if (id.Value.Length > MaxKeyLength)
                return Result.Failure<AppSetting>(AppSettingErrors.KeyTooLong(id.Value.Length));

            if (string.IsNullOrWhiteSpace(valueJson))
                return Result.Failure<AppSetting>(AppSettingErrors.ValueNotSpecified);

            var setting = new AppSetting(id, valueJson.Trim());

            setting.AddDomainEvent(new AppSettingCreatedEvent(
                setting.Key,
                setting.ValueJson));

            return Result.Success(setting);
        }

        // به‌روزرسانی مقدار تنظیم — UpdatedAt بلافاصله به‌روز می‌شود
        public Result UpdateValue(string newValueJson)
        {
            if (string.IsNullOrWhiteSpace(newValueJson))
                return Result.Failure(AppSettingErrors.ValueNotSpecified);

            var trimmedValueJson = newValueJson.Trim();
            if (trimmedValueJson == ValueJson)
                return Result.Failure(AppSettingErrors.ValueUnchanged);

            var oldValueJson = ValueJson;
            ValueJson = trimmedValueJson;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new AppSettingValueChangedEvent(
                Key,
                oldValueJson,
                trimmedValueJson));

            return Result.Success();
        }
    }
}
