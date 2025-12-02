using BankingShibaeva.Models;
using BankingShibaeva.Services;
using BankingShibaeva.Pages;

namespace BankingShibaeva
{
    public partial class MainPage : ContentPage
    {
        private readonly IAuthService _authService;
        private readonly IDataService _dataService;

        public MainPage(IAuthService authService, IDataService dataService)
        {
            InitializeComponent();
            _authService = authService;
            _dataService = dataService;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var username = UsernameEntry.Text;
            var password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Ошибка", "Введите логин и пароль", "OK");
                return;
            }

            var user = _authService.Authenticate(username, password);

            if (user != null)
            {
                if (user.UserRole == "Admin")
                {
                    await Navigation.PushAsync(new AdminPage(_dataService));
                }
                else
                {
                    await Navigation.PushAsync(new Pages.UserPage(_authService, _dataService));
                }
            }
            else
            {
                await DisplayAlert("Ошибка", "Неверный логин или пароль", "OK");
            }
        }

        private void OnToggleRegisterClicked(object sender, EventArgs e)
        {
            RegisterForm.IsVisible = !RegisterForm.IsVisible;
            RegistrationResult.IsVisible = false;
            ToggleRegisterButton.Text = RegisterForm.IsVisible ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Зарегистрироваться";
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            var cardNumber = RegisterCardNumberEntry.Text;
            var phoneNumber = RegisterPhoneEntry.Text;
            var birthDate = RegisterBirthDatePicker.Date;
            var email = RegisterEmailEntry.Text;

            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16 ||
                string.IsNullOrWhiteSpace(phoneNumber) || birthDate == default)
            {
                await DisplayAlert("Ошибка", "Заполните все обязательные поля:\n- Номер карты (16 цифр)\n- Номер телефона\n- Дата рождения", "OK");
                return;
            }

            var model = new RegistrationModel
            {
                CardNumber = cardNumber,
                PhoneNumber = phoneNumber,
                BirthDate = DateOnly.FromDateTime(birthDate),
                Email = email
            };

            var result = _authService.Register(model);

            if (result.success)
            {
                RegistrationResult.IsVisible = true;
                ResultLabel.Text = "Регистрация успешна!";
                ResultLabel.TextColor = Color.FromArgb("#27AE60");
                UsernameLabel.Text = $"Логин: {result.username}";
                PasswordLabel.Text = $"Временный пароль: {result.password}";

                await DisplayAlert("Успех",
                    $"Регистрация прошла успешно!\n\nЛогин: {result.username}\nПароль: {result.password}\n\nСохраните эти данные!",
                    "OK");
            }
            else
            {
                await DisplayAlert("Ошибка",
                    "Регистрация не удалась. Попробуйте позже.",
                    "OK");
            }
        }
    }
}