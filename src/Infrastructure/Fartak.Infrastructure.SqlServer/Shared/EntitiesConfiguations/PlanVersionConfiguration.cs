using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع PlanVersion به جدول plan_versions — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class PlanVersionConfiguration : IEntityTypeConfiguration<Fartak.Domain.PlanVersion.PlanVersion>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.PlanVersion.PlanVersion> builder)
        {
            builder.ToTable("plan_versions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanVersionId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.VersionNo)
                .IsRequired()
                .HasColumnName("version_no");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.PreparedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("prepared_by");

            builder.Property(x => x.PreparedAt)
                .IsRequired()
                .HasColumnName("prepared_at");

            builder.Property(x => x.PlotSnapshot)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("plot_snapshot");

            builder.Property(x => x.TotalEstimatedCostRial)
                .IsRequired()
                .HasColumnName("total_estimated_cost_rial");

            builder.Property(x => x.ExpectedYieldMinTonPerHa)
                .HasPrecision(6, 2)
                .HasColumnName("expected_yield_min_ton_ha");

            builder.Property(x => x.ExpectedTotalKg)
                .HasPrecision(14, 2)
                .HasColumnName("expected_total_kg");

            builder.Property(x => x.HarvestWindowFrom)
                .HasColumnName("harvest_window_from");

            builder.Property(x => x.HarvestWindowTo)
                .HasColumnName("harvest_window_to");

            builder.Property(x => x.Summary)
                .HasColumnName("summary");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.Ignore(x => x.CurrentStatusCode);

            builder.HasMany(x => x.Phases).WithOne().HasForeignKey("PlanVersionId").OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Lines).WithOne().HasForeignKey("PlanVersionId").OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Approvals).WithOne().HasForeignKey("PlanVersionId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.PreparedBy).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.CaseId, x.VersionNo }).IsUnique();

        }
    }
}