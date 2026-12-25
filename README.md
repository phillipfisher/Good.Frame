# Good.Frame

The shared C#/.NET MAUI framework for Good Games, the collection of completely free, family-friendly, ad-free casual games.

**Good games. No ads. No strings attached.**

Good.Frame standardizes the reusable application shell, common UI conventions, family client integration, profile-aware lifecycle, and official game catalog. Individual games own gameplay, saves, art, achievements and game-specific settings.

## Start here

- [Framework requirements](docs/FRAMEWORK.md)
- [Good Family integration](docs/FAMILY-INTEGRATION.md)
- [Game catalog contract](docs/CATALOG.md) · [Official catalog](catalog/games.json)
- [Implementation and acceptance plan](docs/IMPLEMENTATION.md)
- [CLAUDE.md](CLAUDE.md) — Claude Code instructions
- [Good.Family](https://github.com/phillipfisher/Good.Family) — optional administration app and client package owner.

## Status

Source preview, version 0.1.0-preview.2 (updated Good.Family catalog dependency; not released). The library, two sample games and tests exist; nothing is published. [docs/STATUS.md](docs/STATUS.md) lists the evidence and what is not verified yet.

- [Quick start for a game](docs/QUICKSTART.md)
- [Adding players to Good Pixel](docs/GOOD-PIXEL.md)

## Build

Check out Good.Family next to this repository.

```bash
bash ../Good.Family/eng/pack.sh                  # the client packages this repository uses
dotnet test --project tests/Good.Frame.Tests
bash eng/pack.sh                                 # Good.Frame into artifacts/packages
```
