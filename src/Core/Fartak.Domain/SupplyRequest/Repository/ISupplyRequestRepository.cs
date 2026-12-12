using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Domain.User;

namespace Fartak.Domain.SupplyRequest.Repository
{
    public interface ISupplyRequestRepository
    {
        Task<SupplyRequest?> GetByIdAsync(SupplyRequestId id, CancellationToken cancellationToken);

        Task<IReadOnlyList<SupplyRequest>> GetByFarmerAsync(
            UserId farmerId, int pageNumber, int pageSize, CancellationToken cancellationToken);

        Task<int> CountByFarmerAsync(UserId farmerId, CancellationToken cancellationToken);

        Task AddAsync(SupplyRequest supplyRequest, CancellationToken cancellationToken);
    }
}
