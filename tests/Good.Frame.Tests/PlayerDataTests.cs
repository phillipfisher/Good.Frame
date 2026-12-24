using Good.Family.Client;
using Good.Frame.Frames;
using Good.Frame.Players;

namespace Good.Frame.Tests;

public sealed class PlayerDataTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("goodframe").FullName;
    private readonly Guid _a = Guid.NewGuid();
    private readonly Guid _b = Guid.NewGuid();
    private readonly PlayerFolders _folders;

    public PlayerDataTests() => _folders = new PlayerFolders(Path.Combine(_dir, "game"), Path.Combine(_dir, "old"));

    public void Dispose() => Directory.Delete(_dir, true);

    private void Write(Guid id, string text) => File.WriteAllText(Path.Combine(_folders.Open(id), "save"), text);

    private string? Read(Guid id) => _folders.Find(id) is { } f ? File.ReadAllText(Path.Combine(f, "save")) : null;

    private string[] Everything() => [.. Directory.GetFiles(_dir, "save", SearchOption.AllDirectories).Select(File.ReadAllText).Order(StringComparer.Ordinal)];

    [Fact]
    public void Looking_for_a_save_does_not_create_one()
    {
        Assert.Null(_folders.Find(_a));
        _folders.Open(_a);
        Assert.Null(_folders.Find(_a)); // an empty folder is not progress
    }

    [Fact]
    public void Save_from_before_profiles_is_adopted_once()
    {
        Directory.CreateDirectory(Path.Combine(_dir, "old"));
        File.WriteAllText(Path.Combine(_dir, "old", "save"), "old");
        Assert.True(_folders.HasPreProfileData());
        _folders.Open(_a);
        Assert.Equal(MigrationResult.Completed, _folders.Migrate(new MigrationRequest(null, _a)));
        Assert.Equal("old", Read(_a));
        Assert.False(_folders.HasPreProfileData());
        Assert.Equal(MigrationResult.Completed, _folders.Migrate(new MigrationRequest(null, _a))); // repeatable
    }

    [Fact]
    public void Conflict_changes_nothing()
    {
        Write(_a, "a");
        Write(_b, "b");
        Assert.Equal(MigrationResult.Conflict, _folders.Migrate(new MigrationRequest(_a, _b)));
        Assert.Equal(("a", "b"), (Read(_a), Read(_b)));
    }

    [Theory]
    [InlineData(MigrationResolution.KeepTarget, "b")]
    [InlineData(MigrationResolution.UseSource, "a")]
    public void Resolving_a_conflict_keeps_both_saves_on_disk(MigrationResolution resolution, string current)
    {
        Write(_a, "a");
        Write(_b, "b");
        Assert.Equal(MigrationResult.Completed, _folders.Migrate(new MigrationRequest(_a, _b, resolution)));
        Assert.Equal((null, current), (Read(_a), Read(_b)));
        Assert.Equal(["a", "b"], Everything());
    }

    [Fact]
    public void Frames_are_earned_once_and_never_equipped_automatically()
    {
        var state = AvatarFrameState.Empty.Earn("star");
        Assert.Null(state.Equipped);
        Assert.Same(state, state.Earn("star"));
        Assert.Equal("star", state.Equip("star").Equipped);
        Assert.Null(state.Equip("star").Equip(null).Equipped);
        Assert.Throws<InvalidOperationException>(() => state.Equip("leaf"));
    }
}
