using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Media
{
    public record MediaDto(
        Guid Id,
        string Name,
        string Author,
        string PublisherName,
        string ImageUrl,
        int InventoryQuantity,
        decimal Price,
        string MediaType
    );
}
