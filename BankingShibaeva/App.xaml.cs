using BankingShibaeva.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;

namespace BankingShibaeva
{
    public partial class App : Application
    {
        public static IAuthService? AuthService { get; private set; }
        public static IDataService? DataService { get; private set; }

        public App()
        {
            InitializeComponent();

            // Получаем сервисы из DI контейнера
            var services = MauiProgram.CreateMauiApp().Services;

            AuthService = services.GetRequiredService<IAuthService>();
            DataService = services.GetRequiredService<IDataService>();

            // Получаем MainPage через DI
            var mainPage = services.GetRequiredService<MainPage>();
            MainPage = new NavigationPage(mainPage);
        }
    }
}