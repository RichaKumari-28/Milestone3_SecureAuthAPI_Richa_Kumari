using Microsoft.AspNetCore.Identity;
using SecureAuthAPI.Models;

namespace SecureAuthAPI.Data
{
    public static class DataSeeder
    {
        public static async Task SeedUsersAndRolesAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Create roles if they don't exist
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole("User"));

            // Create Admin user
            if (await userManager.FindByNameAsync("admin") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@example.com",
                    FullName = "System Admin"
                };

                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // Create Normal user
            if (await userManager.FindByNameAsync("johndoe") == null)
            {
                var user = new ApplicationUser
                {
                    UserName = "johndoe",
                    Email = "johndoe@example.com",
                    FullName = "John Doe"
                };

                var result = await userManager.CreateAsync(user, "securePassword123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "User");
                }
            }
        }
    }
}