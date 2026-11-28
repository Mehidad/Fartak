using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // به‌روزرسانی ناخالص فروش کل لات
    public sealed record SaleTotalUpdatedEvent(
        long saleId,
        long? oldTotalRial,
        long? newTotalRial) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
