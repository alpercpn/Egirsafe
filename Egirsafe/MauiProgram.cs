using CommunityToolkit.Maui;
using Egirsafe.Services;
using Egirsafe.ViewModels;
using Egirsafe.Views;
using Microsoft.Extensions.Logging;

namespace Egirsafe;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<ILocationService, LocationService>();
        builder.Services.AddSingleton<IGamificationService, GamificationService>();
        builder.Services.AddSingleton<ICheckInService, CheckInService>();
        builder.Services.AddSingleton<IWasteService, WasteService>();
        builder.Services.AddSingleton<ISeedService, SeedService>();
        builder.Services.AddSingleton<IWheelService, WheelService>();

        // ViewModels
        builder.Services.AddTransient<MainPageViewModel>();
        builder.Services.AddTransient<MapPageViewModel>();
        builder.Services.AddTransient<WasteCollectionPageViewModel>();
        builder.Services.AddTransient<PassportPageViewModel>();
        builder.Services.AddTransient<StorePageViewModel>();
        builder.Services.AddTransient<ProfilePageViewModel>();
        builder.Services.AddTransient<GamePageViewModel>();
        builder.Services.AddTransient<WheelPageViewModel>();

        // Pages
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<MapPage>();
        builder.Services.AddTransient<WasteCollectionPage>();
        builder.Services.AddTransient<PassportPage>();
        builder.Services.AddTransient<StorePage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<GamePage>();
        builder.Services.AddTransient<WheelPage>();

        // Shell
        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
