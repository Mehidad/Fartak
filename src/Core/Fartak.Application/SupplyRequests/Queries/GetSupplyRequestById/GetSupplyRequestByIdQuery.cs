using Fartak.Application.Framework.Queries;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;

namespace Fartak.Application.SupplyRequests.Queries.GetSupplyRequestById
{
    // جزئیات یک درخواست نهاده — فقط صاحب درخواست
    public sealed record GetSupplyRequestByIdQuery(long RequestId, long FarmerId)
        : IQuery<Result<SupplyRequestDetailDto>>;
}
