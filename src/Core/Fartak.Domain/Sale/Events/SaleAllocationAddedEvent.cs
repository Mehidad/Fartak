using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // تخصیص سهم پرونده از فروش تجمیعی
    public sealed record SaleAllocationAddedEvent(
        long saleId,
        long saleAllocationId,
        long caseId,
        decimal allocatedKg,
        long? allocatedRial,
        string? note) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
