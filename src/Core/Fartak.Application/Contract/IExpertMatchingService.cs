using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;

namespace Fartak.Application.Contract
{
    // نتیجهٔ مچ برای یک کارشناس کاندید — تفکیک فاکتورها برای شفافیت ادمین
    // (چرا این کارشناس پیشنهاد شد: تخصص مشترک چند تا، فاصله چند کیلومتر، امتیاز عملکرد چند)
    public sealed record ExpertMatchCandidate(
        long ExpertUserId,
        decimal TotalScore,          // ۰..۱۰۰ — جمع وزن‌دار فاکتورها
        decimal SpecializationScore, // ۰..۶۰ — سهم فاکتور تخصص (مهم‌ترین)
        decimal PerformanceScore,    // ۰..۲۰ — سهم امتیاز/سابقهٔ کارشناس
        decimal DistanceScore,       // ۰..۲۰ — سهم فاصلهٔ کارشناس تا مزرعه
        double? DistanceKm,          // فاصلهٔ واقعی کارشناس تا مزرعه (در صورت وجود هر دو لوکیشن)
        int MatchedSpecializations,  // تعداد تخصص مشترک درخواست و کارشناس
        int RequestedSpecializations,// تعداد تخصص‌های انتخابی کشاورز
        int ActiveCases,             // پرونده‌های فعال فعلی کارشناس
        int MaxActiveCases);         // ظرفیت پروندهٔ فعال کارشناس

    // موتور مچ‌کردن درخواست نهاده با کارشناس:
    //   ۱) تخصص مشترک (وزن ۶۰) — بیشترین هم‌پوشانی تخصص درخواست و تخصص کارشناس
    //   ۲) امتیاز عملکرد کارشناس (وزن ۲۰) — فعلاً همهٔ کارشناس‌ها هم‌سطح‌اند (Score پیش‌فرض ۵۰)
    //   ۳) فاصلهٔ کارشناس تا مزرعه (وزن ۲۰) — تا ۲۵ کیلومتر امتیاز کامل، خطی تا ۲۰۰ کیلومتر صفر
    // کاندیدها فقط کارشناسان «فعال» با ظرفیت پروندهٔ آزاد هستند.
    // وزن‌ها ثابت کد هستند؛ بعداً با دادهٔ واقعی KPI قابل تنظیم می‌شوند.
    public interface IExpertMatchingService
    {
        // رتبه‌بندی کاندیدهای فعالِ دارای ظرفیت برای درخواست داده‌شده — مرتب‌شدهٔ نزولی بر اساس TotalScore
        Task<Result<IReadOnlyList<ExpertMatchCandidate>>> RankCandidatesAsync(
            SupplyRequest request, CancellationToken ct);
    }
}
