using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Queries.GetExpertSupplyRequests
{
    public sealed class GetExpertSupplyRequestsQueryHandler
        : IRequestHandler<GetExpertSupplyRequestsQuery, Result<ExpertSupplyRequestListResult>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IApplicationDbContext _context;

        public GetExpertSupplyRequestsQueryHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IApplicationDbContext context)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _context = context;
        }

        public async Task<Result<ExpertSupplyRequestListResult>> Handle(
            GetExpertSupplyRequestsQuery request, CancellationToken ct)
        {
            var expertId = UserId.From(request.ExpertUserId);

            var items = await _supplyRequestRepository.GetByExpertAsync(
                expertId, request.PageNumber, request.PageSize, ct);
            var totalCount = await _supplyRequestRepository.CountByExpertAsync(expertId, ct);

            // عنوان وضعیت‌ها و نیازها از جدول lookups
            var statusRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestStatusLookup.Domain)
                .ToListAsync(ct);
            var needRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestFormResolver.NeedTypeDomain)
                .ToListAsync(ct);

            var statusById = statusRows.ToDictionary(l => l.Id.Value);
            var needById = needRows.ToDictionary(l => l.Id.Value);

            // نام و موبایل کشاورز — جدول users فعلاً کوچک است؛ یک‌جا خوانده می‌شود
            var users = await _context.Set<Fartak.Domain.User.User>().AsNoTracking().ToListAsync(ct);
            var userById = users.ToDictionary(u => u.Id.Value);

            var dtos = items.Select(r =>
            {
                var status = statusById.TryGetValue(r.StatusId.Value, out var s) ? s : null;

                var needTitles = r.Needs
                    .Where(n => needById.ContainsKey(n.NeedTypeId.Value))
                    .Select(n => needById[n.NeedTypeId.Value].Title)
                    .ToList();

                var farmer = userById.TryGetValue(r.FarmerId.Value, out var f) ? f : null;

                return new ExpertSupplyRequestListItemDto(
                    r.Id.Value,
                    r.TrackingCode,
                    r.StatusId.Value,
                    status?.Code,
                    status?.Title,
                    farmer?.FullName,
                    farmer is null ? null : $"{farmer.PhoneNumber.Value}",
                    r.TotalAreaHectares,
                    r.WheatAreaHectares,
                    r.LandAddress,
                    needTitles,
                    r.CreatedAt,
                    r.AssignedAt,
                    r.NextVisitAtUtc);
            }).ToList();

            return Result.Success(new ExpertSupplyRequestListResult(
                totalCount, request.PageNumber, request.PageSize, dtos));
        }
    }
}
