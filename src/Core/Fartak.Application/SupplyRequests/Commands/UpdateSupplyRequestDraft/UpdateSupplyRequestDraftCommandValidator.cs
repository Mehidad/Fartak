using FluentValidation;

namespace Fartak.Application.SupplyRequests.Commands.UpdateSupplyRequestDraft
{
    public sealed class UpdateSupplyRequestDraftCommandValidator : AbstractValidator<UpdateSupplyRequestDraftCommand>
    {
        public UpdateSupplyRequestDraftCommandValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.FarmerId).GreaterThan(0);

            RuleFor(x => x.FarmerFullName).MaximumLength(150);
            RuleFor(x => x.NationalId).MaximumLength(10);
            RuleFor(x => x.Mobile).MaximumLength(15);
            RuleFor(x => x.LandAddress).MaximumLength(500);
            RuleFor(x => x.ExtraNote).MaximumLength(1000);

            RuleFor(x => x.RegionId).GreaterThan(0).When(x => x.RegionId.HasValue);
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
        }
    }
}
