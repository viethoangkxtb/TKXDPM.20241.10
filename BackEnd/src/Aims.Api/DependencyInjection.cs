using Aims.Application.Services.Payments;

namespace Aims.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
 
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            return services;
        }
        public static WebApplication UseApiServices(this WebApplication app)
        {

            app.UseExceptionHandler(options => { });
            return app;
        }
    }
}
