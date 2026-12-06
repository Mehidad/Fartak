using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Case به جدول cases — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CaseConfiguration : IEntityTypeConfiguration<Fartak.Domain.Case.Case>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Case.Case> builder)
        {
            builder.ToTable("cases", tb =>
            {
                tb.HasCheckConstraint("ck_cases_season_year", "season_year BETWEEN 1390 AND 1450");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.TrackingCode)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.TrackingCode.Create(v))
                .HasMaxLength(20)
                .IsRequired()
                .HasColumnName("tracking_code");

            builder.Property(x => x.FarmerId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("farmer_user_id");

            builder.Property(x => x.PlotId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Plot.PlotId.From(v))
                .IsRequired()
                .HasColumnName("plot_id");

            builder.Property(x => x.CropId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.CropId.From(v))
                .IsRequired()
                .HasColumnName("crop_id");

            builder.Property(x => x.VarietyId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.VarietyId.From(v))
                .HasColumnName("variety_id");

            builder.Property(x => x.SeasonYear)
                .HasConversion(v => v.Year, v => Fartak.Domain.Case.SeasonYear.Create(v))
                .IsRequired()
                .HasColumnName("season_year");

            builder.Property(x => x.PlantingDate)
                .HasColumnName("planting_date");

            builder.Property(x => x.Area)
                .HasConversion(v => v.Hectares, v => Fartak.Domain.Plot.Area.Create(v))
                .HasPrecision(10, 4)
                .IsRequired()
                .HasColumnName("area_hectares");

            builder.Property(x => x.CurrentStatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseStatusId.From(v))
                .IsRequired()
                .HasColumnName("current_status_id");

            builder.Property(x => x.AssignedExpertId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("assigned_expert_id");

            builder.Property(x => x.AssignmentSourceId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("assignment_source_id");

            builder.Property(x => x.AssignedAt)
                .HasColumnName("assigned_at");

            builder.Property(x => x.ResponseDeadline)
                .HasColumnName("response_deadline");

            builder.Property(x => x.CommissionRate)
                .HasConversion(v => v.Rate, v => Fartak.Domain.Case.CommissionRate.Create(v))
                .HasPrecision(5, 2)
                .HasColumnName("commission_rate");

            builder.Property(x => x.StatusChangedAt)
                .HasColumnName("status_changed_at");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.Ignore(x => x.HasOpenAssignment);

            builder.HasMany(x => x.StatusLogs).WithOne().HasForeignKey("CaseId").OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Assignments).WithOne().HasForeignKey("CaseId").OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Notes).WithOne().HasForeignKey("CaseId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.FarmerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Plot.Plot>().WithMany().HasForeignKey(x => x.PlotId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Catalog.Crop>().WithMany().HasForeignKey(x => x.CropId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Catalog.Variety>().WithMany().HasForeignKey(x => x.VarietyId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.CaseStatus.CaseStatus>().WithMany().HasForeignKey(x => x.CurrentStatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.AssignedExpertId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.AssignmentSourceId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TrackingCode).IsUnique();
            builder.HasIndex(x => new { x.PlotId, x.SeasonYear }).IsUnique();

        }
    }
}