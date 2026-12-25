# Adding players to Good Pixel

Good Pixel has used Good.Frame on `main` since commit `8911404` (24 December 2026). This page explains the choices made there; it is also an example for other existing games. The packages are committed in GoodPixel's `packages/` folder until they are published.

## What it does

- `Services/PixelGame.cs` connects the game to Good.Frame under the ID `good-pixel`.
- Each player gets a full data folder: library, progress, settings and downloads. The current `goodpixel` folder is moved to the default player on first start.
- `AppServices` is created per player instead of once. Files opened from the system wait in one app-wide queue until someone is playing.
- When a session ends, the open puzzle is saved first. If that fails, the session stays open and offers a retry.
- The shared screens use Good Pixel's colors, and the main page shows a player badge.
- The iOS App Group entitlement is added.
- Restart, Delete, Clear completed artwork and Start over ask `FamilyDeleteGuard` first (`Services/DeleteProtection.cs`), with packages 0.1.0-preview.3.

## Tested

On an Android emulator, with the optimized Release build: progress from version 1.0.2 was still there after upgrading in place, painting continued and was saved, and after installing Good Family the same player and progress appeared in both. Earlier, with a debug build, a puzzle being painted was saved when the time limit ended the session. iOS and Windows compile but were not run here.

## Decide or finish

1. **Whose progress is it?** Existing progress goes to the default player, which is the first one added in Good Family. To give it to someone else, make a backup in Good Pixel and restore it while playing as them (not tried yet).
2. **Downloads per player.** Every player downloads official puzzles separately. That is simple and safe, but uses more storage; sharing them needs a split of `StoragePaths`.
3. **Settings per player.** Theme, sound and similar settings are now personal.
4. **Badge position.** The player badge sits under the logo on the main page and switches player. Move it if you prefer another place.
5. **MSIX.** Packaged Windows builds cannot open the shared store, so only the unpackaged build works.
6. **Going back.** An older Good Pixel version does not see the moved folder. Make a backup in the app before testing on a device with real progress.
