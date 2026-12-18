using BreakOut.Game;
using BreakOut.Models;

namespace BreakOut.Services;

public class ProgressService
{
    private const string Filename = "savedata.json";
    private const int CurrentVersion = 1;
    private readonly StorageService _storage;
    
    public ProgressService(StorageService storage)
    {
        _storage = storage;
    }

    public SaveData Data { get; private set; } = new();
    public bool IsLoaded { get; private set; }
    public bool LoadWasCorrupt { get; private set; }

    public async Task LoadAsync()
    {
        if (IsLoaded) return;

        var fData = await _storage.LoadAsync<SaveData>(Filename);
        var levels = fData.Levels ?? new ();
        LoadWasCorrupt = _storage.LastLoadWasCorrupt;

        for (int i = 0; i < LevelFactory.LevelCount; i++)
        {
            if (i < levels.Count)
                Data.Levels.Add(levels[i] ?? new());
            else
                Data.Levels.Add(new());
        }
        
        Data.Version = CurrentVersion;
        Data.HighScore = fData.HighScore;
        IsLoaded = true;
    }

    public LevelProgress GetLevel(int i)
    {
        i = Math.Clamp(i, 0, LevelFactory.LevelCount - 1);
        return Data.Levels[i];
    }

    public bool IsUnlocked(int i)
    {
        i = Math.Clamp(i, 0, LevelFactory.LevelCount - 1);
        if (i == 0) return true;

        return GetLevel(i - 1).Completed;
    }

    public async Task<bool> RecordLevelCompleteAsync(int level, int levelScore)
    {
        if (!IsLoaded) return false;
        var currentLevel = GetLevel(level);
        currentLevel.Completed = true;
        currentLevel.BestScore = Math.Max(levelScore, currentLevel.BestScore);

        return await SaveAsync();
    }

    public async Task<bool> RecordGameEndAsync(int totalScore)
    {
        if (!IsLoaded) return false;
        Data.HighScore = Math.Max(totalScore, Data.HighScore);

        return await SaveAsync();
    }

    private async Task<bool> SaveAsync()
    {
        Data.Version = CurrentVersion;

        return await _storage.SaveAsync(Filename, Data);
    }
}