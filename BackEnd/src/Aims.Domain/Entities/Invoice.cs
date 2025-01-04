using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp Invoice đại diện cho hóa đơn, kế thừa từ EntityBase
    public class Invoice : EntityBase
    {
        // ID của đơn hàng liên quan đến hóa đơn
        public Guid OrderId { get; private set; }

        // Tổng số tiền cần thanh toán trong hóa đơn
        public decimal Amount { get; private set; }

        // Ngày tạo hóa đơn
        public DateTime CreatedAt { get; private set; }

        // Đơn hàng liên quan đến hóa đơn
        public Order Order { get; private set; }

        // Giao dịch thanh toán liên quan đến hóa đơn
        public PaymentTransaction PaymentTransaction { get; private set; }

        // Constructor mặc định private, ngăn việc khởi tạo mà không có dữ liệu đầy đủ
        private Invoice()
        {
            // Khởi tạo giao dịch thanh toán mặc định
            PaymentTransaction = new PaymentTransaction();
        }

        // Constructor đầy đủ, tạo hóa đơn dựa trên đơn hàng và số tiền thanh toán
        public Invoice(Order order, decimal amount)
        {
            // Gán thông tin đơn hàng và số tiền vào các thuộc tính
            OrderId = order.Id;
            Order = order;
            Amount = amount;

            // Thiết lập ngày tạo hóa đơn là thời gian hiện tại
            CreatedAt = DateTime.UtcNow;

            // Khởi tạo giao dịch thanh toán mặc định
            PaymentTransaction = new PaymentTransaction();
        }

        // Phương thức thêm giao dịch thanh toán vào hóa đơn
        public void AddPaymentTransaction(PaymentTransaction transaction)
        {
            // Gán giao dịch thanh toán mới vào thuộc tính PaymentTransaction
            PaymentTransaction = transaction;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
