using Good.Family.Client;
using Good.Family.Client.Views;
using Good.Frame.Frames;

namespace Good.Frame.Samples;

public partial class SampleMenuPage : ContentPage
{
    private readonly SampleGame _game;
    private readonly FamilyClient _family = IPlatformApplication.Current!.Services.GetRequiredService<FamilyClient>();
    private readonly FamilyDeleteGuard _deleteGuard = IPlatformApplication.Current!.Services.GetRequiredService<FamilyDeleteGuard>();

    public SampleMenuPage(SampleGame game)
    {
        _game = game;
        InitializeComponent();
        TitleLabel.Text = SampleInfo.Title;
        Loaded += (_, _) => _family.StateChanged += OnFamilyChanged;
        Unloaded += (_, _) => _family.StateChanged -= OnFamilyChanged;
        Show();
    }

    private void OnFamilyChanged(object? sender, EventArgs e) => Dispatcher.Dispatch(Show);

    private void Show()
    {
        TapsLabel.Text = $"{_game.Taps} taps";
        var left = _family.CurrentProfile?.Remaining;
        TimeLabel.Text = $"{_family.Mode}: {(left is { } t ? $"{(int)t.TotalSeconds} seconds left" : "no limit")}";
        Badge.AvatarFrame = _game.EquippedFrame;
    }

    private async void OnReset(object? sender, EventArgs e)
    {
        // Always ask first; the guard returns at once for a player without Prevent In-Game Deletes.
        if (await _deleteGuard.AllowAsync(this, "Reset taps")
            && await DisplayAlertAsync("Reset taps?", "This can't be undone.", "Reset", "Cancel"))
        {
            await _game.ResetTapsAsync();
            Show();
        }
    }

    private async void OnTap(object? sender, EventArgs e)
    {
        var earned = _game.Tap();
        Show();
        if (earned && await FrameRewardPage.ShowAsync(Navigation, SampleGame.RewardFrame, _family))
        {
            await _game.EquipAsync(SampleGame.RewardFrame.Id);
            Show();
        }
    }

    private async void OnFrames(object? sender, EventArgs e) => await Navigation.PushModalAsync(new FrameGalleryPage(
        [SampleGame.RewardFrame],
        _game.Frames,
        _family,
        async id =>
        {
            await _game.EquipAsync(id);
            Show();
        }));
}
