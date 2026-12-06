using System;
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

            // کاربر با OTP ساخته می‌شود و نامش بعداً با SetProfile می‌آید — پس nullable
            // (این با ALTER دستی که قبلاً روی full_name زدی هم هماهنگ است)
            builder.Property(x => x.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            // نقش کاربر — nullable چون کاربر تازه‌ثبت‌نام هنوز نقش ندارد
            builder.Property(x => x.RoleId)
                .HasColumnName("role_id");

            // کد یک‌بارمصرف — ValueObject جاسازی‌شده داخل تجمع
            builder.OwnsOne(x => x.OtpCode, otp =>
            {
                otp.Property(o => o.Code).HasColumnName("OtpCode_Code").HasMaxLength(10);
                otp.Property(o => o.ExpiredAt).HasColumnName("OtpCode_ExpiredAt");
            });

            // توکن بازیابی — برای /auth/refresh و خروج
            builder.OwnsOne(x => x.RefreshToken, rt =>
            {
                rt.Property(r => r.Token).HasColumnName("RefreshToken_Token").HasMaxLength(200);
                rt.Property(r => r.ExpiredAt).HasColumnName("RefreshToken_ExpiredAt");
                rt.Property(r => r.IsRevoked).HasColumnName("RefreshToken_IsRevoked");
            });

            // شماره موبایل یکتا — قلب lookup در لاگین
            builder.HasIndex(x => x.PhoneNumber)
                .IsUnique()
                .HasDatabaseName("UX_users_phone");

            builder.Ignore(x => x.HasRole); // فقط پراپرتی محاسباتی — درست است که بماند
        }
    }
}