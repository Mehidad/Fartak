using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CaseRecommendation به جدول case_recommendations — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CaseRecommendationConfiguration : IEntityTypeConfiguration<Fartak.Domain.CaseRecommendation.CaseRecommendation>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.CaseRecommendation.CaseRecommendation> builder)
        {
            builder.ToTable("case_recommendations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.CaseRecommendation.CaseRecommendationId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.VisitId)
                .HasConversion(v => v.Value, v => Fartak.Domain.FieldVisit.FieldVisitId.From(v))
                .HasColumnName("visit_id");

            builder.Property(x => x.AuthorId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("author_id");

            builder.Property(x => x.Body)
                .IsRequired()
                .HasColumnName("body");

            builder.Property(x => x.NotifyManager)
                .IsRequired()
                .HasColumnName("notify_manager");

            builder.Property(x => x.NotifyFarmer)
                .IsRequired()
                .HasColumnName("notify_farmer");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Fartak.Domain.FieldVisit.FieldVisit>().WithMany().HasForeignKey(x => x.VisitId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}