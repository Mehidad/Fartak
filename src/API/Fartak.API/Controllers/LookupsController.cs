using Fartak.Application.Lookups.Queries.GetLookupsByDomain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // فهرست‌های پایهٔ سیستم — کامبوهای فرم درخواست نهاده و سایر فرم‌ها
    [Route("api/lookups")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "shared")]
    [Authorize] // همهٔ کاربران لاگین‌شده
    public class LookupsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LookupsController(IMediator mediator) => _mediator = mediator;

        /// <summary>مقادیر فعال یک دامنهٔ فهرست — مثل land_ownership، soil_test_status، water_source، water_access، irrigation_type، supply_need_type، expert_specialization</summary>
        [HttpGet]
        public async Task<IActionResult> GetByDomain([FromQuery] string domain, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetLookupsByDomainQuery(domain), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }
    }
}
