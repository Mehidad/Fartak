using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع SupplierInvoice به جدول supplier_invoices — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SupplierInvoiceConfiguration : IEntityTypeConfiguration<Fartak.Domain.SupplierInvoice.SupplierInvoice>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.SupplierInvoice.SupplierInvoice> builder)
        {
            builder.ToTable("supplier_invoices");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplierInvoice.SupplierInvoiceId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.BatchId)
                .HasConversion(v => v.Value, v => Fartak.Domain.ProcurementBatch.ProcurementBatchId.From(v))
                .IsRequired()
                .HasColumnName("batch_id");

            builder.Property(x => x.InvoiceNo)
                .HasMaxLength(60)
                .IsRequired()
                .HasColumnName("invoice_no");

            builder.Property(x => x.IssuedAt)
                .HasColumnType("date")
                .IsRequired()
                .HasColumnName("issued_at");

            builder.Property(x => x.TotalRial)
                .IsRequired()
                .HasColumnName("total_rial");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.ProcurementBatch.ProcurementBatch>().WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}