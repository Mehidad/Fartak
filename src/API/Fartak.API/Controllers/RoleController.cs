using Fartak.Application.Role.Commands;
using Fartak.Application.Role.Queries.GetRoleById;
using Fartak.Application.Role.Queries.GetRolesQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // مدیریت نقش‌ها — فقط ادمین (ایجاد نقش جدید عملیات حساس است و نباید بدون احراز هویت باز باشد)
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RolesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ==========================================
        // Commands (نوشتن و تغییر داده)
        // ==========================================

        /// <summary>
        /// ایجاد یک نقش جدید
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
                return BadRequest(result.Error);

            // خروجی موفقیت معمولاً شناسه (Id) نقش ایجاد شده است
            return Ok(result.Value);
        }

        // اگر کامندهای Update، Delete، Activate و Deactivate را نوشته‌ای، اینجا اضافه می‌شوند:

        /*
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateRoleCommand command, CancellationToken cancellationToken)
        {
            // اگر نیاز بود ID را در کامند ست کنیم:
            // command = command with { Id = id }; 
            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteRoleCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : BadRequest(result.Errors);
        }

        [HttpPatch("{id:long}/activate")]
        public async Task<IActionResult> Activate(long id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ActivateRoleCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : BadRequest(result.Errors);
        }

        [HttpPatch("{id:long}/deactivate")]
        public async Task<IActionResult> Deactivate(long id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeactivateRoleCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : BadRequest(result.Errors);
        }
        */

        // ==========================================
        // Queries (خواندن داده)
        // ==========================================

        /// <summary>
        /// دریافت لیست نقش‌ها به همراه صفحه‌بندی
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetRolesQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);

            if (result.IsFailure)
                return BadRequest(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// دریافت جزئیات یک نقش بر اساس شناسه
        /// </summary>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetRoleByIdQuery(id), cancellationToken);

            if (result.IsFailure)
                return NotFound(result.Error); // برای GetById معمولاً NotFound مناسب‌تر است

            return Ok(result.Value);
        }
    }
}
