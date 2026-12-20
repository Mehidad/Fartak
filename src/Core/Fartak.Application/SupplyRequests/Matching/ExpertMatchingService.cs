using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.ExpertProfile;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests.Matching
{
    // موتور مچ‌کردن درخواست نهاده با کارشناس — اولویت‌ها طبق تصمیم محصول:
    //   ۱) تخصص (وزن ۶۰) — مهم‌ترین فاکتور در شروع کار
    //   ۲) امتیاز عملکرد/سابقهٔ کارشناس (وزن ۲۰) — در ابتدای کار همه هم‌سطح‌اند (Score پیش‌فرض ۵۰)؛
    //      بعداً از KPI واقعی (عملکرد پیش‌بینی‌شده در برابر نهایی + امتیاز کشاورز) پر می‌شود
    //   ۳) فاصلهٔ کارشناس تا مزرعه (وزن ۲۰) — وقتی کاربران زیاد شدند مهم می‌شود
    //
    // کاندیدها: کارشناسان فعال (ExpertProfile.IsActive) که ظرفیت پروندهٔ فعال آن‌ها پر نشده باشد.
    // خروجی مرتب‌شدهٔ نزولی است؛ فراخواننده (تخصیص خودکار/کاندیدهای ادمین) ردیف اول را انتخاب می‌کند.
    public sealed class ExpertMatchingService : IExpertMatchingService
    {
        // وزن فاکتورها — مجموع باید ۱۰۰ باشد؛ برای تنظیم بعدی با دادهٔ واقعی
        public const decimal WeightSpecialization = 60m;
        public const decimal WeightPerformance = 20m;
        public const decimal WeightDistance = 20m;

        // منحنی فاصله: تا ۲۵ کیلومتر امتیاز کامل، به‌صورت خطی تا ۲۰۰ کیلومتر صفر می‌شود
        public const double FullScoreDistanceKm = 25.0;
        public const double ZeroScoreDistanceKm = 200.0;

        private readonly IApplicationDbContext _context;

        public ExpertMatchingService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyList<ExpertMatchCandidate>>> RankCandidatesAsync(
            SupplyRequest request, CancellationToken ct)
        {
            if (request is null)
                return Result.Failure<IReadOnlyList<ExpertMatchCandidate>>(Error.NullValue);

            // ۱. کارشناسان فعال به‌همراه تخصص‌ها
            var experts = await _context.Set<ExpertProfile>()
                .AsNoTracking()
                .Include(e => e.Specializations)
                .Where(e => e.IsActive)
                .ToListAsync(ct);

            if (experts.Count == 0)
                return Result.Success<IReadOnlyList<ExpertMatchCandidate>>(Array.Empty<ExpertMatchCandidate>());

            // ۲. تعداد پروندهٔ فعال هر کارشناس = درخواست‌های تخصیص‌یافتهٔ لغونشده
            //    (فقط ستون‌های لازم خوانده می‌شود و تجمیع در حافظه انجام می‌گیرد — جدول فعلاً کوچک است)
            var assignedRows = await _context.Set<SupplyRequest>()
                .AsNoTracking()
                .Where(r => r.AssignedExpertId != null && r.CanceledAt == null)
                .Select(r => new { r.Id, ExpertId = r.AssignedExpertId! })
                .ToListAsync(ct);

            var activeCaseCounts = assignedRows
                .GroupBy(x => x.ExpertId.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            // ۳. تخصص‌های موردنیاز درخواست
            var requested = request.Specializations
                .Select(s => s.Id.Value)
                .ToHashSet();

            var candidates = new List<ExpertMatchCandidate>();

            foreach (var expert in experts)
            {
                // ظرفیت — کارشناس بدون ظرفیتِ آزاد از مچ حذف می‌شود
                var activeCases = activeCaseCounts.TryGetValue(expert.Id.Value, out var count) ? count : 0;
                if (activeCases >= expert.MaxActiveCases)
                    continue;

                // فاکتور ۱: تخصص مشترک — نسبت تخصص‌های مشترک به تخصص‌های درخواست
                var matched = expert.Specializations.Count(s => requested.Contains(s.Id.Value));
                var specializationRatio = requested.Count == 0
                    ? 0.5m   // درخواست بدون تخصص؟ (نباید رخ دهد — Submit چک می‌کند) — امتیاز خنثی
                    : (decimal)matched / requested.Count;

                // فاکتور ۲: فاصلهٔ کارشناس تا مزرعه — بدون لوکیشن = امتیاز خنثی
                var distanceKm = HaversineKm(
                    request.Latitude, request.Longitude,
                    expert.BaseLatitude, expert.BaseLongitude);
                var distanceRatio = distanceKm is null ? 0.5m : DistanceFactor(distanceKm.Value);

                // فاکتور ۳: امتیاز عملکرد کارشناس (۰..۱۰۰ → نسبت)
                var performanceRatio = expert.Score / ExpertProfile.MaxScore;

                var specializationScore = decimal.Round(WeightSpecialization * specializationRatio, 1);
                var distanceScore = decimal.Round(WeightDistance * distanceRatio, 1);
                var performanceScore = decimal.Round(WeightPerformance * performanceRatio, 1);
                var totalScore = specializationScore + distanceScore + performanceScore;

                candidates.Add(new ExpertMatchCandidate(
                    expert.Id.Value,
                    totalScore,
                    specializationScore,
                    performanceScore,
                    distanceScore,
                    distanceKm,
                    matched,
                    requested.Count,
                    activeCases,
                    expert.MaxActiveCases));
            }

            var ranked = candidates
                .OrderByDescending(c => c.TotalScore)
                .ThenByDescending(c => c.MatchedSpecializations)
                .ThenBy(c => c.DistanceKm ?? double.MaxValue)
                .ToList();

            return Result.Success<IReadOnlyList<ExpertMatchCandidate>>(ranked);
        }

        // فاصلهٔ هوابرین (کیلومتر) بین دو نقطه — هر مختصهٔ غایب یعنی «فاصلهٔ نامعلوم»
        private static double? HaversineKm(
            decimal? requestLatitude, decimal? requestLongitude,
            decimal? expertLatitude, decimal? expertLongitude)
        {
            if (requestLatitude is null || requestLongitude is null ||
                expertLatitude is null || expertLongitude is null)
                return null;

            const double EarthRadiusKm = 6371.0;

            double lat1 = (double)requestLatitude;
            double lng1 = (double)requestLongitude;
            double lat2 = (double)expertLatitude;
            double lng2 = (double)expertLongitude;

            double dLat = ToRadians(lat2 - lat1);
            double dLng = ToRadians(lng2 - lng1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                     + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2))
                     * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

            return 2 * EarthRadiusKm * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;

        // تا ۲۵ کیلومتر = ۱؛ بین ۲۵ تا ۲۰۰ کیلومتر خطی تا ۰؛ بیشتر از ۲۰۰ = ۰
        private static decimal DistanceFactor(double distanceKm)
        {
            if (distanceKm <= FullScoreDistanceKm)
                return 1m;

            if (distanceKm >= ZeroScoreDistanceKm)
                return 0m;

            var ratio = (ZeroScoreDistanceKm - distanceKm) / (ZeroScoreDistanceKm - FullScoreDistanceKm);
            return (decimal)ratio;
        }
    }
}
