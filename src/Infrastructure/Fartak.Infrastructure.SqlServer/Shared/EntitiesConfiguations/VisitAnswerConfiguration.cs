using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع VisitAnswer به جدول visit_answers — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class VisitAnswerConfiguration : IEntityTypeConfiguration<Fartak.Domain.FieldVisit.VisitAnswer>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.FieldVisit.VisitAnswer> builder)
        {
            builder.ToTable("visit_answers", tb =>
            {
                tb.HasCheckConstraint("ck_visit_answer_source", "template_item_id IS NOT NULL OR question_text IS NOT NULL");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.FieldVisit.VisitAnswerId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.FieldVisit.FieldVisitId>("VisitId").HasConversion(v => v.Value, v => Fartak.Domain.FieldVisit.FieldVisitId.From(v)).HasColumnName("visit_id").IsRequired();

            builder.Property(x => x.TemplateItemId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Checklist.ChecklistTemplateItemId.From(v))
                .HasColumnName("template_item_id");

            builder.Property(x => x.QuestionText)
                .HasMaxLength(200)
                .HasColumnName("question_text");

            builder.Property(x => x.AnswerTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("answer_type_id");

            builder.Property(x => x.RatingId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("rating_id");

            builder.Property(x => x.BoolValue)
                .HasColumnName("bool_value");

            builder.Property(x => x.NumericValue)
                .HasPrecision(12, 3)
                .HasColumnName("numeric_value");

            builder.Property(x => x.UnitId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Unit.UnitId.From(v))
                .HasColumnName("unit_id");

            builder.Property(x => x.TextValue)
                .HasColumnName("text_value");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.HasOne<Fartak.Domain.Checklist.ChecklistTemplateItem>().WithMany().HasForeignKey(x => x.TemplateItemId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.AnswerTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.RatingId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Unit.Unit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}