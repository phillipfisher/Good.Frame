# Implementation status

Source version 0.1.0-preview.4, 25 December 2026. Nothing is published.

| Phase | State |
|---|---|
| 1 Scaffold and contract | Done |
| 2 Cross-app slice | Done on Android emulator and Windows with development signing. Done on the iOS simulator |
| 3 Profile shell and frames | Done |
| 4 Access and catalog | Done |
| 5 Session lifecycle and limits | Done |
| 6 Restore and reconciliation | Done on Android |
| 7 Package and documentation | Done |
| 8 Production validation | Open |

## Evidence

**Catalog revision 3 and coordinated package pin, 25 Dec 2026:** Good Puzzles is sliding picture/number puzzles and traditional jigsaw puzzles. Stable ID and planned status unchanged. Good Family embeds the revision 3 catalog at source version 0.1.0-preview.4 (commit `d45deec868ee999091c69a3e3fbc90184ba8603e`); Good.Frame advances to preview.4 and pins that exact Client version and source. The existing preview.3 delete guard and registration are retained unchanged. Catalog schema, permanent IDs and Family sync checks passed. Added regression assertions; .NET package/build tests and device checks for preview.4 require CI (no local SDK). Prior device evidence is for earlier versions. No packages or app release initiated.

**Prevent In-Game Deletes, 24 Dec 2026:** pins Good.Family 0.1.0-preview.3 at `315760b`, which adds the per-player setting and `FamilyDeleteGuard`. The samples have a reset button that uses it. That flow was tested on an Android emulator with Sample A and Good Family: no protection, no Family PIN, wrong and right PIN, asking again, cancelling, and a player archived behind the prompt. The prompt has not been run on iOS or Windows.

**Offline catalog dependency, 24 Dec 2026:** Good Family source version 0.1.0-preview.2 embeds the owner-approved catalog revision 2 including planned Good Draw. The exact `GoodFamilyVersion` and CI `eng/good-family.ref` now point to that revision at `3c903224d5af813a7965bfe34b3218203be2464a`; Good.Frame source version is 0.1.0-preview.2 to keep existing package identity immutable. Schema, catalog sync and ID checks passed in Good Family; .NET/package/device tests require CI or a suitable SDK. No packages published or app release initiated.

- 19 automated tests: catalog rules and permanent IDs, save folders and migration, frames, and the contract with the packaged Good.Family.Client.
- Cross-app scenarios with Sample A, Sample B and Good Family are listed in [Good Family's status](https://github.com/phillipfisher/Good.Family/blob/main/docs/STATUS.md).
- A new MAUI app that references only the `Good.Frame` package builds, and its trimmed Release build shares players with a Release build of Good Family on an Android emulator.
- Good Pixel uses Good.Frame on its main branch and keeps existing progress; see [GOOD-PIXEL.md](GOOD-PIXEL.md).

**iOS simulator (iOS 27.2):** three separately installed apps shared one Player through the App Group; the CI job "iOS App Group across three apps" repeats it.

## Not verified

Physical devices, store signing, screen readers, large text and landscape.
