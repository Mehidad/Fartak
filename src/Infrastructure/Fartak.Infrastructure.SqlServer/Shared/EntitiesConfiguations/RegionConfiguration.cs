using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Region به جدول regions — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class RegionConfiguration : IEntityTypeConfiguration<Fartak.Domain.Region.Region>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Region.Region> builder)
        {
            builder.ToTable("regions", tb =>
            {
                tb.HasCheckConstraint("ck_regions_level", "[level] IN ('province','city','village')");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Region.RegionId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.ParentId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Region.RegionId.From(v))
                .HasColumnName("parent_id");

            builder.Property(x => x.Level)
                .HasConversion(v => v.ToString().ToLowerInvariant(), v => (Fartak.Domain.Region.RegionLevel)Enum.Parse(typeof(Fartak.Domain.Region.RegionLevel), v, true))
                .HasMaxLength(20)
                .IsRequired()
                .HasColumnName("level");

            builder.Property(x => x.Name)
                .HasMaxLength(120)
                .IsRequired()
                .HasColumnName("name");

            builder.HasOne<Fartak.Domain.Region.Region>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}