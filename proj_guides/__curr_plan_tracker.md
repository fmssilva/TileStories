# Plan tracker: Lab round 80 → 100 % · The map and the card's today (calls 178, 216, 217; `_4.11` §8.3, §8.4)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 → 100 % · The map and the card's today". Scratch: `...scratchpad\m100\`
(print `m100\cap\map100.png`; outputs `m100\out\`). One heavy run at a time (the `HEAVY_RUNNING` lock; stop a batch by killing its
process tree). No git writes. 8642 stays up (stop 8644 by its port's process). Do not touch `__cond.md`, `IPCE/`, `___todo.md`,
`__night_diary.md`. Media $0 (public domain only, 1-2 drafts, the record names source and licence; Wikidata keyless). No size or
performance work, no Unity code. Order: 0, 1, 2, 3, 4, 5, then the core tier alone, then the reruns. If long: finish 0-2 and the core
tier, hand off the rest here.

## Handoff carried from the previous round (80 → 100 % · Time, part 3)
- Weak in its print (item 216) -> this round's 0: G1's marks over the highlight's label; M1's three sink frames identical.
- (Unity / historian / account) as listed in `_4.11` §8.2.

## Steps
- [x] plan: read the rules, the maps, the code; build at 0 (m100/build0.txt)
- [x] 0a G1's marks never share a spot with the highlight's label: their own row above the labels (`.ts-slider--lands`), the eras step up (test15b [g1] rects; mutation landrow red)
- [x] 0b M1's sink visible over its time: `modelSinkAt` an ease-in-out (0.84 / 0.5 / 0.16 at a quarter / half / three quarters); print frames f 0.74 / 0.25 / 0.01 (test15b [m1]; mutation sinkcurve red)
- [x] 1a one source: the Today Map's name and spot are the place's today (`tmapTodayName`, KWORDS.today_map keeps area and stood only); both read "The Praça Dom Luís I"
- [x] 1b Library › 5.2 › Carousel › Order (As listed · By date, `gorder`), the year band (`galleryYearsHtml`), the viewer in the same order; one `storyPic(b)` (the block's own pic: the square's story shows the square)
- [x] 2a You are here on the Wall Locator (`wloc.marks` pipe: the museum at its end) and in the welcome (`gwWelcomeOn`); Expert's line `gw_here_expert` (`gwHereLine`)
- [x] 2b held in view (`gwHeldTrack`, with Today's city on, 1.5 s), the ring (`geoRing` pure, `gwRingPaint`, 3.1 › Georeference › All of Lisbon around you), the arrow's swing (RM none)
- [x] 2c Expert's times (`geoTransitMin`, `gw_times`) and opening line (Practical Info's `open` row, `gwOpenLine`); the phone's map app (geo:, Settings and Ask); Fun's one Let's go! for the grown-up
- [x] 2d the step's On the wall: Today (`gwStepToday`), Ask's `show_today` (tool + offline), the route's end offer (`gwEndPaint`, once a visit); test8t's stale count updated
- [ ] 3a Today's city: Expert's street names, a scale bar, the search's filters on the pins, Calm's no fly-to
- [ ] 3b the route's line, the treasure map's lines, a dark treasure form; Fun's chalk lines (Playful style option)
- [ ] 3c the rise: Fun's pop and soft tick, Expert's heights on tap, the sources line
- [ ] 3d the old plans: 1756-58 plan's old streets (faint, Reconstruction), the whole Baixa; M8 Tinoco's 1650 plan draped
- [ ] 3e M16: more Where today questions, Expert's drag, the distance off in metres, Warmer by distance, the bank's Add a spot
- [ ] 4a the Editor's georeference: Pick on the map (a real map picker)
- [ ] 4b control points' keyboard nudge and snapping
- [ ] 4c half-automatic registration: Wikidata proposals by name, the point proposer
- [ ] 4d the fit's along-river stage per section, the 22 m panel's piecewise scale, section blending tested on one section
- [x] 4e App › 1.2 › Components › Map stays proposed: the Lab draws static pictures with pins; the component waits for Unity's map engine (Cesium 2D or the static textures), so it is built once (`_4.11` §8.3)
- [~] 5 anything red 0-2 touch: fixed (test8t, tm_rings, geo_go, test10f's crash); this domain's bin (c) (test8p, test11a, test12h, test13o) handed off
- [x] core tier alone (m100/core_run.sh, 05:12-06:14 on this tree, port 8642, no worktree: no git writes; out m100/core/): self-test ok=4709 behaviour=5366 bad=997 (19 min; this round's one: 3.1's ring row, now behaviour); run_tests --core 39 files, 812 checks passing, 31 failing in 12 files, 1 crashed (42 min). Sorted: (a) test10f crashed: publish refused on a `:has()` this builder added to geo-way.css mid-run (fixed: a class); test9da 1 and test10n [script]: this round's new voice lines await the render (the Architect); (b) none; (c) the rest, all already in `_4.11` §8.12 (test10h, 10m, 10n, 10p, 10q, 11l, 8n, 8o, 9n, 9t, 9u)
- [x] reruns, each alone (m100/reruns.sh → m100/rr/summary.txt): test14r 7/0, 14t 16/0, 15c 12/0, 15b 20/0, 15a 16/0, 14x 5/0, 10x 40/0, 10y 37/0, 8t 36/0; test14i 13/0 and 14s 9/0 after the stale tm_rings and geo_go expectations; test10f [list] (c, §8.12), test9n NO DEMO (c, the routes' icon row, §8.12), test9da 1 and test9x 2: the 8 new or registered lines wait for the render
- [x] print m100/cap/map100.png (steps 0-2; 3-4 not built)
- [x] docs: PROTOTYPE_STRUCTURE, tests/README, EDITOR_INDEX 2.34.0, `_4.11` ticks, merge plan 218

## Notes
- prints: m100/cap/s0_g1_expert.png, s0_sink0-2.png (the print's sink set to 6 s for the slow shots), s1_tmap.png, s1_city.png, s1_gallery.png, s1_square_story.png; before: t100c/cap/p7_lands.png, p5_sink0-2.png
- test15c (new): 13 PASS alone (m100/out/t15c.txt, 63 s); MUTATE=1: 11 red (m100/out/t15c_mut.txt)
- test15b: 24 PASS alone (m100/out/t15b.txt), mutations sinkcurve and landrow red

## To 100 %
- HANDED OFF (the next sub-step is 3a): 3 (Today's city's polish, the rise, the old plans, M16) and 4 (the Editor's georeference) and 5 (bin c: test8p, test11a, test12h, test13o) hand off here.
