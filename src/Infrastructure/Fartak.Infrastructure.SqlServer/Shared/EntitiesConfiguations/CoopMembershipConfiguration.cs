using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع CoopMembership به جدول coop_memberships — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class CoopMembershipConfiguration : IEntityTypeConfiguration<Fartak.Domain.CoopMembership.CoopMembership>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.CoopMembership.CoopMembership> builder)
        {
            builder.ToTable("coop_memberships");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.CoopMembership.CoopMembershipId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.FarmerUserId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("farmer_user_id");

            builder.Property(x => x.CoopTitle)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("coop_title");

            builder.Property(x => x.MemberNo)
                .HasMaxLength(40)
                .IsRequired()
                .HasColumnName("member_no");

            builder.Property(x => x.JoinedAt)
                .HasColumnType("date")
                .HasColumnName("joined_at");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.FarmerUserId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
