# Plan tracker: Lab round -- system notices, 2 pointers, On tap in the world (branch unity/m2-services, Lab paths only)

Brief: `__AI_worker.md` "And now: Lab round -- Services · Find · Wall". GATE: build 0 checks red (30 s). Searches: `--find` "system notice",
"status banner", "free spot", "label placement", "world space panel", "media chooser" + grep `sysdock|ts-system|tapSpot|tap-plane`: none in the Lab.

## 1 - System notices, one look (components/messages.js form "system")
- [x] `message` form system: solid, small radius, tinted edge + status icon; tones info / warn / ok; compact (a mark) as a button
- [x] component option System look: Edge strip (recommended) · Icon tile; both in one print
- [x] tokens `--ts-system-*` (theme, proposed + awaiting), Premium/Playful x light/dark
- [x] one dock per screen edge (`sysNotice(owner, where, html)`): under the search / above the bar; stacked, never two hosts' own places
- [x] hosts: offline banner + mark, slow, Back online (network.js), Flat wall chip + wall-out-of-view hint (main.js), pack offer (packs.js)

## 2 - Pointers at most 2
- [x] `D.app.pointing.max` 2; target first inside the cap; other edge pointers (the tour's docked bead) count (`pointers.others`)

## 3 + 6 - On tap: 4 buttons, one row (item 6: Story · Guide · Save · Media; Line knob per Style; plaque / bubble; entrance via the gate)
- [x] Story, Guide, Save + one media slot (one medium: its button; several: Media -> a small chooser)
- [x] TAP_ROW_MAX 4, no break / wrap code; labels Save / Saved; Editor 1.3 Button order = 4 slots, media switches kept

## 4 - On tap in the world
- [x] spot solver: the side with the most free wall within Line at most (cm on the real wall), clear of the place's box, 3D model boxes,
      other markers, the search and the bar; sticky side; none -> the docked card
- [x] Placement: On the wall (the plane's transform) · Facing the phone; the tie line (the balloon string's look); scale clamped 1-1.25
- [x] Editor 1.3 rows Placement, Line, Line at most; prints front, 30 deg, near an edge, a place with a model; Unity path named

## 5 - test10x / test10y read EditorIndex.json
- [x] parity from the json's tabs/nodes (lab.node), first lines from tabs[].line

## Tests (Feature)
- [x] new tests/test15j.js; changed: test12b [ontap], test12a [ontap], test15i if needed, test10x, test10y; runtest8 -tabs app
- [x] docs: PROTOTYPE_STRUCTURE rows, module headers; EditorIndex.json changes proposed in the report
