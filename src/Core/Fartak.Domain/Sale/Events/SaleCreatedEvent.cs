using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // ثبت فروش تجمیعی جدید (PHASE-2)
    public sealed record SaleCreatedEvent(
        long saleId,
        string lotCode,
        string? buyerTitle,
        DateTime soldAt,
        long? pricePerKgRial,
        long? totalRial,
        string? gradeTitle,
        string? note) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
