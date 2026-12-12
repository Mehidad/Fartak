using Fartak.Domain.Common;
using Fartak.Domain.Framework;

namespace Fartak.Domain.SupplyRequest
{
    // ردیف «چه کمکی از فراتک نیاز دارید؟» — هر چیپ انتخاب‌شده در فرم یک ردیف (جدول supply_request_needs)
    // فرزندِ ریشه؛ ساخت فقط از طریق SupplyRequest.ReplaceNeeds انجام می‌شود و
    // یکتایی (request_id, need_type_id) در مرز والد تضمین می‌شود (ReplaceNeeds چک تکراری می‌کند).
    public sealed class SupplyRequestNeed : Entity<SupplyRequestNeedId>
    {
        public LookupId NeedTypeId { get; private set; }   // lookup: supply_need_type

        private SupplyRequestNeed() { } // برای EF Core

        internal SupplyRequestNeed(SupplyRequestNeedId id, LookupId needTypeId)
            : base(id)
        {
            NeedTypeId = needTypeId;
        }

        // فقط ریشه تجمع صدا می‌زند (پیش‌اعتبارسنجی در ReplaceNeeds انجام شده است)
        internal static SupplyRequestNeed Create(SupplyRequestNeedId id, LookupId needTypeId)
        {
            if (id is null || id.Value <= 0 || needTypeId is null || needTypeId.Value <= 0)
                throw new DomainValidationException(
                    "SupplyRequest.NeedInvalid",
                    "شناسه ردیف نیاز یا شناسه نوع نیاز نامعتبر است.");

            return new SupplyRequestNeed(id, needTypeId);
        }
    }
}
