using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.SupplyRequests.Assignment;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.AssignExpertToSupplyRequest
{
    public sealed class AssignExpertToSupplyRequestCommandHandler
        : IRequestHandler<AssignExpertToSupplyRequestCommand, Result<AssignExpertToSupplyRequestResult>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly ISupplyRequestAssignmentService _assignmentService;
        private readonly IUnitOfWork _unitOfWork;

        public AssignExpertToSupplyRequestCommandHandler(
            ISupplyRequestRepository supplyRequestRepository,
            ISupplyRequestAssignmentService assignmentService,
            IUnitOfWork unitOfWork)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _assignmentService = assignmentService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AssignExpertToSupplyRequestResult>> Handle(
            AssignExpertToSupplyRequestCommand request, CancellationToken ct)
        {
            // ۱. درخواست باید موجود باشد
            var supplyRequest = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (supplyRequest is null)
                return Result.Failure<AssignExpertToSupplyRequestResult>(
                    SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. تخصیص دستی — چک کارشناس (موجود/فعال/ظرفیت) داخل سرویس تخصیص انجام می‌شود
            var outcome = await _assignmentService.AssignManuallyAsync(
                supplyRequest, UserId.From(request.ExpertUserId), request.Note, ct);
            if (outcome.IsFailure)
                return Result.Failure<AssignExpertToSupplyRequestResult>(outcome.Error);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(new AssignExpertToSupplyRequestResult(
                supplyRequest.Id.Value, outcome.Value.ExpertUserId!.Value));
        }
    }
}
