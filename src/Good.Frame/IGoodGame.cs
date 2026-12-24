using Good.Family.Client;
using Good.Family.Core;

namespace Good.Frame;

/// <summary>
/// What a game provides. Saves, art, settings and achievements stay entirely with the game;
/// players, PINs, access and playtime come from Good Family and need no code here.
/// </summary>
public interface IGoodGame : IGameProfileHost
{
    /// <summary>
    /// The game's first page for a session, usually a NavigationPage around its main menu.
    /// Called on the UI thread after LoadAsync for the same player succeeded, once per session.
    /// </summary>
    Page CreateMainPage(ProfileSummary player);
}
