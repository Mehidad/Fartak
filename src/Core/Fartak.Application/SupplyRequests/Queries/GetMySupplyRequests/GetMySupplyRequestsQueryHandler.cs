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

namespace Fartak.Application.SupplyRequests.Queries.GetMySupplyRequests
{
    public sealed class GetMySupplyRequestsQueryHandler
        : IRequestHandler<GetMySupplyRequestsQuery, Result<SupplyRequestListResult>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IApplicationDbContext _context;

        public GetMySupplyRequestsQueryHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IApplicationDbContext context)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _context = context;
        }

        public async Task<Result<SupplyRequestListResult>> Handle(
            GetMySupplyRequestsQuery request, CancellationToken ct)
        {
            var farmerId = UserId.From(request.FarmerId);

            var items = await _supplyRequestRepository.GetByFarmerAsync(
                farmerId, request.PageNumber, request.PageSize, ct);
            var totalCount = await _supplyRequestRepository.CountByFarmerAsync(farmerId, ct);

            // عنوان وضعیت‌ها و نیازها از جدول lookups (جدول کوچک است)
            var statusRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestStatusLookup.Domain)
                .ToListAsync(ct);
            var needRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestFormResolver.NeedTypeDomain)
                .ToListAsync(ct);

            var statusById = statusRows.ToDictionary(l => l.Id.Value);
            var needById = needRows.ToDictionary(l => l.Id.Value);

            var dtos = items
                .Select(r => MapListItem(r, statusById, needById))
                .ToList();

            return Result.Success(new SupplyRequestListResult(
                totalCount, request.PageNumber, request.PageSize, dtos));
        }

        private static SupplyRequestListItemDto MapListItem(
            Fartak.Domain.SupplyRequest.SupplyRequest r,
            Dictionary<long, Fartak.Domain.Lookup.Lookup> statusById,
            Dictionary<long, Fartak.Domain.Lookup.Lookup> needById)
        {
            var status = statusById.TryGetValue(r.StatusId.Value, out var s) ? s : null;

            var needTitles = r.Needs
                .Where(n => needById.ContainsKey(n.NeedTypeId.Value))
                .Select(n => needById[n.NeedTypeId.Value].Title)
                .ToList();

            return new SupplyRequestListItemDto(
                r.Id.Value,
                r.TrackingCode,
                r.StatusId.Value,
                status?.Code,
                status?.Title,
                r.TotalAreaHectares,
                r.WheatAreaHectares,
                needTitles,
                r.CreatedAt,
                r.SubmittedAt);
        }
    }
}
