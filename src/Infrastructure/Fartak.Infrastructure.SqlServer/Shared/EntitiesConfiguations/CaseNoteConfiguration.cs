using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CaseNote به جدول case_notes — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CaseNoteConfiguration : IEntityTypeConfiguration<Fartak.Domain.Case.CaseNote>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Case.CaseNote> builder)
        {
            builder.ToTable("case_notes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseNoteId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property<Fartak.Domain.Case.CaseId>("CaseId").HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v)).HasColumnName("case_id").IsRequired();

            builder.Property(x => x.AuthorId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("author_id");

            builder.Property(x => x.Body)
                .IsRequired()
                .HasColumnName("body");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}