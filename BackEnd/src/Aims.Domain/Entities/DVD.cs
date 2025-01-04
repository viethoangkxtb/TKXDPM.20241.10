using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp DVD đại diện cho loại media là đĩa DVD, kế thừa từ lớp Media
    public class DVD : Media
    {
        // Dung lượng của đĩa DVD (đơn vị: GB)
        public int Capacity { get; private set; }  

        // Danh sách các mã thiết bị hỗ trợ sử dụng đĩa DVD
        public char[] DeviceSupports { get; private set; }  

        // Constructor mặc định private, cần thiết cho EF Core (Entity Framework Core)
        private DVD() : base() { } 

        // Constructor đầy đủ, cho phép khởi tạo đối tượng DVD với các thông tin cần thiết
        public DVD(string name, string author, string publisherName, string imageUrl, decimal price,
                   int capacity, char[] deviceSupports, bool isCanRushShip = true, decimal weight = 0.2m)
               : base(name, author, publisherName, imageUrl, price, isCanRushShip, weight)
        {
            // Thiết lập dung lượng và kiểm tra tính hợp lệ
            SetCapacity(capacity);

            // Thiết lập danh sách thiết bị hỗ trợ và kiểm tra tính hợp lệ
            SetDeviceSupports(deviceSupports);
        }

        // Phương thức thiết lập dung lượng của đĩa DVD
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

        // Phương thức thiết lập danh sách thiết bị hỗ trợ của đĩa DVD
        public void SetDeviceSupports(char[] deviceSupports)
        {
            // Kiểm tra danh sách thiết bị không được để trống
            if (deviceSupports == null || deviceSupports.Length == 0)
                throw new InvalidOperationException("Device supports cannot be empty");

            // Gán giá trị hợp lệ cho thuộc tính DeviceSupports
            DeviceSupports = deviceSupports;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
