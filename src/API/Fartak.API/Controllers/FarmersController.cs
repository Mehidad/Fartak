using System;
using System.Security.Claims;
using Fartak.Application.Farmers.Commands;
using Fartak.Application.Farmers.Queries.GetFarmerSummary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // بخش ۱ فرم درخواست نهاده — اطلاعات از پیش پرشدهٔ کشاورز (فقط‌خواندنی در UI)
    [Route("api/farmers")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "farmer")]
    [Authorize(Roles = "Farmer")]
    public class FarmersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FarmersController(IMediator mediator) => _mediator = mediator;

        /// <summary>خلاصهٔ کشاورز جاری: نام، موبایل، کد ملی، استان/شهرستان — از users + farmer_profiles + regions</summary>
        [HttpGet("me/summary")]
        public async Task<IActionResult> GetSummary(CancellationToken ct)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");
            if (!long.TryParse(value, out var farmerId))
                return Unauthorized();

            var result = await _mediator.Send(new GetFarmerSummaryQuery(farmerId), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }
        /// <summary>ویرایش مشخصات هویتی کشاورز جاری — منبع واحد؛ فرم نهاده از همین می‌خواند</summary>
        [HttpPut("me/profile")]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateFarmerProfileRequest request, CancellationToken ct)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");
            if (!long.TryParse(value, out var farmerId))
                return Unauthorized();

            var result = await _mediator.Send(new UpdateFarmerProfileCommand(
                farmerId, request.FullName, request.NationalId,
                request.RegionId, request.Village, request.Address), ct);
            if (result.IsFailure)
                return BadRequest(result.Error);

            // پاسخ = خلاصه به‌روز — فرانت بدون GET دوم UI را تازه می‌کند
            var summary = await _mediator.Send(new GetFarmerSummaryQuery(farmerId), ct);
            return summary.IsSuccess ? Ok(summary.Value) : BadRequest(summary.Error);
        }

        public sealed record UpdateFarmerProfileRequest(
            string? FullName, string? NationalId, long? RegionId, string? Village, string? Address);
    }
}
