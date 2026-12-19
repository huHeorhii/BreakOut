using BreakOut.Game;
using BreakOut.Models;
using BreakOut.Services;

namespace BreakOut.Views;

public partial class LevelSelectPage : ContentPage
{
    private readonly ProgressService _progress;

    public LevelSelectPage(ProgressService progress)
    {
        InitializeComponent();
        _progress = progress;
        BackButton.Clicked += ExitToMenu;
        LevelSelectView.SelectionMode = SelectionMode.Single;
        LevelSelectView.SelectionChanged += OnLevelSelectionChanged;
    }

    private async void ExitToMenu(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        List<LevelSelectItem> levelSelections = new();
        for (int i = 0; i < LevelFactory.LevelCount; i++)
        {
            var levelStatus = _progress.GetLevel(i);
            levelSelections.Add(new LevelSelectItem
            {
                LevelIndex = i,
                LevelName = LevelFactory.GetLevel(i).Name,
                BestScore = levelStatus.BestScore,
                IsUnlocked = _progress.IsUnlocked(i),
                IsCompleted = levelStatus.Completed
            });
        }

        LevelSelectView.ItemsSource = levelSelections;
    }

    private async void OnLevelSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0) return;

        if (e.CurrentSelection[0] is not LevelSelectItem item) return;
        LevelSelectView.SelectedItem = null;

        if (!item.IsUnlocked) return;

        var chosenLevel = new Dictionary<string, object> { { GamePage.QueryKey, item.LevelIndex } };

        await Shell.Current.GoToAsync(nameof(GamePage),  chosenLevel);
    }
}