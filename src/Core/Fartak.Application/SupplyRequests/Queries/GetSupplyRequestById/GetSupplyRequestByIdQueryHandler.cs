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
using Fartak.Domain.User.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Queries.GetSupplyRequestById
{
    public sealed class GetSupplyRequestByIdQueryHandler
        : IRequestHandler<GetSupplyRequestByIdQuery, Result<SupplyRequestDetailDto>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IApplicationDbContext _context;
        private readonly IUserRepository _userRepository;

        public GetSupplyRequestByIdQueryHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IApplicationDbContext context,
            IUserRepository userRepository)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _context = context;
            _userRepository = userRepository;
        }

        public async Task<Result<SupplyRequestDetailDto>> Handle(
            GetSupplyRequestByIdQuery request, CancellationToken ct)
        {
            // ۱. درخواست با ردیف‌های نیاز و تخصص‌ها
            var r = await _supplyRequestRepository.GetByIdAsync(
                Fartak.Domain.SupplyRequest.SupplyRequestId.From(request.RequestId), ct);
            if (r is null)
                return Result.Failure<SupplyRequestDetailDto>(
                    Fartak.Domain.SupplyRequest.SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. فقط صاحب درخواست می‌بیند
            if (r.FarmerId.Value != request.FarmerId)
                return Result.Failure<SupplyRequestDetailDto>(
                    Fartak.Domain.SupplyRequest.SupplyRequestErrors.NotOwner(request.FarmerId));

            // ۳. عنوان‌های نمایشی از جدول lookups (وضعیت‌ها + فرم + تخصص‌ها + منبع تخصیص)
            var domains = new[]
            {
                SupplyRequestStatusLookup.Domain,
                SupplyRequestFormResolver.LandOwnershipDomain,
                SupplyRequestFormResolver.SoilTestStatusDomain,
                SupplyRequestFormResolver.WaterSourceDomain,
                SupplyRequestFormResolver.WaterAccessDomain,
                SupplyRequestFormResolver.IrrigationTypeDomain,
                SupplyRequestFormResolver.NeedTypeDomain,
                SupplyRequestFormResolver.ExpertSpecializationDomain,
                SystemLookup.AssignmentSourceDomain
            };

            var lookupRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => domains.Contains(l.Domain))
                .ToListAsync(ct);
            var lookupById = lookupRows.ToDictionary(l => l.Id.Value);

            Fartak.Domain.Lookup.Lookup? TitleOf(long? id) =>
                id.HasValue && lookupById.TryGetValue(id.Value, out var row) ? row : null;

            // ۴. عنوان رقم گندم
            string? varietyTitle = null;
            if (r.VarietyId is not null)
            {
                var varietyIdVo = VarietyId.From(r.VarietyId.Value);
                var varietyEntity = await _context.Set<Variety>().AsNoTracking()
                    .FirstOrDefaultAsync(v => v.Id == varietyIdVo, ct);
                varietyTitle = varietyEntity?.Title;
            }

            // ۵. اطلاعات بخش ۱ از پروفایل کشاورز resolve می‌شود (در supply_requests ذخیره نمی‌شود)
            var farmer = await _userRepository.GetByIdAsync(r.FarmerId, ct);
            var profile = await _context.Set<Fartak.Domain.FarmerProfile.FarmerProfile>().AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == r.FarmerId, ct);

            string? regionName = null;
            if (profile?.Region is not null)
            {
                var regionIdVo = RegionId.From(profile.Region.Value);
                var regionEntity = await _context.Set<Region>().AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == regionIdVo, ct);
                regionName = regionEntity?.Name;
            }

            // ۶. کارشناس تخصیص‌یافته (نام نمایشی)
            string? assignedExpertFullName = null;
            if (r.AssignedExpertId is not null)
            {
                var expertUser = await _userRepository.GetByIdAsync(r.AssignedExpertId, ct);
                assignedExpertFullName = expertUser?.FullName;
            }

            // ۷. ردیف‌های نیاز با کد و عنوان فارسی
            var needs = r.Needs
                .Where(n => lookupById.ContainsKey(n.NeedTypeId.Value))
                .Select(n => new SupplyRequestNeedDto(
                    n.NeedTypeId.Value,
                    lookupById[n.NeedTypeId.Value].Code,
                    lookupById[n.NeedTypeId.Value].Title))
                .ToList();

            // ۸. تخصص‌های موردنیاز با کد و عنوان فارسی
            var specializations = r.Specializations
                .Where(s => lookupById.ContainsKey(s.Id.Value))
                .Select(s => new SupplyRequestSpecializationDto(
                    s.Id.Value,
                    lookupById[s.Id.Value].Code,
                    lookupById[s.Id.Value].Title))
                .ToList();

            var status = TitleOf(r.StatusId.Value);
            var landOwnership = TitleOf(r.LandOwnershipId?.Value);
            var soilTestStatus = TitleOf(r.SoilTestStatusId?.Value);
            var waterSource = TitleOf(r.WaterSourceId?.Value);
            var waterAccess = TitleOf(r.WaterAccessId?.Value);
            var irrigationType = TitleOf(r.IrrigationTypeId?.Value);
            var assignmentSource = TitleOf(r.AssignmentSourceId?.Value);

            return Result.Success(new SupplyRequestDetailDto(
                r.Id.Value,
                r.TrackingCode,
                r.StatusId.Value,
                status?.Code,
                status?.Title,
                farmer?.FullName,
                profile?.NationalId?.Value,
                farmer?.PhoneNumber.Value,
                profile?.Region?.Value,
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
                r.CanceledAt,
                specializations,
                r.Latitude,
                r.Longitude,
                r.AssignedExpertId?.Value,
                assignedExpertFullName,
                r.AssignedAt,
                r.AssignmentScore,
                assignmentSource?.Code,
                assignmentSource?.Title,
                r.AssignmentNote));
        }
    }
}
