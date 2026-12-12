using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.CancelSupplyRequest
{
    // لغو درخواست نهاده توسط کشاورز
    public sealed record CancelSupplyRequestCommand(long RequestId, long FarmerId) : ICommand;
}
