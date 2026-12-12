using System;
using System.Security.Claims;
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
    }
}
