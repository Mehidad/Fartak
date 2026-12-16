using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت SupplyRequestSpecialization به جدول supply_request_specializations —
// چیپ‌های چندانتخابی «تخصص موردنیاز» فرم کشاورز؛ مقدارها از دامنهٔ expert_specialization جدول lookups
namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SupplyRequestSpecializationConfiguration : IEntityTypeConfiguration<Fartak.Domain.SupplyRequest.SupplyRequestSpecialization>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.SupplyRequest.SupplyRequestSpecialization> builder)
        {
            builder.ToTable("supply_request_specializations");

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("lookup_id");

            // FK سایه‌ای به والد — الگوی supply_request_needs
            builder.Property<Fartak.Domain.SupplyRequest.SupplyRequestId>("SupplyRequestId")
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestId.From(v))
                .HasColumnName("supply_request_id")
                .IsRequired();

            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.Id).OnDelete(DeleteBehavior.Restrict);

            // هر تخصص در هر درخواست فقط یک بار
            builder.HasKey("SupplyRequestId", "Id");
            builder.HasIndex("SupplyRequestId", "Id").IsUnique();
        }
    }
}
