using FinanceApp.Controllers;
using FinanceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Services
{
    public class CategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateDefaultCategoriesAsync(string userId)
        {
            var defaultCategories = new List<Category>
            {
                new Category { Name = "Заплата", IsIncome = true, UserId = userId },
                new Category { Name = "Бонус", IsIncome = true, UserId = userId },
                new Category { Name = "Друг доход", IsIncome = true, UserId = userId },
                new Category { Name = "Храна", IsIncome = false, UserId = userId },
                new Category { Name = "Транспорт", IsIncome = false, UserId = userId },
                new Category { Name = "Забавление", IsIncome = false, UserId = userId },
                new Category { Name = "Сметки", IsIncome = false, UserId = userId },
                new Category { Name = "Здраве", IsIncome = false, UserId = userId },
                new Category { Name = "Облекло", IsIncome = false, UserId = userId }
            };

            _context.Categories.AddRange(defaultCategories);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UserHasCategoriesAsync(string userId)
        {
            return await _context.Categories.AnyAsync(c => c.UserId == userId);
        }

        public async Task EnsureUserHasCategoriesAsync(string userId)
        {
            if (!await UserHasCategoriesAsync(userId))
            {
                await CreateDefaultCategoriesAsync(userId);
            }
        }
    }
}
