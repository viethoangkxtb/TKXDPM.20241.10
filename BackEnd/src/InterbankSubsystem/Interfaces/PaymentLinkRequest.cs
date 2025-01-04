using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Namespace dùng để tổ chức các interface và lớp liên quan đến hệ thống liên ngân hàng
namespace InterbankSubsystem.Interfaces
{
    // Record đại diện cho yêu cầu tạo liên kết thanh toán
    public record PaymentLinkRequest(
         string OrderId,
         decimal Amount,
         string Description,
         string ReturnUrl,
         string IpAddress
     );

}
