using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع SaleAllocation به جدول sale_allocations — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SaleAllocationConfiguration : IEntityTypeConfiguration<Fartak.Domain.Sale.SaleAllocation>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Sale.SaleAllocation> builder)
        {
            builder.ToTable("sale_allocations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Sale.SaleAllocationId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Sale.SaleId>("SaleId").HasConversion(v => v.Value, v => Fartak.Domain.Sale.SaleId.From(v)).HasColumnName("sale_id").IsRequired();

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.AllocatedKg)
                .HasPrecision(12, 2)
                .IsRequired()
                .HasColumnName("allocated_kg");

            builder.Property(x => x.AllocatedRial)
                .HasColumnName("allocated_rial");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex("SaleId", "CaseId").IsUnique();

        }
    }
}
