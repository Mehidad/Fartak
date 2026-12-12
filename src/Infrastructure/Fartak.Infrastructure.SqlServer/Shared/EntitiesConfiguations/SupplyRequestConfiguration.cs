using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع SupplyRequest به جدول supply_requests — سند «فرم درخواست نهاده» مطابق فیگما
// اسنپ‌شاتِ زمان ثبت ذخیره می‌شود (نام/کد ملی/موبایل/منطقه) تا حتی اگر پروفایل بعداً تغییر کرد،
// متن دقیق درخواست ثبت‌شده دست‌نخورده بماند.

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

            // اسنپ‌شات بخش ۱ فرم (نمایشی)
            builder.Property(x => x.FarmerFullName)
                .HasMaxLength(150)
                .HasColumnName("farmer_full_name");

            builder.Property(x => x.NationalId)
                .HasMaxLength(10)
                .HasColumnName("national_id");

            builder.Property(x => x.Mobile)
                .HasMaxLength(15)
                .HasColumnName("mobile");

            builder.Property(x => x.RegionId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Region.RegionId.From(v))
                .HasColumnName("region_id");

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

            // ردیف‌های نیاز — فرزندِ ریشه با حذف آبشاری
            builder.HasMany(x => x.Needs).WithOne().HasForeignKey("SupplyRequestId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.FarmerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Region.Region>().WithMany().HasForeignKey(x => x.RegionId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Catalog.Variety>().WithMany().HasForeignKey(x => x.VarietyId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.LandOwnershipId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.SoilTestStatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.WaterSourceId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.WaterAccessId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.IrrigationTypeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TrackingCode).IsUnique();
            builder.HasIndex(x => x.FarmerId);
            builder.HasIndex(x => x.StatusId);
        }
    }
}
