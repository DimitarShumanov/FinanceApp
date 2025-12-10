using FinanceApp.Models;
using FinanceApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinanceApp.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? year, int? month)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var selectedYear = year ?? DateTime.Now.Year;
            var selectedMonth = month;

            var allTransactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .ToListAsync();

            IEnumerable<Transaction> filteredTransactions;
            string periodType;
            string periodName;

            if (selectedMonth.HasValue)
            {
                filteredTransactions = allTransactions
                    .Where(t => t.Date.Year == selectedYear && t.Date.Month == selectedMonth.Value);
                periodType = "Monthly";
                periodName = $"{selectedMonth.Value}.{selectedYear}";
            }
            else
            {
                filteredTransactions = allTransactions
                    .Where(t => t.Date.Year == selectedYear);
                periodType = "Yearly";
                periodName = selectedYear.ToString();
            }

            var incomeTransactions = filteredTransactions.Where(t => t.Category.IsIncome).ToList();
            var expenseTransactions = filteredTransactions.Where(t => !t.Category.IsIncome).ToList();

            var totalIncome = incomeTransactions.Sum(t => t.Amount);
            var totalExpenses = expenseTransactions.Sum(t => t.Amount);
            var balance = totalIncome - totalExpenses;

            var expensesByCategory = expenseTransactions
                .GroupBy(t => t.Category.Name)
                .Select(g => new CategoryExpenseDto
                {
                    Category = g.Key,
                    Amount = g.Sum(t => t.Amount),
                    Count = g.Count(),
                    Percentage = totalExpenses > 0 ? (g.Sum(t => t.Amount) / totalExpenses * 100) : 0
                })
                .OrderByDescending(x => x.Amount)
                .ToList();

            var availableYears = allTransactions
                .Select(t => t.Date.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            if (!availableYears.Any())
            {
                availableYears.Add(DateTime.Now.Year);
            }

            var viewModel = new ReportsViewModel
            {
                SelectedYear = selectedYear,
                SelectedMonth = selectedMonth,
                AvailableYears = availableYears,
                PeriodType = periodType,
                PeriodName = periodName,
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                Balance = balance,
                IncomeCount = incomeTransactions.Count,
                ExpenseCount = expenseTransactions.Count,
                ExpensesByCategory = expensesByCategory,
                Transactions = filteredTransactions.OrderByDescending(t => t.Date).ToList()
            };

            return View(viewModel);
        }
    }
}
