using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Supplier به جدول suppliers — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SupplierConfiguration : IEntityTypeConfiguration<Fartak.Domain.Supplier.Supplier>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Supplier.Supplier> builder)
        {
            builder.ToTable("suppliers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Supplier.SupplierId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");

            builder.Property(x => x.ContactName)
                .HasMaxLength(120)
                .HasColumnName("contact_name");

            builder.Property(x => x.Category)
                .HasMaxLength(80)
                .HasColumnName("category");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

        }
    }
}