using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // اصلاح سهم وزنی/مبلغی تخصیص
    public sealed record SaleAllocationUpdatedEvent(
        long saleId,
        long saleAllocationId,
        long caseId,
        decimal oldAllocatedKg,
        decimal newAllocatedKg,
        long? allocatedRial) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
