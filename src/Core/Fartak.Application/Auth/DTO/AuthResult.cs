using System;
using Fartak.Domain.User;

namespace Fartak.Application.Auth.DTO
{
    public sealed record AuthResult(
        string AccessToken,
        DateTime AccessTokenExpiresAtUtc,
        string RefreshToken,
        long UserId,
        bool HasRole,
        string? Role,       // "Farmer" | "Expert" | "Mentor" | "Admin" — null اگر هنوز نقش نگرفته
        string? FullName)  
    {
        // نقش از enum دامنه — اسم نقش، نه شناسه عددی
        public static string? RoleNameFrom(long? roleId)
        {
            if (roleId is null)
                return null;

            var role = (UserRole)roleId.Value;

            return Enum.IsDefined(role)
                ? role.ToString()
                : null;
        }
    }
}
