# Good Family integration

Authoritative profile/time/access behavior: https://github.com/phillipfisher/Good.Family/blob/main/docs/REQUIREMENTS.md
Client boundary: https://github.com/phillipfisher/Good.Family/blob/main/docs/CLIENT-CONTRACT.md
Storage: https://github.com/phillipfisher/Good.Family/blob/main/docs/ARCHITECTURE.md

Good.Frame automatically references and registers Good.Family.Client as standard functionality. All participating hosts must use it. Do not add manual alternate startup paths that avoid policy checks.

## Host registration

Use one stable catalog GameId string (separate from assembly/product and OS package identity); theme resources, supported localization, platform lifecycle adapter and DI. Provide game-owned callbacks for save and end, load, progress summary, local standalone migration, selected avatar-frame rendering, menu and selection navigation. Use client-generated requirement states and transitions rather than bespoke policy logic. Exact C# signatures to be agreed against Good.Family.Client phase 1; create a compile-time contract test and quick-start code example as soon as actual API exists.

A typical host sequence:
1. Initialize client with game ID. Discover shared store. When no active identities, ensure single default Player atomically. Android absent Family provider legitimately uses one independent Player; other storage errors are not absence.
2. Apply remembered profile/startup selector preference; render every active profile, including blocked disabled and PIN state, plus host progress/frame. Authenticate if required. Do not start blocked/expired/archived profiles or invent defaults to bypass barriers.
3. Load save for stable GUID only after eligibility and authentication. Enter main menu with visible identity. Start foreground session after successful transition. Let client monitor lifecycle, count all active foreground usage and update policies. No background usage.
4. On switch, settings/lifecycle change, lock or expiry, request safe save/end then navigate. Reconcile profile revision at launch/resume and during foreground checkpoints. Do not continue expired session on save failure; preserve recovery.
5. For Family PIN extensions, client handles valid PIN and scoped temporary grants only. Game block and profile PIN remain enforceable. Good Family alone manages permanent policy and identities; offer CTA to open/install Good Family on applicable screens without making it mandatory for ordinary play.

6. Before any player action that deletes, resets or replaces progress, call `FamilyDeleteGuard.AllowAsync` and go on only when it returns true. Keep the controls visible for protected players. Follow [Prevent In-Game Deletes](https://github.com/phillipfisher/Good.Family/blob/main/docs/DELETE-PROTECTION.md).

## Game data ownership

Key saves/settings/achievements/frames by globally unique shared GUID rather than names, avatars or list position. No shared game save path. Keep local data on shared profile archive/deletion, block, expiry, app reinstall or lost family store; only explicit game-owned deletion is allowed. Same ID restored reconnects saves. Never auto-create identity from stale game save. Android standalone migration automatically associates prior save with default family Player through safe idempotent host callback. Never overwrite a nonempty target without a recoverable conflict path. Keep local standalone mapping compatible with absence/uninstall and reinstallation; test all cases. Good Family does not know or care what games are installed.

## Theming and frames

Supply game resource dictionary so picker, PIN dialog, limit warning, extension chooser retain functionality/style. Host authors and tracks frames. On unlock, notify once with name/preview, Equip Frame (explicit selection) and Maybe Later; all earned frames remain selectable later. Shared default avatars or local profile photo come from family client; frame is local to game. View independently for each host, no game-specific progress leaks to Family. Keep accessible keyboard/focus/reader interactions and touch interfaces.

## Versioning and releases

Build candidate Good.Family.Client into local named NuGet feed and reference exact compatible version. Workloads/platform signing config shared where needed (App Groups, Android provider compatibility and Windows user storage). Do not expose credentials. Record client API/DB version compatibility; package changes mirrored in both repos, no distributed package tied to local paths. Publish only with explicit owner authorization. Tests must verify actual signed app interoperability, not just mocks.
