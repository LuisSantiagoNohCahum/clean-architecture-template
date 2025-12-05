using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;

namespace Course.Profile.Application.Services
{
    public sealed class AuthService(ITokenService tokenService, 
                             IUserRepository userRepository, 
                             IRefreshTokenRepository refreshTokenRepository) 
        : IAuthService
    {
        public async Task<Response<AuthTokensResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await GetUserOrThrowAsync(request.Email, cancellationToken);

            if (!PasswordHasher.VerifyPassword(request.Password, user.Password))
                throw new ApiException("La contraseña es incorrecta.", HttpStatusCode.Unauthorized);

            var accessToken = tokenService.Generate(new (request.Email, user.Id));
            var refreshToken = tokenService.GenerateRefreshToken();

            var tokenEntity = await refreshTokenRepository.GetAsync(rt => rt.UserId == user.Id, cancellationToken);
            await SaveRefreshTokenAsync(new (refreshToken, user.Id, request.KeepSessionAlive), tokenEntity, cancellationToken);

            return Response.Success<AuthTokensResponse>(new ()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }

        public async Task<Response<AuthTokensResponse>> RenewTokensAsync(RenewTokensRequest request, CancellationToken cancellationToken)
        {
            var tokenEntity = await refreshTokenRepository.GetAsync(rt => rt.Token.Equals(request.RefreshToken), cancellationToken);
            
            if (tokenEntity is null || tokenEntity.ExpiresOn < DateTime.UtcNow)
                throw new ApiException("El token proporcionado ha expirado");

            var userId = tokenEntity.User?.Id ?? 0;
            var accessToken = tokenService.Generate(new(tokenEntity.User?.Email, userId));
            var refreshToken = tokenService.GenerateRefreshToken();

            bool keepSessionAlive = (tokenEntity.ExpiresOn - DateTime.UtcNow).TotalMinutes > 60;
            await SaveRefreshTokenAsync(new(refreshToken, userId, keepSessionAlive), tokenEntity, cancellationToken);
            
            return Response.Success<AuthTokensResponse>(new () 
            { 
                AccessToken = accessToken, 
                RefreshToken = refreshToken 
            });
        }

        public async Task<bool> RemoveTokensAsync(int userId, CancellationToken cancellationToken)
        {
            // TODO. Validate that user id is equals to autheticated user id to allow execute this action.
            await refreshTokenRepository.BulkDeleteAsync(rt => rt.UserId == userId, cancellationToken);
            return true;
        }

        private async Task SaveRefreshTokenAsync(SaveRefreshTokenDto refreshTokenDto, RefreshToken entity, CancellationToken cancellationToken)
        {
            bool isNew = entity is null;
            RefreshToken refreshToken = entity ?? new();

            refreshToken.UserId = refreshTokenDto.UserId;
            refreshToken.Token = refreshTokenDto.RefreshToken;
            refreshToken.ExpiresOn = refreshTokenDto.KeepSessionAlive
                ? DateTime.UtcNow.AddDays(7)
                : DateTime.UtcNow.AddHours(1);

            var _ = isNew 
                ? await refreshTokenRepository.InsertAsync(refreshToken, cancellationToken)
                : await refreshTokenRepository.UpdateAsync(refreshToken, cancellationToken);
        }

        private async Task<User> GetUserOrThrowAsync(string email, CancellationToken cancellationToken)
        {
            return await userRepository.GetAsync(u => u.Email.Equals(email) && u.IsActive, cancellationToken)
                ?? throw new ApiException("Usuario no encontrado.", HttpStatusCode.NotFound);
        }

    }
}
