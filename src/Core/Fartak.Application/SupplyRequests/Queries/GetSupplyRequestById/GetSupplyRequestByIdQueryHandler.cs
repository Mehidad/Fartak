using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.Framework.Queries;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Catalog;
using Fartak.Domain.Framework;
using Fartak.Domain.Region;
using Fartak.Domain.SupplyRequest.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Queries.GetSupplyRequestById
{
    public sealed class GetSupplyRequestByIdQueryHandler
        : IRequestHandler<GetSupplyRequestByIdQuery, Result<SupplyRequestDetailDto>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IApplicationDbContext _context;

        public GetSupplyRequestByIdQueryHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IApplicationDbContext context)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _context = context;
        }

        public async Task<Result<SupplyRequestDetailDto>> Handle(
            GetSupplyRequestByIdQuery request, CancellationToken ct)
        {
            // ۱. درخواست با ردیف‌های نیاز
            var r = await _supplyRequestRepository.GetByIdAsync(
                Fartak.Domain.SupplyRequest.SupplyRequestId.From(request.RequestId), ct);
            if (r is null)
                return Result.Failure<SupplyRequestDetailDto>(
                    Fartak.Domain.SupplyRequest.SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. فقط صاحب درخواست می‌بیند
            if (r.FarmerId.Value != request.FarmerId)
                return Result.Failure<SupplyRequestDetailDto>(
                    Fartak.Domain.SupplyRequest.SupplyRequestErrors.NotOwner(request.FarmerId));

            // ۳. عنوان‌های نمایشی از جدول lookups
            var domains = new[]
            {
                SupplyRequestStatusLookup.Domain,
                SupplyRequestFormResolver.LandOwnershipDomain,
                SupplyRequestFormResolver.SoilTestStatusDomain,
                SupplyRequestFormResolver.WaterSourceDomain,
                SupplyRequestFormResolver.WaterAccessDomain,
                SupplyRequestFormResolver.IrrigationTypeDomain,
                SupplyRequestFormResolver.NeedTypeDomain
            };

            var lookupRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => domains.Contains(l.Domain))
                .ToListAsync(ct);
            var lookupById = lookupRows.ToDictionary(l => l.Id.Value);

            Fartak.Domain.Lookup.Lookup? TitleOf(long? id) =>
                id.HasValue && lookupById.TryGetValue(id.Value, out var row) ? row : null;

            // ۴. عنوان رقم گندم و نام منطقه
            string? varietyTitle = null;
            if (r.VarietyId is not null)
            {
                var varietyIdVo = VarietyId.From(r.VarietyId.Value);
                var varietyEntity = await _context.Set<Variety>().AsNoTracking()
                    .FirstOrDefaultAsync(v => v.Id == varietyIdVo, ct);
                varietyTitle = varietyEntity?.Title;
            }

            string? regionName = null;
            if (r.RegionId is not null)
            {
                var regionIdVo = RegionId.From(r.RegionId.Value);
                var regionEntity = await _context.Set<Region>().AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == regionIdVo, ct);
                regionName = regionEntity?.Name;
            }

            // ۵. ردیف‌های نیاز با کد و عنوان فارسی
            var needs = r.Needs
                .Where(n => lookupById.ContainsKey(n.NeedTypeId.Value))
                .Select(n => new SupplyRequestNeedDto(
                    n.NeedTypeId.Value,
                    lookupById[n.NeedTypeId.Value].Code,
                    lookupById[n.NeedTypeId.Value].Title))
                .ToList();

            var status = TitleOf(r.StatusId.Value);
            var landOwnership = TitleOf(r.LandOwnershipId?.Value);
            var soilTestStatus = TitleOf(r.SoilTestStatusId?.Value);
            var waterSource = TitleOf(r.WaterSourceId?.Value);
            var waterAccess = TitleOf(r.WaterAccessId?.Value);
            var irrigationType = TitleOf(r.IrrigationTypeId?.Value);

            return Result.Success(new SupplyRequestDetailDto(
                r.Id.Value,
                r.TrackingCode,
                r.StatusId.Value,
                status?.Code,
                status?.Title,
                r.FarmerFullName,
                r.NationalId,
                r.Mobile,
                r.RegionId?.Value,
                regionName,
                r.TotalAreaHectares,
                r.WheatAreaHectares,
                r.LandOwnershipId?.Value,
                landOwnership?.Title,
                r.VarietyId?.Value,
                varietyTitle,
                r.LandAddress,
                r.SoilTestStatusId?.Value,
                soilTestStatus?.Title,
                r.WaterSourceId?.Value,
                waterSource?.Title,
                r.WaterAccessId?.Value,
                waterAccess?.Title,
                r.IrrigationTypeId?.Value,
                irrigationType?.Title,
                needs,
                r.ExtraNote,
                r.CreatedAt,
                r.SubmittedAt,
                r.CanceledAt));
        }
    }
}
