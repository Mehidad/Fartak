using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Lookup به جدول lookups — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class LookupConfiguration : IEntityTypeConfiguration<Fartak.Domain.Lookup.Lookup>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Lookup.Lookup> builder)
        {
            builder.ToTable("lookups");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.Domain)
                .HasMaxLength(50)
                .IsRequired()
                .HasColumnName("domain");

            builder.Property(x => x.Code)
                .HasMaxLength(50)
                .IsRequired()
                .HasColumnName("code");

            builder.Property(x => x.Title)
                .HasMaxLength(120)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.SortOrder)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("sort_order");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.HasIndex(x => new { x.Domain, x.Code }).IsUnique();

        }
    }
}