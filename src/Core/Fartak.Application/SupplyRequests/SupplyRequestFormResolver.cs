using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Catalog;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.Region;
using Fartak.Domain.SupplyRequest;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.SupplyRequests
{
    // اعتبارسنجی شناسه‌های فرم درخواست نهاده: هر شناسه ارسالی باید ردیف «فعال» از دامنهٔ درست جدول lookups باشد
    // (الگوی lookup-based پروژه — جدول lookups کوچک است؛ ردیف‌های فعالِ دامنه‌های مربوط یک‌جا خوانده و در حافظه حل می‌شوند)
    internal static class SupplyRequestFormResolver
    {
        public const string LandOwnershipDomain = "land_ownership";
        public const string SoilTestStatusDomain = "soil_test_status";
        public const string WaterSourceDomain = "water_source";
        public const string WaterAccessDomain = "water_access";
        public const string IrrigationTypeDomain = "irrigation_type";
        public const string NeedTypeDomain = "supply_need_type";

        public static async Task<Result<FormLookups>> ResolveAsync(
            IApplicationDbContext context,
            CancellationToken ct,
            long? landOwnershipLookupId,
            long? soilTestStatusLookupId,
            long? waterSourceLookupId,
            long? waterAccessLookupId,
            long? irrigationTypeLookupId,
            long? regionId,
            long? varietyId,
            IReadOnlyList<long>? needLookupIds)
        {
            var domains = new[]
            {
                LandOwnershipDomain, SoilTestStatusDomain, WaterSourceDomain,
                WaterAccessDomain, IrrigationTypeDomain, NeedTypeDomain
            };

            var lookupRows = await context.Set<Fartak.Domain.Lookup.Lookup>()
                .AsNoTracking()
                .Where(l => domains.Contains(l.Domain) && l.IsActive)
                .ToListAsync(ct);

            var byId = lookupRows.ToDictionary(l => l.Id.Value);

            var landOwnership = ResolveSingle(byId, landOwnershipLookupId, LandOwnershipDomain);
            if (landOwnership.IsFailure)
                return Result.Failure<FormLookups>(landOwnership.Error);

            var soilTestStatus = ResolveSingle(byId, soilTestStatusLookupId, SoilTestStatusDomain);
            if (soilTestStatus.IsFailure)
                return Result.Failure<FormLookups>(soilTestStatus.Error);

            var waterSource = ResolveSingle(byId, waterSourceLookupId, WaterSourceDomain);
            if (waterSource.IsFailure)
                return Result.Failure<FormLookups>(waterSource.Error);

            var waterAccess = ResolveSingle(byId, waterAccessLookupId, WaterAccessDomain);
            if (waterAccess.IsFailure)
                return Result.Failure<FormLookups>(waterAccess.Error);

            var irrigationType = ResolveSingle(byId, irrigationTypeLookupId, IrrigationTypeDomain);
            if (irrigationType.IsFailure)
                return Result.Failure<FormLookups>(irrigationType.Error);

            // منطقه (استان/شهرستان) — باید در جدول regions موجود باشد
            RegionId? region = null;
            if (regionId is long rId && rId > 0)
            {
                var regionIdVo = RegionId.From(rId);
                var regionEntity = await context.Set<Fartak.Domain.Region.Region>().AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == regionIdVo, ct);

                if (regionEntity is null)
                    return Result.Failure<FormLookups>(SupplyRequestErrors.InvalidLookup(rId, "region"));

                region = regionIdVo;
            }

            // رقم گندم — باید رقم فعالِ کاتالوگ باشد (فرم: «هنوز انتخاب نکرده‌ام» = تهی)
            VarietyId? variety = null;
            if (varietyId is long vId && vId > 0)
            {
                var varietyIdVo = VarietyId.From(vId);
                var varietyEntity = await context.Set<Variety>().AsNoTracking()
                    .FirstOrDefaultAsync(v => v.Id == varietyIdVo && v.IsActive, ct);

                if (varietyEntity is null)
                    return Result.Failure<FormLookups>(SupplyRequestErrors.InvalidLookup(vId, "variety"));

                variety = varietyIdVo;
            }

            // نیازها — بدون تکرار و همه از دامنهٔ supply_need_type
            var needs = new List<LookupId>();
            if (needLookupIds is not null && needLookupIds.Count > 0)
            {
                var seen = new HashSet<long>();
                foreach (var needId in needLookupIds)
                {
                    if (needId <= 0)
                        return Result.Failure<FormLookups>(SupplyRequestErrors.InvalidNeed(needId));

                    if (!seen.Add(needId))
                        return Result.Failure<FormLookups>(SupplyRequestErrors.DuplicateNeed(needId));

                    if (!byId.TryGetValue(needId, out var needRow) || needRow.Domain != NeedTypeDomain)
                        return Result.Failure<FormLookups>(SupplyRequestErrors.InvalidLookup(needId, NeedTypeDomain));

                    needs.Add(LookupId.From(needId));
                }
            }

            return Result.Success(new FormLookups(
                landOwnership.Value,
                soilTestStatus.Value,
                waterSource.Value,
                waterAccess.Value,
                irrigationType.Value,
                region,
                variety,
                needs));
        }

        // تهی/صفر = فیلد اختیاری خالی؛ عدد غیرموجود یا از دامنهٔ دیگر = خطا
        private static Result<LookupId?> ResolveSingle(
            Dictionary<long, Fartak.Domain.Lookup.Lookup> byId,
            long? lookupId,
            string domain)
        {
            if (lookupId is null || lookupId.Value <= 0)
                return Result.Success<LookupId?>(null);

            if (!byId.TryGetValue(lookupId.Value, out var row) || row.Domain != domain)
                return Result.Failure<LookupId?>(SupplyRequestErrors.InvalidLookup(lookupId.Value, domain));

            return Result.Success<LookupId?>(LookupId.From(lookupId.Value));
        }

        // ارقام فارسی/عربی → لاتین (شماره موبایل و کد ملی در فرم با ارقام فارسی هم تایپ می‌شود)
        public static string? NormalizeDigits(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var map = new Dictionary<char, char>
            {
                ['۰'] = '0', ['۱'] = '1', ['۲'] = '2', ['۳'] = '3', ['۴'] = '4',
                ['۵'] = '5', ['۶'] = '6', ['۷'] = '7', ['۸'] = '8', ['۹'] = '9',
                ['٠'] = '0', ['١'] = '1', ['٢'] = '2', ['٣'] = '3', ['٤'] = '4',
                ['٥'] = '5', ['٦'] = '6', ['٧'] = '7', ['٨'] = '8', ['٩'] = '9',
            };

            return new string(value.Trim().Select(c => map.TryGetValue(c, out var ascii) ? ascii : c).ToArray());
        }
    }

    // خروجی اعتبارسنجی فرم — همهٔ شناسه‌ها VO معتبرند
    public sealed record FormLookups(
        LookupId? LandOwnershipId,
        LookupId? SoilTestStatusId,
        LookupId? WaterSourceId,
        LookupId? WaterAccessId,
        LookupId? IrrigationTypeId,
        RegionId? Region,
        VarietyId? Variety,
        IReadOnlyList<LookupId> Needs);
}
