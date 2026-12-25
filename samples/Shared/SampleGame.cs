using System.Text.Json;
using Good.Family.Client;
using Good.Family.Core;
using Good.Frame;
using Good.Frame.Frames;
using Good.Frame.Players;

namespace Good.Frame.Samples;

public sealed record SampleSave(int Taps, IReadOnlyList<string> Earned, string? Equipped);

/// <summary>A one-button game. Everything it stores is synthetic and belongs to this app only.</summary>
public sealed class SampleGame : IGoodGame
{
    public const int TapsForFrame = 10;
    private readonly PlayerFolders _folders = new(
        Path.Combine(FileSystem.Current.AppDataDirectory, "sample"),
        Path.Combine(FileSystem.Current.AppDataDirectory, "before-profiles"));

    private Guid? _player;

    public static AvatarFrame RewardFrame { get; } = new(SampleInfo.FrameId, SampleInfo.FrameName, ImageSource.FromFile(SampleInfo.FrameImage));

    public int Taps { get; private set; }

    public AvatarFrameState Frames { get; private set; } = AvatarFrameState.Empty;

    public AvatarFrame? EquippedFrame => Frames.Equipped == RewardFrame.Id ? RewardFrame : null;

    public Page CreateMainPage(ProfileSummary player) => new NavigationPage(new SampleMenuPage(this));

    public async Task<GameProfileInfo> GetInfoAsync(Guid profileId, CancellationToken cancellationToken)
    {
        if (_folders.Find(profileId) is not { } folder || await ReadAsync(folder, cancellationToken) is not { } save)
        {
            return new GameProfileInfo();
        }

        return new GameProfileInfo($"{save.Taps} taps", save.Equipped == RewardFrame.Id ? RewardFrame : null);
    }

    public async Task LoadAsync(ProfileSummary profile, CancellationToken cancellationToken)
    {
        var save = await ReadAsync(_folders.Open(profile.Id), cancellationToken) ?? new SampleSave(0, [], null);
        Taps = save.Taps;
        Frames = new AvatarFrameState(save.Earned, save.Equipped);
        _player = profile.Id;
    }

    public async Task SaveAsync(Guid profileId, CancellationToken cancellationToken)
    {
        if (_player != profileId)
        {
            return;
        }

        var path = Path.Combine(_folders.Open(profileId), "save.json");
        await File.WriteAllBytesAsync(path + ".tmp", JsonSerializer.SerializeToUtf8Bytes(new SampleSave(Taps, Frames.Earned, Frames.Equipped)), cancellationToken);
        File.Move(path + ".tmp", path, overwrite: true);
    }

    public async Task SaveAndCloseAsync(Guid profileId, SessionEndReason reason, CancellationToken cancellationToken)
    {
        await SaveAsync(profileId, cancellationToken);
        _player = null;
    }

    public Task<bool> HasPreProfileDataAsync(CancellationToken cancellationToken) => Task.FromResult(_folders.HasPreProfileData());

    public Task<MigrationResult> MigrateAsync(MigrationRequest request, CancellationToken cancellationToken) => Task.FromResult(_folders.Migrate(request));

    /// <summary>True when this tap earned the frame.</summary>
    public bool Tap()
    {
        Taps++;
        if (Taps < TapsForFrame || Frames.Has(RewardFrame.Id))
        {
            return false;
        }

        Frames = Frames.Earn(RewardFrame.Id);
        return true;
    }

    public Task ResetTapsAsync()
    {
        Taps = 0;
        return SaveAsync(_player!.Value, CancellationToken.None);
    }

    public Task EquipAsync(string? frameId)
    {
        Frames = Frames.Equip(frameId);
        return SaveAsync(_player!.Value, CancellationToken.None);
    }

    private static async Task<SampleSave?> ReadAsync(string folder, CancellationToken cancellationToken)
    {
        var path = Path.Combine(folder, "save.json");
        return File.Exists(path) ? JsonSerializer.Deserialize<SampleSave>(await File.ReadAllBytesAsync(path, cancellationToken)) : null;
    }
}
