using BreakOut.Views;

namespace BreakOut;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(GamePage), typeof(GamePage));
        Routing.RegisterRoute(nameof(LevelSelectPage), typeof(LevelSelectPage));
        Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
    }
}