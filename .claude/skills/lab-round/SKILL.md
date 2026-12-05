---
name: lab-round
description: A TileStories Lab round (HTML prototype, proj_guides/_4.2_TileStories_Lab/lab_src) - build cycle (shared parts, build, capture matrix, Editor rows with demos, then tests), Lab rules, short test tiers and limits, Unity-buildable effects, drafts-only media. Must-read for every Lab round.
---

# Lab round (worker)
- Lab `README.md` + `PROTOTYPE_STRUCTURE.md` replace ctx.py, Unity paths and the compile. No Unity MCP.
- Name the decision the round settles (data, Editor rows, flow, look, Unity path).

## 1. Per feature, in order
- **Stage 0 · Mockup first** (the developer, 2026-12-05; how: skill `design-study`): a new feature or a redesign starts as a quick mockup study: phone portrait Base, every control, state and option visible, real components and tokens injected into a clean build (never saved to src). One PT page; the developer decides (1-2 cheap passes). Only then the Lab build. Small fixes skip it. **Start from the recommended whole** (2026-12-05): first compose every recommended decision into one clean integrated mockup (the whole screen good, no known flaws left for "the build"), then show each question's options as variations of that whole, never from today's basic state. End each study with the final integrated mockup.
- **Two stages** (the developer, 2026-12-04):
  - **Stage 1 · Base** = phone portrait · Premium + Playful · light · EN · text M. Build the whole feature (every panel, page, state, Editor row) only here. Propose the design options the framework should offer (Editor options) + the recommended default; the Unity path named. Walk, prints and page in Base only; tests = the logic + the critical path. The developer validates function, flow, panels, placement and look here. Commit.
  - **Stage 2 · Variants** (only after he approves Base): only layouts that change (tablet, landscape) and new surfaces in dark. Text S/L, PT, Fun: checked automatically (cuts, contrast), no prints for him (Unity walks every variant). Page = only what changes and what broke. Commit.
  - **Fidelity:** data + Editor rows 100 %, words 100 %, flow 90 %, look 80 % in Base, tablet/landscape 70 % (only changed layouts), motion 60 %, pure rules 100 % in kits, media 30 % drafts, AR/device/performance ~0 % (early Unity spikes); Lab tests guard decisions only.
  - Never prints of other formats/looks in Stage 1; never re-decide Base in Stage 2.
- **Plan first** (`__AI_worker.md` §3.2): existing behaviour first (search by what it does; a proposed mechanism is a hypothesis; extend, never a second), plus the duplication audit. Each step names "existing: <owner + rule>" or "none found: <queries>".
0. **Shared parts:** base components + global tokens; no literals. Missing token/component → shared layer, never local.
1. **Build:** `python build.py`, checks at 0.
2. **Visual walk** (skill `visual-check` §1, a gate before step 4): every action and sub-button pressed, every state, the stage's matrix (above); judged as a designer against `proj_guides/design_examples/`; fixed until good. Loop 1-2 (build only).
3. **Editor:** every option has its row (default + demo) on its node; change each row and print the phone (effect at once, no side effect on another row, no needless row); capture + judge the tab.
4. **Then tests:** real-page behaviour (taps, gestures, clock), edge cases, measured rules, pure logic. Tag a few critical-path checks "core".

## 2. Rules
- **Unity-buildable:** each effect names its path: Native · Build (+ mobile cost) · Import · Browser-only (labelled, not judged). Simulating differently is fine if the path is named. UI Toolkit: no backdrop blur, no USS gradients, one text-shadow, no 3D transforms, no z-index; linear colour. Unsure → `unity_reflect`/`unity_docs`.
- **One home per feature:** state, defaults, drawing, rows, demos, test in one module. Named registries; never wrappers or re-declarations (the build refuses them).
- **Every feature has a row** (at least On/Off), each row names its demo (view, part, state, action); the self-test fails rows without one.
- **No silent fallback:** stand-ins (device voice for a missing clip) shown in the Editor.
- **Edit scripts:** Write tool + Python, never shell heredocs; read with `newline=''` (test files are CRLF); assert every anchor (`count == 1`) before replacing; never name a JS variable `S` (the structure check counts the old root).
- **Heavy lock:** never wrap the lock script in `timeout` (a killed wrapper leaves the lock held); run it in the background. The test cap counts first runs; reruns of reds are reported apart.
- **Tests run in the prototype:** each test state = a scene/button the developer can press (Ask Azu console); automation presses the same; results say where to redo them.
- Complex sample data on purpose; the developer performs real authoring actions, never faked.
- **Media = drafts:** 1-2 cheap takes, most striking used as is. Paid generation only as briefed. New guide lines → listed for the Architect.
- `PROTOTYPE_STRUCTURE.md` updated in the same round.
- **Validation page** (`design_review/v*_validacao.html`, PT-PT; the developer, 2026-12-04): sequential, one block per set of prints. Each block: what we are looking at → the prints → the details to check → that block's decisions (options + recommendation). Then a short "O que mudou" and "Onde abrir no Lab". Never all prints first and every question at the end. **Concise:** simple bullets with the important ideas, one line per decision + recommendation; never dense prose or a manual (the developer, 2026-12-04). Prints: Stage 1 = Base only (phone portrait, Premium + Playful, light, EN, M); Stage 2 = per variant (4 formats for layout, light + dark for looks, text L, PT, Fun), only what differs or broke. Settled choices use their decided config, never re-printed (e.g. On tap: V2's defaults).

## 3. Test tiers
- **Feature (~5-15 min), every round:** own test files + mutation, the touched tab's self-test (`tests/runtest8.ps1 -tabs <tab>`), ≤ 1-2 named files for a changed shared function. Never "every module you change".
- **Core every 4-5 rounds, full every 12-15 + before Unity hand-off,** only when essential. Shared-code rounds still close on Feature; their core run is pulled forward.
- Core/full run on a worktree of the merged HEAD beside the next round (Lab only; Unity never); reds → items of the running round.
- **Limits:** 10-min limit per file; walks `-minutes 10`; check CPU/memory first; one heavy run; reds rerun alone, never a 2nd full. A walk far slower than last time = a leak.
- Full skips `*_live`. Most long-tier reds = stale checks after renames → next round.
- Local: `node run_tests.js [--core] [--only=a,b]`; server `tools/serve.py` (port 8642); `python -m pip` (3.13).
