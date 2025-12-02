using BankingShibaeva.Services;
using BankingShibaeva.Converters;
using Microsoft.Extensions.DependencyInjection;

namespace BankingShibaeva
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Регистрация сервисов
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IDataService, DataService>();

            // Регистрация страниц (без добавления Pages. если их нет)
            builder.Services.AddTransient<MainPage>();
            // Уберите UserPage, если его действительно нет
            // builder.Services.AddTransient<UserPage>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<TransferPage>();
            builder.Services.AddTransient<PaymentPage>();
            builder.Services.AddTransient<AnalyticsPage>();

            // Регистрация конвертеров
            builder.Services.AddSingleton<AmountToColorConverter>();
            builder.Services.AddSingleton<CardNumberConverter>();
            builder.Services.AddSingleton<PercentageConverter>();

            return builder.Build();
        }
    }
}