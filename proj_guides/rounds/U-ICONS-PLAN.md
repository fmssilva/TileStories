# U-ICONS-PLAN · app-tab (kit) · one plan for icons + buttons, haptic cue, top bar with filters
Size: M
Stage: plan
Base: HEAD
Paths: TestEvidence/rounds/U-ICONS-PLAN/*; proj_guides/domains/app-tab/_app-tab.md (only the rows this plan replaces, after the go)
Model: Opus + medium

Goal: one ordered build plan for the kit domain «icons + buttons» (and two kit items the developer joined to it), so the kit holds ready-made elements (design, surface, motion, sound, haptic inside) in a clean hierarchy, the Editor shows them clearly, and every client page swaps its old buttons/icons for the kit's.
Replaces: U-ICONS-1, U-ICONS-2, U-KIT-TOPBAR and the `UiCueService.Haptic` note as separate rows → one plan with rounds (the rows stay until the go).
Out: no Unity, no code changes; read-only study of the code and docs.
Look: `domains/app-tab/_app-tab.md` rows U-ICONS-1 (incl. «Decidido 23 Dez»), U-ICONS-2, U-KIT-TOPBAR, U-CL-* (Services note), §1 rules; studies `TestEvidence/rounds/U-ICONS-STUDY2/study.md`, `TestEvidence/rounds/U-ICONS-PLAYFUL/study.md`; mockups `_4.2_TileStories_Lab/design_review/icons_pick.html` (+ icons_pick/); `domains/media/_media.md` §3 (top bar + filters); `domains/app-tab/kit.md`, `valores.md`.

## Pack
- Decisions in force: function → icon list (his refs first, picks = recommended where he didn't comment; Língua = langAx); state pairs (play/pause, sun/moon) on one button; AR status icons; animated icons loop smoothly; a wall never changes a function's icon (picks from the list); icons may be static or animated (developer's choice); Playful normal weight, bold only when chosen; Playful duotone for all icons (family colour, offset 0.9, new violet `app` family, arrows/✕ line only); Playful CTA = gold brush; the 6 kit gaps of STUDY2; vibration without sound (`UiCueService.Haptic`, from U-WC2-8a); top bar optionally holds the filter bar inside (height and gradient adjust, soft glowing line between, no extra gap).
- Rule (developer): clients use the largest kit element possible; a look defect is fixed at its kit owner; skeletons first, clients make one call.

## What the plan must contain
1. Inventory of today: icon registry and drawings, button family and states, where each is used, guards that exist (kit_lint, token_lint, icon guards).
2. The kit hierarchy: token → icon → button (all states, surface, motion gate, common tap with sound/haptic) → rows/bars (command rows, nav bar, top bar with filters, chips) → skeletons. Which level owns what; what moves where.
3. The 6 dimensions per round: design (tokens/options, option sheets on the App tab demo pages), code owners, Editor (App tab: where «Icons» and «Buttons» live, the icon picked from a list, simple for the developer), data (wall JSON icon names → function ids, migration), settings (none expected; say), navigation.
4. Demo pages on the App tab to add or revise.
5. Client migration: inventory per domain of old buttons/icons/local look code (file:line counts), rounds in order, and the guard that goes red when a page builds its own button or picks an icon outside the list (baseline that only shrinks).
6. Rounds list with size (S/M/L), order, dependencies; which existing rows each replaces.

Output: `TestEvidence/rounds/U-ICONS-PLAN/plan.md`. Final report: short, rounds list, open questions with recommendations.
