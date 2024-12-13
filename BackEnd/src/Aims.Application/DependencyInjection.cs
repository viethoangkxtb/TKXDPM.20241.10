using Aims.Application.Services.Auth;
using Aims.Application.Services.Cart;
using Aims.Application.Services.Media;
using Aims.Application.Services.Payments;
using Aims.Application.Settings;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.Reflection;


namespace Aims.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices
       (this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSerilog((context, config) => {
                config
                    .WriteTo.Console()
                    .WriteTo.File("logs/aims.log", rollingInterval: RollingInterval.Day);
            });
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            services.AddFluentValidationAutoValidation();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IMediaService, MediaService>();
            services.AddScoped<ICartService, CartService>();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }

    }
}
