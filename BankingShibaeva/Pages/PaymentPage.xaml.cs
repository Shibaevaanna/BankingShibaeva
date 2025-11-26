using BankingShibaeva.Models;
using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class PaymentPage : ContentPage
    {
        private readonly IDataService _dataService;
        private readonly int _clientId;
        private List<Account> _userAccounts;

        public PaymentPage(IDataService dataService, int clientId)
        {
            InitializeComponent();
            _dataService = dataService;
            _clientId = clientId;
            LoadAccounts();
            SetupEventHandlers();
        }

        private void LoadAccounts()
        {
            _userAccounts = _dataService.GetUserAccounts(_clientId);
            AccountPicker.ItemsSource = _userAccounts;
        }

        private void SetupEventHandlers()
        {
            ServiceTypePicker.SelectedIndexChanged += OnServiceTypeChanged;
            AccountPicker.SelectedIndexChanged += OnAccountSelected;
        }

        private void OnServiceTypeChanged(object sender, EventArgs e)
        {
            // Скрываем все поля
            UtilityFields.IsVisible = false;
            MobileFields.IsVisible = false;
            InternetFields.IsVisible = false;

            // Показываем соответствующие поля
            switch (ServiceTypePicker.SelectedItem as string)
            {
                case "Коммунальные услуги":
                    UtilityFields.IsVisible = true;
                    break;
                case "Мобильная связь":
                    MobileFields.IsVisible = true;
                    break;
                case "Интернет":
                    InternetFields.IsVisible = true;
                    break;
            }
        }

        private void OnAccountSelected(object sender, EventArgs e)
        {
            if (AccountPicker.SelectedItem is Account selectedAccount)
            {
                AccountBalance.Text = $"Баланс: {selectedAccount.Balance:C}";
            }
        }

        private void OnTemplatePaymentClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            ServiceTypePicker.SelectedItem = button.Text;
        }

        private async void OnPayClicked(object sender, EventArgs e)
        {
            if (AccountPicker.SelectedItem is not Account selectedAccount)
            {
                await DisplayAlert("Ошибка", "Выберите счет для оплаты", "OK");
                return;
            }

            if (!decimal.TryParse(AmountEntry.Text, out decimal amount) || amount <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректную сумму", "OK");
                return;
            }

            if (selectedAccount.Balance < amount)
            {
                await DisplayAlert("Ошибка", "Недостаточно средств на счете", "OK");
                return;
            }

            string recipientAccount = "";
            string description = $"{ServiceTypePicker.SelectedItem}";

            // Формируем описание в зависимости от типа услуги
            switch (ServiceTypePicker.SelectedItem as string)
            {
                case "Коммунальные услуги":
                    if (string.IsNullOrWhiteSpace(UtilityAccountEntry.Text))
                    {
                        await DisplayAlert("Ошибка", "Введите лицевой счет", "OK");
                        return;
                    }
                    recipientAccount = UtilityAccountEntry.Text;
                    description += $", ЛС: {UtilityAccountEntry.Text}";
                    break;
                case "Мобильная связь":
                    if (string.IsNullOrWhiteSpace(PhoneNumberEntry.Text))
                    {
                        await DisplayAlert("Ошибка", "Введите номер телефона", "OK");
                        return;
                    }
                    recipientAccount = PhoneNumberEntry.Text;
                    description += $", Телефон: {PhoneNumberEntry.Text}";
                    break;
                case "Интернет":
                    if (string.IsNullOrWhiteSpace(InternetAccountEntry.Text))
                    {
                        await DisplayAlert("Ошибка", "Введите лицевой счет", "OK");
                        return;
                    }
                    recipientAccount = InternetAccountEntry.Text;
                    description += $", ЛС: {InternetAccountEntry.Text}";
                    break;
            }

            var result = _dataService.MakePayment(selectedAccount.AccountId, recipientAccount, amount, description);

            if (result)
            {
                await DisplayAlert("Успех", "Платеж выполнен успешно", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Ошибка", "Ошибка при выполнении платежа", "OK");
            }
        }
    }
}