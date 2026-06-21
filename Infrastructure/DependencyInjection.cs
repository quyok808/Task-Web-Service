using Application.Authorization;
using Infrastructure.Authorization;
using Infrastructure.Options;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {

            var databaseOptions = configuration
                .GetSection(DatabaseOptions.SectionName)
                .Get<DatabaseOptions>();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(
                    databaseOptions!.DefaultConnection);
            });

            services.AddScoped<
                IUserPermissionService,
                UserPermissionService>();

            return services;
        }
    }
}
