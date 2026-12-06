using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع Contract به جدول contracts — جدول تکمیلی خارج از schema v0.9 (مطابق طراحی لایه دامنه)

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class ContractConfiguration : IEntityTypeConfiguration<Fartak.Domain.Contract.Contract>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.Contract.Contract> builder)
        {
            builder.ToTable("contracts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.Contract.ContractId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.FarmerId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("farmer_user_id");

            builder.Property(x => x.ExpertId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("expert_user_id");

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("title");

            builder.Property(x => x.TotalAmountRial)
                .IsRequired()
                .HasColumnName("total_amount_rial");

            builder.Property(x => x.CommissionRate)
                .HasConversion(v => v.Rate, v => Fartak.Domain.Case.CommissionRate.Create(v))
                .HasPrecision(5, 2)
                .HasColumnName("commission_rate");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.StartDate)
                .HasColumnName("start_date");

            builder.Property(x => x.EndDate)
                .HasColumnName("end_date");

            builder.Property(x => x.BankName)
                .HasMaxLength(100)
                .HasColumnName("bank_name");

            builder.Property(x => x.GuaranteeNumber)
                .HasMaxLength(60)
                .HasColumnName("guarantee_number");

            builder.Property(x => x.GuaranteeAmountRial)
                .HasColumnName("guarantee_amount_rial");

            builder.Property(x => x.GuaranteeValidUntil)
                .HasColumnName("guarantee_valid_until");

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.FarmerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ExpertId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}