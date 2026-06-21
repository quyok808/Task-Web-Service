using API.Authorization.Extensions;
using API.Configurations;
using Infrastructure;
using Shared.Authentication;

namespace API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers();

            services.AddScalarDocumentation();

            services.AddJsonConfiguration();

            services.AddCorsConfiguration();

            services.AddJwtAuthentication(configuration);

            services.AddPermissionAuthorization();

            services.AddInfrastructure(configuration);

            return services;
        }
    }
}
