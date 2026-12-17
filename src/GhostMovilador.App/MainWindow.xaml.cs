using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GhostMovilador.Models;
using GhostMovilador.Services;
namespace GhostMovilador;
public partial class MainWindow : Window
{
 private readonly UsbDeviceService _usb = new();
 private readonly ProfileService _profiles = new();
 private readonly SettingsService _settingsStore = new();
 private readonly LogService _log = new();
 private readonly HdmiCaptureService _capture = new();
 private readonly AppSettings _settings;
 private List<GameProfile> _gameProfiles;
 private IReadOnlyList<DeviceInfo> _devices = Array.Empty<DeviceInfo>();
 private Border? _dragging;
 private Canvas? _dragCanvas;
 private Point _dragOffset;
 private MapperControl? _dragModel;
 private bool _scanRunning;
 private string _currentPage = "Dashboard";
 private Image? _mirrorPreview;
 private TextBlock? _mirrorStatus;
 private Action<BitmapSource>? _frameHandler;
 private Action<string>? _statusHandler;
 private readonly System.Windows.Threading.DispatcherTimer _usbPollTimer = new() { Interval = TimeSpan.FromSeconds(5) };
 public MainWindow()
 {
  InitializeComponent(); _gameProfiles = _profiles.Load(); _settings = _settingsStore.Load();
  Loaded += async (_,_) => { await RefreshDevices(); ShowPage("Dashboard"); _usbPollTimer.Tick += async (_,_) => await RefreshDevices(); _usbPollTimer.Start(); };
  Closed += async (_,_) => { _usbPollTimer.Stop(); await _capture.StopAsync(); };
 }
 private async Task RefreshDevices()
 {
  if (_scanRunning) return; _scanRunning = true;
  try { var previous = string.Join("|", _devices.Select(d => d.DeviceId)); _devices = await _usb.ScanAsync(); var current = string.Join("|", _devices.Select(d => d.DeviceId)); ConnectionSummary.Text = _devices.Count > 0 ? $"{_devices.Count} dispositivo(s) Apple detectado(s)" : "Sin dispositivo Apple detectado"; _log.Info($"USB scan: {_devices.Count} Apple device(s)"); if (previous != current && (_currentPage == "Dashboard" || _currentPage == "Devices")) ShowPage(_currentPage); }
  catch(Exception ex) { ConnectionSummary.Text = "Error al consultar USB"; _log.Error("USB scan failed", ex); }
  finally { _scanRunning = false; }
 }
 private void Navigate_Click(object sender, RoutedEventArgs e) { if(sender is Button b && b.Tag is string page) ShowPage(page); }
 private void ShowPage(string page)
 {
  if (_currentPage == "Mirror" && page != "Mirror")
  {
   if (_frameHandler is not null) _capture.FrameReady -= _frameHandler;
   if (_statusHandler is not null) _capture.StatusChanged -= _statusHandler;
   _ = _capture.StopAsync();
  }
  _currentPage = page;
  ContentHost.Children.Clear();
  (PageTitle.Text, PageSubtitle.Text) = page switch { "Mirror" => ("iPhone Mirror", "Captura HDMI real desde una capturadora UVC"), "Gaming" => ("Gaming Mode", "Perfiles y entorno de juego para escritorio"), "Mapper" => ("Game Mapper", "Editor de distribución visual de controles"), "Devices" => ("Device Manager", "Detección USB y diagnóstico del dispositivo"), "Settings" => ("Configuración", "Preferencias locales de GHOST MOVILADOR"), _ => ("Dashboard", "Centro de control de tu experiencia móvil") };
  var panel = new StackPanel(); ContentHost.Children.Add(panel);
  if(page=="Dashboard") Dashboard(panel); else if(page=="Devices") DevicePage(panel); else if(page=="Mirror") MirrorPage(panel); else if(page=="Gaming") GamingPage(panel); else if(page=="Mapper") MapperPage(panel); else SettingsPage(panel);
 }
 private Border Card(string title,string body)
 {
  var b=new Border { Background=(Brush)FindResource("PanelBrush"), BorderBrush=new SolidColorBrush(Color.FromRgb(39,53,79)), BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(14), Padding=new Thickness(20), Margin=new Thickness(0,0,0,14) };
  var s=new StackPanel(); s.Children.Add(new TextBlock{Text=title,FontSize=17,FontWeight=FontWeights.Bold,Margin=new Thickness(0,0,0,8)}); s.Children.Add(new TextBlock{Text=body,Foreground=(Brush)FindResource("MutedBrush"),TextWrapping=TextWrapping.Wrap,FontSize=13}); b.Child=s; return b;
 }
 private void Dashboard(Panel p)
 {
  p.Children.Add(Card("Bienvenido a GHOST MOVILADOR","Tu centro de control para dispositivos Apple, perfiles gaming y distribución de controles."));
  var row=new UniformGrid{Columns=2}; row.Children.Add(Card("CONEXIÓN USB",_devices.Count>0?string.Join("\n",_devices.Select(d=>d.Name)):"No se detecta un dispositivo Apple. Conecta el iPhone con un cable de datos y desbloquéalo.")); row.Children.Add(Card("ESTADO DE CONFIANZA","La confianza/pairing no se deduce solo de la presencia USB. El estado se mostrará como no verificado hasta disponer de confirmación fiable.")); p.Children.Add(row);
  p.Children.Add(Card("INICIO RÁPIDO","1. Instala Apple Devices desde Microsoft Store.\n2. Conecta el iPhone por USB.\n3. Desbloquea el teléfono y acepta «Confiar en este ordenador» si iOS lo solicita."));
  var btn=new Button{Content="↻  Buscar dispositivos USB",HorizontalAlignment=HorizontalAlignment.Left}; btn.Click+=async(_,_)=>{await RefreshDevices();ShowPage("Dashboard");}; p.Children.Add(btn);
 }
 private void DevicePage(Panel p)
 {
  var refresh=new Button{Content="↻  Actualizar dispositivos",HorizontalAlignment=HorizontalAlignment.Left}; refresh.Click+=async(_,_)=>{await RefreshDevices();ShowPage("Devices");}; p.Children.Add(refresh);
  if(_devices.Count==0)p.Children.Add(Card("No hay dispositivos Apple detectados","Comprueba que el cable USB admite datos, que el iPhone está desbloqueado y que Apple Devices está instalado."));
  foreach(var d in _devices)p.Children.Add(Card(d.Name,$"Conexión: {d.ConnectionType}\nEstado PnP: {d.Status}\nID: {d.DeviceId}\nConfianza Apple: No verificable mediante esta detección."));
 }
 private void MirrorPage(Panel p)
 {
  p.Children.Add(Card("Duplicación real mediante capturadora HDMI", "Conecta la salida de vídeo del iPhone a una capturadora HDMI USB compatible con UVC. Esta aplicación recibe la señal de vídeo real de esa capturadora; no utiliza una pantalla simulada."));
  p.Children.Add(Card("Cómo conectar el iPhone", "iPhone USB-C: adaptador USB-C a HDMI compatible con salida de vídeo. iPhone con Lightning: adaptador Lightning a AV digital de Apple. Conecta HDMI al puerto IN de una capturadora HDMI y conecta la capturadora al PC por USB. Desbloquea el iPhone y selecciona la entrada correcta en la capturadora."));

  var deviceRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
  var devices = new ComboBox { Width = 310, Height = 34, Margin = new Thickness(0, 0, 10, 0), VerticalContentAlignment = VerticalAlignment.Center };
  var scan = new Button { Content = "Buscar capturadoras", Margin = new Thickness(0, 0, 8, 0) };
  var start = new Button { Content = "Iniciar espejo", Margin = new Thickness(0, 0, 8, 0) };
  var stop = new Button { Content = "Detener" };
  deviceRow.Children.Add(devices); deviceRow.Children.Add(scan); deviceRow.Children.Add(start); deviceRow.Children.Add(stop); p.Children.Add(deviceRow);

  var status = new TextBlock { Text = "Busca una capturadora HDMI conectada al PC.", Foreground = (Brush)FindResource("MutedBrush"), Margin = new Thickness(2, 0, 0, 10), FontSize = 13 };
  p.Children.Add(status);
  var preview = new Image { Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch, MinHeight = 300 };
  var mirrorGrid = new Grid { Width = 980, Height = 550, ClipToBounds = true };
  mirrorGrid.Children.Add(preview);
  var overlay = new Canvas { Width = 980, Height = 550, IsHitTestVisible = false, Background = Brushes.Transparent };
  var overlayProfile = _gameProfiles.FirstOrDefault(profile => profile.Name.Contains("Free Fire", StringComparison.OrdinalIgnoreCase) && profile.ShowOverlay);
  if (overlayProfile is not null)
  {
   foreach (var control in overlayProfile.Controls)
   {
    var marker = new Border { Width = control.Size, Height = control.Size, CornerRadius = new CornerRadius(control.Label.Contains("JOYSTICK", StringComparison.OrdinalIgnoreCase) ? 48 : 12), Background = new SolidColorBrush(Color.FromArgb(105, 30, 145, 220)), BorderBrush = new SolidColorBrush(Color.FromArgb(190, 95, 205, 255)), BorderThickness = new Thickness(1), Child = new TextBlock { Text = control.Label, Foreground = Brushes.White, FontSize = 9, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center } };
    Canvas.SetLeft(marker, Math.Clamp(control.X * overlay.Width - control.Size / 2, 0, overlay.Width - control.Size));
    Canvas.SetTop(marker, Math.Clamp(control.Y * overlay.Height - control.Size / 2, 0, overlay.Height - control.Size));
    overlay.Children.Add(marker);
   }
  }
  mirrorGrid.Children.Add(overlay);
  var screen = new Border { Background = Brushes.Black, BorderBrush = new SolidColorBrush(Color.FromRgb(43, 67, 99)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(5), MaxWidth = 990, Height = 560, Child = mirrorGrid, HorizontalAlignment = HorizontalAlignment.Left };
  p.Children.Add(screen);
  _mirrorPreview = preview; _mirrorStatus = status;
  _frameHandler ??= frame => Dispatcher.BeginInvoke(new Action(() => { if (_mirrorPreview is not null) _mirrorPreview.Source = frame; }));
  _statusHandler ??= message => Dispatcher.BeginInvoke(new Action(() => { if (_mirrorStatus is not null) _mirrorStatus.Text = message; }));
  p.Children.Add(Card("Importante", "La conexión de datos USB del iPhone no entrega por sí sola la pantalla a Windows. La ruta HDMI necesita un adaptador de vídeo compatible y una capturadora UVC. La aplicación no envía toques al iPhone; usa la pantalla táctil o un mando compatible conectado directamente al teléfono."));

  async Task ScanInputs()
  {
   status.Text = "Buscando dispositivos de vídeo…";
   devices.Items.Clear();
   var found = await Task.Run(() => HdmiCaptureService.EnumerateDevices());
   foreach (var index in found) devices.Items.Add(new ComboBoxItem { Content = $"Capturadora / Cámara #{index}", Tag = index });
   if (devices.Items.Count > 0) { devices.SelectedIndex = 0; status.Text = $"Se encontraron {devices.Items.Count} entrada(s) de vídeo. Selecciona la capturadora HDMI."; }
   else status.Text = "No se encontraron entradas de vídeo. Conecta una capturadora UVC y pulsa Buscar capturadoras.";
  }

  scan.Click += async (_, _) => await ScanInputs();
  start.Click += async (_, _) =>
  {
   if (devices.SelectedItem is not ComboBoxItem selected || selected.Tag is not int index) { status.Text = "Primero selecciona una capturadora."; return; }
   _capture.FrameReady -= _frameHandler;
   _capture.StatusChanged -= _statusHandler;
   _capture.FrameReady += _frameHandler;
   _capture.StatusChanged += _statusHandler;
   await _capture.StartAsync(index);
  };
  stop.Click += async (_, _) => { await _capture.StopAsync(); preview.Source = null; status.Text = "Captura detenida."; };
  _ = ScanInputs();
 }
 private void GamingPage(Panel p)
 {
  p.Children.Add(Card("Gaming Mode · Free Fire", "Perfiles locales para organizar tu distribución visual y tus preferencias. La sensibilidad guardada es una nota de configuración: no modifica automáticamente la sensibilidad interna de Free Fire."));
  if (!_gameProfiles.Any(profile => profile.Name.Contains("Free Fire", StringComparison.OrdinalIgnoreCase)))
  {
   var preset = new Button { Content = "＋ Crear perfil Free Fire para iPhone", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 12) };
   preset.Click += (_, _) =>
   {
    _gameProfiles.Add(CreateFreeFireProfile());
    _profiles.Save(_gameProfiles);
    ShowPage("Gaming");
   };
   p.Children.Add(preset);
  }
  foreach (var profile in _gameProfiles)
  {
   p.Children.Add(Card(profile.Name, $"Preferencia de sensibilidad guardada: {profile.Sensitivity:0}/100\nControles visuales: {profile.Controls.Count}\nOverlay: {(profile.ShowOverlay ? "Activado" : "Desactivado")}\nEntrada al iPhone: no transmitida por esta aplicación."));
  }
  var add = new Button { Content = "＋ Crear perfil vacío", HorizontalAlignment = HorizontalAlignment.Left };
  add.Click += (_, _) => { _gameProfiles.Add(new GameProfile { Name = $"Perfil {_gameProfiles.Count + 1}" }); _profiles.Save(_gameProfiles); ShowPage("Gaming"); };
  p.Children.Add(add);
  p.Children.Add(Card("Para jugar Free Fire", "Duplica la imagen con la capturadora HDMI y juega usando los controles táctiles del iPhone. También puedes conectar al iPhone un mando Bluetooth compatible si el juego y la versión de iOS admiten ese mando. El teclado y ratón del PC no se convierten en toques del juego mediante este mapper."));
 }

 private static GameProfile CreateFreeFireProfile() => new()
 {
  Name = "Free Fire · iPhone",
  Sensitivity = 50,
  ShowOverlay = true,
  Controls = new List<MapperControl>
  {
   new() { Label = "JOYSTICK", X = .16, Y = .78, Size = 92 },
   new() { Label = "DISPARAR", X = .88, Y = .72, Size = 66 },
   new() { Label = "MIRA", X = .76, Y = .56, Size = 54 },
   new() { Label = "SALTAR", X = .91, Y = .48, Size = 48 },
   new() { Label = "AGACHAR", X = .81, Y = .84, Size = 48 },
   new() { Label = "RECARGAR", X = .66, Y = .76, Size = 46 },
   new() { Label = "PARED GLOO", X = .69, Y = .91, Size = 52 },
   new() { Label = "MOCHILA", X = .92, Y = .20, Size = 44 }
  }
 };
 private void MapperPage(Panel p)
 {
  p.Children.Add(Card("Editor visual","Arrastra los controles para cambiar su posición. Son referencias visuales: no envían toques al iPhone."));
  if(_gameProfiles.Count==0)_gameProfiles.Add(new GameProfile()); var profile=_gameProfiles[0];
  var canvas=new Canvas{Width=700,Height=390,Background=new SolidColorBrush(Color.FromRgb(14,22,38)),ClipToBounds=true,HorizontalAlignment=HorizontalAlignment.Left};
  foreach(var control in profile.Controls)
  {
   var el=new Border{Width=control.Size,Height=control.Size,CornerRadius=new CornerRadius(control.Label=="Joystick"?50:14),Background=new SolidColorBrush(Color.FromArgb(170,54,110,180)),BorderBrush=(Brush)FindResource("AccentBrush"),BorderThickness=new Thickness(1),Cursor=Cursors.SizeAll,Tag=control,Child=new TextBlock{Text=control.Label,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Foreground=Brushes.White,FontWeight=FontWeights.Bold}};
   Canvas.SetLeft(el,Math.Clamp(control.X*canvas.Width-control.Size/2,0,canvas.Width-control.Size)); Canvas.SetTop(el,Math.Clamp(control.Y*canvas.Height-control.Size/2,0,canvas.Height-control.Size));
   el.MouseLeftButtonDown+=Mapper_MouseDown; el.MouseMove+=Mapper_MouseMove; el.MouseLeftButtonUp+=Mapper_MouseUp; canvas.Children.Add(el);
  }
  _dragCanvas=canvas; p.Children.Add(canvas);
  var save=new Button{Content="Guardar distribución",HorizontalAlignment=HorizontalAlignment.Left};save.Click+=(_,_)=>{_profiles.Save(_gameProfiles);MessageBox.Show("Distribución guardada.","GHOST MOVILADOR",MessageBoxButton.OK,MessageBoxImage.Information);};p.Children.Add(save);
 }
 private void Mapper_MouseDown(object sender, MouseButtonEventArgs e)
 {
  if(sender is not Border b || _dragCanvas is null || b.Tag is not MapperControl model)return;
  _dragging=b; _dragModel=model; _dragOffset=e.GetPosition(b); b.CaptureMouse(); e.Handled=true;
 }
 private void Mapper_MouseMove(object sender, MouseEventArgs e)
 {
  if(_dragging is null || _dragCanvas is null || _dragModel is null || e.LeftButton!=MouseButtonState.Pressed)return;
  var point=e.GetPosition(_dragCanvas); double left=Math.Clamp(point.X-_dragOffset.X,0,_dragCanvas.Width-_dragging.Width); double top=Math.Clamp(point.Y-_dragOffset.Y,0,_dragCanvas.Height-_dragging.Height);
  Canvas.SetLeft(_dragging,left); Canvas.SetTop(_dragging,top); _dragModel.X=(left+_dragging.Width/2)/_dragCanvas.Width; _dragModel.Y=(top+_dragging.Height/2)/_dragCanvas.Height;
 }
 private void Mapper_MouseUp(object sender, MouseButtonEventArgs e)
 {
  _dragging?.ReleaseMouseCapture(); _dragging=null; _dragModel=null; e.Handled=true;
 }
 private void SettingsPage(Panel p)
 {
  p.Children.Add(Card("Preferencias","Los cambios se guardan localmente en el perfil de Windows."));
  var reduce=new CheckBox{Content="Reducir animaciones",Foreground=Brushes.White,IsChecked=_settings.ReduceAnimations,Margin=new Thickness(5,12,5,12)};
  reduce.Checked+=(_,_)=>{_settings.ReduceAnimations=true;_settingsStore.Save(_settings);}; reduce.Unchecked+=(_,_)=>{_settings.ReduceAnimations=false;_settingsStore.Save(_settings);}; p.Children.Add(reduce);
  var rgb=new ComboBox{Width=220,HorizontalAlignment=HorizontalAlignment.Left,ItemsSource=new[]{"Cian / Azul", "Violeta"},SelectedItem=_settings.AccentTheme,Margin=new Thickness(5)};
  rgb.SelectionChanged+=(_,_)=>{if(rgb.SelectedItem is string value){_settings.AccentTheme=value;_settingsStore.Save(_settings);}};p.Children.Add(rgb);
  var usb=new CheckBox{Content="Preferir USB sobre conexiones inalámbricas",Foreground=Brushes.White,IsChecked=_settings.PreferUsb,Margin=new Thickness(5,12,5,12)};
  usb.Checked+=(_,_)=>{_settings.PreferUsb=true;_settingsStore.Save(_settings);}; usb.Unchecked+=(_,_)=>{_settings.PreferUsb=false;_settingsStore.Save(_settings);};p.Children.Add(usb);
  p.Children.Add(Card("Registro","Los errores técnicos se guardan en: "+_log.LogPath));
  var reset=new Button{Content="Restaurar perfiles predeterminados",HorizontalAlignment=HorizontalAlignment.Left};reset.Click+=(_,_)=>{if(MessageBox.Show("¿Restaurar perfiles? Se reemplazarán los perfiles guardados.","Confirmar",MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes){_gameProfiles=new ProfileService().Load();_profiles.Save(_gameProfiles);}};p.Children.Add(reset);
 }
}
