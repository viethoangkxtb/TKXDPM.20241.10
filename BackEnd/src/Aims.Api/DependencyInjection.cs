using Aims.Application.Services.Payments;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;

namespace Aims.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
 
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                // Cấu hình Security Definition cho Bearer Token
                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Nhập 'Bearer' [space] và sau đó là token của bạn (ví dụ: Bearer abc123xyz)"
                });

                // Cấu hình yêu cầu gắn Bearer Token
                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            return services;
        }
        public static WebApplication UseApiServices(this WebApplication app)
        {

            app.UseExceptionHandler(options => { });
            return app;
        }
    }
}
