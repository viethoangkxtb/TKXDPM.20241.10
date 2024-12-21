using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Media
{
    public record MediaSearchRequest(
        string? SearchTerm,
        string? MediaType,
        string? Author,
        string? Publisher,
        int Page = 1,
        int PageSize = 10
    );

}
