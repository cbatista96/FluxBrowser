# Known issues

| Area | Status in 0.9.3 |
| --- | --- |
| Zoom | When zoomed, frames from other sites and embedded PDFs look slightly softer. Ctrl+wheel does not change zoom. |
| CEF | Experimental fallback in the GitHub build. It runs without Chromium's sandbox and requires a compatible GPU. Use WebView2 for everyday browsing. |
| Input and accessibility | Physical keyboard, IME, touch, screen reader, high contrast and display scaling other than 100% still need broader testing. |
| Downloads | Files stay on disk. The download panel clears its list when the window closes. |
| WebView2 | If the browser process stops, **Refresh** tries to reopen the address in a new view. Unsent form content and that view's Back and Forward history are not recovered. |
| WebView2 | RivaTuner Statistics Server (included with MSI Afterburner) could crash the engine. Flux Browser now asks it to stay out of its processes (`RTSSHooksCompatibility=0`), so its FPS overlay is not shown in Flux Browser or in apps opened directly from it. |
| Downloads | If the engine stops during a download, the received part is kept as `name.incompleto`. It cannot be resumed. |
| Profile | If `settings.json` is damaged or incomplete, Flux Browser uses default settings, keeps site data and shows a warning at startup. It only clears that data at startup when the file explicitly says `"PersistSessions": false`. |
| Windows signing | The preview EXE awaits Authenticode signing. GitHub attestation and SHA-256 are available for downloads. |

[Report an issue](https://github.com/cbatista96/FluxBrowser/issues/new/choose). If helpful, attach a reviewed excerpt of `%LOCALAPPDATA%\FluxBrowser\logs\app.log`. See the [changelog](../CHANGELOG.en.md) for fixes by version.
