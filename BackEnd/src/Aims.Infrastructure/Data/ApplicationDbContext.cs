
using Aims.Application.Data;
using Aims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Reflection;

namespace Aims.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Media> Medias => Set<Media>();

        public DbSet<Book> Books => Set<Book>();

        public DbSet<CD> CDs => Set<CD>();

        public DbSet<DVD> DVDs => Set<DVD>();

        public DbSet<Order> Orders => Set<Order>();

        public DbSet<OrderMedia> OrderMedias => Set<OrderMedia>();

        public DbSet<Invoice> Invoices => Set<Invoice>();

        public DbSet<CreditCard> CreditCards => Set<CreditCard>();

        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

        public DbSet<User> Users => Set<User>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Áp dụng tất cả các cấu hình từ assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
