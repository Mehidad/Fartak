using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Infrastructure.SqlServer.SupplyRequest
{
    public sealed class SupplyRequestRepository : ISupplyRequestRepository
    {
        private readonly IApplicationDbContext _context;

        public SupplyRequestRepository(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Fartak.Domain.SupplyRequest.SupplyRequest?> GetByIdAsync(
            SupplyRequestId id, CancellationToken cancellationToken)
        {
            return await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>()
                .Include(x => x.Needs)
                .Include(x => x.Specializations)
                // گزارش‌های بازدید + چک‌لیست‌ها — برای ثبت گزارش تازه و نمایش جزئیات پروندهٔ کارشناس
                .Include(x => x.Visits)
                    .ThenInclude(v => v.ChecklistItems)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<Fartak.Domain.SupplyRequest.SupplyRequest>> GetByFarmerAsync(
            UserId farmerId, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var rows = await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>()
                .AsNoTracking()
                .Include(x => x.Needs)
                .Where(x => x.FarmerId == farmerId)
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return rows;
        }

        public async Task<int> CountByFarmerAsync(UserId farmerId, CancellationToken cancellationToken)
        {
            return await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>()
                .AsNoTracking()
                .CountAsync(x => x.FarmerId == farmerId, cancellationToken);
        }

        // پرونده‌های تخصیص‌یافته به کارشناس — مرتب بر اساس زمان تخصیص (جدیدترین اول)
        public async Task<IReadOnlyList<Fartak.Domain.SupplyRequest.SupplyRequest>> GetByExpertAsync(
            UserId expertId, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var rows = await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>()
                .AsNoTracking()
                .Include(x => x.Needs)
                .Where(x => x.AssignedExpertId == expertId)
                .OrderByDescending(x => x.AssignedAt ?? x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return rows;
        }

        public async Task<int> CountByExpertAsync(UserId expertId, CancellationToken cancellationToken)
        {
            return await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>()
                .AsNoTracking()
                .CountAsync(x => x.AssignedExpertId == expertId, cancellationToken);
        }

        public async Task AddAsync(
            Fartak.Domain.SupplyRequest.SupplyRequest supplyRequest, CancellationToken cancellationToken)
        {
            await _context.Set<Fartak.Domain.SupplyRequest.SupplyRequest>().AddAsync(supplyRequest, cancellationToken);
        }
    }
}
