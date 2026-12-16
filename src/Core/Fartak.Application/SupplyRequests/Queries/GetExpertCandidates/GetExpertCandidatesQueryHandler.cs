using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Application.SupplyRequests.Queries.DTO;
using Fartak.Domain.Framework;
using Fartak.Domain.SupplyRequest;
using Fartak.Domain.SupplyRequest.Repository;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;

namespace Fartak.Application.SupplyRequests.Queries.GetExpertCandidates
{
    public sealed class GetExpertCandidatesQueryHandler
        : IRequestHandler<GetExpertCandidatesQuery, Result<ExpertCandidatesResult>>
    {
        private readonly ISupplyRequestRepository _supplyRequestRepository;
        private readonly IExpertMatchingService _matching;
        private readonly IUserRepository _userRepository;

        public GetExpertCandidatesQueryHandler(
            ISupplyRequestRepository supplyRequestRepository,
            IExpertMatchingService matching,
            IUserRepository userRepository)
        {
            _supplyRequestRepository = supplyRequestRepository;
            _matching = matching;
            _userRepository = userRepository;
        }

        public async Task<Result<ExpertCandidatesResult>> Handle(
            GetExpertCandidatesQuery request, CancellationToken ct)
        {
            // ۱. درخواست باید موجود باشد (ادمین به همهٔ درخواست‌ها دسترسی دارد)
            var supplyRequest = await _supplyRequestRepository.GetByIdAsync(
                SupplyRequestId.From(request.RequestId), ct);
            if (supplyRequest is null)
                return Result.Failure<ExpertCandidatesResult>(
                    SupplyRequestErrors.NotFound(request.RequestId));

            // ۲. رتبه‌بندی کاندیدها با موتور مچ
            var ranked = await _matching.RankCandidatesAsync(supplyRequest, ct);
            if (ranked.IsFailure)
                return Result.Failure<ExpertCandidatesResult>(ranked.Error);

            // ۳. نام نمایشی کارشناس‌ها
            var nameById = new Dictionary<long, string?>();
            foreach (var candidate in ranked.Value)
            {
                if (nameById.ContainsKey(candidate.ExpertUserId))
                    continue;

                var user = await _userRepository.GetByIdAsync(UserId.From(candidate.ExpertUserId), ct);
                nameById[candidate.ExpertUserId] = user?.FullName;
            }

            var dtos = ranked.Value.Select(c => new ExpertCandidateDto(
                c.ExpertUserId,
                nameById.TryGetValue(c.ExpertUserId, out var name) ? name : null,
                c.TotalScore,
                c.SpecializationScore,
                c.PerformanceScore,
                c.DistanceScore,
                c.DistanceKm,
                c.MatchedSpecializations,
                c.RequestedSpecializations,
                c.ActiveCases,
                c.MaxActiveCases)).ToList();

            return Result.Success(new ExpertCandidatesResult(request.RequestId, dtos));
        }
    }
}
