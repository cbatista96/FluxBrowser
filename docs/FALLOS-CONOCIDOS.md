# Fallos y limitaciones conocidos

| Área | Estado en 0.9.2 |
| --- | --- |
| Zoom | Con zoom, los marcos de otros sitios y los PDF incrustados se ven algo menos nítidos. Ctrl+rueda no cambia el zoom. |
| CEF | Respaldo experimental de la versión de GitHub. Funciona sin el sandbox de Chromium y necesita una GPU compatible. Usa WebView2 para navegación cotidiana. |
| Accesibilidad y entrada | Pendiente la matriz de teclado físico, IME, táctil, lector de pantalla, contraste alto y escalas distintas de 100 %. |
| Descargas | Los archivos se conservan. El panel de descargas no conserva la lista después de cerrar la ventana. |
| WebView2 | Si se detiene el proceso del navegador, **Actualizar** intenta volver a abrir la dirección en una vista nueva. No recupera el contenido de formularios sin enviar ni el historial de Atrás y Adelante de la vista perdida. |
| WebView2 | RivaTuner Statistics Server (incluido con MSI Afterburner) podía cerrar el motor. Flux pide ahora a RivaTuner que no entre en sus procesos (`RTSSHooksCompatibility=0`), por lo que su marcador de FPS no aparece en Flux ni en los programas que Flux abra directamente. |
| Descargas | Si el motor se detiene durante una descarga, lo recibido se conserva como `nombre.incompleto`. No se puede reanudar. |
| Perfil | Si `settings.json` está dañado o incompleto, Flux usa ajustes predeterminados, conserva los datos de sitios y avisa al arrancar. Solo borra esos datos al arrancar cuando el archivo dice expresamente `"PersistSessions": false`. |
| Firma de Windows | El instalador de esta vista previa requiere una firma Authenticode de un publicador con identidad validada. SHA-256 permite comprobar la integridad de la descarga. |

Abre una incidencia desde [GitHub Issues](https://github.com/cbatista96/FluxBrowser/issues/new/choose). Adjunta un fragmento revisado de `%LOCALAPPDATA%\FluxBrowser\logs\app.log` si ayuda a reproducir el fallo. Consulta [CHANGELOG.md](../CHANGELOG.md) para ver las correcciones incluidas en cada versión.

