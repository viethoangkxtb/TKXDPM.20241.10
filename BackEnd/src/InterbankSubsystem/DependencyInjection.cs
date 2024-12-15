using InterbankSubsystem.Interfaces;
using InterbankSubsystem.Momo;
using InterbankSubsystem.VNPay;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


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
            services.AddScoped<IPaymentGateway, VnPayGateway>();
            //services.AddScoped<IPaymentGateway, MomoGateway>();
            return services;
        }
    }
}
