using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.SupplyRequests;
using Fartak.Domain.ExpertProfile;
using Fartak.Domain.Framework;
using Fartak.Domain.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Experts.Queries.GetExperts
{
    public sealed class GetExpertsQueryHandler
        : IRequestHandler<GetExpertsQuery, Result<ExpertListResult>>
    {
        private readonly IApplicationDbContext _context;

        public GetExpertsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<ExpertListResult>> Handle(GetExpertsQuery request, CancellationToken ct)
        {
            // ۱. کاربران با نقش کارشناس
            var expertUsers = await _context.Set<Fartak.Domain.User.User>().AsNoTracking()
                .Where(u => u.RoleId == (long)UserRole.Expert)
                .ToListAsync(ct);

            // ۲. پروفایل کارشناس‌ها به‌همراه تخصص‌ها
            var profiles = await _context.Set<ExpertProfile>().AsNoTracking()
                .Include(p => p.Specializations)
                .ToListAsync(ct);
            var profileByUserId = profiles.ToDictionary(p => p.Id.Value);

            // ۳. پرونده‌های فعال هر کارشناس (تخصیص‌یافته و لغونشده)
            var assignedRows = await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>().AsNoTracking()
                .Where(r => r.AssignedExpertId != null && r.CanceledAt == null)
                .Select(r => new { ExpertId = r.AssignedExpertId! })
                .ToListAsync(ct);
            var activeCaseCounts = assignedRows
                .GroupBy(x => x.ExpertId.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            // ۴. عنوان تخصص‌ها از جدول lookups
            var specLookups = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestFormResolver.ExpertSpecializationDomain)
                .ToListAsync(ct);
            var lookupById = specLookups.ToDictionary(l => l.Id.Value);

            var items = expertUsers.Select(u =>
            {
                profileByUserId.TryGetValue(u.Id.Value, out var profile);

                var specializations = (profile?.Specializations ?? new List<ExpertSpecialization>())
                    .Where(s => lookupById.ContainsKey(s.Id.Value))
                    .Select(s => new ExpertSpecializationDto(
                        s.Id.Value,
                        lookupById[s.Id.Value].Code,
                        lookupById[s.Id.Value].Title))
                    .ToList();

                var activeCases = activeCaseCounts.TryGetValue(u.Id.Value, out var count) ? count : 0;

                return new ExpertListItemDto(
                    u.Id.Value,
                    u.FullName,
                    $"{u.PhoneNumber.Value}",
                    profile?.Specialty,
                    specializations,
                    profile?.Score ?? ExpertProfile.DefaultScore,
                    profile?.BaseLatitude,
                    profile?.BaseLongitude,
                    profile?.MaxActiveCases ?? ExpertProfile.DefaultMaxActiveCases,
                    profile?.MaxDailyVisits ?? ExpertProfile.DefaultMaxDailyVisits,
                    activeCases,
                    profile?.IsActive ?? false);
            })
            .OrderByDescending(x => x.IsActive)
            .ThenBy(x => x.FullName)
            .ToList();

            return Result.Success(new ExpertListResult(items.Count, items));
        }
    }
}
