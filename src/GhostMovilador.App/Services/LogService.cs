using System.IO;
namespace GhostMovilador.Services;
public sealed class LogService
{
 private readonly string _path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GhostMovilador", "logs", "app.log");
 public void Info(string message) => Write("INFO", message);
 public void Error(string message, Exception? ex = null) => Write("ERROR", message + (ex is null ? "" : " | " + ex));
 private void Write(string level, string message)
 {
  try { Directory.CreateDirectory(Path.GetDirectoryName(_path)!); File.AppendAllText(_path, $"{DateTimeOffset.Now:O} [{level}] {message}{Environment.NewLine}"); } catch { }
 }
 public string LogPath => _path;
}
