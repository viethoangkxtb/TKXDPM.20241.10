using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Users
{
    public record UserDto(
        Guid Id,
        string Username,
        string Email,
        string Name,
        string? Avatar,
        string Role
    );

}
