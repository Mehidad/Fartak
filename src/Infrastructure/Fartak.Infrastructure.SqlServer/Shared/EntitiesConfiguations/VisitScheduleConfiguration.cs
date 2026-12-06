using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع VisitSchedule به جدول visit_schedules — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class VisitScheduleConfiguration : IEntityTypeConfiguration<Fartak.Domain.VisitSchedule.VisitSchedule>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.VisitSchedule.VisitSchedule> builder)
        {
            builder.ToTable("visit_schedules");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.FieldVisit.VisitScheduleId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<DateTime>("CreatedAt").HasColumnName("created_at").IsRequired().HasDefaultValueSql("getutcdate()");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.VisitTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("visit_type_id");

            builder.Property(x => x.ChecklistTemplateId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Checklist.ChecklistTemplateId.From(v))
                .HasColumnName("checklist_template_id");

            builder.Property(x => x.ScheduledFor)
                .IsRequired()
                .HasColumnName("scheduled_for");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.CreatedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("created_by");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.VisitTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Checklist.ChecklistTemplate>().WithMany().HasForeignKey(x => x.ChecklistTemplateId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}