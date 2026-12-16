using Fartak.Application.Framework.Queries;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;

namespace Fartak.Application.SupplyRequests.Queries.GetExpertSupplyRequests
{
    // «پرونده‌های من» در پنل کارشناس — درخواست‌های نهاده‌ای که به کارشناس جاری تخصیص یافته‌اند
    public sealed record GetExpertSupplyRequestsQuery(
        long ExpertUserId,
        int PageNumber = 1,
        int PageSize = 10) : IQuery<Result<ExpertSupplyRequestListResult>>;
}
