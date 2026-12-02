# J · Lab readiness per domain, before Unity migrates it (2026-12-02, read-only)

- **Question:** per domain, what the Lab has, how its parts link, what must be improved **in the Lab** before Unity migrates the whole domain.
- **Read:** `lab_src/src/**` (working tree, L2c in progress: lines may drift), `D_lab_features.md` (all), `P_pilot_priorities.md`, `_7.1` §6-§8, §11, `_6.0` (grep), `EditorIndex.json` (later rows), `tests/README.md` (grep), `tests_result.json`.
- **Not done:** no build, no browser, no test run, no Unity. Test states are the files' last recorded results, not re-run.
- **Marks:** **[V]** read by me in source this pass (file:line) · **[D]** taken from `D_lab_features.md` (its file:line), not re-checked.
- **Paths:** relative to `proj_guides/_4.2_TileStories_Lab/lab_src/src/`.
- **Settled facts used:** tests end of January 2027, the developer's printed wall + his Android tablet; phone AND tablet, portrait AND landscape; PT + EN; Azure Ryan · Duarte always; children-ready; Premium/Playful × light/dark by tokens.

## 0 · Verdict in five lines

- Every domain is designed and working in the Lab on **phone portrait**. No domain is missing.
- **The one cross-domain hole is the format:** the Lab itself says landscape and the tablet are "not designed yet" (`screen/device.js:4-5` [V]). Only the card's side sheet, Start, Explore, You have a landscape rule (11 CSS/JS lines in all [V]). This blocks "ready" for every domain against the settled fact.
- **Routes is the strongest domain:** the duration planner exists and **does** use block importance (§3).
- **Live Azure voice for answers already runs in the Lab** on the developer's computer (`services/voice-live.js:31-43` [V]); Unity has no path named for January (§5).
- **Unprompted things have three pacers and about ten unpaced items** (§9): one arbiter is a Lab item for the M2 round.

---

## 1 · App shell (onboarding, You, Settings, action bar, Explore)

**(a) Has**
- Start, first run and later launch (`screen/start.js:1-20` [V]).
- Choose: style, who's exploring, how long, interests; order as an item list; quick icons (mode, language, text size); one page or one question per page (`screen/choose.js:1-22` [V]).
- Profile: `P.profile` {style, mode, lang, audience, length, text, motion, asked, interests, together}; dimensions independent (`core/profile.js:1-22` [V]).
- You: head chips, 3 stats, progress, My list, collection row (`screen/you.js:1-9` [V]).
- Settings: 7 areas as an item list; Look and reading + Sound and motion never off (`phone/settings.js:1-21` [V]).
- Main AR chrome: search, Near, mini-map, action bar as an item list of actions, ✦ in the middle, look cells Style × Mode (`screen/main.js:1-22` [V]).
- Explore: sections ordered per audience (`XP_ORDER`), the no-camera home (`screen/explore.js:1-21` [V]).
- Router: one writer of screen / stop / history / overlays; one action registry `actionDef` (`screen/router.js:1-20` [V]); 23 actions [D].

**(b) Links**
- One profile for scope bar, Choose and Settings (`setProfile`).
- Audience + depth → cards: `scopeShown` + `scopeImp` (`core/scope.js:126,143` [V]), "More about this place" (`world/visit-time.js:27-45` [V]).
- Depth → wall: places by hierarchy rank, +1 prepared level quieter (`world/visit-time.js:11-21` [V]).
- Depth + interests → tours: the planner's fill and the topic routes' rank (§3).
- Audience → guide's talkativeness cell, games shown, Explore order; language → words table + voice set.
- Style / mode → tokens only (`core/theme.js`); bright light as a token state (`world/bright-light.js:1-14` [V]).
- Default: How long and interests are asked **in the tour**, not at Choose (`askLength:"tour"`, `askInterests:"tour"`, `screen/choose.js:18` [V]).

**(c) Gaps**
- Forget is an Editor button, not a visitor control; it leaves 12 keys + 2 stores (`phone/settings.js:33` [V]; list in D §2.2).
- Session id + build not shown in Help and about [D].
- Guardian consent + child assent screens: not in the Lab [D]. Children-ready needs them.
- Permission asks and denied paths (camera, mic, photos): a comment only [D].
- Age band in code: Fun = 7-11, else 12+ (`core/profile.js:8` [V]).
- `audienceNow()` branches 128×, `LAB.wall==="lisbon"` 105× [D]: behaviour in code, not cells.
- No action defines `pin` [D].
- Three recorded reds touch the shell: `test12z` [shell] preview fold; `test13d` [wake], [clock] + an exception; `test15m` click timeout (`tests_result.json`, 1 Dec [V]; tree changed since).

**(d) Formats and styles**
- Styles: verified. `test11y` walks Start, Choose, Settings, You, album in 4 looks × phone portrait + **phone landscape** (`tests/test11y.js:124` [V]); matrix columns for the 4 looks (`world/matrix-scenes.js:20-24` [V]).
- Tablet: `test10e` checks frame size and the card's stops only (`tests/test10e.js:3-33` [V]). No tablet layout exists; "Two columns on a tablet" is a note for Settings (`SCREENS_MAP.md:299` [V]), not code.

**(e) Verdict: needs a Lab round first** (L2d + L2e, extended)
- Visitor Forget / New visitor + the slice table; session id + build in Help.
- Consent print; guardian + assent; the path without consent.
- Camera ask + denied path.
- **Tablet and landscape layout of the shell** (Start, Choose, Main AR chrome, action bar, Explore, You, Settings): prints in 4 formats.
- One arbiter for notices and offers (§9).

---

## 2 · Find

**(a) Has**
- One field on Main AR and Explore; rows as you type; ≤ 5 rows (4 at text L); typo, accents, synonyms (`world/find.js:1-30`, `world/find-plan.js:1-22` [V]).
- Facets: categories (main + 2 Also), interests (topics), 1755 fate, today, **era** (Expert only), section (`world/find.js:31,61-72` [V]).
- Explore sheet with counts per chip; lasting filter pill; markers, pointers and mini-map dim the rest (`findCatOk`, `world/find.js:69-72` [V]).
- Recent (Expert), Near you, Highlights; voice in the field; combobox keys + live region.
- Wall loupe + strip in the popup [D].
- Summary card for an off-screen pick; "Take me there" [D]. Go see it sheet, maps hand-off, Street View, Save for later (`world/geo-way.js:109-130` [D]).

**(b) Links**
- The same finder serves the agent's `find` tool (`agent/tools.js:35-37` [V]).
- Each row carries the ♥ of My list → the visitor's route (`world/find.js:179` [V]).
- A running game hides its answers (`find.hidden`).
- Filters carry to today's city map [D]. The Ask row hands the question to Ask about the view.

**(c) Gaps**
- **No filter by importance / hierarchy level.** Level is a ranking key only (`world/find-plan.js:11-12` [V]). The developer lists "importance levels" as a filter.
- **No "make a route from these results".** A filter result reaches a route only one ♥ at a time. Only Ask (`list_add`) and camera Ask add several at once (`agent/tools.js:42-46`, `world/camera-ask.js:72` [V]).
- Index says Era filter and Voice indicator are `later` (M10) while the code has both [V index + `world/find.js:64-65`].
- Mini-map size / projection / bounds: not in the Lab [D].
- On a Lab wall other than Lisbon the finder is places only (`world/find.js:43` [V]).

**(d) Formats and styles**
- Styles: by tokens; no Find-specific 4-look test found. Formats: none verified. Constellation-like wide layouts do not exist for the popup or the filter sheet.

**(e) Verdict: needs a Lab round first** (L10's Find part)
- Level / importance facet (or decide: Depth already does it).
- "Add all to My list" + "Make a route" on a filter result, with the time panel.
- Index rows for era and voice made `decided`; mini-map bounds.
- Popup, filter sheet and loupe on tablet + landscape.

---

## 3 · Tours, circuits, routes

**(a) Has** (all [V] unless marked)
- **One route record** for tours and circuits: who leads (Azu · You, in order · You, open), stops, lengths (`world/route-plan.js:1-13`).
- **Pre-made:** "A tour of the wall" built from the places with a card, left to right, never stored (`routeFromPlaces`, `:17-21`); written routes in `D.wall.routes`; the story route.
- **Topic routes** `theme:<topic>`: every wall topic with ≥ 3 places with a card; ranked by the visitor's interests; ≤ 3 at the welcome, all in Explore › Tours; author may Hide or Make it mine (`world/route-themes.js:1-36`, `ROUTE_FLEX.theme_min`, `route-plan.js:99-104`).
- **The visitor's own:** My list (`P.favourites`) is the route `mine`; sheet with rows in the planner's order, minutes per row, reorder (drag + Move up/down), "Let the guide order it", Go, "I'll explore them myself" (`world/route-mine.js:1-23`).
- **Take me there** (`take`, one place); **Make it mine**: a pre-made route's stops copied into My list (`route-mine.js:135-136`).
- **Duration:** the time panel on every host (Explore's route rows, My list, the start balloon, the Mini's Stops): Quick · Normal · Deep each with its REAL time; Expert's slider block by block, Fun's "A bit less / A bit more"; the place bar takes a place out or back (`world/time-panel.js:1-24`).
- **During a tour:** the time left refilled over the places to come; "past your time" said once a place, never a cut (`routeRefill`, `routeOverNotice`, `route-plan.js:69-74`).
- **Planner:** Held-Karp ≤ 12 stops, replans at clear moments, starts from where the visitor stands (`ROUTE_FLEX`, `route-plan.js:76-92`).
- Runner second level: link, choices at a stop, skip / later / end here, stops list + jump, resume, stack ≤ 3, crowd, line + beads, ambient offer [D].

**Does the duration math use block importance? Yes.** [V]
- Every told step has `imp` 1-10; a step with none takes its block's (`stepImp` → `scopeImp(item)`, `core/scope.js:126,143`).
- Fill order: importance, then the place's rank (its hierarchy level's Priority), then the visitor's interest value, then route order, then author order (`routeFillOrder`, `route-plan.js:37-38`).
- Every place's importance-1 units first (the minimum), then 2s by place rank, and so on; cutting is the reverse (`route-plan.js:8-12,40-50`).
- A target in seconds picks the nearest notch (`routeNotchFor`, `:50`); levels are references Quick ≤ 3, Normal ≤ 6, Deep all (`ROUTE_LEVELS`, `:26`).
- Frame = entry lines + link lines + walks (`routePlan`, `:62-68`); a Tell me more is its own unit (`:33-34`).

**(b) Links**
- Search rows, On tap's Save, Explore, Go see it, look suggestions' "Keep it", Ask's `list_add` all write My list through `favToggle` (`screen/you.js:14-16`).
- Routes read the guide (tour steps), Stories (story route), Games (rally along a route), Geo (route's end → Go see it), Wall (pointer target, strip).
- Hooks: `routes.visitor`, `routes.auto`, `route.want`, `welcome.routes`, `explore.tourRows`.

**(c) Gaps**
- **The duration cannot change the number of places by itself.** Below the minimum the panel stops and Azu says to leave a place out; the visitor removes places by hand on the place bar (`time-panel.js:11-15` [V]). "I have 20 min, pick the places for me" exists only through Ask (`list_add` with minutes).
- **Detail level is per route, not per place** (one notch for the whole route; no "this place deep, that one quick").
- Topic routes need ≥ 3 places with a card; a category (e.g. architecture as a *category*, not a topic) makes no route. Routes come from topics (interests), filters from categories + topics: two vocabularies.
- A visitor cannot add one place to a running pre-made route except through "Add X?" at a stop's end [D] or by Make it mine then Go.
- Written routes from scratch + a stop's own lines and page: `later`, not in the Lab [D].
- `P.myRoute`, `P.routeTime` escape Forget; reorder has no index row [D].
- Route metrics: only started / ended reach the feedback log (`feedback/feedback.js:84-85` [V]); stop, skip, jump are logged to the guidance log only.
- `mine` pill hidden off the Lisbon wall (`route-mine.js:109` [V]).

**(d) Formats and styles**
- Matrix rows `mx_tour`, `mx_topic`, `mx_story_route`, `mx_mine` × 4 looks, Fun, Expert, Quick, Calm, Reduce Motion, text L (`world/matrix-scenes.js:20-33` + rows [V]). Phone portrait only. No tablet or landscape evidence for the time panel, My list sheet or the strip.

**(e) Verdict: needs a Lab round first** (L10; the model is ready, the gaps are entry points)
- "Fit my time" on any route: the planner drops the lowest-rank places when the target is under the minimum (offer, never silent).
- "Make a route from this filter / category" (one button on the filter result) → My list + the time panel.
- Add / remove a place on a running pre-made route from On tap.
- Decide per-place detail (or record "one level per route").
- Written routes + a stop's own lines; route events into the metrics list.
- Time panel, My list sheet, strip on tablet + landscape.

---

## 4 · Time travel

**(a) Has**
- Axes Years (1147 → today, home c. 1700) and The day; stops with date, name, importance 1-3, what they call; one clock, `setTime` the only writer (`world/time-plan.js:1-17` [V]).
- The sweep between stops; highlights with a zoom ruler (the 1755 event) (`time-plan.js:18-21` [V]).
- Time control: ⌂ As painted, Done or 25 s idle goes home (`TC_RULES`, `world/time-control.js:22` [V]).
- Markers through time (Hide / Ghost / Always); card time chip + condition line; timeline block lit at the wall's year [D].
- Acts c. 1700 → quake → 1758 → today in one scene; offered, never forced; minimum age; rebuilding always follows [D].
- Day dial, day looks, night floor, window glows, "Lit like now", Sun to the minute; time loupe + What changed; year's sounds and the day's beds [D].
- Today: map layers on the wall, pins by state, 3D rise, 1650 plan, today's city screen, "Show me today!" chip [D].
- Games on time: Guess the year, Which came first (matrix rows `mx_guess`, `mx_pairs` [V]).

**(b) Links**
- A tour step's "Go to a time"; a story beat's When moves the clock; Ask's `set_time` and `show_today` tools (`agent/tools.js:17-19` [V]).
- Stops filtered by audience / depth like places.
- The time control gives its place to the city bar and the card (one foot control).
- Postcard postmark reads the wall's time [D].

**(c) Gaps**
- Wall facts in code: Lisbon lat/lon (`SUN_RULES`, `time-plan.js:372` [V]), the 1 November offer (`TIME_OFFERS`, `:390` [V]).
- `later` rows: date offers, quick acts, Sun (index [V]).
- `TC_RULES` has no row; sweep, loupe edge arrow, Fun lever, condition line, model rising: no row [D].
- `D.wall.scenes` has no file home; the index row says `D.wall.onWall` [D].
- 29 `audienceNow()` branches in `world/time-*.js`, 5 `lisbon` literals [V count].
- "A moment on a date": not in the Lab [D].

**(d) Formats and styles**
- Matrix rows `mx_acts`, `mx_day` × 4 looks + "Time moved" column [V]. Phone portrait only. The time control, the zoom ruler and the day dial have no tablet / landscape evidence; L4's pilot cut asks for tablet portrait prints only.

**(e) Verdict: needs a Lab round first** (L4, small)
- Sun, date offers and quick acts to data (`later` → `decided`).
- Rows for `TC_RULES`, the sweep, the condition line.
- A file home for scenes.
- Time control + zoom ruler + day dial + loupe printed in 4 formats.

---

## 5 · The AI guide

**(a) Has**
- Written tour per point; tour from the card (26 per-kind rules); step mood, gesture at a word, On the wall, Go to a time [D].
- **Tour UI, three hosts** [V]:
  - in the card: dock at Compact / Mini / Peek / Full in four Looks (`guide/dock.js:1-27`), teleprompter strip (`guide/teleprompter.js:1-23`), panels' look Light glass / Aurora / Dark (`guide/panel-look.js:1-18`);
  - on the wall: the **tour balloon**, the On tap tag in its Playing state, Bead / Caption / Panel, facing the screen, on a string with leash + spring; ⤢ opens the card at the same step (`world/world-tour.js:1-30`, `world/tour-stage.js:1-12`);
  - without a camera: on the wall photo's rest view.
- Mascot: 5 GLB models, clips, gestures, moods, mouth from visemes, walk, peek, props (`mascot/models.js:1-12`, `mascot/azu3d.js:1-8` [V]).
- Guidance: catalog (3 kinds, 10 groups, 33 items), scheduler with fixed gates + limits (`guidance/scheduler.js:1-18` [V]).
- Ask: Off / Search / AI; text, voice, camera (`world/camera-ask.js`); answers with sources, link cards, Suggest / Confirm chips.
- **Agent tools (11)** with policies Auto / Suggest / Confirm / Off: `search_library`, `find`, `show_links`, `highlight_points`, `open_feature`, `navigate_to`, `list_add`, `start_tour`, `show_how`, `set_time`, `show_today` (`agent/agent.js:2-5`, `agent/tools.js:8-20` [V]).

**Model / provider calls today** [V]
- Ask: `window.claude` sample (published Lab) · Gemini `streamGenerateContent` (`gemini-flash-lite-latest`) · Anthropic Messages (`claude-haiku-5-5`), with this computer's key (`agent/agent.js:1-3,13-17,45,59`). Limits 400 tokens, 3 steps, 12 s, 40 a session.
- Live voice: Azure Speech SDK for the browser (`speakSsmlAsync`, visemes + word boundaries) and ElevenLabs `/with-timestamps` (`services/voice-live.js:5,15-17,31-43`).
- Speech input: the **browser's** `SpeechRecognition` (`guide/dock.js:236`, `guide/tour.js:183`). No Azure STT.
- Keys: `keys.local.js` (git-ignored) or `localStorage lab.agentKeys`; the published Lab has none (`agent/agent.js:7,24-25`).

**Voice pipeline today** [V]
- Recorded lines: voicebench renders sets (Ryan · Duarte, Sonia · Raquel, ElevenLabs); a line is found by FNV-1a of `lang|text` (`services/voice.js:94-101`; `core/media.js:81-89`).
- Resolver, pure: a **line** = recorded › live › device (or silent); an **answer** = live › recorded › device, never silent (`services/voice.js:45`).
- Live is on only with a key, a voice, a network and **not in the published Lab** (`services/voice.js:39-41`). Default live voices `en-GB-RyanNeural`, `pt-PT-DuarteNeural` (`:23`).
- So: **live answers already speak with Ryan / Duarte on the developer's computer.** The whole sentence is synthesised, then played (no streaming); time measured in `LV.last.ms`; last 4 renders cached in memory (`services/voice-live.js:58-66`).
- A failed live line hands on to the next source and says why (`lvHandOn`, `:56`).

**Unity path for live answers in the Azure voice** (proposal; no Lab change needed for the design, one Lab item to measure)
- Azure Speech **REST** `…tts.speech.microsoft.com/cognitiveservices/v1`, SSML, the voice of the wall's language, MP3 or raw PCM, read as a stream (`UnityWebRequest` + a download handler feeding an `AudioClip`). Lighter than the Speech SDK's native plugin; the SDK only if viseme curves are wanted live (the Lab uses them for the mouth).
- Latency: split the model's stream at sentence ends, synthesise sentence 1 while the rest arrives, queue the clips. Budget to hold: the plan's own "first token by 2.5 s" (`_6.0:240`); measure the Lab's `LV.last.ms` for 1-sentence answers before fixing a number.
- Cache: on disk, key = the voice sets' key (hash of language + voice + text): a repeated answer and every "live" bounded line (years, counts) is free the second time. Lab: 4 in memory.
- Fallback ladder stays the Lab's: live › recorded › device, with "no network" → device and the reason shown.
- Mouth: word boundaries → the letter mouth (the Lab's ElevenLabs path, `LV_CH`) when no viseme stream.
- **Key, tablet now:** not in the build, not in git, not in logs. A local file pushed over adb to `persistentDataPath` on the one study tablet (the Lab's `keys.local.js` pattern); Ask + live voice Off when the file is absent.
- **Key, February:** the token Worker the Lab already names (`services/voice-live.js:4`): the app asks for a 10-minute Azure token (and the Ask call goes through the same proxy), rate-limited per session.
- Speech input: Azure STT (same resource) or Android's recogniser: undecided, not in the Lab.

**(b) Links**
- Every line and answer goes through `say()`; one resolver.
- The tour reads the card's blocks, the lens, the wall's time, Wall Life; routes chain tours; games use the insistence ladder.
- Guidance, in-tour asks and offers: §9.

**(c) Gaps**
- **Ask's corpus is the open point's only**, and its base rows are the demo point's texts in code (`guide/ask.js:3-12` [V]; other points through `autotour.js:439`). No wall-wide knowledge.
- 89 `D.guide.*` keys under about 12 rows; `ga*` keys on the wrong row [D].
- Seasonal looks, portrait peek, coach mark, ✦ menu groups: `later` [D + index].
- Music bed: in the Lab, absent from the plan [D].
- Live voice has no Lab row beyond the DEV model row [D]; no latency number recorded.
- `test9x` [voice] red until the hunt's new lines are rendered (`tests/README.md:1034` [V]).
- Guide in floating panels: §5.1.

**(d) Formats and styles**
- Dock Looks × heights × themes captured by a test (`tests/README.md:152` [V]); panels' contrast by arithmetic (`test9z`). Landscape: one check that the tour starts with its dock in every device (`tests/README.md:341-342` [V]). No tablet layout of the dock, balloon or Ask.

**(e) Verdict: needs a Lab round first** (L5)
- Live voice as a designed feature: its row (Off · Azure), the "thinking → speaking" state, the latency measured, the cache rule, the offline form.
- Ask over the whole wall (corpus from every place), children's prompt + refusal lines.
- Rows split (one per key); music bed; speech input decided.
- Guide hosted in floating panels (§5.1).
- Dock, balloon, Ask thread on tablet + landscape.

### 5.1 · On tap: floating panels and the guide inside them (the Architect's addition 1)

**What the composer has for depth today** [V]
- 12 part registries; `Layers` = Single · Fan-out · Constellation (`world/on-tap-compose.js:27-33`). 12 recipes; "Fan-out (Floating panels)" (`:101`).
- Depth is **one token for the whole float**: `--ts-depth-panel` cm (Flat 0 · Layered 4 · Deep 8), lean toward the phone (`--ts-lean`, max 25°), a contact shadow, the hinge past 30° (`world/on-tap.js:266-275`; `core/theme.js:111`).
- The arch picture sits recessed behind its window and shifts (the only per-piece parallax left).
- **Fan-out and Constellation plates have no depth of their own in the Lab:** they are flat CSS (overlap, 1-2° rotation, a shadow; `world/on-tap-compose.css:98-111`). Their "1, 3.4 and 5.8 cm" exists only as the Unity note text (`on-tap-compose.js:32`).
- **Removed by L2c (working tree vs HEAD):** `tapLift` (per-part `on_wall` + `depth_cm`, moved by `camLift`'s parallax) and the `.tap-needle` tying a lifted part to its place (git diff of `world/on-tap.js` [V]).
- Still alive: `camLift` itself (`world/camera.js:24`) and `whLift` for Wall Life's depth layers (`world/wall-hosts.js:160-164`): the parallax maths was not lost.
- Constellation needs 600 pt (a tablet or a turned phone): the one part already written for the tablet (`:33`).

**What a "Lift / depth" part needs** (Lab items)
- A 13th registry `lift`: None · Whole panel (today's token) · **Layered** (each plate its own cm) · **Around the place** (plates at set offsets left / right / above, each its cm).
- Per-plate fields: `depth_cm`, offset, the tie (none · needle · string); `needs`: `layers` ≠ single; cost medium / heavy; fallback Whole panel.
- Drawing: per plate `camLift` (put back, per plate instead of per look), the needle / string per plate, one contact shadow per plate.
- Rules to decide: ≈ 10 cm cap; plates never cover the place; tap targets stay under the finger (the idle's cap is 4 pt, `TAP_DECL.idle_max_pt`); Reduce Motion = no parallax; the spot solver for several boxes.
- Unity path to name per option: one World Space `UIDocument` per plate at its z, `LeanToCameraRule`, sorting by depth; the frame cost of 3-4 world panels on the tablet (a device check).

**Where the guide's text and voice UI lives today** [V]
- Card: the dock (4 heights, 4 Looks), the teleprompter strip, the mascot's bubble.
- Wall: **the tour balloon is already a floating panel**: it is the On tap tag in its Playing state, facing the screen, on a string (`world/world-tour.js:4-9`). Caption = two lines read along; Panel = the block's compact form, ≤ 60 % of the screen; Bead when the wall acts.
- Ask's answer: the dock's conversation at Peek / Full, or the answer card; never in the balloon.

**To host the guide in floating panels** (Lab items)
- The balloon reads the composer: its body, lift and layers from the place's recipe (today it uses the tag's panel kind only).
- A layered tour: plate 1 the words (read-along), plate 2 the block's compact form or its picture, plate 3 the controls (pause, back, ⤢); each at its depth.
- Ask in the panel: question chips + the answer's first lines + link cards as plates; the mic on the controls plate; "open the full thread" → the dock.
- Rules: text ≥ 4.5:1 on the real wall pixels (plates opaque, bright-light state); text L → the teleprompter (today's rule, `wtWordsInBalloon`); one panel set at a time (On tap's and the tour's are the same object).
- Size: one L round, or M + M (lift part, then the guide in it).

---

## 6 · Feedback and the study

**(a) Has** [V]
- Consent: once a visit, after Start; Yes / No thanks / More; privacy sheet with the switch; nothing measured before Yes (`feedback/feedback.js:7-11,43-66`).
- Anonymous id + session `s-<time>` (`:69`); variants per experiment (presence, Depth, style), hashed from the id (`:21-22,70`).
- One event schema, 15 fields, 6 kinds (`feedback/feedback-plan.js:14-17`).
- **13 emit sites:** consent · card opened · route open / complete / time · scene open / complete · keepsake · learn more · stars · SUS · UEQ-S pragmatic + hedonic · error (`feedback/feedback.js:71,83-89`; `feedback-content.js:33`; `feedback-opinion.js:35-45`).
- Opinion: five stars in What next?, once a visit, never a pop-up (`feedback/feedback-opinion.js:1-16`).
- Study mode: SUS (10) + UEQ-S (8) in the app, scores as events, one CSV row a visitor (`feedback-plan.js:18-30`; `feedback.js:40`).
- Corrections / Add something as a readable message.
- Where it goes in the Lab: nowhere; `LAB.outbox` in memory, shown in the Editor's log, export JSON / CSV (`feedback.js:32-40`).

**(b) Links**
- Events ride the domains' own emits (`card.opened`, `route.started`, `scene.play`, `capture.made`).
- Offline: sends wait and go on `net.back` (`:36`).
- Experiments write the profile (`setProfile(...,"experiment")`).

**(c) Gaps against the thesis** (`P_pilot_priorities.md` §1, §5; `_7.1` §7, §11)
- **RQ3 needs dwell per card, tour start / step / skip / end, search used, time changed: none is emitted.** Card has open only, no close. No tour event at all (the guide's tour is not a route).
- **RQ1 needs AR session states + localise time: no event.** RQ2 needs frame time + thermal: none.
- No session start / end event; the profile rides every event's base (aud, look, len, lang: `feedback.js:79`) but a mid-visit change is not an event.
- **Session id is not readable and not shown** (P §5: short, readable, on each paper form).
- Outbox is memory only; P §5 wants one JSON-lines file per session + adb export.
- No New visitor action for the researcher; no condition switch (adaptation on / off); no researcher mark; no study lock.
- `_7.1` §11: questionnaires **on paper, not in the app**. The Lab's in-app SUS / UEQ-S contradict it for the January tests (keep as M13's study mode, Off).
- PT SUS / UEQ-S wording is a draft until the validated versions are put in (`feedback-plan.js:18-19`).
- Delete a session by id: not in the Lab [D]. `P.fb` escapes Forget [D].

**(d) Formats and styles**
- Consent and privacy use the shared panel component (tokens). No 4-look or tablet evidence found for the consent sheet, the opinion sheet or the questionnaires.

**(e) Verdict: needs a Lab round first** (two parts)
- **With M2 (L2d/L2e): the instruments.** The event list v1 with every RQ's events declared per domain; readable session id shown in Help; session start / end; New visitor; the file form of the outbox; the condition switch + researcher mark + study lock on the preview bar.
- **With M13 (L13): the rest.** Validated PT wording, delete a session, the questionnaires' tablet layout.

---

## 7 · Offline, weak Wi-Fi, packs, downloads

**(a) Has** [V]
- Network states (live / slow / none) from the preview bar; one rule read by every feature (`services/network.js:1-16`).
- Offline forms registry: one record per feature with its form on mobile / slow / offline (`services/offline.js:1-14`); 8 forms: send, links, ask, tour, you, pack, voice, wall [D].
- Notice: a banner then a mark, or a mark only; "Back online" with the sent count; a slow network waits 6 s then takes the offline form (`network.js:11-14`).
- Ask → the offline reading; live voice → the phone's voice; messages + metrics wait in the outbox.
- Packs: Essential (in the app) · Full (the visit pack) · Showcase (streams); budgets in MB; Wi-Fi rule; the offer once after consent; Settings › Downloads with states none / waiting / loading / done / Remove (`services/packs.js:1-14`).
- Card's offline state; the publish gate for pack contents [D].

**(b) Links**
- `netForm` is read by Ask, voice, feedback, learn more, packs.
- The pack offer sits in the system notice dock (`services/packs.js:38`).

**(c) Gaps**
- "Designed to 80 %" by its own header (`services/packs.js:1`).
- The download itself is simulated; no real sizes, no resume, no "storage full".
- Battery saver, audio interruption by a call: not in the Lab [D].
- `P.packs` escapes Forget (correct for packs; say it) [D].
- With live Azure voice wanted, "voice offline = the phone's voice" is the weak-Wi-Fi experience at the wall: the January tablet needs every tour line recorded and answers' fallback decided.

**(d) Formats and styles**
- Console scene `net_forms` walks each screen offline (`services/offline.js:7` [V]). No 4-format evidence for the notice dock or Downloads.

**(e) Verdict: ready to migrate for M2a** (rules + registry + notice), with three Lab items folded into the M2 round: storage full + resume states, the notice dock on tablet / landscape, the weak-Wi-Fi form of live voice.

---

## 8 · Cross-domain: formats, languages, styles

**Formats**
- Four frames exist: phone 390×844, tablet 820×1180, each turned (`screen/device.js:7-11` [V]).
- **Designed for landscape:** the card as a right side sheet (`card/card-base.css:7-13`), Start / You / album / Explore full width (`screen/start.css:14-15`, `screen/screen.css:27-28`, `screen/you.css:5`), the sheet's stops (`phone/sheet.js:3`), the hero height (`card/hero.js:14`) [V]. Nothing else.
- **Designed for tablet:** nothing but the `.tablet` class and a 1.2× unit note. Constellation is the only part that asks for width.
- Tests: `test10e` (frames, stops), `test11y` (shell screens, phone portrait + landscape × 4 looks), one [land] check for the tour's dock [V]. The capture matrix has no device column (`world/matrix-scenes.js:20-34` [V]).
- Index: "Formats · the tablet layout" = `later`, M15 [V].
- **Not designed in either wide format:** Main AR chrome, On tap, the time control, the dock + balloon, Find popup + filter sheet, the route sheets, games, capture, consent, Settings.

**Languages**
- Words table: 2057 keys, 2056 with EN and 2056 with PT (`ui_words.csv` [V count]).
- No language literal outside the language service (structure check counts 0, `services/language.js:1-7` [V]).
- Content: one demo point (the Ribeira palace) fully written; Ask's base corpus EN + PT in code.
- Voice: sets cover the registry's lines; `test9x` [voice] red for the hunt's new lines.
- SUS / UEQ-S PT = draft.

**Styles**
- 4 cells by tokens; design cells Style × Mode per row (`scopeDeclare(...,"design")`); matrix covers 16 flows × 4 looks; contrast walk on sunlit / shaded stress walls (`components/ds-scenes.js`, `world/bright-light.js:10-12` [V]).
- Open: the album is gated by Style (D G14); the guide's panels have their own look option beside the theme.

**Verdict: needs Lab work in every round**, not one late round: each round below carries "its screens in 4 formats".

---

## 9 · Unprompted things: every notice and offer, and how each is paced today (the Architect's addition 2)

**Pacers that exist** [V]
- **P1 · the system notice dock:** `sysNotice(owner, where, html)`; one dock per edge; stacking order `SYS_ORDER = net, net-say, main, pack` (`components/messages.js:36-42`). Order only, no timing.
- **P2 · the guidance scheduler:** fixed gates (one at a time, never over a sentence, quiet while a system state shows, a panel open, phone moving 0.7 s, touch 0.8 s, card's first 1.5 s) + limits (Talkativeness cell, ×2 after 3 ignored up to ×4, group caps, 5 min rest) (`guidance/scheduler.js:4-18,29`).
- **P3 · `OFFER_PACE`:** gap 8 / 4 min or Off; nothing but ambient in the first 3 min; 2 min after a Solemn scene; ≤ 3 asks a visit; 3 Not nows end suggestions; 2 ignored double the gap; fold after 8 s; order ask › ambient › look; a show once a visit, 10 min from another show or scene (`world/suggest-plan.js:49-66`).
- Cross-checks by hand: `askFree` / `ambFree` look at the guidance bubble, an open answer, a tour, On tap (`world/tour-asks.js:61`, `world/route-ambient.js:19`); `answerOpen()` holds every offer (`guide/ask.js:22-25`).

| # | Thing | Kind | Owner (file:line) | Paced today by |
|---|---|---|---|---|
| 1 | Network banner, then a mark; "Back online · n sent" | notice | `services/network.js:55` | P1; once per drop |
| 2 | Azu's line when a feature goes offline / slow | notice | `services/network.js:57` | P1 + own timer; once per feature |
| 3 | "Point your phone at the tiles" (wall out of view) | notice | `screen/main.js:58-60` | P1; state-driven |
| 4 | Flat wall mark (no AR) | notice | `screen/main.js:58` | P1; state-driven |
| 5 | The 7 AR session states | notice | not in the Lab (L3) | — |
| 6 | "A step back" (too close) | notice (safety) | `world/standing-spots.js:9-12` | state-driven, fixed; hidden by the show's spot guide |
| 7 | "Stand by the bench…" | notice | `world/standing-spots.js:5-8` | once a spot a visit; `hold_s` |
| 8 | Bright light | silent state | `world/bright-light.js:13` | threshold |
| 9 | "No voice" captions-only | notice | `guide/readalong.js:3-6` | after 1.5 s |
| 10 | Live voice failed, handed on | notice | `services/voice-live.js:56` | per failure |
| 11 | Card states (loading, wall not found, empty, offline) | notice | `card/states.js` [D] | state-driven |
| 12 | Look back at the wall; "You can lower the phone" (45 s) | notice | `world/world-tour.js:37`, `look-away.js` | own timers |
| 13 | "Past your time", once a place | notice | `world/route-plan.js:74` | own; at a place's end |
| 14 | Crowd: Another first · On the picture · Wait | notice + choice | `world/route-crowd.js` [D] | own (`blocked_s` 180) |
| 15 | Consent | ask | `feedback/feedback.js:43-44` | once, after Start |
| 16 | Pack offer "Take the visit with you?" | offer | `services/packs.js:38` | P1; once, after consent, on Wi-Fi |
| 17 | Guidance tips, card cues, seasonal lines, Fun moments | offer | `guidance/scheduler.js` | P2 |
| 18 | In-tour asks (interests, quiz, together, captions) | ask | `world/tour-asks.js:56-66` | P3 `ask`; 1 s poll when free |
| 19 | Ambient offer (a place held 12 s) | offer | `world/route-ambient.js:16-21` | P3 `ambient` (may come at once) |
| 20 | Look suggestion (Take me there · Keep it · Not now · Not this kind) | offer | `world/suggest-moments.js:74-94` | P3 `look` |
| 21 | Story offer | offer | `world/story-show.js:288-292` | P3, counted as `ambient` |
| 22 | Time-of-day / date offer (dusk, 1 November) | offer | `world/time-day.js:129-149` | P3 `ambient` + own pause |
| 23 | The show as a tour's finale | offer | `world/wall-show.js:40,84` | P3 `show` |
| 24 | The quake scene (Show me · Just tell me) | offer | `world/wall-scene.js` [D] | counts in P3's `lastBig`; offered by the step |
| 25 | "Add X? · about N min" at a stop's end | offer | `world/suggest-moments.js:53-65` [D] | at a stop's end; another stop first |
| 26 | Resume a held route (8 s) | offer | `world/route-resume.js` [D] | own (`offer_s` 8) |
| 27 | The welcome's doors (≤ 3 routes) | offer | `world/route-themes.js:38-40` | once, at the start |
| 28 | Story weave teasers (≤ 2), callback | offer | `world/story-weave.js` [D] | own cap |
| 29 | Hint ladder in a hunt; the insistence ladder on a Request step | prompt | `world/wall-hunt.js:13-15`, `mascot/attention.js` [D] | own ladders |
| 30 | "Show me today!" chip; Go see it at a route's end | offer | `world/map-layers.js:62-69`, `geo-way.js:193` [D] | state-driven |
| 31 | "The city grows" / first lost place, once | remark | `world/time-wall.js:11` [D] | once |
| 32 | A new stamp named aloud (Fun) | remark | `screen/album.js:136` [D] | once the mascot is quiet |
| 33 | Opinion "How was your visit?" | ask | `feedback/feedback-opinion.js:16` | once a visit, a row in What next? |
| 34 | Tell me more; What next? | offer | `guide/tell-more.js`, `tour-end.js` [D] | at a step's / tour's end |

**What one arbiter must add** (Lab items; `_6.0:21` already names `OfferPaceRule` + `OfferRegistry` for M2a)
- One registry record per row above: kind (notice · safety · ask · offer · remark), priority, once-a-visit, gap, fold, what it yields to.
- One order across classes: safety › system notice › the visitor's own answer open › ask › offer › remark.
- P2 and P3 merged: today a guidance tip and a look suggestion pace apart and only avoid each other by `G.gd.cur`.
- Rows 6-14, 16, 25-32 pace themselves: each becomes a client (or is declared "state-driven, never queued").
- A notice never covers an offer's buttons and an offer never opens over a notice: one dock, one slot for offers.
- The Editor's "Why not now?" (guidance has it) for every kind.
- Events: shown / taken / not now / ignored per kind (the study wants "features found unprompted").

---

## 10 · Lab rounds needed before Unity (in Unity's order)

| Round | For | Items | Size |
|---|---|---|---|
| **L2d / L2e** shell | M2 | Visitor Forget + New visitor + slice table · readable session id + build in Help · consent print, guardian + assent, the path without consent · camera ask + denied path · **the arbiter**: one registry for the 34 rows of §9, P2 + P3 merged · **the event list v1** (session, profile change, card open / close + dwell, tour, route, time, search, AR states, frame time) · the outbox as a session file · study tools on the preview bar (condition switch, mark, lock) · packs: storage full + resume · **shell screens in 4 formats** | L |
| **L3** wall | M3 | The 7 AR session states (not in the Lab) · flat wall row · **On tap `lift` part**: per-plate depth, around the place, needle / string, ≈ 10 cm cap, spot solver for several boxes (§5.1) · Fan-out / Constellation plates drawn at their depths · On tap + chrome in 4 formats | L |
| **L4** time | M4 | Sun, date offers, quick acts to data · rows for `TC_RULES`, the sweep, the condition line · a home for scenes · time control, zoom ruler, day dial, loupe in 4 formats | M |
| **L5** guide | M5 | **Live voice designed** (row, states, latency measured, cache, weak-Wi-Fi form) · speech input decided · Ask over the whole wall + children's lines · **the guide hosted in floating panels** (tour balloon on the composer; Ask in a panel) · rows split one per key · music bed · dock, balloon, Ask in 4 formats | L |
| **L10** routes + Find | M10 | "Fit my time" drops places by rank (offered) · a route from a filter / category · add / remove a place on a running route · per-place detail decided · level / importance facet (or recorded as Depth's job) · written routes + a stop's own lines · era + voice rows `decided` · mini-map bounds · route events · sheets, popup, strip in 4 formats | M |
| **L13** feedback | M13 | Validated PT SUS / UEQ-S · delete a session · questionnaires kept Off for the January tests (paper) · consent, opinion, questionnaires in 4 formats | S |

- Offline / packs: no round of its own; its three items sit in L2d / L2e.
- Every round keeps the plan's standing items (audience / depth branches to cells, literals to data, `data` keys made true).

---

## 11 · Where the plan or the reviews contradict the Lab or the settled facts

| Says | Where | Against |
|---|---|---|
| "no tablet layout before M15"; tablet = the centred phone layout; L15 owns the 4 formats | `_6.0:240,267,307,410`; P §7 q4 | Settled: phone AND tablet, portrait AND landscape, at the January tests. The Lab has neither layout (`screen/device.js:4-5`). |
| Thin slices per block to the pilot; M6-M13 not at the pilot | `_6.0:201,221-224,264-267`; P §3 | The brief: Unity migrates whole domains from the Lab. |
| Pilot sessions 18-24 January | `_6.0:4,209`; P title | Settled: end of January 2027. |
| "the developer's one Android tablet … everything inside the build" | `_6.0:4` | Settled: data pulled wirelessly; live Azure voice needs a network at the wall. |
| "no clip → silent with the words shown, then the device voice"; speech for answers behind the proxy in M15 | `_6.0:171,240`; D G9 | The developer wants live answers in the Azure voice. The Lab already does it (`services/voice.js:45`, `voice-live.js:31-43`). |
| Ask off in study sessions | P §3; `_6.0:267` | Ask + its 11 tools are designed and working; a decision, not a Lab gap. |
| Routes after the pilot: "the thesis's circuit is absent" | P §2 | The Lab's routes are the most complete domain (planner, time panel, My list, topic routes). |
| Questionnaires on paper | `_7.1` §11; `_6.0:337` | The Lab builds SUS + UEQ-S in the app (`feedback-opinion.js`); keep as M13's study mode, Off in January. |
| "9 recipes" | `_6.0` (D G14) | 12 in code (`world/on-tap-compose.js:97-110`). |
| "Floating panels" = a lifted look with a needle | older On tap docs | L2c removed `tapLift` + the needle; Fan-out's depths are text only. The developer now wants lift back, per piece. |
| Era filter, Voice indicator = `later` (M10) | `EditorIndex.json` | Both in code (`world/find.js:64-65,228-247`). |
| Metrics "13 emit sites" cover card, route, scene, keepsake | D §1.10 | True, and none covers the tour, dwell, search, time or AR states (RQ1-RQ3). |
| D marks the visit-time panel "covered" under M10 | D §1.2, §1.5 | True; the report did not say the fill uses block importance and place rank: it does (`route-plan.js:37-50`, `core/scope.js:143`). |
| "Album shown by Audience" | `_6.0` (D G14) | Gated by Style in the Lab [D]. |
