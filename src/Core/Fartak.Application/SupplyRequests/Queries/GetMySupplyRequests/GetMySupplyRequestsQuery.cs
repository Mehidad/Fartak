using Fartak.Application.Framework.Queries;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;

namespace Fartak.Application.SupplyRequests.Queries.GetMySupplyRequests
{
    // فهرست درخواست‌های نهادهٔ کشاورز جاری — FarmerId در Controller از claim توکن خوانده می‌شود
    public sealed record GetMySupplyRequestsQuery(
        long FarmerId,
        int PageNumber = 1,
        int PageSize = 10) : IQuery<Result<SupplyRequestListResult>>;
}
