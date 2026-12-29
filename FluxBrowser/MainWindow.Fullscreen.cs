using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using FluxBrowser.Browser;

namespace FluxBrowser;

/// <summary>
/// Full screen: F11 hides the bars until the pointer reaches the top edge (or a shortcut needs them); an element of the page that asks
/// for it (a video) gets the whole screen and the bars stay away until the page gives it back.
/// </summary>
public sealed partial class MainWindow
{
    private bool _fullscreen;
    private bool _barsRevealed;
    private IWebSession? _pageFullscreen;
    private DispatcherQueueTimer? _barsTimer;

    private bool BarsHidden => _pageFullscreen is not null || (_fullscreen && !_barsRevealed);

    private void ToggleFullscreen()
    {
        if (_pageFullscreen is { } session)
        {
            // Like other browsers, F11 over a full-screen video leaves full screen altogether.
            _pageFullscreen = null;
            _fullscreen = false;
            session.ExitFullscreen();
        }
        else _fullscreen = !_fullscreen;
        ApplyFullscreen();
    }

    private void OnPageFullscreen(BrowserTab tab, IWebSession session, bool on)
    {
        if (on && tab != _activeTab) { session.ExitFullscreen(); return; }
        if (!on && _pageFullscreen != session) return;
        _pageFullscreen = on ? session : null;
        if (on) { HideMenu(); HideTabCard(); if (ManagementPanel.Visibility == Visibility.Visible) CloseManagement(); }
        ApplyFullscreen();
    }

    /// <summary>The page that filled the screen is no longer the one shown (another tab, closed, or its engine is gone).</summary>
    private void LeaveStalePageFullscreen()
    {
        if (_pageFullscreen is not { } session || session == _activeTab?.SessionIfCreated) return;
        _pageFullscreen = null;
        session.ExitFullscreen();
        ApplyFullscreen();
    }

    private void ApplyFullscreen()
    {
        if (_closing) return;
        _barsRevealed = false;
        _barsTimer?.Stop();
        AppWindowPresenterKind wanted = _fullscreen || _pageFullscreen is not null ? AppWindowPresenterKind.FullScreen : AppWindowPresenterKind.Overlapped;
        if (AppWindow.Presenter.Kind != wanted)
        {
            // A custom title bar keeps a one-pixel black line along the top of the screen.
            ExtendsContentIntoTitleBar = wanted != AppWindowPresenterKind.FullScreen;
            AppWindow.SetPresenter(wanted);
            _dragRect = null; // the drag area belongs to the title bar that was just replaced
            if (AddressBox.FocusState == FocusState.Unfocused) FocusPage(); // replacing it also takes the keyboard away from the page
        }
        LayoutBars();
    }

    private void FullscreenEdge_PointerEntered(object sender, PointerRoutedEventArgs args) => RevealBars();

    /// <summary>Brings the bars back over a window in F11 mode; they leave again once nothing in them is being used.</summary>
    private void RevealBars()
    {
        if (!_fullscreen || _pageFullscreen is not null || _barsRevealed || _closing) return;
        _barsRevealed = true;
        LayoutBars();
        PageGrid.UpdateLayout(); // what was collapsed must be measured before it can take the focus
        if (_barsTimer is null)
        {
            _barsTimer = DispatcherQueue.CreateTimer();
            _barsTimer.Interval = TimeSpan.FromMilliseconds(300);
            _barsTimer.Tick += (_, _) =>
            {
                if (_closing || !_barsRevealed) { _barsTimer.Stop(); return; }
                if (BarsInUse()) return;
                _barsTimer.Stop();
                _barsRevealed = false;
                LayoutBars();
            };
        }
        _barsTimer.Start();
    }

    private bool BarsInUse()
    {
        if (_dragTab is not null || AddressBox.FocusState != FocusState.Unfocused || MenuBorder.Visibility == Visibility.Visible ||
            ManagementPanel.Visibility == Visibility.Visible) return true;
        if (!GetCursorPos(out NativePoint cursor)) return false;
        double x = (cursor.X - AppWindow.Position.X) / Scale, y = (cursor.Y - AppWindow.Position.Y) / Scale;
        return x >= 0 && x < RootGrid.ActualWidth && y >= 0 && (y < ToolbarHeight + 12 || x < SidebarColumn.ActualWidth);
    }

    private void FocusAddress()
    {
        RevealBars();
        AddressBox.Focus(FocusState.Programmatic);
        AddressBox.SelectAll();
    }

    /// <summary>Shows, hides and places the tab strip, the toolbar and everything that hangs from them.</summary>
    private void LayoutBars()
    {
        bool bars = !BarsHidden, vertical = Preferences.VerticalTabs;
        static Visibility When(bool shown) => shown ? Visibility.Visible : Visibility.Collapsed;
        SidebarColumn.Width = new GridLength(bars && vertical ? Preferences.SidebarWidth : 0);
        Sidebar.Visibility = VerticalTitleBar.Visibility = When(bars && vertical);
        TabStripHost.Visibility = When(bars && !vertical);
        Chrome.Visibility = When(bars);
        FullscreenEdge.Visibility = When(!bars && _pageFullscreen is null);
        Chrome.Margin = new Thickness(0, 36, 0, 0);
        Chrome.Height = 42 + (Preferences.ShowBookmarks ? 30 : 0);
        BookmarksRow.Height = new GridLength(Preferences.ShowBookmarks ? 30 : 0);
        BookmarksBar.Visibility = When(Preferences.ShowBookmarks);
        // The new-tab page runs under the bars; its content starts where it used to (110 below the toolbar).
        NewTabLayout.Margin = new Thickness(32, ToolbarHeight + 110, 32, 40);
        BarBase.Height = InternalBarGlass.Height = ToolbarHeight;
        SettingsPagePanel.Margin = new Thickness(0, ToolbarHeight, 0, 0);
        ResizeManagement();
        ErrorBar.Margin = new Thickness(16, ToolbarHeight + 8, 16, 0);
        FindPanel.Margin = new Thickness(0, ToolbarHeight + 8, 16, 0);
        LoadBar.Margin = new Thickness(0, Math.Max(0, ToolbarHeight - 2), 0, 0);
        FitToolbar();
        UpdateGlassRegions();
        ResizeBrowser();
        UpdateDragRegions();
    }
}
