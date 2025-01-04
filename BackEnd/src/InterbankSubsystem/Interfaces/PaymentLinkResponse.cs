using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Namespace dùng để tổ chức các interface và lớp liên quan đến hệ thống liên ngân hàng
namespace InterbankSubsystem.Interfaces
{
    // Record đại diện cho phản hồi khi tạo liên kết thanh toán
    public record PaymentLinkResponse(
        string PaymentUrl,
        string TransactionId,
        string Message,
        PaymentStatus Status
    );
}
