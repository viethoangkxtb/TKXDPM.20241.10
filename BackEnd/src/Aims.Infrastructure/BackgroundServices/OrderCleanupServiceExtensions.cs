using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Infrastructure.BackgroundServices
{
    public static class OrderCleanupServiceExtensions
    {
        public static IServiceCollection AddOrderCleanupService(this IServiceCollection services)
        {
            services.AddHostedService<OrderCleanupService>();
            return services;
        }
    }
}
