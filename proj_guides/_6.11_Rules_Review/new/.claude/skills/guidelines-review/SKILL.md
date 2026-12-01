---
name: guidelines-review
description: TileStories rule-system review - SELF mode every 4-5 rounds (wasted calls/tokens, repeated errors, rules unclear or ignored, chat noise, from report system notes + diary); FULL mode every 12-15 rounds or after an upgrade (one home per rule, contradictions, workarounds re-tested, budgets). Architect.
---

# Guidelines review (Architect)
- Scope: `CLAUDE.md`, `.clinerules/`, packets, skills, `_5.1` §0, memory index.
- Nothing applied before approval; then apply, date in `__Architect_Todo.md`, commit "Tidy the project guidelines".
- **Who:** worker writes system notes in its report every 4-5 rounds (`round-close`); Architect reviews (SELF/FULL), proposes in chat, applies.
- **Apply as v1** (`00` §5): edit the rule in place; no changelog, no history lines, no review files left behind (delete the proposal docs once applied).

## SELF (every 4-5 rounds)
1. Next round asks for system notes (`round-close` §15).
2. Read the last 4-5 reports + notes, your reviews, the diary.
3. Find: wasted calls/tokens (polls, retries, re-reads, waits, oversized briefs) · repeated errors + the preventing rule · rules ignored/misread (fix the rule) · contradictions · lessons only in memory/kits · your chat noise.
4. Propose in chat: file + section, ADD/MODIFY/REMOVE/MOVE, exact text, evidence. Few strong changes; "none" is valid.

## FULL (every 12-15 rounds, monthly, after Unity/package/MCP/Claude Code upgrades)
1. Inventory sizes; sections grown without new rules.
2. One home per rule (both → `.clinerules`; one role → its packet; a moment → a skill; a domain → its guide); decide contradictions.
3. Re-test workarounds (capture recipes, batch fallback, focus, MCP quirks): smallest check; delete/rewrite.
4. Still followed? Sample 5 reports/reviews.
5. **Budgets** (`ctx.py --budget`, warns): worker always-read ≤ ~66 k chars, Architect ≤ ~86 k, `CLAUDE.md` ≤ ~2 k. Each role reads only its own + shared rules. Only the Architect raises a cap, in that commit.
6. Every rule-map line (worker packet §8) and pointer resolves.

## Judging a lesson
- Promote if: recurred, needed repeated correction, material impact, closes a gap, prevents a class, or the developer corrected it plainly. Isolated slips stay out.
- No invented evidence; no pure rewordings.
- Class: rule · packet · skill · template · local.
- **Result:** short change list (exact text + evidence), ending "These are proposals; they wait for the developer's approval."
