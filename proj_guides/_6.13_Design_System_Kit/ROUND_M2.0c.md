## `And now: Unity block M2.0c -- Design system · the rest of the kit: views, masked image, prints`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Lab L2b/L2c run beside you on Lab paths. Commit nothing.
**Heavy lock:** `C:/Users/franc/AppData/Local/Temp/ts_heavy.lock`; `owner.txt` = lane + tier + what + start time. A run needs ≥ 1.5 GB available (`\Memory\Available MBytes`); under that, wait. Import workers are set to 1 desired / 0 standby: leave them.
Goal: close M2.0 on top of the M2.0b commit, from its hand-off (`proj_guides/__night_diary.md`, last entry).
Decided (M2.0b questions):
1. 4.1 Default Mode becomes a reference row "Edit in 1.2.1 ›"; the field moves to `app/design.json` in M2 (with a tested migration), not now.
2. Knob cells: the scope bar comes in M2; not now.
3. `ItemListField` is wired on the first real item list (M2 action bar); not now.
4. `--ts-phone-max-width` 560 pt comes with the entry-screen frame (M2); not now.
5. Playful display weight: measure the "l" stem in px in the Lab (`ds_approve` sheet) and in the Unity gallery at the same size; fix the SDF atlas (padding / point size) or the size token; before/after prints.
Build:
1. **Views:** segmented, slider, tile, stamp, sheet, top bar, dialog, bubble (on `TsRoughFrame` for Playful), badge, progress bar/ring, media frame, chip-row fade. Each on tokens only (UiKitGuard), each in the ComponentGallery × 4 looks.
2. **The 7 card parts on Playful** + the knob rules that change them.
3. **Three label families test:** app chrome, wall content, system notices differ in ≥ 2 of ground, face, shape (EditMode, on resolved styles).
4. **`TsMaskedImage`** UI Shader Graph (`_Motif`, `_ArchRise`, `_Scrim*`, `_Reveal`) + the view; motif clips match the Lab's `shapes.js` (print side by side).
5. **The (5) weight fix** above.
6. **Prints:** gallery × 4 looks for every new view; Choose + Settings phone landscape (they need the screen to scroll: fix the cropping); compare with the Lab's `M2_page/prints/m20/`.
7. Small: preset lines on 1.2.5 use "·" not "." between values (the font has the middle dot, else ", ").
TEST PLAN:
- Baseline: none (M2.0b commit green: CORE + full EditMode).
- Tier Feature per step: the new fixtures + `UiKitGuard`, `ThemeParityTests`, `DrawingNeverWritesTests`, and `category_names: ["CardSmoke"]` once after step 2. ≤ 10 min per run.
- No CORE, no FULL (the Architect runs them). Never widen on your own.
Stop when: 1-7 built, prints compared, Feature green, `ctx.py --check` no new findings. Budget stop: 1-3 first; hand off the rest.
Docs: `DOMAINS.md` rows; module headers (≤ 15-word line 1).
Out: On tap (M3); app shell (M2); publishing; device builds. Paid calls: none. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: none in Unity.
Report extras: views done; the stem widths (Lab vs Unity, before/after); each run with tier and time.
System notes: no.
