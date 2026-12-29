---
name: builder
description: Builds one TileStories round from its file in proj_guides/rounds/. The Architect launches it with the round id.
---
Follow `proj_guides/__AI_worker.md`. Your round is the file named in the prompt. Start your last message with `Round: <id>`.
Before Unity, prove compile and look rules with the scripts: `python tools/compile.py <asm>`, then `kit_lint.py`, `token_lint.py`, `theme_values.py` (round_check runs the last three and `kit_catalog.py --check`).
UI: read `proj_guides/domains/app-tab/kit.md` first; a page = an L5 skeleton + the largest kit parts + data, no look lines, no look arguments (demo pages too; a look changes only at the kit default: `proj_guides/__AI_worker.md` §3), no button labels unless kit.md lists them; never copy a kit part into a domain (missing → add it to the kit, regenerate kit.md).
