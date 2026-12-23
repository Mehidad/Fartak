using System;
using System.Collections.Generic;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.RecordExpertVisitReport
{
    // ثبت گزارش بازدید مزرعه (سند BACKEND_API پنل کارشناس، بخش ۲ — ضروری، هستهٔ جریان)
    // ExpertUserId در Controller از claim توکن پر می‌شود.
    //
    // عکس‌ها به دو شکل پذیرفته می‌شوند:
    //   ۱) dataBase64 — بارگذاری مستقیم داخل بدنه (fallback فعلی فرانت)
    //   ۲) url — نشانی فایلِ بارگذاری‌شده با POST /api/uploads/photos (مثل /api/files/123)
    // پس از آماده‌شدن سرویس آپلود، فرانت به شکل دوم سوییچ می‌کند؛ هر دو شکل همیشه پذیرفته است.
    public sealed record ExpertVisitChecklistItemInput(
        string Key,
        bool Checked,
        string? ConditionCode);

    public sealed record ExpertVisitPhotoInput(
        string? FileName,
        string? ContentType,
        string? DataBase64,
        string? Url);

    public sealed record RecordExpertVisitReportCommand(
        long ExpertUserId,
        long RequestId,
        DateTime ScheduledAtUtc,
        string VisitKind,
        string? GrowthStageCode,
        string? GrowthStageTitle,
        string? StatusNotes,
        IReadOnlyList<string>? VisitNeedKeys,
        string? ReviewNotes,
        IReadOnlyList<ExpertVisitChecklistItemInput>? ChecklistItems,
        string? ChecklistNotes,
        IReadOnlyList<ExpertVisitPhotoInput>? Photos) : ICommand<RecordExpertVisitReportResult>;

    // پاسخ موفق طبق سند BACKEND_API
    public sealed record RecordExpertVisitReportResult(
        long Id,
        long RequestId,
        string? StatusCode,
        string? StatusTitle,
        DateTime? NextVisitAtUtc,
        DateTime? SubmittedAtUtc);
}
