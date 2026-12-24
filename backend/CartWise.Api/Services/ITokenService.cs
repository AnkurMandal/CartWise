using CartWise.Api.Entities;

namespace CartWise.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}
