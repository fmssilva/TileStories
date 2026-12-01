---
name: test-suite-review
description: TileStories test-suite review - CORE within 15 min, FULL within 60, every guarantee kept; rank fixtures, cheapest proof per slow fixture, flakes, one owner per check. Every 12-15 rounds or when a tier passes its cap. Worker (Opus) runs.
---

# Test suite review (worker runs; Architect schedules)
- **Trigger:** maintenance, or a tier over cap (Feature 10, CORE 15, FULL 60 min). Input: `fixture_times.csv`, `40`, flakes in `__mixed_TODOs.md`. No times → produce them first.
1. **Rank fixtures by time** (top 20 ≈ most of it); compare tiers to caps.
2. **Cheapest proof, same guarantee:**
   - rule tested via a scene → EditMode rule test + one wiring test;
   - scene per test → once per fixture after a static reset;
   - real-time waits → condition/frame waits;
   - full matrices → one case per behaviour + real interactions;
   - duplicate checks/layers → one, cheapest owning layer (`40` §2).
3. **Never drop** regressions or contract guards (tokens, fields, render targets, contrast, architecture).
4. **Flakes:** cause fixed, or quarantine with an owner; never silent retries.
5. **CORE stays true:** cheapest critical path per domain + seams; < 15 min.
- **Result:** `_Test_Suite_<n>.md` (times before, findings, chunks + savings). FIX: guarantees kept (show proof), times after, `unity-test-run` §5 updated.
