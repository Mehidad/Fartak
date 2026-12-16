using Fartak.Application.Framework.Queries;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;

namespace Fartak.Application.SupplyRequests.Queries.GetExpertCandidates
{
    // کاندیدهای کارشناس برای یک درخواست نهاده — رتبه‌بندی‌شده بر اساس امتیاز مچ؛
    // پنل ادمین برای «تخصیص دستی» از همین فهرست استفاده می‌کند (شفافیت: هر فاکتور جدا نمایش داده می‌شود)
    public sealed record GetExpertCandidatesQuery(long RequestId)
        : IQuery<Result<ExpertCandidatesResult>>;
}
