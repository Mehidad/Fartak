using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع SupplyRequest به جدول supply_requests — سند «فرم درخواست نهاده» مطابق فیگما
// بخش ۱ فرم (نام/کد ملی/موبایل/منطقه) در supply_requests ذخیره نمی‌شود؛ منبع حقیقت آن
// پروفایل کشاورز است (users.full_name + farmer_profiles) و هنگام خواندن از آن‌جا resolve می‌شود.
//
// ستون‌های مچ‌کردن کارشناس:
//   latitude/longitude            — لوکیشن مزرعه (اختیاری؛ برای فاکتور فاصله)
//   assigned_expert_id            — کارشناس تخصیص‌یافته (خودکار/دستی)
//   assigned_at                   — زمان تخصیص
//   assignment_source_id          — lookup: assignment_source (auto/manual)
//   assignment_score              — امتیاز مچ هنگام تخصیص (۰..۱۰۰) برای شفافیت ادمین
//   assignment_note               — یادداشت ادمین در تخصیص دستی
namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SupplyRequestConfiguration : IEntityTypeConfiguration<Fartak.Domain.SupplyRequest.SupplyRequest>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.SupplyRequest.SupplyRequest> builder)
        {
            builder.ToTable("supply_requests", tb =>
            {
                // سطح زیر کشت گندم نمی‌تواند از مساحت کل زمین بیشتر باشد (حتی در پیش‌نویس)
                tb.HasCheckConstraint("ck_supply_requests_areas",
                    "total_area_ha IS NULL OR wheat_area_ha IS NULL OR wheat_area_ha <= total_area_ha");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.FarmerId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("farmer_id");

            builder.Property(x => x.TrackingCode)
                .HasMaxLength(30)
                .IsRequired()
                .HasColumnName("tracking_code");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");


            // بخش ۲ — مشخصات زمین و کشت
            builder.Property(x => x.TotalAreaHectares)
                .HasPrecision(9, 2)
                .HasColumnName("total_area_ha");

            builder.Property(x => x.WheatAreaHectares)
                .HasPrecision(9, 2)
                .HasColumnName("wheat_area_ha");

            builder.Property(x => x.LandOwnershipId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("land_ownership_id");

            builder.Property(x => x.VarietyId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.VarietyId.From(v))
                .HasColumnName("variety_id");

            builder.Property(x => x.LandAddress)
                .HasMaxLength(500)
                .HasColumnName("land_address");

            // لوکیشن مزرعه — مبنای محاسبهٔ فاصلهٔ کارشناس تا مزرعه
            builder.Property(x => x.Latitude)
                .HasPrecision(9, 6)
                .HasColumnName("latitude");

            builder.Property(x => x.Longitude)
                .HasPrecision(9, 6)
                .HasColumnName("longitude");

            // بخش ۳ — وضعیت منابع زمین
            builder.Property(x => x.SoilTestStatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("soil_test_status_id");

            builder.Property(x => x.WaterSourceId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("water_source_id");

            builder.Property(x => x.WaterAccessId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("water_access_id");

            builder.Property(x => x.IrrigationTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("irrigation_type_id");

            // بخش ۴ — توضیحات تکمیلی
            builder.Property(x => x.ExtraNote)
                .HasMaxLength(1000)
                .HasColumnName("extra_note");

            // نام/مستعار مزرعه + تاریخ کاشت — پنل کارشناس در جزئیات پرونده نشان می‌دهد
            builder.Property(x => x.FarmTitle)
                .HasMaxLength(120)
                .HasColumnName("farm_title");

            builder.Property(x => x.PlantedAt)
                .HasColumnName("planted_at");

            // زمان بازدید برنامه‌ریزی‌شدهٔ فعلی — جریان بازدید کارشناس (سند BACKEND_API پنل کارشناس)
            builder.Property(x => x.NextVisitAtUtc)
                .HasColumnName("next_visit_at_utc");

            // تخصیص کارشناس
            builder.Property(x => x.AssignedExpertId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("assigned_expert_id");

            builder.Property(x => x.AssignedAt)
                .HasColumnName("assigned_at");

            builder.Property(x => x.AssignmentSourceId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("assignment_source_id");

            builder.Property(x => x.AssignmentScore)
                .HasPrecision(5, 2)
                .HasColumnName("assignment_score");

            builder.Property(x => x.AssignmentNote)
                .HasMaxLength(500)
                .HasColumnName("assignment_note");

            builder.Property(x => x.SubmittedAt)
                .HasColumnName("submitted_at");

            builder.Property(x => x.CanceledAt)
                .HasColumnName("canceled_at");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            // ردیف‌های نیاز، تخصص‌های موردنیاز و گزارش‌های بازدید — فرزندِ ریشه با حذف آبشاری
            builder.HasMany(x => x.Needs).WithOne().HasForeignKey("SupplyRequestId").OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Specializations).WithOne().HasForeignKey("SupplyRequestId").OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Visits).WithOne().HasForeignKey("SupplyRequestId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.FarmerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Catalog.Variety>().WithMany().HasForeignKey(x => x.VarietyId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.LandOwnershipId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.SoilTestStatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.WaterSourceId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.WaterAccessId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.IrrigationTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.AssignedExpertId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.AssignmentSourceId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TrackingCode).IsUnique();
            builder.HasIndex(x => x.FarmerId);
            builder.HasIndex(x => x.StatusId);
            builder.HasIndex(x => x.AssignedExpertId);
            builder.HasIndex(x => x.NextVisitAtUtc);
        }
    }
}
