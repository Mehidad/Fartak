using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.UpdateSupplyRequestDraft
{
    public sealed class UpdateSupplyRequestDraftCommandHandler : IRequestHandler<UpdateSupplyRequestDraftCommand, Result>
    {
        private readonly IApplicationDbContext _context;
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;

        public UpdateSupplyRequestDraftCommandHandler(
            IApplicationDbContext context,
            ISupplyRequestRepository supplyRequestRepository,
            IUnitOfWork unitOfWork,
            IIdGenerator<long> idGenerator)
        {
            _context = context;
            _supplyRequestRepository = supplyRequestRepository;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }

        public async Task<Result> Handle(UpdateSupplyRequestDraftCommand request, CancellationToken ct)
        {
            // ۱. درخواست باید موجود باشد
            var supplyRequest = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (supplyRequest is null)
                return Result.Failure(SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. فقط صاحب درخواست حق ویرایش دارد
            if (supplyRequest.FarmerId.Value != request.FarmerId)
                return Result.Failure(SupplyRequestErrors.NotOwner(request.FarmerId));

            // ۳. شناسه‌های فرم (کامبوها) باید ردیف فعالِ دامنهٔ درست باشند
            var form = await SupplyRequestFormResolver.ResolveAsync(
                _context, ct,
                landOwnershipLookupId: request.LandOwnershipLookupId,
                soilTestStatusLookupId: request.SoilTestStatusLookupId,
                waterSourceLookupId: request.WaterSourceLookupId,
                waterAccessLookupId: request.WaterAccessLookupId,
                irrigationTypeLookupId: request.IrrigationTypeLookupId,
                 varietyId: request.VarietyId,
                needLookupIds: request.NeedLookupIds,
                specializationLookupIds: request.SpecializationLookupIds);
            if (form.IsFailure)
                return Result.Failure(form.Error);

            // ۴. شناسه‌های تازه برای ردیف‌های نیاز (Replace کامل)
            var needs = form.Value.Needs
                .Select(n => (SupplyRequestNeedId.From(_idGenerator.GetId()), n))
                .ToList();

            var updateResult = supplyRequest.UpdateDraft(
     request.TotalAreaHectares,
     request.WheatAreaHectares,
     form.Value.LandOwnershipId,
     form.Value.Variety,
     request.LandAddress,
     form.Value.SoilTestStatusId,
     form.Value.WaterSourceId,
     form.Value.WaterAccessId,
     form.Value.IrrigationTypeId,
     request.ExtraNote,
     needs,
     request.Latitude,
     request.Longitude,
     form.Value.Specializations,
     request.FarmTitle,
     request.PlantedAtUtc);
            if (updateResult.IsFailure)
                return Result.Failure(updateResult.Error);

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
    }
}
