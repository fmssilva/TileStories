# P · Pilot priorities: wow + research value (read-only analysis, 2 Dec 2026)
> **Superseded in part (plan pass 3).** This review assumed the app is built from zero; it is not: the Lab is the base and each domain migrates whole.
> **Do not use:** §3 (must / should / thin slices), §4 (the schedule), §7 (the questions): all settled or replaced by `_6.0` §4.3.
> **Wrong now:** paper surveys, Ask off, adults only, Portuguese first, the centred phone layout, adb export, the device voice, routes absent.
> **Settled instead:** surveys in the app, Ask on with Claude, children-ready, PT + EN, four formats, wireless export, Azure voices live, circuits in the tests' line.
> **Still useful:** §1 (what each thesis claim needs), §5 (the study's instruments, now all in the app), §6 (thesis vs reality mismatches, for R).
> **Read with:** `_6.0_Unity_Implementation_Plan.md` §4.3 and §9; `README.md` §2.
- Sources: `report/2-MainMatter/chapter-proposed-solution.tex` (= `ps`), `chapter-introduction.tex` (= `intro`), `chapter-workplan.tex` (= `wp`), `proj_guides/_7.1_Evaluation_protocol.md` (= `_7.1`), `_6.0_Unity_Implementation_Plan.md` (= `_6.0`). Given: pilot ≈ 18-24 Jan; features stop ≈ 15 Jan; own printed wall; one Android tablet; everything inside the build. Slice sizes in §3-§4 are this review's estimates, not measured; the plan's weeks are `_6.0:168-186`.

## 1. What the thesis claims and what each claim needs
- **No formal hypotheses.** Five RQs, reported as "exploratory evidence" (`intro:131-133`); single condition, no control group (`ps:678`, `ps:682-687`).
- **Central question** (`ps:40-45`): stable multi-POI registration + historically layered content + visitor-adaptive personalisation; engagement, usability, learning outcomes "for real visitors".

| Claim | Text (file:line) | Data it needs | Source in the pilot |
|---|---|---|---|
| RQ1 tracking configuration | `ps:52-56` "walls that differ in geometry ... and in lighting"; method "Field tracking tests" `ps:98` | time to localise, losses, relocalise time, drift; per wall type | event log (AR session states) on the prints + the earlier Chafariz tests (`wp:20-23`); SUS (`ps:765`) |
| RQ2 scale and legibility | `ps:58-61` "a hundred or more points of interest"; "Performance profiling" `ps:99` | frame time p95, memory, marker count on screen, LOD steps; SUS | frame-time read-out logged; a dense marker set; the 300-place measurement (`_6.0:140`) |
| RQ3 engagement patterns | `ps:63-66` "dwell time, point-of-interest selection, and circuit completion"; "In-app analytics" `ps:100`; `_7.1:199-201` | per session: places opened, dwell per card, tour/circuit start-step-end, features found unprompted; UEQ-S; observation notes | event log + paper UEQ-S + the note sheet (`_7.1:191`) |
| RQ4 personalisation | `ps:68-71` "measurable difference ... relative to non-adapted content"; "Analytics + exit survey" `ps:101` | profile chosen, content served per profile, exit item 2 (`_7.1:241`); **a comparison** (adapted vs not) the design does not have | event log + exit survey; condition switch (§5, question 2) |
| RQ5 immediate knowledge gain | `ps:73-75`; pre/post check `ps:721-723`, `_7.1:134-141` (same 5-6 items, reworded) | pre and post scores per session id; items tied to what the app shows (one on the state axis: `_7.1:149-150`) | paper, keyed by the session id |
| C0 framework, config-driven, three walls, template, time-to-new-wall | `intro:111-118`; `ps:742-750` (three milestones timed, 1 run) | a second wall as data; one timed run | not in the pilot (M14, `_6.0:157`) |
| C1 temporal / state-axis mechanism | `intro:119-124` | the mechanism working on the wall; knowledge item 4 | M4 slice |
| C2 adaptive profiling engine | `intro:124-127` "content depth, vocabulary, and suggested route length" | onboarding + cells by Audience × Depth | M2 (cells) + content in P |
| C3 in-situ evaluation, 20-30 street-recruited | `intro:127-131`; `ps:765-770` | N, sample description (`_7.1:111-115`) | the pilot gives a small N on a print (§6) |

- **On paper or a second device, never in the app:** SUS, UEQ-S, exit survey, knowledge check (`_7.1:286-298`); order `_7.1:210-214`. **Free use, no tasks, no minimum time** in the summative round (`_7.1:169-175`); directed tasks only in formative rounds (`_7.1:165-168`).

## 2. Feature groups × research value × wow × cost × risk
| Block (main features) | Research value | Wow | Cost left (realistic weeks) | Risk for the pilot |
|---|---|---|---|---|
| Base today: markers + LOD, card, Find, TimeState + control, one voiced tour step (M1) | RQ2, RQ3 (place taps, dwell) | med | 0 (device check 3 Dec) | low |
| M2.0 design system, entry screens (Start, Hello › Choose, consent) | RQ4 (profile choice), SUS, UEQ-S hedonic | high: four looks | 0 built; device 10 Dec | low; phone layout on a tablet lowers SUS |
| F0 + T1b foundations | none direct; speed of every later block | none | 0.75 (+ F0a2) | med: slips push everything |
| M2 Services + shell: profile cells, saves + New visitor, consent, metrics file + session id, words, router, screens | **all RQs: the study cannot run without it** (`_6.0:190`); RQ4 cells | low-med | 1.5 | med: largest block before the pilot |
| M3 AR wall: AR session states, On tap composer, Wall Life, zones, flat wall without AR | RQ1 (states logged), RQ2, RQ3; contingency `_7.1:322-324` | high: the wall alive, On tap | 1 | med: U faces and corners need the museum |
| M4 Time travel: What changed, 1755 zoom, presence, day looks, loupe | C1; RQ5 item 4; RQ3 (time used unprompted) | **highest** | 0.75 | low-med: frame time of the looks |
| M5 Voiced guide: mascot, tour, voice + captions, guidance, Ask | RQ3 ("circuit completion" = tour completion until Routes); UEQ-S; C2 vocabulary by audience | **highest** | 1.25 | high: mascot asset has no delivery, voices after the freeze, Ask needs a network + key + ethics |
| M6 Moments and stories | RQ3, RQ5 (weak) | high | 1 | does not fit |
| M7 Games | RQ3; thesis "light gamification" (`ps:412`) | med-high | 1.25 | does not fit; the tour end's questions (M5) cover a thin part |
| M9 Today's city | C1 (present-day layer) | med-high | 1 | does not fit |
| M10 Routes and Find | RQ3 circuits, RQ4 "route length" (`ps:66`, `intro:126`) | med | 1.5 | does not fit: **the thesis's "circuit" is absent at the pilot** |
| M8 Shared play · M11 Album and keepsakes | none (exit "favourite feature") | high | 1.25 · 1 | do not fit; M8's transport spike open |
| M12 Card's new blocks · M13 Feedback, study mode · M15 Release, tablet layout | weak: RQ5; senders; SUS on a tablet | low | 0.75 · 0.75 · 1.5 | not needed: the local file + paper replace M13 |
| M14 Authoring, wall kits, second wall | **C0: time-to-new-wall, the framework claim** | low for visitors, high for the jury | 1.5 | after the pilot; the thesis cannot skip it |

## 3. Recommended pilot scope
**Must** (the thesis cannot be defended without):
- Study instruments, all in M2a (§5): session id, event file, consent, New visitor, adb export, version in every event.
- Profile onboarding + content that changes by Audience × Depth on the pilot places (RQ4, C2): ≥ 6 places with both audiences written.
- AR session states with their events (RQ1) + the flat wall without AR (contingency, "camera-optional" `ps:373-376`).
- Places with full cards on the three printed zones; a dense marker layer from the print's CSV for RQ2 (name-only cards allowed).
- Time: the state axis visible on the wall, each place's status across dates (C1, knowledge item 4). M1's control is the base.
- One thing a visitor can complete: a voiced tour of 5-7 stops with start, step, skip and end events (RQ3's "circuit completion"). Paper pack: knowledge check for the Panorama zones, SUS, UEQ-S, exit survey, context questions, note sheet; tested on 2-3 friends (`_7.1:28-31`).

**Should** (the wow of the demo):
- On tap composer with its two default recipes; Wall Life with 2-3 templates on the frame guard.
- The 1755 time travel (zoom + What changed + time sounds): the single most memorable moment and the thesis's own "animated earthquake sequence" (`ps:416`).
- The mascot on the tour: the 3D prefab if delivered by 6 Jan, else the Lab's 2D mascot as a billboard (`_6.0:135`).
- The tour end's questions (the thin games slice; also a second learning signal in the log).
- Premium and Playful looks selectable at onboarding.

**Thin slices of blocks that do not fit whole:**
- **M2:** a = device state + study instruments + words importer + profile cells; b = router, main AR screen, action bar, camera ask + denied path, dev panel + scenario runner. After the pilot: packs Downloads / Wi-Fi rule, offline forms, slow network, battery saver, Sentry, text export/import, M2c Editor speed + New wall.
- **M3:** the pure moves, AR states, On tap, Wall Life, Panorama's 3 zones, readiness report, flat wall, `wall.json` 2 → 3. After: faces and corners of the U, handover, tiled copy, the strip, standing spots, under the river, quiet hours, theme override, edge pointers.
- **M4:** presence, What changed, the 1755 zoom, time sounds. After: day looks + dial, night floor, Sun, loupe, date offers.
- **M5:** one tour (stage, balloon, dock, read-along captions, recorded Ryan · Duarte lines, saved place), mascot with idle + 3-4 gestures, the tour end's questions. After: Ask and its tools, speech input, guidance / speaks up / coach mark, ✦ menu groups, cameos, seasonal looks, props, portrait peek. **Ask at the pilot:** off in study sessions (network, key, ethics, `_6.0:360`); shown apart to the supervisor on the dev build.

**Cut / after the pilot:** M6-M13, M15; M14's second wall + time-to-new-wall as the first block after (thesis measure, before the Editor polish).

## 4. Schedule to 15 Jan (5.2 working weeks: 2-4, 7-11, 14-18, 21-23 Dec; 4-8, 11-15 Jan)
| Dates | Unity lane | Thursday | Parallel, no Unity |
|---|---|---|---|
| 2-9 Dec | T1 night FULL → **F0a → F0a2 → T1b → F0b** (after L2c) | 3 Dec M1 | L2c; `_6.8` parts 3-5 (8 Dec); ethics text with the consent wording; mascot spec; knowledge-check items drafted |
| 10-18 Dec | **M2a** (instruments first) → **M2b** slice | 10 Dec M2.0 · 17 Dec: consent, New visitor, a session file pulled over adb | L2d (consent prints); `_6.9` update (12 Dec); L3 cut to the pilot's rows; pilot content list frozen (zones, places, tour stops) |
| 21-23 Dec, 4-5 Jan | **M3** slice | 7 Jan: On tap, Wall Life, AR states, contrast on the prints | `_6.6` part 2 (30 Dec); `_6.10` part 2 (2 Jan); tour script final by 5 Jan; mascot due 6 Jan |
| 6-8 Jan | **M4** slice | (7 Jan) | voices rendered for the tour script (8-10 Jan); content-ready report 8 Jan |
| 11-15 Jan | **M5** slice | 14 Jan: time travel + the voiced tour on the prints | paper pack printed; pilot of the instruments on 2-3 friends |
| 18-24 Jan | PR: no features; DeviceBuild, 20-min thermal run, one full session, export check; then the sessions | — | — |

- **Slack:** 0.2 week inside F0, 0.4 inside M2; none after 4 Jan. **Moves after the pilot:** the rest of M2 (c, packs, offline, Sentry), M3 (the U), M4 (day), M5 (Ask, guidance), then M14's second wall, then M6 onward in the plan's order. **Changes against the plan:** the tour script freezes 5 Jan, not 15 Jan (`_6.0:135`), so voices exist on 14 Jan; M5's Thursday = 14 Jan (the plan's own proposal, `_6.0:148`); spikes 1, 3, 4 at the museum leave the pilot path (`_6.0:198-201`).
- **If the pace slips one week:** M5's slice lands 18-22 Jan, inside PR, with no device Thursday before the sessions. Order of giving up: (1) the 3D mascot → 2D billboard; (2) Wall Life → one template; (3) the tour → M1's voiced step extended to 5 stops (balloon + voice + dock, no mascot); (4) the sessions move to 25-31 Jan. Never given up: M2a's instruments, AR states, the cards' two audiences, the 1755 moment. **Two weeks:** no tour at the pilot; RQ3 reports place and time-control patterns only, "circuit completion" becomes future work.

## 5. Study instruments the app must have built in
| Instrument | What | Block |
|---|---|---|
| Session id | short, readable, shown in Help and about + the dev panel, in every event; written on each paper form | M2a (`_6.0:145`) |
| Event log | one JSON-lines file per session, local; schema fixed before 17 Dec | M2a (sink) + each slice's events |
| Events, minimum | session start/end; profile (audience, depth, style, language); localise time, each AR state change (M3); marker tap, card open/close + dwell, blocks reached; search used; time changed, time travel played (M4); tour start, step, skip, end, question answers (M5); frame-time p95 + thermal state per minute; app version + build | M2a, M3, M4, M5 |
| Consent | the screen with the wording sent to ethics; declined = no file written, session not counted | M2a (screen from M2.0; print in L2d) |
| New visitor / Forget | clears every save slice, closes the file, starts a new id; one action for the researcher | M2a |
| Export | session files pulled over adb; copied off the tablet after each session day | M2a; checked in PR |
| Condition switch | dev panel: adaptation on / off (off = one fixed profile for all), logged in session start; only if question 2 says yes | M2a (half a day) |
| Researcher mark | a hidden tap that writes a `mark` event, to align the note sheet's timestamps (`_7.1:191`) | M2b (dev panel), optional |
| Study lock | dev panel behind a gesture; Ask off; no network needed; nothing sent | M2b + PR |
| Questionnaires | not in the app (`_7.1:286`); M13's study mode after the pilot | paper |

## 6. Mismatches and what to change where
| Thesis / protocol says | Now | Change |
|---|---|---|
| Guaranteed track at Chafariz Velho, passers-by, N 20-30 (`intro:127-131`, `ps:675-677`, `ps:765-768`); sites and intercept script (`_7.1:17-18`, `_7.1:46`, `_7.1:61-73`) | 1:1 prints of three Panorama zones (9.6 m), one tablet, invited participants | thesis: the January round = a pilot on a printed replica; limits named (indoor light, no glaze, not passers-by); `_7.1`: site list, recruitment, session id prefix |
| Chafariz = primary development surface (`intro:38-46`, `intro:61-66`; abstract-en:27-29) | the Panorama prints are (`_6.0:385-392`) | rewrite both paragraphs; Chafariz = the outdoor tracking evidence for RQ1 |
| Three walls run "unmodified" (`intro:114-116`); mural via the template (`ps:414`) | `Apps/` has LivingRoom + Panorama; Chafariz, Mural "candidates or deleted" (`_6.0:157`) | decide the second wall (question 6); plan: M14's wall slice right after the pilot |
| RQ3 "circuit completion", "circuit length" (`ps:63-66`); circuits in Phase 2 (`ps:412`) | Routes = M10, after the pilot | thesis: tour completion at the pilot, routes in a later round or future work; plan: the tour's events in M5's slice |
| RQ4 "relative to non-adapted content" (`ps:70-71`) vs single condition (`ps:678`) | no comparison exists | question 2: the switch, or reword RQ4 to "how does content fit vary by profile" |
| Analytics "logged to a managed backend service" (`ps:572`) | a local file over adb (`_6.0:229`); no hosting until late Feb | thesis: local-first log, senders later |
| "analytics and survey pipeline" in Core, in-app surveys (`ps:592`, `ps:549`) | paper (`_7.1:286-298`); M13 study mode later | thesis: one sentence; keep `_7.1` |
| Exit survey has "perceived historical understanding" (`ps:719-721`) | `_7.1:240-244` has "content felt relevant" instead | freeze one list of five (`_7.1:32-34`); keep both items, drop "favourite feature" or go to six |
| RQ5 "self-reported gain" (`ps:74`) | the check is objective items (`_7.1:146-152`) | thesis: "measured by a short knowledge check" |
| Stretch: GPT guide, animated earthquake (`ps:416`) | Ask = M5, time travel = M4, both core | thesis: move both into the feature set; Ask reported as built, not evaluated at the pilot |
| "four visitor profiles" (`ps:411`) | Audience (Expert / Fun) × Depth, apart from Style | thesis: describe the cell model |
| Panel "23-metre" (`intro:12`) | plan "22 m" (`_6.0:44`); crops 22.92 px/cm | one measured length in both |
| PR: "Immersal maps of the real wall; one full session on the real wall" (`_6.0:136`); R: the museum's agreement, spike 1 by 18 Dec (`_6.0:134`) | no museum | plan: "real wall" → "the printed zones"; spikes 1, 3, 4 dated after the pilot |
| Pilot "the last week of January", build 20 Jan (`_6.0:189`) | pilot ≈ 18-24 Jan | plan: one set of dates (build ≈ Mon 18 Jan if sessions start 20 Jan) |
| Ethics fallback "a usability session, no data kept" (`_6.0:358`) | then RQ3-RQ5 have no January data | request sent this week; adults-only wording is the faster path (question 3) |
| Tablet with the phone layout centred (`_6.0:378`) | SUS measures that layout | question 4; name it as a limitation |
| `report/_latex_work_plan.md:244-247`, `:255` (old RQs, AR vs no app, 50+ visitors) | superseded by `ps` | mark the file as historical |
| F0 = "Two rounds" (`_6.0:143`), weeks 0.75 (`_6.0:170`) | three rounds with F0a2 (`F0_brief.md:4`) | plan row + weeks |

## 7. Questions for the developer (each with a recommendation)
1. **Is January the thesis's evaluation, or a pilot of it?** The thesis promises 20-30 real visitors on site. *Recommend:* a pilot (8-12 invited people, all instruments, reported as exploratory) + one later round on a real wall only if the submission date leaves March free.
2. **RQ4: compare adapted against non-adapted content?** *Recommend:* yes, the cheap way: the dev-panel switch, alternated per session, reported descriptively; if N stays under 10, reword RQ4 instead.
3. **Who takes part: adults only, or families too?** Children need guardian consent + assent and slow the ethics request. *Recommend:* adults only in January; the Fun audience stays selectable.
4. **Tablet layout.** *Recommend:* keep the tablet in portrait with the centred phone layout, look at it on 10 Dec, name the limit in the thesis; no tablet layout work before the pilot.
5. **Language and voice at the pilot.** *Recommend:* Portuguese first (Duarte), English (Ryan) only for the tour's 5-7 stops if the 8-10 Jan render has room.
6. **Which second wall carries the framework claim, and when?** *Recommend:* Chafariz from the existing map as markers + cards only, built with the Editor in February as the timed time-to-new-wall run; the mural becomes future work.
