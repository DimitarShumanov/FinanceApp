using FinanceApp.Models;
using FinanceApp.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FinanceApp.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransactionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ToListAsync();

            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Name)
                .ToListAsync();
            
            ViewBag.Categories = categories;

            return View(transactions);
        }

        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.Categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransactionDto transactionDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

                return View(transactionDto);
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == transactionDto.CategoryId && c.UserId == userId);
            
            if (category == null)
            {
                ModelState.AddModelError("CategoryId", "Invalid category!");
                ViewBag.Categories = await _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

                return View(transactionDto);
            }

            var transaction = new Transaction
            {
                UserId = userId,
                CategoryId = transactionDto.CategoryId,
                Date = transactionDto.Date == default ? DateTime.Now : transactionDto.Date,
                Amount = transactionDto.Amount,
                Description = transactionDto.Description ?? string.Empty,
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Transaction added successfully!";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            
            if (transaction == null)
            { 
                return NotFound(); 
            }

            var dto = new TransactionDto
            {
                CategoryId = transaction.CategoryId,
                Date = transaction.Date,
                Amount = transaction.Amount,
                Description = transaction.Description
            };

            ViewBag.Categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.TransactionId = id;
            
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TransactionDto transactionDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            
            if (transaction == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToListAsync();
                ViewBag.TransactionId = id;

                return View(transactionDto);
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == transactionDto.CategoryId && c.UserId == userId);
            
            if (category == null)
            {
                ModelState.AddModelError("CategoryId", "Invalid category!");
                ViewBag.Categories = await _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToListAsync();
                ViewBag.TransactionId = id;

                return View(transactionDto);
            }

            transaction.CategoryId = transactionDto.CategoryId;
            transaction.Date = transactionDto.Date == default ? DateTime.Now : transactionDto.Date;
            transaction.Amount = transactionDto.Amount;
            transaction.Description = transactionDto.Description ?? string.Empty;

            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Transaction updated successfully!";
            
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (transaction == null)
            {
                return NotFound();
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Transaction deleted successfully!";
            
            return RedirectToAction("Index");
        }
    }
}
