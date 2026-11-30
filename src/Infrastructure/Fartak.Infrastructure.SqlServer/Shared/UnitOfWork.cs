
using Fartak.Application.Contract;
using Microsoft.EntityFrameworkCore.Storage;

namespace Fartak.Infrastructure.SqlServer.Shared
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly FartakDbContext _dbContext;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(FartakDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _dbContext.SaveChangesAsync(cancellationToken);
        }


        public async Task BeginTransactionAsync(CancellationToken ct)
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync(CancellationToken ct)
        {
            await _transaction.CommitAsync();
        }
    }
}
