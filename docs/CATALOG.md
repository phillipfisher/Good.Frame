# Official Good Games catalog

Canonical source: https://github.com/phillipfisher/Good.Frame/blob/main/catalog/games.json
Client download: https://raw.githubusercontent.com/phillipfisher/Good.Frame/main/catalog/games.json
Schema: catalog/games.schema.json

The remote document is public, small, read-only, requires no account/token, contains no user data, and is authoritative for the Good Games roster. Good Family bundles a snapshot and keeps last-known-good local cache. It checks once daily while running and can manually refresh under Game Catalog settings; status, error and last check are displayed only there. Do not send notifications, use background services or require Internet. Respect an optional ETag/conditional GET, cancellation, short timeout and size bound. Validate all content before replacing the cache atomically. Invalid or unavailable data keeps previous validated catalog (bundled fallback if no cache). Do not embed GitHub credentials. In case Good.Frame becomes private, provide a public catalog-only published artifact from this same source; never ship a repository token.

## Fields

- schemaVersion: compatibility version (1 initially).
- revision: monotonically increasing positive content revision; update for any intentional roster/metadata change.
- games: entries with permanent lowercase kebab-case id, name, short family-friendly description, and status (released, planned, retired). IDs never recycle; names/status may change independently. Optional links by platform only after owner confirms real store listing; no placeholder URLs. Policy keys use ID not display name/status. Good Family lists all repertoire titles regardless of installation, marking planned/retired distinctly. Restriction can be configured by ID; all new games allowed unless explicitly blocked. Games can enforce their ID even with stale catalog and never need catalog fetch to launch.
- JSON schema uses draft 2020-12. Also validate semantic constraints (unique IDs, usable text, allowed link destinations if added, bounded sizes, compatible version). No reference to a family's device or installed apps. Never remove existing ID solely because status changes; if retiring, mark retired. Retain explicit policies for unknown IDs.

Initial ID mapping is a shared technical convention adopted for both repositories. GoodPixel repository stays named GoodPixel; game ID is good-pixel. Roadmap entries include Good Puzzles, starting with sliding picture/number puzzles and traditional jigsaw puzzles, and Good Draw, planned creative drawing activities for all ages. Good Draw joined the catalog at revision 2 with owner approval on December 24, 2026. Revision 3 corrects Good Puzzles’ description on December 25, 2026; its ID and planned status are unchanged. Good Pixel marked released from confirmed product history; remaining entries planned until actual releases verified.

## Catalog maintenance gate

For new releases: edit JSON and bump revision, keep old IDs, verify schema + no duplicates + statuses + store links if provided, then PR. Good Family updates on its next successful daily/manual check. Automated tests should reject ID reuse, invalid/unsupported version, duplicates, empty catalog, missing required fields or invalid status and confirm no personal data or credentials.
