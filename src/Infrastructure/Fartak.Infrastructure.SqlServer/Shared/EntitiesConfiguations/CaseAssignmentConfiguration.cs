using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CaseAssignment به جدول case_assignments — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CaseAssignmentConfiguration : IEntityTypeConfiguration<Fartak.Domain.Case.CaseAssignment>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Case.CaseAssignment> builder)
        {
            builder.ToTable("case_assignments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseAssignmentId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Case.CaseId>("CaseId").HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v)).HasColumnName("case_id").IsRequired();

            builder.Property(x => x.ExpertId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("expert_id");

            builder.Property(x => x.SourceId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("source_id");

            builder.Property(x => x.AssignedAt)
                .IsRequired()
                .HasColumnName("assigned_at");

            builder.Property(x => x.Deadline)
                .IsRequired()
                .HasColumnName("deadline");

            builder.Property(x => x.RespondedAt)
                .HasColumnName("responded_at");

            builder.Property(x => x.OutcomeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("outcome_id");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Ignore(x => x.IsOpen);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ExpertId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.SourceId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.OutcomeId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}