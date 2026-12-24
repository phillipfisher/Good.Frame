# Coordinated implementation plan

Work alongside Good.Family in small validated production increments. Family requirements/phase plan are authoritative for shared controls. Keep framework simple; no speculative game architecture. Never call mock tests proof of real platform behavior.

| Phase | Good.Frame deliverable / acceptance |
|---|---|
| 1 | Verify GoodPixel toolchain, scaffold solution/projects/DI, minimal common theme and test suite; agree actual public API with Family client, pin local package version, implement catalog validation. Add two distinct sample games. |
| 2 | Real vertical slice: two independently installed samples plus Good Family; client store access, shared default/profile identity and revisions; each sample owns separate saves. Validate iOS/iPadOS App Groups, Android central provider/standalone fallback/migration, Windows shared current-user storage. |
| 3 | Shared profile shell, picker UI and PIN/lock lifecycle, host data isolation, original family avatar display/local photo, game-specific frame presentation and CTA example. |
| 4 | Client access checks and catalog ID integration. Disabled blocked profiles, all blocked explanation, no fallback bypass, offline operation. |
| 5 | Client session lifecycle time accounting, warnings and expiration with safe save; Family PIN temporary extensions via client; no copied policy logic. |
| 6 | Exercise family backup/restore as host: archived/deleted profile IDs and reconnect after restore; game data independently preserved. |
| 7 | Themed package, sample API examples, accessibility/localization, package version compatibility and migration guide. |
| 8 | Full platform evidence, CI build/tests, signed device install/upgrade/uninstall matrix; document release readiness, don't publish without approval. |

### Catalog tests

Validate schema, unique permanent IDs, nonblank names/descriptions, positive version/revision, supported statuses and no invalid links. Check bundled/cache behavior through Family integration. Add CI for validation (no reformatting or remote publication). Track catalog updates independently from package version.

### Client integration and lifecycle tests

Two samples must:
- Share profile ID/name/avatar/PIN/preferences and access policies on same physical device, but keep last active player and unlocked session independent; default Player once.
- Store own saves, progress summaries, frame unlocks/selection and settings under GUID; archive/delete/block does not touch game saves. Explicit restore reopens same progress. No newly generated ID inherits another player's progress. No cross-device sync.
- Show disabled blocked profiles, prevent selecting even with valid PIN; no default fallback if all active profiles blocked/expired. Correct profile PIN authenticates only that profile and app; incorrect wait five seconds; Family PIN cannot authenticate/unblock. Save on switch/expiry/lock, recover save failure without gameplay continuing.
- Count foreground session including menus/paused/idle; not background or selector/PIN; combined and game limits, weekday/weekend, 04:00 cutoff, warning/expiry/grants; test concurrent two-game sessions, app process kill, resume and shared usage with actual packages.
- Render distinct themed picker/menus, preview frame reward and explicit equip / later, selectable prior earned frames; no shared earned avatar; no family database reads from game UI.
- In Android sample, pre-Family save → installation migration to default Player → uninstall standalone fallback → reinstall/restore ID reconnect. Missing central app intentional, transient or signature failure not bypass.
- No account creation, advertisement, tracking, payment or network needed to play. Catalog refresh remains optional in Family only.

### Platform and CI

Use portable xUnit v3 tests and build on suitable MAUI runners. Validate signed independently installed apps with realistic entitlements/package identities on iPhone, iPad, Android and Windows (see Good.Family matrix). Record real device/OS/signing/package details, evidence, skipped tests and measured latency/crash tolerance. CI should verify package creation, local feed consumer, static checks and catalog. Never commit real signing secrets or user data. Keep existing production games untouched until owner authorizes migration.

### Final outcome

Framework package and documented client dependency, verified sample apps, reliable lifecycle callback handling, compatibility matrix and host migration guide; release-ready only for tested configurations. Update docs/STATUS.md each phase. No automatic publish/store release.
