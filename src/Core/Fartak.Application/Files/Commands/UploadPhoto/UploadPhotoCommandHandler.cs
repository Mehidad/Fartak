using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Attachment;
using Fartak.Domain.Framework;
using Fartak.Domain.User;
using MediatR;

namespace Fartak.Application.Files.Commands.UploadPhoto
{
    public sealed class UploadPhotoCommandHandler
        : IRequestHandler<UploadPhotoCommand, Result<UploadPhotoResult>>
    {
        public const long MaxPhotoBytes = 5 * 1024 * 1024; // حداکثر ۵ مگابایت

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IFileStorage _fileStorage;
        private readonly IApplicationDbContext _context;
        private readonly IIdGenerator<long> _idGenerator;

        public UploadPhotoCommandHandler(
            IFileStorage fileStorage,
            IApplicationDbContext context,
            IIdGenerator<long> idGenerator)
        {
            _fileStorage = fileStorage;
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task<Result<UploadPhotoResult>> Handle(UploadPhotoCommand request, CancellationToken ct)
        {
            if (request.Content is null || request.Content.Length == 0)
                return Result.Failure<UploadPhotoResult>(PhotoErrors.EmptyFile);

            if (request.Content.Length > MaxPhotoBytes)
                return Result.Failure<UploadPhotoResult>(PhotoErrors.TooLarge(MaxPhotoBytes));

            var fileName = string.IsNullOrWhiteSpace(request.FileName) ? "photo" : request.FileName.Trim();
            var extension = GetExtension(fileName, request.ContentType);
            if (extension is null)
                return Result.Failure<UploadPhotoResult>(PhotoErrors.UnsupportedType(fileName));

            var saveResult = await _fileStorage.SaveAsync(fileName, request.ContentType, request.Content, ct);
            if (saveResult.IsFailure)
                return Result.Failure<UploadPhotoResult>(saveResult.Error);

            var attachmentId = AttachmentId.From(_idGenerator.GetId());
            var creation = Fartak.Domain.Attachment.Attachment.Create(
                attachmentId,
                entityType: Fartak.Domain.Attachment.Attachment.UnlinkedEntityType,
                // تا پیوند خوردن به موجودیت نهایی، entityId خودِ پیوست است (قید entityId>0 تجمع)
                entityId: attachmentId.Value,
                filePath: saveResult.Value,
                originalName: fileName,
                mimeType: request.ContentType,
                sizeBytes: request.Content.Length,
                gps: null,
                takenAtUtc: null,
                uploadedBy: UserId.From(request.UploadedByUserId));
            if (creation.IsFailure)
                return Result.Failure<UploadPhotoResult>(creation.Error);

            await _context.Set<Fartak.Domain.Attachment.Attachment>().AddAsync(creation.Value, ct);

            return Result.Success(new UploadPhotoResult(
                attachmentId.Value,
                FileUrl.For(attachmentId.Value)));
        }

        private static string? GetExtension(string fileName, string? contentType)
        {
            var extension = System.IO.Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) && !string.IsNullOrWhiteSpace(contentType))
            {
                extension = contentType.Trim().ToLowerInvariant() switch
                {
                    "image/jpeg" => ".jpg",
                    "image/png" => ".png",
                    "image/webp" => ".webp",
                    _ => null
                };
            }

            return AllowedExtensions.Contains(extension) ? extension : null;
        }
    }

    // خطاهای بارگذاری عکس — پاسخ 400 با بدنهٔ { code, message }
    public static class PhotoErrors
    {
        public static Error EmptyFile => Error.Create(
            "Upload.EmptyFile",
            "فایل عکس ارسال نشده است یا خالی است.");

        public static Error TooLarge(long maxBytes) => Error.Create(
            "Upload.TooLarge",
            $"حجم عکس بیش از حد مجاز است (حداکثر {maxBytes / (1024 * 1024)} مگابایت).",
            new System.Collections.Generic.Dictionary<string, object> { ["MaxBytes"] = maxBytes });

        public static Error UnsupportedType(string fileName) => Error.Create(
            "Upload.UnsupportedType",
            "فقط فایل‌های تصویری jpg، jpeg، png و webp پذیرفته می‌شود.",
            new System.Collections.Generic.Dictionary<string, object> { ["FileName"] = fileName });
    }
}
