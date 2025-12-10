using FinanceApp.Models;
using FinanceApp.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FinanceApp.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Name)
                .ToListAsync();
            
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult<Category>> Create(CategoryDto categoryDto)
        {
            if (!ModelState.IsValid)
                return View(categoryDto);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var category = new Category
            {
                Name = categoryDto.Name,
                IsIncome = categoryDto.IsIncome,
                UserId = userId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            
            if (category == null)
                return NotFound();

            var dto = new CategoryDto
            {
                Name = category.Name,
                IsIncome = category.IsIncome
            };

            ViewBag.CategoryId = id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = id;
                return View(categoryDto);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            
            if (category == null)
                return NotFound();

            category.Name = categoryDto.Name;
            category.IsIncome = categoryDto.IsIncome;

            await _context.SaveChangesAsync();
            
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            
            if (category == null)
                return NotFound();

            var hasTransactions = await _context.Transactions
                .AnyAsync(t => t.CategoryId == id);

            if (hasTransactions)
            {
                TempData["Error"] = $"Cannot delete category '{category.Name}' because it has associated transactions.";
                return RedirectToAction("Index");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Category '{category.Name}' has been deleted successfully.";
            
            return RedirectToAction("Index");
        }
    }
}
