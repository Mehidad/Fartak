using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع PlanLine به جدول plan_lines — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class PlanLineConfiguration : IEntityTypeConfiguration<Fartak.Domain.PlanVersion.PlanLine>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.PlanVersion.PlanLine> builder)
        {
            builder.ToTable("plan_lines", tb =>
            {
                tb.HasCheckConstraint("ck_plan_lines_quantity", "quantity > 0");
                tb.HasCheckConstraint("ck_plan_lines_estimated_cost", "estimated_cost_rial >= 0");
                tb.HasCheckConstraint("ck_plan_lines_line_type", "[line_type] IN ('item','action')");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanLineId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.PlanVersion.PlanVersionId>("PlanVersionId").HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanVersionId.From(v)).HasColumnName("plan_version_id").IsRequired();

            builder.Property(x => x.PhaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanPhaseId.From(v))
                .HasColumnName("phase_id");

            builder.Property(x => x.LineType)
                .HasMaxLength(10)
                .IsRequired()
                .HasColumnName("line_type");

            builder.Property(x => x.CatalogItemId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.CatalogItemId.From(v))
                .HasColumnName("catalog_item_id");

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.Quantity)
                .HasPrecision(12, 3)
                .IsRequired()
                .HasColumnName("quantity");

            builder.Property(x => x.QtyBasisId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("qty_basis_id");

            builder.Property(x => x.UnitId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Unit.UnitId.From(v))
                .IsRequired()
                .HasColumnName("unit_id");

            builder.Property(x => x.SupplyMethodId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("supply_method_id");

            builder.Property(x => x.ResponsibleId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("responsible_id");

            builder.Property(x => x.PlannedDate)
                .HasColumnName("planned_date");

            builder.Property(x => x.PlannedEndDate)
                .HasColumnName("planned_end_date");

            builder.Property(x => x.EstimatedCostRial)
                .IsRequired()
                .HasColumnName("estimated_cost_rial");

            builder.Property(x => x.ExpertNote)
                .HasColumnName("expert_note");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.ActualQty)
                .HasPrecision(12, 3)
                .HasColumnName("actual_qty");

            builder.Property(x => x.ActualCostRial)
                .HasColumnName("actual_cost_rial");

            builder.Property(x => x.ExecutedAt)
                .HasColumnName("executed_at");

            builder.Property(x => x.ExecutedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("executed_by");

            builder.Property(x => x.SortOrder)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("sort_order");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasOne<Fartak.Domain.PlanVersion.PlanPhase>().WithMany().HasForeignKey(x => x.PhaseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Catalog.CatalogItem>().WithMany().HasForeignKey(x => x.CatalogItemId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.QtyBasisId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Unit.Unit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.SupplyMethodId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.ResponsibleId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ExecutedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}