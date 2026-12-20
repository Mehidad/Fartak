using Fartak.Application.Experts.Commands.UpdateExpertProfile;
using Fartak.Application.Experts.Queries.GetExpertById;
using Fartak.Application.Experts.Queries.GetExperts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // مدیریت کارشناس‌ها توسط ادمین — «ثبت کارشناس و تعیین تخصص» از همین مسیر انجام می‌شود:
    //   ۱) کارشناس با OTP ثبت‌نام می‌کند (مثل بقیه کاربران) — جستجوی کاربر: GET /api/admin/users?search=
    //   ۲) ادمین نقش Expert را به او تخصیص می‌دهد (PUT /api/users/{id}/role با roleId=2)
    //   ۳) ادمین با PUT /api/admin/experts/{userId} تخصص‌ها، مکان، امتیاز و ظرفیت او را ثبت/ویرایش می‌کند
    //   ۴) فرم ویرایش با GET /api/admin/experts/{userId} پیش‌پر می‌شود
    // تخصص‌ها از دامنهٔ expert_specialization جدول lookups خوانده می‌شوند (ادمین‌پذیر).
    [Route("api/admin/experts")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize(Roles = "Admin")]
    public class AdminExpertsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminExpertsController(IMediator mediator) => _mediator = mediator;

        /// <summary>فهرست کارشناس‌ها به‌همراه تخصص‌ها، امتیاز، ظرفیت و تعداد پروندهٔ فعال</summary>
        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetExpertsQuery(), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        /// <summary>جزئیات یک کارشناس برای پیش‌پر کردن فرم ویرایش — خطا اگر کاربر نباشد یا نقش Expert نداشته باشد</summary>
        [HttpGet("{userId:long}")]
        public async Task<IActionResult> GetOne(long userId, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetExpertByIdQuery(userId), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        /// <summary>ثبت/ویرایش پروفایل کارشناس (upsert) — تخصص‌ها، مکان مبنای کار، امتیاز، ظرفیت و وضعیت فعال</summary>
        [HttpPut("{userId:long}")]
        public async Task<IActionResult> UpdateProfile(
            long userId, [FromBody] UpdateExpertProfileRequest request, CancellationToken ct)
        {
            var result = await _mediator.Send(new UpdateExpertProfileCommand(
                userId,
                request.Specialty,
                request.SpecializationLookupIds,
                request.Latitude,
                request.Longitude,
                request.Score,
                request.MaxActiveCases,
                request.MaxDailyVisits,
                request.IsActive), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }
    }

    // هر فیلد تهی یعنی «بدون تغییر» — Specialty = "" یعنی پاک‌کردن تخصص متنی؛ SpecializationLookupIds = [] یعنی پاک‌کردن همهٔ تخصص‌ها
    public sealed record UpdateExpertProfileRequest(
        string? Specialty,
        List<long>? SpecializationLookupIds,
        decimal? Latitude,
        decimal? Longitude,
        decimal? Score,
        int? MaxActiveCases,
        int? MaxDailyVisits,
        bool? IsActive);
}
