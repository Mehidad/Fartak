using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Settlement.Events
{
    // ثبت پرداخت نهایی تسویه به کشاورز
    public sealed record SettlementMarkedSettledEvent(
        long settlementId,
        long caseId,
        long farmerShareRial,
        DateTime settledAt) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
