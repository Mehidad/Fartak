using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع BatchLine به جدول batch_lines — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class BatchLineConfiguration : IEntityTypeConfiguration<Fartak.Domain.ProcurementBatch.BatchLine>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.ProcurementBatch.BatchLine> builder)
        {
            builder.ToTable("batch_lines", tb =>
            {
                tb.HasCheckConstraint("ck_batch_lines_quantity", "quantity > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.ProcurementBatch.BatchLineId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.ProcurementBatch.ProcurementBatchId>("BatchId").HasConversion(v => v.Value, v => Fartak.Domain.ProcurementBatch.ProcurementBatchId.From(v)).HasColumnName("batch_id").IsRequired();

            builder.Property(x => x.PlanLineId)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanLineId.From(v))
                .IsRequired()
                .HasColumnName("plan_line_id");

            builder.Property(x => x.Quantity)
                .HasPrecision(12, 3)
                .IsRequired()
                .HasColumnName("quantity");

            builder.Property(x => x.UnitId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Unit.UnitId.From(v))
                .HasColumnName("unit_id");

            builder.Property(x => x.UnitPriceRial)
                .HasColumnName("unit_price_rial");

            builder.Property(x => x.LineTotalRial)
                .HasColumnName("line_total_rial");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.HasOne<Fartak.Domain.PlanVersion.PlanLine>().WithMany().HasForeignKey(x => x.PlanLineId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Unit.Unit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex("BatchId", "PlanLineId").IsUnique();

        }
    }
}