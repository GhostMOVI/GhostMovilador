# Registro de pruebas — GHOST MOVILADOR 0.3.0

Fecha: 2026-12-17

| Prueba | Estado | Observación |
|---|---|---|
| Inspección de estructura y código | Realizada | Archivos de solución, WPF, servicios, perfiles, capturadora y empaquetado inspeccionados. |
| Backend de captura UVC/HDMI | Implementado en código; ejecución pendiente | OpenCvSharp + DirectShow; enumeración, preview y reconexión automática. Requiere capturadora UVC real. |
| Overlay Free Fire | Implementado en código; ejecución pendiente | Layout visual sobre la captura; no transmite entradas. |
| Perfil Free Fire y persistencia | Implementado en código; pruebas pendientes | Perfil con joystick, disparo, mira, salto, agacharse, recarga, pared Gloo y mochila. |
| Detección USB Apple | Implementado en código; ejecución pendiente | Enumeración WMI/PNP de solo lectura; no confirma trust/pairing. |
| Compilación Release Windows x64 | Pendiente | Entorno de creación Linux sin SDK .NET ni Windows. |
| Pruebas unitarias | Añadidas; ejecución pendiente | Persistencia, validación y preset Free Fire. |
| Captura con iPhone real | Pendiente | Requiere adaptador de vídeo y capturadora HDMI USB UVC. |
| Reconexión física de capturadora | Pendiente | Lógica implementada; requiere desconexión/reconexión real para validar. |
| Instalador Windows 10/11 | Pendiente | Inno Setup script actualizado; requiere compilar y probar en Windows. |
| Control remoto arbitrario iOS | No implementado | No existe una API pública general para enviar toques arbitrarios a todos los juegos. |

**No declarar este proyecto como producción o totalmente validado** hasta completar compilación, pruebas automatizadas y prueba física de captura/instalación.
