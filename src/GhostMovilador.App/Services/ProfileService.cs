using System.IO;
using System.Text.Json;
using GhostMovilador.Models;

namespace GhostMovilador.Services;

/// <summary>Persists local mapper/game profiles using an atomic replace.</summary>
public sealed class ProfileService
{
    private readonly string _file;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public ProfileService(string? filePath = null)
    {
        _file = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GhostMovilador", "profiles.json");
    }

    public List<GameProfile> Load()
    {
        try
        {
            if (File.Exists(_file))
                return JsonSerializer.Deserialize<List<GameProfile>>(File.ReadAllText(_file), Options) ?? Defaults();
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        catch (JsonException) { }
        return Defaults();
    }

    public void Save(IEnumerable<GameProfile> profiles)
    {
        ArgumentNullException.ThrowIfNull(profiles);
        var validated = profiles.Select(p =>
        {
            if (string.IsNullOrWhiteSpace(p.Name)) p.Name = "Perfil sin nombre";
            p.Sensitivity = Math.Clamp(double.IsFinite(p.Sensitivity) ? p.Sensitivity : 50, 0, 100);
            p.Controls ??= new List<MapperControl>();
            foreach (var control in p.Controls)
            {
                control.X = Math.Clamp(double.IsFinite(control.X) ? control.X : .5, 0, 1);
                control.Y = Math.Clamp(double.IsFinite(control.Y) ? control.Y : .5, 0, 1);
                control.Size = Math.Clamp(double.IsFinite(control.Size) ? control.Size : 56, 24, 180);
            }
            return p;
        }).ToList();

        var directory = Path.GetDirectoryName(_file)!;
        Directory.CreateDirectory(directory);
        var temp = _file + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(validated, Options));
        File.Move(temp, _file, true);
    }

    private static List<GameProfile> Defaults() => new()
    {
        new GameProfile
        {
            Name = "Free Fire · iPhone",
            Sensitivity = 50,
            ShowOverlay = true,
            Controls = new()
            {
                new MapperControl { Label = "JOYSTICK", X = .16, Y = .78, Size = 92 },
                new MapperControl { Label = "DISPARAR", X = .88, Y = .72, Size = 66 },
                new MapperControl { Label = "MIRA", X = .76, Y = .56, Size = 54 },
                new MapperControl { Label = "SALTAR", X = .91, Y = .48, Size = 48 },
                new MapperControl { Label = "AGACHAR", X = .81, Y = .84, Size = 48 },
                new MapperControl { Label = "RECARGAR", X = .66, Y = .76, Size = 46 },
                new MapperControl { Label = "PARED GLOO", X = .69, Y = .91, Size = 52 },
                new MapperControl { Label = "MOCHILA", X = .92, Y = .20, Size = 44 }
            }
        }
    };
}
