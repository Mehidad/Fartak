using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع PlanPhase به جدول plan_phases — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class PlanPhaseConfiguration : IEntityTypeConfiguration<Fartak.Domain.PlanVersion.PlanPhase>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.PlanVersion.PlanPhase> builder)
        {
            builder.ToTable("plan_phases");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanPhaseId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.PlanVersion.PlanVersionId>("PlanVersionId").HasConversion(v => v.Value, v => Fartak.Domain.PlanVersion.PlanVersionId.From(v)).HasColumnName("plan_version_id").IsRequired();

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.SortOrder)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("sort_order");

        }
    }
}