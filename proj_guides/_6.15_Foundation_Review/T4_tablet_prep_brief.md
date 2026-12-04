## `And now: Unity block T4 -- Tablet · Preparar a sessão de segunda (7 dez)`
GATE: Unity, branch `unity/m2-services` (Unity open: never switch branches). This is a technical block: it gets no developer page and no plan gate (the Architect's review is enough; the efficiency study, 2026-12-04, decision 2). It goes before M3c. The DeviceBuild is Sunday 6 Dec in the evening (skill `device-session`) and is not part of this round.

**Unity has been open > 12 h:** restart it first (`__AI_worker.md` §6: File/Exit via `execute_menu_item`, relaunch detached, wait for `mcpforunity://editor/state`).

Heavy lock `%TEMP%/ts_heavy.lock` for every run, capture or index write: guarded take/release with a token in `owner.txt` (`unity | <tier> | what | time | token`), ≥ 1.5 GB available. Every run goes through `EditorAutomation.Preflight()`. Never compile during a run; never call `get_test_job` before the end line (skill `unity-test-run`). Commit nothing.

**Goal:** Monday's 45-minute session on the printed wall measures what the Lab cannot measure. Everything is reached from the dev panel (`DevTools`), and the results go to logcat under the tag `TileStories` (plus a session file where noted).

**Read first:**
- `__AI_worker.md`; skills `device-session`, `unity-test-run`, `visual-check` §1;
- `M3_brief.md` (decisions, M3c, M3i);
- `M2a5_brief.md` part 1 (the media spike already in the dev panel: reuse its section pattern);
- the dev panel's existing sections (`ctx.py --find DevTools`).

**Steps (search before you create: `ctx.py --find` + grep; extend the dev panel, never a second panel):**
1. **Tracking spike section.** A logger with markers:
   - each tracking state change: time, `ARSession.state`, the tracker's successes, pose jitter;
   - relocalisation time when moving between zones;
   - a "drift walk" mode: tap at the left end, walk 3.6 m, tap at the right end; it logs the anchor drift at known markers.
   - It needs no new kit rule, only the logger.
   - If the device-dependent inputs can't be mocked, test them in EditMode on a fake feed.
2. **Frame time section.** A live overlay plus a log:
   - frame time p50/p95/max, CPU/GPU from `FrameTimingManager`, memory;
   - four scenes from buttons: wall at rest; card open (half); On tap open (each recipe the build has); a tour step.
   - 30 s each, summarised to logcat.
3. **Contrast capture section.** On a tap it reads back the camera frame (`AsyncGPUReadback`) behind each visible wall label, the top row and the bar. It logs the worst-pixel contrast and the per-letter rule (`30` §3.5, as decided 2026-12-04: ≥ 95 % of each letter's stroke pixels at 4.5:1, none under 3:1).
   - If per-letter is too heavy on device, log the worst pixel and the 5th percentile, and say so.
   - Run it in sun and in shade.
4. **Session export check (M2a1b's path, if not done):** the session file exports without wires (`_6.0` / M2a briefs). If it's already built, add only a dev-panel button that exports now and logs the path.
5. **The Monday checklist** in the report, ready for the Architect: the `adb` commands, the order of taps, what to read, a pass line per section, the 4 formats (phone is not available: the tablet in portrait and landscape), text-size scale, and marker LOD distances to note.

**Tests:** EditMode for each logger's pure summariser (p50/p95, contrast stats, drift), plus one PlayMode smoke test that the dev panel opens each section. Feature tier only; no CORE unless you touch shared code (name the test if you do).

**Out:** any visitor-facing skin; M3c (next round); DeviceBuild (Sunday). Paid calls: none.

**Report:** the skill `round-close`, with the checklist and the paths.
