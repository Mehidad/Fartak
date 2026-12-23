using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Files.Queries.GetFileContent;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // سرو کردن فایل‌های پیوست (عکس بازدید و ...) — آدرس عمومی: /api/files/{attachmentId}
    // آدرسی که در خروجی POST /api/uploads/photos و در جزئیات پروندهٔ کارشناس (photoUrls) برمی‌گردد.
    // ورود لازم است؛ فرانت آدرس را با هدر Authorization یا به‌صورت blob می‌خواند.
    [Route("api/files")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FilesController(IMediator mediator) => _mediator = mediator;

        /// <summary>خواندن محتوای فایل پیوست</summary>
        [HttpGet("{id:long}")]
        [Authorize]
        public async Task<IActionResult> GetFile(long id, CancellationToken ct)
        {
            // فقط کاربر لاگین‌شده — کنترل دسترسی سطح پرونده در endpointهای پرونده انجام می‌شود
            var _ = GetUserId();

            var result = await _mediator.Send(new GetFileContentQuery(id), ct);

            return result.IsSuccess
                ? File(result.Value.Content, result.Value.ContentType)
                : NotFound(result.Error);
        }

        private long? GetUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return long.TryParse(value, out var id) ? id : null;
        }
    }
}
