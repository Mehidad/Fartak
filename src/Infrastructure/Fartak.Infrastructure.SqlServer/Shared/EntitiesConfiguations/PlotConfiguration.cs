using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Plot به جدول plots — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class PlotConfiguration : IEntityTypeConfiguration<Fartak.Domain.Plot.Plot>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Plot.Plot> builder)
        {
            builder.ToTable("plots", tb =>
            {
                tb.HasCheckConstraint("ck_plots_area_source", "[area_source] IN ('computed','manual')");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Plot.PlotId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.FarmerId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("farmer_user_id");

            builder.Property(x => x.Title)
                .HasMaxLength(120)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.Region)
                .HasConversion(v => v.Value, v => Fartak.Domain.Region.RegionId.From(v))
                .HasColumnName("region_id");

            builder.Property(x => x.Address)
                .HasColumnName("address");

            builder.Property(x => x.GeoJson)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("geojson");

            builder.Property(x => x.Area)
                .HasConversion(v => v.Hectares, v => Fartak.Domain.Plot.Area.Create(v))
                .HasPrecision(10, 4)
                .IsRequired()
                .HasColumnName("area_hectares");

            builder.Property(x => x.AreaSource)
                .HasConversion(v => v.ToString().ToLowerInvariant(), v => (Fartak.Domain.Plot.PlotAreaSource)Enum.Parse(typeof(Fartak.Domain.Plot.PlotAreaSource), v, true))
                .HasMaxLength(10)
                .IsRequired()
                .HasColumnName("area_source");

            builder.Property(x => x.SoilTexture)
                .HasMaxLength(60)
                .HasColumnName("soil_texture");

            builder.Property(x => x.WaterSourceId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("water_source_id");

            builder.Property(x => x.IrrigationTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("irrigation_type_id");

            builder.Property(x => x.WaterQuota)
                .HasConversion(v => v.CubicMeters, v => Fartak.Domain.Plot.WaterQuota.Create(v))
                .HasPrecision(12, 2)
                .HasColumnName("water_quota_m3");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasMany(x => x.SoilTests).WithOne().HasForeignKey(x => x.PlotId).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.WeatherObservations).WithOne().HasForeignKey(x => x.PlotId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.FarmerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Region.Region>().WithMany().HasForeignKey(x => x.Region).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.WaterSourceId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.IrrigationTypeId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}