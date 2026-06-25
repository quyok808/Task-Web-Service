using Application.Auth.Dtos.Login;
using Shared.Results;

namespace Application.Auth.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    }
}
