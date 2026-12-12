using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.Framework.Queries;
using Fartak.Domain.Catalog;
using Fartak.Domain.Framework;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Catalog.Queries.GetVarietiesByCropCode
{
    public sealed class GetVarietiesByCropCodeQueryHandler
        : IRequestHandler<GetVarietiesByCropCodeQuery, Result<IReadOnlyList<VarietyItemDto>>>
    {
        private readonly IApplicationDbContext _context;

        public GetVarietiesByCropCodeQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyList<VarietyItemDto>>> Handle(
            GetVarietiesByCropCodeQuery request, CancellationToken ct)
        {
            var code = request.CropCode.Trim().ToLowerInvariant();

            var crop = await _context.Set<Crop>().AsNoTracking()
                .Include(c => c.Varieties)
                .FirstOrDefaultAsync(c => c.Code == code, ct);

            // محصول یافت نشد → لیست خالی (فیلد رقم اختیاری است)
            IReadOnlyList<VarietyItemDto> items = crop is null
                ? new List<VarietyItemDto>()
                : crop.Varieties
                    .Where(v => v.IsActive)
                    .Select(v => new VarietyItemDto(v.Id.Value, v.Code, v.Title))
                    .ToList();

            return Result.Success(items);
        }
    }
}
