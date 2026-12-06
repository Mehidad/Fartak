using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CaseStatus به جدول case_statuses — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CaseStatusConfiguration : IEntityTypeConfiguration<Fartak.Domain.CaseStatus.CaseStatus>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.CaseStatus.CaseStatus> builder)
        {
            builder.ToTable("case_statuses");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseStatusId.From(v))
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

            builder.Property(x => x.GroupCode)
                .HasMaxLength(30)
                .IsRequired()
                .HasColumnName("group_code");

            builder.Property(x => x.SortOrder)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("sort_order");

            builder.Property(x => x.IsTerminal)
                .IsRequired()
                .HasColumnName("is_terminal");

            builder.Property(x => x.Color)
                .HasMaxLength(10)
                .HasColumnName("color");

            builder.HasMany(x => x.Transitions).WithOne().HasForeignKey("FromStatusId").OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.Code).IsUnique();

        }
    }
}