# Compilación Windows en la nube (opcional)

El repositorio incluye `.github/workflows/windows-build.yml`. Si se sube el contenido del proyecto a un repositorio GitHub y se habilita GitHub Actions:

1. Abre la pestaña **Actions** del repositorio.
2. Ejecuta **Build Windows installer** mediante **Run workflow**, o realiza un push a `main`.
3. El workflow usa un runner Windows, instala .NET 8 e Inno Setup 6, ejecuta las pruebas, publica `win-x64` y compila el instalador.
4. Descarga el artefacto `GHOST-MOVILADOR-Windows-x64` desde el resultado de Actions.

El workflow no significa que el binario ya haya sido generado o probado en este paquete fuente. El resultado de Actions debe revisarse y probarse con una capturadora HDMI y un iPhone reales.
