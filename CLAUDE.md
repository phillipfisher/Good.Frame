# Claude Code — start here

Build Good.Frame as a production framework with Good Family integration, not a throwaway proof of concept.

1. Read AGENTS.md, README.md, the documents under docs/, catalog schema and current JSON.
2. Check out sibling phillipfisher/Good.Family and read its CLAUDE.md, AGENTS.md, requirements, client contract and implementation plan. Good.Family owns the NuGet client and database. Align contracts before writing code; never copy policy logic into the framework.
3. Inspect phillipfisher/GoodPixel's current project/SDK/dependencies and conventions; the initial snapshot uses .NET 11, MAUI, XAML, centralized package versions, SkiaSharp in that game, xUnit v3 and GitHub Actions. Pin compatible workloads after verifying actual build agents.
4. Start phase 1 of docs/IMPLEMENTATION.md, scaffold framework and separate sample hosts, establish reproducible local package consumption from Good.Family. Coordinate package builds; use a local feed or explicit conditional project refs, not a released dependency on sibling filesystem layout.
5. Complete the actual installation/shared-storage vertical slice with two independently packaged games and the Family app. Then integrate the rest of Good Family's phased features, building and testing at each step. Do not change main production game repos until shared framework passes acceptance and the owner authorizes individual migrations.
6. Maintain docs/STATUS.md with test evidence and blockers. Provide PR-ready work, no automatic package publishing or store release. Keep catalog accessible offline via initial snapshot and remote fetch only where needed.
