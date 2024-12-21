using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Invoice
{
    public interface IInvoiceGenerator
    {
        Task<byte[]> GenerateInvoicePdf(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems);
    }
}
