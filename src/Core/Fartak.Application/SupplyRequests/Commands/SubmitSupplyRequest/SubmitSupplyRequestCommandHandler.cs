using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.SubmitSupplyRequest
{
    public sealed class SubmitSupplyRequestCommandHandler
        : IRequestHandler<SubmitSupplyRequestCommand, Result<SubmitSupplyRequestResult>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SubmitSupplyRequestCommandHandler(
            IApplicationDbContext context,
            ISupplyRequestRepository supplyRequestRepository,
            IUnitOfWork unitOfWork)
        {
            _context = context;
            _supplyRequestRepository = supplyRequestRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<SubmitSupplyRequestResult>> Handle(
            SubmitSupplyRequestCommand request, CancellationToken ct)
        {
            // ۱. درخواست باید موجود باشد
            var supplyRequest = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (supplyRequest is null)
                return Result.Failure<SubmitSupplyRequestResult>(SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. فقط صاحب درخواست حق ثبت دارد
            if (supplyRequest.FarmerId.Value != request.FarmerId)
                return Result.Failure<SubmitSupplyRequestResult>(SupplyRequestErrors.NotOwner(request.FarmerId));

            // ۳. گذار وضعیت با کد «submitted» از جدول lookups
            var submittedStatus = await SupplyRequestStatusLookup.GetByCodeAsync(
                _context, SupplyRequestStatusLookup.Submitted, ct);
            if (submittedStatus.IsFailure)
                return Result.Failure<SubmitSupplyRequestResult>(submittedStatus.Error);

            // ۴. منطق دامنه: کامل‌بودن فرم داخل خود aggregate چک می‌شود
            var submitResult = supplyRequest.Submit(submittedStatus.Value);
            if (submitResult.IsFailure)
                return Result.Failure<SubmitSupplyRequestResult>(submitResult.Error);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(new SubmitSupplyRequestResult(
                supplyRequest.Id.Value,
                supplyRequest.TrackingCode,
                supplyRequest.SubmittedAt!.Value));
        }
    }
}
