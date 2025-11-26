using BankingShibaeva.Models;
using BankingShibaeva.Services;
using BankingShibaeva.Extensions;

namespace BankingShibaeva
{
    public partial class AnalyticsPage : ContentPage
    {
        private readonly IDataService _dataService;
        private readonly int _clientId;

        public AnalyticsPage(IDataService dataService, int clientId)
        {
            InitializeComponent();
            _dataService = dataService;
            _clientId = clientId;
            LoadAnalytics();
            SetupEventHandlers();
        }

        private void SetupEventHandlers()
        {
            PeriodPicker.SelectedIndexChanged += OnPeriodChanged;
        }

        private void LoadAnalytics()
        {
            var transactions = _dataService.GetUserTransactions(_clientId);
            var expenseAnalytics = _dataService.GetExpenseAnalytics(_clientId);

            // Общая статистика
            var totalIncome = transactions.Where(t => t.Amount > 0).Sum(t => t.Amount);
            var totalExpenses = Math.Abs(transactions.Where(t => t.Amount < 0).Sum(t => t.Amount));
            var savings = totalIncome - totalExpenses;
            var savingsRate = totalIncome > 0 ? (savings / totalIncome * 100) : 0;

            IncomeLabel.Text = totalIncome.ToString("C");
            ExpenseLabel.Text = totalExpenses.ToString("C");
            SavingsLabel.Text = savings > 0 ? savings.ToString("C") : "0 ₽";
            SavingsRateLabel.Text = $"{savingsRate:F1}%";

            // Детализация по категориям
            var totalExpenseAmount = expenseAnalytics.Values.Sum();
            var categoryDetails = expenseAnalytics.Select(kvp =>
                new CategoryDetail
                {
                    Key = kvp.Key,
                    Value = kvp.Value,
                    Percentage = totalExpenseAmount > 0 ? (double)(kvp.Value / totalExpenseAmount) : 0
                }).ToList();

            CategoryDetailsView.ItemsSource = categoryDetails;

            // Топ расходов
            var topExpenses = transactions
                .Where(t => t.Amount < 0)
                .OrderBy(t => t.Amount)
                .Take(5)
                .ToList();
            TopExpensesView.ItemsSource = topExpenses;
        }

        private void OnPeriodChanged(object? sender, EventArgs e)
        {
            LoadAnalytics();
        }
    }

    public class CategoryDetail
    {
        public required string Key { get; set; }
        public decimal Value { get; set; }
        public double Percentage { get; set; }
    }
}