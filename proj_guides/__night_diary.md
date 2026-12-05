# Night diary (the Architect, from 2026-11-29)

The developer is asleep and asked for no questions tonight. The Architect decides wherever there is a good recommended option and
keeps this diary, so nothing is lost if the context is compacted. In the morning, when the developer asks, the Architect gives one summary:
- what was done;
- the decisions taken, for the developer to confirm;
- the decisions still open.

**Standing rules tonight:**
- The rounds follow `_4.5.1` §6.1.1, the 80 % sequence:
  1. Routes;
  2. Time;
  3. Stories;
  4. The map;
  5. Play and extras;
  6. P10.13.
- **Every round:**
  1. review it;
  2. rerun its tests alone;
  3. update EDITOR_INDEX;
  4. commit;
  5. render the Ryan · Duarte voices;
  6. publish to R5wHW9543kLu6Rf5XHfpmN;
  7. record it in the plan;
  8. brief the next round.
- **A builder's questions:** the Architect takes the recommended option and records it as "decided by the Architect overnight, to confirm" (here and in the plan).
- **Paid generation:** only what is already approved. That is the 2 night drafts (~$0.27, after a library search) and the story pilot (~$0.63). Nothing else.

## State at the start
- Done tonight before the developer left:
  - B2 was reviewed (186) and answered (187);
  - B3 was reviewed (189) and answered (190).
  - The Lab is at v64, 178.4 MB.
- Round **80 % · Routes** (P10.11) was launched. Its brief is `scratchpad/brief_p1011.md`, swapped into `__AI_worker.md` at 6bd4055. It will add item 191.

## Diary

### 2026-11-29 · night
- (start) The Routes builder is running.
- The next brief is drafted: `scratchpad/brief_time.md` ("80 % · Time": `_4.8`'s P10.T2 + P10.T3).
  - It allows up to 2 night draft takes (≤ $0.27, as approved in call 178), but only after a library search.
  - The builder runs them through a new `hero/scripts/t3_night.py`, using the ledger and reading the key in-process.
  - The title's "ANSWERS" placeholder becomes the Routes answers' item once known.
- **About 02:30, the Routes round reported (item 191).**
  - S5 "A ship comes in" plays as a story route: the links are its beats; the captain's cameo has the hat on the guide; there is one dilemma (the cargo or the market).
  - The cameo voices: a man's is Ryan · Duarte lowered (pitch −10 %, rate −8 %); a woman's is Sonia · Raquel.
  - Topic routes ("Architecture along the wall"); the Butterfly switch with a stack of paused routes; Explore › Moments.
  - The Editor: 6.1 Type: Story › Its story; 6.4's Link and Choice; 7.1 › Props.
  - **Seen in the print:** the wall's marker pills ("The Domed church", "Castle Hill") show over the Explore screen. Folded into the next round's step 0.
  - **Review:** EDITOR_INDEX 2.25.0 written. The rerun covered the render, test14l, 14m, 14j, 14k, 14g, 8u, 10x and 9x.
  - **test9x had 2 reds:** 7.1's new rows (Props, The cameo voice) had no ▸ demo.
    - I added both through the row demos: the prop on the guide, ringed; Pombal's line in the cameo voice with the wig. test9x's list was updated.
    - Green again alone.
  - **Commits:**
    - 7122ea2: the code;
    - e087d84: the voices (2442 lines, 37.9 % of F0, the cameo lines rendered lowered);
    - befc406: the plan's 192-193 and the Time brief.
  - Published as Lab v65-67 (182.9 MB).
- **Round 80 % · Time launched** (it will add item 194). It may spend ≤ $0.27 on 2 night drafts after a library search.
- **The next brief is drafted:** `scratchpad/brief_stories.md` ("80 % · Stories": `_4.9`'s P10.11c + P10.11d).
  - Its media use the approved five-story pilot (≤ $0.63): the painting and free engravings first, then tile-comic panels (≤ 2 takes each) and at most one short video shot.
  - The builder runs them through a new `hero/scripts/s11_media.py`, with the ledger.

- **About 04:10, the Time round reported (item 194).**
  - The zoom into 1755: "‹ 1755 › 1 November", the hours from 09:30 to 2 Nov, Expert's clock, and "Watch the morning" (J3, Expert at Classic and Deep).
  - The day's dial: Dawn, Dusk and Night looks. Night has a floor at the painting's darkest blue, the palace night draft, the windows, the lanterns and the stars.
  - The visitor's real hour and 1 November are offers. The card keeps the wall's year (the In 1758 chip, See it on the wall, the life line). A tour step can move time. The sort flies back onto the track. The beds have a When.
  - Routes' (b) is built: any detour keeps the route on the stack. The pills no longer show over Explore.
  - **Drafts:** 2 takes for $0.091 of the $0.27 allowed. Take 1 is used.
  - **Seen in the print (To 100 %):** the card's blocks read the open point. A place that shares the painting's card shows its own facts under "Terreiro do Paço" (the Twin-tower church's "built 1590"). This is older than this round.
  - **Review:**
    - EDITOR_INDEX 2.26.0 written.
    - The rerun runs alone after the render: test14n, 14o, 14f, 14g, 14j, 14k, 14l, 14m, 8u, 10x, 9x.
    - Items 195-196 and the Stories brief's step 0 are scripted (`scratchpad/plan_call195.py`).
  - **The rerun:** 10 of 11 green alone at the first run.
    - **test10x had 1 red:** a step's "Go to a time" was drawn twice when two steps show one block. Only the first step draws the row now; the others show a passive note. Green again alone, with test14o.
  - **Commits:**
    - 51c48e5: the code and item 194;
    - 7b42293: the voices (2468 lines, 38.2 % of F0);
    - then items 195-196 and the Stories brief, swapped into `__AI_worker.md`.
  - Published as Lab v68-70 (184.5 MB).
- **Round 80 % · Stories launched** (it will add item 197). Its step 0 is the cyclic day (T3). It may spend ≤ $0.63 on the story pilot.
- **About 06:00, the Stories round reported (item 197).**
  - Step 0: the day is a circle (T3).
  - The shelf: Explore › Stories by section, "n of m heard", Heard ✓.
  - S2 "Two ravens and a ship" with its tile-comic panel and myth or fact; S3 "Seven months of opera" with its panel and Le Bas's 1757 ruins.
  - The weave on the wall tour: the hook, a teaser paid off at the next stop, the callback, Pombal once.
  - The ambient offer through the one owner; close your eyes; the visit card's "You heard 2 of the wall's 10 stories".
  - **The pilot:** 4 panel takes for $0.1645 of the $0.63 allowed. No video.
  - **Seen in the print (To 100 %):** a set story named after its section sits under a heading of the same name.
  - **Review:** EDITOR_INDEX 2.27.0 written. The rerun runs alone after the render (2594 lines): test14p, 14q, 14d, 14f, 14j-o, 8u, 10x, 9x.
  - **The rerun:** all 13 green alone at the first run (test9x's [voice] green after the render).
  - **Commits:**
    - e71fbf5: the code and item 197;
    - 5320b47: the voices (2594 lines, 40.4 % of F0, 17 packs);
    - then items 198-199 and the map brief, swapped into `__AI_worker.md`.
  - Published as Lab v71-73 (193.2 MB).
- **Round 80 % · The map launched** (it will add item 200). Its step 0 is the card's 3 stories with "More stories ›" (S2). Everything in it is $0.
- **The map brief is drafted:** `scratchpad/brief_map.md` ("80 % · The map": `_4.10`'s P10.M3 + P10.M4).
  - It covers You are here, the arrow (only once the facing is Verified), Go see it with Save it for later, the card's real Today Map, the Today's city screen, and the Baixa rising from the painter's eye.
  - **All $0:** a Blender 5.2 draft from OSM footprints, plus static maps drawn by us from the OSM data. No tiles in bulk, no keys, nothing paid.

- **The Play and extras brief is drafted:** `scratchpad/brief_play.md` (`_4.8`'s P10.T4 + P10.T5, plus P10.12, several phones in the Lab).
  - The loupe gets a print of two forms first.
  - Journeys become moments, with the acts kept identical.
  - Everything is $0.

## Decisions taken overnight (to confirm)
- **R1 · The cameo's prop over the guide's own hat** (the guide's look already wears a tricorn).
  - **Decision:** in the Lab, the prop sits over the guide's own look (the wig covers the tricorn; the captain's hat has a white plume). In Unity, the model's own hat mesh is hidden while a prop is worn (already in To 100 %).
  - **Why:** it reads fine in the print, and hiding the hat needs a separate hat mesh, which is Unity work.
- **R2 · Parallel Tracks: a route held by any detour stays on the stack.**
  - **Decision:** yes. A route paused by an open card, Ask, or any other detour is kept, not ended, when another route starts. The Butterfly asks, and Continue resumes at the cut stop. Folded into the Time round's step 0.
  - **Why:** it is consistent with "guided, never trapped", and the visitor never loses their place.
- **Builder decisions accepted as they are:**
  - the bells stop is the Domed church;
  - a story route's stops play only its beats (each stop's own tour is in To 100 %);
  - the callback ending also plays at Quick;
  - with no pick, the dilemma plays the first branch after 12 s;
  - the stack holds at most 3 routes, in memory only.

- **T1 · Fun keeps the 1755 zoom** (B2's ruler and gentle words, "The big shake!"), without the clock or "Watch the morning".
  - **Why:** B2's Fun zoom was already accepted, and it reads gently in the print. The study's "Fun: no zoom" is set aside.
- **T2 · Night's painted part is take 1** (more lit windows). Take 2 has a crescent moon and is quieter; both are in `scratchpad/time/night/` (`both.png` puts them side by side).
  - **Why:** the two are close, and take 1 has more life.
- **T3 · The day is cyclic:** on the dial, night leads on to dawn, not back through the day. Built in the Stories round's step 0.
  - **Why:** a dial reads as a clock, and sweeping back through dusk and morning to reach dawn looks wrong.
- **The Time builder's decisions, accepted:**
  - J3 lives on the highlight as its telling, not in 6.4;
  - J3 is for Expert at Classic and Deep;
  - the dial sits in the actions row;
  - the ⌕ sits inside the band's name;
  - a use out of its When counts alone in the wall's budget;
  - the life line's internal key is "fall";
  - step times are kept by content ref;
  - the night floor is a lighten (a max() in Unity).

- **S1 · The weave runs on routes of places** (the wall tour and the topic routes), never on a story route.
  - **Why:** a story route is already one story, and threading other stories through it would cut across it.
- **S2 · The card's Stories section shows 3, then "More stories ›"** (the palace's card listed 8). The 3 nearest the place come first, unheard before heard. Built in the map round's step 0.
  - **Why:** 8 rows under a card's picture is a long wall of text; 3 plus a door keeps the card short.
- **S3 · The album's set stories stay on the shelf** as one-beat stories.
  - **Why:** they make the shelf "almost one more collection" and cost nothing.
- **The Stories builder's decisions, accepted:**
  - one switch for the shelf and the card's section, placed after the places;
  - heard stories are kept across visits only with Remember across visits;
  - an ask that is held back says its answer;
  - the offer never offers a story route's story;
  - the weave's words are each story's tease, gist and callback;
  - S2's find comes after the verdict;
  - S3's guess is spoken for now;
  - panels propose no time stops;
  - the cameo plays after its stop;
  - the hook is in the first stop's opening.

## Morning of 2026-11-29 (the developer's answers)
- **Confirmed by the developer:** R1, R2, T1, T2, T3, S1, S2, S3.
  - The builders' decisions that were accepted as they are stay in place.
- **About R1, explained to the developer:** in Unity the prop does go on the guide (Pombal's wig on the guide's head). The only difference is that the guide's own tricorn mesh is hidden while the prop is worn, so the wig sits on the head and not over the hat.
- **Sunday:** the developer is out and will ask for a situation report when free. The Architect keeps going alone, as at night:
  - decide the recommended options and log them here as "to confirm";
  - after the map round, launch Play and extras;
  - then P10.13.

## Sunday 2026-11-29 · day (the developer out)
- **About 07:50, the map round reported (item 200).**
  - You are here (Fun's sticker with the guide waving); the arrow, only with Facing verified On ("3.4 km · south-west"; Fun's "a 55-minute walk, or a tram ride!"); Go see it with Save it for later; the card's real Today Map (static, drawn from OSM, credited); Today's city (Fun's treasure map); the Baixa rising from the tiles (H8, Blender); act 4's wipe and act 3's grid; Where is this today?; the card's 3 stories with More stories ›.
  - **Caveat:** the footprints query failed twice for the builder (a 502, a mirror's timeout), so H8 and the maps use street blocks. The 3D city is faint.
  - **Review:**
    - no strays, build at 0, no keys in `hero/H8`;
    - the print looks good; São Paulo at 3.4 km to the south-west checks out by hand;
    - EDITOR_INDEX 2.28.0 written;
    - the rerun runs alone after the render: test14r, 14s, 14h, 14i, 14q, 14j-m, 14o, 14p, 14b, 8u, 10x, 10y, 9x (`scratchpad/mapr/`).
  - **Seen in the print (To 100 %):** the palace's today spot reads "Praça Dom Luís I" in Today's city's list but "Praça do Comércio" on its Today Map page.
- **M1 · The footprints:** I sent the query once more (main server: 502 again) and once to the private.coffee mirror (a timeout). I stopped there. One more try later today, else To 100 %.
- **M2 · Facing = the direction a visitor looks when facing the tiles** (kept as built).
  - **Why:** the arrow is relative to the visitor's gaze as they stand at the wall, so bearing minus facing is "how far to turn from straight ahead". It stays hidden until Verified.
- **The map builder's decisions, accepted:**
  - the street-block fallback, labelled as a draft;
  - the distance without an arrow when the facing is not Verified;
  - "in focus" = a tapped place;
  - the Today Map on its own page;
  - the card's pick order;
  - act 4 defaults to "both";
  - the rise revealed cell by cell.
- The plan's items 201-202 and the Play brief's step 0 are scripted (`scratchpad/plan_call201.py`), to run after the rerun.
- **The rerun:** 14 of 16 green alone at the first run.
  - **test14i [geo_shore]:** the layer taps did not register once (every layer stayed on). Green alone on the rerun: flaky, noted for To 100 %.
  - **test10y [todo]:** a stale label. The Routes and Stories rounds gave TODO lines the rounds "80 → 100 %", "later" and "P10.11c", which the test's list of rounds did not know, and 6.4's TODO (the shelf) is already built.
    - Fixed: "later" became "80 → 100 %"; 6.4's TODO is now the panel caption's remainder; test10y knows the round "80 → 100 %" (call 178 d).
- **Commits:**
  - 95d8179: the code, item 200, H8 and the test10y fix;
  - 760a977: the voices (2638 lines, 41.1 % of F0).
- Published as Lab v74-76 (198.2 MB).
- Items 201-202 are written. The Play brief has its step 0 and is swapped into `__AI_worker.md`.
- **Round 80 % · Play and extras launched** (it will add item 203). Everything in it is $0.
- **The P10.13 brief is drafted:** `scratchpad/brief_p1013.md`.
  - The FULL tier runs alone first (~3.5 h plus the mutations, one background script, nothing else heavy alongside).
  - Its reds are sorted into seams (fixed), blockers (fixed) and the rest (To 100 %), with a new baseline.
  - While it runs, the builder writes a new study, `_4.11_Unity_Plan_Input.md`: the domain map, the PROPOSED names, the data shapes, the Lab-to-Unity map, Search as your own route, To 100 % merged by domain, and the open questions. The developer decides the global structure (call 115 a).
  - Then the matrix pass through the real controls (scenes `mx_*`), and the Editor's index checks.
  - No new features, no Unity code, $0.

- **The Play and extras round reported (item 203).**
  - The time loupe (the clear glass, What changed with three finds for a stamp, Fun's Magic glass).
  - Journeys as 6.3 moments ("The city through time" holds the acts by reference; "The palace's three lives"); A day in 1700 along the day.
  - The palace rising again before 1755; Guess the year (a Year question kind), Which came first? (Fun); Ask's `set_time`; the postcard's postmark ("Lisbon 1758"); the era filter (Expert); the Gallery by date.
  - Two phones (Lab only): a second frame over a BroadcastChannel, the late joiner.
  - **Its two open reds were older, found and fixed by me:**
    - **test13z [budget] 26 of 25:** its Node context did not load `time-plan.js`, so the night's lanterns counted in the ambient budget. Red since Time 80 %; confirmed on the HEAD copy. The test now loads it.
    - **test14c ws_film (and test14a wl_show, the same helper):** traced second by second. Since Stories 80 % the tour's end plays the weave's callback (Pombal, about 10 s) before the show's offer, and the offer's line ends past the helper's 20 s wait. The offer wait in the two tour-end helpers is now 40 s.
    - **test14a's 6.3 list** now expects this round's journeys and A day in 1700 (a stale expectation).
  - **Seen in the print (to check in P10.13's matrix):**
    - A day in 1700's four frames barely differ;
    - the two phones' frame missed the second phone;
    - Ask's panel stays open under the loupe in the dark and Playful frames.
  - EDITOR_INDEX 2.29.0 written. The rerun runs alone (`scratchpad/playr/`). The voices are rendered: 2732 lines, 211,307 characters.
- **P1 · The loupe stays Off by default at Calm** (as built).
  - **Why:** holding the phone up and dragging a glass is the effort Calm spares; the author can turn it On.
- **P2 · The time games' switches move to 6.2 Games** (Guess the year, Which came first?), in P10.13's step 0.
  - **Why:** a game's home is Games (domain-centric, lowest owner).
- **The Play builder's decisions, accepted:**
  - the clear glass is the default, the magnifier an option;
  - the journey holds the acts by reference;
  - the second phone is an iframe with a BroadcastChannel;
  - What changed's patch is the palace's whole region;
  - ct_acts accepts act 4's today's-city words (changed on purpose in the map round).
- Items 204-205 and P10.13's step 0 are scripted (`scratchpad/plan_call204.py`).

- **The Play rerun:** test14t, 14u, 14b, 13z, 14j-m, 14o, 14q, 14s, 8u, 10x, 10y, 9x green; test14c and test14a green alone after the fixes.
- **Commits:**
  - 9fc2070: the code, item 203 and my fixes;
  - f36e3b5: the voices (2732 lines, 42.3 % of F0, 18 packs).
  - Published as Lab v77-79 (202.3 MB).
- **The footprints answered on the fifth try** (the main server, about 10:50): 3366 buildings.
  - H8 take 2 rendered from them (Blender, 92 s, under the lock). It is a real, dense city where take 1 had three strips of road.
  - It is copied over `city3d_take1.png`, the file the record names; take 1 is kept beside it. The static maps are redrawn with the buildings.
  - test14s green; test14i failed once in geo_time and was green twice alone, so it is flaky (as geo_shore was).
  - Commit 89f7edd; published as Lab v80 (204.9 MB).
- Items 204-205 are written. The P10.13 brief (with step 0: P2, the weak frames, the 3D city in the print, test14i's flake) is swapped into `__AI_worker.md`.
- **Round P10.13 launched** (it will add item 206): the FULL tier alone first (hours), `_4.11_Unity_Plan_Input.md`, the matrix. Everything in it is $0.

## Open decisions (for the morning)
- (none yet)

- 18:25 status asked by the developer. P10.13: FULL tier done (184 files, 3455 checks green, 202 red in 75 files, 6 crashed; 295 min); mutations 94/154; builder still running (steps 1 sort, 3 matrix, 4 Editor, reruns left). Reply given in PT-PT.

## P10.13 reviewed (22:20-23:10)
- Builder report in: full tier 184 files, 3455 pass, 202 fail in 75 files (bins: a 8 files / 4 seams fixed, b 0, c 67), matrix 224 cells (199 works, 25 n/a), _4.11 written (11 questions).
- My review found a break the matrix missed: the wall's ✦ menu rows overlapped at Fun + text L (flex column with max-height). Fixed in guide-button.css; test9s [rows] added (red without the fix, green with). test9s 01 flaky first state: now waits. test9s, 14w, 14x green alone.
- Committed b249d84; published Lab v81 (page only). No new lines.
- Decided (to confirm), item 208: accept the 50 unmutated files for the closing full tier; accept the builder's decisions; Q3 Lab To-100 items first; Q9 fold the day's looks into Looks by kind; next round 80 → 100 % · The wall and Time.
- Open for the developer: _4.11 §9 questions 1, 2, 4-8, 10, 11 (structure A/B/C and the Unity order are the developer's).

## 80 → 100 % · The wall and Time reviewed (night of 29-30 Nov, 01:15-02:00)
- Builder did items 0-3, 6, 7 (one look system, dusk warm, cyclic dial + Fun's lever, time state on ids, rules as data, card in time, short Lost tag, the matrix overlap check, test10r/11v green); handed off 4-5 (zoom pictures, Lit like now, sounds, loupe, What changed, A day in 1700, M1).
- Incident: two heavy runs overlapped ~2 min (TaskStop leaves the child runner); no freeze. Noted in the next brief.
- My review: print weak spots for the next step 0: Expert eras cut/unnamed, highlight label over them; the wall's Reconstruction chip over the open panel.
- Rendered tm_yawn (2734 lines). test9x and test14z green alone. Committed 7533dd2 (code), decd1f3 (voices); published v82-83.
- Decided (to confirm), item 211: Home after a pause 30 min + Never; short Lost tag "–1755" for everyone; One control on screen fixed. Next round: Time part 2.

## 80 → 100 % · Time, part 2 reviewed (30 Nov, early morning)
- Builder did step 0 (eras readable at M and L in their own row; no wall label over an open control; the tour says its time moves), the zoom's Le Bas engravings, Lit like now (sunset minute, museum hours), 13 June fireworks and Christmas bells, Two stops on the tiles. Handed off: dawn birds + night watchman (no free take; Freesound needs an account: the developer's call), G1 fly-back, J3 journey, the loupe, What changed, A day in 1700, M1.
- My review: print good; media records carry source + licence (public domain / CC0), all Drafts for the developer. Rendered the tour's time lead-ins (2736 lines). test9x and test15a green alone; test9t's 6 reds are the baseline's.
- Committed 0ea901f (code + 4 media), b922fd5 (voices); published v84-86.
- Decided (to confirm), item 214: an era's short name is an optional author row; the museum's hours never gate Lit like now. Next round: Time part 3.
- For the developer: the 4 new Draft media to approve; a Freesound account if we want dawn birds and the night watchman.

## 80 → 100 % · Time, part 3 reviewed (30 Nov, morning) — Time done in the Lab
- Builder: era Short name row (Manu.), the loupe's arrow + Expert's How we know list + fade-in + glass in scenes, What changed per section + the detective stamp art, A day in 1700's bells + Fun's waking city + its 6.3 row, M1 sink and rise, G1 marks on the track, J3 as a 6.3 journey with a rebuilding line, the date-sound demos.
- My review: print good, two weak spots for the next step 0 (G1 marks over "The earthquake"; M1 sink frames identical). Rendered 16 lines (2752). test9x, test15b, test14n green alone. Committed 63392d0, d24bf3d; published v87-89.
- Decided (to confirm), item 217: the loupe's arrow without a game; Expert's How we know for every change.
- Next: 80 → 100 % · The map and the card's today, with the core tier at its end.

## The developer's messages (30 Nov, early morning)
- Freesound account + API key given: written to `.secrets/keys.env` as FREESOUND_CLIENT_ID / FREESOUND_API_KEY (git-ignored; never printed); names added to `.secrets/keys.env.example`. The developer will rotate the key later.
- Fetched CC0 previews (5) into scratch `fs/` with their sources (`fs/picked.json`): dawn chorus near the ocean (518670, jackmichaelking), dawn chorus (269244, squashy555), a hand bell (200318, WebbFilmsUK), accented steps (695945, Jess_Weddle_6121), crickets at night (522298, Defelozedd94). The night watchman is composed: steps + the bell over the night. To wire as S1's beds in the round after the map (the map builder holds src/ now).
- The developer asked whether Unity models well: answered no (ProBuilder for blockouts only); models are made outside (Blender, free, scriptable; or Meshy/Tripo, paid). Correction to what I said: the gaiola pombalina does not wait for Unity: a Blender $0 draft made by script (a timber lattice with St Andrew's crosses), in a round after the map; the same .glb serves Unity later.
- The developer returns at 10:00 for a situation report and the decisions.

## 80 → 100 % · The map and the card's today, part 1 reviewed (30 Nov, ~07:30)
- Builder: G1 marks own row, M1 sink eased, the Today Map on place.today, Gallery by date, Story block's own picture, You are here (Locator, welcome, Expert's Madre de Deus line), the badge held in view + the ring, Go see it times + geo: app + Fun's Let's go, show_today, the route's end offer. Core tier alone: no blocker; reds all known. Handed off: today's city polish, the rise, the old plans, M16, the Editor's georeference.
- My review: the card names the palace's today twice (Praça do Comércio vs the demo Praça Dom Luís I); an offer opened over Ask's answer. Rendered 8 lines (2760). test9x, test9da, test15c green; test10n's known reds only. Committed 13a910e, ac9a1b9 (+1414328 env example names); published v90-92.
- Decided (to confirm), item 220: the palace's today = Praça do Comércio everywhere (I overruled the builder's "keep the demo spot": no false fact to a visitor); an off-panel spot shown at the panel's edge. Carousel order As listed by default.
- Next: the map part 2 (with S1's beds from the Freesound sounds).

## 80 → 100 % · The map, part 2 reviewed (30 Nov, ~09:15)
- Builder: the palace's today = Praça do Comércio everywhere + the wall's edge arrow; no offer over an answer; S1's beds (dawn birds, the night watchman: Time done); Expert's street names + scale bar; Fun's dark treasure map, chalk lines; the rise (pop, heights, sources); Where today warm/colder + metres + drag. Handed off: the Editor's georeference, Tinoco's plan, M16 Add a spot, bin c.
- My review: print good; Today's city on the wall is crowded (edge words away from the arrow, clipped labels) -> next step 0. Rendered 32 lines (2792). test9x, test15d green. Committed 8037451, cb1cb58; published v93-95.
- Decided (to confirm), item 223: no lighter street-names form yet; the edge arrow keeps its words, You are here makes room.
- Note for the developer: the other places' today spots (Twin-tower church = Igreja de São Paulo, Domed church = São Pedro de Alcântara, Arched gate = Rua da Boavista, Castle Hill = Jesus convent) are demo-only.
- Next: the map part 3.

## The developer back (30 Nov, ~10:00): answers
- CONFIRMED in a block: M1, M2, P1, P2 and items 208, 211, 214, 217, 220, 223.
- The other places' today spots stay demo until Unity.
- NEW RULE (memory prototype-done-when-decided): a feature is done in the Lab when it is decided (data shape, Editor rows, main flow with its neighbours, an approved look, its Unity path), not at 100 %. Polish goes to the Unity backlog; risks the Lab cannot measure become short Unity spikes. The 80 → 100 % phase ends after the running map part 3; next: a decision pass, domain by domain, one decision sheet each for the developer to sign.
- The notes' features: the developer asked for a concise presentation (what, advantage, cost) before deciding.

## The developer's decisions on the notes (30 Nov, morning) — for the next Lab round (after the map part 3), all at "decided" level
- The triage approved. IN:
  - the small ones: numbers on the wall's POIs; markers ranked by the visit's topic; "Learn more" links + "Suggest a correction"; pins coloured by fate; "See it in Street View"; Fun's "under the river"; caption anchors (the panel's physical captions as tappable anchors that light their place);
  - the postcard as a story (stickers, text, finger brush);
  - the clip to share (Lab mock; Unity's recorder);
  - the month's challenge without a server (the museum writes it in the Editor; prize shown at the desk);
  - a FEEDBACK domain.
- OUT of v1: rankings with accounts; the museum big screen as its own mode (it becomes a follower in the session roles).
- Several phones get ROLES: a Guide (the teacher's tablet leads the years, scenes and route) and followers who choose Follow or Explore, with "Back to the guide"; the museum screen = a follower without camera. Lab: data, flow, one screen; build in Unity.
- Feedback: forms by Web3Forms (to email), readable (where: place › block › field; current vs proposed); corrections applied BY HAND in the POI Editor (no "Apply suggestion": the developer prefers simple). App opinion at the end; SUS + UEQ-S in study mode.
- Metrics: Unity Analytics for dashboards + a raw copy of the study-mode events in a Google Sheet via a small Apps Script (one row per visitor, CSV for the thesis; Unity's raw data needs paid Data Access and is kept 13 months). Consent screen, anonymous id. A/B: in study mode the framework picks an option per visitor and logs it.

## The map part 3 reviewed (30 Nov, ~11:15) — the map done in the Lab
- Committed 3173bcf (code) + f91e451 (voice); published v96-98. test9x green; test15e [nudge] flaky once (handle press tapped the place under it), green twice: Unity backlog.
- Items 225 (review) and 226 (the developer's decisions today) written. Next round: the developer's notes (Feedback, session roles, the small adds, the postcard story, the clip, the month's challenge) to "decided"; then the decision pass.

## The notes round reviewed and answered (30 Nov, ~12:50)
- Committed 9896c49 (+ 84d73fe item 228); published v99.
- The developer: map pins use the wall's one condition scale (same badges and colours; drop the separate fate grouping); metrics On with consent; Learn more also a block kind; decision sheets on one page with Approve / Change buttons. Item 229.
- Next: the decision pass (the sheets page), with the pins and the Learn more block folded in.

## The decision pass page (30 Nov, ~13:30)
- `_4.12_Decision_Sheets.md`: 13 domain sheets + an overview (PT-PT), drafted by a writer agent from `_4.11`, the merge plan and the prints; Feedback added to the Unity order's block 1 by the Architect. Status: Time and the card decided; 10 nearly; several phones with a gap (its frames). 16 open questions, each with a recommendation.
- The review page: https://claude.ai/artifact/BTStf9wCxVJF2Ln8XSXSjS (private; the developer's verdicts in its db collection `verdicts/<domain id>`: verdict approve|change, note, answers {q0: option index}). Source: scratchpad `sheets/` (index.html, sheets.json, img/); the writer's generator: scratchpad `sheets_tools/` (sheets_data.py → build_sheets.py).

## The Unity plan decided (30 Nov, afternoon)
- 6 analyses + adjudicator + red team → `_6.0_Unity_Implementation_Plan.md` (+ `_6.0_Unity_Plan_Inputs/`).
- The developer: the ambitious MVP (P1 + P2 + stories + routes in full + Ask with real AI via a proxy) for a pilot on 1-2 real sections, questionnaires end of January; full restructure first by the safe path, with test triage (quarantine what will be redesigned, never fix content for tests); a real section printed 1:1 as the dev wall; LFS from now on, voices out of git (Unity), history kept; Android first; data split; FULL at night; index clean-up and the test plan batch as recommended.
- The decision sheets page is no longer needed for review: its open questions take their recommended options inside each block.

## Lab closed; the Editor index made data (30 Nov, ~17:00)
- Step 1 committed 7684484, Lab v101 (the last Lab publish). Item 232.
- The index: `_6.1_Editor_Index/EditorIndex.json` is the source (9 tabs, 74 nodes, 515 rows; 99 rows recovered from the log); EDITOR_INDEX.md generated (render_index.py --check passes); the old file archived verbatim; .clinerules/00-process.md and _5.1 point to the JSON. Committed 68920ac.
- The Architect's index decisions (as recommended): keep the renumbering (3.3.6 Card, 3.3.7 Guide script, 4.8 Test); safe standing spots in 3.1.3; 1.4 sounds designed in Unity M2; V8-V11 as one later view; the Interests emphasis rule retired; test10x [parity] / test10y [outline] retire with the Lab; 8.2 not renamed. To confirm with the developer: Chalk lines as a Style option (Playful draws chalk where Fun used to).
- Unity M0 is running.

## Unity M0 done (30 Nov, evening)
- e4145f4: FrameworkPaths / EditorPaths / TestPaths (236 path literals replaced), StaticState.ResetAll + guard + reset tests, the redesign quarantine (53 tests, RedesignQuarantine.cs, each with its block), root .gitattributes scoped to TileStories/**, voice packs git-ignored, 40-testing / 10-structure rewritten in place.
- Gates: EditMode 2232 (2229 pass, 3 skipped, 0 fail); CORE PlayMode 179 (175 pass, 4 skipped, 0 fail, 11.2 min); compile clean. FULL PlayMode not run (free memory under 3 GB): to run tonight, then diff the 1153 names against scratchpad m0/baseline/playmode_before_tree.txt.
- 15f999c: git lfs install --local (hooks) + renormalize: 92 Unity binaries (80 MB) now LFS pointers, history kept. The developer's next push uploads them.
- Scene-once measured: at most ~6.6 of CORE's 11.2 min to save.
- Next: FULL baseline → M0b (moves only).

## M0 gate green (30 Nov, 19:32)
- FULL PlayMode after M0: 1153 tests, 932 passed, 0 failed, 221 skipped (the 53 quarantined methods' ~200 cases + by-name measurements), 47.6 min; names identical to the baseline (1153 = 1153). TestResults copied to scratchpad m0/full/.
- Next: M0b on branch unity/m0b-moves (the builder closes and reopens Unity itself).

## M0b merged (30 Nov, 21:30)
- master = 8aef53f (f75d47e the moves + Services/DevTools asmdefs; 8aef53f the WallTime kit, the Thursday checklist, the relative USS path lesson).
- Gates: EditMode 2232 (2229 pass, 3 skipped, 0 fail, 3.3 min); CORE PlayMode 179 (175 pass, 4 skipped, 9.5 min); FULL PlayMode 1153 names identical to M0's, 923 pass + 9 red, 51 min. The 9 reds: About.uss ring urls were relative and broke when the sheet moved; now absolute `/Assets/Framework/Wall/Runtime/Markers/World/Rings/`; the 9 reran green (plus their fixture, 20 pass, 2 skipped).
- The merge: `git checkout master` with Unity open restored the old tree and CRLF noise in 5 test files blocked the fast-forward. Fixed with checkout -f to the branch + `git branch -f master`; ___oliv.md kept; Unity compiles clean. New rule (memory + __AI_Architect.md): with Unity open, never checkout another branch; fast-forward with `git push . HEAD:master`.
- Next: M0c on unity/m0c-assemblies.

## The M2 Services kit (30 Nov, night)
- `_6.8_M2_Services_Kit/`, made with no Unity: 12 rule types, 3 Services records, 3 Data files, 71 NUnit tests (97 of 122 Lab Node checks), compiled with Unity's csc, 71/71 green, 81 mutations each red.
- Its 6 questions are decided as recommended; see its README. In short: ScopeCell replaces LangCell (M1 brief updated); one consent covers metrics and crash reports; `[Scoped(kind)]` on Data fields; MediaRecord in Services; the phone's font scale maps to the nearest step (added to Thursday's checklist); wall.json v3 `langs`.
- Left out: media and effects (the next kit), the screens, offline.
- test14f updated for the 1650 plan's proposal (8c29a8d).
- M1 brief: the device step runs first, so the Thursday .apk is ready on Wednesday at 20:00; Addressables is added.
- Part 2 of the M2 kit covers media records and effects: 10 rule types and 27 new tests, so the kit now has 98 tests, all green, with 59 new mutations each turning a test red. Its questions 7-12 are decided as recommended (see the kit's README). M1 regenerates the media and effect schemas from it.

## M0c merged (1 Dec, early)
- The Data assembly was planned. It is now in place: Services.Ui (L2), Data (L3; its `.asmref` feeds come from Find and Card), Wall (TileStories.asmdef renamed, same GUID), Find (L7), Card (L8), AppShell (L15).
- 15 upward edges were cut (about 30 files) through `FindHost` / `CardHost` `.Of(session)`, the session's typed events and the dev hooks (`DevTools/DevHooks.cs`). The assembly allow-list is 0.
- Namespaces: 7 domains, 419 files. The guards AssemblyLevel, RenderTarget, RulePurity and DataInert are green. The 5 mixed-ending test files are renormalised.
- Gates: EditMode 2244 (2241 pass, 0 fail, 4.6 min); CORE 179 (175 pass, 10.6 min); FULL 1153 names identical, 932 pass, 0 fail, 59.5 min.
- The builder's questions are decided as recommended:
  - `MockLocalizationProvider` gets the real tracker at the device block;
  - the scene labels `m_EditorClassIdentifier` are left for Unity's next normal save;
  - the verdict's renames (POISearchIndex → SearchIndex and others) go in a small renames block after M1;
  - `_4.2` stays historical;
  - `MarkerAssets.meta` belongs to an empty test folder and stays out of git.
- Incident: my kit commit 2b3ba52 committed the builder's staged index too (52 renames and the 5 renormalised files), so 2b3ba52 alone does not compile; the M0c commit completes it. New rule: while a builder works on the branch, commit only my own paths with `git commit -- <paths>`.
- Next: M1 on unity/m1-skeleton, device step first (the Thursday .apk by Wednesday 20:00).

## The M3 Wall kit (1 Dec)
- `_6.9_M3_Wall_Kit/`, made with no Unity. It has 12 rule types: geometry, units, the U's faces, sections and zones, the tiled copy, the AR session, look-away, On tap and Wall Life. 67 tests, all green; 156 mutations, each one red. It reuses the M2 and WallTime kits.
- Its 11 questions are decided as recommended (see its README). The Thursday checklist gains the 1 s fade check.

## M1 part 1 (1 Dec)
- Committed on unity/m1-skeleton. It covers step 0 (DeviceBuild, crash reports to a local file after consent, the frame-time line, the Ask key field in the Android Keystore), step 1's kit steps 1-4 (Split / Assemble; `Apps/LivingRoom/Data/` byte-identical to the kit) and step 2 (WallTime at L5, TimeControlView, CardTimeChip).
- Gates: EditMode 2327 (0 fail); FULL 1157 (936 pass, 0 fail, 50.2 min); CORE read from FULL (0 fail).
- The .apk is 258 MB. 305 MB of the packed assets is the room scan in Resources.
- The builder's questions, decided:
  - the room scan leaves device builds before the Thursday rebuild;
  - ConsentRule is kept;
  - the next order is kit steps 5-10, then the tour step, then the Editor shell;
  - the time control gets a centred maximum width in the tablet pass;
  - linking Unity Cloud Diagnostics needs the developer's account (asked).
- Not merged into master yet: M1's gate needs steps 3-4 and the device check.

## M1 part 2 (1 Dec)
- d67651f, on unity/m1-skeleton:
  - the room scan moved to an Editor-only Resources folder, so device builds drop it (packed assets 405 → 100 MB; DeviceBuild now deletes the old .apk, and the expected .apk is about 97 MB);
  - kit steps 5-10: WallDataStore, DevSwitchStore, per-document undo, live-push families, the validator, the migrator and the bake;
  - `config.json` and `generate_config.py` deleted.
- Gates: EditMode 2369 (0 fail); FULL 1157 (0 fail, 48.1 min); CORE alone 179 with 1 flaky red (LodWallSceneTests, an Immersal ARCameraManager log; green alone 4/4 and in FULL).
- The builder's questions are decided as recommended: keep the whole-config deep copy until the 300-place measurement; tolerate that Immersal log after a second occurrence; the next order is C (Addressables voice step, clip 97798edb), then D.
- The builder's lesson: never edit scripts during a test run (the aborted run leaves an Untitled scene that blocks the next run).

## M1 part 3 (1 Dec)
- 9eeae75, on unity/m1-skeleton:
  - the voiced tour step: Addressables 5.0.0, voice packs imported from `voicebench/out` (git-ignored, regenerated by DeviceBuild), clip 97798edb plays with a read-along caption; trigger in the development settings panel;
  - the Guide domain is born (records, `guide.json` family, L9 runtime);
  - the Editor shell draws the 8 tabs from `PoiEditor/EditorIndex.json` through a part registry (22 drawers, `EditorPartRegistryTests`).
- Gates: EditMode 2391 (1 file-lock red, green alone); FULL 1160 (0 real fails, 51.4 min); CORE 179 (9.5 min). `LodWallSceneTests` now tolerates the Immersal log (second occurrence).
- 300 places: the Places tab repaints in 33-46 ms (26 places: 7-8 ms).
- The builder's questions, decided as recommended:
  - draw only the visible POI rows, plus Find and open-to-level, in M2;
  - DeviceBuild on Wednesday evening;
  - the Lab's test10x/test10y read `EditorIndex.json` (next Lab round);
  - `AddressableAssetsData/` stays committed.
- Master fast-forwarded: all automatic gates green; Thursday's device findings are fixed in M2.

## 2026-12-01 · Lab round L1b (f753e6a) -- the design direction on the first flow
- Built: three label families (scores 2-3 in every look); 5 knobs (World depth, Type voice, Shape motif, Button colours, Wobble); `components/shapes.js` (motif clip, code-drawn RoughFrame); role colours (Story sky, Guide sun, Save coral, Media mint, Play grape); lips; Content plate wall labels; image-bleed On tap with an arch; entrances (line draws, tag grows from its end, picture reveals, words rise, buttons pop); `services/motion.*` presets Rise, Pop, Fade, Grow, Reveal, Drop, Slide, Side, exit Fade; 19 keyframes swapped; test15k (11 checks, mutations red).
- Preset values: Rise space-3 / slow / ease; Pop from 0.92 / 0.28 s / emphasis; stagger 0.04 s capped at 6; Fade duration / ease; exit Fade 0.17 s / in-cubic.
- Checklists: R1 8 pass · 4 fail (picture 40 % not 45, title 1.5× not 1.6, anchor at the line end, no morph) · 2 not judged; R2 10 pass · 5 fail (tilt, bubble tail, Fredoka labels, main disc 44 not 56, cues) · 3 not judged.
- Tests: test15k, 15j, 10x, 10y green; runtest8 app bad=0; test12b 2 reds = a real data gap (acts 3 and 4 move without a still).
- Hand-off (→ L1c): Cues, focus ring, Guide label contrast, 1.2.2-1.2.4 content, Nav bar / Pointer / Card, approval sheet, morph, RoughFrame tail, scallop + cartouche prints; `tools/review/labpage.py` stale.
- Architect decided: text cards tilt ≤ 1° (pictures and badges ±1.6-2.6°); Playful wall labels keep Fredoka; the tag grows from its line's end (R1 check amended); the Reconstruction chip joins the content family.
- `_6.0` M2.0 gained: TsMaskedImage shader, RoughFrame spike, Fraunces cuts, World depth (lean + contact shadow), Cues + haptics plugin.

## 2026-12-01 · Unity M2.0 part 1 (89e4cc9) -- theme data, one sheet, kit, gallery
- Kits placed (`_6.13` + `_6.8` parts); ThemeAsset ↔ table, `ThemeUssGenerator` (one sheet), `ThemeController` root classes, `ThemeResolver`; Fredoka + 4 Fraunces cuts; 34 Playful frames as 9-slice; 90 line icons via Painter2D; 14 views; `BrightLightRule` (averageBrightness float?, fallback lumens/1000); ComponentGallery with render-to-texture prints (96 PNGs, `TestEvidence/DesignSystem/`); `UiKitGuardTests`.
- Parity: 2069 values match, 0 differ, 1 kept by Unity (dark surface-2 #26231F, contrast), 60 Lab-only.
- Tests: CORE baseline (not needed, brief error) 11.1 min; CORE final PlayMode 175/179 (4 ignored) 10.2 min, EditMode 122/122. One run started under 3 GB free.
- USS limits: no em, no box-shadow, no negative offsets; C# reads tokens through `ThemeController.TryResolverFor`.
- Hand-off → M2.0b: UiMotion, UiCueService + haptics (Nice Vibrations), ActionRegistry boot + ItemListField, 1.2.x drawers, remaining views + card parts + families test, TsMaskedImage + RoughFrame spike, Bright light wiring.

## 2026-12-01 · Unity M2.0b -- motion, cues + haptics, action boot, design drawers
- Built: `UiMotion` (9 presets, inline from tokens, two-frame start); `UiCueRule` + `UiCueService` (6 cues, Sounds and Vibration apart); `IHaptics` + `NullHaptics` (Services), `NiceVibrationsHaptics` (AppShell, device only; Nice Vibrations 4.1.2 MIT, Android + Windows Editor); `AppActions.Boot` (CardActions only); `ItemListField` drawer (no host yet); 1.2.1-1.2.5 + 1.3.1 drawers on new `app/design.json` (`AppDesignSettings`, undo, Save, live push via `LivePlayModeDesignApplier`); `BrightLightReader` on the AR camera; `TsRoughFrame` spike 0.35 ms / rebuild (Editor).
- Tests (Architect, after a Unity restart): own fixtures 22/22, UiMotionTests 28/28, CORE PlayMode 175 + 4 ignored 10.6 min, full EditMode 2518 → 4 reds (pinned defaults, live-sync rows, file count 34 = design.json, one file lock) → fixed → 158/158.
- Memory: rule now ≥ 1.5 GB available; import workers 1 desired / 0 standby (+2 GB).
- Decided: 4.1 Default Mode → reference row, field to app/design.json in M2; scope bar in M2; ItemListField on the first list; `--ts-phone-max-width` 560 with the entry frame.
- Hand-off → M2.0c (`_6.13_Design_System_Kit/ROUND_M2.0c.md`): 12 views, 7 card parts on Playful, families test, TsMaskedImage, Playful weight, prints.

## 2026-12-01 · Unity M2.0c · Sistema de design — últimos componentes
- Built: TsSegmented, TsSlider, TsTile, TsStamp, TsBadge, TsProgress (bar, segments, ring), TsSheet, TsTopBar, TsDialog, TsBubble (Playful on TsRoughFrame, tail any side), TsMediaFrame, TsChipRow (fade only on overflow); `TsMaskedImage` UI Shader Graph + material (motif IoU vs Lab ≥ 0.996); Playful card parts; three-label-families test (PlayMode); whole-page prints (Choose/Settings landscape no crop); 1.2.5 " · ".
- Playful weight: Unity stem = Fredoka outline within 2 %, no change; the Lab side → L2c item 10.
- Tests: worker CardSmoke 20 + 2 quarantined; Architect rerun EditMode 21/21 (DesignSystemEditorTab, LookKitRules, UiKitGuard, ThemeParity), PlayMode ComponentKitViewTests 11/11.
- Decided: families test stays PlayMode; middle dot allowed in labels (`20` §4); card MediaFrame → kit in the card restyle; block card radius in M3.
- Next: T1 · Limpeza dos testes; FULL at night.

## Night 2026-12-02 → 03
- 23:xx Start. Running: Lab L2f (entry + formats visual walk), Unity M2a1 (study instruments), K3 kit (unprompted, consent). Developer: I decide the entry flow design/motion (loading → AR) and On tap finals; Lab first, then Unity.
- Plan: L2f → commit + publish Lab → L3c On tap finals (Fan-out Premium, Balloon bunch Playful) → M2a1 commit → M2a2 → kit part 4 (AppShell) for M2b.
- M2a1 committed (CORE green by the worker; my reruns StudyScene 3/3, 42 EditMode). Open: Android share sheet Java (device build), POI Editor Forget → NewVisitor, 1.3.3 rows nested (hoist), search-use tests.
- M2a2 plan approved (all recommendations: Light default + Follow offered; app-wide profile; no version bump; block tags now; per-item rows by index `field` with `*`; bar = Editor state). Brief file written; a fresh builder launched.
- K3 kit committed (83b0507): 146 tests; Unity copies equal the kit. Lab findings for a later Lab round: F1 battery saver has three answers (take: one step down + Calm floor); F2 guidance tips never ask the unprompted manager; F3 pack offer outcomes not reported; F4 Lab still writes session end on page close (drop); F5 privacy sheet On always records adult; F6 two fields mean once; F7 Tap to go on after a call covers only the tour.
- K4 kit launched (part 4: FormatRule, router state, registries) for M2b; M2a2 building.
- M2a2 part 1 committed (885e2ce; my Core PlayMode rerun 88/88): profile service, app/profiles.json, Adaptive Off, Forget = New visitor. Steps 4, 6-10 to a new builder.
- L2f committed: Start without the black scrim (light = paper + dark ink; Playful = hills), consent as its own page with 4 short lines, entry backdrop, live 3D Azu on Hello, loaders per style, hit areas >= 44. My look: Start good; consent good on phones, type too small on tablet portrait. Open: guardian/assent prints unviewed, the guide button + Azu cover content in Explore and card Half, offers use a black box in light mode, first wall view chips cut in phone landscape, 5 old test reds.
- Lab published (L2e + L2f: four formats, new entry, consent page). L3c (On tap finals, Fable) and M2a2 part 2 (steps 4, 8, 9, 7, 6, 10) launched; K4 kit running.
- M2a2 part 2 committed (CORE green by the builder; my rerun 96/96): the card reads the one profile, mode moved to app/design.json (no version bump), the scope bar (0.2) and 1.1 Profiles from rows with the first list drawer. Not done: [Scoped] declarations and block Shown tags (first steps of M2a3).
- K4 kit committed (160 tests; my rerun green): FormatRule in dp, router + first-run flow, screen/overlay/section registries, foot control slot. Lab findings F9-F17 (consent right after Start per the Lab; rerun onboarding after a kill; one foot control incl. the loupe; fixed Settings areas kept; camera refused later launch: a Turn on the camera row in Explore; Start Off + camera refused goes to Explore).
- 01:40 FULL PlayMode started (validates M2a1 + M2a2).
- M2a3 brief (4 parts) approved as written: no cross-language fallback (a block with no words in the language is left out; report lists them); 7 families go to version 2; Card Texts table becomes a read-only missing list (8.3); words typed in the Editor save in the wall file; the Preview Language dev switch leaves (the scope bar previews); 5 new index rows in part 4 accepted.
- M2b brief (8 parts) committed. Unity order decided for the wow-entry goal: M2a3 p1 (running) -> M2a3 p2 (word service) -> M2b1 (formats, router, Start) -> M2b2 (consent, Hello) -> M2b3 (Choose, camera); then M2a3 p3-p4, M2a4-6, M2b4+. Developer-level decisions taken: app rotates freely; panel units in dp; framework words name no city (Lisbon words belong to the wall); camera refused -> a Turn on the camera row in Explore; Settings shows only switches that do something.
- Next Lab round after L3c = L3d: entry words in PT tu; city words out of framework files; words by audience not style; guide button + Azu over content; offers surface; rail labels; tablet type scale; camera page demo; Turn on the camera row; motion frames of the rest of the flow; old test reds; K3/K4 findings F1-F17.
- 02:17 FULL PlayMode: 927 passed, 1 failed, 225 skipped, 36.7 min (cap 60). Red: TourStepVoiceSceneTests dev-panel Play button (likely under the fold since M2a1 added the Study section + ScrollView); handed to the M2a3 p1 builder as step 0.
- M2a3 part 1 committed (my full EditMode 2762 green; builder CORE PlayMode 88/88): [Scoped] declarations, Shown tags filter blocks by audience/depth, a version per family, wall.json v2 with the languages record, the visitor language resolved once in ProfileService (pick -> phone language -> wall fallback), Preview Language dev row gone. FULL red fixed (test scrolls the dev panel).
- L3c committed (fcf5441). My look at the prints: Fan-out is one piece now (picture bleeds, paper ramp + dark words in light, deep ramp in dark, buttons on the same surface, Media opens inside as 2x2); the bunch is held (small balloons grouped under the main one), Media blooms on an arc over free wall with the others dimmed. Good on phone portrait + tablets. Open: phone landscape still docks; XL + Media crowds; the tie lines of the bloom look a little busy. L3d launched for the rest of the entry path + these.
- 04:40 Lab published v13 (L3c On tap finals).
- M2a3 part 2 committed (builder CORE green; my rerun 67/67): 15 per-domain word files (1823 words), the importer menu (Tools > TileStories > Import Lab words), the word table with no cross-language fallback, CardStrings.asset gone, 8.3 = read-only missing list. One word empty by design for Expert (ws_show_beat). Findings: 36 leaked poi_* test objects are committed in LivingRoomScene.unity (clean-up needed); 3 signs with no glyph in the theme fonts (check, sparkle, pause) need icons when their screens are built; the importer reads the working-tree CSV: run it only after a Lab commit.
- 05:00 M2b1 (formats, router, Start; Fable) launched; L3d Lab round running. Later chore: remove the 36 leaked poi_* test objects from LivingRoomScene.unity.
- M2b1 part 1 committed (builder CORE green: Core 90/90, EditMode 2812): K4 placed, panel in dp + the four formats on the root, auto-rotation on, registries + router + the screens host, app/screens.json + the launch flow, Start in Unity. My look at the side-by-side: Start matches the Lab in the 16 cells (Premium light a little more washed than the Lab). Not done: index step 0, Start -> wall is a cut (no fade), the 1.3.2 Start rows, loaders per style, prints of later launch/loading/XL. Incident: the builder removed another lane lock for ~10 s by a bare rm after a failed mkdir (rule added to the packet). Editor Play Mode now opens on Start (Dev menu: Play starts on the wall).
- NOTE for the developer: fast-forwarding local master with `git push . HEAD:master` ran the Git LFS pre-push hook, which uploaded 2 small new LFS objects (271 B: new images of M2b1) to the GitHub LFS store of origin. No branch was pushed. From now on local master moves with `git update-ref refs/heads/master HEAD` (no hook, no upload).
- M2b1 part 2 committed (builder CORE green: Core 90/90, EditMode 2816): Start fades to the wall (words, then picture + ground; at once under Reduce Motion), the 1.3.2 Start rows live from the index (each change shows at once in a running app), loaders per style (tiles, spinner, skeleton), 5 defects found by prints and fixed: Premium dark words were under 4.5:1 (linear vs sRGB blending: ramp sprites per mode; now >= 6.9), the name broke mid-word at XL, the picture never drifted, a 1 px outline, a dark photo border on tablets.
- L3d committed (fd4a14a): PT in tu on the entry, the place words moved to the wall (framework names no city), consent tablets + guardian fixed, privacy More in three groups, the camera page with a live demo (viewfinder + markers), the guide button has one place per screen (bar slot / sheet foot after Close / Explore head), Explore row Turn on the camera, the pack offer on the app surface. My rerun: test15q 41 pass, 1 red (pack offer check: the offer did not show in the test). Not done: On tap phone landscape, tablet type app-wide, old reds, kit findings -> L3e launched. M2b2 (consent + Hello in Unity) launched with a first step: re-import the words + LivingRoom wall words.
- 07:3x Lab published v14 (L3d). L3e launched (Lab); M2b2 building (Unity).
- Morning: the developer stopped Fable use (cost: 60 % of the weekly budget in one night). Both running Fable workers told to stop at a clean point. M2b2 stopped after the words step: committed (Lab words re-imported, 1828 words; LivingRoom wall words from wall_words.csv; menu Import this wall words from a CSV). M2b2 screens not built; drafts parked in TestEvidence/AppShell/M2b2_handoff/. Two real-click Editor tests are red only when Unity is behind (NavigationBar RaisedDepth drag; Profiles Move later): focus-dependent tests to fix.
- Briefs M2a4 (2 parts), M2a5 (4 parts), M2a6 (2 parts) written by Opus and committed. At risk for 17 Dec: the Android share of session files (Java) is still not built; the video spike must be in a device build first.
- M2b2 committed (Opus builder; CORE green: Core 90/90, EditMode 2825): the consent page (adult, guardian, child), the privacy sheet, Hello with the still guide, wired into the launch: Start -> consent -> Hello -> the wall. The two Editor reds were a clamped window height (controls under the fold), fixed in the tests. M2b3 (Choose + camera) launched in Opus.
- M2b3 committed (Opus; CORE green): the first run is whole in Unity: Start -> consent -> Hello -> Choose -> camera page (live demo) -> request -> wall, or refused -> Explore with Turn on the camera. AR session waits for Allow (device check 17 Dec). Open: live 3D Hello, Editor prints of 1.3.2 Onboarding, 36 leaked poi_* objects in LivingRoomScene.
- M3 brief committed (12 parts + kit pass M3·0; Fable parts switched to Opus). Live-push copy bug confirmed in code (fix M3a step 4). Blockers: L3e commit before M3·0; no Lab prints of AR states / flat wall (small Lab item); M2a3 p3-4, M2a4, M2a5, M2a6 land first; 3 Dec marker walk notes not found.
- M2a1b committed (Sonnet; CORE green): Android session export (share sheet through a read-only provider; never built yet: 17 Dec checklist in the report), 36 leaked poi_* objects removed from LivingRoomScene. Next Unity: M2a4 part 1 (network, offline, outbox, policy) for the 16 Dec build.
- L3e committed (Opus): On tap in phone landscape (Fan-out one wide piece, bunch beside; nothing docks), the wall welcome calm, tablet type scale app-wide, all visitor PT in tu (318 pairs), kit fixes (battery saver one step + Calm, pack offer reports, no session end on close). Its 2 index rows (1.3.4 a-phone-without-ar, 3.1 this-wall-s-words) sit in the working EditorIndex.json with M2a4 edits: committed with M2a4. ~158 guide voice keys changed PT text: re-render list in scratchpad/l3e/voice_hits.txt (paid: ask). Still red: test13d [continue], test13f/13h hunts, test10v.
- M2a4 part 1 committed (Opus; CORE green, EditMode 2870): network state + dev panel Network section, offline forms registered by owners, outbox on the phone, app/policy.json, visit clock (30 min away = new visit), TsLog tag + raw Debug.Log ratchet (27 files / 50), 1.5 Without a network from rows; plus L3e index rows. Next Unity: M2a6 part 1 (unprompted manager, notices dock).
- M2a6 part 1 committed (Opus; Core 92/92, EditMode green after 2 pin fixes): unprompted slot host, notices dock under the search, network notice (banner / mark / back online) in 3 looks, 1.5 Unprompted rows, 1.2.4 notice look row live. The offer waits for M2a4 part 2 (packs). Its index row stays in the working EditorIndex.json (L3f is editing it; check red from L3f row kind table): commit with L3f. Next Unity: M2a4 part 2.
- L3f committed (Opus): AR states (one hint system in the dock + scan corners; words or visual per state; never over On tap / card / tour), the flat wall (whole wall, >= 45 % height), Wall Life seven kinds as tiered records (Full / Still / Off per device tier), kit F5 F6 F10 F16. Its index rows wait for a counts fix (queued job) and commit with M2a4b. Open: test13d [continue], test13f/13h hunts (test click path), test10v [editor], ar_states early hint, 2.7 Compose walk, loupe in the foot slot.
- M2a4 part 2 + M2a6 step 5 committed (Opus; Core 92/92, EditMode 2912): pack service (installed source in January: On your phone, never offered; stand-in in the dev panel), Downloads area, phone tier from FrameTimingManager (memory hint, then warm-up), pack offer in the dock. Also the L3f + M2a6 index rows. Downloads row moved to top level of 1.3.3 until M2b5 draws the Settings areas list. Next Unity: M2a5 part 1 video spike (Sonnet) for the Wed 9 Dec device build.
- M2a5 part 1 committed (Sonnet): media spike = a dev panel section (video LZ4 / uncompressed, picture + sound), results in logcat; device checklist in the round report; device build the evening before the next device session. Spike groups (~8 MB) go away in M2a5 part 3.
- L3g launched (Opus): the entry flow rethought from the developer proposal (loading, consent in bullets with Accept green on the right, style page, content page, welcome with the speaking guide + tour or explore, AR page asks camera or flat wall). Unity entry rounds will be adjusted after.
- M3·0 committed (Opus): the Wall kit On tap matches the Lab (112 tests, 298 mutations); Lab findings: the lift that never fits should lie flat; name an unreachable 4.8:1 ramp in readiness; read tie_h. M3a can start after the current Unity round.

- 2026-12-03 · M2a3 part 3 (Opus, ~509 k tokens) committed 367c390: the card's texts are word cells read in the visitor's language and audience only, with no fallback; LivingRoom at v2 (29 files); 527 texts frozen and proven; CORE PlayMode 93/93; EditMode's only red (raw Debug.Log in MediaSpikeGroups) fixed in the same commit. Still open: prints of the glossary, the bar labels and a PT block with no words.
- 2026-12-03 · M3a (Wall · pure changes) launched in Opus as the single Unity owner. Its index step only edits render_index.py while L3g holds EditorIndex.json.
- 2026-12-03 · M3a part 1 (Opus, 384 k) stopped at its budget, uncommitted. Built: the kit placed, WallConfigData split, one set of points (ReconcilePlaces, a live places applier), PlaceText. Open: a ShowOnWall red in fixture order; CORE not run (L3g held the lock). Step 3 (WallMarkerStyle) moves to its own part, together with the live rig drag (option a taken). Part 2 launched (Opus) to clear the red and run the tests and CORE. Kit fix owed: WallTime's types live in TileStories.Data (the kit's compile check outside Unity missed it).
- 2026-12-03 · L3g committed (baa97f6) and Lab v15 published. New entry: Start with no button (1.2 s) → consent as two lists → style → visit → Azu's welcome (Guide me / On my own) → camera panel over the wall's photo → AR. Launched L3h (Opus: unopened prints, the child's pages, test9l) and a Services kit flow update (Sonnet). 3 voice lines are waiting on the developer's yes.
- 2026-12-03 · M3a parts 1-2 committed (3b4c9eb). The ShowOnWall red was a search query leaking between tests in the fixture (now guarded). 5 EditMode reds are named: 3 index rows from L3g that the entry rework will bind, NoProfileLiterals (decided: style recipes go in the theme data), ScopeBar order (for the test-suite review). M3a part 3 launched (WallMarkerStyle, live drag, Undo LOD, style recipes). EditMode is getting slower (full 6 → 11 min): test-suite review soon.
- 2026-12-03 evening · Kit K5 (7d347b3; 164 tests, 73 mutations), M3a part 3 (2dc31d1, WallMarkerStyle) and part 4 (e4add2a: Undo duplicate markers, live drag), L3h (1bb4a17: child path presets and why line, F18-F21, test9l). Lab v18 published (L3h + Azure voices). M2bE (the new entry in Unity) running. Open: test11y [labels] offOv and test11z [ontap] Media chooser; the saved-tour offer showing over Start; a pointer under the tour step chip.
- 2026-12-03 night · New rule: 2 Unity blocks always validated by the developer in the Lab; I clean each block first, then a validation page; status of each M with the next 3 in every report; CORE every 4-5 rounds, FULL every 12-15. M2bE part 1 committed (b5db30d; it ran CORE before the correction: green). Rounds since CORE: 0. Since FULL: ~10 (last full night of 2-3 Dec). M2bE part 2 running (camera panel, two choice pages, Azu's voice, motion, real-frame walk). V1 validation (wall in the 4 formats + AR states) running.

- 2026-12-04 afternoon · Autonomous from here (the developer away for hours). His goal: (1) the most efficient Lab vs Unity process, (2) then build the whole App tab and evaluate it well until the App tab is final in Unity, with good defaults for Premium and Playful as chosen in V6 + On tap. Running: style catalogue study (3-4 named styles), efficiency study. Done today: V1b-V1e committed (35c06c0, ac8de45), Lab v27, V6 styles study, V7 design-system sketch (Themes pick Styles, Materials, Effects, chain, variants, domain sections, Explore → 6.5), rules: two-stage Lab validation, pick = improved default + other good options in the Editor, concise pages. Pending from him: V1e's 4 decisions (recommendations applied), the V7 sketch (approved with the round list).
- 2026-12-04 ~17:30 · Efficiency study (page eficiencia_processo, artifact 8ZmP2dyMXC3ASqYymMnf13): Unity is not the bottleneck (fed: ~70 min/part); validated design is. Decided (recommendations): engine/skin split; technical blocks without a developer page; ≤ 2 pages open; one fidelity table; Lab Stage 2 only for layouts that change. Rules being updated (Sonnet). Style catalogue (v8, artifact 7HvyPmbCKVY2A9DJc5i4Wm): 3 styles Glass (Premium), Balloons (Playful), Plaque (Premium alt, later); Solid = material; main button blue. Launched: Unity T4 tablet prep (dev panel spikes for Mon 7 Dec, Unity restart first), Lab V7a skeleton (plan first).
- 2026-12-04 ~18:30 · T4 committed (0fea13c): the dev panel gets tracking log + drift walk, frame runs and contrast capture per letter. Monday checklist in _6.15_Foundation_Review/T4_monday_checklist.md. Decided: Monday measures ARCore/VIO and maps the wall; Immersal timing comes with M3c + the new map. 30 §3.5 gets the per-letter rule. Rules committed (1326d9a: engine/skin, ≤ 2 pages, fidelity table). V7a GO (plan approved; ids kept, new nodes on M2.1, Unity follow-up list incl. 7 EditMode reds its index change causes). M3c launched as engine only (no index writes while V7a holds it).
- 2026-12-04 ~20:00 · V7a committed (aa0187d): Themes → Styles (Premium → Glass, Playful → Balloons), 25-colour palettes per style, Materials registry + one .ts-mat-glass class (6 copies gone), 1.2 Styles tabs, theme ratchet; parity 81/105 cells at 0 px, the rest anti-aliasing/noise/the kit label. Scope cut: the wall's 3.1.1 Glass + Block cards overrides go (no blur in Unity). Unity follow-up in _6.15/V7a_unity_followup.md (items 1-6 to the M3c lane at its end). V7b launched (variants per family, the chain dropdowns, + New style, specimens a-c, self-test sees the App tab, CORE at close).
- 2026-12-04 ~21:30 · M3c engine committed (5332a00): the AR session state machine + host (markers hide/return as the same instances), the hint notice on Lost/Relocalising/Limited, the flat wall for phones without AR (orthographic, ARZoomState), the dev panel "Wall session" section, and V7a's Unity test follow-up (7 reds closed). CORE PlayMode 94/94. Open: full EditMode rerun (asked of M3h), M3c not yet in builtBlocks (at the skin round), flat-wall markers small on the phone, flat wall for camera-off (skin round). Launched M3h engine (wall life director + frame guard).
- 2026-12-04 ~22:30 · M3h engine committed (d4e6620): the effect director (thin host + plain player), frame guard, tiers with the Lab L3f kinds (decided: the kinds win over "Low = Calm" for Wall Life), flash cap (≥ 10 % at > 3 Hz refused), M2a5 effect rules ported (they had never landed), 3 frame-guard rows live. Full EditMode after M3c: 3077/0. CORE: PlayMode 94/94, EditMode 4 reds (its own, fixed). Decided: Adaptive Performance provider after the 7 Dec session; the rows part (3.1.5/3.3.5/5.2 lists) and the seven templates' skin come later. Launched M3k engine.
- 2026-12-05 ~00:00 · M3k engine committed (a969f85): zone records (one file per zone), 9.2 readiness lines with [PublishCheck], zone rows (cut into N sections, edges), the wall's scale (distance shown only once Verified). Step 3 (regions) waits for M3d's On-tap host. Its index retags sit in the shared EditorIndex.json and land with V7b's commit. Decided (recommendations): zone problems in 3.2 + 9.1 per the index; a place's x = position.x m until M14a; "Its sound" row → M6. M4 engine launched (plan first; no brief existed, built from _6.0 §4 + Lab time domain).
- 2026-12-05 ~01:30 · M4e1 committed (97ddcf5): time.json v2 (one word with cells, the day's `sun`), TimeWords = the one cell reader (two language fallbacks removed: a real rule fix), TileStories.Geo + geo.json site (Lisbon, not verified) feeding the Sun, presence data + PlacePresenceRule + Wall Life's TimeWait, StopCrossRule + the `time change/travel/travel_end` events, home after 30 min. EditMode 3109/3115; the 2 reds come from V7b's uncommitted index (ap:surf, 1.2.4). Decided: crossings' First per load; pause-home on the flat wall too (M4e2). M4e2 launched (brief in _6.15).
- 2026-12-04 late · V7b committed (079b26a; build green; test15z 22/22 with mutations; self-test app bad=0): 8 button kinds × states × content/chrome on every family, Field component (5 inputs merged), the chain (picks list the level below + New), + New style (copy with base until V7d), specimens a-c, Quick icons dropped, AR Icon read-only. Its CORE (one 75-min lock hold, 2 GB free) was killed and is untrusted → V7b2 launched: CORE per file with per-file lock + the leftovers. Note: Lab CORE must take the lock per file (rule already in the packet; repeat it in briefs).
- 2026-12-05 ~00:00 · M4e2 committed (a062b48; its index edits landed inside 079b26a): what changed, offers due on the site's local day, one sweep runner (TimeControlView's own glide merged), quick acts, pause-home on the flat wall, the time Editor rows (3.1.4 axes/stops/highlights/rules/date offers/quick acts/Sun ref; 3.3.1 Built/Lost in/Today; 2.4 Through time), live push. Fixed during the round: an applier that broke 160 live-sync tests. Open (later): time.grows owner name in the Lab fixture; 3.3.1 order Built → Lost → presence → Today (index); drop "The axes" line; port time-of-day looks with 5.2; a sub-block tag for M4's planned lines. M5a engine launched (step 0 = V7b's 2 Unity reds).
- 2026-12-05 ~00:30 · Unity: V7b index reds closed (4143182). M5a plan approved, split M5a1 (voice engine: resolver recorded › live Azure › captions only, never the device voice; one GuideVoiceService merging TourStepPlayer + HelloVoice's timer; live Azure REST + cache per set/lang/key, sentence by sentence; voice.none after 1.5 s; voice events; guide.json voice migration; 7.1.2 rows split) then M5a2 (tour engine). DECISION FOR THE DEVELOPER: keys on the tablet = pasted once into the dev panel's keystore (the existing Ask-key code), never baked into the build; _6.0 §8 + M5c row corrected (4195e3b). His earlier OK allowed keys in the build; this keeps 00 §3 and costs one paste on Sunday evening — tell him in the summary. Voice group assets become generated + git-ignored (I remove the 2 tracked ones at commit).
- 2026-12-05 ~03:00 · M5a1 committed (abf65c0): one GuideVoiceService (recorded › live Azure › words alone; TourStepPlayer merged, HelloVoice's timer gone), live Azure REST + cache (one real 100-char F0 call by hand, key never shown), keys pasted once (keystore) + Editor-only reader + SecretsBuildCheck, voice.none/failed + voice events, guide.json v2, 7.1.2 rows. CORE: PlayMode 94/94, EditMode 3161/0. M5a2 (tour engine) launched; brief in _6.15.
- 2026-12-05 ~04:30 · M5a2 committed (99b520e + 56cb748 + 5dbdec1): TourRunner + GuideTourHost (TourStepVoice renamed in place, same GUID), tour rules ported, saved place + guide slice (forget after 7 days), told place on Wall, tour events + answer, spoken-lines registry → voice groups generated + git-ignored (the 2 tracked groups removed from git). Lesson: `git commit -- <paths>` re-adds files just `git rm --cached` (it takes the worktree) → commit index-only deletions without a pathspec. M13 engine (surveys) launched, plan first.
- 2026-12-05 ~05:30 · M13 plan approved, split M13a (questionnaire engine: Feedback assembly, records, SUS/UEQ-S as words, score/answer/resume/plan/sheet rules, local-only typed-text field always stripped for remote, ExperimentRule, QuestionnaireRun + SurveyFlow, CORE at end) then M13b (feedback.json families, triggers incl. "End the visit", sheet tool, rows). Decisions (recommendations): typed answers local-only in the session file; only the researcher ends a study visit; order knowledge → opinion → SUS → UEQ-S → exit; SUS says "app"; adaptation assigned by the researcher by default; PT draft texts flagged (validated SUS-PT / UEQ-S PT missing — developer to supply); exit + context wording is the developer's. Unity restarted first (8.2 GB held, 670 MB free).
- 2026-12-05 ~07:00 · M13a committed (b578965): questionnaire engine. CORE green (PlayMode 94/94, EditMode 3206/0). Unity restarted at its start. Missing texts for the developer: SUS-PT (Martins 2015), official UEQ-S PT, final exit + context wording, 5-6 knowledge items for the printed wall. M13b launched (families, resume at boot, End the visit, opinion after a tour outside study, sheet tool, 1.7 + 3.1.6 rows).
- 2026-12-05 ~08:00 · V7b2 committed (f1c7f9a): exact-key self-test masks (510 keys still masked, new rows walked), card self-test bad=0, red Editor Delete, palette swatch grid, stale checks after V7a/V1b, quick answers kept in the conversation (a real older bug). Lab CORE: 14/39 files done (memory, Unity lanes); the rest (31 files + 8o + guide walk) now runs in the background queue, one lock per file, ≥ 3 GB free. Open: test11a [rows] (sticky summary covers ap:look → V7c), test9da flaky under load (test-suite review). V7c (Glass) planning; it builds only after the CORE queue ends.
