using FluentValidation;

namespace Fartak.Application.Farmers.Commands.UpdateFarmerProfile
{
    public sealed class UpdateFarmerProfileCommandValidator : AbstractValidator<UpdateFarmerProfileCommand>
    {
        public UpdateFarmerProfileCommandValidator()
        {
            RuleFor(x => x.FarmerId).GreaterThan(0);
            RuleFor(x => x.FullName).MaximumLength(150);
            RuleFor(x => x.NationalId).MaximumLength(10);
            RuleFor(x => x.Village).MaximumLength(120);
            RuleFor(x => x.Address).MaximumLength(500);
        }
    }
}