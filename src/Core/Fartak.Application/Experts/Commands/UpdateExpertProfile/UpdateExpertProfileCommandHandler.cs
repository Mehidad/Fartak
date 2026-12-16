using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Common;
using Fartak.Domain.ExpertProfile;
using Fartak.Domain.Framework;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Experts.Commands.UpdateExpertProfile
{
    public sealed class UpdateExpertProfileCommandHandler
        : IRequestHandler<UpdateExpertProfileCommand, Result<UpdateExpertProfileResult>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateExpertProfileCommandHandler(
            IApplicationDbContext context,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _context = context;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<UpdateExpertProfileResult>> Handle(
            UpdateExpertProfileCommand request, CancellationToken ct)
        {
            // ۱. کاربر باید وجود داشته باشد و نقش کارشناس داشته باشد (ادمین نقش را از قبل تخصیص داده است)
            var userId = UserId.From(request.ExpertUserId);
            var user = await _userRepository.GetByIdAsync(userId, ct);
            if (user is null)
                return Result.Failure<UpdateExpertProfileResult>(UserErrors.NotFound(request.ExpertUserId));

            if (user.RoleId != (long)UserRole.Expert)
                return Result.Failure<UpdateExpertProfileResult>(Error.Create(
                    "ExpertProfile.NotExpertUser",
                    "کاربر انتخاب‌شده نقش کارشناس ندارد؛ ابتدا نقش Expert را به او تخصیص دهید.",
                    new Dictionary<string, object> { ["UserId"] = request.ExpertUserId }));

            // ۲. پروفایل کارشناس — اگر نداشته باشد ساخته می‌شود (ثبت کارشناس جدید)
            var profile = await _context.Set<ExpertProfile>()
                .FirstOrDefaultAsync(p => p.Id == userId, ct);

            var isNew = profile is null;
            if (isNew)
            {
                var creation = ExpertProfile.Create(userId);
                if (creation.IsFailure)
                    return Result.Failure<UpdateExpertProfileResult>(creation.Error);

                profile = creation.Value;
            }

            // ۳. تخصص متنی آزاد (مثل «کارشناس فنی کشت گندم») — "" یعنی پاک‌کردن
            if (request.Specialty is not null)
            {
                var updateResult = profile.Update(specialty: request.Specialty);
                if (updateResult.IsFailure)
                    return Result.Failure<UpdateExpertProfileResult>(updateResult.Error);
            }

            // ۴. ظرفیت‌ها
            if (request.MaxActiveCases.HasValue || request.MaxDailyVisits.HasValue)
            {
                var updateResult = profile.Update(
                    maxActiveCases: request.MaxActiveCases,
                    maxDailyVisits: request.MaxDailyVisits);
                if (updateResult.IsFailure)
                    return Result.Failure<UpdateExpertProfileResult>(updateResult.Error);
            }

            // ۵. تخصص‌های ساختاریافته (چندانتخابی از دامنهٔ expert_specialization) — [] یعنی پاک‌کردن همه
            if (request.SpecializationLookupIds is not null)
            {
                var setResult = profile.SetSpecializations(
                    request.SpecializationLookupIds.Select(LookupId.From).ToList());
                if (setResult.IsFailure)
                    return Result.Failure<UpdateExpertProfileResult>(setResult.Error);
            }

            // ۶. مبنای مکانی — هر دو مختصه لازم است
            if (request.Latitude.HasValue || request.Longitude.HasValue)
            {
                var locationResult = profile.SetLocation(request.Latitude, request.Longitude);
                if (locationResult.IsFailure)
                    return Result.Failure<UpdateExpertProfileResult>(locationResult.Error);
            }

            // ۷. امتیاز عملکرد (۰..۱۰۰)
            if (request.Score.HasValue)
            {
                var scoreResult = profile.SetScore(request.Score.Value);
                if (scoreResult.IsFailure)
                    return Result.Failure<UpdateExpertProfileResult>(scoreResult.Error);
            }

            // ۸. فعال/غیرفعال — فقط وقتی وضعیت عوض می‌شود
            if (request.IsActive.HasValue && request.IsActive.Value != profile.IsActive)
            {
                var stateResult = request.IsActive.Value
                    ? profile.Activate()
                    : profile.Deactivate();
                if (stateResult.IsFailure)
                    return Result.Failure<UpdateExpertProfileResult>(stateResult.Error);
            }

            if (isNew)
                await _context.Set<ExpertProfile>().AddAsync(profile, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(new UpdateExpertProfileResult(profile.Id.Value));
        }
    }
}
