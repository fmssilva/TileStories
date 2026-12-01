# Plan tracker: Lab round L1 -- the whole Editor index, the design system finished (branch unity/m2-services, Lab paths + EditorIndex.json)

Brief: `__AI_worker.md` "And now: Lab round L1". GATE: build 0 checks red. Searches: grep `itemList|ItemList|wrTapList|plannedNode|todoLine|ED_INDEX|EditorPart(`; --find n/a (Lab round: README + PROTOTYPE_STRUCTURE).

## 1 - The index from G (EditorIndex.json, version 1)
- [x] G §0-§6 applied by one script (scratchpad apply_g.py, from version 0): legend block/shown/pending/data, itemList kind, tabs' block+shown
- [x] 92 nodes: 0.9, 1.2.1-1.2.6, 1.3.1-1.3.6, 1.9 + 1.9.1-1.9.3, 3.1.7; moves recorded in `moved` (proposal G); retired in `retired`
- [x] data keys (6 wrong), the 5 "confirm" keys settled from the code; the 6 M2 parts; Without a network; the remap (no M4-M7 / M9+ / after the pilot)
- [x] the last round's rows: On tap's 3 lists + Placement, Line, Line at most; App-state notices under Toast and banner; Pointing 2 by default
- [x] Unity guard: required drawer set unchanged; no drawer part changed node; 3.1.4 wall:time kept; tpl:blocks still covered by s3
- [x] render_index.py: (item list), shown, pending, part blocks, the D/P root check; --check OK

## 2 - The Lab tree follows the index
- [x] build.py embeds the index (ED_INDEX); tree.js takes names, numbers, milestones, TODO lines from it; ED_NODES = the 83 nodes of the 8 tabs
- [x] 2.7, 3.3.6, 3.3.10 retired in the Lab (Lenses' foldout under 3.3.1 › Its facts); 3.3.7/3.3.8/4.0 show 3.3.6/3.3.7/4.8
- [x] planned node: one dimmed line, PLANNED · its milestone; console scene ed_planned
- [x] test10x parity (every node, name, number, order), test10y [todo] milestones

## 3 - itemList(path, scope, max)
- [x] kit.js itemList: Action by scope, Icon, Words, On/Off, move, remove, + Add, warning over max / unknown action, never a lock
- [x] On tap's Buttons, Media, From the search on it (tapItems honours Off); test15j green
- [x] no other M2.0 list in L1 (Onboarding questions / quick icons, Settings areas are L2 rows)

## 4 - Design system finish (partly; budget)
- [x] icons: the inline svgs sorted (subagent): 6 icons into the set, 41 marked "not an icon" with their Unity path
- [x] 1.2 split in the Lab: six nodes; Motion's own foldout (ap:motion)
- [ ] presets Rise / Pop / Fade / Exit fade replacing the local keyframes
- [ ] focus-ring token on every focusable kit part; the Guide label's dark contrast
- [ ] Looks / Tokens / Primitives / Components sub-foldouts content; Nav bar shared; Pointer and Card kit components
- [ ] approval sheet

## 5 - Prints   [ ] (hand-off)
## 6 - Reds
- [x] App self-test: 26 NO EFFECT -> 0 (capture rows: the keepsakes' signature; comfort, tour policy, Roles: behaviour with no still picture)
- [ ] test12b [ready]x2 + [records]: stale against the draft media and the wall's still keys (diagnosed, handed off)

## Tests (Feature)
- [x] test10x (+ MUTATE), test10y, test15j; runtest8 -tabs app bad=0; test12b run (3 reds, older than this round)
