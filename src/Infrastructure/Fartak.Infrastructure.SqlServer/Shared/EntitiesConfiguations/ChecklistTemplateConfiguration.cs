using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع ChecklistTemplate به جدول checklist_templates — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class ChecklistTemplateConfiguration : IEntityTypeConfiguration<Fartak.Domain.Checklist.ChecklistTemplate>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Checklist.ChecklistTemplate> builder)
        {
            builder.ToTable("checklist_templates");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Checklist.ChecklistTemplateId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.CropId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Catalog.CropId.From(v))
                .HasColumnName("crop_id");

            builder.Property(x => x.VisitTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .HasColumnName("visit_type_id");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.HasMany(x => x.Items).WithOne().HasForeignKey("TemplateId").OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Fartak.Domain.Catalog.Crop>().WithMany().HasForeignKey(x => x.CropId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.VisitTypeId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}