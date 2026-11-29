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
  - **Review:** EDITOR_INDEX 2.25.0 written. The rerun is running: the render, test14l, 14m, 14j, 14k, 14g, 8u, 10x and 9x.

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

## Open decisions (for the morning)
- (none yet)
