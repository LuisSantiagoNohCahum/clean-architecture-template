using Course.Profile.Domain.Dtos;

namespace Course.Profile.Application.Interfaces;

public interface ITokenService
{
    Task<string> Create(CreateTokenDto user);
    Task<bool> Validate(string token);
}