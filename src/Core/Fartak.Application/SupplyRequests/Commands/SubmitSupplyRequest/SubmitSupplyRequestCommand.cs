using System;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.SubmitSupplyRequest
{
    // ثبت نهایی پیش‌نویس — دکمهٔ «ثبت درخواست و ادامه»
    public sealed record SubmitSupplyRequestCommand(long RequestId, long FarmerId)
        : ICommand<SubmitSupplyRequestResult>;

    public sealed record SubmitSupplyRequestResult(long Id, string TrackingCode, DateTime SubmittedAtUtc);
}
