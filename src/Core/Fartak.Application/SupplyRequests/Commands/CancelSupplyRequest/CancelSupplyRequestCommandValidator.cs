using FluentValidation;

namespace Fartak.Application.SupplyRequests.Commands.CancelSupplyRequest
{
    public sealed class CancelSupplyRequestCommandValidator : AbstractValidator<CancelSupplyRequestCommand>
    {
        public CancelSupplyRequestCommandValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.FarmerId).GreaterThan(0);
        }
    }
}
