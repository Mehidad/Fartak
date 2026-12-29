using System;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.RescheduleExpertVisit
{
    // تغییر زمان بازدید پیش‌رو (سند BACKEND_API پنل کارشناس، بخش ۴ — پیشنهادی)
    // فقط زمان جابه‌جا می‌شود؛ اگر وضعیت پرونده هنوز «assigned» باشد به «visit_scheduled» می‌رود
    // و اعلان «تغییر زمان بازدید» به کشاورز می‌رود.
    public sealed record RescheduleExpertVisitCommand(
        long ExpertUserId,
        long RequestId,
        DateTime ScheduledAtUtc) : ICommand<RescheduleExpertVisitResult>;

    public sealed record RescheduleExpertVisitResult(
        long RequestId,
        DateTime? NextVisitAtUtc,
        string? StatusCode,
        string? StatusTitle);
}
