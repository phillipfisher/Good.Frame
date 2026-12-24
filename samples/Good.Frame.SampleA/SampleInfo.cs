using Good.Family.Client;

namespace Good.Frame.Samples;

public static class SampleInfo
{
    public const string GameId = "sample-a";
    public const string Title = "Sample A";
    public const string FrameId = "sample-a-reward";
    public const string FrameName = "Star ring";
    public const string FrameImage = "reward_frame.png";

    /// <summary>Only colors differ. The shared screens keep their behavior.</summary>
    public static FamilyTheme Theme { get; } = FamilyTheme.Default with
    {
        Light = FamilyTheme.Default.Light with { Accent = Color.FromArgb("#5B3FA8"), Background = Color.FromArgb("#F6F2FF") },
        Dark = FamilyTheme.Default.Dark with { Accent = Color.FromArgb("#C9B6FF") },
    };
}
