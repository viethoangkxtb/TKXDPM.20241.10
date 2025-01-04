using Aims.Domain.Common.Exceptions;
using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp CartItem đại diện cho một mục trong giỏ hàng, kế thừa từ EntityBase
    public class CartItem : EntityBase
    {
        // ID của giỏ hàng mà mục này thuộc về
        public Guid CartId { get; private set; }

        // ID của media (sản phẩm) liên kết với mục giỏ hàng
        public Guid MediaId { get; private set; }

        // Số lượng sản phẩm trong mục giỏ hàng
        public int Quantity { get; private set; }

        // Tham chiếu đến giỏ hàng liên kết
        public Cart Cart { get; private set; }

        // Tham chiếu đến media liên kết
        public Media Media { get; private set; }

        // Constructor mặc định private, ngăn việc khởi tạo đối tượng mà không cung cấp tham số
        private CartItem() { }

        // Constructor đầy đủ, khởi tạo đối tượng với các giá trị cần thiết
        public CartItem(Guid cartId, Guid mediaId, int quantity)
        {
            // Kiểm tra số lượng phải lớn hơn 0
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            // Gán giá trị cho các thuộc tính
            CartId = cartId;
            MediaId = mediaId;
            Quantity = quantity;
        }

        // Phương thức cập nhật số lượng sản phẩm trong mục giỏ hàng
        public void UpdateQuantity(int quantity)
        {
            // Kiểm tra số lượng mới phải lớn hơn 0
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            // Gán số lượng mới cho thuộc tính Quantity
            Quantity = quantity;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
