using Good.Family.Client;

namespace Good.Frame.Frames;

/// <summary>Announces one newly earned frame. Closing it in any way other than Equip Frame equips nothing.</summary>
public partial class FrameRewardPage : ContentPage
{
    private readonly TaskCompletionSource<bool> _result = new();

    private FrameRewardPage(AvatarFrame frame, FamilyClient family, AvatarFrameStrings text)
    {
        InitializeComponent();
        TitleLabel.Text = text.Unlocked;
        NameLabel.Text = frame.Name;
        EquipButton.Text = text.Equip;
        LaterButton.Text = text.Later;
        if (family.CurrentProfile is { } player)
        {
            _ = Preview.ShowAsync(player.Avatar, () => family.GetPhotoAsync(player.Id), frame);
        }

        EquipButton.Clicked += (_, _) => _result.TrySetResult(true);
        LaterButton.Clicked += (_, _) => _result.TrySetResult(false);
        Unloaded += (_, _) => _result.TrySetResult(false);
    }

    /// <summary>True when the player chose Equip Frame.</summary>
    public static async Task<bool> ShowAsync(INavigation navigation, AvatarFrame frame, FamilyClient family, AvatarFrameStrings? text = null)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(family);
        var page = new FrameRewardPage(frame, family, text ?? new AvatarFrameStrings());
        await navigation.PushModalAsync(page);
        var equip = await page._result.Task;
        if (navigation.ModalStack.Contains(page))
        {
            await navigation.PopModalAsync();
        }

        return equip;
    }

    protected override bool OnBackButtonPressed()
    {
        _result.TrySetResult(false);
        return true;
    }
}
