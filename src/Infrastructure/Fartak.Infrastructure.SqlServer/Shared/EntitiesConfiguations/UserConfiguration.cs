using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع User به جدول users — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<Fartak.Domain.User.User>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.User.User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<bool>("IsActive").HasColumnName("is_active").IsRequired().HasDefaultValue(true);
            builder.Property<DateTime?>("LastLoginAt").HasColumnName("last_login_at");

            builder.Property(x => x.PhoneNumber)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.Phone.Create(v).Value)
                .HasMaxLength(15)
                .IsRequired()
                .HasColumnName("phone");

            builder.Property(x => x.FullName)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("full_name");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Ignore(x => x.HasRole);
            builder.Ignore(x => x.OtpCode);
            builder.Ignore(x => x.RefreshToken);
            builder.Ignore(x => x.RoleId);

        }
    }
}