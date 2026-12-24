using Good.Family.Client;
using Good.Family.Client.Views;

namespace Good.Frame.Controls;

/// <summary>Main-menu badge with the current player's avatar, game frame and name. Tapping it switches player.</summary>
public sealed class PlayerBadge : ContentView
{
    private readonly AvatarView _avatar = new() { Size = 56 };
    private readonly Label _name = new() { VerticalOptions = LayoutOptions.Center, FontSize = 17, FontAttributes = FontAttributes.Bold };
    private readonly Button _button = new() { BackgroundColor = Colors.Transparent, AutomationId = "switch-player" };
    private GoodFrameShell? _shell;

    public PlayerBadge()
    {
        _name.SetDynamicResource(Label.TextColorProperty, "FamilyText");
        _name.SetDynamicResource(Label.FontFamilyProperty, "FamilyFont");
        AutomationProperties.SetIsInAccessibleTree(_name, false);
        HorizontalOptions = LayoutOptions.Start;
        Content = new Grid { Children = { new HorizontalStackLayout { Spacing = 8, Padding = new Thickness(4, 4, 14, 4), Children = { _avatar, _name } }, _button } };
        _button.Clicked += async (_, _) =>
        {
            if (_shell is not null)
            {
                await _shell.SwitchPlayerAsync();
            }
        };
        Loaded += (_, _) =>
        {
            _shell = GoodFrameShell.Current;
            if (_shell is not null)
            {
                _shell.Family.StateChanged += OnChanged;
                Refresh();
            }
        };
        Unloaded += (_, _) =>
        {
            if (_shell is not null)
            {
                _shell.Family.StateChanged -= OnChanged;
            }
        };
    }

    /// <summary>The frame the player equipped in this game, or null.</summary>
    public AvatarFrame? AvatarFrame
    {
        get;
        set
        {
            field = value;
            Refresh();
        }
    }

    private void OnChanged(object? sender, EventArgs e) => Dispatcher.Dispatch(Refresh);

    private void Refresh()
    {
        if (_shell?.Family is not { CurrentProfile: { } player } family)
        {
            return;
        }

        _name.Text = player.Name;
        SemanticProperties.SetDescription(_button, $"{player.Name}, {_shell.Strings.SwitchPlayer}");
        _ = _avatar.ShowAsync(player.Avatar, () => family.GetPhotoAsync(player.Id), AvatarFrame);
    }
}
