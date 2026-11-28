using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Case;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale
{
    // تخصیص فروش (جدول sale_allocations) — موجودیت فرزندِ Sale؛ سهم هر پرونده از فروش تجمیعی؛
    // فقط از طریق خود Aggregate ساخته/ویرایش می‌شود؛ sale_id ستون صریح ندارد
    // (مطابق الگوی CaseNote) و با navigation در EF نگاشت می‌شود.
    // یکتایی (sale_id, case_id) درون تجمع کنترل می‌شود.
    // allocated_kg numeric(12,2) و allocated_rial bigint (ریال) است.
    public sealed class SaleAllocation : Entity<SaleAllocationId>
    {
        public CaseId CaseId { get; private set; }               // پروندهٔ سهامدار
        public decimal AllocatedKg { get; private set; }         // سهم وزنی پرونده (numeric(12,2) > 0)
        public long? AllocatedRial { get; private set; }         // سهم مبلغی پرونده (ریال) — اختیاری
        public string? Note { get; private set; }

        private SaleAllocation() { } // برای EF Core

        private SaleAllocation(
            SaleAllocationId id,
            CaseId caseId,
            decimal allocatedKg,
            long? allocatedRial,
            string? note)
        {
            Id = id;
            CaseId = caseId;
            AllocatedKg = allocatedKg;
            AllocatedRial = allocatedRial;
            Note = note;
        }

        // فقط ریشه تجمع صدا می‌زند؛ اعتبارسنجی پرونده/مقدار/یکتایی پیش‌تر در ریشه انجام شده است
        internal static SaleAllocation Create(
            SaleAllocationId id,
            CaseId caseId,
            decimal allocatedKg,
            long? allocatedRial,
            string? note)
        {
            if (id is null || caseId is null || allocatedKg <= 0)
                throw new DomainValidationException(
                    "Sale.AllocationInvalid",
                    "شناسه تخصیص، پرونده یا مقدار تخصیص ارسال نشده/نامعتبر است.");

            return new SaleAllocation(id, caseId, allocatedKg, allocatedRial, note);
        }

        internal void SetKg(decimal allocatedKg)
            => AllocatedKg = allocatedKg;

        internal void SetRial(long? allocatedRial)
            => AllocatedRial = allocatedRial;

        internal void SetNote(string? note)
            => Note = note;
    }
}
