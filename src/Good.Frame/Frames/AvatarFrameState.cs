namespace Good.Frame.Frames;

/// <summary>
/// One player's earned and equipped frames in one game. The game stores it inside that player's save.
/// Earning never equips, and nothing earned can expire.
/// </summary>
public sealed record AvatarFrameState(IReadOnlyList<string> Earned, string? Equipped)
{
    public static AvatarFrameState Empty { get; } = new([], null);

    public bool Has(string frameId) => Earned.Contains(frameId, StringComparer.Ordinal);

    /// <summary>Returns the same instance when the frame was already earned, so the reward is announced only once.</summary>
    public AvatarFrameState Earn(string frameId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(frameId);
        return Has(frameId) ? this : this with { Earned = [.. Earned, frameId] };
    }

    /// <summary>Equips an earned frame, or none with null.</summary>
    public AvatarFrameState Equip(string? frameId) => frameId is null || Has(frameId)
        ? this with { Equipped = frameId }
        : throw new InvalidOperationException("Only an earned frame can be equipped.");
}

/// <summary>Text for the frame screens. Localize by passing your own instance.</summary>
public sealed record AvatarFrameStrings
{
    public string Unlocked { get; init; } = "New frame unlocked";
    public string Equip { get; init; } = "Equip Frame";
    public string Later { get; init; } = "Maybe Later";
    public string Choose { get; init; } = "Avatar frames";
    public string None { get; init; } = "No frame";
    public string Done { get; init; } = "Done";
    public string Equipped { get; init; } = "Equipped";
}
