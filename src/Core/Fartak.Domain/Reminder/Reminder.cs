using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Case;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.Reminder.Events;
using Fartak.Domain.User;

namespace Fartak.Domain.Reminder
{
    // یادآور خودکار (جدول reminders) — سناریو ۸ هندوور: از زمان‌بندی بازدید/برنامه/SLA
    // تولید می‌شود و جداگانه برای کشاورز و کارشناس ارسال می‌گردد؛ مبنای اعلان‌های دوره‌ای.
    //
    // ارجاع عمومی به موجودیت مبدأ با (RefEntityType + RefEntityId) — همان الگوی ارجاع عمومی
    // Notification؛ invariant دامنه: نوع و شناسه باید با هم ارسال یا با هم خالی باشند.
    //
    // گارد دامنه‌ای: سررسید جدید نمی‌تواند در گذشته باشد (DueAtInPast) —
    // یادآوریِ منقضی‌شده معنا ندارد؛ گذار وضعیت با lookup مدیریت می‌شود
    // (domain=reminder_status) و اعتبارسنجی گذارها در لایه Application است.
    //
    // طبق قاعده timestamp/is_active: اسکیما فقط created_at دارد و updated_at ندارد
    // → فقط CreatedAt نگه می‌شود؛ بدون UpdatedAt؛ بدون Activate/Deactivate.
    public sealed class Reminder : AggregateRoot<ReminderId>
    {
        public const int MaxRefEntityTypeLength = 40;   // varchar(40)

        public UserId UserId { get; private set; }                  // گیرندهٔ یادآور (کشاورز یا کارشناس)
        public CaseId? CaseId { get; private set; }                 // پروندهٔ مرتبط (اختیاری)
        public LookupId ReminderTypeId { get; private set; }        // lookup: reminder_type
        public string? RefEntityType { get; private set; }          // نوع موجودیت مرجع (مثل VisitSchedule)
        public long? RefEntityId { get; private set; }              // شناسهٔ موجودیت مرجع
        public DateTime DueAt { get; private set; }                 // زمان سررسید یادآور
        public LookupId StatusId { get; private set; }              // lookup: reminder_status
        public DateTime CreatedAt { get; private set; }

        private Reminder() { } // برای EF Core

        private Reminder(
            ReminderId id,
            UserId userId,
            CaseId? caseId,
            LookupId reminderTypeId,
            string? refEntityType,
            long? refEntityId,
            DateTime dueAt,
            LookupId statusId)
            : base(id)
        {
            UserId = userId;
            CaseId = caseId;
            ReminderTypeId = reminderTypeId;
            RefEntityType = refEntityType;
            RefEntityId = refEntityId;
            DueAt = dueAt;
            StatusId = statusId;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Reminder> Create(
            ReminderId id,
            UserId userId,
            LookupId reminderTypeId,
            LookupId statusId,
            DateTime dueAtUtc,
            CaseId? caseId = null,
            string? refEntityType = null,
            long? refEntityId = null)
        {
            if (id is null)
                return Result.Failure<Reminder>(ReminderErrors.NullReference);

            if (userId == UserId.Empty)
                return Result.Failure<Reminder>(ReminderErrors.RecipientNotSpecified);

            if (reminderTypeId == LookupId.Empty)
                return Result.Failure<Reminder>(ReminderErrors.TypeNotSpecified);

            if (statusId == LookupId.Empty)
                return Result.Failure<Reminder>(ReminderErrors.StatusNotSpecified);

            if (dueAtUtc < DateTime.UtcNow)
                return Result.Failure<Reminder>(ReminderErrors.DueAtInPast);

            var refEntityResult = ValidateRefEntity(refEntityType, refEntityId);
            if (refEntityResult.IsFailure)
                return Result.Failure<Reminder>(refEntityResult.Error);

            var reminder = new Reminder(
                id, userId, caseId, reminderTypeId,
                refEntityType?.Trim(), refEntityId, dueAtUtc, statusId);

            reminder.AddDomainEvent(new ReminderCreatedEvent(
                id.Value,
                userId.Value,
                caseId?.Value,
                reminderTypeId.Value,
                statusId.Value,
                dueAtUtc,
                reminder.RefEntityType,
                refEntityId));

            return Result.Success(reminder);
        }

        // تغییر زمان سررسید یادآور — سررسید جدید نمی‌تواند در گذشته باشد
        public Result Reschedule(DateTime newDueAtUtc)
        {
            if (newDueAtUtc < DateTime.UtcNow)
                return Result.Failure(ReminderErrors.DueAtInPast);

            if (newDueAtUtc == DueAt)
                return Result.Success();

            var oldDueAt = DueAt;
            DueAt = newDueAtUtc;

            AddDomainEvent(new ReminderRescheduledEvent(
                Id.Value,
                UserId.Value,
                oldDueAt,
                newDueAtUtc));

            return Result.Success();
        }

        // گذار وضعیت یادآور — اعتبارسنجی ماشین وضعیت با کد lookup در لایه Application
        public Result ChangeStatus(LookupId newStatusId)
        {
            if (newStatusId == LookupId.Empty)
                return Result.Failure(ReminderErrors.StatusNotSpecified);

            if (newStatusId == StatusId)
                return Result.Failure(ReminderErrors.SameStatus);

            var oldStatusId = StatusId;
            StatusId = newStatusId;

            AddDomainEvent(new ReminderStatusChangedEvent(
                Id.Value,
                UserId.Value,
                oldStatusId.Value,
                newStatusId.Value));

            return Result.Success();
        }

        // تنظیم/تعویض ارجاع به موجودیت مبدأ (مثل VisitSchedule) — با null/null قابل پاک‌سازی است
        public Result SetRefEntity(string? refEntityType, long? refEntityId)
        {
            var refEntityResult = ValidateRefEntity(refEntityType, refEntityId);
            if (refEntityResult.IsFailure)
                return refEntityResult;

            var normalizedRefEntityType = refEntityType?.Trim();
            if (normalizedRefEntityType == RefEntityType && refEntityId == RefEntityId)
                return Result.Success();

            var oldRefEntityType = RefEntityType;
            var oldRefEntityId = RefEntityId;
            RefEntityType = normalizedRefEntityType;
            RefEntityId = refEntityId;

            AddDomainEvent(new ReminderRefEntitySetEvent(
                Id.Value,
                UserId.Value,
                oldRefEntityType,
                oldRefEntityId,
                normalizedRefEntityType,
                refEntityId));

            return Result.Success();
        }

        // نوع و شناسهٔ مرجع باید با هم ارسال یا با هم خالی باشند
        private static Result ValidateRefEntity(string? refEntityType, long? refEntityId)
        {
            if (refEntityType is null != refEntityId is null)
                return Result.Failure(ReminderErrors.RefEntityIncomplete);

            var normalized = refEntityType?.Trim();
            if (normalized is not null && normalized.Length > MaxRefEntityTypeLength)
                return Result.Failure(ReminderErrors.RefEntityTypeTooLong(normalized.Length));

            return Result.Success();
        }
    }
}
