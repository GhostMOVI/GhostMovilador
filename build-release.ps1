$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$solution = Join-Path $root 'GhostMovilador.sln'
$appProject = Join-Path $root 'src\GhostMovilador.App\GhostMovilador.App.csproj'
$publish = Join-Path $root 'artifacts\publish'
$installerScript = Join-Path $root 'installer\GhostMovilador.iss'

Write-Host '== GHOST MOVILADOR 0.3.0: restaurar y probar ==' -ForegroundColor Cyan
dotnet restore $solution
if ($LASTEXITCODE -ne 0) { throw 'La restauración de dependencias falló.' }
dotnet test $solution -c Release --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Las pruebas automatizadas fallaron.' }

Write-Host '== Publicación Windows x64 autocontenida ==' -ForegroundColor Cyan
dotnet publish $appProject -c Release -r win-x64 --self-contained true -p:PublishProfile=FolderProfile --no-restore
if ($LASTEXITCODE -ne 0) { throw 'La publicación falló.' }

$exe = Join-Path $publish 'GHOST MOVILADOR.exe'
if (-not (Test-Path $exe)) { throw "No se encontró el ejecutable esperado en la raíz: $exe" }
Write-Host "Ejecutable generado en la raíz de publicación: $exe" -ForegroundColor Green

$isccCandidates = @(
    (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
    (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe'),
    (Get-Command ISCC.exe -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source -ErrorAction SilentlyContinue)
) | Where-Object { $_ -and (Test-Path $_) }

if ($isccCandidates.Count -gt 0) {
    Write-Host '== Compilando instalador Inno Setup ==' -ForegroundColor Cyan
    & $isccCandidates[0] $installerScript
    if ($LASTEXITCODE -ne 0) { throw 'La compilación del instalador falló.' }
    Write-Host 'Instalador generado en artifacts\installer.' -ForegroundColor Green
} else {
    Write-Warning 'La aplicación se publicó correctamente, pero no se encontró Inno Setup 6. Instálalo y compila installer\GhostMovilador.iss para generar el instalador.'
}
