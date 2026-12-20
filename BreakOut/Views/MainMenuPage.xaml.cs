using BreakOut.Services;

namespace BreakOut.Views;

public partial class MainMenuPage : ContentPage
{
    private readonly ProgressService _progress;
    private bool _notifiedFail;
    private readonly SettingsService _settings;

    public MainMenuPage(ProgressService progress, SettingsService settings)
    {
        InitializeComponent();
        _progress = progress;
        _settings = settings;
        MenuPlayButton.Clicked += StartGame;
        MenuLevelsButton.Clicked += SelectLevel;
        MenuSettingsButton.Clicked += OpenSettings;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadContent();
    }

    private async void StartGame(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(GamePage));
    }

    private async void SelectLevel(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LevelSelectPage));
    }

    private async void OpenSettings(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }

    private async Task LoadContent()
    {
        await _settings.LoadAsync();
        _settings.ApplyTheme();
        await _progress.LoadAsync();

        HighScoreLabel.Text = $"High Score: {_progress.Data.HighScore}";

        if ((_progress.LoadWasCorrupt || _settings.LoadWasCorrupt) && !_notifiedFail)
        {
            _notifiedFail = true;
            if (_progress.LoadWasCorrupt && _settings.LoadWasCorrupt)
                await DisplayAlertAsync("Warning!",
                    "The save file and settings were corrupted! Progress was reset, settings set to default :( !",
                    "OK");
            else if (_progress.LoadWasCorrupt)
                await DisplayAlertAsync("Warning!",
                    "The save file was corrupted! Progress was reset :( !",
                    "OK");
            else
                await DisplayAlertAsync("Warning!",
                    "The settings file was corrupted! Settings set to default :( !",
                    "OK");
        }
    }
}