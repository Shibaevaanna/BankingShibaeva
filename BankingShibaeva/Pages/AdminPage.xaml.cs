using BankingShibaeva.Models;
using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class AdminPage : TabbedPage
    {
        private readonly IDataService _dataService;
        private List<Models.Client> _allClients = [];
        private List<Models.Account> _allAccounts = [];
        private List<Models.Transaction> _allTransactions = [];

        public AdminPage(IDataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
            LoadAdminData();
        }

        private void LoadAdminData()
        {
            _allClients = _dataService.GetAllClients();
            _allAccounts = _dataService.GetAllAccounts();
            _allTransactions = _dataService.GetAllTransactions();

            LoadClientsTab();
            LoadAccountsTab();
            LoadTransactionsTab();
        }

        private void LoadClientsTab()
        {
            var clientViewModels = _allClients.Select(c => new AdminClientViewModel(c)).ToList();
            ClientsView.ItemsSource = clientViewModels;

            TotalClientsLabel.Text = _allClients.Count.ToString();
            ActiveClientsLabel.Text = _allClients.Count(c => c.ClientStatus == "Active").ToString();
            NewClientsLabel.Text = _allClients.Count(c => c.RegistrationDate >= DateTime.Now.AddMonths(-1)).ToString();
        }

        private void LoadAccountsTab()
        {
            var accountViewModels = _allAccounts.Select(a => new AdminAccountViewModel(a, _allClients)).ToList();
            AccountsView.ItemsSource = accountViewModels;

            TotalAccountsLabel.Text = _allAccounts.Count.ToString();
            TotalBalanceLabel.Text = _allAccounts.Sum(a => a.Balance ?? 0).ToString("C");
        }

        private void LoadTransactionsTab()
        {
            var transactionViewModels = _allTransactions.Select(t => new AdminTransactionViewModel(t, _allAccounts, _allClients)).ToList();
            TransactionsView.ItemsSource = transactionViewModels;

            TotalTurnoverLabel.Text = _allTransactions.Sum(t => Math.Abs(t.Amount)).ToString("C");
            TransactionsCountLabel.Text = _allTransactions.Count.ToString();
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = e.NewTextValue?.ToLower() ?? "";
            var filteredClients = _allClients.Where(c =>
            {
                string fullName = $"{c.LastName} {c.FirstName} {c.Patronymic}".Trim();
                return fullName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                       (c.Email?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                       (c.PhoneNumber?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false);
            }).Select(c => new AdminClientViewModel(c)).ToList();

            ClientsView.ItemsSource = filteredClients;
        }

        private async void OnClientDetailsClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is AdminClientViewModel client)
            {
                await DisplayAlert("Информация о клиенте",
                    $"Имя: {client.FullName}\nEmail: {client.Email}\nТелефон: {client.PhoneNumber}\nСтатус: {client.ClientStatus}\nДата регистрации: {client.RegistrationDate:dd.MM.yyyy}",
                    "OK");
            }
        }

        private async void OnBlockClientClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is AdminClientViewModel client)
            {
                var action = await DisplayActionSheet($"Клиент: {client.FullName}", "Отмена", null,
                    client.ClientStatus == "Active" ? "Заблокировать" : "Разблокировать",
                    "Сбросить пароль",
                    "Просмотреть операции");

                await DisplayAlert("Информация", $"Выбрано действие: {action}", "OK");
            }
        }

        private void OnApplyFiltersClicked(object sender, EventArgs e)
        {
            LoadTransactionsTab();
        }
    }

    // ========== VIEWMODELS для AdminPage с primary constructors ==========

    public class AdminClientViewModel(Models.Client client)
    {
        public Models.Client Client { get; } = client;
        public string FullName => $"{client.LastName} {client.FirstName} {client.Patronymic}".Trim();
        public string Email => client.Email ?? string.Empty;
        public string PhoneNumber => client.PhoneNumber ?? string.Empty;
        public DateTime? RegistrationDate => client.RegistrationDate;
        public string ClientStatus => client.ClientStatus ?? "Unknown";
        public Color StatusColor => ClientStatus == "Active" ? Color.FromArgb("#27AE60") : Color.FromArgb("#E74C3C");
        public string BlockButtonText => ClientStatus == "Active" ? "Заблокировать" : "Разблокировать";
        public Color BlockButtonColor => ClientStatus == "Active" ? Color.FromArgb("#E74C3C") : Color.FromArgb("#27AE60");
    }

    public class AdminAccountViewModel(Models.Account account, List<Models.Client> clients)
    {
        public Models.Account Account { get; } = account;
        public Models.Client? Client { get; } = clients.FirstOrDefault(c => c.ClientId == account.ClientId);
        public string AccountNumber => account.AccountNumber ?? string.Empty;
        public decimal? Balance => account.Balance;
        public string AccountType => account.AccountType ?? string.Empty;
        public string AccountStatus => account.AccountStatus ?? "Unknown";
        public Color StatusColor => AccountStatus == "Active" ? Color.FromArgb("#27AE60") : Color.FromArgb("#E74C3C");
    }

    public class AdminTransactionViewModel
    {
        private readonly Models.Account? _account;
        private readonly Models.Client? _client;

        public AdminTransactionViewModel(Models.Transaction transaction, List<Models.Account> accounts, List<Models.Client> clients)
        {
            Transaction = transaction;
            _account = accounts.FirstOrDefault(a => a.AccountId == transaction.AccountId);
            _client = clients.FirstOrDefault(c => c.ClientId == _account?.ClientId);
        }

        public Models.Transaction Transaction { get; }
        public Models.Account? Account => _account;
        public Models.Client? Client => _client;
        public string Description => Transaction.Description ?? string.Empty;
        public DateTime? TransactionDate => Transaction.TransactionDate;
        public decimal Amount => Transaction.Amount;
        public string TransactionStatus => Transaction.TransactionStatus ?? "Unknown";
        public Color StatusColor => TransactionStatus == "Completed" ? Color.FromArgb("#27AE60") : Color.FromArgb("#E74C3C");
    }
}