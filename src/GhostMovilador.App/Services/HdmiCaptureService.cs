using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using OpenCvSharp;

namespace GhostMovilador.Services;

/// <summary>
/// Captures a UVC HDMI capture card or webcam through DirectShow.
/// This is a real video input path; it does not read the iPhone's USB data connection.
/// </summary>
public sealed class HdmiCaptureService : IAsyncDisposable
{
    private CancellationTokenSource? _cts;
    private Task? _worker;
    private readonly object _gate = new();

    public event Action<BitmapSource>? FrameReady;
    public event Action<string>? StatusChanged;
    public bool IsRunning { get { lock (_gate) return _worker is { IsCompleted: false }; } }

    public static IReadOnlyList<int> EnumerateDevices(int maxIndex = 10)
    {
        var devices = new List<int>();
        for (var index = 0; index < maxIndex; index++)
        {
            try
            {
                using var capture = new VideoCapture(index, VideoCaptureAPIs.DSHOW);
                if (!capture.IsOpened()) continue;
                using var frame = new Mat();
                if (capture.Read(frame) && !frame.Empty()) devices.Add(index);
            }
            catch { /* A device can disappear while Windows is enumerating it. */ }
        }
        return devices;
    }

    public async Task StartAsync(int deviceIndex, CancellationToken cancellationToken = default)
    {
        await StopAsync();
        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        lock (_gate)
        {
            _cts = cts;
            _worker = Task.Run(() => CaptureLoop(deviceIndex, cts.Token), CancellationToken.None);
        }
        await Task.Yield();
    }

    private void CaptureLoop(int deviceIndex, CancellationToken token)
    {
        var reconnectDelay = TimeSpan.FromSeconds(2);
        while (!token.IsCancellationRequested)
        {
            try
            {
                StatusChanged?.Invoke($"Conectando con capturadora #{deviceIndex}…");
                using var capture = new VideoCapture(deviceIndex, VideoCaptureAPIs.DSHOW);
                if (!capture.IsOpened())
                {
                    StatusChanged?.Invoke("No se pudo abrir la capturadora. Reintentando automáticamente…");
                    Task.Delay(reconnectDelay, token).Wait(token);
                    continue;
                }

                capture.Set(VideoCaptureProperties.BufferSize, 1);
                using var frame = new Mat();
                var missedFrames = 0;
                var signalAnnounced = false;
                StatusChanged?.Invoke("Esperando señal HDMI del iPhone…");

                while (!token.IsCancellationRequested)
                {
                    if (!capture.Read(frame) || frame.Empty())
                    {
                        missedFrames++;
                        if (missedFrames >= 20)
                        {
                            StatusChanged?.Invoke("Se perdió la señal. Intentando reconectar…");
                            break;
                        }
                        Thread.Sleep(15);
                        continue;
                    }

                    missedFrames = 0;
                    var bitmap = ToBitmapSource(frame);
                    FrameReady?.Invoke(bitmap);
                    if (!signalAnnounced)
                    {
                        signalAnnounced = true;
                        StatusChanged?.Invoke($"Señal activa · {frame.Width} × {frame.Height}");
                    }
                }
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                StatusChanged?.Invoke($"Captura interrumpida: {ex.Message}. Reintentando…");
            }

            if (!token.IsCancellationRequested)
            {
                try { Task.Delay(reconnectDelay, token).Wait(token); }
                catch (OperationCanceledException) { break; }
            }
        }
        StatusChanged?.Invoke("Captura detenida.");
    }

    private static BitmapSource ToBitmapSource(Mat frame)
    {
        using var bgr = frame.Channels() == 3 ? frame.Clone() : ConvertToBgr(frame);
        var stride = checked((int)bgr.Step());
        var pixels = new byte[checked(stride * bgr.Rows)];
        if (bgr.IsContinuous()) Marshal.Copy(bgr.Data, pixels, 0, pixels.Length);
        else
            for (var row = 0; row < bgr.Rows; row++)
                Marshal.Copy(IntPtr.Add(bgr.Data, checked(row * stride)), pixels, row * stride, stride);

        var bitmap = BitmapSource.Create(bgr.Cols, bgr.Rows, 96, 96, PixelFormats.Bgr24, null, pixels, stride);
        bitmap.Freeze();
        return bitmap;
    }

    private static Mat ConvertToBgr(Mat source)
    {
        var converted = new Mat();
        if (source.Channels() == 1) Cv2.CvtColor(source, converted, ColorConversionCodes.GRAY2BGR);
        else if (source.Channels() == 4) Cv2.CvtColor(source, converted, ColorConversionCodes.BGRA2BGR);
        else source.CopyTo(converted);
        return converted;
    }

    public async Task StopAsync()
    {
        Task? worker;
        CancellationTokenSource? cts;
        lock (_gate) { worker = _worker; cts = _cts; _worker = null; _cts = null; }
        if (cts is null) return;
        cts.Cancel();
        if (worker is not null)
        {
            try { await worker.WaitAsync(TimeSpan.FromSeconds(5)); }
            catch (TimeoutException) { }
            catch (OperationCanceledException) { }
        }
        cts.Dispose();
    }

    public async ValueTask DisposeAsync() => await StopAsync();
}
