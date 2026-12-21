using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Maui.Graphics.Platform;
using IImage = Microsoft.Maui.Graphics.IImage;

namespace BreakOut.Services;

public class ImageService
{
    private readonly PickOptions _pickOptions = new()
    {
        PickerTitle = "Pick Image",
        FileTypes = FilePickerFileType.Images
    };

    private IImage? _cachedImage;
    public bool LastPickFailed { get; private set; }
    public string? CachedImageFilename { get; private set; }
    private const string ImagePrefix = "paddle_";

    public static bool IsValidImageFile([NotNullWhen(true)] string? filename)
    {
        return !string.IsNullOrEmpty(filename) &&
               filename == Path.GetFileName(filename) &&
               filename.StartsWith(ImagePrefix, StringComparison.Ordinal);
    }

    private bool IsUsableImage(IImage? image)
    {
        return image != null && image.Width > 0 && image.Height > 0;
    }

    public async Task<string?> PickAndCopyAsync()
    {
        LastPickFailed = false;
        var path = GetPath(ImagePrefix + DateTime.Now.ToString("yyMMdd_HHmmss"));

        try
        {
            var source = await FilePicker.Default.PickAsync(_pickOptions);

            if (source is null) return null;

            path = path + Path.GetExtension(source.FileName);

            using (var stream = await source.OpenReadAsync())
            {
                using (var dest = File.Create(path))
                {
                    await stream.CopyToAsync(dest);
                }
            }

            using (var image = File.OpenRead(path))
            {
                using (var check = PlatformImage.FromStream(image))
                {
                    if (!IsUsableImage(check))
                    {
                        LastPickFailed = true;
                    }
                }
            }

            if (LastPickFailed)
            {
                File.Delete(path);
                return null;
            }

            return Path.GetFileName(path);
        }
        catch (Exception e)
        {
            LastPickFailed = true;
            Debug.WriteLine($"[{e.GetType().Name.ToUpper()}_EXCEPTION] Could not get image! {e.Message}");
        }

        try
        {
            File.Delete(path);
        }
        catch (Exception e)
        {
            Debug.WriteLine($"[{e.GetType().Name.ToUpper()}_EXCEPTION] Could not delete image! {e.Message}]");
        }

        return null;
    }

    public void DeleteUnusedImages(string? keptFilename)
    {
        foreach (var file in Directory.GetFiles(FileSystem.AppDataDirectory, ImagePrefix + "*"))
        {
            if (Path.GetFileName(file) == keptFilename) continue;
            try
            {
                File.Delete(file);
            }
            catch (Exception e)
            {
                Debug.WriteLine($"[{e.GetType().Name.ToUpper()}_EXCEPTION] Could not delete image! {e.Message}]");
            }
        }
    }

    public string GetPath(string filename)
    {
        return Path.Combine(FileSystem.AppDataDirectory, filename);
    }

    public IImage? GetPaddleImage(string? filename)
    {
        if (!IsValidImageFile(filename)) return null;
        if (filename == CachedImageFilename) return _cachedImage;
        var path = GetPath(filename);
        if (!File.Exists(path)) return null;
        try
        {
            IImage? image = null;

            using var stream = File.OpenRead(path);

            image = PlatformImage.FromStream(stream);

            if (IsUsableImage(image))
            {
                _cachedImage?.Dispose();
                _cachedImage = image;
                CachedImageFilename = filename;
            }
            else
            {
                image.Dispose();
                return null;
            }

            return image;
        }
        catch (Exception e)
        {
            Debug.WriteLine($"[{e.GetType().Name.ToUpper()}_EXCEPTION] Could not get image! {e.Message}");
        }

        return null;
    }
}