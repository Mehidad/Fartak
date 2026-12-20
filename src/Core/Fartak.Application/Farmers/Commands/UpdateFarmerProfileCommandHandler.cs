using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.SupplyRequests;   // NormalizeDigits (ارقام فارسی)
using Fartak.Domain.FarmerProfile;
using Fartak.Domain.Framework;
using Fartak.Domain.Region;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Farmers.Commands.UpdateFarmerProfile
{
    public sealed class UpdateFarmerProfileCommandHandler
        : IRequestHandler<UpdateFarmerProfileCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateFarmerProfileCommandHandler(
            IUserRepository userRepository, IApplicationDbContext context, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _context = context;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateFarmerProfileCommand request, CancellationToken ct)
        {
            // ۱. کاربر جاری — نام نمایشی در جدول users
            var user = await _userRepository.GetByIdAsync(UserId.From(request.FarmerId), ct);
            if (user is null)
                return Result.Failure(UserErrors.NotFound(request.FarmerId));

            if (!string.IsNullOrWhiteSpace(request.FullName))
            {
                var nameResult = user.SetProfile(request.FullName);
                if (nameResult.IsFailure)
                    return Result.Failure(nameResult.Error);
            }

            // ۲. کد ملی — VO با رقم کنترل (خطاها با DomainValidationException به middleware سراسری می‌روند)
            NationalId? nationalId = null;
            if (!string.IsNullOrWhiteSpace(request.NationalId))
                nationalId = NationalId.Create(
                    SupplyRequestFormResolver.NormalizeDigits(request.NationalId));

            // ۳. منطقه — باید در جدول regions موجود باشد
            RegionId? region = null;
            if (request.RegionId is long rid && rid > 0)
            {
                var regionVo = RegionId.From(rid);
                var exists = await _context.Set<Region>().AsNoTracking()
                    .AnyAsync(x => x.Id == regionVo, ct);
                if (!exists)
                    return Result.Failure(SupplyRequestErrors.InvalidLookup(rid, "region"));
                region = regionVo;
            }

            // ۴. پروفایل — ساختن اگر نیست، ویرایش اگر هست
            var profile = await _context.Set<FarmerProfile>()
                .FirstOrDefaultAsync(p => p.Id == user.Id, ct);

            if (profile is null)
            {
                var created = FarmerProfile.Create(
                    user.Id, nationalId, regionId: region,
                    village: request.Village, address: request.Address);
                if (created.IsFailure)
                    return Result.Failure(created.Error);
                _context.Set<FarmerProfile>().Add(created.Value);
            }
            else
            {
                // UpdateIdentity فقط فیلدهای هویتی را عوض می‌کند؛ استفاده از Update کل پروفایل را
                // بازنویسی می‌کرد و داده‌های بانکی/تلفن ثابت موجود هر بار پاک می‌شد!
                var updated = profile.UpdateIdentity(
                    nationalId, region, request.Village, request.Address);
                if (updated.IsFailure)
                    return Result.Failure(updated.Error);
            }

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
    }
}
