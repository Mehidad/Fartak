using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع AppSetting به جدول app_settings — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class AppSettingConfiguration : IEntityTypeConfiguration<Fartak.Domain.AppSetting.AppSetting>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.AppSetting.AppSetting> builder)
        {
            builder.ToTable("app_settings");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.AppSetting.AppSettingId.From(v))
                .HasMaxLength(60)
                .ValueGeneratedNever()
                .HasColumnName("key");

            builder.Property(x => x.ValueJson)
                .HasColumnType("nvarchar(max)")
                .IsRequired()
                .HasColumnName("value");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.Ignore(x => x.Key);

        }
    }
}
