# 60 · Finishing
Shared (worker before its report, Architect before a commit).

## 1. Done
- `python tools/round_check.py <id>` = 0 open rows. Proof (`00` §4): compile, named tests at zero failures (`40` §4), captures judged (`40` §5), assets refreshed.
- `python tools/ctx.py --check`: new files described (warns until the migration, then fails).
- `python tools/comments_check.py <round base>`: 0 stray comment lines in the files the round touched (`20` §3); the report names each smell fixed or left.
- No strays: scratch files, `InitTestScene*`, unexplained untracked files.

## 2. Guides in place
- Decisions taken → the domain's decisions file, same round; the plan doc waits for close-out (`00` §6). Fix stories → commit message.
- **Grep sibling guides** for every changed name; correct their factual claims now.
- Editor row added/moved → proposed for `EditorIndex.json` (Architect owns it).

## 3. Report
- [W] Skill `round-close`; it's the last message (text-only reply ends the run).
- [A] Architect packet §7.
