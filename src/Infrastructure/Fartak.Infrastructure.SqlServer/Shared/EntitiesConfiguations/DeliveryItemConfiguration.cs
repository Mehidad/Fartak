using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع DeliveryItem به جدول delivery_items — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class DeliveryItemConfiguration : IEntityTypeConfiguration<Fartak.Domain.Delivery.DeliveryItem>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Delivery.DeliveryItem> builder)
        {
            builder.ToTable("delivery_items", tb =>
            {
                tb.HasCheckConstraint("ck_delivery_items_quantity", "quantity > 0");
                tb.HasCheckConstraint("ck_delivery_item_ref", "plan_line_id IS NOT NULL OR batch_line_id IS NOT NULL");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Delivery.DeliveryItemId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Delivery.DeliveryId>("DeliveryId").HasConversion(v => v.Value, v => Fartak.Domain.Delivery.DeliveryId.From(v)).HasColumnName("delivery_id").IsRequired();

            builder.Property(x => x.PlanLineId)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanLineId.From(v))
                .HasColumnName("plan_line_id");

            builder.Property(x => x.BatchLineId)
                .HasConversion(v => v.Value, v => Fartak.Domain.ProcurementBatch.BatchLineId.From(v))
                .HasColumnName("batch_line_id");

            builder.Property(x => x.Quantity)
                .HasPrecision(12, 3)
                .IsRequired()
                .HasColumnName("quantity");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.HasOne<Fartak.Domain.PlanVersion.PlanLine>().WithMany().HasForeignKey(x => x.PlanLineId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.ProcurementBatch.BatchLine>().WithMany().HasForeignKey(x => x.BatchLineId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}