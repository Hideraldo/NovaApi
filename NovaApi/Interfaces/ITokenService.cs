using NovaApi.Models;

namespace NovaApi.Interfaces;

public interface ITokenService
{
    string CreateToken(AppUser user);
}
