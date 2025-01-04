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
    // Lớp Order đại diện cho đơn hàng, kế thừa từ EntityBase
    public class Order : EntityBase
    {
        // Thông tin giao hàng dưới dạng từ điển (key-value)
        private readonly Dictionary<string, string> _deliveryInfo;

        // Danh sách các mục trong đơn hàng
        private readonly List<OrderMedia> _orderItems;

        // ID của người dùng (nếu có)
        public Guid? UserId { get; private set; }

        // ID của phiên làm việc (nếu không có UserId)
        public string? SessionId { get; private set; }

        // Người dùng liên kết với đơn hàng
        public User? User { get; private set; }

        // Thông tin giao hàng, chỉ cho phép đọc
        public IReadOnlyDictionary<string, string> DeliveryInfo => _deliveryInfo;

        // Các mục trong đơn hàng, chỉ cho phép đọc
        public IReadOnlyCollection<OrderMedia> OrderItems => _orderItems.AsReadOnly();

        // Phí vận chuyển
        public decimal ShippingFee { get; private set; }

        // Trạng thái của đơn hàng
        public string Status { get; private set; }

        // Hóa đơn liên kết với đơn hàng (nếu có)
        public Invoice? Invoice { get; private set; }

        // Trạng thái giao hàng nhanh
        public bool IsRushShipping { get; private set; }

        // Constructor mặc định private, cần thiết để hỗ trợ EF Core
        private Order()
        {
            _deliveryInfo = new Dictionary<string, string>();
            _orderItems = new List<OrderMedia>();
            Status = string.Empty;
        }

        // Constructor đầy đủ, khởi tạo đơn hàng với thông tin giao hàng và phí vận chuyển
        public Order(Dictionary<string, string> deliveryInfo, decimal shippingFee, User? user = null, string? sessionId = null) : this()
        {
            // Kiểm tra tính hợp lệ của thông tin giao hàng
            if (!IsValidDeliveryInfo(deliveryInfo))
                throw new DomainException("Invalid delivery information");

            _deliveryInfo = deliveryInfo;
            ShippingFee = shippingFee;
            Status = "Created";

            // Gán thông tin người dùng hoặc phiên làm việc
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

            // Kiểm tra trạng thái giao hàng nhanh từ thông tin giao hàng
            IsRushShipping = deliveryInfo.ContainsKey("isRushShipping") &&
                            bool.TryParse(deliveryInfo["isRushShipping"], out bool isRush) &&
                            isRush;
        }

        // Phương thức thêm mục vào đơn hàng
        public void AddOrderItem(Media media, int quantity)
        {
            var orderItem = new OrderMedia(this, media, quantity, media.Price);
            _orderItems.Add(orderItem);
            UpdatedAt = DateTime.UtcNow;
        }

        public bool CanBeCancelled()
        {
            // Orders can only be cancelled if they are in Created status
            return Status != "Paid";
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
            // Kiểm tra nếu hóa đơn đã tồn tại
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

        // Phương thức cập nhật trạng thái đơn hàng
        public void UpdateStatus(string status)
        {
            Status = status;
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức kiểm tra tính hợp lệ của thông tin giao hàng
        private bool IsValidDeliveryInfo(Dictionary<string, string> deliveryInfo)
        {
            if (deliveryInfo == null) return false;

            // Các trường bắt buộc trong thông tin giao hàng
            var requiredFields = new[] { "phoneNumber", "username", "village", "district", "province", "isRushShipping" };
            return requiredFields.All(field =>
                deliveryInfo.ContainsKey(field) && !string.IsNullOrWhiteSpace(deliveryInfo[field]));
        }


    }
}
