using System.Collections.Generic;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.Experts.Commands.UpdateExpertProfile
{
    // ویرایش پروفایل کارشناس توسط ادمین — ثبت کارشناس جدید هم از همین مسیر است (upsert):
    // کاربر باید از قبل وجود داشته باشد و نقش Expert داشته باشد؛ اگر پروفایل نداشته باشد ساخته می‌شود.
    //
    // هر پارامتر تهی یعنی «بدون تغییر»؛ استثناها:
    //   Specialty = "" → پاک‌کردن تخصص متنی؛ SpecializationLookupIds = [] → پاک‌کردن همهٔ تخصص‌ها
    //   برای ثبت مکان، هر دو مختصه باید ارسال شود؛ برای پاک‌کردن مکان هر دو null بمانند (فعلاً پاک‌سازی مستقیم نداریم)
    public sealed record UpdateExpertProfileCommand(
        long ExpertUserId,
        string? Specialty,
        IReadOnlyList<long>? SpecializationLookupIds,
        decimal? Latitude,
        decimal? Longitude,
        decimal? Score,
        int? MaxActiveCases,
        int? MaxDailyVisits,
        bool? IsActive) : ICommand<UpdateExpertProfileResult>;

    public sealed record UpdateExpertProfileResult(long ExpertUserId);
}
