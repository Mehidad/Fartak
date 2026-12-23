using Fartak.Application.Framework.Queries;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;

namespace Fartak.Application.SupplyRequests.Queries.GetExpertSupplyRequestDetail
{
    // جزئیات کامل پروندهٔ کارشناس (سند BACKEND_API پنل کارشناس، بخش ۱ — ضروری)
    // همهٔ فیلدهای آیتم لیست + کد ملی، نام مزرعه، نوع محصول، تاریخ کاشت، مختصات،
    // nextVisitAtUtc و عکس‌های پرونده.
    public sealed record GetExpertSupplyRequestDetailQuery(
        long ExpertUserId,
        long RequestId) : IQuery<Result<ExpertSupplyRequestDetailDto>>;
}
