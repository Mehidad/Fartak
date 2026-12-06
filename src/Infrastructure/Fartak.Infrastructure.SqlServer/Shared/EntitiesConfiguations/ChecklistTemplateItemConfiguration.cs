using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع ChecklistTemplateItem به جدول checklist_template_items — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class ChecklistTemplateItemConfiguration : IEntityTypeConfiguration<Fartak.Domain.Checklist.ChecklistTemplateItem>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Checklist.ChecklistTemplateItem> builder)
        {
            builder.ToTable("checklist_template_items");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Checklist.ChecklistTemplateItemId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Checklist.ChecklistTemplateId>("TemplateId").HasConversion(v => v.Value, v => Fartak.Domain.Checklist.ChecklistTemplateId.From(v)).HasColumnName("template_id").IsRequired();

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.SortOrder)
                .HasColumnType("smallint")
                .IsRequired()
                .HasColumnName("sort_order");

            builder.Property(x => x.AnswerTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("answer_type_id");

            builder.Property(x => x.UnitId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Unit.UnitId.From(v))
                .HasColumnName("unit_id");

            builder.Property(x => x.IsRequired)
                .IsRequired()
                .HasColumnName("is_required");

            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.AnswerTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Unit.Unit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}