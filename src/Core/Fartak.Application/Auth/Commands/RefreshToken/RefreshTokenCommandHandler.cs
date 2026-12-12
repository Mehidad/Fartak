using Fartak.Application.Auth.DTO;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.User;
using Fartak.Domain.User.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Application.Auth.Commands.RefreshToken
{
    public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResult>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public RefreshTokenCommandHandler(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<Result<AuthResult>> Handle(RefreshTokenCommand request, CancellationToken ct)
        {
            var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken, ct);
            if (user is null || user.RefreshToken is null || !user.RefreshToken.IsValid())
                return Result.Failure<AuthResult>(UserErrors.RefreshTokenInvalidError(user?.Id.Value ?? 0));

            // فقط AccessToken تازه صادر می‌شود؛ RefreshToken سر جایش می‌ماند
            var roleName = AuthResult.RoleNameFrom(user.RoleId);
            var accessToken = _tokenService.GenerateAccessToken(user.Id.Value, roleName);

            return Result.Success(new AuthResult(
                accessToken.AccessToken,
                accessToken.ExpiresAtUtc,
                request.RefreshToken,
                user.Id.Value,
                user.HasRole,
                 AuthResult.RoleNameFrom(user.RoleId),
              user.FullName));
        }
    }
}
