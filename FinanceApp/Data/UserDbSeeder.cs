using FinanceApp.Models;
using Microsoft.AspNetCore.Identity;

namespace FinanceApp.Data
{
    public static class UserDbSeeder
    {
        public static async Task SeedUsersAsync(UserManager<User> userManager)
        {
            if (await userManager.FindByNameAsync("admin") == null)
            {
                var admin = new User
                {
                    UserName = "admin",
                    Email = "admin@financeapp.com",
                    DisplayName = "Administrator",
                    Currency = "BGN",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(admin, "Admin123");
            }

            if (await userManager.FindByNameAsync("testuser") == null)
            {
                var testUser = new User
                {
                    UserName = "testuser",
                    Email = "test@financeapp.com",
                    DisplayName = "Test User",
                    Currency = "BGN",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(testUser, "Test123");
            }
        }
    }
}