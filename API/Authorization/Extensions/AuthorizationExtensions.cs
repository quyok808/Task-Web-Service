using API.Authorization.Handlers;
using API.Authorization.Provider;
using Microsoft.AspNetCore.Authorization;

namespace API.Authorization.Extensions
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddPermissionAuthorization(
            this IServiceCollection services)
        {
            services.AddAuthorization();

            services.AddSingleton<
                IAuthorizationPolicyProvider,
                PermissionPolicyProvider>();

            services.AddScoped<
                IAuthorizationHandler,
                PermissionHandler>();

            return services;
        }
    }
}
