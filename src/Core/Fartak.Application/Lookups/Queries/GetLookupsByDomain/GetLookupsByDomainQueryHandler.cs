using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Lookups.Queries.GetLookupsByDomain
{
    public sealed class GetLookupsByDomainQueryHandler
        : IRequestHandler<GetLookupsByDomainQuery, Result<IReadOnlyList<LookupItemDto>>>
    {
        private readonly IApplicationDbContext _context;

        public GetLookupsByDomainQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyList<LookupItemDto>>> Handle(
            GetLookupsByDomainQuery request, CancellationToken ct)
        {
            var domain = request.Domain.Trim();

            var rows = await _context.Set<Fartak.Domain.Lookup.Lookup>().AsNoTracking()
                .Where(l => l.Domain == domain && l.IsActive)
                .ToListAsync(ct);

            var items = rows
                .OrderBy(l => l.SortOrder)
                .Select(l => new LookupItemDto(l.Id.Value, l.Code, l.Title, l.SortOrder))
                .ToList();

            return Result.Success<IReadOnlyList<LookupItemDto>>(items);
        }
    }
}
