using System.Security.Claims;
using Fartak.Application.Notifications.Queries.GetMyNotifications;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // اعلان‌های درون‌برنامه‌ای — برای همهٔ کاربران لاگین‌شده
    // (مثلاً برای ادمین: «درخواست نهاده SR-… تخصیص یافت» یا «نیازمند تخصیص دستی»)
    [Route("api/notifications")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "shared")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NotificationsController(IMediator mediator) => _mediator = mediator;

        /// <summary>اعلان‌های کاربر جاری (صفحه‌بندی‌شده، جدیدترین اول)</summary>
        [HttpGet("my")]
        public async Task<IActionResult> My(CancellationToken ct,
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetUserId();
            if (userId is null)
                return Unauthorized();

            var result = await _mediator.Send(
                new GetMyNotificationsQuery(userId.Value, pageNumber, pageSize), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        // شناسهٔ کاربر از claim توکن — sub هنگام خواندن به ClaimTypes.NameIdentifier نگاشت می‌شود
        private long? GetUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return long.TryParse(value, out var id) ? id : null;
        }
    }
}
