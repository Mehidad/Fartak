using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Unit به جدول units — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class UnitConfiguration : IEntityTypeConfiguration<Fartak.Domain.Unit.Unit>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Unit.Unit> builder)
        {
            builder.ToTable("units");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Unit.UnitId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.Code)
                .HasMaxLength(20)
                .IsRequired()
                .HasColumnName("code");

            builder.Property(x => x.Title)
                .HasMaxLength(60)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.Dimension)
                .HasMaxLength(30)
                .HasColumnName("dimension");

            builder.HasIndex(x => x.Code).IsUnique();

        }
    }
}