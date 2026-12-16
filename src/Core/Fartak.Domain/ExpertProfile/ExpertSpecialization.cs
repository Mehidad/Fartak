using Fartak.Domain.Common;
using Fartak.Domain.Framework;

namespace Fartak.Domain.ExpertProfile
{
    // تخصص کارشناس (جدول expert_specializations) — مقدار lookup از دامنهٔ expert_specialization
    // (مثلاً «آفات و بیماری‌ها»، «خاک و کود»، «آبیاری» — ادمین در جدول lookups مدیریت می‌کند)
    //
    // موجودیت فرزندِ ExpertProfile؛ هویت آن در این تجمع همان LookupId است
    // (در دیتابیس کلید مرکبی از expert_user_id + lookup_id ساخته می‌شود)
    // فقط از طریق خود Aggregate ساخته می‌شود: ExpertProfile.SetSpecializations
    public sealed class ExpertSpecialization : Entity<LookupId>
    {
        private ExpertSpecialization() { } // برای EF Core

        private ExpertSpecialization(LookupId lookupId)
        {
            Id = lookupId;
        }

        internal static ExpertSpecialization Create(LookupId lookupId)
        {
            if (lookupId is null || lookupId.Value <= 0)
                throw new DomainValidationException(
                    "ExpertProfile.SpecializationIdInvalid",
                    "شناسه تخصص کارشناس نامعتبر است.");

            return new ExpertSpecialization(lookupId);
        }
    }
}
