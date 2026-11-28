using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // به‌روزرسانی خریدار لات
    public sealed record SaleBuyerSetEvent(
        long saleId,
        string? oldBuyerTitle,
        string? newBuyerTitle) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
