using Aims.Application.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Infrastructure.BackgroundServices
{
    public class OrderCleanupService : BackgroundService
    {
        private readonly ILogger<OrderCleanupService> _logger;
        private readonly IServiceProvider _services;
        private readonly TimeSpan _executionTime;
        private readonly TimeSpan _orderStaleThreshold;

        public OrderCleanupService(
            ILogger<OrderCleanupService> logger,
            IServiceProvider services)
        {
            _logger = logger;
            _services = services;

            // Run every day at 00:00
            _executionTime = new TimeSpan(24);

            // Orders older than 7 days are considered stale
            _orderStaleThreshold = TimeSpan.FromDays(7);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Order cleanup job starting at: {time}", DateTimeOffset.Now);

                    await ProcessStaleOrders();

                    // Calculate time until next execution (midnight)
                    var now = DateTime.Now;
                    var nextRunTime = now.Date.AddDays(1);
                    var delay = nextRunTime - now;

                    _logger.LogInformation("Order cleanup job completed. Next run at: {time}", nextRunTime);

                    await Task.Delay(delay, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing stale orders");

                    // Wait for an hour before retrying in case of error
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }
        }

        private async Task ProcessStaleOrders()
        {
            using var scope = _services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

            var cutoffDate = DateTime.UtcNow.Subtract(_orderStaleThreshold);

            // Find stale orders
            var staleOrders = await dbContext.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Media)
                .Where(o => o.CreatedAt < cutoffDate &&
                           o.Status != "Paid" &&
                           o.Status != "Cancelled")
                .ToListAsync();

            if (!staleOrders.Any())
            {
                _logger.LogInformation("No stale orders found to process");
                return;
            }

            _logger.LogInformation("Found {count} stale orders to process", staleOrders.Count);

            var processedCount = 0;
            foreach (var order in staleOrders)
            {
                try
                {
                    // Cancel the order
                    order.Cancel();

                    // Restore inventory
                    order.RestoreInventory();

                    processedCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing stale order {OrderId}", order.Id);
                }
            }

            await dbContext.SaveChangesAsync(CancellationToken.None);

            _logger.LogInformation("Successfully processed {count} stale orders", processedCount);
        }
    }


}
