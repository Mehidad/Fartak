using System.Collections.Generic;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.CreateSupplyRequest
{
    // ثبت «فرم درخواست نهاده» — FarmerId در Controller از claim توکن پر می‌شود
    // IsDraft=true → دکمهٔ «ذخیره پیش‌نویس»؛ IsDraft=false → دکمهٔ «ثبت درخواست و ادامه»
    public sealed record CreateSupplyRequestCommand(
        long FarmerId,
        bool IsDraft,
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
        string? ExtraNote) : ICommand<CreateSupplyRequestResult>;

    public sealed record CreateSupplyRequestResult(long Id, string TrackingCode, bool IsDraft);
}
