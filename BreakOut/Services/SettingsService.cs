using BreakOut.Models;

namespace BreakOut.Services;

public class SettingsService
{
    private const string Filename = "settings.json";
    private const int CurrentVersion = 1;
    private readonly StorageService _storage;

    public SettingsService(StorageService storage)
    {
        _storage = storage;
    }

    public GameSettings CurrentSettings { get; private set; } = new();
    public bool IsLoaded { get; private set; }
    public bool LoadWasCorrupt { get; private set; }

    public async Task LoadAsync()
    {
        if (IsLoaded) return;

        var fSettings = await _storage.LoadAsync<GameSettings>(Filename);
        LoadWasCorrupt = _storage.LastLoadWasCorrupt;

        CurrentSettings.Version = CurrentVersion;

        if (!Enum.IsDefined(typeof(Difficulty), fSettings.Difficulty))
            fSettings.Difficulty = Difficulty.Normal;

        if (!Enum.IsDefined(typeof(AppTheme), fSettings.Theme))
            fSettings.Theme = AppTheme.Unspecified;

        if (!Enum.IsDefined(typeof(RegisteredColors), fSettings.PaddleColour))
            fSettings.PaddleColour = RegisteredColors.Pink;

        if (!ImageService.IsValidImageFile(fSettings.PaddleImageFile))
            fSettings.PaddleImageFile = null;

        CurrentSettings.Difficulty = fSettings.Difficulty;
        CurrentSettings.Theme = fSettings.Theme;
        CurrentSettings.PaddleColour = fSettings.PaddleColour;
        CurrentSettings.PaddleImageFile = fSettings.PaddleImageFile;

        CurrentSettings.VibrationEnabled = fSettings.VibrationEnabled;

        IsLoaded = true;
    }

    public void ApplyTheme()
    {
        if (!IsLoaded) return;

        Application.Current!.UserAppTheme = CurrentSettings.Theme;
    }

    public async Task<bool> SaveAsync()
    {
        return await _storage.SaveAsync(Filename, CurrentSettings);
    }
}