---
name: domain-planning
description: Plan a new TileStories domain or prototype - explore, prototype each feature group in the Lab, validate until every feature is decided (data, Editor rows, flow, look, Unity path), then guide + decision sheet. Also the 3 WHERE x 3 HOW options analysis for an undecided new owner, service or pattern (worker uses that part).
---

# Domain planning (Architect; "Options" also worker)
- **Trigger:** a new domain, a re-plan, or a needed prototype. Input: domain, `_0_work_plan.md`, `_6.0`, existing guides/studies/Labs/sheets. Missing domain or plan → ask.

## 1. Explore (discuss, don't build)
- Ground: `.clinerules/`, `ctx.py --level L0` / `--level L1 <Domain>` + `--find`, the domain's and neighbours' guides. Flag visual parts (Phase A/B) and Editor-time tools (parity).
- **Inventory first** (every domain plan or study): what is already decided and built (old plan docs, decision docs, Unity code and Editor, Lab, git log), each item tagged DECIDED / BUILT / CONFLICT / OPEN; only OPEN items become decisions. It lives in the domain's `_<domain>.md`. Then an independent auditor checks the plan (`__AI_Architect.md` §6).
- Research: other products, literature, build vs library + trade-offs, fit for any heritage wall. Real citations (thesis); research subagents give a URL per claim.
- Propose unasked valuable ideas. Each candidate through `00` §2.1; authoring = Unity's own way.

## 2. Prototype (per feature group, in the Lab)
- List features + options; group by what's configured together. Per group: Editor node + rows, authoring Unity tool, fixed rules + reasons.
- Spec the group, then a mockup study on the domain's living page (`design-study`); a Lab round (`lab-round`) only to the fidelity table (`lab-round` §1). Lifecycle: `00` §6.
- **80 %, foundations first:** main path, design + wow in every look, Unity path named. Shared foundations before features.
- **Design, not polish:** no repair-only rounds (fold fixes into the next); no size/performance work (Unity's); media = drafts.

## 3. Validate (until decided)
- **Done = decided,** each approved: data shape (one home per field) · Editor rows (where, clicks) · main flow via real controls, with touched domains · look (one approved print per look) · Unity path. Polish, rare cases, final content → Unity backlog (`_4.11` §8).
- Unmeasurable in the Lab (real-wall tracking, phone performance, tile contrast, sensors, asset size) → a Unity spike.
- Prints for every visual decision; questions feature-first + recommendation.
- **Merge, never either/or:** audit every Unity row and phone element vs the Lab: same / add / merge / drop (+ reason). Propose global-style improvements; never change an approved value silently.
- **Global-skeleton check (every study and the close):** (a) an element, component or behaviour used by 2+ clients (read-along, show frame, Avatar button…) → one App tab/kit component + a client contract; clients only hand over data; one test suite at the owner. (b) a page or block built anew that could share one skeleton within or across domains (media pages, image + controls block, compose, «Lay it on the wall», world container) → one skeleton, commands in the same places. List both in the plan.
- **Feed back the same round:** each answer → its section of the domain doc (no doc yet: a new ID line in the decisions file; `00` §6).
- **Consolidate** (all groups done): one data shape; data folders; code layout (App/Framework, Runtime/Editor, rules/views/owners); shared vs isolated mechanisms (one serving many wins); refactors first (no shims); block order. Groups waiting on another domain → TODOs.
- **Until the domain doc exists:** decisions file `_4.2_TileStories_Lab/design_review/decisions/<domain>.md` (one line per decision, ID + [ ], `_index.md` rules), signed off on the decision page: data, Editor, flow, look, Unity path, open questions.

## 4. Plan doc and hand-over
- Plan doc (lifecycle `00` §6): the v1 of features + design; Editor rows (node ids); data ontology (field, label, default, (i)); code paths; Phase A/B order; references. Link specs/Labs, never copy. Round-sized Unity steps → round sections inside the doc (`00` §6).
- Patch `_0_work_plan.md`, `_6.0`, `EditorIndex.json`, other guides; say what changed. Add the `DOMAINS.md` row.
- **Verify twice, fix in file:** (1) vs the discussion: every feature = a field or a named step, nothing vague; (2) vs itself: refs resolve, each behaviour has a mechanism traced through one example. Re-read after fixes.
- Then the doc final (`design-study` §2) for his validation. No kit: pure rules go to Unity with EditMode tests.

## Options (3 WHERE × 3 HOW)
- For a new owner/service/pattern the brief, kit or an existing domain hasn't decided (else state the pattern).
1. **Where:** folder, assembly level, scope; 3 structural options + trade-offs (lowest owner, arrows down, one pattern); choose + why.
2. **How:** 3 implementation choices (event vs call, data vs code, registry vs host); simplest robust one.
3. Both in the plan; no clear winner → also a question (recommendation taken).

**Result:** guide, Lab links, decisions file, patched files, citations, questions + recommendations, first brief. Never hand over a guide that failed a pass.
- **Doc and page shape:** sections = rounds, decisions under their prints, blue decided / red open / green recommendation (`design-study` §2). Independent auditor before the developer: §1.
- **Big (L) domain:** run it as the swarm in `__AI_Architect.md` §6b (plan lanes → domain lead → critic + auditor → parallel slices → one Unity close → parallel print reviewers → final tests).
