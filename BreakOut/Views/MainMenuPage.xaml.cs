namespace BreakOut.Views;

public partial class MainMenuPage : ContentPage
{
    public MainMenuPage()
    {
        InitializeComponent();
        MenuPlayButton.Clicked += StartGame;
    }
    
    private async void StartGame(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(GamePage));
    }
}