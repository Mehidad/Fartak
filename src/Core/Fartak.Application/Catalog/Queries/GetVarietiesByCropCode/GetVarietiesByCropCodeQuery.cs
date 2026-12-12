using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;

namespace Fartak.Application.Catalog.Queries.GetVarietiesByCropCode
{
    // رقم‌های فعال یک محصول برای کامبو «رقم گندم» فرم درخواست نهاده
    public sealed record GetVarietiesByCropCodeQuery(string CropCode = "wheat")
        : IQuery<Result<IReadOnlyList<VarietyItemDto>>>;

    public sealed record VarietyItemDto(long Id, string Code, string Title);
}
