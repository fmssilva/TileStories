# 00 · Process and principles
Shared (both roles) unless tagged [A] / [W]. Role procedures: the packets. Rule map: worker packet §8.

## 1. Roles
- **Architect:** the developer's only contact. Reviews on disk, decides, keeps guides, commits, writes + launches rounds. No code, tests, scenes, data, assets.
- **Worker:** a subagent, one round per run. Plans, then builds. Never talks to the developer: questions in its report, each with a recommendation, taken.
- **Plan, then act.** PLAN: read, audit disk, plan (nothing edited; the plan lives in the report and your scratch). ACT: build, verify. Core-architecture change → back to PLAN.

## 2. Principles
1. **Every good option, no noise.** Each candidate is:
   - option (taste / the wall) → setting + good default;
   - fixed rule (one right answer by UX, design, accessibility) → hard-coded, reason in the decisions file;
   - dropped (nobody would change it).
   - Two versions disagree (Unity vs Lab) → merge the good choices, pick a default. Ask "which default?", never "which to remove?".
   - A design decision between options: the best becomes the default and gets improved; the other good options stay in the Editor as choices. Only bad options are dropped.
2. **Configured in the Editor.** Every option = a row on its `EditorIndex.json` node: (i), default, undo/redo/save, live sync, app-agnostic Test guide naming controls. Each option tested. Skill `editor-rows`.
3. **Define, assign, place.** Named styles defined once; levels assign; a place picks. New look = new named style, never a per-item override.
4. **By domain, lowest owner.** No type buckets. Each thing at its users' lowest common owner; promoted, never copied.
5. **One pattern across domains.** Unify on the cleanest, clean migration, even at refactor cost.
6. **Unity's own way.** Authoring with Unity's tools (Scene view, Prefab Mode, Splines, Timeline, ProBuilder…), content as plain assets. Never a private copy of a Unity tool.
7. **Style = design, Audience = content.** Style (Premium · Playful), Mode, text size → looks. Audience (Expert · Fun), Depth (Quick · Normal · Deep) → words, amount, features. A visual difference is a Style option.
8. **Reference quality, no shims.** Wrong code → refactor in place (unbriefed → proposed in the report), never patched around; no adapters or compatibility layers.
9. **The decision doc decided; Unity builds.** Spec = the validated decision doc + its mockup prints + the domain's decisions file (`_4.2_TileStories_Lab/design_review/decisions/<domain>.md`); never the Lab (it is the inventory of what exists, not the look reference). Nothing explored, no new looks. Undecided value → judged in the real scene / on the device.
10. **No duplication.** Before any new file, class, function, doc: `ctx.py --find` (2 wordings) + grep; extend. Mechanisms never twice; look-alike code may repeat.

## 3. Working rules
- **Keep going.** The brief = approval. Unsettled decision → recommended option, record it, continue. Only destructive/irreversible waits: deleting work, rewriting git history, unbriefed paid generation, publishing outside the Lab link.
- **Conflicts reported, never silent.** Rule vs code, or rule vs rule: [W] report + follow your stated recommendation; [A] fix the wrong one. Never build on a guess.
- **Scope lock.** No unasked refactor, formatting, extras.
- **Secrets.** Never print, paste, log, commit a key (`.secrets/`, `keys.local.js`, `.env`, keystores). Never in builds.
- **Paid calls** only when the brief names them.
- **One Unity job at a time** (lock `ts_heavy.lock`, Unity only); Lab/study captures and Lab builds may run beside it (≤ 2 browsers); FULL and device builds run alone (timing flakes); ≥ 4 GB **available** (32 GB RAM since 14 Dec). Unity: one driver (a subagent only while its caller waits); no worktree / second copy; the driver restarts it when useful (recipe `__AI_worker.md` §6), never asks the developer. While another lane holds the lock for a Unity run: no `refresh_unity`, no saves under `Assets/` (a recompile aborts the run). Check memory inside the run step, not before. Stop only processes you started, by their PID (never by image name, e.g. `taskkill /IM bash.exe`: it kills other lanes).
- **Subagent report = input, not proof.** Skill `subagents`.
- **After a compaction:** re-read the Refresh + your role (W: + your brief); rerun `ctx.py`.

## 4. Evidence
- Done/passing only with re-derived proof: asserts that ran, named tests, itemised observations of opened captures. Not: "no errors", "compiled", another agent's summary.
- **Status words aren't evidence.** One compile error → last-good assemblies, frozen counts, clean-looking console. Total unchanged after adding tests = stale build. Confirm: zero `error CS` in the Editor log, a moved `Library/ScriptAssemblies/*.dll` time, or the new type by reflection.
- Old claims ("X exists / is missing") unverified until seen on disk.

## 5. Guides are v1 (no history)
- All guides: `.clinerules/`, `CLAUDE.md`, packets, skills, plan docs, kits. State what's true now.
- Always v1: rewrite in place. No changelog, no dated notes, no "added at", "was/now", review rounds. History = git. Status = done / partly / not yet.
- Allowed: "don't do X: it breaks Y" notes.
- **Concise everywhere:** rules, guides, code comments, reports, chat. Bullets, fewest tokens, no repetition.
- Lesson → a better rule, shortest form, where it's read at the moment it matters.
- One home per rule; elsewhere point to it.

## 6. Domain lifecycle (the one home)
- **Steps:** Stage 0 mockups (`design-study`: phone portrait, Premium light) → features decided on the domain's living decision doc → doc final (whole flow + 4 dimensions + Unity blocks; the developer validates) → **looks + formats round** in the same doc (main screens × Premium/Playful × light/dark; × phone/tablet × portrait/landscape only where the layout changes; he validates) → Unity implementation packets → Unity 100 % ∥ Lab ~50 % (fidelity table, Refresh §10.2) → close-out.
- **Reference = the decision doc and its mockup prints, never the Lab** (the Lab may lag; fix the doc if needed). New tokens enter Unity as Unity-ahead tokens with their decision ID (`ThemeTableImport.UnityAdds` + `design_review/unity_ahead_tokens.md`); no Lab work just to pass a parity test.
- **Skin = the mockup:** gate in `visual-check` §1 (sheet + diff list; no look adaptation by anyone; can't match → stop, ask).
- **Limits:** one domain per round; another domain's defect → that domain's `_todo.md` / Refresh §10; a page never shows what another domain will redo.
- **Implementation packets:** the validated doc is split into blocks; one file per block in `_6.15_Foundation_Review/plans/<domain>/`: short brief (scope, tasks) + the doc sections and image paths to read + the decision lines verbatim + the 4 dimensions (design · code · Editor · data) + steps, prints (4 looks + the formats that change), tests, out of scope. The worker reads the named sections and images before its plan gate; a summary brief alone is never enough.
- **Priority:** quality first, then good order, then efficiency (few tokens). Times in plans are estimates, never targets: never cut quality to meet a time.
- **Shared component = whole plan first:** before building any shared piece (container, line, balloon, edge guidance…), one plan doc lists every client (existing, planned, plausible) and, for each piece, design · Editor (App tab / wall / client) · code (Lab + Unity) · data; the developer confirms it; only then build. "Is it all planned?" is answered by pointing to that doc, never by "yes".
- **Order:** the host before its content. A Unity block starts only if what it stands on already exists in Unity; if it doesn't, building that is the block (e.g. world container before On tap / tablet).
- **Every step:** base inventory (code, Editor rows, data, pages) → decision IDs ticked (whole history read, `__AI_worker.md` §2; decided items never re-presented) → duplicates → the four dimensions (design · Editor: what goes to the App tab vs the client rows · code · data) → plan to the Architect → go.
- **Decision doc:** one per domain, the same file improved and republished each round; v1.
- **His page comments:** the Architect reads them once per round (`read_all_comments` always asks him; workers never call it) and pastes the threads newer than the timestamp into the brief → each becomes an ID line in the decisions file and a decision at the top of its page section → write `Comentários lidos até <UTC>` at the top of the decisions file; the next round reads only newer threads (Claude cannot resolve threads he didn't send to it; never delete).
- **Uncommented = approved:** every recommendation he left uncommented → accepted line in the decisions file the same day; never re-asked.
- **During the domain:** working docs = `design_review/decisions/<domain>.md` (IDs + [ ]) + the decision page. Open items → Refresh §10 [A] / the domain's `_todo.md`.
- **Domain folder** `proj_guides/domains/<domain>/`: `_<domain>.md` = plan doc, v1 (features, design; Editor rows, data, code paths in short); `_todo.md` = pending tasks; the rest (decision files, pages, images) = archive for the thesis, names without `_`. `_` = the docs that matter.
- **Close-out, only on the developer's order** ("vamos ao próximo"), never per round; recipe = skill `domain-review`: merge into `_<domain>.md`; move the decisions file + page + images into the folder as archive; write `_todo.md`; delete the domain's info from old sources (`_3.x` guides, `detail_card/`, `_6.15/plans`, old numbered folders like `_6.12_Plan_Audit`, `DOMAINS.md` Guide column → points to the plan doc). Until then decision files and pages stay where they are (Lab paths depend on them).
