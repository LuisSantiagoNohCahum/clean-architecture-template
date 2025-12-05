using Course.Profile.Domain.Dtos;

namespace Course.Profile.Application.Interfaces;

public interface ITokenService
{
    string Generate(GenerateTokenDto user);
    string GenerateRefreshToken();
}