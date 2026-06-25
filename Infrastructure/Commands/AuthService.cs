using Application.Auth.Dtos.Login;
using Application.Auth.Services;
using Domain.Auth;
using Shared.Results;
using static Shared.Constants.AppConstants;

namespace Infrastructure.Commands
{
    internal class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<ApiResponse<LoginResponse>> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken)
        {
            var user = await _authRepository
                .GetUserByUsernameAsync(request.Username, cancellationToken);

            if (user == null)
            {
                var error = new Error
                {
                    ErrorCode = "USER_NOT_FOUND",
                    ErrorMessage = "User not found"
                };

                var errors = new List<Error> { error };

                return new ApiResponse<LoginResponse>(
                    StatusCode.NotFound,
                    errors
                );
            }

            // Verify password
            // Generate JWT

            return new ApiResponse<LoginResponse>(
                new LoginResponse
                {
                    AccessToken = "jwt"
                });
        }
    }
}
