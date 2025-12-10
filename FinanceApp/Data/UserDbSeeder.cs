using FinanceApp.Controllers;
using FinanceApp.Models;
using FinanceApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Data
{
    public static class UserDbSeeder
    {
        public static async Task SeedUsersAsync(UserManager<User> userManager, ApplicationDbContext context, CategoryService categoryService)
        {
            // Seed admin user
            var admin = await userManager.FindByNameAsync("admin");
            if (admin == null)
            {
                admin = new User
                {
                    UserName = "admin",
                    Email = "admin@financeapp.com",
                    DisplayName = "Administrator",
                    Currency = "BGN",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(admin, "Admin123");
                await categoryService.CreateDefaultCategoriesAsync(admin.Id);
            }
            else
            {
                // Ensure admin has categories
                await categoryService.EnsureUserHasCategoriesAsync(admin.Id);
            }

            // Seed test user
            var testUser = await userManager.FindByNameAsync("testuser");
            if (testUser == null)
            {
                testUser = new User
                {
                    UserName = "testuser",
                    Email = "test@financeapp.com",
                    DisplayName = "Test User",
                    Currency = "BGN",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(testUser, "Test123");
                await categoryService.CreateDefaultCategoriesAsync(testUser.Id);
            }
            else
            {
                // Ensure test user has categories
                await categoryService.EnsureUserHasCategoriesAsync(testUser.Id);
            }
        }
    }
}