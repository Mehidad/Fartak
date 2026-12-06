using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع SoilTest به جدول soil_tests — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SoilTestConfiguration : IEntityTypeConfiguration<Fartak.Domain.Plot.SoilTest>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Plot.SoilTest> builder)
        {
            builder.ToTable("soil_tests");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Plot.SoilTestId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.PlotId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Plot.PlotId.From(v))
                .IsRequired()
                .HasColumnName("plot_id");

            builder.Property(x => x.TestedAt)
                .IsRequired()
                .HasColumnName("tested_at");

            builder.Property(x => x.LabName)
                .HasMaxLength(120)
                .HasColumnName("lab_name");

            builder.Property(x => x.Analysis)
                .HasConversion(v => JsonConvertor.SoilAnalysisToJson(v), v => JsonConvertor.SoilAnalysisFromJson(v))
                .HasColumnType("nvarchar(max)")
                .IsRequired()
                .HasColumnName("params");

            builder.Property(x => x.Summary)
                .HasColumnName("summary");

            builder.Property(x => x.RecordedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("created_by");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.RecordedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}