using FluentValidation;

namespace Fartak.Application.SupplyRequests.Commands.SubmitSupplyRequest
{
    public sealed class SubmitSupplyRequestCommandValidator : AbstractValidator<SubmitSupplyRequestCommand>
    {
        public SubmitSupplyRequestCommandValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.FarmerId).GreaterThan(0);
        }
    }
}
