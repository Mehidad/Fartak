using FluentValidation;

namespace Fartak.Application.SupplyRequests.Commands.CreateSupplyRequest
{
    public sealed class CreateSupplyRequestCommandValidator : AbstractValidator<CreateSupplyRequestCommand>
    {
        public CreateSupplyRequestCommandValidator()
        {
            RuleFor(x => x.FarmerId).GreaterThan(0);

             RuleFor(x => x.LandAddress).MaximumLength(500);
            RuleFor(x => x.ExtraNote).MaximumLength(1000);

            RuleFor(x => x.VarietyId).GreaterThan(0).When(x => x.VarietyId.HasValue);
            RuleFor(x => x.LandOwnershipLookupId).GreaterThan(0).When(x => x.LandOwnershipLookupId.HasValue);
            RuleFor(x => x.SoilTestStatusLookupId).GreaterThan(0).When(x => x.SoilTestStatusLookupId.HasValue);
            RuleFor(x => x.WaterSourceLookupId).GreaterThan(0).When(x => x.WaterSourceLookupId.HasValue);
            RuleFor(x => x.WaterAccessLookupId).GreaterThan(0).When(x => x.WaterAccessLookupId.HasValue);
            RuleFor(x => x.IrrigationTypeLookupId).GreaterThan(0).When(x => x.IrrigationTypeLookupId.HasValue);

            RuleFor(x => x.TotalAreaHectares).GreaterThanOrEqualTo(0).When(x => x.TotalAreaHectares.HasValue);
            RuleFor(x => x.WheatAreaHectares).GreaterThanOrEqualTo(0).When(x => x.WheatAreaHectares.HasValue);

            RuleFor(x => x.NeedLookupIds)
                .Must(ids => ids is null || ids.Count <= 8)
                    .WithMessage("حداکثر ۸ مورد نیاز قابل انتخاب است.")
                .ForEach(id => id.GreaterThan(0));

            RuleFor(x => x.SpecializationLookupIds)
                .Must(ids => ids is null || ids.Count <= 5)
                    .WithMessage("حداکثر ۵ تخصص موردنیاز قابل انتخاب است.")
                .ForEach(id => id.GreaterThan(0));

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m).When(x => x.Latitude.HasValue)
                .WithMessage("عرض جغرافیایی مزرعه باید بین -۹۰ و ۹۰ باشد.");
            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m).When(x => x.Longitude.HasValue)
                .WithMessage("طول جغرافیایی مزرعه باید بین -۱۸۰ و ۱۸۰ باشد.");
        }
    }
}
