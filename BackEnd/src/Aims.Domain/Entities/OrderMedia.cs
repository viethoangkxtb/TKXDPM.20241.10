using Aims.Domain.Common.Exceptions;
using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp OrderMedia đại diện cho mối quan hệ giữa đơn hàng và media (sản phẩm), kế thừa từ EntityBase
    public class OrderMedia : EntityBase
    {
        // ID của đơn hàng liên quan
        public Guid OrderId { get; private set; }

        // ID của media (sản phẩm) liên quan
        public Guid MediaId { get; private set; }

        // Số lượng media trong đơn hàng
        public int Quantity { get; private set; }

        // Giá của media tại thời điểm thêm vào đơn hàng
        public decimal Price { get; private set; }

        // Đơn hàng liên kết
        public Order Order { get; private set; }

        // Media liên kết
        public Media Media { get; private set; }

        // Constructor mặc định private, ngăn việc khởi tạo đối tượng mà không có thông tin đầy đủ
        private OrderMedia() { }

        // Constructor đầy đủ, khởi tạo đối tượng với thông tin đơn hàng, media, số lượng và giá
        public OrderMedia(Order order, Media media, int quantity, decimal price)
        {
            // Kiểm tra số lượng phải lớn hơn 0
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            // Kiểm tra giá không được âm
            if (price < 0)
                throw new DomainException("Price cannot be negative");

            // Gán các giá trị hợp lệ vào thuộc tính
            OrderId = order.Id;
            Order = order;
            MediaId = media.Id;
            Media = media;
            Quantity = quantity;
            Price = price;
        }

        // Phương thức cập nhật số lượng media trong đơn hàng
        public void UpdateQuantity(int quantity)
        {
            // Kiểm tra số lượng phải lớn hơn 0
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            // Gán giá trị mới cho thuộc tính Quantity
            Quantity = quantity;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức cập nhật giá của media trong đơn hàng
        public void UpdatePrice(decimal price)
        {
            // Kiểm tra giá không được âm
            if (price < 0)
                throw new DomainException("Price cannot be negative");

            // Gán giá trị mới cho thuộc tính Price
            Price = price;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
