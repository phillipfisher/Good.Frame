namespace Good.Frame.Samples;

public sealed class App(GoodFrameShell shell) : Application
{
    protected override Window CreateWindow(IActivationState? activationState) => shell.CreateWindow(SampleInfo.Title);
}

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
#if WINDOWS && DEBUG
        if (Environment.GetEnvironmentVariable("GOODFAMILY_TEST_STORE") is { Length: > 0 } store)
        {
            Good.Family.Client.FamilyClientServices.UseTestStore(store);
        }
#endif
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseGoodFrame<SampleGame>(SampleInfo.GameId, SampleInfo.Theme);
        return builder.Build();
    }
}
