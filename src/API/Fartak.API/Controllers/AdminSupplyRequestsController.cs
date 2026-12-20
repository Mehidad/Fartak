using Fartak.Application.SupplyRequests.Commands.AssignExpertToSupplyRequest;
using Fartak.Application.SupplyRequests.Queries.GetAdminSupplyRequests;
using Fartak.Application.SupplyRequests.Queries.GetExpertCandidates;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // پنل ادمین — مدیریت فرایند تخصیص کارشناس به درخواست‌های نهاده:
    //   ۱) فهرست همهٔ درخواست‌ها (با فیلتر وضعیت: submitted = منتظر تخصیص، assigned = تخصیص‌یافته)
    //   ۲) مشاهدهٔ کاندیدهای رتبه‌بندی‌شدهٔ یک درخواست (تفکیک فاکتورهای مچ برای شفافیت)
    //   ۳) تخصیص دستی / تغییر کارشناس — اگر مچ خودکار به هر دلیلی درست عمل نکرد
    [Route("api/admin/supply-requests")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize(Roles = "Admin")]
    public class AdminSupplyRequestsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminSupplyRequestsController(IMediator mediator) => _mediator = mediator;

        /// <summary>فهرست همهٔ درخواست‌های نهاده (صفحه‌بندی‌شده) — statusCode اختیاری: draft/submitted/assigned/...</summary>
        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct,
            [FromQuery] string? statusCode,
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(
                new GetAdminSupplyRequestsQuery(statusCode, pageNumber, pageSize), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        /// <summary>کاندیدهای کارشناس برای یک درخواست — مرتب‌شده بر اساس امتیاز مچ (تخصص > امتیاز > فاصله)</summary>
        [HttpGet("{id:long}/expert-candidates")]
        public async Task<IActionResult> ExpertCandidates(long id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetExpertCandidatesQuery(id), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        /// <summary>تخصیص دستی کارشناس به درخواست (یا تغییر کارشناس فعلی) — اعلان و پیامک مثل مچ خودکار ارسال می‌شود</summary>
        [HttpPost("{id:long}/assign-expert")]
        public async Task<IActionResult> AssignExpert(
            long id, [FromBody] AssignExpertRequest request, CancellationToken ct)
        {
            var result = await _mediator.Send(
                new AssignExpertToSupplyRequestCommand(id, request.ExpertUserId, request.Note), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }
    }

    public sealed record AssignExpertRequest(long ExpertUserId, string? Note);
}
