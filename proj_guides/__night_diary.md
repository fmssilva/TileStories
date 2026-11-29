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
- **The map brief is drafted:** `scratchpad/brief_map.md` ("80 % · The map": `_4.10`'s P10.M3 + P10.M4).
  - It covers You are here, the arrow (only once the facing is Verified), Go see it with Save it for later, the card's real Today Map, the Today's city screen, and the Baixa rising from the painter's eye.
  - **All $0:** a Blender 5.2 draft from OSM footprints, plus static maps drawn by us from the OSM data. No tiles in bulk, no keys, nothing paid.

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

## Open decisions (for the morning)
- (none yet)
