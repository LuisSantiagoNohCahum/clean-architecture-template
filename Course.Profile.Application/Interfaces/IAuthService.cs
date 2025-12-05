using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;

namespace Course.Profile.Application.Interfaces;

public interface IAuthService
{
    Task<Response<AuthTokensResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<bool> RemoveTokensAsync(int userId, CancellationToken cancellationToken);
    Task<Response<AuthTokensResponse>> RenewTokensAsync(RenewTokensRequest request, CancellationToken cancellationToken);
}

