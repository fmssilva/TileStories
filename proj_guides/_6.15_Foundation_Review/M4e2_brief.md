## `And now: Unity block M4e2 -- Time · Motor parte 2 (o que mudou, ofertas, varrimento, atos rápidos, linhas)`
GATE: Unity, branch `unity/m2-services` (Unity open: never switch branches). ENGINE ONLY (`__AI_Architect.md` §5): visitor views keep today's look. The plan is approved: M4 plan, Architect go 2026-12-04. This is part 2 of it, so there is no plan gate; questions go in the report with the recommendation taken. Part 1 = M4e1 (97ddcf5): time.json v2, `TimeWords` (one cell reader, no language fallback), geo.json + `GeoSiteHost` + `WallTimeHost.UseSite`, POIData `built` / `lost_in` / `today`, `markers.json` `time_markers`, `PlacePresenceRule`, `StopCrossRule` + `TimeEvents` (study lines), home after a pause on `WallArSession.Resumed`.

Heavy lock: `%TEMP%/ts_heavy.lock`, guarded take/release with a token, ≥ 1.5 GB free, 10 s before you retake it. A Lab builder shares it. Every run goes through `EditorAutomation.Preflight()`. No compile during a run. Index writes: under the lock, re-read the file first, through `render_index.py`, then `--check`. The Lab builder (V7b) is also writing the index: keep its edits. Commit nothing. Keep the tree green for Sunday's DeviceBuild.

**Steps** (each is existing: <owner>; search before creating):
4. **What changed.**
   - Existing: `WhatChangedRule.Changes` (pure), with no caller.
   - Add `WallTimeHost.WhatChanged(fromStop, toStop)`. It feeds places through `PlaceTimeRule.FactsOf` and their wall boxes from Wall's placement.
   - First check what the change-box source actually is. If no box exists, use the place's marker position and say so.
7. **Day / night / Sun and the offers.**
   - Existing: `SolarRule`, `TimeOfferRule.RealHourOffer` / `DateOfferOf` / `RealHourPhases`, the `date_offers` data, the stops' `sun` field, and `WallTimeHost.Site` / `SunNow`.
   - Add a pure `TimeOfferRule.Due(time, utc, site, audience, said)`.
   - Register the unprompted records `time.offer` and `time.grows` through `WallTimeRegistrations.Register(UnpromptedRegistry)` plus the `AppUnprompted` line, with the Lab fixture's values. The notice view is skin and comes later.
9. **The sweep's pacing.**
   - Existing: `TimeRule.Sweep` / `SweepAt` (Calm eras, Reduce Motion steps, lead/out, max).
   - Add a plain C# `TimeSweepRunner`, ticked by the host. It moves `TimeState` along the knots, takes Calm and Reduce Motion from the profile, and raises each beat's place ids.
   - If `TimeControlView` runs its own glide (`TimeControlRule.GlideSeconds`), move it onto the runner. One glide only.
10. **Quick acts as wall data.**
    - Add `quick_acts: [Years stop ids]` to time.json (empty = every act), plus a validator line.
    - LivingRoom gets c1700, quake, rebuild.
    - The reader belongs to Stories (M6).
11. **Editor rows: data + bindings.** Pattern: `Wall/Editor/ZoneRows.cs` (M3k): ctx.Edit, the window's undo, Save, live push.
    - 3.1.4:
      - axis Home;
      - stops: Date, Name (cells by the scope bar's language + audience; never a per-field override), Importance, and on Day stops Its look, Its bell and Its sun;
      - highlights: name and span;
      - Rules: Home after a pause (Never / 10 / 30 / 60 min);
      - Date offers;
      - Quick acts;
      - Sun as a reference row to 3.1.7.
    - 3.3.1: Built, Lost in (with a read-only presence line), Today's state.
    - 2.4: Through time (mode, after, tag).
    - Zoom stops stay read-only.
    - Wire GeoSiteHost to a live push of geo.json if a row edits it, otherwise say why not.
    - The index: rows' status and `builtBlocks` (M4 once its rows draw).
12. **Pause-home on the flat wall** (decided: option b). WallArSessionHost's step out of the background also raises Resumed on flat or no-AR walls, so the time goes home there too. Test it.

Decided: a crossing's `First` is per wall load until M5a needs more.

**Tests:** EditMode for each new pure rule (Due with the site, runner beats incl. Calm and Reduce Motion, quick_acts validator), plus Editor rows (each row changes the record; undo; one real click per new control family). PlayMode: extend `WallTimeEngineSceneTests` (sweep runner moves the clock; pause-home on the flat wall). One planted break per new test family. Feature tier, with the fixtures named. CORE only if you touch shared code (name it).

**Prints:** the POI Editor 3.1.4, 3.3.1 and 2.4 in the dark skin at 880 and 620. There are no Game-view visuals.

**Report:** round-close, with the exact path list.
