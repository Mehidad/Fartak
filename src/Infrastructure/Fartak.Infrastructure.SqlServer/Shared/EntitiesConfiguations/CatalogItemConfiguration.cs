using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CatalogItem به جدول catalog_items — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CatalogItemConfiguration : IEntityTypeConfiguration<Fartak.Domain.Catalog.CatalogItem>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Catalog.CatalogItem> builder)
        {
            builder.ToTable("catalog_items");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.CatalogItemId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.Code)
                .HasMaxLength(40)
                .IsRequired()
                .HasColumnName("code");

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.ItemTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("item_type_id");

            builder.Property(x => x.DefaultUnitId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Unit.UnitId.From(v))
                .HasColumnName("default_unit_id");

            builder.Property(x => x.ReferencePriceRial)
                .HasColumnName("ref_price_rial");

            builder.Property(x => x.PriceSourceId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("price_source_id");

            builder.Property(x => x.PriceUpdatedAt)
                .HasColumnName("price_updated_at");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.ItemTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Unit.Unit>().WithMany().HasForeignKey(x => x.DefaultUnitId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.PriceSourceId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.Code).IsUnique();

        }
    }
}