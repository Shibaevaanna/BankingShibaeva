using BankingShibaeva.Models;
using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class AdminPage : TabbedPage
    {
        private readonly IDataService _dataService;
        private List<Client> _allClients;
        private List<Account> _allAccounts;
        private List<Transaction> _allTransactions;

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
            var clientViewModels = _allClients.Select(c => new ClientViewModel(c)).ToList();
            ClientsView.ItemsSource = clientViewModels;

            TotalClientsLabel.Text = _allClients.Count.ToString();
            ActiveClientsLabel.Text = _allClients.Count(c => c.ClientStatus == "Active").ToString();
            NewClientsLabel.Text = _allClients.Count(c => c.RegistrationDate >= DateTime.Now.AddMonths(-1)).ToString();
        }

        private void LoadAccountsTab()
        {
            var accountViewModels = _allAccounts.Select(a => new AccountViewModel(a, _allClients)).ToList();
            AccountsView.ItemsSource = accountViewModels;

            TotalAccountsLabel.Text = _allAccounts.Count.ToString();
            TotalBalanceLabel.Text = _allAccounts.Sum(a => a.Balance ?? 0).ToString("C");
        }

        private void LoadTransactionsTab()
        {
            var transactionViewModels = _allTransactions.Select(t => new TransactionViewModel(t, _allAccounts, _allClients)).ToList();
            TransactionsView.ItemsSource = transactionViewModels;

            TotalTurnoverLabel.Text = _allTransactions.Sum(t => Math.Abs(t.Amount)).ToString("C");
            TransactionsCountLabel.Text = _allTransactions.Count.ToString();
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = e.NewTextValue?.ToLower() ?? "";
            var filteredClients = _allClients.Where(c =>
                c.FullName.ToLower().Contains(searchText) ||
                c.Email.ToLower().Contains(searchText) ||
                c.PhoneNumber.Contains(searchText)
            ).Select(c => new ClientViewModel(c)).ToList();

            ClientsView.ItemsSource = filteredClients;
        }

        private async void OnClientDetailsClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var client = button.BindingContext as ClientViewModel;

            await DisplayAlert("Информация о клиенте",
                $"Имя: {client.FullName}\nEmail: {client.Email}\nТелефон: {client.PhoneNumber}\nСтатус: {client.ClientStatus}\nДата регистрации: {client.RegistrationDate:dd.MM.yyyy}",
                "OK");
        }

        private async void OnBlockClientClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var client = button.BindingContext as ClientViewModel;

            var action = await DisplayActionSheet($"Клиент: {client.FullName}", "Отмена", null,
                client.ClientStatus == "Active" ? "Заблокировать" : "Разблокировать",
                "Сбросить пароль",
                "Просмотреть операции");

            // Здесь будет логика обработки действий администратора
            await DisplayAlert("Информация", $"Выбрано действие: {action}", "OK");
        }

        private void OnApplyFiltersClicked(object sender, EventArgs e)
        {
            // Применение фильтров для транзакций
            LoadTransactionsTab();
        }
    }

    // ViewModel для клиентов
    public class ClientViewModel
    {
        public Client Client { get; set; }
        public string FullName => $"{Client.LastName} {Client.FirstName} {Client.Patronymic}";
        public string Email => Client.Email;
        public string PhoneNumber => Client.PhoneNumber;
        public DateTime? RegistrationDate => Client.RegistrationDate;
        public string ClientStatus => Client.ClientStatus;
        public Color StatusColor => ClientStatus == "Active" ? Color.FromArgb("#27AE60") : Color.FromArgb("#E74C3C");
        public string BlockButtonText => ClientStatus == "Active" ? "Заблокировать" : "Разблокировать";
        public Color BlockButtonColor => ClientStatus == "Active" ? Color.FromArgb("#E74C3C") : Color.FromArgb("#27AE60");

        public ClientViewModel(Client client)
        {
            Client = client;
        }
    }

    // ViewModel для счетов
    public class AccountViewModel
    {
        public Account Account { get; set; }
        public Client Client { get; set; }
        public string AccountNumber => Account.AccountNumber;
        public decimal? Balance => Account.Balance;
        public string AccountType => Account.AccountType;
        public string AccountStatus => Account.AccountStatus;
        public Color StatusColor => AccountStatus == "Active" ? Color.FromArgb("#27AE60") : Color.FromArgb("#E74C3C");

        public AccountViewModel(Account account, List<Client> clients)
        {
            Account = account;
            Client = clients.FirstOrDefault(c => c.ClientId == account.ClientId);
        }
    }

    // ViewModel для транзакций
    public class TransactionViewModel
    {
        public Transaction Transaction { get; set; }
        public Account Account { get; set; }
        public Client Client { get; set; }
        public string Description => Transaction.Description;
        public DateTime? TransactionDate => Transaction.TransactionDate;
        public decimal Amount => Transaction.Amount;
        public string TransactionStatus => Transaction.TransactionStatus;
        public Color StatusColor => TransactionStatus == "Completed" ? Color.FromArgb("#27AE60") : Color.FromArgb("#E74C3C");

        public TransactionViewModel(Transaction transaction, List<Account> accounts, List<Client> clients)
        {
            Transaction = transaction;
            Account = accounts.FirstOrDefault(a => a.AccountId == transaction.AccountId);
            Client = clients.FirstOrDefault(c => c.ClientId == Account?.ClientId);
        }
    }
}