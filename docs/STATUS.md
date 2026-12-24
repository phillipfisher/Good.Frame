# Implementation status

Version 0.1.0-preview.1, 24 December 2026. Nothing is published.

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

- 19 automated tests: catalog rules and permanent IDs, save folders and migration, frames, and the contract with the packaged Good.Family.Client.
- Cross-app scenarios with Sample A, Sample B and Good Family are listed in [Good Family's status](https://github.com/phillipfisher/Good.Family/blob/main/docs/STATUS.md).
- A new MAUI app that references only the `Good.Frame` package builds, and its trimmed Release build shares players with a Release build of Good Family on an Android emulator.
- Good Pixel uses Good.Frame on its main branch and keeps existing progress; see [GOOD-PIXEL.md](GOOD-PIXEL.md).

**iOS simulator (iOS 27.2):** three separately installed apps shared one Player through the App Group; the CI job "iOS App Group across three apps" repeats it.

## Not verified

Physical devices, store signing, screen readers, large text and landscape.
