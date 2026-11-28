using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Settlement.Events
{
    // بازمحاسبهٔ ارقام تسویه — خالص کشاورز در دامنه بازمحاسبه شد
    public sealed record SettlementRecalculatedEvent(
        long settlementId,
        long caseId,
        long oldGrossSaleRial,
        long oldTotalCostsRial,
        long oldCommissionRial,
        long oldFarmerShareRial,
        long newGrossSaleRial,
        long newTotalCostsRial,
        long newCommissionRial,
        long newFarmerShareRial) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
