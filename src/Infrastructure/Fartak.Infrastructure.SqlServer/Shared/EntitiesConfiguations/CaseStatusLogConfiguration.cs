using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CaseStatusLog به جدول case_status_logs — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CaseStatusLogConfiguration : IEntityTypeConfiguration<Fartak.Domain.Case.CaseStatusLog>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Case.CaseStatusLog> builder)
        {
            builder.ToTable("case_status_logs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseStatusLogId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Case.CaseId>("CaseId").HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v)).HasColumnName("case_id").IsRequired();

            builder.Property(x => x.FromStatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseStatusId.From(v))
                .HasColumnName("from_status_id");

            builder.Property(x => x.ToStatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseStatusId.From(v))
                .IsRequired()
                .HasColumnName("to_status_id");

            builder.Property(x => x.ChangedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("changed_by");

            builder.Property(x => x.ChangedAt)
                .IsRequired()
                .HasColumnName("changed_at");

            builder.Property(x => x.IsAutomatic)
                .IsRequired()
                .HasColumnName("is_automatic");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.HasOne<Fartak.Domain.CaseStatus.CaseStatus>().WithMany().HasForeignKey(x => x.FromStatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.CaseStatus.CaseStatus>().WithMany().HasForeignKey(x => x.ToStatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ChangedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}