using System.Diagnostics;
using BreakOut.Models;
using BreakOut.Services;

namespace BreakOut.Views;

public partial class MainMenuPage : ContentPage
{
    private readonly ProgressService _progress;
    private bool _notifiedFail;

    public MainMenuPage(ProgressService progress)
    {
        InitializeComponent();
        _progress = progress;
        MenuPlayButton.Clicked += StartGame;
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

    private async Task LoadContent()
    {
        await _progress.LoadAsync();

        HighScoreLabel.Text = $"High Score: {_progress.Data.HighScore}";
        
        if (_progress.LoadWasCorrupt && !_notifiedFail)
        {
            _notifiedFail = true;
            await DisplayAlertAsync("Warning!", "The save file was corrupted! Progress was reset :( !", "OK");
        }
    }
}