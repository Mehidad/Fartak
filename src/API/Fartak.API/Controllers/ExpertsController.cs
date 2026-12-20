using System.Security.Claims;
using Fartak.Application.SupplyRequests.Queries.GetExpertSupplyRequests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // پنل کارشناس — پرونده‌های تخصیص‌یافته به کارشناس جاری
    // (گام بعدی: پذیرش پرونده، ثبت بازدید مزرعه و تکمیل چک‌لیست‌ها روی همین پرونده‌ها ساخته می‌شود)
    [Route("api/experts")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "expert")]
    public class ExpertsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExpertsController(IMediator mediator) => _mediator = mediator;

        /// <summary>پرونده‌های من — درخواست‌های نهاده‌ای که به کارشناس جاری تخصیص یافته‌اند (صفحه‌بندی‌شده)</summary>
        [HttpGet("me/requests")]
        [Authorize(Roles = "Expert")]
        public async Task<IActionResult> MyRequests(CancellationToken ct,
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var expertUserId = GetExpertUserId();
            if (expertUserId is null)
                return Unauthorized();

            var result = await _mediator.Send(
                new GetExpertSupplyRequestsQuery(expertUserId.Value, pageNumber, pageSize), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        // شناسهٔ کاربر از claim توکن — sub هنگام خواندن به ClaimTypes.NameIdentifier نگاشت می‌شود
        private long? GetExpertUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return long.TryParse(value, out var id) ? id : null;
        }
    }
}
