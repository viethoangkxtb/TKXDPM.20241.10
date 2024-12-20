using Aims.Application.Data;
using Aims.Application.DTO.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Shipping
{
    public class ShippingService : IShippingService
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<ShippingService> _logger;
        private readonly Dictionary<string, decimal> _provinceFees;

        public ShippingService(
            IApplicationDbContext context,
            ILogger<ShippingService> logger)
        {
            _context = context;
            _logger = logger;
            // Initialize with sample shipping fees per province
            _provinceFees = new Dictionary<string, decimal>
            {
                {"Hà Nội", 15000},
                {"Hồ Chí Minh", 15000},
                {"Đà Nẵng", 20000},
                // Add more provinces as needed
            };
        }

        public async Task<ShippingCalculationResponse> CalculateShippingFee(ShippingCalculationRequest request)
        {
            try
            {
                var mediaIds = request.Items.Select(i => i.MediaId).ToList();
                var mediaItems = await _context.Medias
                    .Where(m => mediaIds.Contains(m.Id))
                    .ToListAsync();

                var totalWeight = CalculateTotalWeight(mediaItems, request.Items);
                var canRushShip = mediaItems.Any(m => m.IsCanRushShip);
                var baseFee = GetBaseFee(request.Province);
                var weightFee = CalculateWeightFee(totalWeight);
                var rushFee = request.IsRushShipping && canRushShip ? CalculateRushFee(baseFee) : 0;

                var totalFee = baseFee + weightFee + rushFee;

                return new ShippingCalculationResponse(
                    ShippingFee: totalFee,
                    TotalWeight: totalWeight,
                    CanRushShip: canRushShip
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating shipping fee");
                throw;
            }
        }

        public Task<Dictionary<string, decimal>> GetProvinceFees()
        {
            return Task.FromResult(_provinceFees);
        }

        private decimal GetBaseFee(string province)
        {
            return _provinceFees.GetValueOrDefault(province, 25000); // Default fee for other provinces
        }

        private decimal CalculateWeightFee(decimal totalWeight)
        {
            // Example: 5000 VND per kg after first kg
            var extraWeight = Math.Max(0, totalWeight - 1);
            return Math.Round(extraWeight * 5000);
        }

        private decimal CalculateRushFee(decimal baseFee)
        {
            // Rush fee is 50% of base fee
            return baseFee * 0.5m;
        }

        private decimal CalculateTotalWeight(List<Aims.Domain.Entities.Media> mediaItems, List<OrderItemDto> orderItems)
        {
            return orderItems.Sum(item =>
            {
                var media = mediaItems.First(m => m.Id == item.MediaId);
                return media.Weight * item.Quantity;
            });
        }
    }
}
