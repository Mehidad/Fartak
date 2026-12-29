using System.Threading;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Application.Contract
{
    // زیرساخت ذخیرهٔ فایل (عکس بازدید، پیوست‌ها و ...)
    // پیاده‌سازی فعلی: ذخیرهٔ محلی روی دیسک (LocalFileStorage) — کلید نسبی برگردانده می‌شود
    // و آدرس عمومی فایل از طریق GET /api/files/{attachmentId} سرو می‌شود.
    public interface IFileStorage
    {
        // ذخیرهٔ فایل و برگرداندن کلید نسبی ذخیره‌سازی (مثل uploads/2026/12/abc.jpg)
        Task<Result<string>> SaveAsync(string fileName, string contentType, byte[] content, CancellationToken ct);

        // خواندن محتوای فایل با کلید نسبی ذخیره‌شده در Attachment.FilePath
        Task<Result<byte[]>> ReadAsync(string storageKey, CancellationToken ct);
    }
}
