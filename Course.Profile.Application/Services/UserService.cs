using Course.Profile.Application.Helpers;
using Course.Profile.Domain.Requests.User;

namespace Course.Profile.Application.Services
{
    public class UserService(IUserRepository userRepository): IUserService
    {
        public async Task<Response<string>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            // Remark. Dont check if is active because need know if anyway exist.
            if (await userRepository.AnyAsync(u => u.Email.Equals(request.Email), cancellationToken))
                throw new ApiException($"Ya existe un usuario registrado con el correo {request.Email}");

            string passwordHash = PasswordHasher.HashPassword(request.Password);

            User user = new()
            {
                Name = request.UserName,
                Email = request.Email,
                Password = passwordHash,
                EnableTwoFactorAuth = request.Enable2FA,
                IsActive = true,
            };

            await userRepository.InsertAsync(user, cancellationToken);

            return new () 
            { 
                Data = $"Se registro un nuevo usuario con el id {user?.Id}" 
            };
        }
    }
}
