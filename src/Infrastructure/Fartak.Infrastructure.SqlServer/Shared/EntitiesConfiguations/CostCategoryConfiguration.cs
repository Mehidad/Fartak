using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CostCategory به جدول cost_categories — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CostCategoryConfiguration : IEntityTypeConfiguration<Fartak.Domain.CostCategory.CostCategory>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.CostCategory.CostCategory> builder)
        {
            builder.ToTable("cost_categories");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.CostCategory.CostCategoryId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.Code)
                .HasMaxLength(40)
                .IsRequired()
                .HasColumnName("code");

            builder.Property(x => x.Title)
                .HasMaxLength(120)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.ParentId)
                .HasConversion(v => v.Value, v => Fartak.Domain.CostCategory.CostCategoryId.From(v))
                .HasColumnName("parent_id");

            builder.Property(x => x.SortOrder)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("sort_order");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.HasOne<Fartak.Domain.CostCategory.CostCategory>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.Code).IsUnique();

        }
    }
}