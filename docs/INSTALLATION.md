# Instalación y publicación

## Para el desarrollador
1. Usar Windows 10/11 x64.
2. Instalar .NET 8 SDK o Visual Studio 2022 con la carga de trabajo .NET Desktop Development.
3. Abrir PowerShell en la carpeta del proyecto.
4. Ejecutar ` .\build-release.ps1 `.
5. Confirmar que `artifacts\publish\GHOST MOVILADOR.exe` existe.
6. Instalar Inno Setup 6 y compilar `installer\GhostMovilador.iss`.
7. Probar el instalador en una máquina Windows 10 y otra Windows 11 antes de distribuirlo.

## Para el usuario final
El instalador coloca `GHOST MOVILADOR.exe` directamente en la carpeta de instalación y crea el acceso directo solicitado. La aplicación se publica autocontenida, por lo que no requiere instalar .NET por separado.

Para la detección USB, instala Apple Devices desde Microsoft Store, conecta el iPhone con un cable de datos, desbloquéalo y acepta «Confiar en este ordenador» si iOS lo solicita. La detección PnP no confirma por sí sola que el emparejamiento haya concluido.
