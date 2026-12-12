using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.CreateSupplyRequest
{
    public sealed class CreateSupplyRequestCommandHandler
        : IRequestHandler<CreateSupplyRequestCommand, Result<CreateSupplyRequestResult>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IUserRepository _userRepository;
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;

        public CreateSupplyRequestCommandHandler(
            IApplicationDbContext context,
            IUserRepository userRepository,
            ISupplyRequestRepository supplyRequestRepository,
            IUnitOfWork unitOfWork,
            IIdGenerator<long> idGenerator)
        {
            _context = context;
            _userRepository = userRepository;
            _supplyRequestRepository = supplyRequestRepository;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }

        public async Task<Result<CreateSupplyRequestResult>> Handle(
            CreateSupplyRequestCommand request, CancellationToken ct)
        {
            // ۱. کشاورز باید واقعاً وجود داشته باشد
            var farmer = await _userRepository.GetByIdAsync(UserId.From(request.FarmerId), ct);
            if (farmer is null)
                return Result.Failure<CreateSupplyRequestResult>(UserErrors.NotFound(request.FarmerId));

            // ۲. شناسه‌های فرم (کامبوها) باید ردیف فعالِ دامنهٔ درست باشند
            var form = await SupplyRequestFormResolver.ResolveAsync(
                _context, ct,
                landOwnershipLookupId: request.LandOwnershipLookupId,
                soilTestStatusLookupId: request.SoilTestStatusLookupId,
                waterSourceLookupId: request.WaterSourceLookupId,
                waterAccessLookupId: request.WaterAccessLookupId,
                irrigationTypeLookupId: request.IrrigationTypeLookupId,
                regionId: request.RegionId,
                varietyId: request.VarietyId,
                needLookupIds: request.NeedLookupIds);
            if (form.IsFailure)
                return Result.Failure<CreateSupplyRequestResult>(form.Error);

            // ۳. وضعیت اولیه = پیش‌نویس
            var draftStatus = await SupplyRequestStatusLookup.GetByCodeAsync(
                _context, SupplyRequestStatusLookup.Draft, ct);
            if (draftStatus.IsFailure)
                return Result.Failure<CreateSupplyRequestResult>(draftStatus.Error);

            // ۴. شناسه + کد رهگیری (SR-{snowflake})
            var id = SupplyRequestId.From(_idGenerator.GetId());
            var trackingCode = $"SR-{id.Value}";

            // ۵. شناسهٔ ردیف‌های نیاز هم طبق قرارداد پروژه در Application تولید می‌شود
            var needs = form.Value.Needs
                .Select(n => (SupplyRequestNeedId.From(_idGenerator.GetId()), n))
                .ToList();

            var createResult = SupplyRequest.Create(
                id,
                farmer.Id,
                trackingCode,
                draftStatus.Value,
                request.FarmerFullName,
                SupplyRequestFormResolver.NormalizeDigits(request.NationalId),
                SupplyRequestFormResolver.NormalizeDigits(request.Mobile),
                form.Value.Region,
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
                needs);
            if (createResult.IsFailure)
                return Result.Failure<CreateSupplyRequestResult>(createResult.Error);

            // ۶. اگر دکمهٔ «ثبت درخواست و ادامه» زده شده، همان لحظه ثبت نهایی می‌کنیم
            if (!request.IsDraft)
            {
                var submittedStatus = await SupplyRequestStatusLookup.GetByCodeAsync(
                    _context, SupplyRequestStatusLookup.Submitted, ct);
                if (submittedStatus.IsFailure)
                    return Result.Failure<CreateSupplyRequestResult>(submittedStatus.Error);

                var submitResult = createResult.Value.Submit(submittedStatus.Value);
                if (submitResult.IsFailure)
                    return Result.Failure<CreateSupplyRequestResult>(submitResult.Error);
            }

            await _supplyRequestRepository.AddAsync(createResult.Value, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(new CreateSupplyRequestResult(id.Value, trackingCode, request.IsDraft));
        }
    }
}
