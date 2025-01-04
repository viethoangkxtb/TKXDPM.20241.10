using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp Book kế thừa từ lớp Media
    public class Book : Media
    {
        // Số lượng trang của quyển sách
        public int NumberOfPages { get; private set; }

        // Constructor mặc định private, ngăn việc khởi tạo trực tiếp đối tượng mà không cung cấp tham số
        private Book() : base() { }

        // Constructor đầy đủ, cho phép khởi tạo đối tượng với các tham số cần thiết
        public Book(string name, string author, string publisherName, string imageUrl, decimal price,
                   int numberOfPages, bool isCanRushShip = true, decimal weight = 0.5m)
               : base(name, author, publisherName, imageUrl, price, isCanRushShip, weight)
        {
            // Gọi phương thức để gán và kiểm tra số lượng trang
            SetNumberOfPages(numberOfPages);
        }

        // Phương thức thiết lập số lượng trang và kiểm tra tính hợp lệ
        public void SetNumberOfPages(int numberOfPages)
        {
            // Kiểm tra nếu số lượng trang nhỏ hơn hoặc bằng 0, ném ngoại lệ
            if (numberOfPages <= 0)
                throw new InvalidOperationException("Number of pages must be greater than 0");

            // Gán giá trị hợp lệ cho thuộc tính NumberOfPages
            NumberOfPages = numberOfPages;
            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
