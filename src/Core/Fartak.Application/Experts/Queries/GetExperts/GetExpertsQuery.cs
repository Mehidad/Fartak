using System.Collections.Generic;
using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;

namespace Fartak.Application.Experts.Queries.GetExperts
{
    // فهرست کارشناس‌ها برای پنل ادمین — مبنای «تخصیص دستی» و مدیریت تخصص‌ها/امتیاز/ظرفیت
    public sealed record ExpertSpecializationDto(long LookupId, string Code, string Title);

    public sealed record ExpertListItemDto(
        long UserId,
        string? FullName,
        string? Mobile,
        string? Specialty,
        IReadOnlyList<ExpertSpecializationDto> Specializations,
        decimal Score,
        decimal? BaseLatitude,
        decimal? BaseLongitude,
        int MaxActiveCases,
        int MaxDailyVisits,
        int ActiveCases,
        bool IsActive);

    public sealed record ExpertListResult(
        int TotalCount,
        IReadOnlyList<ExpertListItemDto> Items);

    public sealed record GetExpertsQuery() : IQuery<Result<ExpertListResult>>;
}
