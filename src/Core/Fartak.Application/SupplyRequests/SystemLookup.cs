using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests
{
    // حل‌کردن کدهای سیستمی عمومی از جدول lookups (دامنه‌های assignment_source و notification_type)
    // الگوی SupplyRequestStatusLookup — این مقادیر با اسکریپت seed ساخته می‌شوند.
    internal static class SystemLookup
    {
        public const string AssignmentSourceDomain = "assignment_source";
        public const string AssignmentSourceAuto = "auto";       // تخصیص خودکار توسط مچ‌کردن
        public const string AssignmentSourceManual = "manual";   // تخصیص دستی توسط ادمین

        public const string NotificationTypeDomain = "notification_type";
        public const string NotificationSupplyRequestAssigned = "supply_request_assigned";
        public const string NotificationSupplyRequestManualReview = "supply_request_manual_review";

        // اعلان‌های جریان بازدید کارشناس (سند BACKEND_API پنل کارشناس)
        public const string NotificationExpertVisitScheduled = "expert_visit_scheduled";   // «زمان بازدید ثبت شد»
        public const string NotificationExpertVisitRescheduled = "expert_visit_rescheduled"; // «تغییر زمان بازدید»

        // اجباری — نبود مقدار یعنی seed اجرا نشده؛ خطا برمی‌گردد
        public static async Task<Result<LookupId>> GetByCodeAsync(
            IApplicationDbContext context, string domain, string code, CancellationToken ct)
        {
            var row = await context.Set<Fartak.Domain.Lookup.Lookup>()
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Domain == domain && l.Code == code && l.IsActive, ct);

            return row is null
                ? Result.Failure<LookupId>(Error.Create(
                    "Lookup.Missing",
                    $"مقدار «{domain}/{code}» در جدول lookups یافت نشد — اسکریپت seed فهرست‌ها را اجرا کنید.",
                    new System.Collections.Generic.Dictionary<string, object>
                    {
                        ["Domain"] = domain,
                        ["Code"] = code
                    }))
                : Result.Success(LookupId.From(row.Id.Value));
        }

        // اختیاری — برای اعلان‌ها؛ نبود مقدار، فرایند اصلی (تخصیص) را نباید بشکند
        public static async Task<LookupId?> TryGetByCodeAsync(
            IApplicationDbContext context, string domain, string code, CancellationToken ct)
        {
            var row = await context.Set<Fartak.Domain.Lookup.Lookup>()
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Domain == domain && l.Code == code && l.IsActive, ct);

            return row is null ? null : LookupId.From(row.Id.Value);
        }
    }
}
