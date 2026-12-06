using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Settlement به جدول settlements — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SettlementConfiguration : IEntityTypeConfiguration<Fartak.Domain.Settlement.Settlement>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Settlement.Settlement> builder)
        {
            builder.ToTable("settlements");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Settlement.SettlementId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.GrossSaleRial)
                .IsRequired()
                .HasColumnName("gross_sale_rial");

            builder.Property(x => x.TotalCostsRial)
                .IsRequired()
                .HasColumnName("total_costs_rial");

            builder.Property(x => x.CommissionRial)
                .IsRequired()
                .HasColumnName("commission_rial");

            builder.Property(x => x.FarmerShareRial)
                .IsRequired()
                .HasColumnName("farmer_share_rial");

            builder.Property(x => x.SettlementTypeId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("settlement_type_id");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.SettledAt)
                .HasColumnName("settled_at");

            builder.Property(x => x.CreatedBy)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .HasColumnName("created_by");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.SettlementTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.CaseId).IsUnique();

        }
    }
}
