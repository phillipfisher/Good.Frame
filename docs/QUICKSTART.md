# Quick start

`Good.Frame` brings in `Good.Family.Client`; reference only `Good.Frame`. Android 8 (API 26), iOS 15 and Windows 10 1809 are the minimum versions.

## 1. Get the packages

Nothing is published yet. Build them, or download the `good-packages` artifact of a CI run:

```bash
bash ../Good.Family/eng/pack.sh   # Good.Family.Core, .Storage and .Client
bash eng/pack.sh                  # Good.Frame
```

Copy the four `.nupkg` files into a folder such as `packages/` in the game and add it as a package source. If `.gitignore` excludes `*.nupkg`, add them with `git add -f` so that CI finds them.

## 2. Implement the game side

```csharp
public sealed class MyGame : IGoodGame
{
    private readonly PlayerFolders _folders = new(
        Path.Combine(FileSystem.Current.AppDataDirectory, "players-data"),
        Path.Combine(FileSystem.Current.AppDataDirectory, "old-single-save")); // or null for a new game

    public Page CreateMainPage(ProfileSummary player) => new NavigationPage(new MainPage());

    public Task LoadAsync(ProfileSummary player, CancellationToken ct) => /* open _folders.Open(player.Id) */;
    public Task SaveAsync(Guid id, CancellationToken ct) => /* save, keep playing */;
    public Task SaveAndCloseAsync(Guid id, SessionEndReason reason, CancellationToken ct) => /* save; throw if it failed */;

    // Must not create anything: it runs for every player on the picker.
    public Task<GameProfileInfo> GetInfoAsync(Guid id, CancellationToken ct) => Task.FromResult(new GameProfileInfo("Level 12"));

    public Task<bool> HasPreProfileDataAsync(CancellationToken ct) => Task.FromResult(_folders.HasPreProfileData());
    public Task<MigrationResult> MigrateAsync(MigrationRequest request, CancellationToken ct) => Task.FromResult(_folders.Migrate(request));
}
```

Throwing from `SaveAndCloseAsync` keeps the session open and offers a retry, so never swallow a failed save there.

## 3. Start through the shell

```csharp
builder.UseMauiApp<App>().UseGoodFrame<MyGame>("my-game"); // the permanent ID from catalog/games.json

public sealed class App(GoodFrameShell shell) : Application
{
    protected override Window CreateWindow(IActivationState? state) => shell.CreateWindow("My Game");
}
```

The shell shows the picker, PIN and time screens and creates `CreateMainPage` only for a permitted player. Pass a `FamilyTheme` and `FamilyStrings` to `UseGoodFrame` for the game's own look and language.

Optional controls in `Good.Frame.Controls`: `PlayerBadge` for the main menu (shows the player, tapping it switches) and `FamilyNotices` for game pages (a low-time banner instead of a dialog). Avatar frames are in `Good.Frame.Frames`.

## 4. Ask before deleting progress

A parent can switch on Prevent In-Game Deletes for a player. Every game must put one call before each action that deletes, resets or replaces progress, and must keep those buttons visible. `UseGoodFrame` registers the guard:

```csharp
public sealed class MainPage(FamilyDeleteGuard deleteGuard) : ContentPage // Good.Family.Client.Views
{
    private async void OnReset(object? sender, EventArgs e)
    {
        if (await deleteGuard.AllowAsync(this, "Reset level 12") && await ConfirmAsync())
        {
            /* reset */
        }
    }
}
```

It returns true at once for other players and asks for the Family PIN otherwise. What to protect and what to test: [Good Family's guide](https://github.com/phillipfisher/Good.Family/blob/main/docs/DELETE-PROTECTION.md).

## 5. Platforms

- **Android:** the package adds its permission and visibility entries to the manifest. Sign every game and Good Family with the same key.
- **iOS:** add the App Group `group.com.phillipfisher.goodgames` to `Entitlements.plist`, set `CodesignEntitlements`, enable the group on the app ID in the Apple developer portal and renew the provisioning profile. Without it the game shows an error instead of players.
- **Windows:** ship unpackaged. MSIX apps cannot reach the shared folder.

The two projects in `samples/` are complete examples.
