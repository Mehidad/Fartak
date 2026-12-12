using Fartak.Application.Auth.DTO;
using Fartak.Application.Contract;
using Fartak.Domain.Common;
using Fartak.Domain.Framework;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Application.Auth.Commands.Login
{
    public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResult>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;

        public LoginCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
        }

        public async Task<Result<AuthResult>> Handle(LoginCommand request, CancellationToken ct)
        {
            var phoneResult = Phone.Create(request.Phone);
            if (phoneResult.IsFailure)
                return Result.Failure<AuthResult>(phoneResult.Error);

            var user = await _userRepository.GetByPhoneAsync(phoneResult.Value, ct);
            if (user is null)
                return Result.Failure<AuthResult>(UserErrors.NotFoundByPhone(phoneResult.Value.Value));

            // اعتبارسنجی کد (درست بودن + منقضی نشدن) در خود aggregate — handler فقط هماهنگ می‌کند
            var verifyResult = user.VerifyOtp(request.Code);
            if (verifyResult.IsFailure)
                return Result.Failure<AuthResult>(verifyResult.Error);

            // صدور توکن دسترسی
            var roleName = AuthResult.RoleNameFrom(user.RoleId);
            var accessToken = _tokenService.GenerateAccessToken(user.Id.Value, roleName);
          
            // صدور و ذخیره توکن بازیابی (قابل ابطال، چون سمت سرور ذخیره می‌شود)
            var refreshToken = _tokenService.GenerateRefreshToken();
            user.SetRefreshToken(new Fartak.Domain.User.RefreshToken(
                refreshToken,
                _tokenService.GetRefreshTokenExpiryUtc(),
                isRevoked: false));

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(new AuthResult(
                accessToken.AccessToken,
                accessToken.ExpiresAtUtc,
                refreshToken,
                user.Id.Value,
                user.HasRole,
                 AuthResult.RoleNameFrom(user.RoleId),   // ← جدید
                 user.FullName));  
        }
    }
}
