# Framework scope and requirements

## Product vision

Good Games is a portfolio of entirely free, ad-free, family-friendly casual games. No in-app purchases, predatory mechanics, subscriptions, analytics or accounts. Offline gameplay whenever possible; cross-platform wherever practical. Good.Frame provides the shared foundation rather than forcing games into one UI, engine or repository. Good Family is optional standalone app alongside the games.

Official roster: Good Pixel (color by number), Good Gulp (hole/object collection), Good Sort (sorting puzzles), Good Match (matching puzzles), Good Stack (stacking puzzles), Good Merge (merging puzzles), Good Puzzles (multiple related puzzle types starting with sliding picture/number puzzles and traditional jigsaw puzzles), Good Draw (creative drawing activities). See official catalog. Status values are deliberate; planned games are not fictitious live releases or store links.

## Technology

C#, .NET MAUI, XAML, .NET 11 initially; target iPhone/iPad, Android, Windows. Verify exact support and settings against phillipfisher/GoodPixel. Snapshot: SDK 11.0.101, MAUI Controls 11.0.20, xUnit v3 4.0.4. GoodPixel also uses SkiaSharp for its own visuals; do not force it into every game unless shared functionality genuinely needs it. Use centralized packages, nullable reference types, DI, actionable async errors, System.Text.Json and tests. macOS is not part of the initial validation.

Suggested structure:
- Good.Frame.slnx; Directory.Build.props; Directory.Packages.props; global.json.
- src/Good.Frame — shared application composition, theming and public host API.
- Optional internal/shared project boundaries where useful, but make one Good.Frame NuGet consumption path straightforward. Avoid unnecessarily granular packages.
- samples/Good.Frame.SampleA and SampleB — separately installable MAUI hosts with distinct game IDs, basic menu, save/progress and avatar frame demonstrations; synthetic game data only.
- tests/Good.Frame.Tests — integration-contract, host lifecycle, themes and catalog tests; device integration scripts as needed.
- catalog/games.json and schema; docs; CI.
- Package direction: Good.Family.Client → consumed by Good.Frame → consumed by game(s). Good Family admin app is independent of Good.Frame. No private DB access from app framework.

## Reusable framework responsibilities

- Standard host registration for stable game ID, theme, game-save and profile lifecycle callbacks. Always wires Good.Family.Client (not opt-in). Family startup, selector, PIN enforcement, time limits, locks, warnings, extensions and fallback use client.
- Profile-aware application shell: startup/init, independent active/last profile state, main menu player badge, transitions, common UI and error/loading conventions. Save before leaving player session/background as required by host, safely deliver lifecycle and DI events. The game retains control of its actual menu and gameplay navigation.
- Provide reusable stylable controls and resources (fonts/colors, spacing, icons, layout), localization-ready labels, accessibility, responsive orientations and optional host audio/haptics integration where already needed. No compulsory sound or music; keep audio/haptics per game/per player and do not interrupt other media unnecessarily.
- Define a straightforward host interface for player-scoped data, progress summary and optional frame appearance; game owns storage and may share downloaded content among profiles. No shared gameplay database, achievements, themes, content pipeline or universal game backups.
- Game-specific frame presentation: main menu and profile picker render host's selected frame around shared avatar; reward modal with preview and Equip Frame / Maybe Later. Host owns frame assets, unlock criteria, earned/selected state and player selection (plus no frame), no shared unlockable avatars; do not auto-equip frames.
- Good.Frame is the source of truth for public catalog entries and stable game IDs. Provide catalog schema and fixture for Good Family consumption; Good Family handles its own daily refresh/cache. No requirement to make games fetch the catalog to play.

## Framework exclusions

Do not move existing game logic or art wholesale into framework. No game engine mandate, no universal progress/achievement database, new remote services, universal app installer/updater, analytics, cloud saves, P2P synchronization, OS-wide restrictions, store-discovery scraping, notifications about catalog updates or installed-app tracking. Do not add speculative features that have not been agreed. Keep common code purposeful.

## Existing games

Plan migrations after shared vertical slice works. Good Merge is a natural early integration target, then Good Pixel, Good Gulp and later titles. Existing published Good Pixel must preserve its current data, controls, visual style, content format and production bundle ID; do not change its version or release pipeline here. Each game remains in its own repository. Work against synthetic samples first.
