using Course.Profile.Domain.Requests.User;

namespace Course.Profile.Application.Interfaces
{
    public interface IUserService
    {
        Task<Response<string>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    }
}
