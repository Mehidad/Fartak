using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CostEntry به جدول cost_entries — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CostEntryConfiguration : IEntityTypeConfiguration<Fartak.Domain.CostEntry.CostEntry>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.CostEntry.CostEntry> builder)
        {
            builder.ToTable("cost_entries", tb =>
            {
                tb.HasCheckConstraint("ck_cost_entries_amount", "amount_rial >= 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.CostEntry.CostEntryId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.PlanLineId)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanLineId.From(v))
                .HasColumnName("plan_line_id");

            builder.Property(x => x.CategoryId)
                .HasConversion(v => v.Value, v => Fartak.Domain.CostCategory.CostCategoryId.From(v))
                .IsRequired()
                .HasColumnName("category_id");

            builder.Property(x => x.AmountRial)
                .IsRequired()
                .HasColumnName("amount_rial");

            builder.Property(x => x.OccurredAt)
                .HasColumnType("date")
                .IsRequired()
                .HasColumnName("occurred_at");

            builder.Property(x => x.Description)
                .HasColumnName("description");

            builder.Property(x => x.SourceId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("source_id");

            builder.Property(x => x.CreatedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("created_by");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Fartak.Domain.PlanVersion.PlanLine>().WithMany().HasForeignKey(x => x.PlanLineId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.CostCategory.CostCategory>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.SourceId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}