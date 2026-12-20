using System;
using Fartak.Application.Framework.Queries;
using Fartak.Domain.Framework;

namespace Fartak.Application.Users.Queries.SearchUsers
{
    // جستجوی کاربران برای پنل ادمین — گام اول «تعریف کارشناس»:
    // ادمین کاربرِ ثبت‌نام‌شده (ثبت‌نام با OTP) را با نام یا موبایل پیدا می‌کند،
    // سپس با PUT /api/users/{id}/role نقش Expert (roleId=2) را می‌دهد و
    // با PUT /api/admin/experts/{userId} پروفایل (تخصص‌ها، مکان، ظرفیت، فعال) را ثبت می‌کند.
    public sealed record AdminUserListItemDto(
        long UserId,
        string? FullName,
        string Mobile,
        long? RoleId,
        string? RoleName,
        bool HasExpertProfile,
        DateTime CreatedAtUtc);

    public sealed record AdminUserListResult(
        int TotalCount,
        int PageNumber,
        int PageSize,
        IReadOnlyList<AdminUserListItemDto> Items);

    public sealed record SearchUsersQuery(
        string? Search = null,
        long? RoleId = null,
        int PageNumber = 1,
        int PageSize = 20) : IQuery<Result<AdminUserListResult>>;
}
