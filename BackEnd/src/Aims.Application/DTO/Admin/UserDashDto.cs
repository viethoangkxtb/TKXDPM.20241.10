using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Admin
{
    public record UserDashDto(
        Guid Id,
        string Username,
        string Email,
        string Name,
        string? Avatar,
        string Role,
        bool IsLocked
    );
}
