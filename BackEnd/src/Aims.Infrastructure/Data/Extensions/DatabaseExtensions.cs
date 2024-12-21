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
                // Books - typically can be rush shipped, average weight 0.5kg
                new Book(
                    "Clean Code",
                    "Robert Martin",
                    "Prentice Hall",
                    "https://blog.haposoft.com/content/images/2021/07/CleanCode.jpeg",
                    29000.00m,
                    464,
                    isCanRushShip: true,
                    weight: 0.8m
                ),
                new Book(
                    "Design Patterns",
                    "Gang of Four",
                    "Addison-Wesley",
                    "https://in.bpbonline.com/cdn/shop/files/720_Epub_1024x.jpg?v=1697179829",
                    34000.00m,
                    395,
                    isCanRushShip: false,
                    weight: 0.7m
                ),
                new Book(
                    "Domain-Driven Design",
                    "Eric Evans",
                    "Addison-Wesley",
                    "https://m.media-amazon.com/images/I/819YH7N-4WL._UF1000,1000_QL80_.jpg",
                    39000.00m,
                    560,
                    isCanRushShip: true,
                    weight: 0.9m
                ),

                // DVDs - can be rush shipped, lighter weight
                new DVD(
                    "The Matrix",
                    "Wachowskis",
                    "Warner Bros",
                    "https://www.syfy.com/sites/syfy/files/2021/03/the-matrix.jpeg",
                    19000.00m,
                    32,
                    new[] {'A', 'B'},
                    isCanRushShip: false,
                    weight: 0.2m
                ),
                new DVD(
                    "Inception",
                    "Christopher Nolan",
                    "Warner Bros",
                    "https://m.media-amazon.com/images/M/MV5BMjAxMzY3NjcxNF5BMl5BanBnXkFtZTcwNTI5OTM0Mw@@._V1_FMjpg_UX1000_.jpg",
                    19000.00m,
                    32,
                    new[] {'A', 'B'},
                    isCanRushShip: true,
                    weight: 0.2m
                ),

                // CDs - can be rush shipped, lightest weight
                new CD(
                    "Abbey Road",
                    "The Beatles",
                    "Apple Records",
                    "https://vcdn1-giaitri.vnecdn.net/2020/10/14/01-9055-1602648327.jpg?w=460&h=0&q=100&dpr=2&fit=crop&s=JT6fw-2HGR8GvrFp0BrJEg",
                    14000.00m,
                    700,
                    isCanRushShip: true,
                    weight: 0.15m
                ),
                new CD(
                    "Dark Side of the Moon",
                    "Pink Floyd",
                    "Harvest",
                    "https://upload.wikimedia.org/wikipedia/vi/1/17/Dark_Side_of_the_Moon.jpg",
                    14000.00m,
                    700,
                    isCanRushShip: false,
                    weight: 0.15m
                ),
                new CD(
                    "Thriller",
                    "Michael Jackson",
                    "Epic Records",
                    "https://i.discogs.com/WefXWhIKzxexOr38SZPTQkTYcUKqnlgayGOIUzCXOk8/rs:fit/g:sm/q:90/h:590/w:600/czM6Ly9kaXNjb2dz/LWRhdGFiYXNlLWlt/YWdlcy9SLTEyNjQ5/NDUtMTIwNDgyNzM3/OC5qcGVn.jpeg",
                    14000.00m,
                    700,
                    isCanRushShip: true,
                    weight: 0.15m
                ),
                // Add more Books
                new Book("Refactoring", "Martin Fowler", "Addison-Wesley", "https://image.api.playstation.com/vulcan/ap/rnd/202405/2306/e940c07107a4cefbbedbbd53451e26f0dbf292dcfab6c307.png", 31000.00m, 456, true, 0.85m),
                new Book("Effective Java", "Joshua Bloch", "Addison-Wesley", "https://i.pinimg.com/736x/24/f5/d8/24f5d8714ae7341a8d51f442011eee7b.jpg", 32000.00m, 416, true, 0.9m),
                new Book("Java Concurrency in Practice", "Brian Goetz", "Addison-Wesley", "https://static.wikia.nocookie.net/onepiece/images/6/6b/Slide_1_preview.png/revision/latest/scale-to-width-down/860?cb=20230718045122", 35000.00m, 432, true, 0.95m),
                new Book("Code Complete", "Steve McConnell", "Microsoft Press", "https://platform.polygon.com/wp-content/uploads/sites/2/chorus/uploads/chorus_asset/file/23612838/5265_SeriesHeaders_OP_2000x800_wm.jpg?quality=90&strip=all&crop=18.85,0,40,100", 37000.00m, 900, false, 1.2m),
                new Book("The Pragmatic Programmer", "Andrew Hunt", "Addison-Wesley", "https://cellphones.com.vn/sforum/wp-content/uploads/2022/06/1-5.jpg", 28000.00m, 352, true, 0.8m),
                new Book("Patterns of Enterprise Application Architecture", "Martin Fowler", "Addison-Wesley", "https://sm.ign.com/t/ign_in/lists/h/how-to-wat/how-to-watch-one-piece-in-order-including-movies_ejvj.1200.jpg", 39000.00m, 560, true, 1.0m),
                new Book("You Don't Know JS", "Kyle Simpson", "O'Reilly Media", "https://anhnail.com/wp-content/uploads/2024/11/naruto-hinh-anh.jpg", 24000.00m, 350, true, 0.6m),
                // Add more DVDs
                new DVD("Avatar", "James Cameron", "20th Century Fox", "https://upload.wikimedia.org/wikipedia/vi/c/c7/Naruto_Volume_1_manga_cover.jpg", 22000.00m, 162, new[] {'A'}, true, 0.25m),
                new DVD("Interstellar", "Christopher Nolan", "Paramount Pictures", "https://rukminim2.flixcart.com/image/850/1000/xif0q/poster/j/i/s/small-anime-poster-of-naruto-uzumaki-from-the-anime-series-original-imagtbtahyqqd9qg.jpeg?q=90&crop=false", 21000.00m, 169, new[] {'A', 'B'}, true, 0.3m),
                new DVD("The Godfather", "Francis Ford Coppola", "Paramount Pictures", "https://m.media-amazon.com/images/M/MV5BODlhNTQ3ZDgtMDJlMC00YzdmLWE3ZTMtOWNmMTZkN2I2MzI5XkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg", 20000.00m, 175, new[] {'A'}, true, 0.28m),
                new DVD("The Dark Knight", "Christopher Nolan", "Warner Bros", "https://www.wog.ch/nas/screens/P5/p5_fairytail2e.jpg", 19000.00m, 152, new[] {'A', 'B'}, true, 0.25m),
                new DVD("Pulp Fiction", "Quentin Tarantino", "Miramax", "https://diaocdangmuasaigon.com/wp-content/uploads/2024/10/anime-cute-1IonYuD.jpg", 18000.00m, 154, new[] {'A'}, false, 0.2m),
                new DVD("Fight Club", "David Fincher", "20th Century Fox", "https://images8.alphacoders.com/134/1348853.png", 17000.00m, 139, new[] {'A', 'B'}, true, 0.22m),
                 // Add more CDs
                new CD("Back in Black", "AC/DC", "Atlantic Records", "https://storage.googleapis.com/pod_public/1300/207360.jpg", 13000.00m, 600, true, 0.14m),
                new CD("Hotel California", "Eagles", "Asylum", "https://i.ytimg.com/vi/BdMP7OZG1DE/maxresdefault.jpg", 12000.00m, 650, true, 0.13m),
                new CD("1989", "Taylor Swift", "Big Machine", "https://m.media-amazon.com/images/I/81YqH88N8vL._AC_UF1000,1000_QL80_.jpg", 15000.00m, 800, true, 0.16m),
                new CD("Reputation", "Taylor Swift", "Big Machine", "https://assetsio.gnwcdn.com/Honkai-Star-Rail-review.webp?width=1200&height=600&fit=crop&enable=upscale&auto=webp", 16000.00m, 850, true, 0.18m),
                new CD("Nevermind", "Nirvana", "DGC", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR6UWrA-83SyzE24KfGCc-2VXq0zXeFTdM_DK4IbhsqZqANZd4z6wwr_T-_Bp5Co8Xtm-0&usqp=CAU", 14000.00m, 750, true, 0.15m),
                new CD("Rumours", "Fleetwood Mac", "Warner Bros", "https://fastcdn.hoyoverse.com/content-v2/plat/125063/3eecb461546bc02936abc094a09c74f6_8649630653411851166.jpeg", 13000.00m, 600, false, 0.14m)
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

            // Create some anonymous carts with sessionId
            var sessionIds = new[] { "session1", "session2", "session3" };
            foreach (var sessionId in sessionIds)
            {
                try
                {
                    var cart = new Domain.Entities.Cart(sessionId: sessionId);
                    await context.Carts.AddAsync(cart);
                    await context.SaveChangesAsync(); // Save after creating each cart

                    var randomMedias = medias.OrderBy(x => Guid.NewGuid()).Take(2).ToList();
                    foreach (var media in randomMedias)
                    {
                        cart.AddItem(media.Id, Random.Shared.Next(1, 3));
                    }
                    await context.SaveChangesAsync(); // Save after adding items
                }
                catch (Exception ex)
                {
                    // Log error and continue
                    Console.WriteLine($"Error seeding anonymous cart: {ex.Message}");
                }
            }

            // Create authenticated user carts and orders
            foreach (var user in users)
            {
                try
                {
                    var cart = new Domain.Entities.Cart(userId: user.Id);
                    await context.Carts.AddAsync(cart);
                    await context.SaveChangesAsync(); // Save after creating each cart

                    var randomMedias = medias.OrderBy(x => Guid.NewGuid()).Take(3).ToList();
                    foreach (var media in randomMedias)
                    {
                        cart.AddItem(media.Id, Random.Shared.Next(1, 5));
                    }
                    await context.SaveChangesAsync(); // Save after adding items

                    var deliveryInfo = new Dictionary<string, string>
                {
                    {"phoneNumber", "1234567890"},
                    {"username", user.Username},
                    {"village", "Test Village"},
                    {"district", "Test District"},
                    {"province", "Hà Nội"},
                    {"isRushShipping", "false"}
                };

                    var order = new Order(deliveryInfo, 10.00m, user);
                    await context.Orders.AddAsync(order);
                    await context.SaveChangesAsync(); // Save after creating order

                    foreach (var media in medias.Take(2))
                    {
                        order.AddOrderItem(media, Random.Shared.Next(1, 3));
                    }
                    await context.SaveChangesAsync(); // Save after adding items

                    order.CreateInvoice();
                    await context.SaveChangesAsync(); // Final save
                }
                catch (Exception ex)
                {
                    // Log error and continue
                    Console.WriteLine($"Error seeding user cart/order: {ex.Message}");
                }
            }
        }
    }
}
