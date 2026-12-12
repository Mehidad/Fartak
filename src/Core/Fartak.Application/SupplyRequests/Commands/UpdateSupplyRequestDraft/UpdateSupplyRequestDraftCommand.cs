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
        string? FarmerFullName,
        string? NationalId,
        string? Mobile,
        long? RegionId,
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
        string? ExtraNote) : ICommand;
}
