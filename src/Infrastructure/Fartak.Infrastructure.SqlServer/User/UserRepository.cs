using Fartak.Application.Contract;
using Fartak.Domain.Common;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using Microsoft.EntityFrameworkCore;


namespace Fartak.Infrastructure.SqlServer.User
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly IApplicationDbContext _context;

        public UserRepository(IApplicationDbContext context) => _context = context;

 

        async Task<Domain.User.User?> IUserRepository.GetByIdAsync(UserId id, CancellationToken ct)
        {
          return await _context.Set<Domain.User.User>().FirstOrDefaultAsync(x => x.Id == id, ct);
        }

       async Task<Domain.User.User?> IUserRepository.GetByPhoneAsync(Phone phone, CancellationToken ct)
        {
            return await _context.Set<Domain.User.User>().FirstOrDefaultAsync(x => x.PhoneNumber == phone, ct);
        }

        async Task<Domain.User.User?> IUserRepository.GetByRefreshTokenAsync(string refreshToken, CancellationToken ct)
        {
            return await _context.Set<Domain.User.User>().FirstOrDefaultAsync(
                x => x.RefreshToken != null && x.RefreshToken.Token == refreshToken, ct);
        }

        public async Task AddAsync(Domain.User.User user, CancellationToken ct)
        {
             await _context.Set<Domain.User.User>().AddAsync(user, ct);
        }
    }
}
