using Fartak.Application.Catalog.Queries.GetVarietiesByCropCode;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // کاتالوگ محصولات — کامبو «رقم گندم» فرم درخواست نهاده
    [Route("api/catalog")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "shared")]
    [Authorize] // همهٔ کاربران لاگین‌شده
    public class CatalogController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CatalogController(IMediator mediator) => _mediator = mediator;

        /// <summary>رقم‌های فعال یک محصول — پیش‌فرض گندم (wheat)</summary>
        [HttpGet("varieties")]
        public async Task<IActionResult> GetVarieties(CancellationToken ct,
            [FromQuery] string cropCode = "wheat")
        {
            var result = await _mediator.Send(new GetVarietiesByCropCodeQuery(cropCode), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }
    }
}
