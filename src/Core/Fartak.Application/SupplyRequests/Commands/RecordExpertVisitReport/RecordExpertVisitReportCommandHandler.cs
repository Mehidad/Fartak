using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.Files;
using Fartak.Domain.Attachment;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.Notification;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Commands.RecordExpertVisitReport
{
    public sealed class RecordExpertVisitReportCommandHandler
        : IRequestHandler<RecordExpertVisitReportCommand, Result<RecordExpertVisitReportResult>>
    {
        public const int MaxPhotoBytes = 3 * 1024 * 1024; // هر عکس حداکثر ۳ مگابایت
        public const int MaxPhotoCount = 5;

        private static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IApplicationDbContext _context;
        private readonly IIdGenerator<long> _idGenerator;
        private readonly IFileStorage _fileStorage;

        public RecordExpertVisitReportCommandHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IApplicationDbContext context,
            IIdGenerator<long> idGenerator,
            IFileStorage fileStorage)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _context = context;
            _idGenerator = idGenerator;
            _fileStorage = fileStorage;
        }

        public async Task<Result<RecordExpertVisitReportResult>> Handle(
            RecordExpertVisitReportCommand request, CancellationToken ct)
        {
            // ۱. پرونده باید موجود باشد و متعلق به کارشناس جاری باشد (طبق سند: در غیر این صورت ۴۰۴)
            var supplyRequest = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (supplyRequest is null ||
                supplyRequest.AssignedExpertId is null ||
                supplyRequest.AssignedExpertId.Value != request.ExpertUserId)
                return Result.Failure<RecordExpertVisitReportResult>(
                    SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. وضعیت «تکمیل گزارش» از جدول lookups — کد + عنوان هر دو در پاسخ برمی‌گردد
            var reportingRow = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .FirstOrDefaultAsync(l =>
                    l.Domain == SupplyRequestStatusLookup.Domain &&
                    l.Code == SupplyRequestStatusLookup.Reporting && l.IsActive, ct);
            if (reportingRow is null)
                return Result.Failure<RecordExpertVisitReportResult>(Error.Create(
                    "SupplyRequest.StatusLookupMissing",
                    $"وضعیت «{SupplyRequestStatusLookup.Reporting}» در جدول lookups یافت نشد — اسکریپت seed فهرست‌ها را اجرا کنید."));

            var expertId = UserId.From(request.ExpertUserId);
            var visitId = SupplyRequestVisitId.From(_idGenerator.GetId());

            // ۳. عکس‌ها را «قبل از» هر تغییر تجمع اعتبارسنجی و ذخیره می‌کنیم —
            // اگر عیبی در ورودی باشد، هیچ رکوردی در پرونده ثبت نمی‌شود (پاسخ ۴۰۰ بدون اثر جانبی)
            var photos = request.Photos ?? new List<ExpertVisitPhotoInput>();
            if (photos.Count > MaxPhotoCount)
                return Result.Failure<RecordExpertVisitReportResult>(SupplyRequestErrors.TooManyVisitPhotos(MaxPhotoCount));

            var savedPhotos = new List<PreparedPhoto>();
            foreach (var photo in photos)
            {
                var photoResult = await PreparePhotoAsync(photo, visitId.Value, expertId, ct);
                if (photoResult.IsFailure)
                    return Result.Failure<RecordExpertVisitReportResult>(photoResult.Error);
                savedPhotos.Add(photoResult.Value);
            }

            // ۴. ثبت گزارش در تجمع — زمان بازدید بعدی + گذار وضعیت به reporting
            var checklist = request.ChecklistItems?
                .Select(item => (
                    Id: SupplyRequestVisitChecklistItemId.From(_idGenerator.GetId()),
                    Key: item.Key,
                    Checked: item.Checked,
                    ConditionCode: item.ConditionCode))
                .ToList();

            var recordResult = supplyRequest.RecordVisitReport(
                visitId,
                LookupId.From(reportingRow.Id.Value),
                request.ScheduledAtUtc,
                request.VisitKind,
                request.GrowthStageCode,
                request.GrowthStageTitle,
                request.StatusNotes,
                SerializeVisitNeedKeys(request.VisitNeedKeys),
                request.ReviewNotes,
                request.ChecklistNotes,
                checklist);
            if (recordResult.IsFailure)
                return Result.Failure<RecordExpertVisitReportResult>(recordResult.Error);

            // ۵. رکورد عکس‌ها (base64) و پیوند عکس‌های بارگذاری‌شده به همین گزارش
            foreach (var prepared in savedPhotos)
            {
                if (prepared.NewAttachment is not null)
                {
                    await _context.Set<Attachment>().AddAsync(prepared.NewAttachment, ct);
                }
                else if (prepared.ExistingToLink is not null)
                {
                    var linkResult = prepared.ExistingToLink.LinkToEntity(
                        FileUrl.SupplyRequestVisitEntityType, visitId.Value);
                    if (linkResult.IsFailure)
                        return Result.Failure<RecordExpertVisitReportResult>(linkResult.Error);
                }
            }

            // ۶. اعلان «زمان بازدید ثبت شد» به کشاورز — اگر نوع اعلان در lookups نبود، بی‌سکوت رد می‌شود
            var notificationType = await SystemLookup.TryGetByCodeAsync(
                _context, SystemLookup.NotificationTypeDomain,
                SystemLookup.NotificationExpertVisitScheduled, ct);
            if (notificationType is not null)
            {
                var notificationResult = Notification.Create(
                    NotificationId.From(_idGenerator.GetId()),
                    supplyRequest.FarmerId,
                    notificationType,
                    title: "زمان بازدید ثبت شد",
                    body: $"کارشناس شما برای درخواست نهاده با کد رهگیری {supplyRequest.TrackingCode} زمان بازدید بعدی را ثبت کرد. جزئیات را در پنل کشاورز ببینید.",
                    caseId: null,
                    relatedEntityType: "SupplyRequest",
                    relatedEntityId: supplyRequest.Id.Value);
                if (notificationResult.IsSuccess)
                    await _context.Set<Notification>().AddAsync(notificationResult.Value, ct);
            }

            var visit = recordResult.Value;
            return Result.Success(new RecordExpertVisitReportResult(
                visit.Id.Value,
                supplyRequest.Id.Value,
                reportingRow.Code,
                reportingRow.Title,
                supplyRequest.NextVisitAtUtc,
                visit.VisitedAtUtc));
        }

        // نتیجهٔ آماده‌سازی یک عکس — یا رکورد پیوست تازه (base64) یا پیوستِ موجود برای پیوند (url)
        private sealed record PreparedPhoto(Attachment? NewAttachment, Attachment? ExistingToLink);

        // اعتبارسنجی و ذخیرهٔ عکس «قبل از» تغییر تجمع — بدون اثر جانبی روی پرونده
        private async Task<Result<PreparedPhoto>> PreparePhotoAsync(
            ExpertVisitPhotoInput photo, long visitId, UserId expertId, CancellationToken ct)
        {
            if (photo is null)
                return Result.Failure<PreparedPhoto>(SupplyRequestErrors.InvalidVisitPhoto());

            // شکل ۱ — بارگذاری مستقیم با base64: فایل در استوریج ذخیره می‌شود و رکورد پیوست تازه ساخته می‌شود
            if (!string.IsNullOrWhiteSpace(photo.DataBase64))
            {
                var extension = ResolveExtension(photo.FileName, photo.ContentType);
                if (extension is null)
                    return Result.Failure<PreparedPhoto>(SupplyRequestErrors.InvalidVisitPhoto());

                byte[] content;
                try
                {
                    content = Convert.FromBase64String(photo.DataBase64);
                }
                catch (FormatException)
                {
                    return Result.Failure<PreparedPhoto>(SupplyRequestErrors.InvalidVisitPhoto());
                }

                if (content.Length == 0)
                    return Result.Failure<PreparedPhoto>(SupplyRequestErrors.InvalidVisitPhoto());

                if (content.Length > MaxPhotoBytes)
                    return Result.Failure<PreparedPhoto>(SupplyRequestErrors.VisitPhotoTooLarge(
                        MaxPhotoBytes, photo.FileName ?? "photo"));

                var fileName = string.IsNullOrWhiteSpace(photo.FileName) ? $"photo{extension}" : photo.FileName.Trim();
                var saveResult = await _fileStorage.SaveAsync(fileName, photo.ContentType ?? MimeOf(extension), content, ct);
                if (saveResult.IsFailure)
                    return Result.Failure<PreparedPhoto>(saveResult.Error);

                var creation = Attachment.Create(
                    AttachmentId.From(_idGenerator.GetId()),
                    entityType: FileUrl.SupplyRequestVisitEntityType,
                    entityId: visitId,
                    filePath: saveResult.Value,
                    originalName: fileName,
                    mimeType: photo.ContentType ?? MimeOf(extension),
                    sizeBytes: content.Length,
                    gps: null,
                    takenAtUtc: null,
                    uploadedBy: expertId);
                if (creation.IsFailure)
                    return Result.Failure<PreparedPhoto>(creation.Error);

                return Result.Success(new PreparedPhoto(creation.Value, null));
            }

            // شکل ۲ — نشانی پیوستِ بارگذاری‌شده با POST /api/uploads/photos
            // پیوند فقط در گام بعد از ثبت گزارش انجام می‌شود؛ اینجا فقط واجد بودن پیوست چک می‌شود
            if (TryParseAttachmentIdFromUrl(photo.Url, out var attachmentId))
            {
                var attachment = await _context.Set<Attachment>()
                    .FirstOrDefaultAsync(a => a.Id == AttachmentId.From(attachmentId), ct);
                if (attachment is null)
                    return Result.Failure<PreparedPhoto>(SupplyRequestErrors.VisitPhotoNotFound(photo.Url!.Trim()));

                return Result.Success(new PreparedPhoto(null, attachment));
            }

            return Result.Failure<PreparedPhoto>(SupplyRequestErrors.InvalidVisitPhoto());
        }

        private static string? ResolveExtension(string? fileName, string? contentType)
        {
            var extension = string.IsNullOrWhiteSpace(fileName)
                ? null
                : System.IO.Path.GetExtension(fileName.Trim()).ToLowerInvariant();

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

            return AllowedPhotoExtensions.Contains(extension) ? extension : null;
        }

        private static string MimeOf(string extension) => extension switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        // شکل‌های پذیرفتهٔ نشانی فایل: /api/files/123 ، https://host/api/files/123 ، 123
        private static bool TryParseAttachmentIdFromUrl(string? url, out long attachmentId)
        {
            attachmentId = 0;
            if (string.IsNullOrWhiteSpace(url))
                return false;

            var candidate = url.Trim();
            var marker = "/files/";
            var markerIndex = candidate.LastIndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (markerIndex >= 0)
                candidate = candidate[(markerIndex + marker.Length)..];

            var cutIndex = candidate.IndexOfAny(new[] { '?', '#', '/' });
            if (cutIndex >= 0)
                candidate = candidate[..cutIndex];

            return long.TryParse(candidate, out attachmentId) && attachmentId > 0;
        }

        private static string? SerializeVisitNeedKeys(IReadOnlyList<string>? keys)
        {
            if (keys is null || keys.Count == 0)
                return null;

            var normalized = keys
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Select(k => k.Trim())
                .ToList();

            return normalized.Count == 0
                ? null
                : JsonSerializer.Serialize(normalized);
        }
    }
}
