// Data/DbInitializer.cs
using EcommerceDemo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceDemo.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using (var context = serviceProvider.GetRequiredService<ApplicationDbContext>())
            {
                context.Database.EnsureCreated();

                // Seed Products
                if (!context.Products.Any())
                {
                    var products = new Product[]
                    {
                        new Product { 
                            Name = "Laptop", 
                            Description = "High-performance laptop", 
                            Price = 999.99M, 
                            ImageUrl = "", 
                            StockQuantity = 10 
                        },
                        new Product { 
                            Name = "Mouse", 
                            Description = "Wireless mouse", 
                            Price = 29.99M, 
                            ImageUrl = "",
                            StockQuantity = 50 
                        },
                        // Add more products...
                    };

                    foreach (Product p in products)
                    {
                        context.Products.Add(p);
                    }
                    
                    await context.SaveChangesAsync();
                }

                // Seed Admin Role and User
                await CreateAdminUser(serviceProvider);
            }
        }

        private static async Task CreateAdminUser(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Create Admin Role if it doesn't exist
            string adminRole = "Admin";
            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }

            // Create Admin User if it doesn't exist
            string adminEmail = "admin@example.com";
            string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Administrator",
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, adminRole);
                }
            }
        }
    }
}