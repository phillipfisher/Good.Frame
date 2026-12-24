using Good.Family.Client;

namespace Good.Frame.Samples;

public static class SampleInfo
{
    public const string GameId = "sample-b";
    public const string Title = "Sample B";
    public const string FrameId = "sample-b-reward";
    public const string FrameName = "Leaf ring";
    public const string FrameImage = "reward_frame.png";

    /// <summary>Only colors differ. The shared screens keep their behavior.</summary>
    public static FamilyTheme Theme { get; } = FamilyTheme.Default with
    {
        Light = FamilyTheme.Default.Light with { Accent = Color.FromArgb("#B34A12"), Background = Color.FromArgb("#FFF6EE") },
        Dark = FamilyTheme.Default.Dark with { Accent = Color.FromArgb("#FFB68A") },
    };
}
