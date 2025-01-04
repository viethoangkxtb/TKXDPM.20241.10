using Aims.Domain.Common;
using Aims.Domain.Common.Exceptions;

namespace Aims.Domain.Entities
{
    // Lớp Cart đại diện cho giỏ hàng, kế thừa từ EntityBase
    public class Cart : EntityBase
    {
        // Danh sách các mục trong giỏ hàng, được lưu trữ dưới dạng danh sách riêng tư
        private readonly List<CartItem> _items;

        // ID của người dùng liên kết với giỏ hàng
        public Guid? UserId { get; private set; }

        // ID phiên làm việc nếu không có UserId
        public string? SessionId { get; private set; }

        // Người dùng liên kết với giỏ hàng
        public User? User { get; private set; }

        // Các mục trong giỏ hàng, chỉ được truy cập đọc
        public ICollection<CartItem> Items => _items.AsReadOnly();

        // Constructor mặc định, khởi tạo danh sách các mục
        private Cart() 
        {
            _items = new List<CartItem>();
        }

        // Constructor đầy đủ, yêu cầu cung cấp UserId hoặc SessionId
        public Cart(Guid? userId = null, string? sessionId = null) : this()
        {
            // Nếu UserId được cung cấp, gán nó cho thuộc tính UserId
            if (userId.HasValue)
            {
                UserId = userId.Value;
            }
            // Nếu SessionId được cung cấp, gán nó cho thuộc tính SessionId
            else if (!string.IsNullOrEmpty(sessionId))
            {
                SessionId = sessionId;
            }
            // Nếu cả hai đều không được cung cấp, ném ngoại lệ
            else
            {
                throw new DomainException("Either UserId or SessionId must be provided");
            }
        }

        // Phương thức thêm mục vào giỏ hàng
        public void AddItem(Guid mediaId, int quantity)
        {
            // Kiểm tra số lượng phải lớn hơn 0
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            // Kiểm tra xem mục đã tồn tại trong giỏ hàng chưa
            var existingItem = _items.FirstOrDefault(i => i.MediaId == mediaId);
            if (existingItem != null)
            {
                // Nếu tồn tại, cập nhật số lượng
                existingItem.UpdateQuantity(existingItem.Quantity + quantity);
            }
            else
            {
                // Nếu chưa tồn tại, tạo một mục mới và thêm vào danh sách
                var cartItem = new CartItem(this.Id, mediaId, quantity);
                _items.Add(cartItem);
            }
            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức xóa mục khỏi giỏ hàng
        public void RemoveItem(Guid mediaId)
        {
            // Tìm mục trong giỏ hàng theo MediaId
            var item = _items.FirstOrDefault(i => i.MediaId == mediaId);
            if (item != null)
            {
                // Nếu tìm thấy, xóa mục khỏi danh sách
                _items.Remove(item);
                // Cập nhật thời gian chỉnh sửa gần nhất
                UpdatedAt = DateTime.UtcNow;
            }
        }

        // Phương thức xóa tất cả các mục trong giỏ hàng
        public void Clear()
        {
            // Xóa toàn bộ danh sách các mục
            _items.Clear();
            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
