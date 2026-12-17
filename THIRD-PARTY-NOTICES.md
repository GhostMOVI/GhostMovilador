# Avisos de terceros — GHOST MOVILADOR 0.3.0

GHOST MOVILADOR es un proyecto independiente, no afiliado, patrocinado ni certificado por Apple Inc. ni por Garena.

## Dependencias directas

- **.NET 8 / WPF** — Microsoft. La publicación self-contained redistribuye los componentes necesarios de .NET. Deben conservarse los avisos de licencia suministrados por el SDK y respetarse los términos de redistribución de Microsoft.
- **System.Management 8.0.0** — paquete NuGet de Microsoft; licencia MIT.
- **OpenCvSharp4 4.10.0.20240616** — wrapper .NET para OpenCV; licencia Apache-2.0 según el proyecto OpenCvSharp. Consultar los archivos LICENSE/NOTICE de la versión exacta restaurada.
- **OpenCvSharp4.runtime.win 4.10.0.20240616** — binarios nativos de OpenCV para Windows distribuidos con el paquete. OpenCV usa licencia BSD de 3 cláusulas; conservar los avisos incluidos con los binarios exactos.
- **Inno Setup 6** — herramienta externa opcional para construir el instalador. No se incluye en la aplicación; consultar la licencia vigente de Inno Setup.

La restauración NuGet puede incorporar dependencias transitivas. Antes de distribuir comercialmente, generar y revisar un inventario de licencias/SBOM de los paquetes realmente restaurados y conservar todos sus avisos.
