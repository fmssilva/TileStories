# 50 · Terminal and tools
Shared.

## 1. Safety
- **Never switch off a tool's safety check** (e.g. `execute_code` `safety_checks: false`). Authorising an act ≠ authorising disabling a guard. Use the safe API (`AssetDatabase.MoveAssetToTrash` via `manage_asset`); none → [W] report the call, [A] ask.
- Failing call → analyse, never repeat identically; pivot.

## 2. Editing
- Never rewrite from memory: read → copy anchors verbatim → edit → re-read the region.
- Keep encoding + line endings (`newline=''`, detect `\r\n`).
- **Scripts via the Write tool** into the scratchpad, run `python "<path>"`. Never heredocs with apostrophes/backticks; never `python -c` with nested quotes.
- Windows paths in Python: raw strings or `/`.
- Prefabs: MCP `manage_prefabs get_hierarchy`.

## 3. Terminal
- PowerShell 5.1: `;` (no `&&`). Bash: `&&` fine.
- Long output → a scratchpad file, then read.
- Scratch files: scratchpad only, never the repo; delete after.
- Project copies (git archive, worktree, Lab build: a short path, Windows' 260-char limit) only in `C:/Users/franc/AppData/Local/Temp/ts_<round>`, never the root of `C:`; deleted at the end (stop their processes; a worktree also `git worktree prune`), said in the report.
- Long loop: ONE `run_in_background` script with a summary; never under Monitor. Stop strays first.
- Developer uses the VS Code extension, never the CLI: setup = file edits (`CLAUDE.md`, `.claude/settings*.json`, `.claude/skills/`); takes effect in a new conversation.
