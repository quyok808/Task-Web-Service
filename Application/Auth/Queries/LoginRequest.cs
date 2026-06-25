using Application.Auth.Dtos.Login;
using MediatR;
using Shared.Results;

namespace Application.Auth.Queries
{
    public class LoginRequest : IRequest<ApiResponse<LoginResponse>>
    {
        public required string Username { get; set; }
        public required string Password { get; set; }

        public class QueryHandler : IRequestHandler<LoginRequest, ApiResponse<LoginResponse>>
        {
            public async Task<ApiResponse<LoginResponse>> Handle(LoginRequest request, CancellationToken cancellationToken)
            {
                // Implement your login logic here
                // For example, validate the user credentials and generate a JWT token
                // If successful, return the access token
                var response = new LoginResponse
                {
                    AccessToken = "your_generated_jwt_token"
                };
                return new ApiResponse<LoginResponse>(response);
            }
        }
    }
}
