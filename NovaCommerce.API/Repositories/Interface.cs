using Microsoft.AspNetCore.Identity;

namespace NovaCommerce.API.Repositories
{
    public interface ITokenRepository
    {
        string CreateJWTToken(IdentityUser user, List<string> roles);
    }
}
