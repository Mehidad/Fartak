using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.SupplyRequests.Matching;
using Fartak.Domain.ExpertProfile;
using Fartak.Domain.Framework;
using Fartak.Domain.Notification;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.User;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Assignment
{
    // خروجی تخصیص — شناسهٔ کارشناس تخصیص‌یافته (تهی یعنی کاندید مناسبی نبود و ادمین باید دستی اقدام کند)
    public sealed record AssignmentOutcome(long? ExpertUserId, bool Matched, decimal? MatchScore);

    // فرایند تخصیص درخواست نهاده به کارشناس:
    //   ۱) مچ خودکار: رتبه‌بندی کاندیدها (تخصص > امتیاز > فاصله) → تخصیص ردیف اول → اعلان ادمین‌ها + اعلان و پیامک کارشناس
    //   ۲) نبود کاندید مناسب: اعلان «نیاز به تخصیص دستی» برای ادمین‌ها — درخواست در وضعیت submitted می‌ماند
    //   ۳) تخصیص دستی ادمین: چک پروفایل/فعال‌بودن/ظرفیت کارشناس → تخصیص → همان اعلان‌ها و پیامک
    // در هر دو حالت وضعیت درخواست به کد «assigned» (جدول lookups) می‌رود و امتیاز مچ نگه داشته می‌شود.
    //
    // نکتهٔ تراکنش: این سرویس فقط موجودیت‌ها را تغییر می‌دهد؛ ذخیرهٔ نهایی با SaveChanges
    // در handler فراخواننده (یا UnitOfWorkBehavior) انجام می‌شود — یعنی تخصیص + اعلان‌ها + درخواست
    // همه با هم ذخیره می‌شوند یا هیچ‌کدام.
    public interface ISupplyRequestAssignmentService
    {
        // مچ خودکار پس از Submit — خروجی Matched=false یعنی ادمین باید دستی تخصیص دهد
        Task<Result<AssignmentOutcome>> AutoAssignAsync(SupplyRequest request, CancellationToken ct);

        // تخصیص دستی توسط ادمین (یا تغییر کارشناس) — چک فعال‌بودن و ظرفیت انجام می‌شود
        Task<Result<AssignmentOutcome>> AssignManuallyAsync(
            SupplyRequest request, UserId expertId, string? note, CancellationToken ct);
    }

    public sealed class SupplyRequestAssignmentService : ISupplyRequestAssignmentService
    {
        private const string RelatedEntityType = "SupplyRequest";

        private readonly IApplicationDbContext _context;
        private readonly IExpertMatchingService _matching;
        private readonly IIdGenerator<long> _idGenerator;
        private readonly ISmsSender _smsSender;

        public SupplyRequestAssignmentService(
            IApplicationDbContext context,
            IExpertMatchingService matching,
            IIdGenerator<long> idGenerator,
            ISmsSender smsSender)
        {
            _context = context;
            _matching = matching;
            _idGenerator = idGenerator;
            _smsSender = smsSender;
        }

        public async Task<Result<AssignmentOutcome>> AutoAssignAsync(
            SupplyRequest request, CancellationToken ct)
        {
            if (request is null)
                return Result.Failure<AssignmentOutcome>(Error.NullValue);

            // ۱. رتبه‌بندی کارشناسان فعالِ دارای ظرفیت
            var ranked = await _matching.RankCandidatesAsync(request, ct);
            if (ranked.IsFailure)
                return Result.Failure<AssignmentOutcome>(ranked.Error);

            var candidates = ranked.Value;
            if (candidates.Count == 0)
            {
                // ۲. کارشناس منطبقی نبود — ادمین باید دستی تخصیص دهد؛ درخواست در وضعیت submitted می‌ماند
                await NotifyAdminsAsync(
                    request,
                    SystemLookup.NotificationSupplyRequestManualReview,
                    title: $"درخواست نهاده {request.TrackingCode} نیازمند تخصیص دستی",
                    body: "کارشناس منطبقی با ظرفیت آزاد پیدا نشد. لطفاً از پنل مدیریت، فهرست کارشناس‌ها را بررسی و به‌صورت دستی تخصیص دهید.",
                    ct);
                return Result.Success(new AssignmentOutcome(null, false, null));
            }

            // ۳. بهترین کاندید
            var best = candidates[0];

            var assignedStatus = await SupplyRequestStatusLookup.GetByCodeAsync(
                _context, SupplyRequestStatusLookup.Assigned, ct);
            if (assignedStatus.IsFailure)
                return Result.Failure<AssignmentOutcome>(assignedStatus.Error);

            var autoSource = await SystemLookup.GetByCodeAsync(
                _context, SystemLookup.AssignmentSourceDomain, SystemLookup.AssignmentSourceAuto, ct);
            if (autoSource.IsFailure)
                return Result.Failure<AssignmentOutcome>(autoSource.Error);

            var expertId = UserId.From(best.ExpertUserId);
            var assignResult = request.AssignExpert(
                expertId,
                assignedStatus.Value,
                autoSource.Value,
                best.TotalScore,
                note: "تخصیص خودکار بر اساس امتیاز مچ (تخصص، امتیاز کارشناس، فاصله)");
            if (assignResult.IsFailure)
                return Result.Failure<AssignmentOutcome>(assignResult.Error);

            // ۴. اعلان به ادمین‌ها + اعلان و پیامک به کارشناس
            await NotifyAdminsAsync(
                request,
                SystemLookup.NotificationSupplyRequestAssigned,
                title: $"درخواست نهاده {request.TrackingCode} تخصیص یافت",
                body: $"تخصیص خودکار انجام شد: کارشناس #{best.ExpertUserId} با امتیاز مچ {best.TotalScore:0.#} از ۱۰۰ انتخاب شد (تخصص مشترک: {best.MatchedSpecializations} از {best.RequestedSpecializations}).",
                ct);

            await NotifyExpertAsync(
                request,
                expertId,
                SystemLookup.NotificationSupplyRequestAssigned,
                ct);

            return Result.Success(new AssignmentOutcome(best.ExpertUserId, true, best.TotalScore));
        }

        public async Task<Result<AssignmentOutcome>> AssignManuallyAsync(
            SupplyRequest request, UserId expertId, string? note, CancellationToken ct)
        {
            if (request is null || expertId is null)
                return Result.Failure<AssignmentOutcome>(Error.NullValue);

            // ۱. پروفایل کارشناس باید وجود داشته باشد و فعال باشد
            var expert = await _context.Set<ExpertProfile>()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == expertId, ct);
            if (expert is null)
                return Result.Failure<AssignmentOutcome>(SupplyRequestErrors.ExpertNotFound(expertId.Value));

            if (!expert.IsActive)
                return Result.Failure<AssignmentOutcome>(SupplyRequestErrors.ExpertNotActive(expertId.Value));

            // ۲. ظرفیت پروندهٔ فعال — (شمارش پرونده‌های تخصیص‌یافتهٔ لغونشده)
            var assignedRows = await _context.Set<SupplyRequest>()
                .AsNoTracking()
                .Where(r => r.AssignedExpertId != null && r.CanceledAt == null)
                .Select(r => new { ExpertId = r.AssignedExpertId! })
                .ToListAsync(ct);
            var activeCases = assignedRows.Count(x => x.ExpertId.Value == expertId.Value);

            if (activeCases >= expert.MaxActiveCases)
                return Result.Failure<AssignmentOutcome>(
                    SupplyRequestErrors.ExpertAtCapacity(expertId.Value, expert.MaxActiveCases));

            // ۳. گذار وضعیت به assigned با کد تخصیص دستی
            var assignedStatus = await SupplyRequestStatusLookup.GetByCodeAsync(
                _context, SupplyRequestStatusLookup.Assigned, ct);
            if (assignedStatus.IsFailure)
                return Result.Failure<AssignmentOutcome>(assignedStatus.Error);

            var manualSource = await SystemLookup.GetByCodeAsync(
                _context, SystemLookup.AssignmentSourceDomain, SystemLookup.AssignmentSourceManual, ct);
            if (manualSource.IsFailure)
                return Result.Failure<AssignmentOutcome>(manualSource.Error);

            var assignResult = request.AssignExpert(
                expertId,
                assignedStatus.Value,
                manualSource.Value,
                matchScore: null,
                note: note);
            if (assignResult.IsFailure)
                return Result.Failure<AssignmentOutcome>(assignResult.Error);

            // ۴. اعلان به ادمین‌ها + اعلان و پیامک به کارشناس
            await NotifyAdminsAsync(
                request,
                SystemLookup.NotificationSupplyRequestAssigned,
                title: $"درخواست نهاده {request.TrackingCode} به‌صورت دستی تخصیص یافت",
                body: $"ادمین کارشناس #{expertId.Value} را به درخواست تخصیص داد.",
                ct);

            await NotifyExpertAsync(
                request,
                expertId,
                SystemLookup.NotificationSupplyRequestAssigned,
                ct);

            return Result.Success(new AssignmentOutcome(expertId.Value, true, null));
        }

        // اعلان به همهٔ کاربران با نقش Admin — اگر نوع اعلان در lookups نبود، بی‌سکوت رد می‌شود
        // (نبود seed اعلان نباید فرایند تخصیص را بشکند)
        private async Task NotifyAdminsAsync(
            SupplyRequest request, string typeCode, string title, string? body, CancellationToken ct)
        {
            var type = await SystemLookup.TryGetByCodeAsync(
                _context, SystemLookup.NotificationTypeDomain, typeCode, ct);
            if (type is null)
                return;

            var admins = await _context.Set<User>()
                .AsNoTracking()
                .Where(u => u.RoleId == (long)UserRole.Admin)
                .ToListAsync(ct);

            foreach (var admin in admins)
            {
                var creation = Notification.Create(
                    NotificationId.From(_idGenerator.GetId()),
                    admin.Id,
                    type,
                    title,
                    body,
                    caseId: null,
                    RelatedEntityType,
                    request.Id.Value);
                if (creation.IsSuccess)
                    await _context.Set<Notification>().AddAsync(creation.Value, ct);
            }
        }

        // اعلان درون‌برنامه‌ای + پیامک به کارشناس تخصیص‌یافته
        private async Task NotifyExpertAsync(
            SupplyRequest request, UserId expertId, string typeCode, CancellationToken ct)
        {
            var expertUser = await _context.Set<User>()
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == expertId, ct);
            if (expertUser is null)
                return;

            var type = await SystemLookup.TryGetByCodeAsync(
                _context, SystemLookup.NotificationTypeDomain, typeCode, ct);
            if (type is not null)
            {
                var creation = Notification.Create(
                    NotificationId.From(_idGenerator.GetId()),
                    expertUser.Id,
                    type,
                    title: "درخواست نهادهٔ جدید به شما تخصیص یافت",
                    body: $"درخواست با کد رهگیری {request.TrackingCode} برای بررسی به شما تخصیص یافت. لطفاً پرونده را در پنل کارشناس پیگیری کنید.",
                    caseId: null,
                    RelatedEntityType,
                    request.Id.Value);
                if (creation.IsSuccess)
                    await _context.Set<Notification>().AddAsync(creation.Value, ct);
            }

            // پیامک — در محیط عملیاتی به سرویس پیامک وصل می‌شود (فعلاً لاگ)
            await _smsSender.SendAsync(
                $"{expertUser.PhoneNumber.Value}",
                $"فرتاک: درخواست نهاده با کد رهگیری {request.TrackingCode} به شما تخصیص یافت. لطفاً وارد پنل کارشناس شوید.",
                ct);
        }
    }
}
