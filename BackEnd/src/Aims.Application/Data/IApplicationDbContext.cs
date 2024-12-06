using Aims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Data
{
    public interface IApplicationDbContext
    {
        DbSet<Media> Medias { get; }
        DbSet<Book> Books { get; }
        DbSet<CD> CDs { get; }
        DbSet<DVD> DVDs { get; }
        DbSet<Order> Orders { get; }
        DbSet<OrderMedia> OrderMedias { get; }
        DbSet<Invoice> Invoices { get; }
        DbSet<CreditCard> CreditCards { get; }
        DbSet<PaymentTransaction> PaymentTransactions { get; }
        DbSet<User> Users { get; }
        DbSet<Cart> Carts { get; }
        DbSet<CartItem> CartItems { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
