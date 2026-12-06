using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع HarvestRecord به جدول harvest_records — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class HarvestRecordConfiguration : IEntityTypeConfiguration<Fartak.Domain.HarvestRecord.HarvestRecord>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.HarvestRecord.HarvestRecord> builder)
        {
            builder.ToTable("harvest_records");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.HarvestRecord.HarvestRecordId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.WeighedAt)
                .IsRequired()
                .HasColumnName("weighed_at");

            builder.Property(x => x.CenterTitle)
                .HasMaxLength(150)
                .HasColumnName("center_title");

            builder.Property(x => x.GrossKg)
                .HasPrecision(12, 2)
                .HasColumnName("gross_kg");

            builder.Property(x => x.TareKg)
                .HasPrecision(12, 2)
                .HasColumnName("tare_kg");

            builder.Property(x => x.NetKg)
                .HasPrecision(12, 2)
                .HasColumnName("net_kg");

            builder.Property(x => x.MoisturePct)
                .HasPrecision(5, 2)
                .HasColumnName("moisture_pct");

            builder.Property(x => x.GradeTitle)
                .HasMaxLength(60)
                .HasColumnName("grade_title");

            builder.Property(x => x.RecordedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("recorded_by");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.RecordedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
