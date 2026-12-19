using BreakOut.Views;

namespace BreakOut;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("GamePage", typeof(GamePage));
        Routing.RegisterRoute("LevelSelectPage", typeof(LevelSelectPage));
    }
}