using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Common
{
    public abstract class ValueObject
    {
        /// <summary>
        /// Lấy các thành phần cần so sánh để kiểm tra sự bằng nhau.
        /// </summary>
        protected abstract IEnumerable<object> GetEqualityComponents();

        /// <summary>
        /// So sánh đối tượng với đối tượng khác để kiểm tra sự bằng nhau.
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            if (GetType() != obj.GetType())
                return false;

            var valueObject = (ValueObject)obj;

            return GetEqualityComponents().SequenceEqual(valueObject.GetEqualityComponents());
        }

        /// <summary>
        /// Lấy mã băm của đối tượng dựa trên các thành phần so sánh.
        /// </summary>
        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Aggregate(1, (current, obj) =>
                {
                    return current * 23 + (obj?.GetHashCode() ?? 0);
                });
        }
    }
}
