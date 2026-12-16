using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت ExpertSpecialization به جدول expert_specializations — تخصص‌های کارشناس از دامنهٔ
// expert_specialization جدول lookups (ادمین‌پذیر)؛ کلید مرکبی expert_user_id + lookup_id
namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class ExpertSpecializationConfiguration : IEntityTypeConfiguration<Fartak.Domain.ExpertProfile.ExpertSpecialization>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.ExpertProfile.ExpertSpecialization> builder)
        {
            builder.ToTable("expert_specializations");

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("lookup_id");

            builder.Property<Fartak.Domain.User.UserId>("ExpertProfileId")
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("expert_user_id")
                .IsRequired();

            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.Id).OnDelete(DeleteBehavior.Restrict);

            builder.HasKey("ExpertProfileId", "Id");
        }
    }
}
