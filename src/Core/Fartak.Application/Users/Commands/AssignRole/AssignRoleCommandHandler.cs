using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.Role;
using Fartak.Domain.Role.Repository;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;

namespace Fartak.Application.Users.Commands.AssignRole
{
    public sealed class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AssignRoleCommandHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(AssignRoleCommand request, CancellationToken ct)
        {
            // ۱. نقش باید واقعاً در جدول Roles باشد (نقش حذف‌شده هم به خاطر QueryFilter پیدا نمی‌شود)
            var role = await _roleRepository.GetByIdAsync(RoleId.From(request.RoleId), ct);
            if (role is null)
                return Result.Failure(RoleErrors.NotFound(request.RoleId));

            // ۲. کاربر
            var user = await _userRepository.GetByIdAsync(UserId.From(request.UserId), ct);
            if (user is null)
                return Result.Failure(UserErrors.NotFound(request.UserId));

            // ۳. منطق دامنه: چک تکراری‌بودن و اعتبار داخل خود aggregate است
            var assignResult = user.AssignRole(request.RoleId);
            if (assignResult.IsFailure)
                return Result.Failure(assignResult.Error);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
