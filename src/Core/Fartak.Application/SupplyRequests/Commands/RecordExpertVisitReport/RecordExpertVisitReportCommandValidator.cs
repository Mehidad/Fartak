using FluentValidation;

namespace Fartak.Application.SupplyRequests.Commands.RecordExpertVisitReport
{
    // اعتبارسنجی‌های ایستای بدنهٔ ثبت گزارش بازدید — قواعد ماهوی (گذشته‌نبودن زمان، یکتایی کلید
    // چک‌لیست، اعتبار عکس‌ها) در Handler انجام می‌شود تا پاسخ 400 با کد خطای دامنه برگردد.
    public sealed class RecordExpertVisitReportCommandValidator : AbstractValidator<RecordExpertVisitReportCommand>
    {
        public RecordExpertVisitReportCommandValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.ExpertUserId).GreaterThan(0);
            RuleFor(x => x.ScheduledAtUtc).NotEmpty().WithMessage("زمان بازدید بعدی ارسال نشده است.");
            RuleFor(x => x.VisitKind).NotEmpty().MaximumLength(20);

            RuleFor(x => x.GrowthStageCode).MaximumLength(50);
            RuleFor(x => x.GrowthStageTitle).MaximumLength(120);
            RuleFor(x => x.StatusNotes).MaximumLength(1000);
            RuleFor(x => x.ReviewNotes).MaximumLength(2000);
            RuleFor(x => x.ChecklistNotes).MaximumLength(2000);

            RuleFor(x => x.VisitNeedKeys)
                .Must(keys => keys is null || keys.Count <= 10)
                    .WithMessage("حداکثر ۱۰ کلید «هدف بازدید» قابل ارسال است.")
                .ForEach(k => k.MaximumLength(50));

            RuleFor(x => x.ChecklistItems)
                .Must(items => items is null || items.Count <= 20)
                    .WithMessage("حداکثر ۲۰ آیتم چک‌لیست برای هر بازدید قابل ثبت است.")
                .ForEach(item =>
                {
                    item.ChildRules(child =>
                    {
                        child.RuleFor(i => i.Key).NotEmpty().MaximumLength(50);
                        child.RuleFor(i => i.ConditionCode)
                            .MaximumLength(20)
                            .Must(c => c is null || c is "good" or "medium" or "bad")
                            .WithMessage("وضعیت آیتم چک‌لیست باید یکی از کدهای good، medium، bad یا تهی باشد.");
                    });
                });

            RuleFor(x => x.Photos)
                .Must(photos => photos is null || photos.Count <= 5)
                    .WithMessage("حداکثر ۵ عکس برای هر بازدید قابل ثبت است.");
        }
    }
}
