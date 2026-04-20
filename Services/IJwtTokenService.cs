using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Services;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateAccessToken(AppUser user);
}
