using Fartak.Application.Experts.Queries.GetExperts;
using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;

namespace Fartak.Application.Experts.Queries.GetExpertById
{
    // جزئیات یک کارشناس برای پیش‌پر کردن فرم ویرایش پنل ادمین — همان شکل آیتم فهرست کارشناس‌ها
    public sealed record GetExpertByIdQuery(long UserId)
        : IQuery<Result<ExpertListItemDto>>;
}
