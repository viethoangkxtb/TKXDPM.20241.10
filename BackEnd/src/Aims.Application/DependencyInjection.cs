using Aims.Application.Services.Admin;
using Aims.Application.Services.Auth;
using Aims.Application.Services.Cart;
using Aims.Application.Services.Invoice;
using Aims.Application.Services.Media;
using Aims.Application.Services.Order;
using Aims.Application.Services.Payments;
using Aims.Application.Services.Shipping;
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
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetSection("RedisSettings:ConnectionString").Value;
                options.InstanceName = configuration.GetSection("RedisSettings:InstanceName").Value;
            });
            services.AddHttpClient();
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            services.AddFluentValidationAutoValidation();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IMediaService, MediaService>();
            services.Decorate<IMediaService, CachedMediaService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IShippingService, ShippingService>();
            services.AddScoped<IInvoiceGenerator, PdfInvoiceGenerator>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }

    }
}
