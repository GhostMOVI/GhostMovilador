using System.Management;
using GhostMovilador.Models;
namespace GhostMovilador.Services;
/// <summary>Read-only Windows PnP enumeration. It does not claim Apple pairing or trust.</summary>
public sealed class UsbDeviceService
{
 public Task<IReadOnlyList<DeviceInfo>> ScanAsync(CancellationToken cancellationToken = default) => Task.Run<IReadOnlyList<DeviceInfo>>(() =>
 {
  var found = new List<DeviceInfo>();
  using var searcher = new ManagementObjectSearcher("SELECT Name, DeviceID, PNPDeviceID, Status FROM Win32_PnPEntity WHERE PNPDeviceID LIKE 'USB%'");
  using var results = searcher.Get();
  foreach (ManagementObject item in results)
  {
   cancellationToken.ThrowIfCancellationRequested();
   var id = item["PNPDeviceID"]?.ToString() ?? item["DeviceID"]?.ToString() ?? "";
   var name = item["Name"]?.ToString() ?? "Dispositivo USB";
   bool apple = id.Contains("VID_05AC", StringComparison.OrdinalIgnoreCase) || name.Contains("Apple", StringComparison.OrdinalIgnoreCase);
   if (!apple) continue;
   found.Add(new DeviceInfo(name, id, item["Status"]?.ToString() ?? "Estado desconocido", "USB", true));
  }
  return found;
 }, cancellationToken);
}
