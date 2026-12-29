# U-KIT-LAYERS (L, code-only waves + 1 Unity close) — 29 Dec, developer order
Rule: `__AI_worker.md` §3 THE look rule. Kit map: `proj_guides/domains/app-tab/kit.md` (levels L1 surfaces · L2 lines/type · L3 elements · L4 components · L5 skeletons; file per part). Surface plan: `rounds/U-ONE-SURFACE.plan.md` (its kit rows belong to K1).

## What must be true in every file of your slice (acceptance)
1. Each part is built from the **biggest existing kit part** that does the job (a level uses the levels below it; a page uses L5 + the biggest L4/L3), never re-built from smaller parts or raw tokens.
2. **No look argument and no local look**: no colour/opacity/size/radius/border/shadow/font set in C# or USS outside the kit's own owner of that look; no look string key or look enum passed; option sheets only choose a default.
3. **Each look value exists once**, in its token. Faces = the one glass (+ one raised / one sunk effect by role), CTA accent fill, veil, or media (`U-ONE-SURFACE.plan.md`).
4. **Nothing breaks**: replace, never delete a name, class, API or token that other code or tests use; list now-redundant names instead.
5. **Findings file** `rounds/U-KIT-LAYERS.<slice>.md`: one line per change (file:line, before → kit part used) and one line per item you could not fix (needs a missing kit part / a developer decision), with the screens it touches.

## Ownership (touch only your files; shared guard/baseline/test files, `kit.md` and the generated theme are NOT edited by fixers — list needed changes in your findings)
- **K1** theme tokens (`valores.md`) + L1 surfaces + L2 lines/type + kit utilities + `U-ONE-SURFACE.plan.md` kit rows
- **K2** L3 elements
- **K3** L4 components, first half of the L4 table in kit.md
- **K4** L4 components, second half + Icons, Gestures, World container rows
- **K5** L5 skeletons + `Ui/Screens`, `Ui/Path` + App tab demo pages (`Services/Dev/ComponentGallery`)
- **C1** clients `Framework/Card`, `Stories`, `Album` (Runtime only)
- **C2** `AppShell`, `Find`, `Feedback`, `Routes` (Runtime)
- **C3** `Media`, `Wall`, `WallTime`, `Geo` (Runtime)
- **C4** `Guide`, `Games`, `SharedPlay`, `Apps/*` (Runtime/Scripts)

## Waves
- **W1 fix** (all 9 in parallel, code only, no Unity, no compile, no commit).
- **W2 audit** (fresh read-only auditors: kit L1-L3 · kit L4-L5 + demo · clients): re-check acceptance 1-3 on every file, list misses file:line.
- **W3 fix** the audit lists (same fixers).
- **W4 close (Unity owner, one job):** shared files (guards, allowances, baseline), `python tools/kit_catalog.py`, ONE compile, fix errors, the touched test selection + the U-KIT-ONE-LOOK reds, prints of the real app beside the demo in 4 looks, round_check.
