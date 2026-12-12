using Fartak.Application.Contract;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Infrastructure.SqlServer.Auth
{
    public sealed class JwtTokenGenerator : ITokenService
    {
        private readonly JwtOptions _options;

        public JwtTokenGenerator(IOptions<JwtOptions> options) => _options = options.Value;

        public TokenResult GenerateAccessToken(long userId, string? roleName)
        {
            var expires = DateTime.UtcNow.AddMinutes(_options.AccessTokenExpiryMinutes);

            var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Sub, userId.ToString()),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            // claim استاندارد نقش — با همین، [Authorize(Roles = "Admin")] و User.IsInRole کار می‌کنند
            if (!string.IsNullOrWhiteSpace(roleName))
                claims.Add(new Claim(ClaimTypes.Role, roleName));

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expires,
                signingCredentials: credentials);

            return new TokenResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
        public string GenerateRefreshToken() =>
            Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64));

        public DateTime GetRefreshTokenExpiryUtc() =>
            DateTime.UtcNow.AddDays(_options.RefreshTokenExpiryDays);
    }
}
