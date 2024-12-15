using Aims.Application.DTO.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Auth
{
    public record RegisterResponse(
        string Token,
        UserDto User
    );
}
