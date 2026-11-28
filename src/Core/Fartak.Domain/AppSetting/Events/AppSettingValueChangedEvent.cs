using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.AppSetting.Events
{
    // تغییر مقدار تنظیم سراسری
    public sealed record AppSettingValueChangedEvent(
        string key,
        string oldValueJson,
        string newValueJson) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
