using System;
using System.Collections.Generic;

namespace Fartak.Application.SupplyRequests.Queries.DTO
{
    public sealed record SupplyRequestListResult(
        int TotalCount,
        int PageNumber,
        int PageSize,
        IReadOnlyList<SupplyRequestListItemDto> Items);

    public sealed record SupplyRequestListItemDto(
        long Id,
        string TrackingCode,
        long StatusLookupId,
        string? StatusCode,
        string? StatusTitle,
        decimal? TotalAreaHectares,
        decimal? WheatAreaHectares,
        IReadOnlyList<string> NeedTitles,
        DateTime CreatedAtUtc,
        DateTime? SubmittedAtUtc);

    public sealed record SupplyRequestNeedDto(long LookupId, string Code, string Title);

    public sealed record SupplyRequestSpecializationDto(long LookupId, string Code, string Title);

    public sealed record SupplyRequestDetailDto(
        long Id,
        string TrackingCode,
        long StatusLookupId,
        string? StatusCode,
        string? StatusTitle,
        string? FarmerFullName,
        string? NationalId,
        string? Mobile,
        long? RegionId,
        string? RegionName,
        decimal? TotalAreaHectares,
        decimal? WheatAreaHectares,
        long? LandOwnershipLookupId,
        string? LandOwnershipTitle,
        long? VarietyId,
        string? VarietyTitle,
        string? LandAddress,
        long? SoilTestStatusLookupId,
        string? SoilTestStatusTitle,
        long? WaterSourceLookupId,
        string? WaterSourceTitle,
        long? WaterAccessLookupId,
        string? WaterAccessTitle,
        long? IrrigationTypeLookupId,
        string? IrrigationTypeTitle,
        IReadOnlyList<SupplyRequestNeedDto> Needs,
        string? ExtraNote,
        DateTime CreatedAtUtc,
        DateTime? SubmittedAtUtc,
        DateTime? CanceledAtUtc,
        // ---------- تخصص‌های موردنیاز + لوکیشن مزرعه ----------
        IReadOnlyList<SupplyRequestSpecializationDto> Specializations,
        decimal? Latitude,
        decimal? Longitude,
        // ---------- تخصیص کارشناس ----------
        long? AssignedExpertUserId,
        string? AssignedExpertFullName,
        DateTime? AssignedAtUtc,
        decimal? AssignmentScore,
        string? AssignmentSourceCode,
        string? AssignmentSourceTitle,
        string? AssignmentNote);

    // ---------- فهرست ادمین (پنل مدیریت) ----------

    public sealed record AdminSupplyRequestListResult(
        int TotalCount,
        int PageNumber,
        int PageSize,
        IReadOnlyList<AdminSupplyRequestListItemDto> Items);

    public sealed record AdminSupplyRequestListItemDto(
        long Id,
        string TrackingCode,
        long StatusLookupId,
        string? StatusCode,
        string? StatusTitle,
        long FarmerId,
        string? FarmerFullName,
        decimal? TotalAreaHectares,
        decimal? WheatAreaHectares,
        long? AssignedExpertUserId,
        string? AssignedExpertFullName,
        DateTime? AssignedAtUtc,
        decimal? AssignmentScore,
        string? AssignmentSourceCode,
        DateTime CreatedAtUtc,
        DateTime? SubmittedAtUtc);

    // ---------- کاندیدهای کارشناس برای تخصیص (پنل ادمین) ----------

    public sealed record ExpertCandidatesResult(
        long RequestId,
        IReadOnlyList<ExpertCandidateDto> Candidates);

    public sealed record ExpertCandidateDto(
        long ExpertUserId,
        string? ExpertFullName,
        decimal TotalScore,
        decimal SpecializationScore,
        decimal PerformanceScore,
        decimal DistanceScore,
        double? DistanceKm,
        int MatchedSpecializations,
        int RequestedSpecializations,
        int ActiveCases,
        int MaxActiveCases);

    // ---------- پرونده‌های کارشناس ----------

    public sealed record ExpertSupplyRequestListResult(
        int TotalCount,
        int PageNumber,
        int PageSize,
        IReadOnlyList<ExpertSupplyRequestListItemDto> Items);

    public sealed record ExpertSupplyRequestListItemDto(
        long Id,
        string TrackingCode,
        long StatusLookupId,
        string? StatusCode,
        string? StatusTitle,
        string? FarmerFullName,
        string? FarmerMobile,
        decimal? TotalAreaHectares,
        decimal? WheatAreaHectares,
        string? LandAddress,
        IReadOnlyList<string> NeedTitles,
        DateTime CreatedAtUtc,
        DateTime? AssignedAtUtc,
        // کارت «بازدید بعدی» داشبورد — بدون یک درخواست اضافه (سند BACKEND_API، بخش ۵)
        DateTime? NextVisitAtUtc);

    // ---------- جزئیات کامل پروندهٔ کارشناس (سند BACKEND_API، بخش ۱) ----------

    public sealed record ExpertSupplyRequestDetailDto(
        long Id,
        string TrackingCode,
        long StatusLookupId,
        string? StatusCode,
        string? StatusTitle,
        string? FarmerFullName,
        string? FarmerMobile,
        decimal? TotalAreaHectares,
        decimal? WheatAreaHectares,
        string? LandAddress,
        IReadOnlyList<string> NeedTitles,
        DateTime CreatedAtUtc,
        DateTime? AssignedAtUtc,
        DateTime? NextVisitAtUtc,
        // فیلدهای تازهٔ سند BACKEND_API
        string? FarmerNationalId,
        string? FarmTitle,
        string? CropTitle,
        DateTime? PlantedAtUtc,
        decimal? Latitude,
        decimal? Longitude,
        IReadOnlyList<string> PhotoUrls,
        IReadOnlyList<ExpertRequestVisitDto> Visits);

    public sealed record ExpertRequestVisitDto(
        long Id,
        string VisitKind,
        string? GrowthStageCode,
        string? GrowthStageTitle,
        string? StatusNotes,
        IReadOnlyList<string> VisitNeedKeys,
        string? ReviewNotes,
        IReadOnlyList<ExpertVisitChecklistItemResultDto> ChecklistItems,
        string? ChecklistNotes,
        DateTime ScheduledAtUtc,
        DateTime VisitedAtUtc,
        IReadOnlyList<string> PhotoUrls);

    public sealed record ExpertVisitChecklistItemResultDto(
        string Key,
        bool Checked,
        string? ConditionCode);
}
