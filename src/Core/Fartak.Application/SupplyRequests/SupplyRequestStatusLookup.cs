using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests
{
    // حل‌کردن وضعیت‌های چرخهٔ حیات درخواست نهاده از جدول lookups (domain=supply_request_status)
    // الگوی ProcurementBatch: گذارها در Application با کد وضعیت چک می‌شوند و تجمع فقط LookupId می‌گیرد
    internal static class SupplyRequestStatusLookup
    {
        public const string Domain = "supply_request_status";
        public const string Draft = "draft";
        public const string Submitted = "submitted";
        public const string Assigned = "assigned"; // پس از تخصیص کارشناس (خودکار یا دستی)
        public const string Canceled = "canceled";

        // گام‌های پنل کارشناس (سند BACKEND_API پنل کارشناس):
        //   assigned (نیازمند بررسی) → visit_scheduled (بازدید پیش رو) → in_visit (در حال بازدید) → reporting (تکمیل گزارش)
        public const string VisitScheduled = "visit_scheduled";
        public const string InVisit = "in_visit";
        public const string Reporting = "reporting";

        public static async Task<Result<LookupId>> GetByCodeAsync(
            IApplicationDbContext context, string code, CancellationToken ct)
        {
            var rows = await context.Set<Fartak.Domain.Lookup.Lookup>()
                .AsNoTracking()
                .Where(l => l.Domain == Domain && l.Code == code)
                .ToListAsync(ct);

            var row = rows.FirstOrDefault(l => l.IsActive);

            return row is null
                ? Result.Failure<LookupId>(Error.Create(
                    "SupplyRequest.StatusLookupMissing",
                    $"وضعیت «{code}» در جدول lookups یافت نشد — اسکریپت seed فهرست‌ها را اجرا کنید."))
                : Result.Success(LookupId.From(row.Id.Value));
        }
    }
}
