namespace Course.Profile.Domain.Dtos;

public record CreateTokenDto(string Email, int UserId, bool KeepSessionOpen);
