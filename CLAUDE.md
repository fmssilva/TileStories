# TileStories
Unity 6.3 AR framework for stories on tile walls + its HTML Lab prototype.

**Read first, by role:**
- Architect: `proj_guides/__Architect_Refresh.md` + `__AI_Architect.md` + `BOARD.md` (the one tracking doc).
- Worker: `proj_guides/__AI_worker.md` + `proj_guides/rounds/<id>.md`.
- Anyone else: answer the developer.

**Never lose** (after a compaction too)
1. After a compaction: re-read your role's files above.
2. Only the Architect talks to the developer. Worker: questions in its report, recommendation taken, keeps going, except a look: the kit default stays until the developer decides with prints.
3. Done = `tools/round_check.py` green + the prints looked at; status words and test counts aren't proof.
4. Unity: one owner, one job; no compile during a run. 32 GB RAM: Lab/study captures and builds may run beside a Unity job (≤ 2 browsers); FULL and device builds run alone; ≥ 4 GB available.
5. Git: `git commit -m "..." -- <paths>`, never `add -A`; never push unless asked; Unity open → never checkout (`git update-ref`).
6. Never print, paste, log or commit a key. Never switch off a tool's safety check.
7. Look reference = the decided mockup prints, never the Lab. They are the design language (material, hierarchy, colour, light); sizes go through tokens; page structure and function stay. Can't match the language → stop, ask.
8. A look defect is fixed at its App-tab owner (token, kit component, kind), never in the domain page that showed it; a missing element is added to the kit first. A look lives only in the kit's global default (token, theme, kit parameter, App tab Editor row). Demo and client pages pass no look arguments. Option sheets on demo pages only choose that default (`__AI_worker.md` §3).
9. The round's pack carries the decisions in force + the mockup prints; only the domain lead reads the history. Size S builds at once, M/L wait for the plan go (`__AI_worker.md` §2).
