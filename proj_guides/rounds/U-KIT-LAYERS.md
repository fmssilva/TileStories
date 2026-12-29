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

## Checklist of design breaks you can see in code (acceptance 6-20; every fixer and auditor checks every file against all of them)
6. **Extra layer:** a wrapper, panel, background or shadow added around a kit part (panel in panel, double glass, own card behind a kit card).
7. **Demo ≠ app:** a demo page creates a part differently from the app screen that uses it (other constructor, extra wrapper, other host, missing glass source/ground). The demo must build it exactly as the app does.
8. **Missing host:** a part whose look needs its context (glass source, screen skeleton, safe area) placed where that context is absent.
9. **Skin override:** domain USS that targets kit classes (`.ts-…`) or any USS look rule outside the kit.
10. **Inline look:** `element.style.<look> =` in C# (colour, opacity, size, radius, border, font, shadow, transform for looks).
11. **Raw control:** `Button`, `Label`, `Toggle`, `ScrollView`, `ListView`, `Image`… where a kit part exists.
12. **Second version:** a local class re-making a kit part (own chip, bar, sheet, header, button row), or an old view still built beside the new one.
13. **Look by code branch:** `if (dark)` / per-look colours or sizes in code instead of tokens; colours cached and not updated on a look change.
14. **Fixed numbers for layout** that fight the kit: px sizes/heights/margins replacing kit spacing/size tokens, fixed heights that clip content.
15. **Local motion/sound/haptic:** own animations, timings or curves instead of kit motion; Reduce Motion / Calm ignored.
16. **Local type:** font, size, weight, letter spacing outside the kit type roles.
17. **Local icon:** PNG/sprite or hand-drawn icon instead of `TsIcons`.
18. **Layer hacks:** absolute positions, z/sort order or picking set by hand that put a part over another kit part.
19. **Local states:** chosen/pressed/disabled/focus looks styled by the page instead of the kit part's state.
20. **Look rows outside the App tab:** per-page, per-domain or per-wall look settings or option values applied at runtime.

## Carried into this round from U-KIT-ONE-LOOK (builder report 20:30)
- **C1:** card hero words unreadable in light looks (white on light fade). S1 left dangling selectors in `Card/Runtime/Blocks/Media/Media.uss` ~90-96 that now merge into `.card-hero__text`; hero words lost their on-picture ink and size. Acceptance: hero title/subtitle read on the picture in 4 looks through kit type roles, no local look. Also S1 losses: lede, drop cap, pull-quote sizes, spotlight ring, story chip, fade → kit roles.
- **W4:** 26 touched-test reds (`TestEvidence/rounds/U-KIT-ONE-LOOK/playmode_8.xml`); GlassSeen 29 parts off the glass (transfer plate pick, demo hand, celebration chip/Next, sheet-page head band, TplAr, v12 map); ThemePipeline scrim; search view-mode button 38 px < 44; top band .165 > .16; PageChrome scroll 8 px; DcScreens print precondition «the section Media»; round_check rows of U-KIT-ONE-LOOK (baseline lines, comments, headers, Paths: Panorama card.json); CLIENTS round needs a `Base:` line.
- Note for W4: `tools/compile.py` does not build LivingRoom (asmdef fix needed once already).
