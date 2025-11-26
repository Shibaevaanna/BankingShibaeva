using BankingShibaeva.Models;
using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class UserPage : TabbedPage
    {
        private readonly IAuthService _authService;
        private readonly IDataService _dataService;
        private readonly int _clientId = 1;

        public UserPage(IAuthService authService, IDataService dataService)
        {
            InitializeComponent();
            _authService = authService;
            _dataService = dataService;
            LoadUserData();
        }

        private void LoadUserData()
        {
            var accounts = _dataService.GetUserAccounts(_clientId);
            var cards = _dataService.GetUserCards(_clientId);
            var loans = _dataService.GetUserLoans(_clientId);
            var deposits = _dataService.GetUserDeposits(_clientId);
            var transactions = _dataService.GetUserTransactions(_clientId);

            WelcomeLabel.Text = "Добро пожаловать, Анна!";
            TotalBalanceLabel.Text = accounts.Sum(a => a.Balance ?? 0).ToString("C");

            AccountsView.ItemsSource = accounts;
            CardsView.ItemsSource = cards;
            LoansView.ItemsSource = loans;
            DepositsView.ItemsSource = deposits;
            RecentTransactionsView.ItemsSource = transactions.Take(5);
        }

        private async void OnTransfersClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TransferPage(_dataService, _clientId));
        }

        private async void OnPaymentsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PaymentPage(_dataService, _clientId));
        }

        private void OnCardsClicked(object sender, EventArgs e)
        {
            CurrentPage = Children[2];
        }

        private async void OnAnalyticsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AnalyticsPage(_dataService, _clientId));
        }
    }
}