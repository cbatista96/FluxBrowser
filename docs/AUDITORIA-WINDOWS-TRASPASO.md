# Flux Browser: traspaso de la auditoría de Windows

**Estado al 28 de diciembre de 2026: no publicar todavía.** El parche conserva los borradores por pestaña, evita que una vista oculta tape a la seleccionada, mantiene accesibles los controles con 50 pestañas y distingue descargas completas, canceladas e interrumpidas. Conserva el cristal en vivo. Quedan cierres intermitentes sin resolver y casos de escritorio sin verificar.

## Continuación del 28 de diciembre

Esta sección prevalece sobre las tablas siguientes. Pruebas: **113/113**; Release y Debug sin errores ni advertencias. Los cambios están en un commit local de esta rama, sin subir.

| ID | Resultado |
| --- | --- |
| FB-10, motor | 14 de 14 volcados legibles fallan en `RTSSHooks64.dll`. `Program.Main` pone `RTSSHooksCompatibility=0` antes de crear cualquier ventana (la interfaz corre en un hilo STA propio, porque .NET ya crea una ventana oculta en un `Main` STA). Alternando versiones: 4 caídas en 48 arranques sin el cambio, 0 en 48 con él. |
| FB-10, host | Sin causa demostrada. 3 caídas en `Microsoft.UI.Xaml.dll+0x3d1699`, siempre con la misma pila y con RivaTuner dentro del proceso. No se ha podido repetir. |
| FB-11 | Resuelto con aprobación del usuario: solo un `"PersistSessions": false` literal borra datos (`BrowserPreferences.KeepsSiteData`). Verificado con cinco archivos distintos. |
| FB-12 · P2 | `PartialDownload` aparta como `.incompleto` la descarga que deja un motor muerto. Verificado. |
| FB-13 · P1 | `ActivateExistingWindow` envía los enlaces externos a una ventana normal, no a la privada. Verificado. |
| FB-14 · P2 | `NavigationCompleted` comunica siempre el título: repetir una dirección dejaba «Cargando…». Verificado. |
| FB-15 · P3 | El panel lateral se coloca debajo del aviso de error. Verificado. |
| FB-16 · P2 | F11 solo agrandaba la ventana y un vídeo a pantalla completa se quedaba dentro de ella. `MainWindow.Fullscreen.cs` oculta las barras, las trae al tocar el borde superior o usar un atajo y atiende `ContainsFullScreenElementChanged`. Verificado, también el borde superior con ratón real. |
| FB-17 · P1 | Ningún atajo funcionaba con el foco en un marco de otro sitio (vídeo incrustado). `InstallKeysAsync` instala el canal en cada marco mediante `Target.setAutoAttach`. Verificado con Esc y Ctrl+T. |
| FB-18 · P3 | Ctrl+F5 no hacía nada desde una página; ahora recarga sin caché. Verificado. |
| FB-19 · P2 | Con pestañas verticales y ventana estrecha desaparecían la dirección y el menú. `FitToolbar` retira antes los botones que también están en el menú. Verificado a 500, 700 y 1.240 px. |
| FB-20 · P3 | «Administrar favoritos ahora» se cortaba y la frase tenía poco contraste. Verificado. |
| FB-21 · P2 | Con zoom, las páginas con `100vw` se salían y las adaptables no se adaptaban. `ApplyZoom` cambia la vista de la página en lugar de usar CSS; ver la sección 13 de `MIGRACION-WEBVIEW2.md`. Verificado al 80, 110, 120, 150 y 200 %, con ratón real al 80 y 150 %, marcos, PDF, vídeo, suspensión y caída del motor. |
| FB-22 · P2 | Con las páginas en modo oscuro, una web sin fondo propio mostraba texto negro sobre gris oscuro. `paintCanvas` le da el color `Canvas` del navegador. Verificado con seis tipos de página. |
| FB-23 · P3 | La barra de desplazamiento captaba clics fuera de lo visible y tapaba botones pequeños del borde; además ignoraba los temas de contraste. Verificado; el contraste, emulado en la página. |

También comprobados: 50 webs cargadas a la vez, guardar MHTML, código fuente, importar y exportar favoritos, selector de carpeta, interfaz sin animaciones, CEF (navegación, F11 y vídeo) y MSIX local sin firmar ni instalar. Pendientes: teclado físico e IME, escalas distintas de 100 %, contraste alto de Windows, lector de pantalla, y ejecución del MSIX instalado.

Prueba de esfuerzo contra FB-10 (host): cuatro instancias a la vez durante un minuto, dos rondas, unas 850 acciones por ronda, sin cierres ni avisos. No demuestra que esté resuelto.

## Punto de partida

- `cbatista96/FluxBrowser`, base `1280b3b`, rama `cbatista96-auditoria-flux-windows`. **Los cambios están en un commit local, sin subir.** Un agente que use solo GitHub no los recibirá: debe continuar en esta rama. No abrir PR, publicar, cambiar ramas ni revertir cambios locales.
- Windows x64 10.0.26300, .NET SDK 10.0.402, WinUI 3 y WebView2 159.0.4402.78. Los resultados de escritorio son para ejecución desempaquetada con WebView2, no para MSIX ni CEF.
- Evidencias y muestras fuera de Git, en la biblioteca de archivos de la sesión original, carpeta `auditoria-b08d43ab79394c0e84a14ce6bedc11e7`. No distribuir perfiles, respaldo del perfil autorizado ni volcados; bastan los registros sintéticos, resultados y firmas de módulo. Si se comparte la tarea fuera de esta máquina, copiar solo los artefactos autorizados. Los binarios instrumentados no son binarios de producto.

## Pruebas ejecutadas y pendientes

| Área | Ejecutado y observado | Pendiente o límite |
| --- | --- | --- |
| CI | 93 pruebas iniciales; **103/103** al final, 0 omitidas. Release y Debug x64 sin errores ni advertencias; Debug con salida separada para no tocar la instancia del usuario. Ambos binarios verificados sin inicializador ni simulación. `git diff --check` y sintaxis de los dos scripts JS correctos antes de este documento. | Mantener los resultados al integrar el parche. La CI no demuestra estabilidad de escritorio. |
| Entrada y sugerencias | Guion Debug de nueve pasos completado en varias pasadas, también en el último código. Tres teclas dirigidas `f` aceptadas en tres pestañas nuevas. Borrador «prueba á 1» recuperado tras 49 aperturas, navegación y 49 cierres; otro borrador sobrevivió a la navegación lenta de otra pestaña. Debug: cuatro pasos de sugerencias y 30/30 alternancias con 2.000 visitas duplicadas; siete resultados distintos por consulta; espacios cerraron el listado. | Arranque en frío + Ctrl+T y primer carácter físico inmediato, Ctrl+L/pegar/Esc/Enter sin doble navegación, IME, URL larga y atajos consumidos una sola vez. Comparación de latencia Release 10 vs. 2.000 no ejecutada: `setValue` cambió el campo, pero no abrió sugerencias en la pasada de diez; el entorno no confirmó foco. |
| Identidad, movimientos y carga | Navegación lenta con cambios de pestaña y borrador independiente; reordenación y cierre de la pestaña lenta mediante guion; título/URL coherentes; restauración de 50 con la segunda fijada; última pestaña seleccionable por búsqueda; 30/30 alternancias verticales Uno/Dos con una única vista correcta. Duplicación silenciada: un intento previo cayó, el segundo perdió el silencio en la copia y el posterior mostró ambos iconos de silencio. Sesión de 50 abierta **16 min**, con suspensión registrada y una sola vista Dos al final; no fue carga continua. | Arrastre real, separación y transferencia entre ventanas (el gesto se interrumpió); cierre/reapertura combinados con favicon, progreso y edición; estrés sostenido con 50 documentos web en vez de 50 pestañas internas o restauradas diferidas. |
| Suspensión | Con opción desactivada se confirmó que no aparece la página equivocada. Con temporizador reducido, el primer intento sufrió pérdida del motor y el segundo volvió a Uno con contador activo. Durante una descarga lenta no se suspendió hasta que acabó. También quedó registrada suspensión con tiempos predeterminados. | Audio local, comprobación del formulario y desplazamiento al despertar; reactivación exactamente durante `TrySuspendAsync` con alternancias rápidas repetidas. |
| Persistencia y privacidad | Restauración de 50 activada y desactivada; JSON de sesión truncado preservado. Marcadores normal/privado comprobados con cierre en los dos órdenes; persistió únicamente el marcador normal, y el archivo descargado expresamente siguió en disco. El registro confirmó InPrivate y la etiqueta PRIVADA solo apareció en esa ventana. | Dos ventanas normales y reinicio desde Ajustes, cierre inesperado y reapertura; probar sugerencias, accesos frecuentes y cerradas con marcadores privados específicos y perfiles limpios. Puntualmente cayó una apertura privada en Debug. |
| Navegación y favoritos | Atrás/Adelante, Detener y retorno a Actualizar, redirección, enlace hijo, error 503 y Atrás, cierre durante carga lenta, búsqueda con coincidencia y sin ella. Favorito de Dos confirmado en UI y disco; ida y vuelta HTML unitaria conserva icono, duplicados y carpeta vacía. Se inspeccionaron menú, paneles, tarjeta y ajustes. | Recarga sin caché, pantalla completa, menú contextual completo, fuente, capturas de página, MHTML y selectores nativos (incluido cancelar y reabrir). Ida y vuelta desde la UI con archivos de prueba; recorrido integral solo teclado. No conceder permisos reales ni imprimir. |
| Descargas | Truncada: seis solicitudes del motor, una fila fallida, sin archivo final ni entrada de navegación en la última pasada. Sin tamaño: 65.536 bytes correctos. Dos descargas de igual nombre normal/privada: ambos archivos completos de 65.536 bytes, cero diferencias. Cancelación temprana al 6 %, carpeta vacía; el reintento pidió permiso de descargas múltiples y no se concedió. Se cerró y reabrió el panel durante una descarga. | Cancelación tardía, HTTP erróneo servido como descarga, selector de destino y dos descargas legítimas simultáneas de la misma URI cuando una se trunca. Probar recuperación real del motor con descarga activa. |
| Diseño y geometría | Inspección de imágenes de escritorio claras/oscuras: Nueva pestaña, sugerencias, barra saturada, distintivo privado, tarjeta, historial, descargas, favoritos y Ajustes. Verificado panel debajo de la barra de favoritos, iconos centrados y cierre/acceso a Nueva pestaña al saturar. Cristal: 48 combinaciones simuladas del script real, incluidas 12 con radio 0. En `/borde`, al 120 % se vieron dos botones; al 100 %, tres. | Clic sobre `/borde` no cambió «sin clic»: **inconcluso**, no diagnosticar DPI por ese resultado. No hay PNG exportados. Faltan pares PNG, escalas reales 125/150/200 %, alto contraste, movimiento reducido del sistema, ventana mínima, maximizada, 3440×1440 y activación/desactivación controlada. |
| Pérdida del motor | Actualizar no recuperó una caída real antes del arreglo. Después, simulando la señal, recreó la vista sobre la URL vigente, con zoom 120 % y silencio conservados; no recupera el formulario ni Atrás/Adelante. | Validar tras caída natural en el último código. Cuatro minivolcados del motor señalan `RTSSHooks64.dll` (`0xc0000005`); los cierres del host señalaron `Microsoft.UI.Xaml.dll` (`0xc000027b`). RTSS también aparece cargado en ellos, pero no está probado como causa del cierre del host. No desactivar RTSS en el equipo compartido. |

## Rendimiento comprobado

Release x64, cinco pares válidos con perfiles nuevos y diez pestañas internas, mismo equipo y datos. Un control adicional perdió el motor: excluido solo de la comparación de memoria, no de estabilidad.

| Métrica | Antes → después (mediana y rango) | Interpretación |
| --- | --- | --- |
| Memoria privada conjunta | 503,93 [495,74–550,12] → 309,35 [300,48–365,24] MiB | **−38,6 %** en diez páginas internas, no generalizable a diez sitios. |
| Vistas / procesos WebView2 | 10 → 1 vistas; 15 → 6 procesos | La primera vista se prepara; las demás páginas internas no necesitan controlador. |
| Ventana lista / primera navegación registrada | 746 [683–816] → 699 [614–784] ms; 1.020 [913–1.141] → 1.007 [907–1.194] ms | Rangos solapados; sin mejora concluyente. Primera navegación puede ser `about:blank`, no primera página utilizable. |
| Cambiar pestaña vertical | 30 cambios, 1.109,5 ms de mediana, 655–1.687 ms, p95 1.283 ms | Incluye clic y recuperación del árbol accesible; no es latencia de presentación. Sin referencia. |
| Desplazamiento local | 5 recorridos por configuración; mediana 0,2502 [0,1365–0,2777] núcleos equivalentes con radio 12 y animación vs. 0,2332 [0,1473–0,3731] con radio 0 y sin animación | Se cambiaron dos variables; no concluyente. rAF mediana 8,3 ms y p95 8,4 ms en ambas, no fotogramas presentados. |
| Sesión de 16 min | Última lectura: host 211,93 MiB, siete procesos WebView2 216,84 MiB | Tres sondeos de una ejecución. No demuestra ausencia de fuga. |

Datos: `evidencias/resumen.csv`, `pares.csv`, `muestreo.csv` (ignorar su columna `Tabs`), `cambios-verticales.json`, `scroll.json`, `cpu-scroll.csv` y `sostenida.csv`. Faltan mediciones de primer carácter y primera página utilizable, GPU/presentación, latencias intrínsecas de cierre/despertar/sugerencias y repeticiones complejas para crecimiento residual.

## Registro de defectos y evidencias

| ID | Hallazgo y frecuencia observada | Causa y cambio | Regresión y estado |
| --- | --- | --- | --- |
| FB-01 · P2 | Al alternar pestañas se perdía el texto de la barra o se copiaba el de Nueva pestaña. | Los campos eran compartidos; `AddressDraft`, `Motion`, `Suggest` y `Tabs` separan borradores y vista previa. | Cuatro pruebas unitarias y recorridos con acentos. Verificado, salvo teclado físico inmediato. |
| FB-02 · P1 | Con suspensión desactivada, Dos tapó a Uno. | La visibilidad dependía del ahorro; `UpdateVisibility` y `SetVisible` los separan. | Selección Uno/Dos y sesión final comprobadas. |
| FB-03 · P2 | En diez páginas internas, diez vistas; en unas 44 pestañas dejaron de ser utilizables controles de la barra. | `NeedsSession` evita vistas innecesarias y `TabStripLayout` reserva espacio y limita el ancho tras cerrar con ratón. | 50 pestañas accesibles, cinco casos unitarios de geometría, medidas comparativas. |
| FB-04 · P2 | Una dirección guardada podía llevar el título anterior; detener o descargar podía dejar «Cargando…» en la persistencia. | `TitleChanged` vuelve a guardar la sesión; WebView2 identifica la navegación vigente y no registra las abortadas. | `sesion-dos-despues.json` y `ultimo-corte-*`: verificado. La guarda de reinicio no se probó desde Ajustes. |
| FB-05 · P2 | Una descarga truncada dejaba cinco filas fantasma además de la interrumpida; las descargas simultáneas podían disputar un nombre. | Operaciones sustituidas por el motor y nombres sin reserva; `OnDownloadStarting` consolida reintentos y reserva rutas. Solo se abre un archivo completado y existente. | `ultimo-corte-*`, `homonimos.json`, `sin-total.json`, `cancelacion.json`: verificado en los recorridos descritos. |
| FB-06 · P2 | El acceso frecuente local perdió el puerto; el HTML exportado perdió el favicon. | `MainWindow.Edge` preserva la autoridad de la URI; `BookmarkHtml` emite `ICON_URI` válido. | Navegación al puerto correcto y prueba unitaria roja/verde del HTML. |
| FB-07 · P2 | La privada no tenía etiqueta visible, el botón Detener conservaba el nombre accesible de Actualizar y el panel invadía favoritos. | `MainWindow.xaml`, `UpdateTabChrome` y `ShowManagementPanel`: etiqueta en barra principal, nombre dinámico y posición derivada de su altura. | Imágenes y árbol revisados en escritorio, sin archivos PNG. Cancelar también quedó visible sin puntero. |
| FB-08 · P2 | Radio cero se convertía en doce. | En `page-host.js`, `||` descartaba el cero; `??` conserva la preferencia. | 48 casos en DOM simulado, no prueba visual multi-DPI. |
| FB-09 · P2 | Ctrl+Mayús+K perdía silencio aunque el menú lo conservaba. | `DuplicateTab` unifica ambos recorridos. | `duplicado-antes-2.*` y `duplicado-despues.*`: verificado en Debug. |
| FB-10 · P1 | Cierres intermitentes del host y del motor; Actualizar no revivía el controlador muerto. | Recuperación implementada en `WebView2Session`, `BrowserTab` y `MainWindow`; invalida callbacks antiguos y recrea la vista bajo demanda. No modifica módulos externos. | `modulos-fallo-2.txt`, `modulos-fallo-teclas.txt`, `wer-modulos.csv`, `simulada-*`. Recuperación **simulada**; cierres abiertos. |
| FB-11 · P0 potencial | Un `settings.json` ilegible o incompleto puede hacer que se vacíen datos de sitios. | `PersistSessions` ausente se interpreta como falso; el arranque con persistencia desactivada limpia los datos del motor. | Documentado; no se cambió el contrato. Incidente y decisión en la sección final. |

Otros endurecimientos sin verificación individual de carrera: cierre de temporizadores y miniaturas, adopción antes de eliminar el origen, descartes de callbacks, y evitar sobreescritura de la instantánea al reiniciar. No contar estas guardas como pruebas superadas.

### Inspección de diseño

| Pantalla | Comparación revisada | Archivo/resultado |
| --- | --- | --- |
| Barra con 44–50 pestañas claras | Antes: controles superpuestos. Después: iconos centrados, cierre de la seleccionada y Nueva pestaña disponibles. | `panel-light-*`, `restaurada-final-*`, `ancho-*`; estado y registros, sin PNG. |
| Descargas oscuras con favoritos | Antes: panel empezaba dentro de la barra. Después: panel debajo. Se vieron una fila fallida y el control Cancelar en carga. | `panel-dark-*`, `ultimo-corte-*`; imágenes observadas, no exportadas. |
| Ventana privada clara, navegación y duplicación | Etiqueta visible solo en privada; Actualizar/Detener refleja el estado; dos iconos de silencio tras duplicar. | `inverso-*`, `duplicado-*`; observación real y registros. |
| Sugerencias, tarjeta, historial y Ajustes | Se revisaron los estados disponibles, no una comparación completa de contraste, foco, escalas o temas. | `hist-2000.log`, `carrera-*`; ninguna pareja PNG para un agente externo. |

## Reanudación recomendada

1. **Estabilidad.** En otro entorno Windows de pruebas, con perfil absoluto nuevo y WebView2, repetir las secuencias de la sección siguiente. Registrar versión del runtime, número de fallos/intentos, módulo de excepción y si Actualizar recupera URL, zoom y silencio. No atribuir a RTSS el fallo del host por coincidencia de módulos. Archivo principal: `Browser/WebView2Session.cs`; destino del evento: `MainWindow.Tabs.cs`.
2. **Interacción.** Resolver primero el control del escritorio; medir primer carácter físico en Release y verificar transferencia entre ventanas, reactivación concurrente y clics de geometría. Probar `/borde` también en un navegador de referencia y registrar `pointerdown`/`click`, DPR, zoom y dimensiones, sin tocar ajustes globales.
3. **Cobertura restante.** Completar persistencia/reinicio, descargas tardías y selectores, herramientas de página y matriz visual. Separar CEF y MSIX; no trasladarles las conclusiones de WebView2.

### Reproducciones y controles

Desde la raíz, en dos consolas, con `$b` apuntando al directorio de evidencias de la sesión. Primero comprobar que `127.0.0.1:58654` está libre. Servidor: `$env:FLUX_TEST_PORT='58654'; node "$b\muestras\servidor-local.cjs"`. Para cada variante Debug de producto, preparar variables **antes de abrir el binario**:

```powershell
$env:FLUXBROWSER_PROFILE = Join-Path $env:TEMP "FluxAudit-$([guid]::NewGuid())"
$env:FLUXBROWSER_ENGINE = 'webview2'
New-Item -ItemType Directory -Path $env:FLUXBROWSER_PROFILE | Out-Null
@{PersistSessions=$true; RestoreSession=$true; NewTabBackground=$false; NewTabQuickLinks=$false;
  DownloadDirectory=(Join-Path $env:FLUXBROWSER_PROFILE 'descargas')} |
  ConvertTo-Json | Set-Content (Join-Path $env:FLUXBROWSER_PROFILE 'settings.json') -Encoding UTF8
```

- Fallo intermitente por teclas: preparar `session.json` con `[{"Address":"http://127.0.0.1:58654/uno?marca=DUPLICADO","Title":"Uno local","Pinned":false}]`; usar `$env:FLUXBROWSER_TEST_KEYS='ctrl+shift+m,ctrl+shift+k'` sin otros guiones. Si cae, comprobar si Actualizar vuelve a esa misma URL. Si no cae, deben verse dos pestañas silenciadas.
- Secuencia combinada, en otro perfil nuevo: `$env:FLUXBROWSER_TEST_UI_STEP='1'; $env:FLUXBROWSER_TEST_SLEEP_SECONDS='1'; $env:FLUXBROWSER_TEST_UI='go:http://127.0.0.1:58654/uno|go:http://127.0.0.1:58654/corte|newtab|go:http://127.0.0.1:58654/lento|newtab|newtab-input:prueba Á Ñ|vertical:on|vertical:off|select:0|downloads'`. Esperar el último paso en `logs/app.log`, comprobar una fila truncada, ninguna visita a `/corte` y título correcto. Ninguna de estas dos secuencias garantiza provocar la caída.
- Guion de control Debug: `$env:FLUXBROWSER_TEST_UI_STEP='1'; $env:FLUXBROWSER_TEST_UI='newtab|newtab-input:http://127.0.0.1:58654/uno|newtab-submit|find:prueba|find-off|vertical:on|menu|menu-off|vertical:off'`. Verificar los nueve pasos y una sola vista Uno. Repetir en Release a mano, sin variables `FLUXBROWSER_TEST_*`.
- Prueba manual corta: restaurar `muestras/restaurar-50.json`, localizar `id=50`, verificar que aparece Dos y sigue visible Nueva pestaña. Escribir en la barra sin enviar, cambiar y volver, confirmar borrador y descartar con Esc. En una privada, abrir una marca distinta y descargar un archivo; comprobar que solo aparecen las visitas normales en sesión e historial. Visitar `/corte` desde Uno; debe seguir visible Uno y quedar una sola fila incompleta.

## Decisiones reservadas

| Prioridad | Propuesta no implementada | Aceptación, coste y riesgos |
| --- | --- | --- |
| 1 (recomendada) | Protección al desactivar «Mantener las sesiones iniciadas» o leer ajustes dañados. Usuarios con sesiones iniciadas: Ajustes → Perfiles → interruptor → aviso con Cancelar; durante el inicio, aviso y una salida no destructiva si los ajustes no se pueden leer. | Un ajuste truncado o incompleto no debe eliminar datos existentes sin decisión explícita. Mantener la elección legítima de no persistir; revisar privacidad. Coste medio, sin carga de fondo necesaria. |
| 2 | Recuperación selectiva después de un cierre inesperado. Usuario con muchas pestañas: aviso en Nueva pestaña → revisar lista normal → abrir solo las elegidas. | Diez elegidas de 50, ninguna privada, carga diferida y descartable. Coste medio; diseñar retención y recuperación sin registrar información privada. |
| 3 | Explicar por qué una pestaña oculta no se suspende. Usuario habitual: tarjeta o menú de la pestaña → estado y motivo: carga, audio o descarga. | El motivo cambia al terminar la actividad sin despertar la vista ni añadir sondeo permanente. Coste bajo a medio; información solo local. |

No apagar el cristal por defecto: la medición de desplazamiento no lo justifica. Hubo un **incidente en el perfil de pruebas autorizado**: al configurar inicialmente ese perfil se omitió `PersistSessions`; el motor pudo vaciar datos preexistentes de sitios, cuya existencia y recuperación no se pudieron confirmar. Solo se respaldó `session.json`. Se corrigió el ajuste, no se restauró ni se siguió usando ese perfil. Los ensayos posteriores usaron perfiles desechables.
