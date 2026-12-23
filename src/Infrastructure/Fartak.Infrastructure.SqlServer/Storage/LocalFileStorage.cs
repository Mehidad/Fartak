using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;

namespace Fartak.Infrastructure.SqlServer.Storage
{
    // ذخیرهٔ محلی فایل روی دیسک — پیاده‌سازی فعلی IFileStorage
    //   ریشهٔ ذخیره از کلید FileStorage:Root در appsettings خوانده می‌شود (پیش‌فرض: uploads
    //   کنار پروژهٔ API)؛ ساختار ذخیره: {root}/uploads/{yyyy}/{MM}/{guid}.{ext}
    //   کلیدِ نسبی برگردانده می‌شود و در Attachment.FilePath نگه داشته می‌شود؛ آدرس عمومی فایل
    //   GET /api/files/{attachmentId} است (FilesController). مهاجرت بعدی به S3/MinIO فقط همین کلاس را عوض می‌کند.
    public sealed class LocalFileStorage : IFileStorage
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };
        private const int MaxFileNameExtensionLength = 10;

        private readonly string _root;

        public LocalFileStorage(string? root)
        {
            // مسیر نسبی نسبت به پوشهٔ کاری پروسه (پروژهٔ API هنگام dotnet run)
            var baseRoot = string.IsNullOrWhiteSpace(root)
                ? "uploads"
                : root.Trim();

            _root = Path.IsPathRooted(baseRoot)
                ? baseRoot
                : Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), baseRoot));
        }

        public string Root => _root;

        public async Task<Result<string>> SaveAsync(string fileName, string contentType, byte[] content, CancellationToken ct)
        {
            if (content is null || content.Length == 0)
                return Result.Failure<string>(Error.Create(
                    "Storage.EmptyContent",
                    "محتوای فایل برای ذخیره خالی است."));

            var extension = ResolveExtension(fileName);
            if (extension is null)
                return Result.Failure<string>(Error.Create(
                    "Storage.UnsupportedExtension",
                    "پسوند فایل پذیرفته نیست (jpg، jpeg، png، webp، pdf)."));

            try
            {
                var relativeKey = Path.Combine(
                    "uploads",
                    DateTime.UtcNow.Year.ToString(),
                    DateTime.UtcNow.Month.ToString("00"),
                    $"{Guid.NewGuid():N}{extension}");

                var fullPath = SafeResolve(relativeKey);
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

                await File.WriteAllBytesAsync(fullPath, content, ct);
                return Result.Success(ToRelativeKey(relativeKey));
            }
            catch (IOException ex)
            {
                return Result.Failure<string>(Error.Create(
                    "Storage.WriteFailed",
                    "ذخیرهٔ فایل روی دیسک ناموفق بود.",
                    new System.Collections.Generic.Dictionary<string, object> { ["Reason"] = ex.Message }));
            }
        }

        public async Task<Result<byte[]>> ReadAsync(string storageKey, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
                return Result.Failure<byte[]>(Error.Create(
                    "Storage.EmptyKey",
                    "کلید فایل ارسال نشده است."));

            var fullPath = SafeResolve(storageKey);
            if (!File.Exists(fullPath))
                return Result.Failure<byte[]>(Error.Create(
                    "Storage.FileNotFound",
                    "فایل روی دیسک یافت نشد."));

            try
            {
                return Result.Success(await File.ReadAllBytesAsync(fullPath, ct));
            }
            catch (IOException ex)
            {
                return Result.Failure<byte[]>(Error.Create(
                    "Storage.ReadFailed",
                    "خواندن فایل از دیسک ناموفق بود.",
                    new System.Collections.Generic.Dictionary<string, object> { ["Reason"] = ex.Message }));
            }
        }

        // جلوگیری از Path Traversal — کلید باید داخل ریشهٔ ذخیره بماند
        private string SafeResolve(string relativeKey)
        {
            var normalized = relativeKey
                .Replace('\\', '/')
                .TrimStart('/')
                .Replace("../", string.Empty);

            var fullPath = Path.GetFullPath(Path.Combine(_root, normalized));
            var fullRoot = Path.GetFullPath(_root);

            return fullPath.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase)
                ? fullPath
                : throw new UnauthorizedAccessException("کلید فایل خارج از ریشهٔ ذخیره‌سازی است.");
        }

        private static string ToRelativeKey(string relativeKey) => relativeKey.Replace('\\', '/');

        private static string? ResolveExtension(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return ".jpg"; // عکس بدون نام — پیش‌فرض jpg

            var extension = Path.GetExtension(fileName.Trim()).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || extension.Length > MaxFileNameExtensionLength)
                return null;

            return AllowedExtensions.Contains(extension) ? extension : null;
        }
    }
}
