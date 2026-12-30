# U-ONE-SURFACE (M) — 29 Dec, developer order: no custom surface anywhere, kit or client
Rule: `__AI_worker.md` §3 THE look rule. Decided: ONE glass (`--ts-surf-glass-tint` at `--ts-surf-glass-a`, .74/.69/.64/.75) + ONE raised or ONE sunk effect by role. The only other faces allowed: the chosen main button / CTA accent fill, the veil (scrim), media (photos, video, 3D).

**Why the lint missed it:** it greps for copies and arguments. The kit itself still owns other surfaces (`--ts-mat-paper` opaque = card paper, `--ts-surf-glass-bar` .78/.92, `--ts-glass-ground`, `--ts-surface`, wood/brass/balloon materials …), so clients using kit parts with those defaults look opaque and pass every check.

**A. Census + collapse (code, no Unity):** list every surface/material token in the theme and every kit part that paints a face. Map each to glass (+raised/sunk), CTA accent, veil, or media. Delete every other surface token and point its parts at the glass. Anything that is decoration, not a face (e.g. a gold rim), is listed for the developer, not deleted.
**B. Sweep test (Unity):** `OneSurfaceSweepTests`: open every app screen (home/wall, card all sections, media item + gallery, search + filters, guide panel/strip, onboarding/camera, explore, settings, AR status, time control) and every App tab demo page, in 4 looks. Walk the visual tree. Any element with a visible face (background alpha > 0 or a TsVolume face) must be one of the allowed kinds, measured seen alpha = token ±0.02 for glass. Output: screen × element path × face kind × alpha. Red today = the work list.
**C. Fix (parallel code agents by folder) from B's red list, then ONE compile + B green + prints 4 looks.**

**Done = B green on every screen.** kit_lint green is not proof.

## Go (30 Dez, Architect)
- Plan part A (`U-ONE-SURFACE.plan.md`) accepted with its recommendations: §1 rows 1-10 and 12 as written; §2 decorations kept (paper tape, hills, reading light as an effect, azulejo illustration tiles); balloon knot follows the balloon's glass.
- Row 11 (glass-solid, photo-plate) and the recorder veil 0.94 (decided 30 Dez): change only after prints of the default vs the one glass in the 4 looks; the developer picks from that sheet.
- Over content: chrome step +0.25 stays (decision c).
- Build A then B then C as written; one Unity owner; prints of every screen in 4 looks before the final tests.
