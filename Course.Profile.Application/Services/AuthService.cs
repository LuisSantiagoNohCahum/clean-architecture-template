using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;
using System.Net;
using Course.Profile.Application.Helpers;

namespace Course.Profile.Application.Services
{
    public class AuthService(ITokenService tokenService, IUserRepository userRepository) 
        : IAuthService
    {
        public async Task<Response<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetAsync(u => u.Email.Equals(request.Email) && u.IsActive, cancellationToken)
                ?? throw new ApiException("Usuario no encontrado.", HttpStatusCode.NotFound);

            if (!PasswordHasher.VerifyPassword(request.Password, user.Password))
                throw new ApiException("La contraseña es incorrecta.", HttpStatusCode.Unauthorized);

            var token = await tokenService.Create(new (request.Email, user.Id, request.KeepSessionAlive));

            return Response.Success<LoginResponse>(new ()
            {
                Token = token,
                RefreshToken = string.Empty
            });
        }
    }
}
