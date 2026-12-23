using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.Files.Commands.UploadPhoto
{
    // بارگذاری عکس (سند BACKEND_API پنل کارشناس، بخش ۳ — پیشنهادی، ترجیحی)
    // کنترلر فایل multipart را می‌خواند و بایت‌ها را اینجا می‌فرستد؛ خروجی { id, url } است.
    // پیوست با entity_type=upload ذخیره می‌شود و هنگام ثبت گزارش بازدید با LinkToEntity
    // به همان گزارش پیوند می‌خورد.
    public sealed record UploadPhotoCommand(
        long UploadedByUserId,
        string FileName,
        string? ContentType,
        byte[] Content) : ICommand<UploadPhotoResult>;

    public sealed record UploadPhotoResult(long Id, string Url);
}
