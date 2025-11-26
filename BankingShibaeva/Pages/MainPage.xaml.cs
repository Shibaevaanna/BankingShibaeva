using BankingShibaeva.Models;
using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class MainPage : ContentPage
    {
        private readonly IAuthService _authService;

        public MainPage(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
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
                    await Navigation.PushAsync(new AdminPage());
                }
                else
                {
                    await Navigation.PushAsync(new UserPage());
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
            ToggleRegisterButton.Text = RegisterForm.IsVisible ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Зарегистрироваться";
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            var username = RegisterUsernameEntry.Text;
            var password = RegisterPasswordEntry.Text;
            var email = RegisterEmailEntry.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                await DisplayAlert("Ошибка", "Заполните все поля", "OK");
                return;
            }

            var newUser = new User
            {
                Username = username,
                PasswordHash = password,
                Email = email,
                UserRole = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            if (_authService.Register(newUser))
            {
                await DisplayAlert("Успех", "Регистрация прошла успешно", "OK");
                OnToggleRegisterClicked(sender, e);
            }
            else
            {
                await DisplayAlert("Ошибка", "Пользователь с таким логином уже существует", "OK");
            }
        }
    }
}