using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Media
{
    public record MediaSearchResponse(
        List<MediaDto> Items,
        int TotalItems,
        int CurrentPage,
        int TotalPages
    );
}
