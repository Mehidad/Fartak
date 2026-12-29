using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.Notification;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Commands.RescheduleExpertVisit
{
    public sealed class RescheduleExpertVisitCommandHandler
        : IRequestHandler<RescheduleExpertVisitCommand, Result<RescheduleExpertVisitResult>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IApplicationDbContext _context;
        private readonly IIdGenerator<long> _idGenerator;

        public RescheduleExpertVisitCommandHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IApplicationDbContext context,
            IIdGenerator<long> idGenerator)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _context = context;
            _idGenerator = idGenerator;
        }

        public async Task<Result<RescheduleExpertVisitResult>> Handle(
            RescheduleExpertVisitCommand request, CancellationToken ct)
        {
            // ۱. پرونده باید موجود باشد و متعلق به کارشناس جاری باشد (طبق سند: در غیر این صورت ۴۰۴)
            var supplyRequest = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (supplyRequest is null ||
                supplyRequest.AssignedExpertId is null ||
                supplyRequest.AssignedExpertId.Value != request.ExpertUserId)
                return Result.Failure<RescheduleExpertVisitResult>(
                    SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. اگر وضعیت فعلی هنوز «assigned» است، به «visit_scheduled» می‌رود تا گام پنل درست شود
            var statusRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestStatusLookup.Domain)
                .ToListAsync(ct);
            var statusById = statusRows.ToDictionary(l => l.Id.Value);
            var currentStatus = statusById.TryGetValue(supplyRequest.StatusId.Value, out var row) ? row : null;

            LookupId? newStatusId = null;
            if (currentStatus?.Code == SupplyRequestStatusLookup.Assigned)
            {
                var visitScheduled = statusRows.FirstOrDefault(l =>
                    l.Code == SupplyRequestStatusLookup.VisitScheduled && l.IsActive);
                if (visitScheduled is not null)
                    newStatusId = LookupId.From(visitScheduled.Id.Value);
            }

            // ۳. جابه‌جایی زمان — روی پرونده + آخرین گزارش بازدیدِ ثبت‌شده
            var rescheduleResult = supplyRequest.RescheduleVisit(request.ScheduledAtUtc, newStatusId);
            if (rescheduleResult.IsFailure)
                return Result.Failure<RescheduleExpertVisitResult>(rescheduleResult.Error);

            // ۴. اعلان «تغییر زمان بازدید» به کشاورز — نبود seed اعلان، فرایند اصلی را نمی‌شکند
            var notificationType = await SystemLookup.TryGetByCodeAsync(
                _context, SystemLookup.NotificationTypeDomain,
                SystemLookup.NotificationExpertVisitRescheduled, ct);
            if (notificationType is not null)
            {
                var notificationResult = Notification.Create(
                    NotificationId.From(_idGenerator.GetId()),
                    supplyRequest.FarmerId,
                    notificationType,
                    title: "تغییر زمان بازدید",
                    body: $"زمان بازدید درخواست نهاده با کد رهگیری {supplyRequest.TrackingCode} تغییر کرد. زمان جدید را در پنل کشاورز ببینید.",
                    caseId: null,
                    relatedEntityType: "SupplyRequest",
                    relatedEntityId: supplyRequest.Id.Value);
                if (notificationResult.IsSuccess)
                    await _context.Set<Notification>().AddAsync(notificationResult.Value, ct);
            }

            // ۵. وضعیت پس از گذار — اگر عوض شده باشد، ردیف تازه را می‌خوانیم
            var finalStatus = statusById.TryGetValue(supplyRequest.StatusId.Value, out var finalRow)
                ? finalRow
                : currentStatus;

            return Result.Success(new RescheduleExpertVisitResult(
                supplyRequest.Id.Value,
                supplyRequest.NextVisitAtUtc,
                finalStatus?.Code,
                finalStatus?.Title));
        }
    }
}
