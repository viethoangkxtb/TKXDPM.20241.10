using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Aims.Domain.Common.Exceptions
{
    /// <summary>
    /// Lỗi đặc biệt liên quan đến vấn đề thanh toán.
    /// </summary>
    public class PaymentException : Exception
    {
        public PaymentException(string message) : base(message) { }

        public PaymentException(string message, Exception innerException) : base(message, innerException) { }
    }
}
