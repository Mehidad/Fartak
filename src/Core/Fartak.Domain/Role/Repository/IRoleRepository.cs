using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Domain.Role.Repository
{
    public interface IRoleRepository
    {
        Task<Role?> GetByIdAsync(RoleId id, CancellationToken cancellationToken);
        Task AddAsync(Role role, CancellationToken cancellationToken);

        // برای بررسی یکتایی کد نقش در زمان ساخت یا ویرایش
        Task<bool> IsCodeUniqueAsync(string code, CancellationToken cancellationToken, RoleId? currentId = null);
    }
}
