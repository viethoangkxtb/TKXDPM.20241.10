using EmailSubsystem.Interfaces;
using EmailSubsystem.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace EmailSubsystem
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddEmailServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<EmailOptions>(options =>
            {
                configuration.GetSection("Email").Bind(options);
            });

            services.AddScoped<IEmailService, SmtpEmailService>();
            return services;
        }
        
    }
}
