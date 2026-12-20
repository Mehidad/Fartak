using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت SupplyRequestNeed به جدول supply_request_needs — ردیف‌های «چه کمکی از فراتک نیاز دارید؟»

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SupplyRequestNeedConfiguration : IEntityTypeConfiguration<Fartak.Domain.SupplyRequest.SupplyRequestNeed>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.SupplyRequest.SupplyRequestNeed> builder)
        {
            builder.ToTable("supply_request_needs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestNeedId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            // FK سایه‌ای به والد — الگوی batch_lines
            builder.Property<Fartak.Domain.SupplyRequest.SupplyRequestId>("SupplyRequestId")
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestId.From(v))
                .HasColumnName("supply_request_id")
                .IsRequired();

            builder.Property(x => x.NeedTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("need_type_id");

            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.NeedTypeId).OnDelete(DeleteBehavior.Restrict);

            // هر نوع نیاز در هر درخواست فقط یک بار
            builder.HasIndex("SupplyRequestId", "NeedTypeId").IsUnique();
        }
    }
}
