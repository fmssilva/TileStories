# Reviewer brief · U-CL KIT-AUDIT ontology (read-only, no Unity)
Folder: `c:/Users/franc/Desktop/TileStories/proj_guides/_6.15_Foundation_Review/plans/U-CL-KIT-AUDIT/` (OUT). You own ONE file: `review/<N>.md` (your sub-domain). Write nothing else; never touch `TileStories/Assets/`; no git; no Unity.

## Task
Replace every `Verdict: TODO` in your file with one verdict line:
- `Verdict: ✓ igual` — Unity's STYLE equals the mockup in the 4 looks (face colour/transparency, rim/volume, glow, relief/drop shadow, edges/outlines, Playful hand lines and glints, inks). Sizes, spacing, layout, copy and icons chosen by content are NOT judged (AT-260). Grey «no mockup» + element used by clients and fine by the kit rules = `✓ igual (no mockup; catalogue)`.
- `Verdict: ≠ corrigir — <what differs, in one line> — owner: <token or kit file>` — only a style difference visible in the two images (or a token value: check `parity_after.tsv`; its rows are already decided, never re-open an `=s`/`=d`/`size`/`retired` row).
- `Verdict: apagar — <evidence>` — ONLY when all hold: 0 clients (the section's `clients:` count, plus your own grep of `TileStories/Assets/Framework` and `TileStories/Assets/Apps` outside `Services/`, `/Dev/`, `/Tests/`), no final mockup draws it (mock image grey AND you checked the mock DOM/crops by name), and it is not an internal part another kept element needs. Keep-list (never `apagar`): TsMediaFrame Progress/Bleed, the TsNotice close mark, FullBalloon TapeBeside, the period-key ^ mark, TsTextPanel, TsStatusRow (K1/Q2 in `checklist_arquiteto.md`).
- `Verdict: 🔴 Decisão: <the decision> — A) … B) …` — when unsure whether to delete, or when Unity has a design/feature the mockup lacks that may be worth keeping. Give 2-3 options and your recommendation.
After the verdict you may add ONE short line `Nota: …` (evidence: file:line, grep count).

## How (cheap)
- Images: open (Read) the `_mock.png` and `_unity.png` of every top-level section (`## …`: `type:`, `uss:` block, `tok:`, `page:`, `mock:`). Sub-sections (`### …`: const, variant, part, enum, uss part/modifier) link their parent's images: judge them from the parent image + the code (is the variant/class used by a client? does the mock show it?). Don't re-open the same image twice.
- References: `plan.md` (A.1 token families, A.2 component marks with evidence, A.3 demo page map, G questions), `checklist_arquiteto.md` (K1-K5), `parity_after.tsv` + `decided.tsv` (token parity, all decided), `ontology.json` (each element's `clients`, `clients_in`, mock `maps_to`), the decisions doc `c:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/design_review/decisions/app-tab.md` (AT-217..261), the mock pages `…/design_review/at1/v12/v12_mock.html` and `…/at1/v11/v11_mock.html`, the mock prints `…/design_review/at1/v12/v12_final_*.jpg`.
- Unity crops were printed AFTER this round's token fixes and BEFORE its component rebuilds. The plan's A.2 rebuilds (TsNavBar disc → TsIconButton, TsItemBar frame → TsPanel, command row 1 → well surface, TsChoice disc → TsIconButton/TsAvatarButton, TsTopBar capsule → TsSurface, etc.) are structure, not style: judge the look.
- Where a mock element (`mock:` section) has no Unity counterpart and is a part the plan calls «not built» (Q7: world parts 2-7, category balloon, big place balloon, Azu on the wall), verdict `✓ igual (not built: Q7, U-CL V12 parts round)`.
- Keep verdicts terse. Do every section; `python coverage.py --md review/<N>.md` style check is not available per file — just make sure no `Verdict: TODO` is left (grep).

## Report (SubagentHandback)
Counts per verdict; every `apagar` id; every `🔴` id with its options; every `≠` id with owner; anything you could not judge.
