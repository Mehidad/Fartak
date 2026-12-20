using Fartak.Application.Users.Commands.AssignRole;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    [Route("api/users")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize(Roles = "Admin")]   // فقط ادمین حق نقش‌دادن دارد — از claim توکن می‌آید
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator) => _mediator = mediator;

        /// <summary>تخصیص نقش به کاربر (فقط ادمین) — roleIdها: Farmer=1، Expert=2، Mentor=3، Admin=4</summary>
        [HttpPut("{id:long}/role")]
        public async Task<IActionResult> AssignRole(long id, [FromBody] AssignRoleRequest request, CancellationToken ct)
        {
            var result = await _mediator.Send(new AssignRoleCommand(id, request.RoleId), ct);

            return result.IsSuccess
                ? Ok(new { message = "نقش کاربر به‌روزرسانی شد" })
                : BadRequest(result.Error);
        }
    }

    public sealed record AssignRoleRequest(long RoleId);
}
