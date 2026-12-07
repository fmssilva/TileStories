---
name: domain-review
description: TileStories domain close-out ("limpar domínio") - only on the developer's order ("vamos ao próximo") - optional AUDIT/FIX for domains with Unity code, then merge into the plan doc, archive the working docs in the domain folder, write _todo.md, delete the domain's info from old sources. Architect triggers; worker (Opus) runs.
---

# Domain close-out (worker runs; Architect triggers)
- Only on the developer's order, never per round. Lifecycle + folder layout: `.clinerules/00` §6.
- Input: domain, plan doc (or its sources), decisions file, page(s), FOCUS/SKIP.

```markdown
## `And now: Domain close-out -- <DOMAIN>, mode <AUDIT | FIX | CLOSE>`
Run skill domain-review. SOURCES: <paths>. FOCUS/SKIP: <...>. FIX LIST: <chunk>.
```

## 1. AUDIT (optional; domains with Unity code)
- No features; docs = claims, code = truth. Report in the worker report, no audit file.
- Coverage matrix: feature × variant × option vs Editor row | (i) | default | undo-redo-save | live sync | demo | real-scene test | capture → ok/gap/n.a.
- Missing features (vs decisions, Lab) → now/later/no; code features without rows.
- Ontology (`00` §2.1), Editor quality (`editor-rows`), code health (`code-health-review`), test health (counts, times, slowest, untested options).
- Every TODO triaged now/later/drop. Fix list MUST/SHOULD/LATER in round-sized chunks.
- **FIX:** only the named chunk, with tests + captures.

## 2. CLOSE (docs only)
1. **Plan doc** `proj_guides/domains/<domain>/_<domain>.md`, v1, concise: features, design, decided options + defaults, Editor rows, data layers, code paths, key learnings + risks. One mention per idea.
2. **Archive** into the same folder, names without `_`: the decisions file, the decision page(s), their images. Fix every path that pointed to them (Lab README, `_index.md`, Refresh, plans).
3. **`_todo.md`:** the domain's pending tasks (LATER items, small visual fixes), one line each.
4. **Delete the domain's info from old sources:** `_3.x` guides, `detail_card/`, `_6.15/plans/<block>`, other study docs; `DOMAINS.md` Guide column → the plan doc. Nothing duplicated; a source covering several domains keeps only the others' parts.
   - Old numbered folders (`_6.12_Plan_Audit`, `_6.x` audits/briefs, old `design_review/` pages …): what belongs to this domain moves into its folder (or into the general plan `_6.0` if global); keep as archive only decision docs with images; delete the rest. A folder left empty is deleted.
5. **Refresh:** the domain becomes one line in §10.1 pointing to its plan doc; its items leave §10.3-§10.6.
- **Result:** files changed one line each; what was deleted; what the domain does + how to test each option (plain words).
