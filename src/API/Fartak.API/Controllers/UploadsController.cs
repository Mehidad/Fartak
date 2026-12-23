using System;
using System.Security.Claims;
using System.Threading;
using Fartak.Application.Files.Commands.UploadPhoto;
using Fartak.Domain.Framework;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // بارگذاری عکس (سند BACKEND_API پنل کارشناس، بخش ۳ — پیشنهادی، ترجیحی)
    // POST /api/uploads/photos با multipart/form-data فیلد file → خروجی { id, url }
    // هر کاربر لاگین‌شده‌ای می‌تواند بارگذاری کند (فعلاً پنل کارشناس؛ بعداً کشاورز هم).
    [Route("api/uploads")]
    [ApiController]
    public class UploadsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UploadsController(IMediator mediator) => _mediator = mediator;

        /// <summary>بارگذاری عکس — multipart/form-data با فیلد file؛ خروجی { id, url }</summary>
        [HttpPost("photos")]
        [Authorize]
        [RequestSizeLimit(6_000_000)]
        [ProducesResponseType(typeof(UploadPhotoResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> UploadPhoto(IFormFile? file, CancellationToken ct)
        {
            var userId = GetUserId();
            if (userId is null)
                return Unauthorized();

            if (file is null || file.Length == 0)
                return BadRequest(Error.Create(
                    "Upload.EmptyFile",
                    "فایل عکس ارسال نشده است یا خالی است."));

            byte[] content;
            using (var stream = file.OpenReadStream())
            using (var memory = new MemoryStream())
            {
                await stream.CopyToAsync(memory, ct);
                content = memory.ToArray();
            }

            var result = await _mediator.Send(new UploadPhotoCommand(
                userId.Value,
                file.FileName ?? string.Empty,
                file.ContentType,
                content), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        private long? GetUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return long.TryParse(value, out var id) ? id : null;
        }
    }
}
