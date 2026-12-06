using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Notification به جدول notifications — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class NotificationConfiguration : IEntityTypeConfiguration<Fartak.Domain.Notification.Notification>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Notification.Notification> builder)
        {
            builder.ToTable("notifications");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Notification.NotificationId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<DateTime?>("SentAt").HasColumnName("sent_at");

            builder.Property(x => x.RecipientId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("recipient_user_id");

            builder.Property(x => x.TypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("channel_id");

            builder.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.Body)
                .HasColumnName("body");

            builder.Property(x => x.RelatedEntityType)
                .HasMaxLength(40)
                .HasColumnName("entity_type");

            builder.Property(x => x.RelatedEntityId)
                .HasColumnName("entity_id");

            builder.Property(x => x.ReadAt)
                .HasColumnName("read_at");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Ignore(x => x.CaseId);
            builder.Ignore(x => x.IsRead);

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.TypeId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
