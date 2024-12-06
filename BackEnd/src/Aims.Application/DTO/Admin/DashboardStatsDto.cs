using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Admin
{
    public record DashboardStatsDto(
        int TotalUsers,
        int TotalOrders,
        decimal TotalRevenue,
        int LowStockItems
    );
}
