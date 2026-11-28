using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Settlement.Events
{
    // ثبت تسویهٔ جدید برای پرونده (PHASE-2)
    public sealed record SettlementCreatedEvent(
        long settlementId,
        long caseId,
        long grossSaleRial,
        long totalCostsRial,
        long commissionRial,
        long farmerShareRial,
        long settlementTypeId,
        long statusId,
        long? createdBy) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
