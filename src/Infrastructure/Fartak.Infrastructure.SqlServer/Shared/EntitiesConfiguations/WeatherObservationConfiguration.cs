using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع WeatherObservation به جدول weather_observations — جدول تکمیلی خارج از schema v0.9 (مطابق طراحی لایه دامنه)

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class WeatherObservationConfiguration : IEntityTypeConfiguration<Fartak.Domain.Plot.WeatherObservation>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Plot.WeatherObservation> builder)
        {
            builder.ToTable("weather_observations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Plot.WeatherObservationId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.PlotId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Plot.PlotId.From(v))
                .IsRequired()
                .HasColumnName("plot_id");

            builder.Property(x => x.ObservedAt)
                .IsRequired()
                .HasColumnName("observed_at");

            builder.Property(x => x.TemperatureC)
                .HasConversion(v => (decimal)v, v => (double)v)
                .HasPrecision(5, 1)
                .HasColumnName("temperature_c");

            builder.Property(x => x.HumidityPercent)
                .HasConversion(v => (decimal)v, v => (double)v)
                .HasPrecision(5, 1)
                .HasColumnName("humidity_percent");

            builder.Property(x => x.RainfallMm)
                .HasConversion(v => (decimal)v, v => (double)v)
                .HasPrecision(8, 2)
                .HasColumnName("rainfall_mm");

            builder.Property(x => x.WindSpeedMs)
                .HasConversion(v => (decimal)v, v => (double)v)
                .HasPrecision(5, 1)
                .HasColumnName("wind_speed_ms");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.RecordedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("created_by");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Ignore(x => x.HasFrostRisk);
            builder.Ignore(x => x.HasHeatStress);
            builder.Ignore(x => x.HasHeavyRainfall);
            builder.Ignore(x => x.HasStrongWind);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.RecordedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}