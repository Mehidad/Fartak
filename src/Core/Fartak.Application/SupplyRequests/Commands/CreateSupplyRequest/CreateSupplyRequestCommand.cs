using System;
using System.Collections.Generic;
using Fartak.Application.Framework.Commands;
using Fartak.Domain.Framework;
using MediatR;

namespace Fartak.Application.SupplyRequests.Commands.CreateSupplyRequest
{
    // ثبت «فرم درخواست نهاده» — FarmerId در Controller از claim توکن پر می‌شود
    // IsDraft=true → دکمهٔ «ذخیره پیش‌نویس»؛ IsDraft=false → دکمهٔ «ثبت درخواست و ادامه»
    // بخش ۱ فرم (نام/کد ملی/موبایل/منطقه) در بدنه پذیرفته نمی‌شود — منبع حقیقت آن پروفایل کشاورز است
    public sealed record CreateSupplyRequestCommand(
     long FarmerId,
     bool IsDraft,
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
     DateTime? PlantedAtUtc = null) : ICommand<CreateSupplyRequestResult>;

    public sealed record CreateSupplyRequestResult(long Id, string TrackingCode, bool IsDraft, long? AssignedExpertUserId = null);
}
