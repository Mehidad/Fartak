using System.Security.Claims;
using Fartak.Application.SupplyRequests.Commands.RecordExpertVisitReport;
using Fartak.Application.SupplyRequests.Commands.RescheduleExpertVisit;
using Fartak.Application.SupplyRequests.Queries.GetExpertSupplyRequestDetail;
using Fartak.Application.SupplyRequests.Queries.GetExpertSupplyRequests;
using Fartak.Domain.Framework;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // پنل کارشناس — پرونده‌های تخصیص‌یافته به کارشناس جاری + جریان ثبت بازدید مزرعه
    // (سند BACKEND_API پنل کارشناس — GET جزئیات، POST گزارش بازدید، PATCH تغییر زمان بازدید)
    [Route("api/experts")]
    [ApiController]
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

        /// <summary>جزئیات کامل پرونده — فقط کارشناس تخصیص‌یافته؛ پروندهٔ ناموجود یا دیگران ۴۰۴ می‌دهد</summary>
        [HttpGet("me/requests/{id:long}")]
        [Authorize(Roles = "Expert")]
        public async Task<IActionResult> RequestDetail(long id, CancellationToken ct)
        {
            var expertUserId = GetExpertUserId();
            if (expertUserId is null)
                return Unauthorized();

            var result = await _mediator.Send(
                new GetExpertSupplyRequestDetailQuery(expertUserId.Value, id), ct);

            if (result.IsSuccess)
                return Ok(result.Value);

            // طبق سند BACKEND_API: پروندهٔ ناموجود یا متعلق به کارشناس دیگر → ۴۰۴
            return IsNotFound(result.Error)
                ? NotFound(result.Error)
                : BadRequest(result.Error);
        }

        /// <summary>ثبت گزارش بازدید مزرعه — وضعیت پرونده به «تکمیل گزارش» می‌رود و زمان بازدید بعدی ثبت می‌شود</summary>
        [HttpPost("me/requests/{id:long}/visits")]
        [Authorize(Roles = "Expert")]
        [RequestSizeLimit(30_000_000)]
        public async Task<IActionResult> RecordVisit(long id, CancellationToken ct,
            [FromBody] RecordVisitReportBody body)
        {
            var expertUserId = GetExpertUserId();
            if (expertUserId is null)
                return Unauthorized();

            if (body is null)
                return BadRequest(Error.Create(
                    "Visit.EmptyBody",
                    "بدنهٔ درخواست ارسال نشده است."));

            var command = new RecordExpertVisitReportCommand(
                expertUserId.Value,
                id,
                body.scheduledAtUtc,
                body.visitKind ?? "in_person",
                body.growthStageCode,
                body.growthStageTitle,
                body.statusNotes,
                body.visitNeedKeys,
                body.reviewNotes,
                body.checklistItems?
                    .Select(i => new ExpertVisitChecklistItemInput(i.key, i.@checked, i.condition))
                    .ToList(),
                body.checklistNotes,
                body.photos?
                    .Select(p => new ExpertVisitPhotoInput(p.fileName, p.contentType, p.dataBase64, p.url))
                    .ToList());

            var result = await _mediator.Send(command, ct);

            if (result.IsSuccess)
                return Ok(result.Value);

            return IsNotFound(result.Error)
                ? NotFound(result.Error)
                : BadRequest(result.Error);
        }

        /// <summary>تغییر زمان بازدید پیش‌رو — اعلان «تغییر زمان بازدید» به کشاورز می‌رود</summary>
        [HttpPatch("me/requests/{id:long}/visit-schedule")]
        [Authorize(Roles = "Expert")]
        public async Task<IActionResult> RescheduleVisit(long id, CancellationToken ct,
            [FromBody] RescheduleVisitBody body)
        {
            var expertUserId = GetExpertUserId();
            if (expertUserId is null)
                return Unauthorized();

            if (body is null)
                return BadRequest(Error.Create(
                    "Visit.EmptyBody",
                    "بدنهٔ درخواست ارسال نشده است."));

            var result = await _mediator.Send(
                new RescheduleExpertVisitCommand(expertUserId.Value, id, body.scheduledAtUtc), ct);

            if (result.IsSuccess)
                return Ok(result.Value);

            return IsNotFound(result.Error)
                ? NotFound(result.Error)
                : BadRequest(result.Error);
        }

        // بدنهٔ POST /visits — نام فیلدها دقیقاً مطابق سند BACKEND_API (camelCase)
        public sealed record VisitChecklistItemBody(string key, bool @checked, string? condition);
        public sealed record VisitPhotoBody(string? fileName, string? contentType, string? dataBase64, string? url);
        public sealed record RecordVisitReportBody(
            string? growthStageCode,
            string? growthStageTitle,
            string? statusNotes,
            DateTime scheduledAtUtc,
            string? visitKind,
            string[]? visitNeedKeys,
            string? reviewNotes,
            VisitChecklistItemBody[]? checklistItems,
            string? checklistNotes,
            VisitPhotoBody[]? photos);

        public sealed record RescheduleVisitBody(DateTime scheduledAtUtc);

        // ۴۰۴ فقط برای «پروندهٔ ناموجود / متعلق به کارشناس دیگر» — بقیه خطاها ۴۰۰ می‌مانند
        private static bool IsNotFound(Error error) =>
            error.Code == "SupplyRequest.NotFound";

        // شناسهٔ کاربر از claim توکن — sub هنگام خواندن به ClaimTypes.NameIdentifier نگاشت می‌شود
        private long? GetExpertUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return long.TryParse(value, out var id) ? id : null;
        }
    }
}
