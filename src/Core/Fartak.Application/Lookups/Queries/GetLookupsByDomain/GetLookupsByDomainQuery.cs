using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;

namespace Fartak.Application.Lookups.Queries.GetLookupsByDomain
{
    // مقادیر فعال یک دامنهٔ فهرست برای کامبوهای فرم درخواست نهاده
    public sealed record GetLookupsByDomainQuery(string Domain)
        : IQuery<Result<IReadOnlyList<LookupItemDto>>>;

    public sealed record LookupItemDto(long Id, string Code, string Title, int SortOrder);
}
