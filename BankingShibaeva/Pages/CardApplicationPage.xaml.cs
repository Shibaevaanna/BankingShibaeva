using BankingShibaeva.Services;

namespace BankingShibaeva.Pages
{
    public partial class CardApplicationPage : ContentPage
    {
        private readonly IDataService _dataService;
        private readonly int _clientId;

        public CardApplicationPage(IDataService dataService, int clientId)
        {
            InitializeComponent();
            _dataService = dataService;
            _clientId = clientId;

            CardTypePicker.SelectedIndex = 0;
            CurrencyPicker.SelectedIndex = 0;
            UpdateFees();

            CardTypePicker.SelectedIndexChanged += OnCardTypeChanged;
        }

        private void OnCardTypeChanged(object sender, EventArgs e)
        {
            UpdateFees();
        }

        private void UpdateFees()
        {
            var cardType = CardTypePicker.SelectedItem as string;

            switch (cardType)
            {
                case "Дебетовая":
                    AnnualFeeLabel.Text = "0 ₽";
                    IssueFeeLabel.Text = "0 ₽";
                    break;
                case "Кредитная":
                    AnnualFeeLabel.Text = "1 200 ₽";
                    IssueFeeLabel.Text = "0 ₽";
                    break;
                case "Премиальная":
                    AnnualFeeLabel.Text = "5 000 ₽";
                    IssueFeeLabel.Text = "500 ₽";
                    break;
                case "Молодежная":
                    AnnualFeeLabel.Text = "0 ₽";
                    IssueFeeLabel.Text = "0 ₽";
                    break;
            }
        }

        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            var cardType = CardTypePicker.SelectedItem as string;
            var currency = CurrencyPicker.SelectedItem as string;
            var cardName = CardNameEntry.Text;

            if (string.IsNullOrWhiteSpace(cardName))
            {
                await DisplayAlert("Ошибка", "Введите имя на карте", "OK");
                return;
            }

            // Формируем описание дополнительных услуг
            string services = "";
            if (SmsNotificationCheck.IsChecked) services += "SMS-уведомления, ";
            if (InsuranceCheck.IsChecked) services += "Страхование, ";
            if (CashbackCheck.IsChecked) services += "Кэшбек 1%";

            if (services.EndsWith(", "))
                services = services[..^2];

            bool success = true; // Заглушка

            if (success)
            {
                await DisplayAlert("Успех",
                    $"Заявка на карту подана успешно!\n\nТип карты: {cardType}\nВалюта: {currency}\nИмя на карте: {cardName}\n\nДополнительные услуги: {services}\n\nКарта будет готова через 7-14 рабочих дней.",
                    "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Ошибка", "Не удалось подать заявку. Попробуйте позже.", "OK");
            }
        }
    }
}