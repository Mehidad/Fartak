using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Role;
using Fartak.Domain.Role.Repository;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Infrastructure.SqlServer.Role
{ 
    public sealed class RoleRepository : Domain.Role.Repository.IRoleRepository
    {
        private readonly IApplicationDbContext _context; // یا DbContext مستقیم

        public RoleRepository(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Fartak.Domain.Role.Role?> GetByIdAsync(RoleId id, CancellationToken cancellationToken)
        {
            // چون QueryFilter در Configuration گذاشتیم، نیازی به چک کردن IsDeleted نیست
            return await _context.Set<Fartak.Domain.Role.Role>()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(Fartak.Domain.Role.Role role, CancellationToken cancellationToken)
        {
            await _context.Set<Fartak.Domain.Role.Role>().AddAsync(role, cancellationToken);
        }

        public async Task<bool> IsCodeUniqueAsync(string code, CancellationToken cancellationToken, RoleId? currentId = null)
        {
            var normalizedCode = code.Trim().ToUpperInvariant();

            var query = _context.Set<Fartak.Domain.Role.Role>().AsNoTracking();

            // اگر در حال ویرایش بودیم، خود رکورد فعلی را از چک کردن خارج می‌کنیم
            if (currentId != null)
            {
                query = query.Where(x => x.Id != currentId);
            }

            return !await query.AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        }
    }
}
