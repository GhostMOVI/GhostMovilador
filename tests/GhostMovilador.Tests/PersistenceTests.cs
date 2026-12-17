using Xunit;
using GhostMovilador.Models;
using GhostMovilador.Services;

namespace GhostMovilador.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "GhostMovilador.Tests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void Profiles_RoundTrip_AndClampInvalidMapperValues()
    {
        var service = new ProfileService(Path.Combine(_directory, "profiles.json"));
        var profile = new GameProfile
        {
            Name = "Mi perfil",
            Sensitivity = 500,
            Controls = new() { new MapperControl { Label = "A", X = 4, Y = -2, Size = 999 } }
        };

        service.Save(new[] { profile });
        var loaded = service.Load();

        Assert.Single(loaded);
        Assert.Equal("Mi perfil", loaded[0].Name);
        Assert.Equal(100, loaded[0].Sensitivity);
        Assert.Equal(1, loaded[0].Controls[0].X);
        Assert.Equal(0, loaded[0].Controls[0].Y);
        Assert.Equal(180, loaded[0].Controls[0].Size);
    }

    [Fact]
    public void MissingProfiles_ReturnsUsableDefaultProfile()
    {
        var service = new ProfileService(Path.Combine(_directory, "missing.json"));
        var profiles = service.Load();
        Assert.NotEmpty(profiles);
        Assert.NotEmpty(profiles[0].Controls);
        Assert.Contains("Free Fire", profiles[0].Name);
        Assert.Contains(profiles[0].Controls, control => control.Label == "PARED GLOO");
    }

    [Fact]
    public void Settings_RoundTrip()
    {
        var service = new SettingsService(Path.Combine(_directory, "settings.json"));
        var settings = new AppSettings { ReduceAnimations = true, PreferUsb = false, AccentTheme = "Violeta" };
        service.Save(settings);
        var loaded = service.Load();
        Assert.True(loaded.ReduceAnimations);
        Assert.False(loaded.PreferUsb);
        Assert.Equal("Violeta", loaded.AccentTheme);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }
}
