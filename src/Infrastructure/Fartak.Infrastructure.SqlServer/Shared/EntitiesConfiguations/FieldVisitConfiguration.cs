using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع FieldVisit به جدول field_visits — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class FieldVisitConfiguration : IEntityTypeConfiguration<Fartak.Domain.FieldVisit.FieldVisit>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.FieldVisit.FieldVisit> builder)
        {
            builder.ToTable("field_visits");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.FieldVisit.FieldVisitId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.VisitScheduleId)
                .HasConversion(v => v.Value, v => Fartak.Domain.FieldVisit.VisitScheduleId.From(v))
                .HasColumnName("visit_schedule_id");

            builder.Property(x => x.ExpertId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("expert_id");

            builder.Property(x => x.VisitedAt)
                .IsRequired()
                .HasColumnName("visited_at");

            builder.Property(x => x.GrowthStageId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("growth_stage_id");

            builder.Property(x => x.OverallSummary)
                .HasColumnName("overall_summary");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasMany(x => x.Answers).WithOne().HasForeignKey("VisitId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Fartak.Domain.VisitSchedule.VisitSchedule>().WithMany().HasForeignKey(x => x.VisitScheduleId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ExpertId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.GrowthStageId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}