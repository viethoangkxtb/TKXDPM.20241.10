using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Common.Exceptions
{
    public class DomainException : IOException
    {
        public DomainException(string message) : base(message) { }
    }
}
