using InterbankSubsystem.Interfaces;
using InterbankSubsystem.Momo;
using InterbankSubsystem.Paypal;
using InterbankSubsystem.VNPay;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;


namespace InterbankSubsystem
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInterbankServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<VnPayConfig>(options =>
                configuration.GetSection("VnPay").Bind(options));
            services.Configure<MomoConfig>(options =>
                configuration.GetSection("Momo").Bind(options));
            services.Configure<PayPalConfig>(options =>
                configuration.GetSection("PayPal").Bind(options));
            services.AddScoped<VnPayGateway>();
            services.AddScoped<MomoGateway>();
            services.AddScoped<PayPalGateway>();
            services.AddScoped<IPaymentGateway>(serviceProvider =>
            {
                var paymentProvider = configuration.GetValue<string>("DefaultPaymentProvider") ?? "vnpay";
                return paymentProvider.ToLower() switch
                {
                    "momo" => serviceProvider.GetRequiredService<MomoGateway>(),
                    "paypal" => serviceProvider.GetRequiredService<PayPalGateway>(),
                    _ => serviceProvider.GetRequiredService<VnPayGateway>()
                };
            });
            services.AddHttpClient<MomoGateway>();
            services.AddHttpClient<PayPalGateway>();
            //services.AddScoped<IPaymentGateway, MomoGateway>();
            return services;
        }
    }
}
