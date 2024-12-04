using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Infrastructure.Jwt
{
    public class JwtOptions
    {
        public string Secret { get; set; } = default!;
        public int ExpiryMinutes { get; set; }
    }
}
