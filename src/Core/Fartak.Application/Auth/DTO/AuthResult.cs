using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Application.Auth.DTO
{
    public sealed record AuthResult(
       string AccessToken,
       DateTime AccessTokenExpiresAtUtc,
       string RefreshToken,
       long UserId,
       bool HasRole);
}
