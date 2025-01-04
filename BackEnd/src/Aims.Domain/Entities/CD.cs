using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp CD đại diện cho một loại media là đĩa CD, kế thừa từ lớp Media
    public class CD : Media
    {
        // Dung lượng của đĩa CD (tính bằng MB hoặc GB, tùy ngữ cảnh)
        public int Capacity { get; private set; }  

        // Constructor mặc định private, ngăn việc khởi tạo trực tiếp mà không cung cấp tham số
        private CD() : base() { }

        // Constructor đầy đủ, cho phép khởi tạo đối tượng CD với các thông tin cần thiết
        public CD(string name, string author, string publisherName, string imageUrl, decimal price,
            int capacity, bool isCanRushShip = true, decimal weight = 0.2m)
        : base(name, author, publisherName, imageUrl, price, isCanRushShip, weight)
        {
            // Gọi phương thức thiết lập dung lượng và kiểm tra giá trị hợp lệ
            SetCapacity(capacity);
        }

        // Phương thức thiết lập dung lượng của đĩa CD
        public void SetCapacity(int capacity)
        {
            // Kiểm tra dung lượng phải lớn hơn 0
            if (capacity <= 0)
                throw new InvalidOperationException("Capacity must be greater than 0");

            // Gán giá trị hợp lệ cho thuộc tính Capacity
            Capacity = capacity;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
