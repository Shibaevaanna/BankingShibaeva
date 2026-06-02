using BankingShibaeva.Models;
using BankingShibaeva.Services;
using BankingShibaeva.Pages;
using Microsoft.Maui.Controls;
using System;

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

        // Вход в систему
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

        // Переключение между входом и регистрацией
        private void OnToggleRegisterClicked(object sender, EventArgs e)
        {
            RegisterForm.IsVisible = !RegisterForm.IsVisible;
            RegistrationResult.IsVisible = false;
            ToggleRegisterButton.Text = RegisterForm.IsVisible ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Зарегистрироваться";
        }

        // Показать текст согласия на обработку персональных данных
        private async void OnShowConsentClicked(object sender, EventArgs e)
        {
            string consentText =
                "СОГЛАСИЕ НА ОБРАБОТКУ ПЕРСОНАЛЬНЫХ ДАННЫХ\n\n" +
                "Я, как субъект персональных данных, даю согласие ООО «Банк» (Оператор) " +
                "на автоматизированную и неавтоматизированную обработку моих персональных данных, " +
                "включая: фамилию, имя, отчество, паспортные данные, номер телефона, адрес электронной почты, " +
                "номер банковской карты, дату рождения и иные данные, предоставленные при регистрации.\n\n" +
                "Цель обработки: предоставление банковских услуг, идентификация клиента, " +
                "обработка платежей, информирование о продуктах банка.\n\n" +
                "Согласие действует до момента его отзыва в письменной форме. " +
                "Я ознакомлен с правами субъекта персональных данных, предусмотренными Федеральным законом от 27.07.2006 № 152-ФЗ.";

            await DisplayAlert("Согласие на обработку персональных данных", consentText, "OK");
        }

        // Регистрация нового пользователя
        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            // 1. Проверка согласия на обработку ПД
            if (!ConsentCheckBox.IsChecked)
            {
                await DisplayAlert("Ошибка",
                    "Для регистрации необходимо дать согласие на обработку персональных данных",
                    "OK");
                return;
            }

            // 2. Получение данных из полей
            var cardNumber = RegisterCardNumberEntry.Text;
            var phoneNumber = RegisterPhoneEntry.Text;
            var birthDate = RegisterBirthDatePicker.Date;
            var email = RegisterEmailEntry.Text;

            // 3. Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16 ||
                string.IsNullOrWhiteSpace(phoneNumber) || birthDate == default)
            {
                await DisplayAlert("Ошибка",
                    "Заполните все обязательные поля:\n- Номер карты (16 цифр)\n- Номер телефона\n- Дата рождения",
                    "OK");
                return;
            }

            // 4. Подготовка модели и вызов сервиса регистрации
            var model = new RegistrationModel
            {
                CardNumber = cardNumber,
                PhoneNumber = phoneNumber,
                BirthDate = DateOnly.FromDateTime(birthDate),
                Email = email
            };

            var result = _authService.Register(model);

            // 5. Обработка результата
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