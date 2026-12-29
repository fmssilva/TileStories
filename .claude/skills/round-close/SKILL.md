---
name: round-close
description: TileStories worker's final report - 8 short fields, acceptance with proofs, changed paths, decisions, questions with recommendations, what is not verified, commit message. Must-read every worker round.
---

# Round close (worker)
- First `python tools/round_check.py <id>` green and `60` §1. Every file or folder you added or moved has its line (`10` §0: header line 1, registry row); round_check is red otherwise. The report is your last message: text alone ends the run, and the Architect sees nothing else.
- English, terse, at most 40 lines. First line exactly `Round: <id>`.

1. **Result:** one line. A failure you caused comes first: visitor impact, then the fix.
2. **Acceptance:** round_check's lines as printed (one row per dimension: design, code, editor, data, settings, navigation; the `[s]` times show). Unity skin: + the mockup | Unity sheet paths.
3. **Runs:** tier, fixtures, time, server «nudge» count.
4. **Paths:** changed/added/deleted, one per line.
5. **Decisions taken:** once each + reason; conflicting or missing decision IDs; proposed Editor index changes.
6. **Questions:** feature in one sentence → decision → options + consequences → recommendation (taken; a look: the kit default stays until he decides, `__AI_worker.md` §3).
7. **Not verified:** what, why. Never blur "re-ran" with "a guide said". Any `> CTX ALERT` line.
8. **Commit message:** one imperative line, ~50-72 chars, no codes, no trailer.
- Only if true: a script worth adding to `tools/`; a rule that was wrong or unclear, with the exact new text.
- Learning notes: only when the round file asks.
