using Application.Dtos;

namespace Application.Interfaces.Services;

public interface IJwtTokenService
{
    Task<LoginResponse> GenerateToken(string userId);
}
