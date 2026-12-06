using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Application.Contract
{
    public sealed record TokenResult(string AccessToken, DateTime ExpiresAtUtc);

    public interface ITokenService
    {
        TokenResult GenerateAccessToken(long userId, long? roleId);
        string GenerateRefreshToken();
        DateTime GetRefreshTokenExpiryUtc();
    }
}
