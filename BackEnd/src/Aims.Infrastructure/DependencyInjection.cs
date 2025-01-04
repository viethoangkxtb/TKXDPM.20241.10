using Aims.Application.Data;
using Aims.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Aims.Application.Jwt;
using Aims.Infrastructure.BackgroundServices;


namespace Aims.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices
            (this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Database");
            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();
            services.AddTransient<IEncryptor, Encryptor>();
            //services.AddJwt(configuration);
            services.AddJwtAuthentication(configuration);
            services.AddOrderCleanupService();

            services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                //options.AddInterceptors(sp.GetRequiredService<CommandInterceptor>());
                options.UseSqlServer(connectionString);
            });

            return services;
        }
    }
}
