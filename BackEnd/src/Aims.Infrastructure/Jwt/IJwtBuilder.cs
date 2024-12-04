using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Infrastructure.Jwt
{
    public interface IJwtBuilder
    {
        string GetToken(Guid userId);
        string GetToken(Guid userId, string userType);
        string ValidateToken(string token);
    }
}
