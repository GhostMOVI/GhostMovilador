#define MyAppName "GHOST MOVILADOR"
#define MyAppVersion "0.3.0"
#define MyAppExeName "GHOST MOVILADOR.exe"

[Setup]
AppId={{B3BCF9B2-4F57-4F61-AE7A-9C81F0B0A100}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=GHOST MOVILADOR
DefaultDirName={autopf}\GHOST MOVILADOR
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\artifacts\installer
OutputBaseFilename=GHOST-MOVILADOR-Setup-x64
ArchitecturesInstallIn64BitMode=x64
ArchitecturesAllowed=x64
PrivilegesRequired=lowest
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupLogging=yes

[Tasks]
Name: "desktopicon"; Description: "Crear acceso directo en el escritorio"; GroupDescription: "Accesos directos:"; Flags: unchecked

[Files]
; Publicación autocontenida. El EXE principal queda directamente en {app}, nunca en una subcarpeta.
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Iniciar GHOST MOVILADOR"; Flags: nowait postinstall skipifsilent
