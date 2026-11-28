using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Reminder
{
    // شناسه یک ردیف از جدول reminders (یادآور خودکار — جداگانه برای کشاورز و کارشناس)
    public sealed record ReminderId
    {
        public long Value { get; }

        private ReminderId(long value) => Value = value;

        public static ReminderId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "ReminderId must be positive.");
            return new ReminderId(value);
        }

        public static ReminderId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
