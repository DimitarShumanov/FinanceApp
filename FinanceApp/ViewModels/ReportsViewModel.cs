namespace FinanceApp.ViewModels
{
    public class ReportsViewModel
    {
        public int SelectedYear { get; set; }
        public int? SelectedMonth { get; set; }
        public List<int> AvailableYears { get; set; } = new List<int>();
        public string PeriodType { get; set; } = "Yearly";
        public string PeriodName { get; set; } = string.Empty;
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Balance { get; set; }
        public int IncomeCount { get; set; }
        public int ExpenseCount { get; set; }
        public decimal SavingsRate => TotalIncome > 0 ? (Balance / TotalIncome * 100) : 0;
        public List<CategoryExpenseDto> ExpensesByCategory { get; set; } = new List<CategoryExpenseDto>();
        public List<Models.Transaction> Transactions { get; set; } = new List<Models.Transaction>();
    }

    public class CategoryExpenseDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Count { get; set; }
        public decimal Percentage { get; set; }
    }
}
