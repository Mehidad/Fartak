using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع ExpertProfile به جدول expert_profiles — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class ExpertProfileConfiguration : IEntityTypeConfiguration<Fartak.Domain.ExpertProfile.ExpertProfile>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.ExpertProfile.ExpertProfile> builder)
        {
            builder.ToTable("expert_profiles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("user_id");

            builder.Property(x => x.Specialty)
                .HasMaxLength(120)
                .HasColumnName("specialty");

            builder.Property(x => x.MaxActiveCases)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("max_active_cases");

            builder.Property(x => x.MaxDailyVisits)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("max_daily_visits");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.HasMany(x => x.CoveredRegions).WithOne().HasForeignKey("ExpertProfileId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.User.User>().WithOne().HasForeignKey<Fartak.Domain.ExpertProfile.ExpertProfile>(x => x.Id).OnDelete(DeleteBehavior.Cascade);

        }
    }
}