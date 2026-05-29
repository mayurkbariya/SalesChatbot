using SalesChatbot.Domain.Entities;
using System.Linq;

using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace SalesChatbot.Persistence.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // EnsureCreatedAsync only creates tables if the DB doesn't exist.
        // If DB exists but is empty, it does nothing.
        // We use IRelationalDatabaseCreator to force table creation if they don't exist.
        var databaseCreator = context.Database.GetService<IDatabaseCreator>() as RelationalDatabaseCreator;
        if (databaseCreator != null)
        {
            if (!databaseCreator.Exists()) await databaseCreator.CreateAsync();
            try {
                await databaseCreator.CreateTablesAsync();
            } catch {
                // Tables might already exist, ignore error and proceed to seeding
            }
        }

        if (context.SalesProducts.Any()) return;

        // Seed a default guest user for the anonymous chatbot session
        if (!context.Users.Any())
        {
            var guestUser = new User
            {
                Name = "Guest User",
                Email = "guest@saleschatbot.local",
                PasswordHash = "guestpass",
                RoleId = 1 // Admin/Default role
            };
            context.Users.Add(guestUser);
            await context.SaveChangesAsync();
        }

        var category = new SalesCategory { Name = "Enterprise Software", Description = "Business management tools" };
        context.SalesCategories.Add(category);
        await context.SaveChangesAsync();

        var product = new SalesProduct
        {
            CategoryId = category.Id,
            ProductName = "Insurance CRM",
            ProductDescription = "Next-gen CRM for insurance agencies to manage leads and policies.",
            Features = "Lead Management, Policy Tracking, Automated Renewals, Client Portal",
            Pricing = "$49/user/month",
            TargetAudience = "Insurance Brokers",
            Benefits = "Increase efficiency by 40%",
            Status = "Active"
        };
        
        var product2 = new SalesProduct
        {
            CategoryId = category.Id,
            ProductName = "Smart POS",
            ProductDescription = "Cloud-based Point of Sale for retail and restaurants.",
            Features = "Inventory Sync, Multi-store Support, Offline Mode, Digital Receipts",
            Pricing = "$29/month/terminal",
            TargetAudience = "Retailers, Restaurants",
            Benefits = "Reduce checkout time by 30%",
            Status = "Active"
        };

        context.SalesProducts.AddRange(product, product2);
        await context.SaveChangesAsync();

        context.SalesFaqs.AddRange(
            new SalesFaq
            {
                ProductId = product.Id,
                Question = "What is the pricing of Insurance CRM?",
                Answer = "The Insurance CRM starts at $49 per user per month with annual billing options.",
                Keywords = "pricing,cost,price,subscription"
            },
            new SalesFaq
            {
                ProductId = product2.Id,
                Question = "Does Smart POS work offline?",
                Answer = "Yes, Smart POS has a robust offline mode that syncs data once the connection is restored.",
                Keywords = "offline,internet,connection"
            }
        );

        context.RestrictedKeywords.AddRange(
            new RestrictedKeyword { Keyword = "cricket" },
            new RestrictedKeyword { Keyword = "politics" },
            new RestrictedKeyword { Keyword = "weather" },
            new RestrictedKeyword { Keyword = "coding" }
        );

        await context.SaveChangesAsync();
    }
}
