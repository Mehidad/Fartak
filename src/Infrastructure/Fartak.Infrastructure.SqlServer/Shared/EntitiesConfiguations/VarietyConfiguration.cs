using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Variety به جدول varieties — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class VarietyConfiguration : IEntityTypeConfiguration<Fartak.Domain.Catalog.Variety>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Catalog.Variety> builder)
        {
            builder.ToTable("varieties");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.VarietyId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Catalog.CropId>("CropId").HasConversion(v => v.Value, v => Fartak.Domain.Catalog.CropId.From(v)).HasColumnName("crop_id").IsRequired();

            builder.Property(x => x.Code)
                .HasMaxLength(40)
                .IsRequired()
                .HasColumnName("code");

            builder.Property(x => x.Title)
                .HasMaxLength(120)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.HasIndex("CropId", "Code").IsUnique();

        }
    }
}