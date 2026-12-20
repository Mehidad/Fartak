using FluentValidation;

namespace Fartak.Application.Lookups.Queries.GetLookupsByDomain
{
    public sealed class GetLookupsByDomainQueryValidator : AbstractValidator<GetLookupsByDomainQuery>
    {
        public GetLookupsByDomainQueryValidator()
        {
            RuleFor(x => x.Domain)
                .NotEmpty()
                .MaximumLength(50);
        }
    }
}
