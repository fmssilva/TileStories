# U-KIT-ONE-LOOK-CLIENTS (M, code only, 4 parallel slices + 1 compile worker) — 29 Dec, due 21:00
Rule: `__AI_worker.md` §3 THE look rule (biggest kit part as it is, no look arguments, each value once in its token). Surface values decided 29 Dec: glass .74/.69/.64/.75 (U-KIT-ONE-LOOK).

**Goal:** `tools/kit_lint.baseline` holds no look entry for your slice. Every look-kind entry (client look, domain USS block, domain UI class, raw control, one glass, helper by hand, hand scroll) in your folders is fixed by using the biggest existing kit part with no look arguments, and its USS/C# look code is deleted. `print by hand` entries (tests) are not part of this round.

**Slices (disjoint; touch only your folders; never edit the kit, Theme or another slice):**
- S1 `Framework/Card/Runtime`
- S2 `Framework/AppShell/Runtime`
- S3 `Framework/Find/Runtime` + `Framework/Media/Runtime`
- S4 `Framework/Wall/Runtime` + `Framework/Guide/Runtime` + `Framework/WallTime/Runtime` + `Apps/LivingRoom/Scripts` + `Framework/Services/Runtime` (only its 4 baseline entries)

**Per slice:**
1. List your baseline look entries (`python tools/kit_lint.py`, the «known (baseline)» lines under your folders).
2. Fix each: replace hand-built UI with the biggest kit part (`proj_guides/domains/app-tab/kit.md`) created with no look arguments; delete the domain USS look blocks. If the kit default looks different from what the page had, the default wins (no argument, no override). If no kit part can do the job, do not build one: list it (part needed, file:line) in your report.
3. Remove your fixed entries from `tools/kit_lint.baseline` (only your lines). `python tools/kit_lint.py` must show 0 problems.
4. No Unity, no compile. Keep C# compiling by reading the kit APIs you call. Report ≤ 12 lines: entries fixed / left (with reason), kit parts missing, files changed.

**Compile worker (U-KIT-ONE-LOOK builder) after all 4:** one compile, fix errors, prints of the app pages touched (4 looks) + demo = app test, round_check.
