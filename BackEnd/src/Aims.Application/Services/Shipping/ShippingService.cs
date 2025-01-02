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
        private const decimal HANOI_HCMC_BASE_FEE = 22000;
        private const decimal OTHER_PROVINCE_BASE_FEE = 30000;
        private const decimal ADDITIONAL_WEIGHT_FEE = 2500; // per 0.5kg
        private const decimal RUSH_DELIVERY_FEE = 10000; // per item
        private const decimal MAX_FREE_SHIPPING = 25000;
        private const decimal FREE_SHIPPING_THRESHOLD = 100000;
        private const decimal HANOI_HCMC_WEIGHT_LIMIT = 3.0m; // kg
        private const decimal OTHER_PROVINCE_WEIGHT_LIMIT = 0.5m; // kg
        private const decimal VAT_RATE = 0.1m;
        public ShippingService(
            IApplicationDbContext context,
            ILogger<ShippingService> logger)
        {
            _context = context;
            _logger = logger;
          
        }

        public async Task<ShippingCalculationResponse> CalculateShippingFee(ShippingCalculationRequest request)
        {
            try
            {
                var mediaIds = request.Items.Select(i => i.MediaId).ToList();
                var mediaItems = await _context.Medias
                    .Where(m => mediaIds.Contains(m.Id))
                    .ToListAsync();

                var maxTotalWeight = GetHeaviestItemTotalWeight(mediaItems, request.Items);
                var canRushShip = CanRushShip(mediaItems, request.Province);

                // Calculate product subtotal
                decimal subtotal = 0;
                foreach (var item in request.Items)
                {
                    var media = mediaItems.First(m => m.Id == item.MediaId);
                    subtotal += media.Price * item.Quantity;
                }

                // Calculate VAT (only on products)
                var vat = subtotal * VAT_RATE;

                //var totalOrderValue = CalculateTotalOrderValue(request.Items, mediaItems);

                // Calculate regular shipping fee
                var shippingFee = CalculateBaseShippingFee(request.Province, maxTotalWeight);

                // Apply free shipping if eligible (not for rush delivery)
                if (!request.IsRushShipping && IsEligibleForFreeShipping(subtotal))
                {
                    shippingFee = Math.Max(0, shippingFee - MAX_FREE_SHIPPING);
                }

                // Add rush delivery fee if applicable
                if (request.IsRushShipping && canRushShip)
                {
                    // Only add rush fee for items that can be rush shipped
                    var rushItemCount = request.Items.Count(item =>
                        mediaItems.First(m => m.Id == item.MediaId).IsCanRushShip);
                    shippingFee += CalculateRushDeliveryFee(rushItemCount);
                }

                // Total = Subtotal + VAT + ShippingFee
                var total = subtotal + vat + shippingFee;

                return new ShippingCalculationResponse(
                    ShippingFee: shippingFee,
                    TotalWeight: maxTotalWeight,
                    CanRushShip: canRushShip,
                    SubTotal: subtotal,
                    VAT: vat,
                    Total: total
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating shipping fee");
                throw;
            }
        }

        //public Task<Dictionary<string, decimal>> GetProvinceFees()
        //{
        //    return Task.FromResult(_provinceFees);
        //}

        private bool CanRushShip(List<Domain.Entities.Media> mediaItems, string province)
        {
            // Only available in Hanoi and all items must support rush shipping
            return IsHanoiInnerCity(province) && mediaItems.Any(m => m.IsCanRushShip);
        }


        private decimal GetHeaviestItemTotalWeight(List<Domain.Entities.Media> mediaItems, List<OrderItemDto> orderItems)
        {
            var itemTotalWeights = orderItems.Select(item =>
            {
                var media = mediaItems.First(m => m.Id == item.MediaId);
                return media.Weight * item.Quantity;
            });

            return itemTotalWeights.Max();
        }

        private decimal CalculateBaseShippingFee(string province, decimal totalWeight)
        {
            bool isHanoiOrHCM = IsHanoiOrHCMInnerCity(province);
            decimal baseFee;
            decimal baseWeightLimit;
            decimal extraWeight;

            if (isHanoiOrHCM)
            {
                baseFee = HANOI_HCMC_BASE_FEE;
                baseWeightLimit = HANOI_HCMC_WEIGHT_LIMIT;
            }
            else
            {
                baseFee = OTHER_PROVINCE_BASE_FEE;
                baseWeightLimit = OTHER_PROVINCE_WEIGHT_LIMIT;
            }

            if (totalWeight <= baseWeightLimit)
                return baseFee;

            extraWeight = totalWeight - baseWeightLimit;
            var additionalWeightUnits = Math.Ceiling(extraWeight / 0.5m);
            return baseFee + (additionalWeightUnits * ADDITIONAL_WEIGHT_FEE);
        }

        private decimal CalculateRushDeliveryFee(int numberOfItems)
        {
            return numberOfItems * RUSH_DELIVERY_FEE;
        }

        private bool IsEligibleForFreeShipping(decimal orderValue)
        {
            return orderValue >= FREE_SHIPPING_THRESHOLD;
        }


        private bool IsHanoiOrHCMInnerCity(string province)
        {
            return province.Equals("Hà Nội", StringComparison.OrdinalIgnoreCase) ||
                   province.Equals("Hồ Chí Minh", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsHanoiInnerCity(string province)
        {
            return province.Equals("Hà Nội", StringComparison.OrdinalIgnoreCase);
        }
    }
}
