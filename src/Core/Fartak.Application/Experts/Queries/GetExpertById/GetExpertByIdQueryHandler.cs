using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.Experts.Queries.GetExperts;
using Fartak.Application.SupplyRequests;
using Fartak.Domain.ExpertProfile;
using Fartak.Domain.Framework;
using Fartak.Domain.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Experts.Queries.GetExpertById
{
    public sealed class GetExpertByIdQueryHandler
        : IRequestHandler<GetExpertByIdQuery, Result<ExpertListItemDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetExpertByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Result<ExpertListItemDto>> Handle(
            GetExpertByIdQuery request, CancellationToken ct)
        {
            // ۱. کاربر باید موجود باشد
            var userId = UserId.From(request.UserId);
            var user = await _context.Set<Fartak.Domain.User.User>().AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user is null)
                return Result.Failure<ExpertListItemDto>(UserErrors.NotFound(request.UserId));

            // ۲. کاربر باید نقش کارشناس داشته باشد
            if (user.RoleId != (long)UserRole.Expert)
                return Result.Failure<ExpertListItemDto>(UserErrors.NotExpertRole(request.UserId));

            // ۳. پروفایل کارشناس (ممکن است هنوز ثبت نشده باشد — مقدارهای پیش‌فرض برمی‌گردد)
            var profile = await _context.Set<ExpertProfile>().AsNoTracking()
                .Include(p => p.Specializations)
                .FirstOrDefaultAsync(p => p.Id == userId, ct);

            // ۴. عنوان تخصص‌ها از جدول lookups
            var specLookups = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == SupplyRequestFormResolver.ExpertSpecializationDomain)
                .ToListAsync(ct);
            var lookupById = specLookups.ToDictionary(l => l.Id.Value);

            // ۵. تعداد پروندهٔ فعال (تخصیص‌یافتهٔ لغونشده) — هم‌الگو با فهرست کارشناس‌ها
            var assignedRows = await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>()
                .AsNoTracking()
                .Where(r => r.AssignedExpertId != null && r.CanceledAt == null)
                .Select(r => r.AssignedExpertId!)
                .ToListAsync(ct);
            var activeCases = assignedRows.Count(id => id.Value == request.UserId);

            var specializations = (profile?.Specializations ?? new List<ExpertSpecialization>())
                .Where(s => lookupById.ContainsKey(s.Id.Value))
                .Select(s => new ExpertSpecializationDto(
                    s.Id.Value,
                    lookupById[s.Id.Value].Code,
                    lookupById[s.Id.Value].Title))
                .ToList();

            return Result.Success(new ExpertListItemDto(
                user.Id.Value,
                user.FullName,
                $"{user.PhoneNumber.Value}",
                profile?.Specialty,
                specializations,
                profile?.Score ?? ExpertProfile.DefaultScore,
                profile?.BaseLatitude,
                profile?.BaseLongitude,
                profile?.MaxActiveCases ?? ExpertProfile.DefaultMaxActiveCases,
                profile?.MaxDailyVisits ?? ExpertProfile.DefaultMaxDailyVisits,
                activeCases,
                profile?.IsActive ?? false));
        }
    }
}
