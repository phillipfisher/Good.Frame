# Agent instructions — Good.Frame

Read CLAUDE.md, README.md and all linked docs before changing code. Work within the Good Games principles: free, family-friendly, no ads, purchases, subscriptions, unnecessary Internet requirements or tracking.

- C#/.NET MAUI/XAML; align SDK, packages, platforms and conventions with GoodPixel, checking actual versions before scaffolding.
- Good.Frame always integrates Good.Family.Client (owned by phillipfisher/Good.Family). No reverse dependency or circular package references, no direct family database writes from a host game.
- Keep game-specific saves, assets, frame unlocks, theme and settings within each game. Good Family owns shared profiles and parental rules. Enforce profiles/limits via client; do not provide an alternate bypass.
- Every participating game asks `FamilyDeleteGuard` before it deletes or resets progress; see [the guide](https://github.com/phillipfisher/Good.Family/blob/main/docs/DELETE-PROTECTION.md).
- Maintain the official catalog in catalog/games.json and keep stable IDs permanent. Do not label a roadmap title released without confirmation or detect installed apps. No credentials in catalog.
- Use the two distinct sample hosts to validate cross-app storage and lifecycle with Good.Family. Record actual tests, supported packaging/signing requirements and explicit gaps.
- Preserve existing project license; do not commit signing keys, tokens, genuine family data, backups, photos, PINs, store submissions or unrelated game changes. Do not publish packages automatically.
- Keep implementation straightforward, add only reusable functionality that is demonstrably needed, document choices and compatible package versions, and validate each phase with tests before claiming completion.
