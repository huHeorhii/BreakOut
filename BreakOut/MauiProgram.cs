using BreakOut.Services;
using BreakOut.Views;
using Microsoft.Extensions.Logging;

namespace BreakOut;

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

        builder.Services.AddSingleton<StorageService>();
        builder.Services.AddSingleton<ProgressService>();
        builder.Services.AddSingleton<SettingsService>();
        builder.Services.AddSingleton<ImageService>();
        builder.Services.AddTransient<GamePage>();
        builder.Services.AddTransient<MainMenuPage>();
        builder.Services.AddTransient<LevelSelectPage>();
        builder.Services.AddTransient<SettingsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}