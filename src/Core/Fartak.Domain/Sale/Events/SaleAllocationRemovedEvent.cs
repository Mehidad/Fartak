using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // حذف تخصیص پرونده از فروش تجمیعی
    public sealed record SaleAllocationRemovedEvent(
        long saleId,
        long saleAllocationId,
        long caseId) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
