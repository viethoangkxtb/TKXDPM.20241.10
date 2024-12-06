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
            await context.Database.MigrateAsync();
            await SeedAsync(context, encryptor);
        }

        private static async Task SeedAsync(ApplicationDbContext context, IEncryptor encryptor)
        {
            await SeedUsersAsync(context, encryptor);
            await SeedMediaAsync(context);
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
                new Book("Clean Code", "Robert Martin", "Prentice Hall", "url", 464),
                new DVD("Inception", "Christopher Nolan", "Warner Bros", "url", 32, new[] {'A', 'B'}),
                new CD("Abbey Road", "The Beatles", "Apple Records", "url", 700)
            };

                await context.Medias.AddRangeAsync(medias);
                await context.SaveChangesAsync();
            }
        }
    }
}
