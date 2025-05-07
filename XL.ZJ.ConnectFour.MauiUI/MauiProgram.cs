using Microsoft.Extensions.Logging;
using XL.ZJ.ConnectFour.MauiUI.Services;
using XL.ZJ.ConnectFour.MauiUI.ViewModels;
using XL.ZJ.ConnectFour.MauiUI.Views;

namespace XL.ZJ.ConnectFour.MauiUI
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

            // Add HttpClient registration
            builder.Services.AddHttpClient();

            // Configure HttpClient for API and SignalR
            builder.Services.AddHttpClient<IGameService, SignalRGameService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7120/"); // API base address
            });

            // Register Services
            builder.Services.AddSingleton<IGameService, SignalRGameService>();

            // Register ViewModels
            builder.Services.AddTransient<GameVM>();

            // Register Pages
            builder.Services.AddTransient<MainGamePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}