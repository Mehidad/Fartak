using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع InsurancePolicy به جدول insurance_policies — مطابق fartak_schema_v0.9

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class InsurancePolicyConfiguration : IEntityTypeConfiguration<Fartak.Domain.InsurancePolicy.InsurancePolicy>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.InsurancePolicy.InsurancePolicy> builder)
        {
            builder.ToTable("insurance_policies");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.InsurancePolicy.InsurancePolicyId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.CompanyName)
                .HasMaxLength(120)
                .IsRequired()
                .HasColumnName("company_name");

            builder.Property(x => x.PolicyNo)
                .HasMaxLength(60)
                .IsRequired()
                .HasColumnName("policy_no");

            builder.Property(x => x.CoverageStart)
                .HasColumnType("date")
                .HasColumnName("coverage_start");

            builder.Property(x => x.CoverageEnd)
                .HasColumnType("date")
                .HasColumnName("coverage_end");

            builder.Property(x => x.PremiumRial)
                .HasColumnName("premium_rial");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.Meta)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("meta");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
