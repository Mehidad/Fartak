using System;
using System.Collections.Generic;
using System.Security.Claims;
using Fartak.Application.SupplyRequests.Commands.CancelSupplyRequest;
using Fartak.Application.SupplyRequests.Commands.CreateSupplyRequest;
using Fartak.Application.SupplyRequests.Commands.SubmitSupplyRequest;
using Fartak.Application.SupplyRequests.Commands.UpdateSupplyRequestDraft;
using Fartak.Application.SupplyRequests.Queries.GetMySupplyRequests;
using Fartak.Application.SupplyRequests.Queries.GetSupplyRequestById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fartak.API.Controllers
{
    // فرم درخواست نهاده — فقط کشاورز
    [Route("api/supply-requests")]
    [ApiController]
    [Authorize(Roles = "Farmer")]
    public class SupplyRequestsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SupplyRequestsController(IMediator mediator) => _mediator = mediator;

        /// <summary>ثبت «فرم درخواست نهاده» — با isDraft=true پیش‌نویس ذخیره می‌شود، با false بلافاصله ثبت نهایی می‌شود</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveSupplyRequestRequest request, CancellationToken ct)
        {
            var farmerId = GetFarmerId();
            if (farmerId is null)
                return Unauthorized();

            var result = await _mediator.Send(new CreateSupplyRequestCommand(
                farmerId.Value,
                request.IsDraft,
                request.FarmerFullName,
                request.NationalId,
                request.Mobile,
                request.RegionId,
                request.TotalAreaHectares,
                request.WheatAreaHectares,
                request.LandOwnershipLookupId,
                request.VarietyId,
                request.LandAddress,
                request.SoilTestStatusLookupId,
                request.WaterSourceLookupId,
                request.WaterAccessLookupId,
                request.IrrigationTypeLookupId,
                request.NeedLookupIds,
                request.ExtraNote), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        /// <summary>به‌روزرسانی پیش‌نویس (ذخیرهٔ خودکار فرم یا «ذخیره پیش‌نویس»)</summary>
        [HttpPut("{id:long}/draft")]
        public async Task<IActionResult> UpdateDraft(
            long id, [FromBody] SaveSupplyRequestRequest request, CancellationToken ct)
        {
            var farmerId = GetFarmerId();
            if (farmerId is null)
                return Unauthorized();

            var result = await _mediator.Send(new UpdateSupplyRequestDraftCommand(
                id,
                farmerId.Value,
                request.FarmerFullName,
                request.NationalId,
                request.Mobile,
                request.RegionId,
                request.TotalAreaHectares,
                request.WheatAreaHectares,
                request.LandOwnershipLookupId,
                request.VarietyId,
                request.LandAddress,
                request.SoilTestStatusLookupId,
                request.WaterSourceLookupId,
                request.WaterAccessLookupId,
                request.IrrigationTypeLookupId,
                request.NeedLookupIds,
                request.ExtraNote), ct);

            return result.IsSuccess
                ? Ok(new { message = "پیش‌نویس ذخیره شد" })
                : BadRequest(result.Error);
        }

        /// <summary>ثبت نهایی پیش‌نویس — دکمهٔ «ثبت درخواست و ادامه» (کامل‌بودن فرم در دامنه چک می‌شود)</summary>
        [HttpPost("{id:long}/submit")]
        public async Task<IActionResult> Submit(long id, CancellationToken ct)
        {
            var farmerId = GetFarmerId();
            if (farmerId is null)
                return Unauthorized();

            var result = await _mediator.Send(new SubmitSupplyRequestCommand(id, farmerId.Value), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        /// <summary>لغو درخواست نهاده</summary>
        [HttpPost("{id:long}/cancel")]
        public async Task<IActionResult> Cancel(long id, CancellationToken ct)
        {
            var farmerId = GetFarmerId();
            if (farmerId is null)
                return Unauthorized();

            var result = await _mediator.Send(new CancelSupplyRequestCommand(id, farmerId.Value), ct);

            return result.IsSuccess
                ? Ok(new { message = "درخواست لغو شد" })
                : BadRequest(result.Error);
        }

        /// <summary>فهرست درخواست‌های نهادهٔ کشاورز جاری (صفحه‌بندی‌شده)</summary>
        [HttpGet("my")]
        public async Task<IActionResult> My(
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct)
        {
            var farmerId = GetFarmerId();
            if (farmerId is null)
                return Unauthorized();

            var result = await _mediator.Send(
                new GetMySupplyRequestsQuery(farmerId.Value, pageNumber, pageSize), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        /// <summary>جزئیات یک درخواست نهاده (فقط صاحب درخواست)</summary>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var farmerId = GetFarmerId();
            if (farmerId is null)
                return Unauthorized();

            var result = await _mediator.Send(new GetSupplyRequestByIdQuery(id, farmerId.Value), ct);

            return result.IsSuccess
                ? Ok(result.Value)
                : BadRequest(result.Error);
        }

        // شناسهٔ کاربر از claim توکن — sub هنگام خواندن به ClaimTypes.NameIdentifier نگاشت می‌شود
        private long? GetFarmerId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return long.TryParse(value, out var id) ? id : null;
        }
    }

    // بدنهٔ مشترک POST / و PUT /{id}/draft — JSON camelCase سمت کلاینت
    public sealed record SaveSupplyRequestRequest(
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
        List<long>? NeedLookupIds,
        string? ExtraNote);
}
