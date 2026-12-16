using FluentValidation;

namespace Fartak.Application.Experts.Commands.UpdateExpertProfile
{
    public sealed class UpdateExpertProfileCommandValidator : AbstractValidator<UpdateExpertProfileCommand>
    {
        public UpdateExpertProfileCommandValidator()
        {
            RuleFor(x => x.ExpertUserId).GreaterThan(0);

            RuleFor(x => x.Specialty)
                .MaximumLength(120)
                .WithMessage("تخصص کارشناس نباید بیش از ۱۲۰ کاراکتر باشد.");

            RuleFor(x => x.SpecializationLookupIds)
                .Must(ids => ids is null || ids.Count <= 20)
                    .WithMessage("حداکثر ۲۰ تخصص برای هر کارشناس قابل ثبت است.")
                .ForEach(id => id.GreaterThan(0));

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m).When(x => x.Latitude.HasValue)
                .WithMessage("عرض جغرافیایی باید بین -۹۰ و ۹۰ باشد.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m).When(x => x.Longitude.HasValue)
                .WithMessage("طول جغرافیایی باید بین -۱۸۰ و ۱۸۰ باشد.");

            RuleFor(x => x.Score)
                .InclusiveBetween(0m, 100m).When(x => x.Score.HasValue)
                .WithMessage("امتیاز کارشناس باید عددی بین ۰ تا ۱۰۰ باشد.");

            RuleFor(x => x.MaxActiveCases)
                .InclusiveBetween(0, 100).When(x => x.MaxActiveCases.HasValue)
                .WithMessage("حداکثر پرونده‌های فعال باید عددی بین ۰ تا ۱۰۰ باشد.");

            RuleFor(x => x.MaxDailyVisits)
                .InclusiveBetween(0, 20).When(x => x.MaxDailyVisits.HasValue)
                .WithMessage("حداکثر بازدیدهای روزانه باید عددی بین ۰ تا ۲۰ باشد.");
        }
    }
}
