using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// نگاشت SupplyRequestVisit به جدول supply_request_visits — گزارش بازدید مزرعهٔ کارشناس
// فرزندِ تجمع SupplyRequest (حذف آبشاری با پروندهٔ مادر)؛ کارشناس هم FK restrict دارد.
// عکس‌های هر بازدید در تجمع attachments با entity_type=supply_request_visit ارجاع می‌خورند.
namespace Fartak.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public sealed class SupplyRequestVisitConfiguration
        : IEntityTypeConfiguration<Fartak.Domain.SupplyRequest.SupplyRequestVisit>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.SupplyRequest.SupplyRequestVisit> builder)
        {
            builder.ToTable("supply_request_visits");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestVisitId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            // FK سایه‌ای به والد — الگوی supply_request_needs
            builder.Property<Fartak.Domain.SupplyRequest.SupplyRequestId>("SupplyRequestId")
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestId.From(v))
                .HasColumnName("supply_request_id")
                .IsRequired();

            builder.Property(x => x.ExpertId)
                .HasConversion(v => v.Value, v => Fartak.Domain.User.UserId.From(v))
                .IsRequired()
                .HasColumnName("expert_id");

            builder.Property(x => x.VisitedAtUtc)
                .IsRequired()
                .HasColumnName("visited_at_utc");

            builder.Property(x => x.ScheduledAtUtc)
                .IsRequired()
                .HasColumnName("scheduled_at_utc");

            builder.Property(x => x.VisitKind)
                .HasMaxLength(20)
                .IsRequired()
                .HasColumnName("visit_kind");

            builder.Property(x => x.GrowthStageCode)
                .HasMaxLength(50)
                .HasColumnName("growth_stage_code");

            builder.Property(x => x.GrowthStageTitle)
                .HasMaxLength(120)
                .HasColumnName("growth_stage_title");

            builder.Property(x => x.StatusNotes)
                .HasMaxLength(1000)
                .HasColumnName("status_notes");

            builder.Property(x => x.VisitNeedKeysJson)
                .HasMaxLength(500)
                .HasColumnName("visit_need_keys");

            builder.Property(x => x.ReviewNotes)
                .HasMaxLength(2000)
                .HasColumnName("review_notes");

            builder.Property(x => x.ChecklistNotes)
                .HasMaxLength(2000)
                .HasColumnName("checklist_notes");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.HasOne<Fartak.Domain.User.User>().WithMany()
                .HasForeignKey(x => x.ExpertId).OnDelete(DeleteBehavior.Restrict);

            // کلیدهای پرونده در خواندن لیست/جزئیات + گزارش‌های هر کارشناس
            builder.HasIndex("SupplyRequestId");
            builder.HasIndex(x => x.ExpertId);
            builder.HasIndex(x => x.ScheduledAtUtc);
        }
    }

    // نگاشت SupplyRequestVisitChecklistItem به جدول supply_request_visit_checklist_items
    public sealed class SupplyRequestVisitChecklistItemConfiguration
        : IEntityTypeConfiguration<Fartak.Domain.SupplyRequest.SupplyRequestVisitChecklistItem>
    {
        public void Configure(EntityTypeBuilder<Fartak.Domain.SupplyRequest.SupplyRequestVisitChecklistItem> builder)
        {
            builder.ToTable("supply_request_visit_checklist_items");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestVisitChecklistItemId.From(v))
                .ValueGeneratedNever()
                .HasColumnName("id");

            // FK سایه‌ای به بازدید مادر — حذف آبشاری
            builder.Property<Fartak.Domain.SupplyRequest.SupplyRequestVisitId>("SupplyRequestVisitId")
                .HasConversion(v => v.Value, v => Fartak.Domain.SupplyRequest.SupplyRequestVisitId.From(v))
                .HasColumnName("supply_request_visit_id")
                .IsRequired();

            builder.Property(x => x.Key)
                .HasMaxLength(50)
                .IsRequired()
                .HasColumnName("item_key");

            builder.Property(x => x.Checked)
                .IsRequired()
                .HasColumnName("checked");

            builder.Property(x => x.ConditionCode)
                .HasMaxLength(20)
                .HasColumnName("condition_code");

            // برای هر کلید چک‌لیست فقط یک آیتم در هر بازدید (سند BACKEND_API)
            builder.HasIndex("SupplyRequestVisitId", "Key").IsUnique();
        }
    }
}
