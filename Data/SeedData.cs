using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTOs;
using Microsoft.AspNetCore.Identity;

namespace ApiEcommerce.Data
{
    public class SeedData
    {
        public static async Task SeedRolesAdminAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            string [] rolenames = {"Admin", "User","Editor"};
            foreach (var role in rolenames)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            var adminEmail = "admin@outlook.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if(adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var createAdmin = await userManager.CreateAsync(newAdmin,"Password123!");
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin,"Admin");
                }
            }
              // Categorías
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Nombre = "Electrónicos", CreationDate = DateTime.Now },
                    new Category { Nombre = "Ropa", CreationDate = DateTime.Now }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}