using System;
using System.Collections.Generic;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.UpdateSupplyRequestDraft
{
    // به‌روزرسانی پیش‌نویس — «ذخیره پیش‌نویس» روی درخواست موجود یا ذخیرهٔ خودکار فرم
    public sealed record UpdateSupplyRequestDraftCommand(
    long RequestId,
    long FarmerId,
    decimal? TotalAreaHectares,
    decimal? WheatAreaHectares,
    long? LandOwnershipLookupId,
    long? VarietyId,
    string? LandAddress,
    long? SoilTestStatusLookupId,
    long? WaterSourceLookupId,
    long? WaterAccessLookupId,
    long? IrrigationTypeLookupId,
    IReadOnlyList<long>? NeedLookupIds,
    string? ExtraNote,
    IReadOnlyList<long>? SpecializationLookupIds = null,
    decimal? Latitude = null,
    decimal? Longitude = null,
    string? FarmTitle = null,
    DateTime? PlantedAtUtc = null) : ICommand;
}
