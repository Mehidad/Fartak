using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;

namespace Fartak.Application.Farmers.Queries.GetFarmerSummary
{
    // خلاصهٔ کشاورز برای پیش‌پرکردن بخش ۱ فرم درخواست نهاده (نمایشی/فقط‌خواندنی)
    public sealed record GetFarmerSummaryQuery(long FarmerId) : IQuery<Result<FarmerSummaryDto>>;

    public sealed record FarmerSummaryDto(
        bool HasProfile,
        string? FullName,
        string? Phone,
        string? NationalId,
        long? RegionId,
        string? RegionName,
        string? Village);
}
