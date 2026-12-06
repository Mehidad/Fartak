using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع ProcurementBatch به جدول procurement_batches — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class ProcurementBatchConfiguration : IEntityTypeConfiguration<Fartak.Domain.ProcurementBatch.ProcurementBatch>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.ProcurementBatch.ProcurementBatch> builder)
        {
            builder.ToTable("procurement_batches");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.ProcurementBatch.ProcurementBatchId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.BatchCode)
                .HasMaxLength(30)
                .IsRequired()
                .HasColumnName("batch_code");

            builder.Property(x => x.SupplierId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Supplier.SupplierId.From(v))
                .HasColumnName("supplier_id");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.RequestedAt)
                .HasColumnName("requested_at");

            builder.Property(x => x.ExpectedAt)
                .HasColumnName("expected_at");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.CreatedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("created_by");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasMany(x => x.Lines).WithOne().HasForeignKey("BatchId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.Supplier.Supplier>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.BatchCode).IsUnique();

        }
    }
}