using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Crop به جدول crops — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CropConfiguration : IEntityTypeConfiguration<Fartak.Domain.Catalog.Crop>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Catalog.Crop> builder)
        {
            builder.ToTable("crops");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.CropId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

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

            builder.HasMany(x => x.Varieties).WithOne().HasForeignKey("CropId").OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.Code).IsUnique();

        }
    }
}