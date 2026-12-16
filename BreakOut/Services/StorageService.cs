using System.Text.Json;
using System.Diagnostics;

namespace BreakOut.Services;

public class StorageService
{
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
    public bool LastLoadWasCorrupt { get; private set; }

    private string GetPath(string filename)
    {
        return Path.Combine(FileSystem.AppDataDirectory, filename);
    }

    public async Task<T> LoadAsync<T>(string filename) where T : class, new()
    {
        LastLoadWasCorrupt = false;
        var path = GetPath(filename);

        if (!File.Exists(path)) return new();

        try
        {
            string json = await File.ReadAllTextAsync(path);
            T? result = JsonSerializer.Deserialize<T>(json, _options);

            return result ?? new();
        }
        catch (JsonException je)
        {
            Debug.WriteLine($"[JSON] Failed to deserialize file! {je.Message}");
            IsolateCorruptFile(path);
            LastLoadWasCorrupt = true;
        }
        catch (IOException ioe)
        {
            Debug.WriteLine($"[IO] Failed to read file! {ioe.Message}");
            IsolateCorruptFile(path);
            LastLoadWasCorrupt = true;
        }
        catch (UnauthorizedAccessException uae)
        {
            Debug.WriteLine($"[ACCESS] Failed to open file! {uae.Message}");
            IsolateCorruptFile(path);
            LastLoadWasCorrupt = true;
        }

        return new();
    }

    public async Task<bool> SaveAsync<T>(string filename, T obj)
    {
        var path = GetPath(filename);
        var tempPath = path + ".tmp";

        try
        {
            var json = JsonSerializer.Serialize(obj, _options);
            await File.WriteAllTextAsync(tempPath, json);
            File.Move(tempPath, path, overwrite: true);
            return true;
        }
        catch (IOException ioe)
        {
            Debug.WriteLine($"[IO] Failed to save file! {ioe.Message}");
        }
        catch (UnauthorizedAccessException uae)
        {
            Debug.WriteLine($"[ACCESS] Failed to save file! {uae.Message}");
        }
        

        return false;
    }

    private void IsolateCorruptFile(string path)
    {
        var isolation = path + ".crpt";
        try
        {
            File.Move(path, isolation, overwrite: true);
        }
        catch (Exception e)
        {
            Debug.WriteLine("[ERROR] Failed to isolate file!");
        }
    }
}