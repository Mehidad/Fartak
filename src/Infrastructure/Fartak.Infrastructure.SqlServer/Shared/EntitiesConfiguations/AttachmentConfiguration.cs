using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Attachment به جدول attachments — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class AttachmentConfiguration : IEntityTypeConfiguration<Fartak.Domain.Attachment.Attachment>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Attachment.Attachment> builder)
        {
            builder.ToTable("attachments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Attachment.AttachmentId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.EntityType)
                .HasMaxLength(40)
                .IsRequired()
                .HasColumnName("entity_type");

            builder.Property(x => x.EntityId)
                .IsRequired()
                .HasColumnName("entity_id");

            builder.Property(x => x.FilePath)
                .HasMaxLength(400)
                .IsRequired()
                .HasColumnName("file_path");

            builder.Property(x => x.OriginalName)
                .HasMaxLength(200)
                .HasColumnName("original_name");

            builder.Property(x => x.MimeType)
                .HasMaxLength(100)
                .HasColumnName("mime_type");

            builder.Property(x => x.SizeBytes)
                .HasColumnName("size_bytes");

            builder.Property(x => x.Gps)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("gps");

            builder.Property(x => x.TakenAt)
                .HasColumnName("taken_at");

            builder.Property(x => x.UploadedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("uploaded_by");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.UploadedBy).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
