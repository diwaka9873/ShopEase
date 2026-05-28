using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopEase.Core.Entities;

namespace ShopEase.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(AppDbContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Create roles
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create Admin user
            if (await userManager.FindByEmailAsync("admin@shopease.com") == null)
            {
                var admin = new AppUser
                {
                    UserName = "admin@shopease.com",
                    Email = "admin@shopease.com",
                    FullName = "Admin User",
                    Address = "123 Admin Street",
                    City = "Mumbai",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // Create Customer user
            if (await userManager.FindByEmailAsync("customer@shopease.com") == null)
            {
                var customer = new AppUser
                {
                    UserName = "customer@shopease.com",
                    Email = "customer@shopease.com",
                    FullName = "John Customer",
                    Address = "456 Customer Lane",
                    City = "Delhi",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(customer, "Customer@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(customer, "Customer");
                }
            }

            // Seed Categories
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { Name = "Electronics", Description = "Smartphones, Laptops, Tablets and more" },
                    new() { Name = "Clothing", Description = "Men's and Women's fashion apparel" },
                    new() { Name = "Books", Description = "Fiction, Non-fiction, and Academic books" },
                    new() { Name = "Home & Kitchen", Description = "Furniture, Appliances, and Decor" },
                    new() { Name = "Sports & Fitness", Description = "Gym equipment, Sports gear, and Accessories" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // Seed Products
            if (!await context.Products.AnyAsync())
            {
                var electronics = await context.Categories.FirstAsync(c => c.Name == "Electronics");
                var clothing = await context.Categories.FirstAsync(c => c.Name == "Clothing");
                var books = await context.Categories.FirstAsync(c => c.Name == "Books");
                var home = await context.Categories.FirstAsync(c => c.Name == "Home & Kitchen");
                var sports = await context.Categories.FirstAsync(c => c.Name == "Sports & Fitness");

                var products = new List<Product>
                {
                    // Electronics
                    new() { Name = "iPhone 15 Pro", Description = "Apple iPhone 15 Pro with A17 Pro chip, 256GB Storage", Price = 134900, StockQuantity = 50, ImageUrl = "https://via.placeholder.com/300x300?text=iPhone+15+Pro", CategoryId = electronics.Id },
                    new() { Name = "Samsung Galaxy S24", Description = "Samsung Galaxy S24 Ultra with AI features, 512GB", Price = 129999, StockQuantity = 35, ImageUrl = "https://via.placeholder.com/300x300?text=Galaxy+S24", CategoryId = electronics.Id },
                    new() { Name = "MacBook Air M3", Description = "Apple MacBook Air 15-inch with M3 chip, 16GB RAM", Price = 154900, StockQuantity = 20, ImageUrl = "https://via.placeholder.com/300x300?text=MacBook+Air", CategoryId = electronics.Id },
                    new() { Name = "Sony WH-1000XM5", Description = "Premium noise-cancelling wireless headphones", Price = 29990, StockQuantity = 100, ImageUrl = "https://via.placeholder.com/300x300?text=Sony+XM5", CategoryId = electronics.Id },

                    // Clothing
                    new() { Name = "Levi's 501 Original Jeans", Description = "Classic straight fit jeans in dark wash", Price = 3999, StockQuantity = 200, ImageUrl = "https://via.placeholder.com/300x300?text=Levis+501", CategoryId = clothing.Id },
                    new() { Name = "Nike Air Max Sneakers", Description = "Nike Air Max 90 in White/Black colorway", Price = 12995, StockQuantity = 75, ImageUrl = "https://via.placeholder.com/300x300?text=Nike+AirMax", CategoryId = clothing.Id },
                    new() { Name = "Formal Cotton Shirt", Description = "Premium cotton slim-fit formal shirt", Price = 2499, StockQuantity = 150, ImageUrl = "https://via.placeholder.com/300x300?text=Formal+Shirt", CategoryId = clothing.Id },

                    // Books
                    new() { Name = "Clean Code by Robert C. Martin", Description = "A Handbook of Agile Software Craftsmanship", Price = 599, StockQuantity = 300, ImageUrl = "https://via.placeholder.com/300x300?text=Clean+Code", CategoryId = books.Id },
                    new() { Name = "Design Patterns - GoF", Description = "Design Patterns: Elements of Reusable Object-Oriented Software", Price = 749, StockQuantity = 200, ImageUrl = "https://via.placeholder.com/300x300?text=Design+Patterns", CategoryId = books.Id },
                    new() { Name = "C# in Depth", Description = "C# in Depth by Jon Skeet - 4th Edition", Price = 899, StockQuantity = 120, ImageUrl = "https://via.placeholder.com/300x300?text=CSharp+in+Depth", CategoryId = books.Id },

                    // Home & Kitchen
                    new() { Name = "Instant Pot Duo 7-in-1", Description = "Electric pressure cooker, 6 quart capacity", Price = 8999, StockQuantity = 60, ImageUrl = "https://via.placeholder.com/300x300?text=Instant+Pot", CategoryId = home.Id },
                    new() { Name = "Dyson V15 Vacuum", Description = "Cordless vacuum cleaner with laser detection", Price = 52990, StockQuantity = 25, ImageUrl = "https://via.placeholder.com/300x300?text=Dyson+V15", CategoryId = home.Id },

                    // Sports
                    new() { Name = "Yoga Mat Premium", Description = "Non-slip eco-friendly yoga mat, 6mm thickness", Price = 1299, StockQuantity = 250, ImageUrl = "https://via.placeholder.com/300x300?text=Yoga+Mat", CategoryId = sports.Id },
                    new() { Name = "Resistance Bands Set", Description = "Set of 5 resistance bands with handles", Price = 1499, StockQuantity = 180, ImageUrl = "https://via.placeholder.com/300x300?text=Resistance+Bands", CategoryId = sports.Id },
                    new() { Name = "Dumbbell Set 20kg", Description = "Adjustable dumbbell set with carry case", Price = 3499, StockQuantity = 90, ImageUrl = "https://via.placeholder.com/300x300?text=Dumbbell+Set", CategoryId = sports.Id },
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
