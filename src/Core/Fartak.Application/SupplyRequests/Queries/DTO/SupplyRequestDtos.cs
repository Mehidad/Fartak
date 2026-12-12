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
        DateTime? CanceledAtUtc);
}
