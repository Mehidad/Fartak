using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Delivery به جدول deliveries — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class DeliveryConfiguration : IEntityTypeConfiguration<Fartak.Domain.Delivery.Delivery>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Delivery.Delivery> builder)
        {
            builder.ToTable("deliveries");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Delivery.DeliveryId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.BatchId)
                .HasConversion(v => v.Value, v => Fartak.Domain.ProcurementBatch.ProcurementBatchId.From(v))
                .HasColumnName("batch_id");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.DeliveredAt)
                .HasColumnName("delivered_at");

            builder.Property(x => x.ReceivedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("received_by");

            builder.Property(x => x.ConfirmedAt)
                .HasColumnName("confirmed_at");

            builder.Property(x => x.Carrier)
                .HasMaxLength(120)
                .HasColumnName("carrier");

            builder.Property(x => x.VehiclePlate)
                .HasMaxLength(20)
                .HasColumnName("vehicle_plate");

            builder.Property(x => x.TransportCostRial)
                .IsRequired()
                .HasColumnName("transport_cost_rial");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasMany(x => x.Items).WithOne().HasForeignKey("DeliveryId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Fartak.Domain.ProcurementBatch.ProcurementBatch>().WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ReceivedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}