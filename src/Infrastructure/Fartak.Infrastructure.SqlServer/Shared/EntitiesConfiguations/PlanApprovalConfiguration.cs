using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع PlanApproval به جدول plan_approvals — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class PlanApprovalConfiguration : IEntityTypeConfiguration<Fartak.Domain.PlanVersion.PlanApproval>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.PlanVersion.PlanApproval> builder)
        {
            builder.ToTable("plan_approvals", tb =>
            {
                tb.HasCheckConstraint("ck_plan_approvals_role", "[approver_role] IN ('expert','farmer')");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanApprovalId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.PlanVersion.PlanVersionId>("PlanVersionId").HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanVersionId.From(v)).HasColumnName("plan_version_id").IsRequired();

            builder.Property(x => x.ApproverRole)
                .HasMaxLength(10)
                .IsRequired()
                .HasColumnName("approver_role");

            builder.Property(x => x.ApprovedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("approved_by");

            builder.Property(x => x.DecidedAt)
                .HasColumnName("decided_at");

            builder.Property(x => x.DecisionId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("decision_id");

            builder.Property(x => x.Comment)
                .HasColumnName("comment");

            builder.Ignore(x => x.IsDecided);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ApprovedBy).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.DecisionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex("PlanVersionId", "ApproverRole").IsUnique();

        }
    }
}