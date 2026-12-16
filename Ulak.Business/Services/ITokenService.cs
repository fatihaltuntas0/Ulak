using Ulak.Entity.Entities;

namespace Ulak.Business.Services
{
    public interface ITokenService
    {
        TokenResult CreateToken(AppUser user, IEnumerable<string> roles);
    }

    public sealed record TokenResult(string AccessToken, DateTime ExpiresAt);
}
