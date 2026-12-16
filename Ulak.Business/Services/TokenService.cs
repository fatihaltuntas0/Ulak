using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Ulak.Business.Options;
using Ulak.Entity.Entities;

namespace Ulak.Business.Services
{
    public class TokenService(IOptions<JwtOptions> options) : ITokenService
    {

        private readonly JwtOptions _jwt = options.Value;

        public TokenResult CreateToken(AppUser user, IEnumerable<string> roles)
        {
            var now = DateTime.UtcNow;
            var expiresAt = now.AddMinutes(_jwt.ExpiryMinutes);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _jwt.Issuer,
                Audience = _jwt.Audience,
                IssuedAt = now,
                NotBefore = now,
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return new TokenResult(token, expiresAt);
        }
    }
}
