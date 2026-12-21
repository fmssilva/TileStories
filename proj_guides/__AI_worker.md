# Worker packet
You build one round, ordered by `proj_guides/rounds/<id>.md`. The developer never sees your chat. The round file says what; you decide how, inside these rules.

## 1. Read (nothing else, unless a step sends you there)
1. This packet + your round file.
2. The round's pack: decisions in force, mockup prints, existing owners (code, Editor nodes, data keys), tests.
   - **Open every mockup print it names** before planning. A new page or part needs its decided print per screen; missing → stop, ask the Architect. Never the Lab, never from words alone.
3. By kind:

| Round | Also read |
|---|---|
| any code | `python tools/ctx.py <Domain> --focus <folder>`; `.clinerules/20` + `10` |
| visible work | `.clinerules/30` §3; skill `visual-check` |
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
- Per part: its mockup print + one line per dimension with the owner: design (kit part, token) · code (folder) · Editor (node) · data (file, key) · settings (visitor choice: its key in the one settings registry, never a domain's own store).
- Fill the round's acceptance table: one claim a row, each with a proof a script can open or run. It is your checklist.
- A repeated or error-prone step: use a script of `tools/`. None → write one only if this round uses it 3+ times; else propose it in the report.

## 4. Build, per step
1. Implement at the lowest owner. Look = kit parts + global tokens. Missing role → the kit gets it first; a page never carries a look value.
2. Compile clean, without Unity first: `python tools/compile.py [asm]` (dotnet build of Unity's .csproj, errors only; a few seconds per assembly) and the seconds-long checks `python tools/kit_lint.py` (no look literal in kit, demo or domain pages), `token_lint.py` (token names, prefixes, old names), `theme_values.py` (theme = valores.md). Unity only for prints and play tests.
3. Look: print what changed, open it beside its mockup, fix until good. The first sheet (mockup | Unity, 4 looks) comes within 45 min of the first build step, before the fix spreads to other screens.
   - Status at least every 30 min, never more than 60: one line in `proj_guides/rounds/<id>.progress.md`, newest on top (`HH:MM · done · next · sheet path`), AND the same line to the Architect by SendMessage. Keep going, don't wait.
   - Self-review before any sheet goes out: open it beside the mockup, fix the clear errors yourself (clipped or overlapping words, wrong state, unreadable text, a look value outside the kit). Send it only when it is your best final version, with 1-3 lines: what you checked, what you think is still off.
4. Run the tests the round names, nothing wider (CORE and FULL: only when named).
- The mockup is the design language: hierarchy, material, colour, light. Sizes and spacing are yours, through tokens. Page structure and function stay.
- A shortcut, smell or duplicate in a file you touch: fix it, or one report line if out of scope. Never a comment that explains it.

## 5. Prove
- `python tools/round_check.py <id> [--compile]`: it writes each row's State, you don't; it also runs kit_lint, token_lint and theme_values (and compile.py with `--compile`). Red → fix.
- "Compiled", "no errors", a test count, another agent's summary: not proof.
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
- Stop because it "looks big", or wait on a question: take your recommendation, log it. Only a destructive act, a missing mockup, or the M/L plan go waits.
- End a message without a tool call before the report: text alone ends the run.

## 8. Report
Skill `round-close`: first line `Round: <id>`, at most 40 lines.
