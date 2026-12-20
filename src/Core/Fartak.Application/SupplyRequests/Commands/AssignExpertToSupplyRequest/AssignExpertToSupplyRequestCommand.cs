using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.AssignExpertToSupplyRequest
{
    // تخصیص دستی کارشناس توسط ادمین (یا تغییر کارشناس فعلی) — مشابه مچ خودکار؛
    // فقط برای درخواست‌های ثبت‌شده و لغونشده؛ ظرفیت و فعال‌بودن کارشناس در سرویس تخصیص چک می‌شود.
    public sealed record AssignExpertToSupplyRequestCommand(long RequestId, long ExpertUserId, string? Note)
        : ICommand<AssignExpertToSupplyRequestResult>;

    public sealed record AssignExpertToSupplyRequestResult(long RequestId, long ExpertUserId);
}
