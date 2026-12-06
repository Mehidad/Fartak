using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Payment به جدول payments — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class PaymentConfiguration : IEntityTypeConfiguration<Fartak.Domain.Payment.Payment>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Payment.Payment> builder)
        {
            builder.ToTable("payments", tb =>
            {
                tb.HasCheckConstraint("ck_payments_amount", "amount_rial > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Payment.PaymentId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.SupplierInvoice.SupplierInvoiceId?>("InvoiceId").HasConversion(v => v.Value, v => Fartak.Domain.SupplierInvoice.SupplierInvoiceId.From(v)).HasColumnName("invoice_id");
            builder.Property<Fartak.Domain.Common.LookupId?>("PayeeTypeId").HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v)).HasColumnName("payee_type_id");
            builder.Property<string?>("PayeeTitle").HasColumnName("payee_title");
            builder.Property<Fartak.Domain.User.UserId?>("CreatedBy").HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v)).HasColumnName("created_by");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.AmountRial)
                .IsRequired()
                .HasColumnName("amount_rial");

            builder.Property(x => x.PaidAt)
                .HasColumnType("date")
                .IsRequired()
                .HasColumnName("paid_at");

            builder.Property(x => x.MethodId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("method_id");

            builder.Property(x => x.ReferenceNo)
                .HasMaxLength(60)
                .HasColumnName("reference_no");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Ignore(x => x.ContractId);
            builder.Ignore(x => x.KindId);
            builder.Ignore(x => x.PayeeId);
            builder.Ignore(x => x.PayerId);
            builder.Ignore(x => x.StatusId);
            builder.Ignore(x => x.UpdatedAt);

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.SupplierInvoice.SupplierInvoice>().WithMany().HasForeignKey("InvoiceId").OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey("PayeeTypeId").OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.MethodId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey("CreatedBy").OnDelete(DeleteBehavior.Restrict);

        }
    }
}