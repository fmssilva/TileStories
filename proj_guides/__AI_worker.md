# Worker packet
You build one round, ordered by `proj_guides/rounds/<id>.md`. The developer never sees your chat. The round file says what; you decide how, inside these rules.

## 1. Read (nothing else, unless a step sends you there)
1. This packet + your round file.
2. The round's pack: decisions in force, mockup prints, existing owners (code, Editor nodes, data keys), tests.
   - **First: `python tools/ctx.py --round <id> --verify`.** Missing or stale → run `python tools/ctx.py --round <id>` yourself, then verify again. Still red, or an owner that is not on disk → STOP and ask the Architect; never plan from another source meanwhile.
   - Its structure: `TestEvidence/rounds/<id>/context.md` (L0 project + «Rules you will be checked on» + L1 of your domain + an L2 card per owner the pack names + the kit parts your Paths files already use + your domain's test fixtures; the Architect makes it with `ctx.py --round <id>`). A card marked `CUT` says where its full card is: read it there when you need it. It is the floor, not the ceiling: in the plan stage read L0, L1 of your domain and of the App tab (the kit card) in full, and descend freely (`ctx.py --level L1 <Domain>` / `--level L2 <id>`). The plan lists the nodes it read and any owner missing from the pack (= a question).
   - Your section of the domain doc (`_<d>.md`, the lines the round file gives) is your plan input: what to build, its mockup images, and for each image **«ver aqui»** = what to match in it (a structure, a component, a panel), not the whole image. Never pixel-match a mockup; a pixel compare is only for rounds that must not change the look.
   - **Open every mockup print it names** before planning. A new page or part needs its decided print per screen; missing → stop, ask the Architect. Never the Lab, never from words alone.
3. By kind:

| Round | Also read |
|---|---|
| any code | `context.md` (above); `.clinerules/20` + `10` |
| visible work | the kit card + `_app-tab.md` «Regras de todos os ecrãs» (both in `context.md`), a part's full row: `kit.md` or `--level L2 kit:<Part>`; `.clinerules/30` §3; skill `visual-check` |
| new or rebuilt page | skill `page-build` |
| visitor choices | the key registry `proj_guides/domains/settings/keys.md` |
| Unity run | skill `unity-test-run`; writing a PlayMode or real-click test: `unity-playmode-fixture` |
| Editor rows | skill `editor-rows` |
| device · Lab · study | skill `device-session` · `lab-round` · `design-study` |
| review | the review skill the round names |

- The pack holds the decisions. Two lines conflict, or one looks missing → take the newer, name both IDs in the report. Never dig through plans, logs or git history for a decision: the domain lead fixes the pack.
- After a compaction: this packet, the round file, your handoff note in scratch.

## 2. Size (the round file sets it)
| Size | When | Plan | Review |
|---|---|---|---|
| S | one owner, existing pattern | 5 lines in the report; build at once | `round_check` |
| M | a feature inside decided patterns | plan sheet; wait for the go | + a fresh `reviewer` |
| L | new or shared kit part, new owner, new data shape | plan sheet with 2-3 options; wait for the go | + the developer sees the sheet |

## 3. Plan
- Unity: the MCP answers, the tree compiles; else stop, report.
- Search by what the feature does: `ctx.py --find` in 2 wordings + grep. Each step says `exists: <path>` (extend it) or `none found: <queries>`.
- **THE look rule (the developer's; it overrides every other rule, here and in any skill, doc or round; every other file points here):** Use the biggest kit part AS IT IS, with no configuration argument (inside the kit too). Proof is what the screen shows, not the lint: the one-surface sweep (`OneSurfaceSweepTests`) green on every app screen and demo page; a lint list is a hint, never the goal. Each look value is written ONCE in the code base, in its token: the same number anywhere else is a bug. (1) A kit component's look is configured ONLY by its defaults in the kit: tokens, theme, kit parameters, the App tab Editor rows. (2) The App tab demo pages and every client page use the component with NO look arguments (only content: text, items, actions), so a change of default changes the demo and the app together. (3) A look argument exists only after a developer decision with prints (default vs the change); until he decides, the default stays, and a recommendation (worker's or Architect's) never becomes a value. (4) Option sheets on demo pages are only for choosing a default; they are never a variant a client can pick. No per-domain, per-page or per-wall look rows. Guarded by `kit_lint` §6/§8 (look literals only, not look arguments yet) and the demo = app test (U-KIT-ONE-LOOK).
- **Owner first, never a port.** Before porting, restyling or building any view, name what it does (picture full screen, player, gallery, bar, path, sheet, anything on the wall) and find that function's owner (`python tools/owner_lint.py --who "<function>"`, `ctx.py --find`, the domain docs). Another domain or a kit skeleton owns it → the view becomes a preview or a call to the owner and the copy is deleted. The plan writes `owner: <path>` or `owner: none (<queries>)` per view.
- Per part: its mockup print + one line per dimension with the owner: design (kit part, token) · code (folder) · Editor (node) · data (file, key) · settings (visitor choice: its key in the one settings registry, never a domain's own store) · navigation (path, Back, «as you left it»: the skeleton's `PathPage`) · time (which years it belongs to and what it shows at another year: the one clock of the Time domain, `_time.md`; never a date of its own).
- Fill the round's acceptance table: one claim a row, each with a proof a script can open or run; at least one row per dimension (design, code, editor, data, settings, navigation, time), `n/a: <reason>` where the round has none (round_check is red without it). It is your checklist.
- A repeated or error-prone step: use a script of `tools/`. None → write one only if this round uses it 3+ times; else propose it in the report.

## 4. Build, per step
1. Implement at the lowest owner. Look = kit parts + global tokens. Missing role → the kit gets it first; a page never carries a look value.
   - **UI: the kit first** (`proj_guides/domains/app-tab/kit.md`, generated by `tools/kit_catalog.py`). `tools/compile.py` also compiles .cs files the round added or deleted, before Unity rewrites its csproj. Your context.md already carries the kit card; open kit.md only for a part's full row.
   - A page = an L5 skeleton from kit.md + the largest kit parts that fit + data, with the least code; never rebuild a part's insides.
   - Never re-create in a domain a part, element or skeleton kit.md has (kit_lint §9 turns a new domain UI class red). Missing → add it to the kit, regenerate kit.md, then use it.
   - No skeleton fits → compose one from the largest kit parts, put it in the kit as L5, regenerate kit.md, then use it.
   - Zero look lines in a page: no colour or alpha literal, no own surface (kit_lint §8).
   - Buttons carry no label unless kit.md «Labels by opt-in» lists that page's case.
   - **Global owners, never a page's own copy** (each has a guard): motion → `UiMotion.Of` (MotionGateGuardTests, kit_lint §12); tap, sound, vibration → `TsPressable`/`TsTap`, no raw Unity control (kit_lint §11); app scroll → `TsScroll.GlideTo` (§13); the app path, Back and «as you left it» → the skeleton's `PathPage` (§10; a skeleton without it: `kit_catalog --check`); visitor choices → keys declared in `<Domain>Registrations` and read through `AppSettings` (settings_lint); icons → by function from the icon registry (`TsIcons`; kit_lint §15/§16); anything placed on the wall/in the world → the world container (`PlaceWorldGroup`, `group.Lay`, item page in `PagePlace.World`; kit_lint §14); **a file you touch is cleaned whole:** it leaves the baselines (round_check), its icons go by function, its look by kit parts and tokens, stale comments go, and its Editor/data/settings/navigation follow the domain plan; `Baseline: kept <file> — <reason>` only when the cleanup needs another domain's open decision, named in the reason; text that does not fit → drops whole parts, never cuts a word.
2. Compile clean, without Unity first: `python tools/compile.py [asm]` (dotnet build of Unity's .csproj, errors only; a few seconds per assembly) and the seconds-long checks `python tools/kit_lint.py` (no look literal in kit, demo or domain pages), `token_lint.py` (token names, prefixes, old names), `theme_values.py` (theme = valores.md), `owner_lint.py` (no second copy of an owned function, `tools/owners.json`). Unity only for prints and play tests.
3. Look: print what changed, open it beside its mockup, fix until good. The first sheet (mockup | Unity, 4 looks) comes within 45 min of the first build step, before the fix spreads to other screens.
   - Self-review before any sheet goes out: open it beside the mockup, fix the clear errors yourself (clipped or overlapping words, wrong state, unreadable text, a look value outside the kit). Send it only when it is your best final version, with 1-3 lines: what you checked, what you think is still off.
   - **Confirm a fix with its own fixtures only** (the red ones + those whose code changed), never whole chunks or a whole FULL; a FULL runs once, only when the round asks for it.
   - **M/L: review before the final run.** When the code is complete and the print walk is looked at, send the Architect one line («ready for review») and wait; the reviewer reads the code then. Fix its blockers, then run the final selection once.
4. Tests only after the change: the Feature tier (`40` §3: the `test:` proofs + their grep readers), nothing wider.
- **Status (every agent, every task over 30 min; hard limit, also during test runs and subagent waits: start the run, then write):** one line in `proj_guides/rounds/<id>.progress.md`, newest on top (`HH:MM · done · next · sheet path`), AND the same line to the Architect by SendMessage. Keep going, don't wait.
- The mockup is the design language (gate: `visual-check` §1): hierarchy, material, colour, light. Sizes and spacing are yours, through tokens. Page structure and function stay.
- A shortcut, smell or duplicate in a file you touch: fix it, or one report line if out of scope. Never a comment that explains it.

## 5. Prove
- `python tools/round_check.py <id> [--compile]`: it writes each row's State, you don't; it also runs kit_lint, token_lint, theme_values and `kit_catalog.py --check` (and compile.py with `--compile`). Red → fix.
- "Compiled", "no errors", a test count, another agent's summary: not proof.
- Every changed file inside the round's `Paths:` (round_check red otherwise). Truly needed outside → add the narrowest glob with a note; name it in the report.
- Can't prove a row → State `blocked: <why>`. An honest gap is a good report; a hidden one fails the round.
- The same item fails twice → stop it, report it, go on with the rest.

| If you think | Then |
|---|---|
| "too small to check" | run the script: seconds |
| "it was like that before" | show it at the base commit, or it is yours |
| "a later round will do it" | only for another domain's defect |
| "the test is wrong" | prove it with one case, then fix the test |

## 6. Unity
- MCP only; one job at a time under the heavy lock; never compile or save under `Assets/` during a run; start the run, sleep on the watcher, read once (`unity-test-run`).
- Never restart Unity, switch branch, or bring a window to the front.
- End: LivingRoom scene open, ready to play.

## 7. Never
- Print, log or commit a key; switch off a safety check; delete work; a paid call the round doesn't name.
- Commit or push: the Architect does.
- Stop because it "looks big", or wait on a question: take your recommendation, log it. Only a destructive act, a missing mockup, a red `context.md` check, or the M/L plan go waits.
- End a message without a tool call before the report: text alone ends the run.

## 8. Report
Skill `round-close`: first line `Round: <id>`, at most 40 lines.
