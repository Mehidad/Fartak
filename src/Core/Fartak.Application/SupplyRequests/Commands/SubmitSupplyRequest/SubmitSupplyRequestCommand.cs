using System;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.SubmitSupplyRequest
{
    // ثبت نهایی پیش‌نویس — دکمهٔ «ثبت درخواست و ادامه»
    // پس از ثبت موفق، مچ خودکار کارشناس انجام می‌شود (تخصص > امتیاز > فاصله)؛
    // اگر کارشناس مناسبی نبود، AssignedExpertUserId تهی است و ادمین اعلان تخصیص دستی می‌گیرد.
    public sealed record SubmitSupplyRequestCommand(long RequestId, long FarmerId)
        : ICommand<SubmitSupplyRequestResult>;

    public sealed record SubmitSupplyRequestResult(
        long Id, string TrackingCode, DateTime SubmittedAtUtc, long? AssignedExpertUserId = null);
}
