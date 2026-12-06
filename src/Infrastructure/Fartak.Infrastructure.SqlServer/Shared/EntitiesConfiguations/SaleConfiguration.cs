using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Sale به جدول sales — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SaleConfiguration : IEntityTypeConfiguration<Fartak.Domain.Sale.Sale>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Sale.Sale> builder)
        {
            builder.ToTable("sales");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Sale.SaleId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.LotCode)
                .HasMaxLength(30)
                .IsRequired()
                .HasColumnName("lot_code");

            builder.Property(x => x.BuyerTitle)
                .HasMaxLength(150)
                .HasColumnName("buyer_title");

            builder.Property(x => x.SoldAt)
                .HasColumnType("date")
                .IsRequired()
                .HasColumnName("sold_at");

            builder.Property(x => x.PricePerKgRial)
                .HasColumnName("price_per_kg_rial");

            builder.Property(x => x.TotalRial)
                .HasColumnName("total_rial");

            builder.Property(x => x.GradeTitle)
                .HasMaxLength(60)
                .HasColumnName("grade_title");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasMany(x => x.Allocations).WithOne().HasForeignKey("SaleId").OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.LotCode).IsUnique();

        }
    }
}
