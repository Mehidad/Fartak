using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class RoleConfiguration : IEntityTypeConfiguration<Fartak.Domain.Role.Role>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Role.Role> builder)
        {
            builder.ToTable("Roles"); // نام جدول در دیتابیس

            // تنظیم کلید اصلی (Value Object)
            builder.HasKey(x => x.Id);

            // مپ کردن RoleId به long
            builder.Property(x => x.Id)
                .HasConversion(
                    v => v.Value,
                    v =>Domain.Role.RoleId.From(v))
                .ValueGeneratedNever(); // ما خودمون ID رو تولید می‌کنیم (Snowflake)

            // تنظیمات پراپرتی‌ها
            builder.Property(x => x.Title)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasMaxLength(40)
                .IsRequired();

            // ایندکس یکتا برای کد نقش
            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.IsSystem)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.IsDeleted)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            // فیلتر سراسری (Global Query Filter) برای حذف منطقی (Soft Delete)
            // با این کار، EF Core به صورت خودکار رکوردهای حذف شده را در کوئری‌ها نادیده می‌گیرد
            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
