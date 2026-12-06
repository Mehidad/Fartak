using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CaseStatusTransition به جدول case_status_transitions — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CaseStatusTransitionConfiguration : IEntityTypeConfiguration<Fartak.Domain.CaseStatus.CaseStatusTransition>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.CaseStatus.CaseStatusTransition> builder)
        {
            builder.ToTable("case_status_transitions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.CaseStatus.CaseStatusTransitionId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Case.CaseStatusId>("FromStatusId").HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseStatusId.From(v)).HasColumnName("from_status_id").IsRequired();

            builder.Property(x => x.ToStatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseStatusId.From(v))
                .IsRequired()
                .HasColumnName("to_status_id");

            builder.Property(x => x.AllowedRoleCodes)
                .HasConversion(v => JsonConvertor.RoleCodesToJson(v), v => JsonConvertor.RoleCodesFromJson(v))
                .HasColumnType("nvarchar(max)")
                .IsRequired()
                .HasColumnName("allowed_role_codes");

            builder.Property(x => x.AllowedRoleCodes).Metadata.SetValueComparer(
                new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyList<string>>(
                    (a, b) => a.SequenceEqual(b),
                    v => v.Aggregate(0, (h, s) => HashCode.Combine(h, s)),
                    v => v.ToList()));

            builder.Property(x => x.IsAutomatic)
                .IsRequired()
                .HasColumnName("is_automatic");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.HasOne<Fartak.Domain.CaseStatus.CaseStatus>().WithMany().HasForeignKey(x => x.ToStatusId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex("FromStatusId", "ToStatusId").IsUnique();

        }
    }
}