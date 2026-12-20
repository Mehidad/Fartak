using FluentValidation;

namespace Fartak.Application.SupplyRequests.Commands.AssignExpertToSupplyRequest
{
    public sealed class AssignExpertToSupplyRequestCommandValidator
        : AbstractValidator<AssignExpertToSupplyRequestCommand>
    {
        public AssignExpertToSupplyRequestCommandValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.ExpertUserId).GreaterThan(0);
            RuleFor(x => x.Note).MaximumLength(500);
        }
    }
}
