using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.CancelSupplyRequest
{
    public sealed class CancelSupplyRequestCommandHandler : IRequestHandler<CancelSupplyRequestCommand, Result>
    {
        private readonly IApplicationDbContext _context;
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CancelSupplyRequestCommandHandler(
            IApplicationDbContext context,
            ISupplyRequestRepository supplyRequestRepository,
            IUnitOfWork unitOfWork)
        {
            _context = context;
            _supplyRequestRepository = supplyRequestRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CancelSupplyRequestCommand request, CancellationToken ct)
        {
            // ۱. درخواست باید موجود باشد
            var supplyRequest = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (supplyRequest is null)
                return Result.Failure(SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. فقط صاحب درخواست حق لغو دارد
            if (supplyRequest.FarmerId.Value != request.FarmerId)
                return Result.Failure(SupplyRequestErrors.NotOwner(request.FarmerId));

            // ۳. گذار وضعیت با کد «canceled» از جدول lookups
            var canceledStatus = await SupplyRequestStatusLookup.GetByCodeAsync(
                _context, SupplyRequestStatusLookup.Canceled, ct);
            if (canceledStatus.IsFailure)
                return Result.Failure(canceledStatus.Error);

            var cancelResult = supplyRequest.Cancel(canceledStatus.Value);
            if (cancelResult.IsFailure)
                return Result.Failure(cancelResult.Error);

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
    }
}
