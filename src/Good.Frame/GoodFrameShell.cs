using Good.Family.Client;
using Good.Family.Client.Views;

namespace Good.Frame;

/// <summary>
/// Owns the app window. It shows the family screens until a session runs, then the game, and returns
/// to the family screens as soon as the session ends for any reason.
/// </summary>
public sealed class GoodFrameShell
{
    private readonly FamilyClient _client;
    private readonly IGoodGame _game;
    private readonly FamilyStrings _strings;
    private readonly FamilyTheme _theme;
    private readonly IFamilyAppLauncher _launcher;
    private Window? _window;
    private FamilyGatePage? _gate;
    private int _shownSession;
#if WINDOWS
    private bool _closing;
#endif

    public GoodFrameShell(FamilyClient client, IGoodGame game, FamilyStrings strings, FamilyTheme theme, IFamilyAppLauncher launcher)
    {
        ArgumentNullException.ThrowIfNull(client);
        _client = client;
        _game = game;
        _strings = strings;
        _theme = theme;
        _launcher = launcher;
        client.StateChanged += (_, _) => _window?.Dispatcher.Dispatch(Update);
        client.TimeWarning += (_, e) => _window?.Dispatcher.Dispatch(() => ShowWarning(e.Remaining, retry: true));
    }

    public FamilyClient Family => _client;

    internal static GoodFrameShell? Current { get; private set; }

    internal FamilyStrings Strings => _strings;

    /// <summary>Raised on the UI thread when five minutes or less remain. FamilyNotices handles it when present.</summary>
    internal event EventHandler<TimeWarningEventArgs>? WarningRequested;

    /// <summary>Return this from Application.CreateWindow.</summary>
    public Window CreateWindow(string title)
    {
        if (_window is not null)
        {
            // Android can recreate its activity while the app keeps running; the session simply continues.
            _shownSession = 0;
        }
        else
        {
            _theme.Apply(Application.Current ?? throw new InvalidOperationException("Create the window from the running application."));
        }

        Current = this;
        _gate = new FamilyGatePage(_client, _strings, _launcher);
        var window = _window = new Window(_gate) { Title = title };
#if WINDOWS
        // A visible but inactive window is not foreground play on Windows.
        window.Deactivated += (_, _) => Track(_client.OnBackgroundAsync());
        window.Activated += (_, _) => Track(_client.OnForegroundAsync());
        window.HandlerChanged += (_, _) => SaveBeforeClosing(window);
#else
        window.Stopped += (_, _) => EnterBackground();
        window.Resumed += (_, _) => Track(_client.OnForegroundAsync());
#endif
        window.Created += (_, _) => Track(_client.OnForegroundAsync());
        Track(_client.InitializeAsync());
        Update();
        return window;
    }

    /// <summary>Saves and shows the player picker. Offer it on the main menu, not during play.</summary>
    public Task<bool> SwitchPlayerAsync() => _client.SwitchPlayerAsync();

    private void Update()
    {
        if (_window is not { } window)
        {
            return;
        }

        if (_client.State == FamilyClientState.Playing && _client.CurrentProfile is { } player)
        {
            if (_shownSession != _client.SessionNumber)
            {
                _shownSession = _client.SessionNumber;
                window.Page = _game.CreateMainPage(player);
            }
        }
        else if (window.Page != _gate)
        {
            // Replacing the root also removes every game page and dialog above it.
            _shownSession = 0;
            window.Page = _gate;
        }
    }

    private void ShowWarning(TimeSpan remaining, bool retry)
    {
        if (WarningRequested is { } handler)
        {
            handler(this, new TimeWarningEventArgs(remaining));
        }
        else if (retry)
        {
            // A session that starts with little time warns before its page has finished loading.
            _window?.Dispatcher.DispatchDelayed(TimeSpan.FromSeconds(1), () => ShowWarning(remaining, retry: false));
        }
        else if (_window?.Page is { } page && page != _gate)
        {
            _ = page.DisplayAlertAsync(string.Empty, FamilyStrings.Text(_strings.WarningFormat, _strings.Duration(remaining)), _strings.Dismiss);
        }
    }

    private static async void Track(Task work)
    {
        try
        {
            await work;
        }
        catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException)
        {
            // The app is shutting down.
        }
    }

    private void EnterBackground()
    {
#if IOS
        // Without this iOS may suspend the app before the save and the last usage are written.
        var app = UIKit.UIApplication.SharedApplication;
        var id = app.BeginBackgroundTask("GoodFrameSave", null);
        Track(FinishAsync());

        async Task FinishAsync()
        {
            try
            {
                await _client.OnBackgroundAsync();
            }
            finally
            {
                app.EndBackgroundTask(id);
            }
        }
#else
        Track(_client.OnBackgroundAsync());
#endif
    }

#if WINDOWS
    private void SaveBeforeClosing(Window window)
    {
        if (window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window native)
        {
            return;
        }

        native.AppWindow.Closing += async (_, e) =>
        {
            if (_closing)
            {
                return;
            }

            e.Cancel = true;
            _closing = true;
            try
            {
                await _client.OnBackgroundAsync();
            }
            catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException)
            {
            }

            native.Close();
        };
    }
#endif
}
