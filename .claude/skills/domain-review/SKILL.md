---
name: domain-review
description: TileStories domain audit before its close-out (after the developer says the domain is done) or as a health check - AUDIT report (coverage matrix, missing features, ontology, Editor, tests, docs), FIX rounds, CLOSE pass. Architect triggers; worker (Opus) runs.
---

# Domain review (worker runs; Architect triggers)
- Input: plan doc + decisions file (+ test files), FOCUS/SKIP, FIX chunk. Plan doc missing → report.

```markdown
## `And now: Domain Review -- <DOMAIN>, mode <AUDIT | FIX | CLOSE>`
Run skill domain-review. PLAN DOC: <path>. FOCUS/SKIP: <...>. FIX LIST: <chunk>.
```

- Must-reads per round kind + `editor-rows` + the guide in full. Docs = claims.
- **AUDIT:** no features; opens with FULL (counts, times = data). **FIX:** only the named chunk, with tests + captures.

## AUDIT report `_<domain>.1_Audit.md`
1. Developer flow: Editor + Play Mode steps; new-item defaults; awkward spots.
2. **Coverage matrix:** feature × variant × option vs Editor row | (i) | default | undo-redo-save | live sync | demo | real-scene test | capture; ok/gap/n.a., from code.
3. Missing features (vs sheet, Lab, products): value, cost, now/later/no; code features without controls.
4. Ontology: `00` §2.1 per setting; grouping, names.
5. Editor quality vs `_5.1` §0 + `editor-rows`, at default width + 620 pt.
6. Demo + testability: every option visible; demo controls tested.
7. Code health (`code-health-review` criteria).
8. Test health: counts, times, 10 slowest, flaky, mock-only, untested options, share of CORE/FULL caps.
9. Product pass: as a visitor (390 px, EN + PT), design questions.
10. Docs vs code: guide, `ctx.py --check`, `_5.1`; every TODO triaged now/later/drop.
11. Fix list: MUST/SHOULD/LATER in round-sized chunks with tests + captures.
- + each FOCUS item.

## Close
1. CLOSE pass (Sonnet): fix list closed, TODOs triaged.
2. Architect: close-out (`00` §6): plan doc v1 (decisions + learnings + risks), then the decisions file, the AUDIT report and other working docs deleted.
- **Result:** AUDIT report (headline: matrix gaps, top 5, missing-feature calls; plain summary: what the domain does, how to test each option). FIX: chunk built, tested, captured, docs updated.
