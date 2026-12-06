using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع FarmerProfile به جدول farmer_profiles — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class FarmerProfileConfiguration : IEntityTypeConfiguration<Fartak.Domain.FarmerProfile.FarmerProfile>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.FarmerProfile.FarmerProfile> builder)
        {
            builder.ToTable("farmer_profiles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("user_id");

            builder.Property(x => x.NationalId)
                .HasConversion(v => v.Value, v => Fartak.Domain.FarmerProfile.NationalId.Create(v))
                .HasMaxLength(10)
                .HasColumnName("national_id");

            builder.Property(x => x.PostalCode)
                .HasConversion(v => v.Value, v => Fartak.Domain.FarmerProfile.PostalCode.Create(v))
                .HasMaxLength(10)
                .HasColumnName("postal_code");

            builder.Property(x => x.FixedPhone)
                .HasMaxLength(15)
                .HasColumnName("fixed_phone");

            builder.Property(x => x.Region)
                .HasConversion(v => v.Value, v => Fartak.Domain.Region.RegionId.From(v))
                .HasColumnName("region_id");

            builder.Property(x => x.Village)
                .HasMaxLength(120)
                .HasColumnName("village");

            builder.Property(x => x.Address)
                .HasColumnName("address");

            builder.Property(x => x.BankName)
                .HasMaxLength(100)
                .HasColumnName("bank_name");

            builder.Property(x => x.Sheba)
                .HasConversion(v => v.Value, v => Fartak.Domain.FarmerProfile.Sheba.Create(v))
                .HasMaxLength(26)
                .HasColumnName("sheba");

            builder.Property(x => x.AccountNo)
                .HasMaxLength(30)
                .HasColumnName("account_no");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasOne<Fartak.Domain.Region.Region>().WithMany().HasForeignKey(x => x.Region).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Fartak.Domain.User.User>().WithOne().HasForeignKey<Fartak.Domain.FarmerProfile.FarmerProfile>(x => x.Id).OnDelete(DeleteBehavior.Cascade);

        }
    }
}