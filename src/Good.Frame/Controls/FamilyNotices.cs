using Good.Family.Client;
using Good.Family.Client.Views;

namespace Good.Frame.Controls;

/// <summary>
/// Place this over the top edge of a game page. It is empty until playtime runs low, then shows a small notice
/// that does not pause the game. Pages without it get a simple dialog instead.
/// </summary>
public sealed class FamilyNotices : ContentView
{
    private GoodFrameShell? _shell;

    public FamilyNotices()
    {
        VerticalOptions = LayoutOptions.Start;
        InputTransparent = true;
        CascadeInputTransparent = false;
        Loaded += (_, _) =>
        {
            _shell = GoodFrameShell.Current;
            if (_shell is not null)
            {
                _shell.WarningRequested += OnWarning;
            }
        };
        Unloaded += (_, _) =>
        {
            if (_shell is not null)
            {
                _shell.WarningRequested -= OnWarning;
            }
        };
    }

    private void OnWarning(object? sender, TimeWarningEventArgs e)
    {
        var view = new TimeWarningView(_shell!.Strings, e.Remaining);
        view.Dismissed += (_, _) => Content = null;
        Content = view;
    }
}
