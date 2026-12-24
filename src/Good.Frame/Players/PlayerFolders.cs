using Good.Family.Client;

namespace Good.Frame.Players;

/// <summary>
/// Optional helper for games that keep saves in files: one folder per player ID, plus safe adoption of saves
/// from before profiles existed. Folders are only ever renamed, never merged, overwritten or deleted.
/// </summary>
/// <param name="root">A folder owned by this game.</param>
/// <param name="preProfileFolder">Where the game stored its single save before it had profiles, or null.</param>
/// <param name="time">Clock, for naming saves that were set aside.</param>
public sealed class PlayerFolders(string root, string? preProfileFolder = null, TimeProvider? time = null)
{
    private readonly string _players = Path.Combine(root, "players");
    private readonly string _kept = Path.Combine(root, "kept");

    /// <summary>The player's folder, created when needed. Always keyed by ID, never by name or position.</summary>
    public string Open(Guid playerId)
    {
        var folder = Folder(playerId);
        Directory.CreateDirectory(folder);
        return folder;
    }

    /// <summary>The folder without creating it, for reading a summary on the picker.</summary>
    public string? Find(Guid playerId) => HasData(Folder(playerId)) ? Folder(playerId) : null;

    public bool HasPreProfileData() => preProfileFolder is not null && HasData(preProfileFolder);

    /// <summary>Implements <see cref="IGameProfileHost.MigrateAsync"/>. Safe to repeat after an interruption.</summary>
    public MigrationResult Migrate(MigrationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var source = request.FromProfileId is { } from ? Folder(from) : preProfileFolder;
        var target = Folder(request.ToProfileId);
        if (source is null || !HasData(source) || source == target)
        {
            return MigrationResult.Completed;
        }

        if (HasData(target))
        {
            switch (request.Resolution)
            {
                case MigrationResolution.KeepTarget:
                    SetAside(source);
                    return MigrationResult.Completed;
                case MigrationResolution.UseSource:
                    SetAside(target);
                    break;
                default:
                    return MigrationResult.Conflict;
            }
        }

        // Renaming on the same volume is atomic. If the app stops before it, the source is simply still there.
        Directory.CreateDirectory(_players);
        if (Directory.Exists(target))
        {
            Directory.Delete(target); // Throws unless empty.
        }

        Directory.Move(source, target);
        return MigrationResult.Completed;
    }

    private static bool HasData(string folder) => Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any();

    private string Folder(Guid id) => Path.Combine(_players, id.ToString("D"));

    private void SetAside(string folder)
    {
        Directory.CreateDirectory(_kept);
        var stamp = (time ?? TimeProvider.System).GetUtcNow().ToString("yyyyMMdd-HHmmss-fff", System.Globalization.CultureInfo.InvariantCulture);
        Directory.Move(folder, Path.Combine(_kept, $"{Path.GetFileName(folder)}-{stamp}"));
    }
}
