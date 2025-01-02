using Aims.Domain.Common;
using Aims.Domain.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class Order : EntityBase
    {
        private readonly Dictionary<string, string> _deliveryInfo;
        private readonly List<OrderMedia> _orderItems;
        public Guid? UserId { get; private set; }
        public string? SessionId { get; private set; }
        public User? User { get; private set; }
        public IReadOnlyDictionary<string, string> DeliveryInfo => _deliveryInfo;
        public IReadOnlyCollection<OrderMedia> OrderItems => _orderItems.AsReadOnly();
        public decimal ShippingFee { get; private set; }
        public string Status { get; private set; }
        public Invoice? Invoice { get; private set; }
        public bool IsRushShipping { get; private set; }
        private Order()
        {
            _deliveryInfo = new Dictionary<string, string>();
            _orderItems = new List<OrderMedia>();
            Status = string.Empty;
        }

        public Order(Dictionary<string, string> deliveryInfo, decimal shippingFee, User? user = null, string? sessionId = null) : this()
        {
            if (!IsValidDeliveryInfo(deliveryInfo))
                throw new DomainException("Invalid delivery information");

            _deliveryInfo = deliveryInfo;
            ShippingFee = shippingFee;
            Status = "Created";

            if (user != null)
            {
                UserId = user.Id;
                User = user;
            }
            else if (!string.IsNullOrEmpty(sessionId))
            {
                SessionId = sessionId;
            }
            else
            {
                throw new DomainException("Either User or SessionId must be provided");
            }

            IsRushShipping = deliveryInfo.ContainsKey("isRushShipping") &&
                            bool.TryParse(deliveryInfo["isRushShipping"], out bool isRush) &&
                            isRush;
        }



        public void AddOrderItem(Media media, int quantity)
        {
            var orderItem = new OrderMedia(this, media, quantity, media.Price);
            _orderItems.Add(orderItem);
            UpdatedAt = DateTime.UtcNow;
        }

        public bool CanBeCancelled()
        {
            // Orders can only be cancelled if they are in Created status
            return Status == "Created";
        }
        public void Cancel()
        {
            if (!CanBeCancelled())
                throw new DomainException("Order cannot be cancelled");

            Status = "Cancelled";
            UpdatedAt = DateTime.UtcNow;
        }

        public void RestoreInventory()
        {
            foreach (var item in OrderItems)
            {
                item.Media.SetInventoryQuantity(item.Media.InventoryQuantity + item.Quantity);
            }
        }
        public void CreateInvoice(decimal total = 10000)
        {
            if (Invoice != null)
                throw new DomainException("Invoice already exists");


            decimal totalAmount = 0;
            if (total>1)
            {
                totalAmount = total;
            }
            else
            {
                totalAmount = _orderItems.Sum(item => item.Price * item.Quantity)*1.1m + ShippingFee ;
            }
            Invoice = new Invoice(this, totalAmount);
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateStatus(string status)
        {
            Status = status;
            UpdatedAt = DateTime.UtcNow;
        }

        private bool IsValidDeliveryInfo(Dictionary<string, string> deliveryInfo)
        {
            if (deliveryInfo == null) return false;

            var requiredFields = new[] { "phoneNumber", "username", "village", "district", "province", "isRushShipping" };
            return requiredFields.All(field =>
                deliveryInfo.ContainsKey(field) && !string.IsNullOrWhiteSpace(deliveryInfo[field]));
        }


    }
}
