using ShopEase.Core.Entities;

namespace ShopEase.Core.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user, IList<string> roles);
    }
}
