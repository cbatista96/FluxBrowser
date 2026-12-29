using CefSharp;
using CefSharp.Handler;

namespace FluxBrowser.Browser;

internal sealed class BrowserDisplayHandler(Action<string> faviconChanged, Action<bool> fullscreenChanged) : DisplayHandler
{
    protected override void OnFaviconUrlChange(IWebBrowser chromiumWebBrowser, IBrowser browser, IList<string> urls)
    {
        string? address = urls.FirstOrDefault(WebAddress.IsHttp);
        if (address is not null) faviconChanged(address);
    }

    protected override void OnFullscreenModeChange(IWebBrowser chromiumWebBrowser, IBrowser browser, bool fullscreen) => fullscreenChanged(fullscreen);
}
