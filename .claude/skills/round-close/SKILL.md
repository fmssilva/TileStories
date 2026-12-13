---
name: round-close
description: TileStories worker's final report template - changes, counts, gates with times, decisions, questions with recommendations, exact paths, commit message, learning summaries, system notes every 4-5 rounds. Must-read every worker round.
---

# Round close (worker)
- After `60` §1-§2. The report is your last message (text-only ends the run); the Architect sees nothing else.
- English, terse bullets, in this order:

1. **GATE:** each item + result.
2. **What changed:** per step, the behaviour now + main files. A failure you caused = the headline: visitor impact, then the fix.
3. **Counts:** files added/changed/deleted; tests added; Editor rows by node; `--find` queries + hits.
4. **Gates with times:** each run: tier, counts, wall time, Unity place ("background" only if both `[TestRun]` lines say behind). Name what ran: EditMode full/half; PlayMode fixtures one by one + why. Rounds since CORE/FULL. A failure an earlier selection should have caught → say so.
5. **Looked at:** the visual-walk table (`visual-check` §1); Unity skin: the mockup | Unity sheet per screen + diff list; capture paths, each judged vs its checklist; pending visual items.
5b. **Decisions checklist:** every ID of the named decisions files ticked (`__AI_worker.md` §2), each applied ID with the print or test that shows it.
6. **Decisions taken:** once each + reason.
7. **Questions:** feature in one sentence → decision → options + consequences → recommendation (taken). Include proposed index changes + rule conflicts.
8. **ctx alerts:** every `> CTX ALERT` line `ctx.py` printed, verbatim (none → "none").
9. **Not verified:** what and why. Never blur "re-ran" with "a guide said".
10. **Subagents:** task, model, effort, held up?
11. **Skills followed.**
12. **Paths:** exact changed/added/deleted list, one per line (for the pathspec commit).
13. **Commit message:** one line, imperative, ~50-72 chars, no step codes, no trailer.
14. **Learning summaries:** packet §7 notes, in order.
15. **Hand-off** (budget stop only): done, not done, next step, tree state.
16. **System notes** (only when the round asks, every 4-5 rounds):
    - wasted calls/tokens (retries, polls, re-reads, waits) + cause;
    - repeated errors + what would prevent them;
    - rules unclear, contradictory or not followed + why;
    - exact text you'd change in a packet, rule or skill.
