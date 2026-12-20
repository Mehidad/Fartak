using System;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest.Events
{
    // ثبت نهایی درخواست نهاده توسط کشاورز (پس از زدن «ثبت درخواست و ادامه»)
    public sealed record SupplyRequestSubmittedEvent(
        long supplyRequestId,
        long farmerId,
        string trackingCode,
        DateTime submittedAt) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
