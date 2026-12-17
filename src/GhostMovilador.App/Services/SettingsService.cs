using System.IO;
using System.Text.Json;
using GhostMovilador.Models;

namespace GhostMovilador.Services;

/// <summary>Stores non-sensitive application preferences in the current Windows user profile.</summary>
public sealed class SettingsService
{
    private readonly string _file;
    public SettingsService(string? filePath = null) => _file = filePath ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GhostMovilador", "settings.json");

    public AppSettings Load()
    {
        try
        {
            if (File.Exists(_file))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_file)) ?? new AppSettings();
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        catch (JsonException) { }
        return new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var directory = Path.GetDirectoryName(_file)!;
        Directory.CreateDirectory(directory);
        var temp = _file + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, _file, true);
    }
}
