using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;
using Fartak.Domain.Region;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Farmers.Queries.GetFarmerSummary
{
    public sealed class GetFarmerSummaryQueryHandler
        : IRequestHandler<GetFarmerSummaryQuery, Result<FarmerSummaryDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IApplicationDbContext _context;

        public GetFarmerSummaryQueryHandler(
            IUserRepository userRepository,
            IApplicationDbContext context)
        {
            _userRepository = userRepository;
            _context = context;
        }

        public async Task<Result<FarmerSummaryDto>> Handle(
            GetFarmerSummaryQuery request, CancellationToken ct)
        {
            // ۱. کاربر جاری (نام و موبایل از جدول users)
            var user = await _userRepository.GetByIdAsync(UserId.From(request.FarmerId), ct);
            if (user is null)
                return Result.Failure<FarmerSummaryDto>(UserErrors.NotFound(request.FarmerId));

            // ۲. پروفایل کشاورز (کد ملی و منطقه از farmer_profiles — PK همان user_id است)
            var profile = await _context.Set<Fartak.Domain.FarmerProfile.FarmerProfile>().AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == user.Id, ct);

            // ۳. نام نمایشی منطقه (استان/شهرستان)
            string? regionName = null;
            if (profile?.Region is not null)
            {
                var regionIdVo = RegionId.From(profile.Region.Value);
                var regionEntity = await _context.Set<Region>().AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == regionIdVo, ct);
                regionName = regionEntity?.Name;
            }

            return Result.Success(new FarmerSummaryDto(
                profile is not null,
                user.FullName,
                user.PhoneNumber.Value,
                profile?.NationalId?.Value,
                profile?.Region?.Value,
                regionName,
                profile?.Village));
        }
    }
}
