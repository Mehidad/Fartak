using Fartak.Domain.Common;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    // تخصص موردنیاز درخواست نهاده (جدول supply_request_specializations) — چیپ چندانتخابی
    // «تخصص موردنیاز» در فرم کشاورز؛ مقدار lookup از دامنهٔ expert_specialization
    // (همان دامنه‌ای که تخصص کارشناس‌ها از آن خوانده می‌شود تا مچ‌کردن بر مبنای مشترک انجام شود)
    //
    // فرزندِ ریشه؛ فقط از طریق SupplyRequest.ReplaceSpecializations ساخته می‌شود و
    // یکتایی (request_id, lookup_id) در مرز والد تضمین می‌شود.
    public sealed class SupplyRequestSpecialization : Entity<LookupId>
    {
        private SupplyRequestSpecialization() { } // برای EF Core

        private SupplyRequestSpecialization(LookupId lookupId)
        {
            Id = lookupId;
        }

        internal static SupplyRequestSpecialization Create(LookupId lookupId)
        {
            if (lookupId is null || lookupId.Value <= 0)
                throw new DomainValidationException(
                    "SupplyRequest.SpecializationInvalid",
                    "شناسه تخصص درخواست نامعتبر است.");

            return new SupplyRequestSpecialization(lookupId);
        }
    }
}
