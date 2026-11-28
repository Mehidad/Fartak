using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // به‌روزرسانی قیمت هر کیلوگرم لات
    public sealed record SalePricingUpdatedEvent(
        long saleId,
        long? oldPricePerKgRial,
        long? newPricePerKgRial,
        long? totalRial) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
