namespace Course.Profile.Domain.Dtos;

public record SaveRefreshTokenDto(string RefreshToken, int UserId, bool KeepSessionAlive);

