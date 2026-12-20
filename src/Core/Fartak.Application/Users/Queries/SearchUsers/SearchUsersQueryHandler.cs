using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fartak.Application.Auth.DTO;
using Fartak.Application.Contract;
using Fartak.Domain.ExpertProfile;
using Fartak.Domain.Framework;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Application.Users.Queries.SearchUsers
{
    public sealed class SearchUsersQueryHandler
        : IRequestHandler<SearchUsersQuery, Result<AdminUserListResult>>
    {
        private readonly IApplicationDbContext _context;

        public SearchUsersQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Result<AdminUserListResult>> Handle(
            SearchUsersQuery request, CancellationToken ct)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            // جدول users فعلاً کوچک است — یک‌جا خوانده و در حافظه فیلتر می‌شود (هم‌الگو با سایر کوئری‌ها)
            var users = await _context.Set<Fartak.Domain.User.User>().AsNoTracking().ToListAsync(ct);

            // فیلتر جستجو: بخشی از نام یا موبایل
            var search = request.Search?.Trim();
            if (!string.IsNullOrWhiteSpace(search))
                users = users
                    .Where(u =>
                        (u.FullName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        $"{u.PhoneNumber.Value}".Contains(search))
                    .ToList();

            // فیلتر اختیاری نقش (مثلاً فقط کاربران بدون نقش برای تخصیص نقش جدید)
            if (request.RoleId.HasValue)
                users = users.Where(u => u.RoleId == request.RoleId.Value).ToList();

            users = users.OrderByDescending(u => u.CreatedAt).ToList();

            var total = users.Count;
            var page = users.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            // کاربرانی که پروفایل کارشناس دارند — برای نشان‌دادن وضعیت در پنل ادمین
            var expertProfileUserIds = (await _context.Set<ExpertProfile>().AsNoTracking()
                .Select(p => p.Id.Value)
                .ToListAsync(ct)).ToHashSet();

            var items = page.Select(u => new AdminUserListItemDto(
                u.Id.Value,
                u.FullName,
                $"{u.PhoneNumber.Value}",
                u.RoleId,
                AuthResult.RoleNameFrom(u.RoleId),
                expertProfileUserIds.Contains(u.Id.Value),
                u.CreatedAt)).ToList();

            return Result.Success(new AdminUserListResult(total, pageNumber, pageSize, items));
        }
    }
}
