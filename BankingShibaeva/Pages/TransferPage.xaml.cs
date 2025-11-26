using BankingShibaeva.Models;
using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class TransferPage : ContentPage
    {
        private readonly IDataService _dataService;
        private readonly int _clientId;
        private List<Account> _userAccounts;

        public TransferPage(IDataService dataService, int clientId)
        {
            InitializeComponent();
            _dataService = dataService;
            _clientId = clientId;
            LoadAccounts();
            LoadRecentTransfers();
        }

        private void LoadAccounts()
        {
            _userAccounts = _dataService.GetUserAccounts(_clientId);
            FromAccountPicker.ItemsSource = _userAccounts;
            ToAccountPicker.ItemsSource = _dataService.GetAllAccounts()
                .Where(a => a.ClientId != _clientId)
                .ToList();
        }

        private void LoadRecentTransfers()
        {
            var transfers = _dataService.GetAllTransactions()
                .Where(t => t.TransactionTypeId == 3 && _userAccounts.Any(a => a.AccountId == t.AccountId))
                .Take(5)
                .ToList();
            RecentTransfersView.ItemsSource = transfers;
        }

        private void OnFromAccountPickerSelected(object sender, EventArgs e)
        {
            if (FromAccountPicker.SelectedItem is Account selectedAccount)
            {
                FromAccountBalance.Text = $"Баланс: {selectedAccount.Balance:C}";
                AvailableBalanceLabel.Text = $"Доступно: {selectedAccount.Balance:C}";
            }
        }

        private async void OnTransferClicked(object sender, EventArgs e)
        {
            if (FromAccountPicker.SelectedItem is not Account fromAccount ||
                ToAccountPicker.SelectedItem is not Account toAccount)
            {
                await DisplayAlert("Ошибка", "Выберите счета отправителя и получателя", "OK");
                return;
            }

            if (!decimal.TryParse(AmountEntry.Text, out decimal amount) || amount <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректную сумму", "OK");
                return;
            }

            if (fromAccount.Balance < amount)
            {
                await DisplayAlert("Ошибка", "Недостаточно средств на счете", "OK");
                return;
            }

            var description = string.IsNullOrWhiteSpace(DescriptionEntry.Text)
                ? "Перевод между счетами"
                : DescriptionEntry.Text;

            var result = _dataService.MakeTransfer(fromAccount.AccountId, toAccount.AccountId, amount, description);

            if (result)
            {
                await DisplayAlert("Успех", "Перевод выполнен успешно", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Ошибка", "Ошибка при выполнении перевода", "OK");
            }
        }
    }
}