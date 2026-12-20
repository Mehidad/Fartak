using Fartak.Application.Framework.Queries;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;

namespace Fartak.Application.SupplyRequests.Queries.GetAdminSupplyRequests
{
    // فهرست درخواست‌های نهاده برای پنل ادمین — با فیلتر اختیاری کد وضعیت
    // (مثلاً statusCode=submitted یعنی «منتظر تخصیص دستی»، statusCode=assigned یعنی «تخصیص‌یافته»)
    public sealed record GetAdminSupplyRequestsQuery(
        string? StatusCode,
        int PageNumber = 1,
        int PageSize = 20) : IQuery<Result<AdminSupplyRequestListResult>>;
}
