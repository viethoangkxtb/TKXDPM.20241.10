using Aims.Domain.Common.Exceptions;
using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp CreditCard đại diện cho thông tin thẻ tín dụng, kế thừa từ EntityBase
    public class CreditCard : EntityBase
    {
        // Số thẻ tín dụng
        public string CardNumber { get; private set; }

        // Ngày hết hạn của thẻ tín dụng
        public DateTime ExpiryDate { get; private set; }

        // Tên chủ thẻ
        public string OwnerName { get; private set; }

        // Mật khẩu thẻ tín dụng
        public string Password { get; private set; }

        // Constructor mặc định private, ngăn việc khởi tạo đối tượng mà không có tham số
        private CreditCard() { }

        // Constructor đầy đủ, cho phép khởi tạo đối tượng CreditCard với các thông tin cần thiết
        public CreditCard(string cardNumber, DateTime expiryDate, string ownerName, string password)
        {
            // Kiểm tra số thẻ tín dụng không được để trống
            if (string.IsNullOrWhiteSpace(cardNumber))
                throw new DomainException("Card number is required");

            // Kiểm tra ngày hết hạn phải lớn hơn hoặc bằng ngày hiện tại
            if (expiryDate < DateTime.UtcNow)
                throw new DomainException("Card has expired");

            // Kiểm tra tên chủ thẻ không được để trống
            if (string.IsNullOrWhiteSpace(ownerName))
                throw new DomainException("Owner name is required");

            // Kiểm tra mật khẩu không được để trống
            if (string.IsNullOrWhiteSpace(password))
                throw new DomainException("Password is required");

            // Gán giá trị hợp lệ cho các thuộc tính
            CardNumber = cardNumber;
            ExpiryDate = expiryDate;
            OwnerName = ownerName;
            Password = password;
        }
    }
}
