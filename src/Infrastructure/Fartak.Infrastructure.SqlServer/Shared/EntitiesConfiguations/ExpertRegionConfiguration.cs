using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع ExpertRegion به جدول expert_regions — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class ExpertRegionConfiguration : IEntityTypeConfiguration<Fartak.Domain.ExpertProfile.ExpertRegion>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.ExpertProfile.ExpertRegion> builder)
        {
            builder.ToTable("expert_regions");

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Region.RegionId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("region_id");

            builder.Property<Fartak.Domain.User.UserId>("ExpertProfileId").HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v)).HasColumnName("expert_user_id").IsRequired();

            builder.HasOne<Fartak.Domain.Region.Region>().WithMany().HasForeignKey(x => x.Id).OnDelete(DeleteBehavior.Restrict);

            builder.HasKey("ExpertProfileId", "Id");

        }
    }
}