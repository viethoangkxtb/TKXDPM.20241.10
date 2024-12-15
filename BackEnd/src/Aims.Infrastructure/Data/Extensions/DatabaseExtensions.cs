using Aims.Application.Jwt;
using Aims.Domain.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Infrastructure.Data.Extensions
{
    public static class DatabaseExtensions
    {

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            var encryptor = app.Services.GetRequiredService<IEncryptor>();
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            //await context.Database.EnsureDeletedAsync();
            await context.Database.MigrateAsync();
            await SeedAsync(context, encryptor);
        }

        private static async Task SeedAsync(ApplicationDbContext context, IEncryptor encryptor)
        {
            await SeedUsersAsync(context, encryptor);
            await SeedMediaAsync(context);
            await SeedCartsAndOrdersAsync(context);

        }
        private static async Task SeedUsersAsync(ApplicationDbContext context, IEncryptor encryptor)
        {
            if (!await context.Users.AnyAsync())
            {
                var adminSalt = "admin_salt";
                var customerSalt = "customer_salt";

                var users = new List<User>
            {
                new User("admin1",
                    encryptor.GetHash("admin_password", adminSalt),
                    adminSalt,
                    "admin@aims.com",
                    "System Admin",
                    "Admin"),
                new User("customer",
                    encryptor.GetHash("customer_password", customerSalt),
                    customerSalt,
                    "customer@aims.com",
                    "Default Customer",
                    "Customer")
            };

                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedMediaAsync(ApplicationDbContext context)
        {
            if (!await context.Medias.AnyAsync())
            {
                var medias = new List<Media>
            {
                new Book("Clean Code", "Robert Martin", "Prentice Hall", "https://blog.haposoft.com/content/images/2021/07/CleanCode.jpeg", 29000.00m, 464),
                new Book("Design Patterns", "Gang of Four", "Addison-Wesley", "https://in.bpbonline.com/cdn/shop/files/720_Epub_1024x.jpg?v=1697179829", 34000.99m, 395),
                new Book("Domain-Driven Design", "Eric Evans", "Addison-Wesley", "https://m.media-amazon.com/images/I/819YH7N-4WL._UF1000,1000_QL80_.jpg", 39000.99m, 560),
                new DVD("The Matrix", "Wachowskis", "Warner Bros", "https://www.syfy.com/sites/syfy/files/2021/03/the-matrix.jpeg", 19000.99m, 32, new[] {'A', 'B'}),
                new DVD("Inception", "Christopher Nolan", "Warner Bros", "https://m.media-amazon.com/images/M/MV5BMjAxMzY3NjcxNF5BMl5BanBnXkFtZTcwNTI5OTM0Mw@@._V1_FMjpg_UX1000_.jpg", 19000.99m, 32, new[] {'A', 'B'}),
                new CD("Abbey Road", "The Beatles", "Apple Records", "https://vcdn1-giaitri.vnecdn.net/2020/10/14/01-9055-1602648327.jpg?w=460&h=0&q=100&dpr=2&fit=crop&s=JT6fw-2HGR8GvrFp0BrJEg", 14000.99m, 700),
                new CD("Dark Side of the Moon", "Pink Floyd", "Harvest", "https://upload.wikimedia.org/wikipedia/vi/1/17/Dark_Side_of_the_Moon.jpg", 14000.99m, 700),
                new CD("Thriller", "Michael Jackson", "Epic Records", "https://i.discogs.com/WefXWhIKzxexOr38SZPTQkTYcUKqnlgayGOIUzCXOk8/rs:fit/g:sm/q:90/h:590/w:600/czM6Ly9kaXNjb2dz/LWRhdGFiYXNlLWlt/YWdlcy9SLTEyNjQ5/NDUtMTIwNDgyNzM3/OC5qcGVn.jpeg", 14000.99m, 700)
            };

                foreach (var media in medias)
                {
                    media.SetInventoryQuantity(100);
                }

                await context.Medias.AddRangeAsync(medias);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedCartsAndOrdersAsync(ApplicationDbContext context)
        {
            if (await context.Orders.AnyAsync())
                return;

            var users = await context.Users.ToListAsync();
            var medias = await context.Medias.ToListAsync();

            foreach (var user in users)
            {
                var cart = new Cart(user.Id);
                context.Add(cart);

                var randomMedias = medias.OrderBy(x => Guid.NewGuid()).Take(3).ToList();
                foreach (var media in randomMedias)
                {
                    cart.AddItem(media.Id, Random.Shared.Next(1, 5));
                }

                var deliveryInfo = new Dictionary<string, string>
                                {
                                    {"phoneNumber", "1234567890"},
                                    {"username", user.Username},
                                    {"village", "Test Village"},
                                    {"district", "Test District"},
                                    {"province", "Test Province"}
                                };

                var order = new Order(deliveryInfo, 10.00m, user);
                context.Orders.Add(order);

                foreach (var media in medias.Take(2))
                {
                    order.AddOrderItem(media, Random.Shared.Next(1, 3));
                }

                order.CreateInvoice();
            }

            await context.SaveChangesAsync();
        
        }
    }
}
