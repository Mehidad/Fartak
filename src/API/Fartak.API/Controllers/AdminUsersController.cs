using Fartak.Application.Users.Queries.SearchUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // جستجوی کاربران توسط ادمین — گام اول «تعریف کارشناس»:
    //   ۱) کارشناس با OTP ثبت‌نام می‌کند (مثل بقیهٔ کاربران)
    //   ۲) ادمین کاربر را اینجا با نام یا موبایل می‌یابد (HasExpertProfile وضعیت پروفایل را نشان می‌دهد)
    //   ۳) ادمین نقش Expert را می‌دهد: PUT /api/users/{id}/role با بدنه { "roleId": 2 }
    //   ۴) ادمین پروفایل کارشناس را ثبت می‌کند: PUT /api/admin/experts/{userId}
    //      (تخصص‌ها، مکان مبنای کار، امتیاز، ظرفیت و اجازهٔ فعالیت/isActive)
    [Route("api/admin/users")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminUsersController(IMediator mediator) => _mediator = mediator;

        /// <summary>جستجوی کاربران بر اساس بخشی از نام یا موبایل + فیلتر اختیاری نقش (صفحه‌بندی‌شده)</summary>
        [HttpGet]
        public async Task<IActionResult> Search(CancellationToken ct,
            [FromQuery] string? search = null,
            [FromQuery] long? roleId = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(
                new SearchUsersQuery(search, roleId, pageNumber, pageSize), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }
    }
}
