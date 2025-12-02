using BankingShibaeva.Models;
using BankingShibaeva.Services;
using BankingShibaeva.Pages;

namespace BankingShibaeva.Pages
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

            WelcomeLabel.Text = $"Добро пожаловать, Анна!";

            var totalBalance = accounts.Sum(a => a.Balance ?? 0);
            TotalBalanceLabel.Text = totalBalance.ToString("C");
            AccountsTotalBalanceLabel.Text = totalBalance.ToString("C");

            AccountsView.ItemsSource = accounts.Select(a => new AccountVM(a)).ToList();
            CardsView.ItemsSource = cards.Select(c => new CardVM(c)).ToList();
            LoansView.ItemsSource = loans.Select(l => new LoanVM(l)).ToList();
            DepositsView.ItemsSource = deposits.Select(d => new DepositVM(d)).ToList();
            RecentTransactionsView.ItemsSource = transactions.Take(5);
        }

        // ========== ОБЩИЕ МЕТОДЫ ==========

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

        private void OnLoansClicked(object sender, EventArgs e)
        {
            CurrentPage = Children[3];
        }

        private async void OnAnalyticsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AnalyticsPage(_dataService, _clientId));
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Настройки", "Функция в разработке", "OK");
        }

        private async void OnAllTransactionsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Все транзакции", "Функция в разработке", "OK");
        }

        private async void OnNotificationsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Уведомления", "Функция в разработке", "OK");
        }

        // ========== СЧЕТА ==========

        private async void OnNewAccountClicked(object sender, EventArgs e)
        {
            var result = await DisplayAlert("Открытие счета",
                "Хотите открыть новый расчетный счет?", "Да", "Нет");

            if (result)
            {
                await DisplayAlert("Успех", "Заявка на открытие счета отправлена", "OK");
            }
        }

        private async void OnTopUpAccountClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is AccountVM account)
            {
                await Navigation.PushAsync(new TransferPage(_dataService, _clientId));
            }
        }

        private async void OnAccountDetailsClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is AccountVM account)
            {
                await DisplayAlert("Информация о счете",
                    $"Номер: {account.AccountNumber}\nТип: {account.AccountType}\nБаланс: {account.Balance:C}\nСтатус: {account.AccountStatus}\nВалюта: {account.Currency}",
                    "OK");
            }
        }

        // ========== КАРТЫ ==========

        private async void OnCardApplicationClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CardApplicationPage(_dataService, _clientId));
        }

        private async void OnBlockCardClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is CardVM card)
            {
                var result = await DisplayAlert("Блокировка карты",
                    $"Заблокировать карту {card.MaskedCardNumber}?", "Да", "Нет");

                if (result)
                {
                    await DisplayAlert("Успех", "Карта заблокирована", "OK");
                }
            }
        }

        private async void OnCardDetailsClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is CardVM card)
            {
                await DisplayAlert("Информация о карте",
                    $"Номер: {card.MaskedCardNumber}\nТип: {card.CardType}\nВладелец: {card.CardHolderName}\nДействует до: {card.ExpiryDate:MM/yy}\nСтатус: {card.CardStatus}\nЛимит: {card.DailyLimit:C} в день",
                    "OK");
            }
        }

        // ========== КРЕДИТЫ ==========

        private async void OnCreditApplicationClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreditApplicationPage(_dataService, _clientId));
        }

        private async void OnQuickCreditClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreditApplicationPage(_dataService, _clientId));
        }

        private async void OnPayLoanClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is LoanVM loan)
            {
                var result = await DisplayAlert("Оплата кредита",
                    $"Оплата кредита на сумму {loan.MonthlyPayment:C}", "Оплатить", "Отмена");

                if (result)
                {
                    await DisplayAlert("Успех", "Платеж выполнен", "OK");
                }
            }
        }

        private async void OnLoanDetailsClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is LoanVM loan)
            {
                await DisplayAlert("Информация о кредите",
                    $"Тип: {loan.LoanType}\nЦель: {loan.Purpose}\nСумма: {loan.LoanAmount:C}\nОстаток: {loan.RemainingAmount:C}\nСтавка: {loan.InterestRate}%\nЕжемесячный платеж: {loan.MonthlyPayment:C}\nСледующий платеж: {loan.NextPaymentDate:dd.MM.yyyy}",
                    "OK");
            }
        }

        private async void OnCalculateCreditClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CalcAmountEntry.Text) || string.IsNullOrWhiteSpace(CalcTermEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите сумму и срок кредита", "OK");
                return;
            }

            if (!decimal.TryParse(CalcAmountEntry.Text, out decimal amount) ||
                !int.TryParse(CalcTermEntry.Text, out int term))
            {
                await DisplayAlert("Ошибка", "Введите корректные числа", "OK");
                return;
            }

            decimal rate = 12.5m;
            decimal monthlyRate = rate / 100 / 12;
            decimal coefficient = (decimal)(Math.Pow((double)(1 + monthlyRate), term) * (double)monthlyRate) /
                                 (decimal)(Math.Pow((double)(1 + monthlyRate), term) - 1);

            decimal monthlyPayment = amount * coefficient;
            decimal totalPayment = monthlyPayment * term;
            decimal overpayment = totalPayment - amount;

            CalcResultLabel.Text = $"Ежемесячный платеж: {monthlyPayment:C}\n" +
                                  $"Общая выплата: {totalPayment:C}\n" +
                                  $"Переплата: {overpayment:C}";
        }

        // ========== ВКЛАДЫ ==========

        private async void OnOpenDepositClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Открытие вклада", "Функция в разработке", "OK");
        }

        private async void OnTopUpDepositClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is DepositVM deposit)
            {
                var result = await DisplayAlert("Пополнение вклада",
                    "Пополнить вклад?", "Да", "Нет");

                if (result)
                {
                    await DisplayAlert("Успех", "Вклад пополнен", "OK");
                }
            }
        }

        private async void OnDepositDetailsClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is DepositVM deposit)
            {
                await DisplayAlert("Информация о вкладе",
                    $"Тип: {deposit.DepositType}\nСумма: {deposit.DepositAmount:C}\nСтавка: {deposit.InterestRate}%\nСрок: {deposit.TermMonths} месяцев\nОткрыт: {deposit.StartDate:dd.MM.yyyy}\nДо: {deposit.MaturityDate:dd.MM.yyyy}\nКапитализация: {(deposit.Capitalization == true ? "Да" : "Нет")}",
                    "OK");
            }
        }
    }

    // ========== VIEWMODELS с primary constructors ==========

    public class AccountVM(Models.Account account)
    {
        public string AccountNumber => account.AccountNumber ?? "Не указан";
        public string AccountType => account.AccountType ?? "Не указан";
        public decimal? Balance => account.Balance;
        public string Currency => account.Currency ?? "RUB";
        public string AccountStatus => account.AccountStatus ?? "Неизвестен";
    }

    public class CardVM(Models.Card card)
    {
        public string CardNumber => card.CardNumber ?? "";
        public string MaskedCardNumber => card.CardNumber?.Length == 16 ?
            $"•••• •••• •••• {card.CardNumber.Substring(12, 4)}" : "Неизвестен";
        public string CardHolderName => card.CardHolderName ?? "Не указан";
        public DateOnly ExpiryDate => card.ExpiryDate;
        public string CardType => card.CardType ?? "Неизвестен";
        public string CardStatus => card.CardStatus ?? "Неизвестен";
        public decimal? DailyLimit => card.DailyLimit;
    }

    public class LoanVM(Models.Loan loan)
    {
        public string LoanType => loan.LoanType ?? "Неизвестен";
        public string Purpose => loan.Purpose ?? "Не указана";
        public decimal LoanAmount => loan.LoanAmount;
        public decimal RemainingAmount => loan.RemainingAmount;
        public decimal MonthlyPayment => loan.MonthlyPayment;
        public decimal InterestRate => loan.InterestRate;
        public string LoanStatus => loan.LoanStatus ?? "Неизвестен";

        public decimal PaidAmount => LoanAmount - RemainingAmount;
        public decimal TotalAmount => LoanAmount;
        public double RepaymentProgress => LoanAmount > 0 ? (double)(PaidAmount / LoanAmount) : 0;
        public DateOnly NextPaymentDate => DateOnly.FromDateTime(DateTime.Now.AddMonths(1));
    }

    public class DepositVM(Models.Deposit deposit)
    {
        public string DepositType => deposit.DepositType ?? "Неизвестен";
        public decimal DepositAmount => deposit.DepositAmount;
        public decimal InterestRate => deposit.InterestRate;
        public DateOnly StartDate => deposit.StartDate;
        public DateOnly MaturityDate => deposit.MaturityDate;
        public int TermMonths => deposit.TermMonths;
        public bool? Capitalization => deposit.Capitalization;
        public string DepositStatus => deposit.DepositStatus ?? "Неизвестен";

        public decimal EstimatedIncome => DepositAmount * InterestRate / 100 * TermMonths / 12;
        public double Progress => (DateTime.Now - StartDate.ToDateTime(TimeOnly.MinValue)).TotalDays /
                                 (MaturityDate.ToDateTime(TimeOnly.MinValue) - StartDate.ToDateTime(TimeOnly.MinValue)).TotalDays;
        public int DaysLeft => (MaturityDate.ToDateTime(TimeOnly.MinValue) - DateTime.Now).Days;
    }
}