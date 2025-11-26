using BankingShibaeva.Services;

namespace BankingShibaeva
{
    public partial class App : Application
    {
        public static IAuthService? AuthService { get; private set; }
        public static IDataService? DataService { get; private set; }

        public App()
        {
            InitializeComponent();

            // Инициализация сервисов
            AuthService = new AuthService();
            DataService = new DataService();

            MainPage = new NavigationPage(new MainPage(AuthService!));
        }
    }
}