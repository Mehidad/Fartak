using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Attachment
{
    // شناسه یک ردیف از جدول attachments (پیوست‌های عمومی)
    public sealed record AttachmentId
    {
        public long Value { get; }

        private AttachmentId(long value) => Value = value;

        public static AttachmentId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "AttachmentId must be positive.");
            return new AttachmentId(value);
        }

        public static AttachmentId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
