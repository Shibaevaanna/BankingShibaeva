using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class CreditApplicationPage : ContentPage
    {
        private readonly IDataService _dataService;
        private readonly int _clientId;
        private decimal _interestRate = 12.5m;

        public CreditApplicationPage(IDataService dataService, int clientId)
        {
            InitializeComponent();
            _dataService = dataService;
            _clientId = clientId;

            CreditTypePicker.SelectedIndex = 0;
            CalculatePayment();

            AmountEntry.TextChanged += OnAmountEntryChanged;
            TermEntry.TextChanged += OnTermEntryChanged;
            CreditTypePicker.SelectedIndexChanged += OnCreditTypeChanged;
        }

        private void OnAmountSliderChanged(object sender, ValueChangedEventArgs e)
        {
            AmountEntry.Text = ((int)e.NewValue).ToString();
            CalculatePayment();
        }

        private void OnTermSliderChanged(object sender, ValueChangedEventArgs e)
        {
            TermEntry.Text = ((int)e.NewValue).ToString();
            CalculatePayment();
        }

        private void OnAmountEntryChanged(object sender, TextChangedEventArgs e)
        {
            if (decimal.TryParse(AmountEntry.Text, out decimal amount) && amount >= 10000 && amount <= 5000000)
            {
                AmountSlider.Value = (double)amount;
                AmountLabel.Text = amount.ToString("N0") + " ₽";
                CalculatePayment();
            }
        }

        private void OnTermEntryChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(TermEntry.Text, out int term) && term >= 6 && term <= 240)
            {
                TermSlider.Value = term;
                TermLabel.Text = $"{term} месяцев";
                CalculatePayment();
            }
        }

        private void OnCreditTypeChanged(object sender, EventArgs e)
        {
            // Устанавливаем разные процентные ставки в зависимости от типа кредита
            _interestRate = CreditTypePicker.SelectedIndex switch
            {
                0 => 12.5m,   // Потребительский
                1 => 7.5m,    // Ипотечный
                2 => 9.0m,    // Автокредит
                3 => 6.5m,    // Образование
                _ => 12.5m
            };

            InterestRateLabel.Text = $"{_interestRate}%";
            CalculatePayment();
        }

        private void CalculatePayment()
        {
            if (!decimal.TryParse(AmountEntry.Text, out decimal amount) ||
                !int.TryParse(TermEntry.Text, out int term))
                return;

            // Простая формула аннуитетного платежа
            decimal monthlyRate = _interestRate / 100 / 12;
            decimal coefficient = (decimal)(Math.Pow((double)(1 + monthlyRate), term) * (double)monthlyRate) /
                                 (decimal)(Math.Pow((double)(1 + monthlyRate), term) - 1);

            decimal monthlyPayment = amount * coefficient;
            decimal totalPayment = monthlyPayment * term;
            decimal overpayment = totalPayment - amount;

            MonthlyPaymentLabel.Text = monthlyPayment.ToString("N0") + " ₽";
            TotalPaymentLabel.Text = totalPayment.ToString("N0") + " ₽";
            OverpaymentLabel.Text = overpayment.ToString("N0") + " ₽";
        }

        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            if (!decimal.TryParse(AmountEntry.Text, out decimal amount) || amount < 10000)
            {
                await DisplayAlert("Ошибка", "Введите корректную сумму кредита (от 10 000 ₽)", "OK");
                return;
            }

            if (!int.TryParse(TermEntry.Text, out int term) || term < 6)
            {
                await DisplayAlert("Ошибка", "Введите корректный срок кредита (от 6 месяцев)", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(PurposeEditor.Text))
            {
                await DisplayAlert("Ошибка", "Укажите цель кредита", "OK");
                return;
            }

            var creditType = CreditTypePicker.SelectedItem as string;

            bool success = true; // Заглушка

            if (success)
            {
                await DisplayAlert("Успех",
                    $"Заявка на кредит подана успешно!\n\nТип: {creditType}\nСумма: {amount:N0} ₽\nСрок: {term} месяцев\n\nС вами свяжется менеджер банка в течение 1-3 рабочих дней.",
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