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
        public Guid UserId { get; private set; }
        public User User { get; private set; }
        public IReadOnlyDictionary<string, string> DeliveryInfo => _deliveryInfo;
        public IReadOnlyCollection<OrderMedia> OrderItems => _orderItems.AsReadOnly();
        public decimal ShippingFee { get; private set; }
        public string Status { get; private set; }
        public Invoice? Invoice { get; private set; }

        private Order()
        {
            _deliveryInfo = new Dictionary<string, string>();
            _orderItems = new List<OrderMedia>();
            UserId = default!;
            User = default!;
            ShippingFee = 0;
            Status = string.Empty;
        }

        public Order(Dictionary<string, string> deliveryInfo, decimal shippingFee, User user) : this()
        {
            if (!IsValidDeliveryInfo(deliveryInfo))
                throw new DomainException("Invalid delivery information");

            _deliveryInfo = deliveryInfo;
            ShippingFee = shippingFee;
            Status = "Created";
            UserId = user.Id;
            User = user;
        }

        public void AddOrderItem(Media media, int quantity, decimal price)
        {
            var orderItem = new OrderMedia(this, media, quantity, price);
            _orderItems.Add(orderItem);
            UpdatedAt = DateTime.UtcNow;
        }

        public void RemoveOrderItem(Guid mediaId)
        {
            var item = _orderItems.FirstOrDefault(x => x.MediaId == mediaId);
            if (item != null)
            {
                _orderItems.Remove(item);
                UpdatedAt = DateTime.UtcNow;
            }
        }

        public void CreateInvoice()
        {
            if (Invoice != null)
                throw new DomainException("Invoice already exists");

            decimal totalAmount = _orderItems.Sum(item => item.Price * item.Quantity) + ShippingFee;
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

            var requiredFields = new[] { "phoneNumber", "username", "village", "district", "province" };
            return requiredFields.All(field =>
                deliveryInfo.ContainsKey(field) && !string.IsNullOrWhiteSpace(deliveryInfo[field]));
        }
    }
}
