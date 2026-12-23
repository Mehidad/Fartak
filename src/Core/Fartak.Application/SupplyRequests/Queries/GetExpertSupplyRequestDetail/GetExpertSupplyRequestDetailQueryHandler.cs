using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.Files;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Attachment;
using Fartak.Domain.Catalog;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Queries.GetExpertSupplyRequestDetail
{
    public sealed class GetExpertSupplyRequestDetailQueryHandler
        : IRequestHandler<GetExpertSupplyRequestDetailQuery, Result<ExpertSupplyRequestDetailDto>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IApplicationDbContext _context;
        private readonly IUserRepository _userRepository;

        public GetExpertSupplyRequestDetailQueryHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IApplicationDbContext context,
            IUserRepository userRepository)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _context = context;
            _userRepository = userRepository;
        }

        public async Task<Result<ExpertSupplyRequestDetailDto>> Handle(
            GetExpertSupplyRequestDetailQuery request, CancellationToken ct)
        {
            // ۱. درخواست با ردیف‌های نیاز، تخصص‌ها و گزارش‌های بازدید
            var r = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (r is null)
                return NotFound(request.RequestId);

            // ۲. فقط کارشناس تخصیص‌یافته می‌بیند — بقیه ۴۰۴ می‌گیرند (طبق سند BACKEND_API)
            if (r.AssignedExpertId is null || r.AssignedExpertId.Value != request.ExpertUserId)
                return NotFound(request.RequestId);

            // ۳. عنوان وضعیت و نیازها از جدول lookups
            var statusRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestStatusLookup.Domain)
                .ToListAsync(ct);
            var needRows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestFormResolver.NeedTypeDomain)
                .ToListAsync(ct);

            var statusById = statusRows.ToDictionary(l => l.Id.Value);
            var needById = needRows.ToDictionary(l => l.Id.Value);
            var status = statusById.TryGetValue(r.StatusId.Value, out var s) ? s : null;

            var needTitles = r.Needs
                .Where(n => needById.ContainsKey(n.NeedTypeId.Value))
                .Select(n => needById[n.NeedTypeId.Value].Title)
                .ToList();

            // ۴. نام و موبایل کشاورز (users) + کد ملی (farmer_profiles)
            var farmer = await _userRepository.GetByIdAsync(r.FarmerId, ct);
            var profile = await _context.Set<Fartak.Domain.FarmerProfile.FarmerProfile>().AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == r.FarmerId, ct);

            // ۵. نوع محصول — عنوان رقم گندم اگر انتخاب شده باشد
            string? cropTitle = null;
            if (r.VarietyId is not null)
            {
                var varietyIdVo = VarietyId.From(r.VarietyId.Value);
                var varietyEntity = await _context.Set<Variety>().AsNoTracking()
                    .FirstOrDefaultAsync(v => v.Id == varietyIdVo, ct);
                cropTitle = varietyEntity?.Title;
            }

            // ۶. عکس‌های پرونده + عکس‌های گزارش‌های بازدید — همه در یک کوئری
            var visitIds = r.Visits.Select(v => v.Id.Value).ToList();
            var attachments = await _context.Set<Attachment>().AsNoTracking()
                .Where(a =>
                    (a.EntityType == FileUrl.SupplyRequestEntityType && a.EntityId == r.Id.Value) ||
                    (a.EntityType == FileUrl.SupplyRequestVisitEntityType && visitIds.Contains(a.EntityId)))
                .ToListAsync(ct);

            var casePhotoUrls = attachments
                .Where(a => a.EntityType == FileUrl.SupplyRequestEntityType)
                .OrderBy(a => a.CreatedAt)
                .Select(a => FileUrl.For(a.Id.Value))
                .ToList();

            var photosByVisitId = attachments
                .Where(a => a.EntityType == FileUrl.SupplyRequestVisitEntityType)
                .GroupBy(a => a.EntityId)
                .ToDictionary(g => g.Key, g => g.OrderBy(a => a.CreatedAt)
                    .Select(a => FileUrl.For(a.Id.Value))
                    .ToList());

            // ۷. گزارش‌های بازدید به ترتیب زمان ثبت
            var visitDtos = r.Visits
                .OrderBy(v => v.CreatedAt)
                .Select(v => new ExpertRequestVisitDto(
                    v.Id.Value,
                    v.VisitKind,
                    v.GrowthStageCode,
                    v.GrowthStageTitle,
                    v.StatusNotes,
                    ParseVisitNeedKeys(v.VisitNeedKeysJson),
                    v.ReviewNotes,
                    v.ChecklistItems
                        .OrderBy(i => i.Id.Value)
                        .Select(i => new ExpertVisitChecklistItemResultDto(i.Key, i.Checked, i.ConditionCode))
                        .ToList(),
                    v.ChecklistNotes,
                    v.ScheduledAtUtc,
                    v.VisitedAtUtc,
                    photosByVisitId.TryGetValue(v.Id.Value, out var urls)
                        ? urls
                        : new List<string>()))
                .ToList();

            return Result.Success(new ExpertSupplyRequestDetailDto(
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
                r.NextVisitAtUtc,
                profile?.NationalId?.Value,
                r.FarmTitle,
                cropTitle,
                r.PlantedAt,
                r.Latitude,
                r.Longitude,
                casePhotoUrls,
                visitDtos));
        }

        private static Result<ExpertSupplyRequestDetailDto> NotFound(long requestId) =>
            Result.Failure<ExpertSupplyRequestDetailDto>(SupplyRequestErrors.NotFound(requestId));

        // کلیدهای «هدف بازدید» به‌صورت JSON در ستون visit_need_keys ذخیره شده‌اند
        private static IReadOnlyList<string> ParseVisitNeedKeys(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<string>();

            try
            {
                var keys = JsonSerializer.Deserialize<List<string>>(json);
                return keys ?? new List<string>();
            }
            catch (JsonException)
            {
                return new List<string>();
            }
        }
    }
}
