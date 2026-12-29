using FluentValidation;

namespace Fartak.Application.SupplyRequests.Commands.RescheduleExpertVisit
{
    public sealed class RescheduleExpertVisitCommandValidator : AbstractValidator<RescheduleExpertVisitCommand>
    {
        public RescheduleExpertVisitCommandValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.ExpertUserId).GreaterThan(0);
            RuleFor(x => x.ScheduledAtUtc).NotEmpty().WithMessage("زمان بازدید ارسال نشده است.");
        }
    }
}
