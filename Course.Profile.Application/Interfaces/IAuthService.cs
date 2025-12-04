using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Profile.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Response<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    }
}
