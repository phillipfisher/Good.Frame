using Good.Family.Client;
using Good.Family.Client.Views;

namespace Good.Frame.Frames;

/// <summary>Every earned frame plus "No frame". Frames that are not earned yet are not teased here.</summary>
public partial class FrameGalleryPage : ContentPage
{
    private readonly IReadOnlyList<AvatarFrame> _frames;
    private readonly FamilyClient _family;
    private readonly AvatarFrameStrings _text;
    private readonly Func<string?, Task> _equip;
    private AvatarFrameState _state;

    /// <param name="frames">All frames this game defines.</param>
    /// <param name="state">The player's current state.</param>
    /// <param name="family">The client, for the player's avatar.</param>
    /// <param name="equip">Stores the choice in the player's save. Null means no frame.</param>
    /// <param name="text">Localized text.</param>
    public FrameGalleryPage(IReadOnlyList<AvatarFrame> frames, AvatarFrameState state, FamilyClient family, Func<string?, Task> equip, AvatarFrameStrings? text = null)
    {
        _frames = frames;
        _state = state;
        _family = family;
        _equip = equip;
        _text = text ?? new AvatarFrameStrings();
        InitializeComponent();
        TitleLabel.Text = _text.Choose;
        DoneButton.Text = _text.Done;
        DoneButton.Clicked += async (_, _) => await Navigation.PopModalAsync();
        Show();
    }

    private void Show()
    {
        Items.Children.Clear();
        Items.Children.Add(Build(null));
        foreach (var frame in _frames.Where(f => _state.Has(f.Id)))
        {
            Items.Children.Add(Build(frame));
        }
    }

    private View Build(AvatarFrame? frame)
    {
        var equipped = _state.Equipped == frame?.Id;
        var name = frame?.Name ?? _text.None;
        var avatar = new AvatarView { Size = 110, HorizontalOptions = LayoutOptions.Center };
        if (_family.CurrentProfile is { } player)
        {
            _ = avatar.ShowAsync(player.Avatar, () => _family.GetPhotoAsync(player.Id), frame);
        }

        var label = new Label { Text = equipped ? $"{name}\n✓ {_text.Equipped}" : name, Style = (Style)Resources["FamilyNote"] };
        AutomationProperties.SetIsInAccessibleTree(label, false);
        var button = new Button { BackgroundColor = Colors.Transparent, CornerRadius = 18, AutomationId = "frame-" + (frame?.Id ?? "none") };
        SemanticProperties.SetDescription(button, equipped ? $"{name}, {_text.Equipped}" : name);
        button.Clicked += async (_, _) =>
        {
            await _equip(frame?.Id);
            _state = _state.Equip(frame?.Id);
            Show();
        };
        return new Border
        {
            Margin = 6,
            WidthRequest = 150,
            Style = (Style)Resources["FamilyCard"],
            Content = new Grid { Children = { new VerticalStackLayout { Padding = 12, Spacing = 6, Children = { avatar, label } }, button } },
        };
    }
}
