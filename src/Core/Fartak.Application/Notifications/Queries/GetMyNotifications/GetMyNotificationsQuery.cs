using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;

namespace Fartak.Application.Notifications.Queries.GetMyNotifications
{
    // اعلان‌های کاربر جاری (ادمین/کارشناس/کشاورز) — مثل «درخواست تخصیص یافت»، «نیاز به تخصیص دستی»
    public sealed record NotificationItemDto(
        long Id,
        long TypeLookupId,
        string? TypeCode,
        string? TypeTitle,
        string Title,
        string? Body,
        string? RelatedEntityType,
        long? RelatedEntityId,
        bool IsRead,
        DateTime? ReadAtUtc,
        DateTime CreatedAtUtc);

    public sealed record MyNotificationsResult(
        int TotalCount,
        int PageNumber,
        int PageSize,
        IReadOnlyList<NotificationItemDto> Items);

    public sealed record GetMyNotificationsQuery(
        long RecipientUserId,
        int PageNumber = 1,
        int PageSize = 20) : IQuery<Result<MyNotificationsResult>>;
}
