using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع TrackingSequence به جدول tracking_sequences — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class TrackingSequenceConfiguration : IEntityTypeConfiguration<Fartak.Domain.TrackingSequence.TrackingSequence>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.TrackingSequence.TrackingSequence> builder)
        {
            builder.ToTable("tracking_sequences");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.TrackingSequence.TrackingSequenceId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("jalali_year");

            builder.Property(x => x.LastSeq)
                .IsRequired()
                .HasColumnName("last_seq");

        }
    }
}
