using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت تجمع EscrowAccount به جدول escrow_accounts — جدول تکمیلی خارج از schema v0.9 (مطابق طراحی لایه دامنه)

namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class EscrowAccountConfiguration : IEntityTypeConfiguration<Fartak.Domain.EscrowAccount.EscrowAccount>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.EscrowAccount.EscrowAccount> builder)
        {
            builder.ToTable("escrow_accounts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.EscrowAccount.EscrowAccountId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.CaseId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Case.CaseId.From(v))
                .IsRequired()
                .HasColumnName("case_id");

            builder.Property(x => x.PaymentId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Payment.PaymentId.From(v))
                .HasColumnName("payment_id");

            builder.Property(x => x.FarmerId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("farmer_user_id");

            builder.Property(x => x.ExpertId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("expert_user_id");

            builder.Property(x => x.HeldAmountRial)
                .IsRequired()
                .HasColumnName("held_amount_rial");

            builder.Property(x => x.CommissionRate)
                .HasConversion(v => v.Rate, v => Fartak.Domain.Case.CommissionRate.Create(v))
                .HasPrecision(5, 2)
                .IsRequired()
                .HasColumnName("commission_rate");

            builder.Property(x => x.CommissionAmountRial)
                .IsRequired()
                .HasColumnName("commission_amount_rial");

            builder.Property(x => x.PayoutAmountRial)
                .IsRequired()
                .HasColumnName("payout_amount_rial");

            builder.Property(x => x.StatusId)
                .HasConversion(v => v.Value, v => Fartak.Domain.Common.LookupId.From(v))
                .IsRequired()
                .HasColumnName("status_id");

            builder.Property(x => x.OpenedAt)
                .IsRequired()
                .HasColumnName("opened_at");

            builder.Property(x => x.ReleasedAt)
                .HasColumnName("released_at");

            builder.Property(x => x.RefundedAt)
                .HasColumnName("refunded_at");

            builder.HasOne<Fartak.Domain.Case.Case>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Payment.Payment>().WithMany().HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.FarmerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.User.User>().WithMany().HasForeignKey(x => x.ExpertId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Fartak.Domain.Lookup.Lookup>().WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}