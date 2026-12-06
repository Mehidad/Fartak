using Fartak.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Domain.User.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(UserId id, CancellationToken ct);
        Task<User?> GetByPhoneAsync(Phone phone, CancellationToken ct);
        Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct);
        Task AddAsync(User user, CancellationToken ct);
    }
}
