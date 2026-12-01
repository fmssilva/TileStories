## `And now: Unity block T1 -- Limpeza dos testes · CORE ~6 min, FULL ~26 min, every guarantee kept`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Lab L2b/L2c run beside you on Lab paths. Commit nothing.
**Heavy lock:** `C:/Users/franc/AppData/Local/Temp/ts_heavy.lock`; `owner.txt` = lane + tier + what + start time. A run needs ≥ 1.5 GB available (`\Memory\Available MBytes`); under that, wait. Import workers 1 desired / 0 standby: leave them.
Goal: the audit `proj_guides/_Test_Suite_3.md` §9 chunks F1-F6, in its order. Test files only, plus the test helpers; no runtime code.
Read: `_Test_Suite_3.md` (all), skill `test-suite-review`, `unity-test-run`, `unity-playmode-fixture`; `.clinerules/40-testing.md` §3.
Decided (developer 2026-12-01: "os testes antigos já foram bem limpos... CORE com o que é realmente necessário"):
- CORE = `category_names: ["Core"]` PlayMode (the critical path only, method / TestCase tags) + the full EditMode suite (every guard).
- NavBar walk: bottom bar only, one case; screenshots behind `TestEvidence/NavBar/RENDERS`.
- Cards container: kept → gallery cases (the M2 card restyle follows the Lab).
- Every removal names the test that keeps its guarantee (proof per removal), or says "obsolete because ...".
Build (order from §9):
1. **F1 CORE re-aim:** the 15 class-level `Core` tags → method / TestCase level per §7; `_Test_Suite_1.md` §3 + `unity-test-run` §5 times updated.
2. **F4 duplicates + obsolete:** §6 table; fold scene-only asserts into the seam tests first; HeroMeasure flag + gate before set-up.
3. **F2 NavBar walk** + **F3 matrices → one case per behaviour** (PageChrome, Story, Hero, Sections, Locate, ShowAfterReading, Effects).
4. **F5 scene once per fixture:** measure one fixture's set-up first; `[UnityOneTimeSetUp]` load + per-test reset + a guard that state does not leak; wall + gallery fixtures.
5. **F6 condition waits:** `Settle(x)` → until-still with a cap; the `Open` helpers; set-up `Wait(0.8f)`; measure NavBar + PoiCardScene before/after.
TEST PLAN:
- Baseline: none (0dab6ad is green: CORE PlayMode + full EditMode at M2.0b, M2.0c Feature).
- Tier Feature per chunk: the fixtures that chunk edits (named), ≤ 10 min per run.
- F1 ends with one CORE (to measure it). F5/F6 are shared ground: one CORE at the end. No FULL: the Architect runs it at night and compares totals.
- Never widen on your own.
Stop when: F1-F6 done, CORE ≤ 6 min measured, the removals table with proofs, Feature + CORE green. Budget stop: F1 + F4 + F2, hand off the rest.
Docs: `_Test_Suite_3.md` §10 "measured" column; `40` §3 times if they move.
Out: runtime code; Lab; device builds. Paid calls: none. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: none in Unity.
Report extras: the removals table (test → kept by / obsolete because); CORE and per-fixture times before/after; skipped count before/after.
System notes: yes.
