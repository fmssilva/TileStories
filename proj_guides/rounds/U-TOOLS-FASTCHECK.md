# U-TOOLS-FASTCHECK · tools · checks without Unity
Size: S
Stage: build
Base: bd9d902
Paths: tools/*; proj_guides/domains/app-tab/valores.md; proj_guides/__AI_worker.md; .claude/agents/builder.md
Model: Sonnet, medium

Goal: a worker proves compile, kit use, token names and theme values in seconds without opening Unity, so Unity is touched only for prints and play tests.
Replaces: nothing (the Unity guards KitUseGuardTests and ThemeValuesMatchTests stay; these are the fast first line)
Out: no change under TileStories/Assets (read only); Unity is not used.
Look: n/a

## Pack
- Developer (21 Dec): «sim» to: compile without Unity + 3 Python checks, to make rounds more robust and faster, depending less on agents.
- Measured: `dotnet build TileStories/TileStories.Media.csproj -nologo -v q` compiles outside Unity in ~30 s (.NET SDK 8 installed; Unity writes the .csproj files).
- Owners to mirror (read them, keep the same rules): `TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseGuard*.cs` (no colour/alpha literal outside the theme in kit components and demo pages), `ThemeValuesMatchTests` (asset = valores.md), the level prefixes of AT-272 (`--ts-mat-*`, `--ts-surf-*`, `--ts-line-*`, `--ts-el-*`, `--ts-cmp-*`, plus the base/ink/colour groups the theme already uses).
- Also: add the 2 asset-only theme cells from KIT-FIX to valores.md (Premium dark ink-2 #e6dfd3; light Guide label #574012).
- Restrictions: Python stdlib only; each check < 10 s; exit 0 green, 1 red with file:line; a planted bad line must turn each red (prove it, then remove the plant).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | `tools/compile.py [asm…]` runs dotnet build on the named (default: all TileStories.*) csproj, prints errors only | file: TestEvidence/rounds/U-TOOLS-FASTCHECK/compile.txt | 0 errors, time listed | open |
| 2 | code | `tools/kit_lint.py`: no colour/alpha literal in kit components, demo pages and domain pages (same scope and allow-list as KitUseGuard) | file: TestEvidence/rounds/U-TOOLS-FASTCHECK/kit_lint.txt | green today; red on a plant | open |
| 3 | data | `tools/token_lint.py`: every `--ts-*` defined once, only allowed prefixes, list of unused and of old (pre-level) names in use with their files | file: TestEvidence/rounds/U-TOOLS-FASTCHECK/token_lint.txt | 0 duplicates; old names listed (count) | open |
| 4 | data | `tools/theme_values.py`: Theme asset/USS values = valores.md, 4 looks | file: TestEvidence/rounds/U-TOOLS-FASTCHECK/theme_values.txt | 0 differences (incl. the 2 new rows) | open |
| 5 | code | round_check runs 2–4 (and 1 with `--compile`) for every round; `__AI_worker.md` + builder: compile with tools/compile.py before Unity | run: python tools/round_check.py U-TOOLS-FASTCHECK | green | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
