# GHOST MOVILADOR — iPhone Gaming Edition

**Versión de desarrollo: 0.3.0.** Aplicación de escritorio C# / .NET 8 / WPF para Windows x64.

## Qué funciona en esta versión de código

- Interfaz WPF modular con panel, administrador de dispositivos, Gaming Mode, mapper y configuración.
- Enumeración USB PnP de dispositivos Apple mediante Windows Management Instrumentation. Es detección PnP de solo lectura: no demuestra confianza, pairing ni acceso al sistema de archivos del iPhone.
- Captura de vídeo REAL desde cámaras UVC/capturadoras HDMI USB usando OpenCvSharp y DirectShow.
- Reintento automático de la capturadora cuando se pierde la señal o el dispositivo se desconecta.
- Previsualización WPF de la señal recibida.
- Overlay visual con distribución Free Fire: joystick, disparo, mira, salto, agacharse, recarga, pared Gloo y mochila.
- Perfiles y ajustes guardados localmente, con límites para valores inválidos.
- Registro local de errores.
- Publicación self-contained `win-x64`, single-file y recursos nativos extraídos al ejecutar.
- Instalador Inno Setup que coloca `GHOST MOVILADOR.exe` directamente en la raíz de la carpeta de instalación.

## Cómo duplicar un iPhone de verdad

Esta versión no obtiene vídeo a través del cable de datos USB del iPhone. Para una ruta compatible con Windows sin jailbreak ni protocolos privados de Apple, utiliza salida HDMI del teléfono:

1. En iPhone con USB-C, utiliza un adaptador USB-C a HDMI compatible con salida de vídeo.
2. En iPhone con Lightning, utiliza un adaptador Lightning a AV digital compatible (preferiblemente el adaptador oficial de Apple).
3. Conecta HDMI al puerto **HDMI IN** de una capturadora HDMI USB compatible con UVC.
4. Conecta la capturadora al PC. Windows debe reconocerla como cámara/dispositivo de vídeo.
5. En GHOST MOVILADOR abre **iPhone Mirror**, pulsa **Buscar capturadoras**, elige la entrada correcta y pulsa **Iniciar espejo**.

La aplicación presenta los fotogramas que entrega la capturadora. La calidad, latencia y compatibilidad HDCP dependen del adaptador, la capturadora y la fuente. No se incluye ni se instala un controlador de terceros desconocido.

**Importante:** conectar el iPhone directamente por USB de datos solo permite la detección PnP/servicios Apple compatibles; no proporciona automáticamente la pantalla del iPhone. El backend HDMI requiere el hardware descrito.

## Free Fire / Gaming Mode

El perfil Free Fire contiene un layout de referencia que se puede mover en Game Mapper y guardar. El overlay puede verse sobre la señal capturada. La sensibilidad es un valor de referencia guardado en el perfil, no una modificación automática de los ajustes del juego.

GHOST MOVILADOR **no inyecta toques, no convierte el teclado/ratón del PC en controles táctiles y no manipula Free Fire ni su sistema antitrampas**. Juega tocando el iPhone o utiliza un mando Bluetooth conectado directamente al teléfono únicamente si iOS y la versión del juego reconocen ese mando.

## Organización del ejecutable

El instalador copia la publicación directamente a `{app}`:

```text
GHOST MOVILADOR/
├── GHOST MOVILADOR.exe
├── Uninstall.exe
└── (archivos auxiliares si la publicación los requiere)
```

El ejecutable queda en la raíz, no dentro de `bin`, `Release` ni `publish`. Los perfiles y registros se guardan en `%LOCALAPPDATA%\GhostMovilador`.

## Compilar y generar el instalador en Windows 10/11 x64

Requisitos de compilación: Visual Studio 2022 o .NET 8 SDK, conexión para restaurar NuGet e Inno Setup 6. El usuario final no necesita instalar el SDK si recibe el instalador self-contained.

Ejecuta PowerShell como usuario normal en la raíz del proyecto:

```powershell
.\build-release.ps1
```

El script restaura, ejecuta pruebas Release y publica `artifacts\publish\GHOST MOVILADOR.exe`. Si Inno Setup 6 está instalado en una ruta estándar, también compila el instalador en `artifacts\installer`.

El runtime nativo de OpenCV se extrae desde el ejecutable single-file. En algunas instalaciones de Windows puede ser necesario el Microsoft Visual C++ 2015–2022 Redistributable x64; el instalador no descarga ni instala software externo sin consentimiento.

## Estado de validación

Este paquete es una **versión de prueba de desarrollo**, no un producto certificado. El entorno de creación actual no dispone de .NET SDK ni Windows, por lo que no se ha podido compilar WPF, ejecutar pruebas, probar una capturadora ni validar el instalador en Windows. La prueba física con el adaptador/capturadora y el iPhone queda pendiente del equipo real.

## Privacidad y seguridad

- No solicita ni almacena el código de desbloqueo del iPhone.
- No intenta saltarse «Confiar en este ordenador».
- No instala controladores desconocidos ni desactiva antivirus.
- No intenta eludir protecciones de Free Fire.
- No requiere jailbreak.

## Compilación remota opcional

También se incluye `.github/workflows/windows-build.yml` para compilar en un runner Windows de GitHub Actions y descargar el instalador como artefacto. Consulta `docs/BUILD-CLOUD.md`. Este flujo requiere que el usuario publique el código en su propio repositorio y ejecute el workflow; no se ha ejecutado desde este entorno.
