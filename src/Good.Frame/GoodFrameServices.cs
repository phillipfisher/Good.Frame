using Good.Family.Client;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Good.Frame;

public static class GoodFrameServices
{
    /// <summary>
    /// Adds the shared shell and Good Family. There is no way to opt out of the family checks:
    /// the shell only creates the game's pages while a permitted player has a running session.
    /// </summary>
    /// <param name="builder">The app builder.</param>
    /// <param name="gameId">The permanent ID from catalog/games.json, for example "good-pixel".</param>
    /// <param name="theme">Colors and font for the shared screens, or null for the default look.</param>
    /// <param name="strings">Localized text for the shared screens, or null for English.</param>
    public static MauiAppBuilder UseGoodFrame<TGame>(this MauiAppBuilder builder, string gameId, FamilyTheme? theme = null, FamilyStrings? strings = null)
        where TGame : class, IGoodGame
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.TryAddSingleton<TGame>();
        builder.Services.TryAddSingleton<IGoodGame>(p => p.GetRequiredService<TGame>());
        builder.Services.TryAddSingleton<IGameProfileHost>(p => p.GetRequiredService<TGame>());
        builder.Services.TryAddSingleton(strings ?? new FamilyStrings());
        builder.Services.TryAddSingleton(theme ?? FamilyTheme.Default);
        builder.Services.AddGoodFamilyClient(gameId);
        builder.Services.TryAddSingleton<GoodFrameShell>();
        return builder;
    }
}
