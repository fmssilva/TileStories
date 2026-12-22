# `tools/ctx.py` · spec
Replaces `10-structure.md` §5 (the hand-written tree) and "read `EDITOR_INDEX.md` in full". Python 3 stdlib only, < 5 s, ASCII markdown out.

## Modes
| Command | Prints |
|---|---|
| `ctx.py <Domain> [--focus <folder>...]` | the round context (below) |
| `ctx.py --find "<words>" [--in code,editor,tokens,guides]` | every match, path + description |
| `ctx.py --tree [<path>]` | the whole generated map (developer browsing) |
| `ctx.py --check` | files/folders without a description; descriptions whose file is gone |
| `ctx.py --budget` | always-read chars per role vs caps |
| `ctx.py --domains` | `DOMAINS.md` rows |
| `ctx.py --level L0 \| L1 <Domain> \| L2 <id> \| kit` | one card of the project by levels (below) |
| `ctx.py --round <id> [--verify]` | writes `TestEvidence/rounds/<id>/context.md`; `--verify`: exit 1 when stale |
| `ctx.py --links [--since <commit>] [--round <id>]` | owners named by domain docs and the round's pack resolve; registry rows match disk and their limits; new or changed files have their header line within its limit |

## The project by levels (`tools/ctx_levels.py`, U-CTX-LEVELS)
- **Levels, 5 dimensions:** L0 project (each domain, Editor tab, kit level, data family, settings group: one line) · L1 a domain (its folders to depth 2 with their registry rows, Editor nodes it owns, families it owns and reads, settings groups, kit parts its code uses) · L2 one node: `code:<folder|file>` (children: folder rows, file header lines within the limits), `ed:<number>[/<row words>]` (rows: kind, status, data key, help), `kit:<Part>` (its kit.md row) or `kit:L<n>`, `data:<family>[><key>]` (record type, fields, Editor rows on it), `set:<key>` (planned until U-SETTINGS: the ontology group). `--level kit` = the kit card (L5 + L4 name -- what, L3 names).
- **Budgets (bytes):** L0 6,000 · L1 6,000 · L2 3,000 · kit 5,000 · a round 22,000 for one section + 2,500 per more section + its rules block. Over → the card says OVER and `--level` exits 1: split the node. In a round's context.md a card over its own budget (L2; kit cards 5,000), then the file over the round's, is cut, never silently: an Editor node folds to its groups (`ed:<n>/<group>` in full), a kit card drops options and demo pages, then lines go off a card's end (first the Editor nodes, the pack's own kit parts last) with a line saying how many and where the full card is; `Bytes per card` marks it `CUT from <n>`. Still over → `--round` exits 1.
- **Round context:** the round file's `## Pack` + `Look:` + `Paths:` → the docs and sections it names (`§6`, `§6, 7`, `§1–5`, `lines a–b`) → each section's owner lines (`- **Peças/Código/Editor/Dados/Settings:**`, backticked names, Editor numbers, or prefixed ids `kit:X`) → L2 cards; + L0, L1 of the round's domain (doc → `DOMAINS.md` guide, else `Paths`), the kit card and `_app-tab.md` «Regras de todos os ecrãs» when `Look:` is not n/a, an L2 card per `Paths` folder below a domain's Runtime; «Rules you will be checked on» (round_check's touched-file rules that concern the `Paths`, generated from `round_check.TOUCHED_RULES` with the checks' own numbers); the kit parts the `Paths` code files already use (most used first, full rows for 8, the kit's own files not counted); the test fixtures of the round's domains (`<Domain>*Print*` files and static helper classes of its tests); the planned names (`novo:`, settings keys). A fingerprint (pack, each named section, each owner's L2 card: headers of named files, Editor nodes, registry rows, kit.md rows) goes in the file; `--verify` compares it, skipping sources inside the round's `Paths` (its own work) and generated files as sections (kit.md), and is red when an owner the pack names resolves to nothing. `round_check` runs `--verify` and `--links --since <Base>` every round.
- **Links:** red = a folder without a registry row (also one the domain shape describes), a row over its limit, a row whose path is gone, a folder row naming an Editor number that does not exist, a code file added or changed since `--since` without its header line or with line 1 over the limit, with `--round <id>` an owner the round's pack names that resolves to nothing, and (only for domains whose registry head says `# links: strict`) an owner name in their doc that resolves to nothing; other unresolved names are warnings. A name written `novo:<name>` (planned, not built yet) is never red: `--links` lists it under Planned, and says «exists now» once it resolves.

## Round context (`<Domain>`), in order
1. **Big picture (always, ≤ 4 k):**
   - project levels 1-2: `Assets/{Apps,Framework,...}`, each `Framework/<Domain>`, each `Apps/<Wall>`, `tools/`, `proj_guides/` — one line each;
   - Editor levels 1-2: each tab + its first line, each node (number, name, status) = `EDITOR_INDEX.md` §4.0 + §4.0.1, generated from the JSON.
2. **The domain in detail:**
   - path to root: each ancestor with its siblings + descriptions;
   - the domain's full subtree, a line per file. Big domains (Card, PoiEditor): descriptions for `--focus` folders and folders the round section names; elsewhere file name + public type names;
   - `Rules/`, `Data/`, `Screen/`, `World/` headers listed first.
3. **Shared ground, always with descriptions:** Services, `Services/Runtime/Ui` (Theme, Shared), LookKit, TestKit.
4. **Lower domains it may reference** (from its asmdef references): folders, file names, public type names.
5. **Assembly levels:** read from every `.asmdef` + the planned slots line of `10` §2.
6. **Editor:**
   - index head "Before you add an Editor row" 1-7 + cell model §1.4 (verbatim, from `EDITOR_INDEX.md`'s hand-written head);
   - the domain's nodes (owners from `DOMAINS.md`) + nodes whose rows name the domain: every row (name, kind, status, part, help, data key, block);
   - `--node <id>` adds any node.
7. **Tokens:** every `--ts-*` from `Theme.default.uss` (light block; names repeat per mode) with its role line = first sentence of the preceding comment (≤ 100 chars), grouped by prefix; then each component `*Tokens.uss` name + comment.
8. **Domain material:** its `DOMAINS.md` row: guide, kit, decision-sheet section (`_4.12` heading), Lab files, token sheets.
9. **Footer:** chars per section + total; warnings (missing descriptions in the domain, ctx errors).
- Budget: ≤ 70 k chars total (cap `ctx` in `DOMAINS.md`; the Architect's decision of 2026-12-01). Over it, cut in this order: shared ground (3) and lower domains (4), then token role lines (7), then Editor help texts and node details (6), and only then the domain's own descriptions (2), shortened, never removed.
- Never truncated: the domain's subtree (step 2) and the Editor rules 1-7 + cell model. If even the cuts above are not enough, the listings 3, 4, 7 and the node rows of 6 are cut from their ends; the footer says what was cut and points to `--find` / `--node` / `--tree` for the rest.

## `--find`
- Searches names AND descriptions of: files, folders, `notes.tsv`; each code file's whole header block; public/internal type and member names (regex over `(public|internal)( static)? (class|struct|enum|interface|record)` and method signatures); EditorIndex tab/node/row names, help, data keys, part ids; token names + role lines; `proj_guides/` file names + `##`/`###` headings.
- Case-insensitive, all words (AND), ranked: name hit > description hit; ≤ 60 results, grouped by source.
- Output: `path:line — description` / `node 3.3.6 › row — help`.

## Description sources (lowest owner, no copy)
- `.cs`: first line of the comment block before the first type (970 of 999 files have one).
- `.uss`/`.uxml`/`.py`/`.js`: first comment / docstring line.
- Folders, scenes, assets, JSON, media folders, `.asmdef`: the registry, one file per domain `tools/notes/<Domain>.tsv` (+ `Apps.tsv`, `_project.tsv`; `path<TAB>line`). A folder row = what it holds + what does not go there; never a child file or an Editor number. Word limits: the one table in `.clinerules/10-structure.md` §0 (`ctx.LEAF_WORDS`, `FOLDER_WORDS`, `ROOT_WORDS`, `word_limit`; `test_ctx.LimitsTable` keeps both equal).
- Third-party/Unity-generated (TextMesh Pro, XR, Settings, Plugins, UI Toolkit): folder level only, never expanded.
- `.meta`, `Library/`, `Temp/`, `TestEvidence/` contents: ignored.

## Data it reads (one place each)
- `proj_guides/DOMAINS.md`: domain → folder, level, Editor owners (`time`, `map`, `play`, `screens`, `phones`… ≠ folder names), guide, kit, sheet section, Lab files, token sheets. Initial rows: Services, Wall, WallTime, Find, Card, AppShell, PoiEditor, DevTools, TestKit, Apps/LivingRoom + planned Geo, Guide, Stories, Routes, Games, Album, Feedback.
- `EditorIndex.json` path: from `DOMAINS.md` header (moves to `PoiEditor/` in M1 step 4; build ctx.py after that move).
- `EDITOR_INDEX.md` head (rules 1-7, §1.4).

## `--check`
- Lists: first-party files/folders without a description; `notes.tsv` rows whose path is gone; `DOMAINS.md` paths missing.
- **Warns** (exit 0) until the migration block lands, then **fails** (exit 1) via a `STRICT` flag in `DOMAINS.md`.
- A cheap EditMode guard for `.cs`/`.uss`/`.uxml` headers (shrink-only allow-list) is proposed for the guards block.

## `--budget`
- Sums each role's always-read set: worker = `CLAUDE.md` + worker packet + `.clinerules/*`; Architect = `CLAUDE.md` + Architect packet + `.clinerules/*` + worker packet §1 + §8.
- Caps (in `DOMAINS.md` header): worker ~66 k, Architect ~86 k, `CLAUDE.md` ~2 k. **Warns only.**

## Migration (its own small Unity block, after the trial design is agreed)
1. Script: for every old tree line, write the description into the file header (only where none exists) or `notes.tsv`.
2. **Lossless check:** every old tree description lands somewhere; the 62 cut-off lines rewritten and listed; the 76 untracked files flagged.
3. Header edits compile in Unity: one block, its own Feature tier.

## Trial (before deleting the tree)
- Old `10` §5 moves to `.clinerules/10-structure_tree_archive.md` (not read by default; fallback only).
- A/B replay of a past STEP 1 plan (M1 part 1 WallTime) on old vs new rules, then the first M2 round on the new.
- Measure: chars read before the first edit; misplaced files/rows; duplicates (Architect `--find` other words + grep); new literals; skills read vs the must-read table; a subagent quotes `CLAUDE.md` line 1; after a forced `/compact`, never-lose 1-5 still obeyed (in the VS Code extension).
- Pass: no rise in misplacements, duplicates, literals → delete the archive.

## Robustness
- `tools/tests/test_ctx.py` (unittest, small fixture tree): each mode, header parsing, token parsing, owner mapping.
- Any exception → message + exit 2; the worker treats it as a GATE item: stops and reports (`10` §0).
- Lab rounds out of scope (Lab README + `PROTOTYPE_STRUCTURE.md`).
