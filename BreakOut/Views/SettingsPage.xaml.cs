using BreakOut.Models;
using BreakOut.Services;

namespace BreakOut.Views;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsService _settings;

    private Difficulty _savedDifficulty;
    private AppTheme _savedTheme;
    private RegisteredColors _savedPaddleColor;
    private bool _savedHaptics;

    public SettingsPage(SettingsService settings)
    {
        InitializeComponent();
        BackButton.Clicked += ExitToMenu;
        RevertButton.Clicked += OnRevertPressed;
        SaveButton.Clicked += OnSavePressed;

        _settings = settings;
        InitializeOptions();
        InitializeOptionEvents();
        StashCurrentSettings();
    }

    private void StashCurrentSettings()
    {
        _savedDifficulty = _settings.CurrentSettings.Difficulty;
        _savedTheme = _settings.CurrentSettings.Theme;
        _savedPaddleColor = _settings.CurrentSettings.PaddleColour;
        _savedHaptics = _settings.CurrentSettings.VibrationEnabled;
    }

    private void InitializeOptionEvents()
    {
        DifficultyPicker.SelectedIndexChanged += OnDifficultyChanged;
        ThemePicker.SelectedIndexChanged += OnThemeChanged;
        PaddleColourPicker.SelectedIndexChanged += OnColourChanged;
        HapticsSwitch.Toggled += OnHapticsChanged;
    }

    private void OnDifficultyChanged(object? sender, EventArgs e)
    {
        if (DifficultyPicker.SelectedIndex == -1) return;

        UnsavedChangesLabel.IsVisible = true;
        _settings.CurrentSettings.Difficulty = (Difficulty)DifficultyPicker.SelectedIndex;
    }

    private void OnThemeChanged(object? sender, EventArgs e)
    {
        if (ThemePicker.SelectedIndex == -1) return;

        UnsavedChangesLabel.IsVisible = true;
        _settings.CurrentSettings.Theme = (AppTheme)ThemePicker.SelectedIndex;
        _settings.ApplyTheme();
    }

    private void OnColourChanged(object? sender, EventArgs e)
    {
        if (PaddleColourPicker.SelectedIndex == -1) return;

        UnsavedChangesLabel.IsVisible = true;
        _settings.CurrentSettings.PaddleColour = (RegisteredColors)PaddleColourPicker.SelectedIndex;
    }

    private void OnHapticsChanged(object? sender, ToggledEventArgs e)
    {
        UnsavedChangesLabel.IsVisible = true;
        _settings.CurrentSettings.VibrationEnabled = e.Value;
    }

    private void InitializeOptions()
    {
        foreach (var difficulty in Enum.GetValues<Difficulty>())
            DifficultyPicker.Items.Add(difficulty.ToString());

        foreach (var theme in Enum.GetValues<AppTheme>())
        {
            switch (theme)
            {
                case AppTheme.Unspecified:
                    ThemePicker.Items.Add("System");
                    break;

                default:
                    ThemePicker.Items.Add(theme.ToString());
                    break;
            }
        }

        foreach (var color in Enum.GetValues<RegisteredColors>())
            PaddleColourPicker.Items.Add(color.ToString());

        HapticsSetting.IsEnabled = HapticFeedback.Default.IsSupported;

        SetInputToSaved();
    }

    private void SetInputToSaved()
    {
        DifficultyPicker.SelectedIndex = (int)_settings.CurrentSettings.Difficulty;
        ThemePicker.SelectedIndex = (int)_settings.CurrentSettings.Theme;
        PaddleColourPicker.SelectedIndex = (int)_settings.CurrentSettings.PaddleColour;
        HapticsSwitch.IsToggled = _settings.CurrentSettings.VibrationEnabled && HapticFeedback.Default.IsSupported;

        UnsavedChangesLabel.IsVisible = false;
    }

    private async void ExitToMenu(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnRevertPressed(object? sender, EventArgs e)
    {
        Revert();
    }

    private void Revert()
    {
        _settings.CurrentSettings.Difficulty = _savedDifficulty;
        _settings.CurrentSettings.Theme = _savedTheme;
        _settings.CurrentSettings.PaddleColour = _savedPaddleColor;
        _settings.CurrentSettings.VibrationEnabled = _savedHaptics;
        _settings.ApplyTheme();
        SetInputToSaved();
    }

    private async void OnSavePressed(object? sender, EventArgs e)
    {
        StashCurrentSettings();
        var result = await _settings.SaveAsync();
        if (!result)
            await DisplayAlertAsync("Error!", "Unable to save settings!", "OK");
        else
            UnsavedChangesLabel.IsVisible = false;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Revert();
    }
}