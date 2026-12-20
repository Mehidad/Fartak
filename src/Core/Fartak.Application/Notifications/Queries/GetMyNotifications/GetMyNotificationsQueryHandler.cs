using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.Notification;
using Fartak.Domain.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Notifications.Queries.GetMyNotifications
{
    public sealed class GetMyNotificationsQueryHandler
        : IRequestHandler<GetMyNotificationsQuery, Result<MyNotificationsResult>>
    {
        private const string NotificationTypeDomain = "notification_type";

        private readonly IApplicationDbContext _context;

        public GetMyNotificationsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<MyNotificationsResult>> Handle(
            GetMyNotificationsQuery request, CancellationToken ct)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var recipient = UserId.From(request.RecipientUserId);

            var baseQuery = _context.Set<Notification>()
                .AsNoTracking()
                .Where(n => n.RecipientId == recipient);

            var totalCount = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .OrderByDescending(n => n.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // عنوان/کد نوع اعلان از جدول lookups
            var typeRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == NotificationTypeDomain)
                .ToListAsync(ct);
            var typeById = typeRows.ToDictionary(l => l.Id.Value);

            var dtos = items.Select(n =>
            {
                var type = typeById.TryGetValue(n.TypeId.Value, out var t) ? t : null;

                return new NotificationItemDto(
                    n.Id.Value,
                    n.TypeId.Value,
                    type?.Code,
                    type?.Title,
                    n.Title,
                    n.Body,
                    n.RelatedEntityType,
                    n.RelatedEntityId,
                    n.IsRead,
                    n.ReadAt,
                    n.CreatedAt);
            }).ToList();

            return Result.Success(new MyNotificationsResult(
                totalCount, pageNumber, pageSize, dtos));
        }
    }
}
