# Adding players to Good Pixel

[good-pixel-integration.patch](good-pixel-integration.patch) was made against GoodPixel commit `3163ed1`. GoodPixel itself has not been changed.

```bash
cd GoodPixel
git switch -c good-family
git apply ../Good.Frame/docs/good-pixel-integration.patch
mkdir -p packages && cp ../Good.Family/artifacts/packages/*.nupkg ../Good.Frame/artifacts/packages/*.nupkg packages/
git add -f packages
```

## What it does

- `Services/PixelGame.cs` connects the game to Good.Frame under the ID `good-pixel`.
- Each player gets a full data folder: library, progress, settings and downloads. The current `goodpixel` folder is moved to the default player on first start.
- `AppServices` is created per player instead of once. Files opened from the system wait in one app-wide queue until someone is playing.
- When a session ends, the open puzzle is saved first. If that fails, the session stays open and offers a retry.
- The shared screens use Good Pixel's colors, and the main page shows a player badge.
- The iOS App Group entitlement is added.

## Tested

On an Android emulator, debug builds: progress made in the current version was still there after upgrading to the patched one, and a puzzle being painted was saved when the time limit ended the session. The Windows build compiles but was not run. The iOS build was not tried.

## Decide or finish

1. **Before an iOS device or TestFlight build:** enable the App Group on the app ID and update the provisioning profile, or signing fails.
2. **Downloads per player.** Every player downloads official puzzles separately. That is simple and safe, but uses more storage; sharing them needs a split of `StoragePaths`.
3. **Settings per player.** Theme, sound and similar settings are now personal.
4. **Badge position.** The player badge sits under the logo on the main page and switches player. Move it if you prefer another place.
5. **Going back.** An older Good Pixel version does not see the moved folder. Make a backup in the app before testing on a device with real progress.
