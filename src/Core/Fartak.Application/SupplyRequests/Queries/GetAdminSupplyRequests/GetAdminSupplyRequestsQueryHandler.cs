using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Queries.GetAdminSupplyRequests
{
    public sealed class GetAdminSupplyRequestsQueryHandler
        : IRequestHandler<GetAdminSupplyRequestsQuery, Result<AdminSupplyRequestListResult>>
    {
        private readonly IApplicationDbContext _context;

        public GetAdminSupplyRequestsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AdminSupplyRequestListResult>> Handle(
            GetAdminSupplyRequestsQuery request, CancellationToken ct)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var query = _context.Set<SupplyRequest>().AsNoTracking().AsQueryable();

            // فیلتر وضعیت — کد وضعیت به ردیف lookup حل می‌شود (مقایسهٔ VO با ثابت به EF ترجمه می‌شود)
            if (!string.IsNullOrWhiteSpace(request.StatusCode))
            {
                var statusRow = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                    .FirstOrDefaultAsync(
                        l => l.Domain == SupplyRequestStatusLookup.Domain && l.Code == request.StatusCode, ct);

                if (statusRow is null)
                    return Result.Success(new AdminSupplyRequestListResult(
                        0, pageNumber, pageSize, Array.Empty<AdminSupplyRequestListItemDto>()));

                query = query.Where(r => r.StatusId == statusRow.Id);
            }

            var totalCount = await query.CountAsync(ct);

            var rows = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // عنوان وضعیت‌ها و منبع تخصیص از جدول lookups
            var lookupRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestStatusLookup.Domain
                            || l.Domain == SystemLookup.AssignmentSourceDomain)
                .ToListAsync(ct);
            var lookupById = lookupRows.ToDictionary(l => l.Id.Value);

            // نام کشاورز/کارشناس — جدول users فعلاً کوچک است؛ یک‌جا خوانده و در حافظه حل می‌شود
            var users = await _context.Set<User>().AsNoTracking().ToListAsync(ct);
            var nameById = users.ToDictionary(u => u.Id.Value, u => u.FullName);

            var dtos = rows.Select(r =>
            {
                var status = lookupById.TryGetValue(r.StatusId.Value, out var s) ? s : null;
                var source = r.AssignmentSourceId is not null
                             && lookupById.TryGetValue(r.AssignmentSourceId.Value, out var src) ? src : null;

                string? expertName = null;
                if (r.AssignedExpertId is not null)
                    nameById.TryGetValue(r.AssignedExpertId.Value, out expertName);

                nameById.TryGetValue(r.FarmerId.Value, out var farmerName);

                return new AdminSupplyRequestListItemDto(
                    r.Id.Value,
                    r.TrackingCode,
                    r.StatusId.Value,
                    status?.Code,
                    status?.Title,
                    r.FarmerId.Value,
                    farmerName,
                    r.TotalAreaHectares,
                    r.WheatAreaHectares,
                    r.AssignedExpertId?.Value,
                    expertName,
                    r.AssignedAt,
                    r.AssignmentScore,
                    source?.Code,
                    r.CreatedAt,
                    r.SubmittedAt);
            }).ToList();

            return Result.Success(new AdminSupplyRequestListResult(
                totalCount, pageNumber, pageSize, dtos));
        }
    }
}
