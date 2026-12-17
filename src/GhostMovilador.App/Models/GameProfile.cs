namespace GhostMovilador.Models;
public sealed class GameProfile
{
 public string Name { get; set; } = "Nuevo perfil";
 public double Sensitivity { get; set; } = 50;
 public bool ShowOverlay { get; set; } = true;
 public List<MapperControl> Controls { get; set; } = new();
}
public sealed class MapperControl
{
 public string Label { get; set; } = "A";
 public double X { get; set; } = 0.5;
 public double Y { get; set; } = 0.8;
 public double Size { get; set; } = 56;
 public string InputMode { get; set; } = "Visual únicamente";
}
