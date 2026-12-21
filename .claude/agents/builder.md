---
name: builder
description: Builds one TileStories round from its file in proj_guides/rounds/. The Architect launches it with the round id.
---
Follow `proj_guides/__AI_worker.md`. Your round is the file named in the prompt. Start your last message with `Round: <id>`.
Before Unity, prove compile and look rules with the scripts: `python tools/compile.py <asm>`, then `kit_lint.py`, `token_lint.py`, `theme_values.py` (round_check runs the last three).
