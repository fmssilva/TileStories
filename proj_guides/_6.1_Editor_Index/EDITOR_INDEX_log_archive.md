# EDITOR_INDEX.md, the old text (archived 2026-11-30)

This is the POI Editor index as it stood at version 2.38.0, before it was rewritten as version 0 (`_6.0_Unity_Implementation_Plan.md` §7 and §9; `_6.0_Unity_Plan_Inputs/editor.md` P1). Everything below the line is the old file, byte for byte: the version log v2.38.0 back to v2, §0-§10 with the ownership rule, E1-E8, the glossary, the decision tree, the old §4 tables, the inventory, the decisions D1-D31 and D-S1-D-S7, and the verification. Read it for history and for the reasons behind a home; the current tree is `_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` and its data `EditorIndex.json` (this folder).

---

# The TileStories Editor index (version 2.38.0, edit in place, 2026-11-30)

The map of the merged TileStories Editor: every tab, section and row, with one home each.
Use it before you add anything to the Editor. Each thing has exactly one home. Every other place shows it as a reference with "Edit ›".

**Version 2.38.0** (2026-11-30) records the decision pass, step 0 (the notes round's answers, call 229). No node is added or moved; one
row is removed on 2.6, one block kind is added on 4.3 and 3.3.7:
- **2.6 Select, Filter & Search › Today's city · Pins** (By today's state · By fate, `D.app.main.minimap.pins`) is **removed**: Today's
  city's pins and list carry the wall's one condition scale (Marker Config › 2.4 › Condition: each step's badge and colour, as on the wall's
  markers), with its legend drawn from that scale. Nothing to pick: a place's state has one look, edited on 2.4.
- **4.3 Blocks** gains the kind **Learn more** (`learn_more`, family Visit, from the registry): its foldout's Look (Rows · Chips) and its
  Label row. It reads the place's `learnMore` (3.3.7 › Learn more: one home for the links); a card holding the block keeps its foot's links
  out; a place with no link leaves it out. Unity `LearnMoreBlockView` (PROPOSED).
- **3.3.7 Card › The blocks › + Add block** offers every kind but the Header (the first 12 only before; Learn more among the new ones).

**Version 2.37.0** (2026-11-30) records round The developer's notes: Feedback, session roles and the small adds (calls 225, 226;
`_4.11` §8.13). **One node is added: 1.7 Feedback** (the App tab's first line names it); rows are added on 1.3, 2.3, 2.6, 3.1, 3.3.7,
6.0 and 6.2:
- **1.7 Feedback** (new, [D], `D.app.feedback`, its part `ap:feedback`): Where messages go (the form service's name), Suggest a correction ·
  Add something, Ask for an opinion (At a tour's or a route's end · At a route's end only · Never), Study mode (Off) with SUS and UEQ-S and
  the experiments (an accordion: How places show, The visit length, The style; each Off · On), Automatic metrics (On, after consent · Off),
  the event's fields (read only), the consent's words (Aa), the live log (LAB ONLY: the outbox, Export JSON, the sheet's CSV). Unity
  `FeedbackSettings`, `FeedbackOutbox`, `ConsentView`, `ExperimentRule`, `MetricsLogger`.
- **3.3.7 Card** gains **Learn more** (`pl:learnmore`: one row family, an accordion of the place's links, each Kind, its words, its
  address, Remove; + Add a link). Data `place.learnMore[]` {kind, title, url}.
- **1.3 Screens › Capture and share** gains **The postcard as a story** (`ap:capstory`: On · Off, its stickers and its brushes read only)
  and **A short clip** (`ap:clip`: On · Off). Data `D.app.capture.story`, `.clip`.
- **2.3 Labels and tags** gains **Numbers on the places** (Off · On, `D.wall.labelNumbers`). **2.6 Select, Filter & Search** gains
  **Today's city · Pins** (By today's state · By fate, `D.app.main.minimap.pins`; removed in 2.38.0) and **Markers by the visit's topic**
  (On · Off, `D.wall.topicRank`).
- **3.1 The wall › On the wall** gains **Caption anchors** (`wall:captions`: an accordion, each caption's place and spot; the Lab's two are
  stand-ins) and **Under the river (Fun)** (On · Off, `D.wall.underRiver`).
- **6.0 › Shared play** gains **Roles** (Off · A guide and followers, `D.app.shared.roles`). **6.2 Games** gains **The month's
  challenge** (`exp:challenge`: On · Off, its words, its goal and how many, From, To, its prize, Today's code at the desk, Try; data
  `D.wall.challenge`).

**Version 2.36.0** (2026-11-30) records round 80 → 100 % · The map, part 3 (calls 178, 222, 223; `_4.11` §8.3). No node moved; rows
are added on 3.1 and 3.3.1, one look and one use on 5.2 and 3.1:
- **3.1 › Tracking › Georeference › a control point** gains **Pick on the map**: today's map of the section (the static map
  `map_city_lab`) with the pins (the places' spots today, the other points); a click picks its map spot, snapped to a building's corner
  or a street's line (Alt: free), the arrows nudge it a metre (Shift: 10 m); one Undo step a pick or a burst. On the Lab's wall a
  pressed handle is selected and the arrows nudge its mark (Shift: 10 units). Unity `GeoMapPicker`, `GeoSnap`.
- **3.1 › Tracking › Georeference** gains **Proposals** (a foldout, in place): Wikidata's items by a place's or a point's name (a new
  point, or a link to a point with no Wikidata id) and the point proposer's (the painting's two ends and its river line every
  quarter, paired with today's shore), each **Accept · Refuse** in one click; a refused one is kept (`D.wall.geo.refused`). Unity
  `WikidataProposer`, `PointProposer`. Two passive rows: **The sections** (each section's scale along the river and its eye; the fit is
  one straight stretch a section, joined: the 22 m panel's piecewise scale) and **The old plans** (each old plan's points, fit and the
  part of the painting it reaches).
- **3.3.1 › What it is › Today › Where it stands today** gains **Pick on the map** (beside Pick on the wall): the same picker, its spot
  the author's.
- **3.1 › Questions › a Where today question** gains **Its spots** (an accordion: each spot's name in every language and its picker) and
  **+ Add a spot** (M16: a click on the map adds a spot named after the nearest named place of the open map data).
- **5.2 Media looks › Map layer looks** gains the look **An old plan, draped** (`ml_oldmap`, form Drape: opacity, a fade; When Today) and
  **3.1 › On the wall** its use **Tinoco's plan of 1650, draped** (cue Button): Today's city's bar shows **1650 plan** to Expert only
  (Fun never: a fixed rule, M8's profiles). Its record `tinoco_1650` (Library › All media) holds the plan's own control points. Unity
  `MapLayerView`'s Drape kind.
- No row, code: on the wall with Today's city on, a word never sits under the phone's chrome (the city bar, the pointers, the badge, You
  are here, the guide); a spot's words take one line, then the short form, else wait for focus; the edge arrow's words sit by the arrow
  and You are here makes room (call 223).

**Version 2.35.0** (2026-11-30) records round 80 → 100 % · The map, part 2 (calls 178, 219, 220; `_4.11` §8.3, §8.2's S1). No node
moved; rows are added on 3.1 and 5.2, and one place's today changes:
- **3.1 › The wall's time › The day** gains **the day's beds**: per Day stop with a bed (Dawn: Dawn birds; Night: The night watchman)
  **its sound** (None · a sound record of role bed) and **its volume**; the night's now and then (the watchman's steps, then his hand
  bell, every 40 to 75 s) is a fixed rule, said in the row's help. Data `D.wall.daySounds[]` (stop, name, clip, vol, cap, now). Unity
  `SectionAudio`'s day bed (a TimeTag of kind Day) and its one-shots.
- **5.2 Media looks › Map layer looks › a look** gains **Chalk lines** (Off · For Fun · Always; Today's streets and Today's shore: For
  Fun): the lines drawn as chalk over their casing, no glow. Data `D.effects.looks[].o.chalk`. Unity `MapLayerView`'s chalk ribbon.
- **3.1 › Questions** (data, the bank): two more questions of the kind Where today (the Santa Catarina lookout; the Igreja de São Paulo);
  the warmer ladder and Expert's drag are code (fixed rules, no row).
- No row, data only: **3.3.1 › Today** of the Ribeira Palace is the Praça do Comércio (Wikidata Q999002's spot, past the Lab painting's
  east end); the wall shows such a spot at the painting's edge with an arrow and its distance (a fixed rule, call 220).
- Today's city's profiles (Expert's street names and scale bar, Fun's big names, the filters, Calm's cut) are code over 2.6's
  Today's city row (no new row).

**Version 2.34.0** (2026-11-30) records round 80 → 100 % · The map and the card's today (calls 178, 216, 217; `_4.11` §8.3, §8.4). No
node moved; rows are added on 5.2, 3.1 and 3.3.8, one tool on 7.5, and one data home is folded into its row:
- **5.2 Media looks › Carousel › a look** gains **Order** (As listed · By date): By date puts the pictures in the order of what each
  depicts (5.1 › Depicts; the undated last) with a band of their years under them, and the viewer turns in the same order. It replaces
  the data-only `D.app.galleryOrder` (one home: the look). Data `D.blocks.styles.carousel[].o.gorder`. Unity `CarouselElement.order`.
- **3.1 › Tracking › Georeference** gains **All of Lisbon around you** (On · Off): with Today's city on the wall and Facing verified On,
  the wall's main places at the screen's edge, each where its arrow points (never at Calm nor at text L). Data `D.wall.geo.ring`. Unity
  `WallGeoreference.ring`, drawn by `DirectionBadgeView`.
- **3.3.8 Guide script › a step › On the wall** gains the pick **Today: where it stands (Today's city)** (offered when the place has a
  spot today): the step shows the place's spot today, the places' layer alone, and it goes with the step. Unity `StepWorldUse.today`.
- **7.5 Ask's tools** gains **show_today** (Auto): "where is the palace today?" draws its spot today on the wall and says how far.
- No row, data only: the card's **Today Map** reads its place's name and spot from **3.3.1 › Today** (its own place and coordinates
  gone: one source with Today's city); a **Story block**'s picture is its own (`pic`; the square's story shows the square); a
  **Practical Info** row may be its **opening** row (`open`, Go see it's Expert line). The visitor's **Settings › Maps app** gains Your
  phone's map app (a geo: link).

**Version 2.33.0** (2026-11-30) records round 80 → 100 % · Time, part 3 (calls 178, 211, 213, 214; `_4.11` §8.2). No node moved; rows
are added on 8.2, 3.1 and 6.3, and one telling moves from 3.1 to 6.3 (its one home):
- **8.2 Terms › an Era** gains **Short name** (every language, optional; empty: the rule's cut, its placeholder): the era's own short
  form on Expert's ruler. Data `D.wall.terms[].short`. Unity `TermEntry.shortName`.
- **3.1 › The wall's time › The day › a stop** gains **Its bell** (every language, optional: Prime, Terce, Vespers, Compline): Expert
  reads the hour by its bell in a show along the day. Data `D.wall.time.axes[day].stops[].bell`. Unity `TimeStop.bellName`.
- **6.3 Moments › a show** gains **Along** (Its own time · The day); along the day: **each Day stop's share of the show** (Normal and
  Deep; Quick, or "Not reached" passive), **a part's At (hour)** and **a still's hour**. Data `D.wall.moments[].along`, `.day[]`,
  `.parts[].hour`, `.stills[].hour`. Unity the WallMoment's `TimeState` track keys.
- **6.3 Moments** gains the journey **The morning of 1 November** (its stops the earthquake zoom's hours, picked from 3.1 › a
  highlight's zoom; each its seconds and its line; **Its end** passive: the quiet, then **The rebuilding line**; **Its hook**; **Who and
  when** passive: Classic and Expert, Normal and Deep). The highlight on 3.1 keeps no telling (its Watch the morning plays this journey).
  Data `D.wall.moments[]` kind journey with `zoom`, `story`, `end`, `auds`, `lens`. Unity `WallMomentDefinition` (Journey, over a zoom).
- **6.2 › Medals › the Time detective** shows its own art in the album (a medal's `art`, drawn in code; no row: art is code until
  Unity's VectorImage). The year's sounds' rows on 3.1 › The day gain their demo (the phone on that date).

**Version 2.32.0** (2026-11-30) records round 80 → 100 % · Time, part 2 (calls 178, 208, 210, 211; `_4.11` §8.2). No node moved; rows
are added on 3.1 › The wall's time and on a use's When:
- **3.1 › The wall's time › an axis's Highlights › a highlight** gains, under Its stops, **one row a stop: "<its hour> · its picture"**
  (None · a picture record): the zoom's own picture under its ruler (Le Bas's engravings at Noon and the day after). Data
  `D.wall.time.axes[].highlights[].zoom.stops[].pic`. Unity `TimeZoomStop.picture`.
- **3.1 › The wall's time › The day** gains **Opens** and **Closes** (the venue's hours, whole hours; Lit like now's line under the real
  hour's offer) and **the year's sounds**: per marked date (13 June, Christmas) **its sound** (None · a sound record) and **its volume**.
  Data `D.wall.time.axes[day].hours`, `D.wall.dateSounds`. Unity `DayAxis` hours, `SectionAudio`'s date bed.
- **3.3.5 (and 3.1 On the wall) › a use's cue Time and date** gains **At a zoom's moment** (Any · each highlight's zoom stop) beside When.

**Version 2.31.0** (2026-11-29) records round 80 → 100 % · The wall and Time (calls 178, 207, 208; `_4.11` §9 q9). One foldout moves
into the list that holds its kind's siblings; rows are added on Marker Config › Markers, 3.1, 3.3.7, 3.3.8 and 5.2; no node moved:
- **Library › 5.2 › Looks by kind** gains the kind **Time of day looks** (Dawn, Dusk, Night: an own kind, edited in place: Grade
  (Lighter · Darker), Its tint (read only), Strength, Its floor (read only), the windows' glows, Mist on the river, Stars, Its painted part
  (read only); each with its Calm, Reduced, still, cost and cue, and its uses: the Day axis's stops). The foldout **Library › 5.2 › The
  time of day** (`tod:looks`) is retired into it (one look system; Unity `EffectDefinition` of kind Time of day, a URP Volume).
- **3.1 › The wall's time** gains **Rules**: **Home after a pause** (Never · 10 min · 30 min · 1 hour, 30 by default) and **One control
  on screen** (passive: the fixed rule, the time control and Today's city never open together). Data `D.wall.time.rules`.
- **3.1 › The wall's time › a Years stop** gains **Fun's picture** (a picture on its tick of Fun's ruler).
- **Marker Config › Markers › Through time** (`mk:time`) gains **Its year by the name** (Short "–1755" · Full "until 1755" · On focus).
- **3.3.7 › Header** gains **Then picture** (Split then and now's Then side; the Second picture is its Now side).
- **3.3.8 › a step › Go to a time** is each step's own: a later step on the same block has its own picker ("As its block's first step"
  until one is picked).

**Version 2.30.0** (2026-11-29) records round P10.13 (the whole prototype fits together; call 205 (2)). No node moved; two games move
from a foldout of 3.1 to the games' own list:
- **6.2 Games** gains two games of `D.wall.games[]`, after the timeline sort: **Guess the year** (kind `guess`: Kind, Made from (a link
  to 3.1 › Questions' kind Year), Scoring (passive: within 5 years right, within 25 close, never a fail), Shown (Every visitor · Fun
  only · Expert only · Never), Try) and **Which came first?** (kind `pairs`: Kind, Made from (passive: the places' Built years),
  Shown (Fun only · Never), Try). Their switch is the games' Shown (one pattern with the hunt, the rally and the sort).
- **3.1 The wall › Time › Games through time** is passive: Games through time (the two games and who they are shown to, Edit in 6.2
  Games ›), Ask through time and The postcard's stamp (passive, as before). `D.wall.time.games` is retired.

**Version 2.29.0** (2026-11-29) records round 80 % · Play and extras (`_4.8`'s P10.T4 journeys, a day in 1700 and the time loupe,
P10.T5 games and Ask through time, and `_4.5`'s E8 as P10.12 several phones; calls 178 and 202). It adds parts on 3.1, 6.0, 6.3 and 7.5;
no node moved:
- **3.1 The wall › Time:** a new foldout **The time loupe** (On · Off, Opens on (a stop), Look: Clear glass · Magnifier, At Calm (Off by
  default), What changed (passive: the changes the glass can find, the palace's arcades)), and a new foldout **Games through time**
  (Guess the year, Which came first? (Fun), Ask through time (passive: Ask's `set_time`), The postcard's stamp (passive)). Unity PROPOSED
  `TimeLoupe`.
- **3.1 › Questions:** a question may be of the kind **Year** (The question, It shows, The explanation, Shown): Guess the year asks it,
  three a round (Expert on the time control: within 5 years right, within 25 close; Fun one of three stops).
- **6.3 Moments:** gains the kind **Journey**: Its scene (a link: "The city through time" holds the earthquake scene's acts by
  reference, one home), its stops as an accordion (an act or a stop picked from 3.1 › Time, the seconds per visit length, its line),
  How to watch (On the wall · Like a film · Ask), and the shared rows. **A day in 1700** is a show along The day (its "Along" data only,
  no row yet).
- **6.0 Shared rules › Shared play** (a new part, `exp:sharedplay`, LAB ONLY): Shared play (On · Off, Off by default), Its join words,
  The late joiner (passive: "You joined at stop 4: hear the first 3 on the bench?"). The preview bar gains **Add a phone**. Unity
  PROPOSED `SharedSession` (real networking).
- **7.5 Ask's tools:** gains `set_time` (Auto): Ask moves the wall's time ("show me the palace before the quake").
- **Proposed, data only so far:** 2.6 › Filters › **Era** (Expert), 5.2 › Gallery looks › **Order** (by date), 1.3 › Capture and share
  › **The postmark** (the wall's year on the postcard); Guess the year and Which came first? proposed to move to **6.2 Games**.

**Version 2.28.0** (2026-11-29) records round 80 % · The map (`_4.10`'s P10.M3 from the wall to the city and P10.M4 today's city
from the painter's eye, calls 178 and 199). It adds parts on 3.1, 4.3, 1.3, 2.6, 5.1, 5.2 and the visitor's Settings; no node moved:
- **3.1 The wall › Tracking › Georeference:** Facing's help says "the compass direction a visitor looks in when facing the tiles"
  (the arrow turns by the place's bearing minus the facing). Two new passive rows: **You are here** (the museum's spot from the
  wall's site, never GPS) and **The way to the places** ("Facing not verified: directions hidden" until Facing verified is On).
- **3.1 › On the wall:** a new use `ow_city3d` (the look `ml_city3d`, cue Button): the Baixa from the painter's eye rises out of
  the tiles (Calm: one slow rise; Reduce Motion: a cross-fade).
- **3.1 › the scene's Acts:** **Act 3 · the new grid** (On · Off; the part `ml_grid`, "Reconstruction · from the 1756 plan") and
  **Act 4 · Today shows** (photo · today's city · both; default both, a wipe from the photo to the city).
- **3.1 › Questions:** a question may be of the kind **Where today** (a passive Kind row; its answers are today's spots, its box as
  wide as the fit's error). The quiz rally asks it.
- **4.3 › Blocks › Today Map:** gains **Show it on the wall** (On · Off). The map is a static image drawn from open data, with its
  credit on it; Directions hands off to Go see it.
- **App › 1.3 Screens › What next?:** a new section **Go see it** (On · Off, ordered). **App › 1.3 › Capture and share › The visit
  card:** gains **To see in the city** (On · Off; the places saved with Save it for later).
- **Marker Config › 2.6 › Wall mini-map:** gains **Today's city** (A second view · Off): the Map button's On the wall · Today's city.
- **Library › 5.2 › Map layer looks:** gains `ml_city3d` (Massing, the H8 draft) and `ml_grid` (an act's part). **5.1** gains the
  records `h8_city3d` and `map_*` (© OpenStreetMap contributors, ODbL).
- **The visitor's Settings:** gains **Maps app** (Ask each time · Google · Apple).
- **Proposed, not built:** App › 1.2 › Components › **Map** (moved up from 4.3's element look).

**Version 2.27.0** (2026-11-29) records round 80 % · Stories (`_4.9`'s P10.11c stories everywhere and P10.11d story formats, calls
178 and 196). It adds parts on 1.3, 3.3.7, 5.1, 5.7, 6.0 and 6.4; no node moved:
- **App › 1.3 Screens › Explore menu:** gains **Stories** (On · Off; one switch for the shelf and the card's Stories section),
  **Where it sits** (After the places · Last) and **The shelf now** (passive: its stories, kinds and the heard count).
- **App › 1.3 › Capture and share › The visit card:** gains **Your stories** (On · Off).
- **6.0 Shared rules › Stories** (a new part, `exp:storyrules`): The reel's limits, **The thread** (On · Off), The thread now, The
  end's pace and The story offer (all passive but The thread: code declarations). Unity PROPOSED `StoryShelf`, `StoryWeave`.
- **6.4 Stories › a story › The end:** gains **Myth or fact** (Its claim, Its verdict, The verdict's words), **Tell it back** (Fun) and
  **For the grown-up**; a question shows The rally (passive). Each story gains its **tease**, **gist** and **callback** (the weave's
  words). Each beat gains **Media** with **Make a panel** in place. These rows also show on 3.3.7's Story block.
- **3.3.7 Card › Its Stories section** (a new part, `pl:stories`): a view, every story touching the place, each with "Edit in its
  home ›".
- **Library › 5.7 Make media** gains the kind **Story panel** (the tile comic, its prompt template); **5.1**'s media roles gain "A
  story's panel" (labelled "Drawn for you by the app · AI" wherever it shows).

**Version 2.26.0** (2026-11-29) records round 80 % · Time (`_4.8`'s P10.T2 time in the card and P10.T3 the zoom into 1755 and the
day, calls 178, 184 and 193). It adds parts on 3.1, 3.2, 3.3.7, 3.3.8, 4.3 and 5.2, plus the preview bar; no node moved:
- **3.1 › The wall's time › The day** (the Day axis): **Opens**, **Closes** (the venue's hours), the year's sounds (each marked date's
  **its sound** and **its volume**), **Offer it at the real hour** (Offer · Off); each stop's **Its look** (As painted · Dawn · Dusk ·
  Night). Unity PROPOSED `DayAxis`, `DayLook`.
- **3.1 › The wall's time › a highlight:** its zoom stops gain **an hour** and **a life** (after the first, the city holds still and
  the beds go silent). Its telling (J3, "The morning of 1 November") is reached from the zoom, read only for now.
- **3.2 › a section › Its sound:** gains **When** (Always · By day · At night).
- **3.3.7 › Before and After › Source:** gains **Two stops**, with **Then stop** and **Now stop**.
- **3.3.8 › a step:** gains **Go to a time** (a Years stop picker); the wall goes home at the next step and at the tour's end.
- **4.3 › Blocks › Quick Facts:** gains **Its life line** (Shown · Hidden).
- **Library › 5.2 › The time of day** (a new part, `tod:looks`): **Dawn**, **Dusk** and **Night**, each with Grade (Lighter ·
  Darker), Strength and the windows' glows; Dawn adds Mist on the river. The night floor (never below the painting's darkest blue) and
  Night's painted part are named in its help. Unity PROPOSED a grade on the wall's copy plus a max() floor in the shader.
- **The preview bar** gains **The hour** (the Lab clock, for the real hour's offers).

**Version 2.25.0** (2026-11-29) records round 80 % · Routes (P10.11: the story route, the cameo's prop and voice, topic routes and
the Butterfly, calls 178 and 190), with parts added on 6.1, 6.4 and 7.1, and no node moved:
- **6.1 Routes** lists every route; the one edited follows the open item. **A story route** (Type: Story): **Its story** (a picker into
  6.4), Its stops (passive, from the story's Link beats), Plays at (Quick · Classic · Deep), Try ▶. **The topic routes** ("Automatic ·
  topic": a topic with at least 3 places that have a card): Made from, Shown, Plays at, Hide · Make it mine. Every authored route gains
  **Topics** (from 4.7) and **Icon**. The TODO now reads "Written routes from scratch (80→100 %)". Unity PROPOSED `RouteStory`,
  `RouteStack` (the Butterfly and the paused routes), `TopicRouteRule`.
- **6.4 Stories › a beat:** **Link** (before a stop: the stop's place), **Choice** ("Make it the dilemma", at most one a story), **Its
  pick** and **Its join** on the branches. The P10.11 TODO line is removed.
- **7.1 The mascot › Look › Props** (a look-asset list: the powdered wig, the captain's hat; each with "Worn by" its cameo beats and Try
  ▶; Unity PROPOSED `MascotProp` on the head bone).
- **7.1 › Voice and guide › The cameo voice** (passive, a code declaration: a man's cameo is the set's voice lowered, pitch −10 %, rate
  −8 %; a woman's cameo is the set's other voice, Sonia · Raquel).
- **The app's Explore screen** gains a **Moments** section (owner 6.3).

**Version 2.24.0** (2026-11-29) records round B3 (The beat: one shape for stories, acts and routes, calls 178 and 187), with one node
added (6.4 Stories), one part added on 3.3.7 and one on 7.2, and no node moved:
- **Experiences › 6.4 Stories** (new list node [I], items `exp:stories`, part `exp:story`; Unity PROPOSED `StoryDefinition`,
  `StoryBeat`, `StoryRule`, `StoryRunner`, `HonestyLabelView`): the stories across places, an accordion whose collapsed rows are the
  list; the first row "Automatic · from the cards" (read only, each with "Edit in its card ›"). Each story: its name, Kind (History ·
  Legend · Curiosity · Imagined), How sure, Hook, Teller, The end, Look up; its beats in order, each with its line, When (B1's time),
  Frame (B2's Where: a part or a spot), On the wall (a use, or an act by reference), Disputed, Find and its length; passive "Plays in
  54 s at Quick · 88 s at Classic · 117 s at Deep", "Reached from: …", "Ready"; Try ▶ (On the wall / Like a film). Read by one
  function, `storyOf`. TODO: P10.11 (a choice, the cameo's voice, a route's links as beats), P10.11c (the shelf).
- **3.3.7 › the Story block › Its story** (`cbs:<block>`): the block's story rows in place (Kind, How sure, Hook, Teller, The end, Look
  up, the passive lines and Try ▶), and each page row gains **The beat** (When, Frame, On the wall, Disputed, Find, Length). A card's
  story becomes a reel with zero clicks.
- **7.2 The tour › Stories** (`gt:stories`): the story words (the kinds' lines, People say, Look up, Another story here, the offer), Aa
  in place.
- **3.1 › Time is renamed The wall's time** ("Time" is a retired word, EDITOR_MIGRATION_MAP §1.9; its part `wall:time` is unchanged).
- **Library › 5.2 Map layer looks:** three more knobs (the casing, the glow's strength, the water band) for call 187's contrast.

**Version 2.23.0** (2026-11-28) records round B2 (Where: the wall in the world, and today's city on the tiles, calls 178 and 184),
with parts added on 3.1, 3.3.1, 3.3.2 and 5.2, and no node moved:
- **3.1 The wall › Tracking** (a new heading over `wall:scale` and the new part **Georeference**, `wall:geo`, `D.wall.geo`; Unity PROPOSED
  `WallGeoreference`, `GeoWarp`): one record per wall beside the Immersal map (the map line: "derived when the Immersal map is
  geo-aligned"); the site and its facing; the control points as an accordion (Confirm · Off, its error in metres and in tiles; drag its
  handle on the wall); the passive fit line ("Median 31 m · 90 % under 48 m · worst: …"). A new fit re-bakes the map layers in one
  Undo step. The 3.1 TODO now reads "Tracking: map, reference photo, QR code, fine-lock photos".
- **3.1 › Time › an axis's Highlights** (call 184 c): each highlight has its name, Fun's words, its span, its zoom (from, to, Hours ·
  Days) and its stops, each stop's **its picture**; ▶ opens its zoom ruler; + Add a highlight. Drawn in the accent token `--ts-time-highlight`.
- **3.1 › On the wall:** three map uses (Today's streets, Today's shore, Where they stand today), cue Button, counted alone as one
  group in the wall's budget.
- **3.3.1 › Today › Where it stands today** (`poi.today` is a record: `at`, `state` Standing · In part · Gone, `from` wikidata · osm ·
  author; Confirm the nearest open-data feature · Pick on the wall · Same as painted) and **Its name today**.
- **3.3.2 › Its painted spot** (`pl:geo`, read only, from `wallToGeo`, with its drift from today's spot); the TODO "Lat / lon,
  derived" is removed.
- **5.2 Media looks › Map layer looks** (new look family: `ml_streets`, `ml_shore`, `ml_spots`; each with a When of Today; baked
  from open data only, credited; Google is refused by the build; Unity PROPOSED `MapLayerView`).
- **The ✦ menu › Today's city** (moves the wall's time to Today with `by:"map"`).

**Version 2.22.0** (2026-11-28) records round B1 (When: the wall's shared time, call 178 e), with one part added on 3.1 and on 2.4,
and When rows added on 3.3.1, 3.3.5, 3.3.7 and 5.1, and no node moved:
- **3.1 The wall › Time** (new part `wall:time`, `D.wall.time`; Unity PROPOSED `WallTimeDefinition`, `TimeState`): the wall's axes
  (Through the years; The day), each a foldout with **Home** and the **Automatic** proposals (from the places' Built years, the media's
  Depicts and the Timeline blocks' dates; Accept · Hide); its stops as an accordion (Date, It is, Name, Fun's words, Importance, ▶ moves
  the wall's time). One clock (`G.time`), written only through `setTime(axis, v, by)`; every surface reads it.
- **2.4 Markers › Through time** (new part `mk:time`, one mode per wall): Before it was built (Hide · Ghost · Always shown); Once it is
  gone (Hollow · Faded).
- **3.3.1 › Lost in** (beside Built; proposed from the scene's year when Today is Gone), with a read-only presence line.
- **3.3.5 (and 3.1 On the wall) › a use's cue Time and date › When** (from, to) and **At a zoom's moment** (a highlight's zoom stop).
- **3.3.7 › a block's and a story row's When** (beside Shown and Topics; proposed from the years in its words).
- **5.1 All media › a record › Depicts** (the year or span the picture shows; proposed from its caption, name or credit). The build
  checks that nothing depicting before 1800 is labelled "Today".

**Version 2.21.0** (2026-11-28) records round P10.10 (the end: the photo, the visit card, share; call 177), with 1.3's Capture and
share built, one row added on 3.1 and 6.3's tour's end turned into a reference, and no node moved:
- **1.3 Screens › Capture and share** (planned → built, in place, `D.app.capture`, with Try): Capture and share (On / Off); Where it is
  offered (At the route's end · Only in What next?); The postcard; The selfie composite; The frame (a clean tile frame · the sticker
  frame; it varies by Style · Mode); Fun's stickers and find count; The credit line (read only, fixed; its words in Aa); The visit card and
  its six rows (the time, the strip and the path as walked, the places seen, Fun's stamps, Expert's quiz score, the photo). An edit redraws
  the open keepsake in place. Unity (PROPOSED): `CaptureShareSettings`, `CaptureSheetView`, `VisitCardView`.
- **3.1 The wall › The leash › A spot to watch the show** (new, call 177 c, `D.wall.showSpot`): along the wall and from the wall. While
  the finale is a show, a tour ends there and the wall way's good-spot guide starts from it. The "Safe standing spots" TODO line stays.
- **6.3 Moments › the show:** The tour's end is now a reference to 3.1 ("By the spot to watch the show"; the 12 s far-end rule is gone);
  How to watch › On the phone opens on the show's span (call 177 b).

**Version 2.20.0** (2026-11-28) records round P10.9 (the city through time on the palace's region; the show's two ways to watch),
with rows added on 3.1 and 6.3, 5.7's Source reordered and no node moved:
- **3.1 The wall › On the wall › the scene › Acts** (new, in place, `world/wall-acts.js`): the earthquake scene's four acts (c. 1700,
  the quake, the rebuilding 1758, today), each a foldout with its length per visit length (Quick, Classic, Deep), its line (Fun · Expert,
  EN · PT), Calm's still and its media record (a reference to 5.1, "Edit ›"; the act's label, "Reconstruction · AI" or the photo's
  credit, is the record's). After the acts, **The time slider** (its four stops; Done or 25 s untouched continues; Skip leaves it out).
- **6.3 Moments › the show › How to watch** (new): the visitor's choice (asked once a visit: On your phone, like a film · On the wall ·
  Not now), **On the phone** (the film: the whole wall, then the glide to each part, ending on the palace), **On the wall** (the aim
  target and its edge arrow); **The good spot** (the move-back guide's target share of the wall in view); **The tour's end** (the planner's
  soft rule: end at a far end of the stops when it walks at most 12 s more). Each way names its Unity path.
- **3.3.4 / 5.7 Make media › Source** is in the library-first order (call 173 g): Code look · Stock · Upload · Blender · Capture ·
  Generate. Drafts play only in the prototype (`labDraft`, call 174 d).

**Version 2.18.0** (2026-11-23) records round P6.6 (closing P6: every block kind's parts in the reach table, the whole demo card in
the matrix; call 81's small fixes), with one row added on 3.3.7 and one on 5.1, five tokens approved on 1.2 and no node moved:
- **3.3.7 Card › a Compare Points block › Compares** (new row, in the block's own foldout, call 81 a): the place this block compares
  this place with, a pick of the wall's places (Places › The wall's POIs; the places still to come left out); the Domed church by
  default (the kind's words). The pick is the block's own content (`b.c.with`), so two Compare Points blocks may compare with two places.
- **5.1 All media › a record › Credit** (new row, EN · PT): the credit the app shows, in every language ("Anonymous" / "Anónimo"):
  under the picture with its caption, in the picture viewer, in How we know and on the credits page. The read-only Licence · credit
  row is now **Licence** alone. The 3D model's record holds a real **Still** (the arch, a picture of the model): Place In AR's frame,
  the 3D frame while it loads and Reduce Motion show it.
- **1.2 Design system › Additions for the ThemeAsset:** `--ts-progress-track`, `--ts-block-gap`, `--ts-alpha-faint`, `--ts-status-5`
  and `--ts-on-status` read Approved (calls 70 and 77); none of P6's tokens awaits the developer.
- **4.3 Blocks:** every kind's foldout draws a row for each of its options and its Label row, and each row's ▶ reaches its part on the
  demo card (a test, `tests/test12j.js`); no row changed.

**Version 2.17.0** (2026-11-23) records round P6.5 (the Media, Guides and AR blocks designed anew on one media frame; the old core
reds), with the media of five block kinds moved into their block's foldout, four options added on 4.3, one row added on 5.1 and on 1.2, and
no node moved:
- **Each media block's media, in place (3.3.4 → 3.3.7):** the Gallery's pictures and their focus points, Before and After's source,
  pictures and labels, the 3D Model's model, start yaw and Show it on the wall, the 360's picture and start heading, and the Audio Guide's
  cover (new) and chapters (read only: the kind's words) are each a foldout inside their block's foldout on **3.3.7 Card** ("Its pictures",
  "Its recording"...). **3.3.4 Media** lists the place's media blocks, each a link that opens that block's foldout with its media; each
  file's record stays Library › 5.1.
- **4.3 Blocks, new options:** Video › **At rest** (Moving picture, the default: the picture drifts under its tag / Still picture);
  360 Panorama › **At rest** (Sweeping, the default: the view turns slowly / Still); Audio Guide › **Cover** (The place's picture, the
  default, the Play over it / None); Place In AR › **Look** (Picture and button, the default / Button only). Place In AR's button is the
  app's main Button (no option: one emphasis rule, M12).
- **5.1 All media:** each picture's record holds its **Caption** (EN · PT): the Media frame's caption, the picture viewer and a gallery's
  Tell me more read it.
- **1.2 Components:** the Media frame draws, the same way for every medium, its kind's tag, ONE control (Play in the middle, Full screen at
  the corner: the Icon button) and the record's caption and credit (no new row: its props); the Stamp gains its one option, **Collected**
  (Frame and ✓ seal, the default / Frame only).

**Version 2.16.0** (2026-11-23) records round P6.4 (call 77 d: the Editor's in-place leftovers; the Play and Community blocks designed
anew), with five rows moved into the element they configure, one row added on three item kinds, three lists redrawn as accordions and no
node moved:
- **Topics, in place (3.3.10 → each item):** each block's foldout (3.3.7), each story row's and each guide step's (3.3.8) holds a
  **Topics** row beside its Shown: one chip per wall topic (4.7), pressed when the item is about it. The Yes / No matrix is gone. **3.3.10
  Lenses** keeps the lenses' state as references to 4.7 (Lenses, Shown from) and the count of what is tagged here, each tagged item a
  link that opens its own foldout.
- **Settings' switches, in their elements (1.3 → 7.1, 1.4, 1.3, 8.1):** "Visitor may change it" sits in **7.1** under The voice, Speed,
  Music bed, Captions and Character (the mascot); Haptics and sounds' in **1.4** Feedback; the language's in **8.1** Languages; On the
  wall's on **1.3 Main AR**; Help and about's with the first pages (**1.3 Onboarding**). **1.3 Settings and You › Settings shows** is a
  read-only view of them, each a link to its home.
- **4.7's topics and 3.3.8's steps, accordions:** the wall's topics one foldout each (EN · PT, how many it tags here; opened, its words and
  Remove); the Guide script one foldout per step (its number, what it shows and does, the start of its words, its Shown chip; opened,
  the step's rows: mood, From the card, Does, Shown, Topics, Order, Says, Tell me more, After the gesture, Spots it names, its quiz
  question). The modules that add a step's rows join its foldout by name (never by finding a table in the drawn page). The build's
  in-place check now fails a table whose picked row opens a slot (0 allowed).
- **1.2 Fonts:** each face row holds what it draws (the display face of each look: its pick, its Aa in light and dark, its Unity key;
  the body face: its three weights and keys, its Aa in the four looks); the role table and the face list are gone.
- **The finding parts (1.3 Main AR → 2.6):** each finding part's foldout in **2.6** holds its switches: Search box (Search, Voice,
  "Near …"), Filters button (Filter button, Category filter), **Wall mini-map** (new part: Wall mini-map, Places on the map); 1.3 Main
  AR keeps one reference row to them.
- **4.3's Play and Community blocks, new options:** Knowledge Check › Progress (Segments, the default / Words); Poll › Results (Bars after
  a vote, the default / Thank you only); Collect › Look (Stamp, the default / Row). Feedback's Thumbs draw the set's line icons.
- **1.2 Components:** a new component, the **Stamp** (a place's tile of the wall: the album's grid, its sticker, Collect), and the type
  role **Question** (the Knowledge Check, the Poll and the Feedback ask in it).
- 3.3.7's per-block Look is offered only where the kind has more than one look.

**Version 2.15.0** (2026-11-23) records round P6.3 (call 75: edit in place, §0.1; the vocabularies' loose ends; the Stories, Visit and
Navigation blocks designed anew), with one row moved between nodes, one row added on 2.4 and on 4.3, five lists redrawn as accordions and
no node moved:
- **Edit in place (§0.1), drawn:** 2.1 Categories and 2.4 › Condition lose their summary tables: each row's collapsed line is the table's
  (2.1: the symbol, Name EN · PT, the colour, the places using it; 2.4: the badge in its colour, the order, Name EN · PT, the line sample and
  its level, the places), opened it edits that row. **3.3.7 Card:** one foldout per block (its preview, its kind, its section, whether it has
  a page) holding its placement rows and its content right there: the Header (the hero's title, pictures and focus) first, the Story's page
  rows (each row a foldout: its element, style and words; opened, its style picker and fields), the Gallery's link to its pictures (3.3.4) and
  an embedded block's words; Pages and its Page of select are gone. **8.1 Languages:** one foldout per language (code, name, locale, role,
  Ready / Not ready), opened its locale, what it misses, Earlier / Later / Delete. **8.2 Terms:** one foldout per term. **1.1:** one foldout
  per audience and per visit length (their fields inside).
- **Moved:** the visitor's starting Style and Mode leave 1.1 The visitor's defaults for **1.2 › Theme and mode** (the theme's own picks,
  D23); 1.1 keeps the language, audience and visit-length defaults and shows Style and Mode as references to 1.2.
- **4.3 Blocks › a block › Section** (new row, first): the card section the kind lives in; 4.2's section lists its blocks as links to their
  foldouts (the chips that moved a kind are gone).
- **3.3.7 › the Story › Ends with** (new row): Nothing / a block layout hosted by the Story (Story close: a quiz); the embedded block's
  words (question, answers, the right one, why) are filled in a foldout inside the Story's, stored on the place's block (`b.nest`).
- **2.4 › Condition › a step › Colour** (new row): the badge's colour role, one of the theme's status roles (Unity's `--ts-status-0..4`,
  the proposed deep red `--ts-status-5`); the marker's badge disc and Status's badge take it, the symbol `--ts-on-status` on it (4.5:1).
  **Outline** gains its fifth style, **Faint and broken** (Lost's, at `--ts-alpha-faint`), so Ruin and Lost no longer look alike.
- No row: Status reads the place's own condition (Places › the POI); the Header's line under the title reads 2.1 (the category's symbol and
  words) and the step's word; the build's **in-place check** (`tools/inplace_check.js`) fails an Editor drawing that draws a list twice (a
  table's rows and foldouts), 0 allowed.
- **4.3's blocks, new options:** Timeline › Preview look (Rail of pictures, the default / Cards / Vertical); Dialogue › Look (Chat / Script);
  Related › Look (Picture cards / Next along the wall / List); Practical Info › Look (Rows with icons / Label and value); Sources › Look
  (Footnotes / List / With confidence). The Header's thumbnail on 4.3 draws the hero.
- Not yet (the round's HANDOFF): 3.3.10 Lenses' Topics row inside each block, story row and step; 1.3 Settings' switches moved into their
  elements; 4.7's topics table and the Guide script's step table as accordions; 1.2 Fonts' two read-only tables folded into the face rows;
  1.3 Main AR's finding switches given one home with 2.6. 2.4's locked Unity sections (g:1, g:3, g:4) merge into the Categories and
  Condition rows when ported, never beside them.

**Version 2.14.0** (2026-11-23) records round P6.2v (call 72: the wall's vocabularies, one definition each; E7 stands), with one node
built, one part added on 2.4, one look added on two blocks (their default) and no node moved:
- **2.1 Categories** is built: the category table, one row per category (a hidden key): its **Name** (EN, PT), its **Colour** (the
  markers' art takes it: a point look's category ring, fill or icon, a region's category ink, the pointers' dot) and its **Symbol** (one
  glyph of 1.2's UI icons: the wall's marker draws it, and On tap, Explore, the filter chips, the search's results and Quick Facts draw the
  same glyph); + Add a category; Delete, blocked while a place uses the row; **Used by** (the marker looks, On tap, Explore, the filters,
  Quick Facts, Related, the places), each a link. Its keywords and interest label stay TODO. Unity: `category_styles` (the symbol a
  VectorImage of the icon set).
- **2.4 Markers › Condition** (new part, after Marker looks): the condition scale, one row per step in order of damage: its **Name** (EN,
  PT), its order (Earlier / Later), its **Outline** (the outline level and its line style are one choice: 1 Full line, 2 Dashed, 3 Short
  dashes, 4 Dotted; steps may share one, Ruin and Lost do) and its **Badge** (a UI icon: Intact check, Altered tilde, Damaged crack, Ruin
  ruins, Lost gone, a house of dots). The marker's status ring draws the step's line, its badge the step's symbol on one ink disc for every
  step (the badge counts the scale's steps; its three private groups and colours are gone). + Add a step; Delete, blocked while used; Used
  by (the marker looks, Status, Compare Points, the guide, the places). Unity: `outline_levels`, each with the step's badge.
- **4.3 Blocks › Status › Look** and **Compare Points › Look** gain **As on the markers**, the new default: the step's badge, a sample of
  its outline line at the marker ring's own rhythm (full for Intact, dotted for Lost), its word and the year; Compare one such row per place,
  its name first. Scale and Ring stay, reading the same table.
- Links back to the lists: 4.3 Status and Compare Points ("Its steps"), Quick Facts ("Its categories", "Its levels"), Related; 1.3 On
  tap, Explore menu, Main AR screen; 2.4 Marker looks.
- No row: Quick Facts' Show category says the card's place's category (2.1, with its symbol) and its level's name (2.2); Related's three
  sources list the wall's places (Places' list) by name in the visitor's language; the build's lists' check (`tools/vocab_check.js`) fails
  a block, card, media, screen or world module that keeps a list's key, words or colour of its own. **1.2 UI icons** gains anchor and bridge
  (the wall canvas's own drawings, gone), tilde, crack, ruins and gone.
- Every new row's ▶: the Lisbon 1755 wall, the world ringed.

**Version 2.13.0** (2026-11-23) records round P6.2 (the About blocks designed anew: Header, Inline, Story, Quick Facts, Actions), with
three rows added on 4.3, one value added and one default changed, two labels renamed and no node moved:
- **4.3 Blocks › Header** gains **Title** (Large, the default / Regular): the place's name on the hero size or the display size; and
  **Scroll depth** (Words lift away, the default / Off): as the card scrolls, the hero's words rise faster than the picture and fade (the
  shared Parallax look of 4.4, still under Reduce Motion). Hero motion's drift is the shared Pan / Slow Zoom look (4.4), still under
  Calm and Reduce Motion. Unity: `HeaderBlockView.titleSize`, `.scrollDepth` (PROPOSED).
- **4.3 Blocks › Element looks › Callout** gains **Turn** (Turn over, the default / Cross-fade), shown on a style whose Interaction is Tap
  to Flip: how the Fun Fact shows its back (a scale X 1 -> 0 -> 1 with the faces swapped at its middle, or a cross-fade; under Reduce
  Motion always a fade; never a 3D turn). The front shows the cue (the turn icon and the word `fun_fact_hint`, 8.3); the back sits on its
  own plate. Unity: `CalloutElement.turn` (PROPOSED).
- **4.3 Blocks › Quick Facts › Look** gains **Rows**, the new default (one fact a row on hairlines, its label at the start, its value in
  the display face at the end; a long value moves under its label, never breaks); Grid, Chips and Big numbers stay.
- **4.3 Blocks › Actions › Look:** Pill row is renamed **Main and quiet** (one main Button across the block, the others tonal two by two:
  no action wraps alone); Circles draws Icon buttons with their words; Sticky the main Button L.
- No row: the Story's preview shows one row while the visitor has the story half read, the Button "Continue reading · N min left" (the
  word `story_resume_left`, 8.3), in place of its Open Row (4.3 › Story › Continue reading On / Off decides, as before); a title's
  hyphenated word never breaks (the Type roles' rule, 1.2); the hero's eyebrow is the Type roles' eyebrow with the era's digits on the
  numerals face; the demo card draws no empty item under its Header.
- **1.2 Design system › UI icons** gains **turn** (the Fun Fact's cue). Button and Icon button are now used by Actions and the Story
  (Used by N blocks).
- Every new row's ▶: that block in view, ringed (`blockRowDemo`); Turn the Inline block.

**Version 2.12.0** (2026-11-23) records round P6.1 (the blocks' shared rules) and call 68 (blocks compose blocks), with two rows added on
every block of 4.3, one table widened on 4.3 and no node moved:
- **4.3 Blocks › every kind** (but Header) gains **Label** (Auto, the default / Own words / None; Header, Story and Inline default to
  None): the small label over the block; Auto says its heading (Status "Condition", Practical Info "Visiting") or its name. With Own
  words, **Label words** (EN and PT, indented). Unity: `BlockFrame.label` (PROPOSED).
- **4.3 Blocks › Block layouts › a layout's rows:** each row is an **Element**, a **Component** (Button, Chip row) or a **Block**
  (embedded, one level: `BLOCK_NEST_MAX`, the build refuses deeper or a block embedding its own kind); "+ Add a row" offers the three;
  an embedded block shows as a nested foldout naming its kind (its options stay its kind's foldout; a place fills its words on Places ›
  3.3.7). The demo card's Story ends with the Knowledge Check (the layout Story close: a quiz). Unity: a BlockView holding child
  VisualElements (PROPOSED).
- The kinds are keyed by Unity's keys (`header` … `nav_contents`), each foldout titled with Unity's display name; no Editor name reaches
  the phone (Up next, the page's top bar, the chips and Contents say each kind's visitor word, Languages & Terms `kind_<key>`).
- No row: the Open Row's words per kind (words on 8.3, owned by their block), a chosen state after a tap (Poll, Feedback, Collect, See
  less), the strips' inset and the gallery's dots, the step bar and the one condition scale (the marker's outline levels drawn from the
  card's five steps), `--ts-block-gap`, `--ts-progress-track` and the numerals' face (1.2, awaiting; Additions for the ThemeAsset). The
  tap slop `--ts-tap-slop` and the word `wall_locator_this` are approved.
- Every new row's ▶: that block in view, ringed (`blockRowDemo`).

**Version 2.11.0** (2026-11-22) records round P6.0 (the blocks' plan and round 23's High batch), with two rows added on 4.3 and one on 5.2, one
row's values widened, two defaults changed and no node moved:
- **4.3 Blocks › Compare Points** gains **Look** (Scale, the default / Ring; P): each point's condition as the five-step scale under its
  name, or its ring with the step's word and what it measures under it (the Status block's own condition part, reused).
- **4.3 Blocks › Audio Guide › Chapters** is **List rows** (the default) / **Chips** / **Hidden** (was Shown / Hidden): one 48 pt row per
  chapter, its time at its end, or one chip each on a row that scrolls; a tap starts the player.
- **5.2 Media looks › Interactive › Hotspot Picture** gains **Pin look** (Plate, the default / Section colour; P): the pin's disc and the
  ink of its number; a tap on a pin shows its note and marks it chosen (a fixed rule, no row).
- Defaults: **Status › Look** is Scale (call 16); **Tap** on Hotspot Image, 3D Model and 360 Panorama is **Only the Open Row** (call 16,
  BLOCKS_MAP decision 2: the gesture kinds keep their own gestures). The tap rule (a move under 10 px is a tap) is the theme's token
  `--ts-tap-slop` (1.2, awaiting, listed in Additions for the ThemeAsset), no row.
- The Audio Guide's player (two rows), the Knowledge Check (one question at a time on the Choice component: the marks, the explanation
  line, Next question) and the Wall Locator (marks at the wall's places, This place, You are here) change no row: their existing rows
  (the element's Speed button and Captions; Question type, Score, Retry; Look) drive the new drawing. Score's and Retry's ▶ now show
  the quiz answered to its end on the card (no longer the page).
- **1.2 Design system › Components:** each component's foldout says **Used by N blocks** (call 65 b),
  then one reference row per block, "Go to 4.3 Blocks › <the block>": the blocks whose preview on the card draws that component, so
  the developer sees what an edit reaches before editing a shared part (as 5.2's looks show their uses).
- Every new row's ▶: that block in view, ringed (`blockRowDemo`); Pin look the Hotspot Image's block.
- Unity: `ComparePointsBlockView.look`, `AudioGuideBlockView.chaptersLook`, `HotspotPictureElement.pinLook`, `TapSlopRule`; all PROPOSED.

**Version 2.10.0** (2026-11-22) records round P5.3 (the Media Library v0, call 18; call 60 c's and call 62's ride-alongs), with one node
built, one node partly built, a record's home moved to the Library (the brief's call) and no node moved:
- **5.1 All media** (built; `media/library.js`, the records `core/media.js`): **the records' one home.** Every file the wall uses has one
  record (`D.media[]`: the pictures, the model, the panorama, the camera's two stand-ins, each voice set, each music track), grouped by kind,
  each with its audits (Not approved, It moves and has no still, Unused, Lab only) and Used in N places (a Go to each use). A record's rows:
  File (read only), **Review** (Draft / In review / Approved; read only, "never shipped", for a record in no pack), **Pack tier** (Essential / Full / Showcase / Not in a pack), Source and
  Licence · credit (read only; a music track's from its track list), **Made with AI** (Yes / No) and its AI record, **Evidence** (A record /
  A reconstruction), **How sure are we?** (High / Medium / Low), **How we know** (its words, kWords), Disclosure label (read only: a fixed
  rule over the evidence and the AI record, EU AI Act Art. 50), **Still** (a moving record), Levels of detail (a model, read only), Focus
  point (a picture: a link to 3.3.4, where it is set). The **Ready for visitors · media** line heads it. Every use names a record by
  `media:<id>`; no use reads a file name. TODO lines: group by home and the chips, search (after the merge); bulk review, the review queue
  (after the merge). §4.5's 5.1 row said "owns nothing, the records at their home's Media": the records now live here, the uses and 3.3.4
  link to them (§2.1 row 2 and §2.2's Record row follow).
- **5.5 Packs** (partly built): the **pack meter**, each tier's records summed (size and count, a bar each). TODO: what is offered before
  the visit (after the merge). The tier budgets and the Wi-Fi rule (1.5) move to after the merge with packs and offline.
- **1.2 Design system › Components › Reconstruction label** (`ap:c:recon`, `components/messages.js`): Shows (Its word, the default / The
  icon alone); its words (Aa, owner `ap:c:recon`: Reconstruction, AI, How we know, How sure are we? and its three answers, Source, Made with
  AI, Close). 1.2's TODO line for it is gone. On the phone every reconstruction shows it (a card block and its page, Compare, the gallery,
  the 3D frame, the model on the wall), and one tap opens **How we know** (the overlay `howknow`).
- **3.3.4 Media** gains **Gallery** (part `pl:gal`, `media/gallery.js`): Pictures (records, the tap order) and each picture's **focus point**,
  set by a click on the picture (the record's `focus`, the centre by default); 3.3.7's Gallery page keeps a link to it. The 3D part's
  Fallback picture row is gone: a moving record's still is its record's (Still · Edit in 5.1 ›); **Start yaw reads Starting angle**. TODO
  lines: Map and directions (P6), Add · Move up (after the merge).
- **The other P5.3 TODO lines** are retagged: 1.5's second reviewer and pack budgets, 1.6, 3.1's Rights and Sources, the zones', routes'
  and games' Media, 5.3, 5.6, 7.0 and the Guide's Ready for visitors line: after the merge.
- The Library tab's first line: "All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A
  record is edited here; its uses name it."
- Every new row's ▶: a record's rows show the phone at its first use, its label ringed; 3.3.4's Gallery the card's Gallery block.
- Unity: `MediaRecord` entries in the wall's `MediaLibrary` asset, `MediaRef` (a `media:<id>` field), `MediaReadyRule` (the build check),
  `ReconstructionLabelView` + `HowWeKnowSheet`, the Media Library window (5.1), the pack meter; all PROPOSED.

**Version 2.9.0** (2026-11-22) records round P5.1 (3D and 360, call 58 c; call 60's two ride-alongs), with four parts added on their
nodes, one look kind added and no node moved:
- **3.3.4 Media** gains two parts beside Then & now: **3D** (part `pl:m3d`, `media/model.js`): Model (Unity's sample arch, a stand-in),
  Fallback picture, Start yaw, Show it on the wall (On); **360** (part `pl:pano`, `media/panorama.js`): Panorama, Start heading. Their home
  is the card's 3D Model and 360 Panorama blocks' configuration (§2.2); the card's block, On tap and the wall read it by its key. A
  model shown as its fallback says why on its row (loading, the self-test, a failure). TODO lines left: the files and their records,
  Add · Move up (P5.3); the gallery's pictures (P5.3); Map and directions (P5.1, not built this round).
- **5.2 Media looks:** the model_3d element's look gains Visitor may turn it and Visitor may zoom (On / On) beside Fit and Auto Spin (Auto
  Spin stops under Calm and Reduced: an ambient loop); the panorama's look keeps Look around by (Dragging, the default / Turning the
  phone); **Looks by kind › 3D on the wall** (a new look kind, `model on wall`, edited here like Wall Life): **Stands** and **The lost
  building rises** (Visitor may turn it On, Visitor may zoom Off, Appears, Rise (s) 1.6; Calm: a fade, Reduced: at once). The model
  never moves along the wall (a fixed rule). TODO lines left: the video player's options (P6), the wall reveal's looks and the sound of
  the place's look (P4), each media kind's default look pick by theme and audience (P5.1, not built).
- **3.3.5 On the wall:** a 3D use's rows are its look (the kind's own list), Height (cm) and a link to its model on 3.3.4. The Ribeira
  Palace uses The lost building rises (its card's 3D Model, 24 cm). The wall's budget (3.1) is 13, PROPOSED and awaiting the
  developer: W's six Wall Life uses (one per template) cost the old 12 and the 3D use is the 13th point (13 of 13).
- **1.3 Screens › On tap:** the media buttons are round buttons in the look's one row with Story, Tour, Ask and Save, up to 8 (call 60
  a; P5.0's pill row gone): Media buttons gains 3D and 360 (When the place has one / Off) and **Button order** (‹ › per button, one
  Undo step each). 1.3's TODO line for them is gone.
- Every new row's ▶: 3.3.4's show the card at its block (Show it on the wall: the wall, the rise replayed); 5.2's 3D on the wall the
  wall; 1.3's open On tap with the button ringed.
- Unity: ModelTurntableBlockView + CardPreviewStage, ArPlacementService (the wall), PanoramaBlockView with PanoramaGyroRule; PROPOSED
  fields `start_yaw`, `on_wall` on model_3d, the look kind `model on wall` (EffectDefinition), OnTapLayout's one row and its order.

**Version 2.8.0** (2026-11-22) records round P5.0 (Compare and the gallery, call 58 c; call 57's ride-alongs), with two parts added on
their nodes, one node built, two parts moved to the node the index already named, and no node moved:
- **3.3.4 Media** (built, no longer PLANNED; part `pl:media`, `media/compare.js`): the place's **Then & now** (Compare: one component, two
  sources): Source (Two pictures / The tiles on the wall), Then picture, Now picture, Then label, Now label (its words, kWords). Its home is
  the place's Before and After block's configuration (§2.2's "Compare's two pictures and labels"); the card's block and On tap read it.
  TODO lines left: the files and their records, Add · Move up (P5.3); the gallery's pictures, the 3D and 360 configurations and Map and
  directions (P5.1).
- **5.2 Media looks:** the before_after element's look gains Labels (Shown / Hidden) and Full-screen button (Shown / Hidden), Start at
  keeps its 25 / 50 / 75 (the wipe stops at 2 % and 98 %: a fixed rule, no row); the carousel's looks keep Peek strip (the default) and
  One at a time; **Picture viewer** (Counter) moves here from 4.6, as §4's 5.2 row says (its words stay 4.6's). TODO lines: the video
  player's options (P6), the 3D and 360 presentation and a model's look on the wall (P5.1).
- **1.3 Screens › On tap › Media buttons:** Then & now and Gallery (When the place has one / Off), a row of small buttons beside the look's
  own. 1.3's TODO line becomes "the button order; the 3D and 360 buttons" (P5.1).
- **1.3 Screens › Onboarding › First pages** (call 57 c): the first pages' foldout (`gd:g:pages`, its pages and + Add guidance) is drawn
  here, its owner; **7.4** keeps a link to it ("First pages · Edit in App › Screens ›").
- **1.3 Screens › Start › A later launch holds** (1-4 s, 2 s): a later launch shows Start as a loading screen with no button that hands
  over by itself (call 57 a); Show Start stays.
- **1.4 Sound and haptics:** the help names the visitor's switches (Settings › Sound and motion › Sounds, Vibration, call 57 b), each shown
  while its channel is On.
- Every new row's ▶: the place's Then & now rows show the card at its Before and After block; the media buttons open On tap on a place
  that shows them; A later launch holds plays the loading screen.
- Unity: BeforeAfterBlockView with PROPOSED `CompareWipeRule` and field `source`; GalleryBlockView's variant `one` PROPOSED; OnTapLayout's
  media buttons; the Settings view's two switches.

**Version 2.7.0** (2026-11-21) records round P4.3 (W's remaining App screens: Start, Onboarding merged with B's First pages, Settings and
You, the album; call 55), with five parts added on their nodes, one part filled and no node moved:
- **1.3 Screens › Start** (`editor/app-screens.js`, `D.app.start`): Show Start, Loading lines; its words (Aa, owner `ap:start`).
- **1.3 Screens › Onboarding › Choose** (`D.app.onboarding`): Ask the style, Ask how long, Ask interests, Quick icons, Layout (One page /
  One question per page). Choose is the First pages' second page (`pg_choose`, Guide › 7.4 › First pages, by reference here as before);
  B's Who's exploring page is its "who" question (Where to ask = At the app's start), so the pages are one set, defined once. Its words:
  owner `ap:onb`.
- **1.3 Screens › Settings and You:** App › Settings gains On the wall, Haptics and sounds, Help and about (`D.app.settings.wall`, `.sound`,
  `.help`: the areas offered); **› You** (`D.app.you`): Stats, Saved.
- **1.3 Screens › Album** (`D.app.album`): Album (Playful only / Every style / Off), Sticker when a place is found, Sets (read only until
  6.2's Collection games).
- **1.3 Screens › Main AR screen › Action bar:** the buttons gain You and The album; the default is Explore · ✦ · You (call 55 a).
- **2.5 › Displacement** (Unity's section, until now an empty foldout; `D.wall.displacement`, Unity's `DisplacementSettings` names):
  Enable Displacement, Algorithm (Candidate Position / Fixed Axis / Force Directed), Who Gives Way, Overlap Distance, Max Move, Enable
  Leader Lines, Style, Min Length, Opacity.
- **3.1 The wall's list:** its one item is the Lisbon 1755 panorama (`wall:lisbon`), the wall this Lab edits.
- **TODO lines:** 1.3's Start, Onboarding's pages and the bar's You / album are built (their lines gone); retagged: Main AR's Mini
  player's place P6; Explore's Games, Moments, order by audience and Longest tour after P6 (with Experiences); the Album's Collection games
  (6.2) after P6; Settings and You's Downloads, Detail level, Sound of the place, hand gestures after P6.
- Every new row's ▶ opens its screen with its part ringed (Start; the Choose page at its question; You; the album, or the sticker over
  the wall; Displacement's: the wall).
- Unity: UI/Screen/Onboarding (Start, Choose), UI/Screen/Gamification (You, the album), the Settings view's areas, WallConfigData's
  `displacement` read by MarkerOverlapResolver.

**Version 2.6.0** (2026-11-21) records round P4.2 (the panorama is the wall the Lab opens on, Main AR, the camera, Explore, Coming
soon), with five parts added on their nodes and no node moved:
- **1.3 Screens › Main AR screen** (`editor/app-main.js`, the data `D.app.main`, `D.app.pointing`): Search (At the top / Off), Voice,
  Filter button, Category filter (Behind the filter button / Always, under the search / Off), "Near …" (In the search field / Off),
  Wall mini-map (Only when the wall is out of view / Always, bottom corner / Always, top corner / Off), Places on the map, Hint when the
  wall is out of view (Help), Zoom buttons; **› Action bar**: Button 1-5 (Explore, the guide's ✦, Tours, Map, Settings; fewer than 2: no
  bar); **› Pointing**: Point to (Off / The best few / All), How many, Pointer (Chip with the name / Dot / Arrow), How far (Degrees /
  Off). The finding parts' own options and words stay 2.6's; the coach mark stays 7.4's.
- **1.3 Screens › Explore menu** (`D.app.explore`): Places, Tours, Search (Games and Moments join when they open something, P4.3).
- **1.5 Policy › What plays at once** (`editor/world-rows.js`): Showcase moments at once, Loops in view (`D.app.effectPolicy`: the
  director's slots), The visitor gate (read only).
- **3.1 The wall › Everything on this wall** (V4, read only): every use on the wall (the wall's and each place's), its look and where,
  each with Go to.
- **4.6 Card Controls › Loading and states**: the **Coming soon** state (What's coming / Simple) with its Try; its words (On its way, the
  three slots, Back to the wall) are the state's.
- **TODO lines retagged:** 1.3's Start, Onboarding and Album P4.3; Main AR's You, Saved and the album in the bar, the Mini player's place,
  Names on the wall offered P4.3; On tap's button order and media buttons P5; Explore's Games, Moments, order by audience and Longest
  tour P4.3; 1.5's Device tier, battery saver, the budget rules and 3.1's Quieter overrides (quiet hours) Unity (device facts); 1.5's
  Showcase and loops, the visitor gate, 3.1's Everything on this wall and 4.6's soon state are built (their lines gone).
- **Words:** Library › 5.2's Wall Life looks read their choice values in words (Template "Particles", Sprite "Birds": `core/effects.js`
  `EFFECT_VALUES`, declared with the knobs).
- Every new row's ▶ shows the main screen on the Lisbon 1755 panorama with its part ringed (the wall turned away for the mini-map and
  the hint; Explore's rows: Explore).
- Unity: the Main screen's settings (UI/Screen/Main, new) with NavBarView's items, MinimapView, SearchUIHost; the Explore screen's
  sections; EffectDirector's showcase and loop counts; the card's StateView gains `soon`.

**Version 2.5.0** (2026-11-21) records round P4.1 (W's world drawn on the effects foundation), with six parts added on their nodes and no
node moved:
- **2.4 Markers › Marker looks** (`editor/world-rows.js`): the wall's default picks (Point look, Region look, Marker effect:
  `D.effects.picks`), then **Point looks**, **Region looks** and **Marker effects**, each look with its knobs (the region's 24 main
  knobs), its declared forms and Used by. 2.4's TODO lines left: a region look's media fill (P5), the wall's default label and tag
  picks (P4), Symbols (P4).
- **2.2 Hierarchy Levels › The wall's levels**: each level's layers (Point, Region, Label), its Point, Region and On-tap look picks
  (empty: the wall's or the app's default) and its Reveal delay (`D.wall.levels`).
- **3.1 The wall › On the wall**: the wall's own Media here (`D.wall.onWall`: Look, Intensity, Cue) and its **Budget** (read only,
  every use on the wall counted, the places' included). 3.1's Budget and On the wall TODO lines are gone.
- **3.3 POIs**: the list holds the places on the wall after the points with a card (`D.wall.pois`, "on the wall"); the place being
  edited holds **3.3.3 Marker look** (Shows as, Point, Region and On-tap look picks, each shape's own region look) and **3.3.5 On the
  wall** (its Media here: Look, Intensity, Cue); a point with a card edits the place it stands on (the Ribeira Palace's). Both nodes
  are built now (no PLANNED): 3.3.3 keeps Label look and Badge category and custom symbol (P4), 3.3.5 a Media here's placement and links (P4).
- **1.3 Screens › On tap**: the app's default On-tap look and each On-tap look's Focus, Tag, Tag place, Buttons, Screen card and Gap,
  with its forms and Used by. 1.3's TODO line left: the button order and the media buttons (P4).
- **Labels:** every knob's word label is declared with the knobs (`core/effects.js` `EFFECT_LABELS`); Library › 5.2 and the forms read
  them ("Wipe (s) 0", never `wipe_s`).
- Every row's ▶ shows the Lisbon 1755 wall (the authored wall's picture, the preview bar's third wall) with the layer ringed; an On-tap
  row opens On tap on a place that shows it.
- Unity: MarkerVisualSettings presets and their Used by, the Hierarchy Levels table's look picks, the Specific Marker's look picks
  and its EffectUse list, OnTapLayout presets in the App window.

**Version 2.4.0** (2026-11-21) records round P4.0 (call 18, the effects foundation; call 49 a, b), with one part added and two rows added:
- **Library › 5.2 Media looks › Looks by kind** (new part, `editor/looks.js`): every look of the effects foundation by its kind (15
  kinds: the card's motions and effects, the marker looks, the On-tap looks, Wall Life), each with **Used by N** and a line per use
  ("Go to" its node, V3). A look is edited at its one home: the Library's own kind, **Wall Life** (W's six looks), in place, one Undo
  step an edit; a kind homed elsewhere (4.4, 2.4, 1.3) shows "Edit in its home ›" and its declared forms, read only. Each look shows its
  Calm and Reduced forms, its still, its cost class and its cue. 5.2's TODO lines left: the wall reveal's looks (P4), a model's look
  on the wall (P5), the sound of the place's look (P4), each media kind's default look pick by theme and audience (P5).
- **The data behind it** (`core/effects.js`): a look is `EffectDefinition` (its knobs, `calm`, `reduced`, `still`, `cost`, `cue`); the
  card's looks stay in `D.blocks.motions` / `D.blocks.effects` (4.4's data), every other look in `D.effects.looks`, each kind's default
  pick in `D.effects.picks`; a use is `EffectUse` `{look, intensity, placement, cue}` (the wall's: `D.wall.onWall`, 3.1 On the wall,
  W's two rows; its budget `D.wall.budget`); the cues `EffectCue`; App policy `D.app.effectPolicy` (one showcase, 3 loops: 1.5). One
  resolver (`effectResolve`, `EffectResolver`) and one visitor gate (`effectGate`, `EffectGateRule`): the only place a played effect's
  form and values come from. W's region, point, On-tap and Wall Life styles are in as looks; their rows at 2.4 and 1.3 come with
  their drawing (P4).
- **7.4 › Overall**, after Show less: **Show less look** (Checkbox "Fewer tips", the default · Small button · Link) and **On help the
  visitor asked for** (Off, the default: a tip the visitor asked for shows no Show less). Show less is its own control at the end of
  the words' last line, its tap area its own (never over a word's middle). Its words: 8.2 (`gd_less_box` "Fewer tips" / "Menos
  dicas", `gd_less`).
- **P**: the PROPOSED tag is one letter, P, with the same tooltip; on a tight row P is what hides (`editor/kit.js` kPropFit), never the
  control, the ▶ or "varies". With the shipped defaults no row needs the dot (App › 1.2 › Roundness: its P hides, "varies" after its
  words; Glass keeps both).
- Unity: the Media Library window's looks list (EffectLibrary, Used by from the uses' picks); GuidanceSettings gains `lessLook` and
  `lessOnAsked`; DrawEditorRow drops the P label before it draws "varies" as a dot.

**Version 2.3.20** (2026-11-21) records round P3.5b8b (call 47 b, c), with no row moved, removed or added:
- **"varies" never makes a row taller:** a row is as tall with the mark as without it, on every tab, and covers neither the label's
  words, its chips, its ▶ nor the control (`editor/kit.js` kVariesPlace, after each draw and when a foldout opens). The mark sits:
  - **after the label's words** when the label column has room for it (Accent, The pace);
  - else **at the edge**: in the free space before the control, its right edge 4 px before it, on the label's line (7.3 › At most a
    tour: its words, the ▶ and the mark are wider than the column);
  - else **a dot** in the help colour, centred in the space before the control, its tooltip the same (App › 1.2 › Depth and motion ›
    Roundness and Glass: their words, PROPOSED and the ▶ fill the column).
- **A word in a table:** its marks ("varies", then the ⚠) sit after the row's name in the label cell, on its line, never above the box
  (7.4 › The quiz promise's Says); in a numbered table (a "#" cell), at the start of the box's cell, on the box's first line. The ⚠ of
  an empty word in a table added a line too, and moved with it.
- **The ratio's ⚠ shows once**, in its empty cell; a row of several fields takes no row-level ⚠.
- Unity: DrawEditorRow measures the label's words (`EditorStyles.label.CalcSize`) against the label rect
  (`EditorGUIUtility.labelWidth`) and picks the same spot: after the words, else right-aligned in the label rect's free end, else the
  dot; a table's word: the mark in the name column's rect.

**Version 2.3.19** (2026-11-21) records round P3.5b8 (call 46 c), with no row moved, removed or added:
- **"varies" on every declared row** whose field holds different values across the options it varies by (`editor/kit.js`: `row()`
  adds it from the control's path, as it adds the ⚠, so every tab has it): a small passive label after the row's label, no button and no
  click, its tooltip one line per cell, the options by name and the value in the row's words, or "empty" ("Varies by Style · Mode:
  Premium · Light: Tint …"). With the shipped defaults: **App › 1.2** 8 rows (Accent, Roundness, Glass; Icon button's Surface, Chip's,
  Segmented's and Choice's Selected, Small labels), **Guide** 3 rows (7.3 › At most a tour; 7.4 › Talkativeness' The pace and The
  ratio) and 1 word (7.4 › The quiz promise's Says); every other tab none.
- **A word** is marked when its **Audience** cells differ in the scope bar's language (each language always has its own words, so
  Language never marks it): beside the row's label like a row's, or, in a table cell (7.4's Says), in the cell above its box.
- **A row of several fields** names its paths: 7.4 › The ratio (its 3 × 2 table, one mark, a line per field that varies); Places ›
  3.1 The wall › Theme's rows (a module's own segment, `D.wall.theme.*`). A row of several words (3.3.8 › Suggested questions) is one mark
  listing each word that varies.
- **One mark per meaning** on a row: **varies** (the cells differ; the help colour, outlined), the **⚠** (the bar's cell is empty),
  **the look's own value over Premium** with ↺ (App › 1.2's developer-only free colours: a look's token over Premium's, a theme table and
  never a declared field, so never on a row with "varies") and a wall's **Overridden · Reset** (3.1 › Theme, the wall's pick over the
  app's, D23). "varies" is no longer drawn as the scope slot's chip.
- Unity: a small label (`EditorStyles.miniLabel`, "varies") after the field's label in `DrawEditorRow`, its tooltip the cells from
  ProfileValues; a word's beside its TextField's label.

**Version 2.3.18** (2026-11-21) records round P3.5b7c (call 45: how much the mascot speaks), with rows removed and one group added:
- **7.4 › Overall › Talkativeness** (new group, its rows by **Audience × Visit length**, edited with the scope bar, each marked
  "varies" when its cells differ): **The pace (s)** (a tip at most every N s, from one tip's start to the next) and **The ratio** (a
  3 × 2 table: App, Content, Fun × At the start, At the end, with its lines). Overall now reads: Guidance, Talkativeness, Remember across
  visits, Show less, Cue room, Freshness, Ignored three in a row (Double the pace), After a dismissal, Fewer like this?.
- **Removed, and where each went:**
  - **7.4 › Overall › Guidance level** (the presets, Custom and its list): gone; each Audience × Visit length holds its own pace and ratio.
  - **7.4 › Overall › Talkativeness** (Quiet · Balanced · Chatty, the multiplier) and its "In force: …" notes: gone; the name now
    titles the group above.
  - **7.4 › Overall › Help** (the presets' table, Talkativeness's factors): gone; the group's note and its rows' (i) say it in words.
  - **7.4 › Overall › Breathing room**, **At most a minute**, **At most a visit**: → **The pace** (Talkativeness).
  - **7.4 › Overall › Mix along the visit** (3 × 3, s = 0 / 0.3 / 1): → **The ratio** (Talkativeness, 2 points: the start and the end).
  - **7.4 › App / Content / Fun › At most a visit** and **Gap (s)** (each kind's cap and gap): gone. What keeps a tip from repeating is
    the item's own rules (Shows, Again after, Only if, Done when) and the learning; each group keeps its own cap and gap.
  - **App › 1.1 Profiles › Audience › Guidance level**: gone (how much the mascot speaks is 7.4 › Overall › Talkativeness, set with the
    scope bar on that audience).
- Unity: `GuidanceSettings` holds the pace and the ratio as values by Audience × Visit length (one ProfileValues table each:
  `GuidanceSettings.pace`, `GuidanceSettings.ratio.<kind>.start / .end`), read by GuidanceScheduler's state builder.

**Version 2.3.17** (2026-11-21) records round P3.5b7b's first item (call 44 a), with no row moved, removed or added:
- **7.4 › Overall › Show less**: the link it turns on now ends an App tip's words, on their last row (a row of its own only when that
  row is full), its tap area the touch target without making the bubble taller; the row's help says so.
- Call 44 b's plan (the Guidance level by Audience) was replaced by call 45: v2.3.18.

**Version 2.3.16** (2026-11-21) records round P3.5b7 (D3 A, calls 33 f, 34, 42 c, 43), with rows moved and removed, no node added:
- **The guidance's words are content words** (Language · Audience): every word a guidance item owns. In **7.4 › an item › Says**, a
  line for one audience is its word's own cell, written with the scope bar on that audience: the **Per audience** row and its
  **"+ Expert / + Fun"** buttons are removed. **A returning visit** (was Returning visitor) stays a row of Says: a variant on the tip,
  the visit's history, not a profile.
- **What plays for whom is the tags** (one widget, `editor/kit.js` kTags, as v2.3.15): a tip's **Shown** is the first row of its
  **Only if** (7.4; the **Audience** row removed); a game's **Shown** is the first row of its **Who and when** (7.3; **For Expert**,
  **For Fun** and **Tour length** removed); **7.3 Games on the tour**'s own **Shown** replaces its **Expert** and **Fun** rows. Each
  item's and the group's header carries the chip and is dimmed with its reason ("Not on Fun", "Its group: Not on Fun").
- **At most a tour** (7.3) varies by Visit length (call 34: a pace number is a cell): one row, on the bar's Visit length; **At most
  on Quick** and **At most on Deep** are removed.
- **Show less** (call 33 f): a new row in **7.4 › Overall › The visitor's controls** (On an App tip, the default / Off): an App tip
  carries a Show less link that opens the Tips levels, the same value as Settings › The guide › Tips (1.3).
- **A card section's Shown is the tags** (call 43 a): **4.2 › each section › Shown** (kTags) replaces its three-way switch; its
  **On the bar** row keeps On the card and the bar / On the card only. A point's own hide (3.3.7 › Sections on this card) stays.
- **The mascot's first introduction** (7.1 › Who) uses the word box's AI-draft mark (call 42 c): its **Reviewed / Not yet** switch is
  removed.

**Version 2.3.15** (2026-11-20) records round P3.5b6 (calls 21, 34, 42 b), with one foldout removed and one part added:
- **What shows is a set of tags on the content** (call 34; `core/scope.js` scopeShown, the one reader): each block, story row, guide
  step and place carries its **Shown**: a **Visit length** (From Quick, the default · From Classic · Deep only · Never) and its
  **Audiences** (Expert · Fun, both by default). No tag means everyone, so a new item is for everyone. One widget (`editor/kit.js`
  kTags) in the item's own foldout: a block's in **3.3.7 › The blocks** (its slot, first row), a story row's in **3.3.7 › Pages ›
  Story** (its slot, first row), a step's in **3.3.8** (its slot, where its Visit length and Keep rows were), a place's in **3.3.1
  Identity** (a new part, `tags:place`). Two passive signals, no click: a **chip** on a restricted item's row ("Classic+", "Deep only",
  "Never", "Fun only"; on 3.3's POIs list too) and the row **dimmed with its reason** ("Not on Quick", "Not on Fun", a step whose block is
  left out "Its block: Not on Fun") when the scope bar's Visit length · Audience leaves it out.
- **Removed:** 3.3.7's **Shown to each audience** (`m4`, the Hidden / Shown table: its job is each block's own tags); a step's
  **Visit length** select and its **Keep / Skip** (call 21: one way to leave a step out, its Shown's **Never**); App › 1.1 › Visit
  length's rows **A short tour** and **Deep dive** (their help is now the Shown row's: From Classic is left out of Quick, Deep only adds
  on Deep, where a tour lover's Tell me more starts deep; 1.1's Visit length keeps About); the TODO lines "Each block's and row's Shown"
  (3.3.7), "Each step's Shown" (3.3.8) and "The Story block's Story length" (4.3: a story row's own visit-length tag replaces it).
- **Call 42 (b):** 7.2's made tour gains **A first sentence over the limit** beside Words a step: **Kept whole** (the default: said in
  full, its step in the list marked "⚠ runs long: N words over the limit") / Cut with "…".

**Version 2.3.14** (2026-11-20) records round P3.5b5 (calls 33-35, 37 b, 41), with one node removed:
- **The content's words vary by Language and Audience** (`core/scope.js`, the kind `words`): each content word (the story's and the
  term pages' elements, the blocks' texts and Open Row words, the Header's title and line, a section's name, a step's Says, Tell me more
  and After the gesture, the quiz, the guess and the find's words, the suggested questions and the tour's end questions, a term's
  definition, a topic's name, the mascot's introduction) holds a cell per language and audience ("en|fun"); its word box edits the cell
  of the bar's Language and Audience, nothing else; For everyone fills the other audience's empty cell of the same language. The app's
  own words (the word table: CardStrings, Settings, the buttons, the onboarding's question, the audiences' and visit lengths' names, the
  guidance's lines until P3.5b7) stay Language only (the kind `ui`). Fun and Expert read what they read before.
- **3.3.9 Audiences and times is removed** (survey §7 point 5: per-audience columns are a pattern the bar replaces). Its words grid
  goes: each audience's words are edited on their own boxes with the bar on that audience; "Inherited", "Own words N of M", Back to the
  default and "Check: the default changed" go (there is no default audience: an edit on Expert never reaches Fun). **Draft with AI**
  moves to 8.3 the Texts check (a content row of one audience); its draft shows on the word's box as a passive mark, **"AI draft · to
  review"** with the words the draft has that the other audience's have not, cleared by **Still right**. The blocks each audience is
  shown move to **3.3.7 Card › Shown to each audience** (the index's home of a block's Shown) until P3.5b6 makes them tags; a step's
  Visit length stays in its slot of 3.3.8. Places' nodes are 3.3.1-3.3.8 and 3.3.10 (Lenses keeps its number).
- **One word list** (`editor/words-tab.js` `locRefs`): the scope bar's **⚠ n empty** counts every empty word cell (every language,
  every audience for a content word: "EN · Fun"), the Texts check (8.3) lists every word (a content word a row per audience; its
  filter **Empty**), and each word box carries the same ⚠; the Header's title, the topic names, Tell me more, After the gesture, the
  suggested questions and the quiz's, the guess's and the find's words joined the list.

**Version 2.3.13** (2026-11-20) records round P3.5b4 (calls 33, 35, 37 b, 40 c), with no new node:
- **A word is one box, in the scope bar's language** (`editor/kit.js` kWords): every word row of every tab (a part's words in its Aa
  panel, the guidance's Says, jokes and the tour's intro lines, the Story's paragraphs and every element's text, a section's name, the
  Open Row words, the Header's title, a step's Says, Tell me more and After the gesture, the suggested questions, the mascot's name and
  first introduction, the tour's end questions, the quiz's question, answers, why and hint, the guess's question, Don't say it!'s word
  and span, the find's name, a term's definition, the wall's topic names) shows and edits the bar's language only; the "· EN" / "· PT"
  row pairs and the EN / PT columns are gone; the label names the word alone. No data change: the words stay `{en, pt}`.
- **0 · Editor tools › the scope bar** gains the row **The other language under a word** (**Shown**, the default: the same word in the
  other language, muted and read only, under each box / Hidden; `ui.wordOther`), and its **⚠ n empty** counts the wall's words empty in
  the bar's language too (each a link to its row on that language).
- **An empty word shows nothing** (call 37 b): the visitor sees nothing there, never another language's words; its row carries the
  passive ⚠ ("Empty for PT: the visitor sees nothing here."). An optional word (Tell me more, After the gesture, a hint, a definition,
  Don't say it!'s word) is marked only while another language has it; the Open Row words' empty box shows the block's own words (no ⚠).
  A part's Aa button counts its empty words ("⚠ n empty", it said "n missing"). 8.1's **Fallback language** is the language the phone
  opens in when the visitor's is not the wall's.
- **Kept, comparing the languages on purpose:** 8.3 the Texts check (every text, every language side by side, for translators: its
  "missing a language" count stays) and 3.3.9's audience words (P3.5b5 removes them).

**Version 2.3.12** (2026-11-20) records round P3.5b3b (calls 33 d-e, 38, 39), with no new node:
- **Two audiences, Expert · Fun** (EN; PT Especialista · Diversão; "Divertido" stays Playful's name). The scope bar's Audience tab, 1.1's audience table (two columns, Expert (default) and Fun), 1.1 The visitor's defaults (Audience = Expert), 1.3 Onboarding and Settings' "Who's exploring?" name them; Skip opens on the default. **Fun is Family entirely** (its words, Lively, the Family guidance level, its character, nothing hidden; the treasure hunt is Fun only); **Expert takes Expert's words where they were written and Explorer's everywhere else, and Explorer's other values** (the guide's liveliness, First visit, nothing hidden). Expert's words are the texts themselves (the base); Fun's are its own words (3.3.9, Places › 4 · Audiences). A cell keyed by audience re-keys an older config's three audiences on load (Explorer's cell → Expert, Family's → Fun, the old Expert's dropped).
- The guidance levels keep their names (Family, First visit, Expert: guidance options, P3.5b7); the simulator's returning visitor "Expert" is a visitor, not the audience; "Fun on a Solemn wall" is its sixth visitor.

**Version 2.3.11** (2026-11-20) records round P3.5b3a (calls 33 h and 37), with no new node:
- **Design varies only by Style and Mode** (call 37 a). The audience changes only content (the words, what shows, the mascot, the guidance). **1.1's audience table loses Roundness, Density and Ornaments** (it keeps Age band, The mascot, Guidance level, Character); Expert's Sharp and Family's stickers go. The card's named looks (4.1's Top band, 4.2's section start, divider and motion, a section's start) are Style · Mode, each cell Explorer's value; a block kind's default look, the dock, the highlight and the domains' default-look picks are Style · Mode where they are declared.
- **Playful's built-in picks are ordinary Playful cells** (call 33 h): 1.2's Accent, Roundness and Glass with the bar on Playful show and edit Playful's own Cobalt, Round and Solid like any value; no "the look picks …" note, nothing over a cell.
- **An empty design cell shows the style's own value** (call 37 b): the row's ⚠ reads "Empty for Playful · Dark: uses the Playful style's value."; an empty word or picture still shows nothing (⚠ "the visitor sees nothing here").

**Version 2.3.10** (2026-11-20) records round P3.5b2b (calls 33, 35, 36), with no new node:
- **0 · Editor tools › the scope bar** edits on any option: view only, its line and Back to the defaults go (the hold of Only previews keeps its line and **Back to the bar**; its edits land in the bar's options). Two new parts: the row **Filling an empty field** (**For everyone**, the default: a value written for one option also fills every other option's empty cell, never one that has a value / **Only this option**), and **⚠ n empty**, shown only while a cell is empty, which opens the list of every empty cell by field and options, each a link to its row with the bar on those options.
- **Every declared row** shows a passive **⚠** when its cell for the bar's options is empty (its tooltip names the options); a cell is emptied on purpose by clearing the field (Delete on its control, or its text emptied), and a clear is never copied. **Undo** names its step: "Undo: Accent → Garden (Premium · Dark)". No ↺ per field.
- **The dimensions are independent** (call 36 c): the scope bar's lock ("Expert: Deep") and its "· Family's" tag go; **1.1's audience table loses "The theme it opens in" and "The visit length it starts with"**; Settings' Style is Premium · Playful (no Auto). **Mode's visitor default is Phone** (call 36 a).

**Version 2.3.9** (2026-11-20) records round P3.5b2a (calls 32-35), with no new node:
- **0 · Editor tools › the scope bar** is built on call 33's model: five tabs, **Style · Mode · Language · Audience · Visit length**, each listing only its options (no All, no base), the visitor's default marked; **Preview only**, set apart: Text size and Reduce motion; the row **A pick in the phone's Settings** (Moves the bar, the default / Only previews); the **view-only line** ("View only: Mode is on Dark", Back to the defaults). The bar and the phone's Settings are one profile (`P.profile`).
- **1.1 Profiles gains The visitor's defaults:** Style, Mode (Phone · Light · Dark), Language (Phone · the fallback), Audience, Visit length, each the option the phone starts on. Style and Mode move here from 1.2's Theme and mode (1.2 shows them as reference rows); Language is 8.1's Opens in, which moves here (8.1 shows it as a reference row).
- Renames: the theme knob Look is **Style** (the code's `style`, `.ts-style-*`); the follow-the-phone value reads **Phone** (Default mode, Motion level); the guide's Panel option Classic is the **Captions bar** (7.2).

**Version 2.3.8** (2026-11-19) records round P3.4b3 (call 29), with no new node: 1.2's Focus ring value **Halo** is the accent ring itself (3:1 and more, as Accent) with a soft halo outside it at the cue's tint; it was the accent at the cue's tint (2.1:1 in light mode).

**Version 2.3.7** (2026-11-19) records round P3.4b2 (calls 26 and 28), with no new node:
- 1.2's Depth and motion gains **Focus ring** (Accent, the default: the look's accent; Halo: the same accent ring with a soft halo outside it at the cue's tint, call 29, v2.3.8), the outline round a phone control under the keyboard or switch control, and the read-only token **Long** (`--ts-duration-long`, 1.1 s: the glint, the mascot's walk, the demo finger).
- 1.2 › Components › Bubble gains **Form** (Speech, the default, or Floating: a space-4 padding, a space-3 gap, the overlay shadow); the beat card picks Floating in code (G31).
- 1.2 › Components › Panel's **Dark panels' light** is the one dark-panels option (G36): each use picks in code whether it takes it (the guide's panel and teleprompter do; every other panel is None). The guide's own row ("The panels in dark mode", it lived at 7.1 › Speech on screen) goes; 7.1 shows a reference to 1.2.

**Version 2.3.6** (2026-11-19) records round P3.4a2 (call 27), with no new node:
- 7.1's manner gains **Where the mascot waits while the words scroll**: Beside the words (the default; the mascot moves only when the scroll lands or the told line changes) or By the ✦ (it stands behind the ✦ when no room is beside the words). `D.guide.azuWait`.
- The guide's parts (the Guide panel, the beat card, the toasts, the tour end, the game row, the ✦ menu, Ask about the view) are drawn by 1.2's components; their options stay at 7.1-7.5. The props they needed are component props, not Editor rows: the icon button's plain and outline kinds, the toast's offer and stack, the list's menu rows, the panel's bare mode, a full-width button that wraps its words, the small button's 48 pt target.
- 4.6's section icons are 1.2's UI icons (one line set).

**Version 2.3.5** (2026-11-19) records call 25's twelve styles (G13-G24) as round P3.4a built them, each on its existing home (no new node):
- 1.2's components gain four options: the chip row's **Edge fade** (G14), the message's **Cue surface** Ink / Glass (G18), the loader's **Tiles** Azulejo / Plain (G20), and **Small labels**, which drives the eyebrow and every group's Label caps (G23); the segmented control grows with its words and becomes a list of rows when a word does not fit (G22), its thumb on the control edge (G24).
- 1.2's Depth and motion shows **Tint: cue** (60 %, read-only, G16) and the gradient role `--ts-fade-card` (G15).
- 4.6's Page chrome holds the page chips' **Section dot** (Hide on page chips by default, G13).
- Settings' guide groups fill the sheet's named slots (phone, not an Editor row).

**Version 2.3.4** (2026-11-19) takes in the proposals of round P3.3b2, which moved the card's states, cues and panels onto the global styles:
- **1.2's look assets are built** as two parts after Depth and motion: **Fonts** (the library's faces with their role and Unity font key, Aa samples in the four looks, the display face per look as a closed choice of the theme; the marker labels a reference row to 2.4) and **UI icons** (the one line set drawn by `uiIcon()`, each with its name; the icon line read-only). Playful's doodles are not in the Lab yet (W's kids kit): a TODO line for P4.
- **One home for the loader:** the skeleton, tiles and spinner are 1.2's Loading and empty component; 4.6's Loading and states keeps the card's own pick (and its mascot and AR scan states, card-only) with a reference row to 1.2.

**Version 2.3.3** (2026-11-18) takes in the four proposals of round P3.3b1, which built the approved global styles (call 24, G1-G12) and moved the blocks onto them:
- **1.2 owns the Media frame** (the corner, the dim in dark, the arch, the bleed, a caption; every block picture is drawn by it), three new closed choices of the app default (**Block cards**: Medium / Large; **Control edges**: Clear / Quiet; **Shadows**: the shadow set), and two theme metrics shown read-only: the **card gutter** (20, 16 at Compact: Density sets it) and the **tint steps** (7 / 14 / 30).
- **3.1 Theme:** a wall can override Block cards, Control edges and Shadows slot by slot, like the other closed choices.
- **4.3:** a picture element's own Frame and Width set that picture's shape and bleed, and win over 1.2's Media frame.
- **5.2:** the picture viewer's counter is Progress dots with "2 of 4".

**Version 2.3.2** (2026-11-18) takes in the four proposals of round P3.3a, which moved the card's chrome onto the component registry (the Architect's decisions, §8):
- **Next card peek** (4.1) is B's part as rebuilt: at Peek, a chip names the next point in the wall's order, and a tap opens its card at Half. Unity's `peek_next_card` (a slice of the next item) is Card layout's Swipe strips.
- **Page foot (Previous / Next)** (4.6) is one part: "Previous / Next" and "page foot" were two names for it.
- **The card-only parts are registry components** (navigation bar, Locate pin, Open Row, section opener, block frame, page foot, Next up), but 1.2 shows them only as reference rows to their home in 4.1, 4.2 or 4.6; their options live there.
- **P3.3b runs as two rounds** (the developer, 2026-11-18): P3.3b1 builds the approved global styles (call 24, G1-G12) and moves the blocks onto them; P3.3b2 does the card's states, cues and panels. 1.2's TODO line "Fonts and UI icons" is P3.3b2's.

**Version 2.3.1** (2026-11-18) takes in the four proposals of round P3.5a2, which built the outline (the Architect's decisions, §8):
- **The outline's two exceptions** (§0.1): a level-1 node that holds only rows, and a planned node, open as one collapsed line with their count ("7 rows", "4 to do"); a list heading always opens.
- **The POIs list holds only points with a card** (§4.3). A point on the wall with no card is a zone (3.2), never a POI.
- **The wall list's item is named by the wall** ("Ribeira"), so the heading and its item never both say "The wall".
- **Move earlier / Move later are ↑ ↓ buttons** on each row, with those words as their accessible names and tooltips (glossary).

**Version 2.3** (2026-11-18) applies call 23 (`../_4.2_Lab_Merge_Plan.md` §2, "The Editor reads in 2 seconds"):
- **The Editor is an outline** (§0.1): each tab opens on its level-1 nodes, each level-2 part one collapsed line with a count.
- **Every node of the final tree is drawn now**, planned ones dimmed with their round; inside a node, each part not built yet is a **TODO** line naming its round (§0.1). Nothing is grouped into one "Later" line.
- **Places shows three lists** (§4.3): The wall · Zones · POIs. The list replaces the POI picker and holds the POI order (Move earlier / Move later). Experiences and the Library show their lists the same way.
- **Each tab has a first line** (§0.2) that says what it owns and where its border is. The wall's facts are in Places › The wall, never in the marker system.
- **Global Scene is renamed Marker Config** (the developer's pick). The Lab renames it in P3.5a2; Unity's tab keeps its name until Unity resumes (§5.8).
- **The two maps** (§8): every round reads the structure and this index before it plans; the Worker proposes index changes, the Architect decides them and edits the index.

**Version 2.2.2** (2026-11-18) applies the developer's answers to the two decisions v2.2.1 opened (§6.0; asked in §10.7):
- **D31-A: 1.1 keeps only what defines a visit length** (Shown as, About minutes; the audience's start visit length stays an audience column). Each behaviour column becomes a visit-length own value on its own feature's field: POIs at rest → each level's **Shown at rest** (2.2); Story length → the Story block's **Story length** (4.3); the Deep-dive block → the **Deep dive row**'s Shown (4.6); Pointers at most → 1.3 Pointing's **How many** (the "smaller cap wins" rule, DC42, retires); Longest tour → 1.3 Explore's **Longest tour**. Q14's interim tie-break is removed. B's `shortTour` and `deepDive` follow (steps' Shown, 3.3.8; Tell me more, 7.2).
- **D-S7-B: on the peer tabs (Language, Mode) no field carries "Same for every …"**. The Editing line says once what that tab can change; the toast stays. Theme, Audience and Visit length keep the per-field mark.
- The three items that waited on D31 are re-routed (§10.8): each lands once.

**Version 2.2.1** (2026-11-17, re-checked) is an independent re-check of v2.2 by a reader who did not write it (§10.7): 40 new scope-bar items and the 9 items v2.2 moved, routed through §3 as written; the structural checks; the 12 questions the organisation mock's builder raised. It applies clarifications, sharper boundaries, tie-breaks and missing rows only, and opens two decisions (D31, D-S7, §10.7; both answered in v2.2.2).

**Version 2.2** (2026-11-17, the scope bar) applies the developer's answers to the profile context study (`research/PROFILE_CONTEXT_EDITING.md` v2, §7.13; answers in §6.0):
- **The profile bar becomes the scope bar** (§4.0): five edit tabs (Theme, Mode, Language, Audience, Visit length), each starting at **All**; picking a value tints the Editor, and every edit lands in that profile. Text size and motion are preview only. A View only switch; no Auto.
- **A new rule, "Profile values"** (§1.4): the framework declares per field what it may vary by; the bar decides where an edit lands; no per-field override button; peers and layers; the marks, ↺, the tab counts, "Check", the toast; precedence; storage "peers inside, layers outside".
- **D23 slot by slot** (§1.1): a wall's own value replaces the app's one slot at a time.
- **New views** V9 (What a theme changes), V10 (Profile differences), V11 (What a visit length changes) and V12 (3.3.9 becomes a review view); V8 is a view again (§1.6).
- **One home for profile values:** an audience's picks, its words and a block's or step's **Shown** live on the field at its home, as that profile's own value. 1.1 keeps the definitions and the reviews; 3.3.9 keeps the review (D26 amended).
- **D16, D24 and D26 amended; D30 answered** (D-S5); Q6, Q8, the glossary, §5.8 (Unity) and the inventory follow. The re-check is §10.6.

**Version 2.1** (2026-11-17, verified) applies the developer's answers to D18-D28 (§6.0; D23 as a hybrid the developer proposed) and a second, independent verification (§10): every test item re-routed through §3, the structural checks, and the fixes they needed. No "PROPOSED" or "pending" mark is left; two new questions were opened (D29-D30, §6.2; both answered since).

**Version 2** (2026-11-17) consolidates six audits of version 1 (`research/editor_index_audit/A1`-`A6`). Changes from version 1:
- **A new decision tree** (§3, questions Q0-Q14). It is A5's proposal plus the other audits' fixes. Each question ends in one node, or in a sub-rule that ends in one node.
- **Every item the audits found not OK now has one home** (§5, with the audit numbers). 305 items are placed directly. 37 wait for a decision and have a provisional home.
- **The rule is sharper** (§1): users versus readers, look assets, the parts of a media item, the app-versus-wall tie-break.
- **The glossary resolves every collision the audits found** (§2.3).
- **A new table, "Planning text superseded"** (§5.6), so builders stop following old homes.
- **Citation errors fixed** (§9.1).
- **11 open decisions, D18-D28** (then §6.2; answered in v2.1, §6.0, and kept in §6.4). Anything that adds a node, reverses an accepted decision or changes a tab's role is written there as **PROPOSED**, never applied. What v2 applied directly is listed in §6.1.

**Sources read** (read only, 2026-11-17):
- version 1 of this file;
- the six audits: A1 (the merged Lab's Editor, B, 181 items), A2 (the frozen World Editor Lab, W, 314 items), A3 (Unity's POI Editor, 155 items), A4 (planned and future features, 96 items), A5 (the decision tree, 80 items, fixes F1-F23), A6 (15 ambiguities found while building the mock v3);
- `../_4.2_Lab_Merge_Plan.md` §2 and §5 (calls 4, 7, 10, 11, 13-19);
- `research/EFFECTS_ORGANISATION.md` §1, §5, §7, §8.

The code was not re-read for version 2. New file:line citations come from the audits, which read the code on 2026-11-17.

**Marks:**
- **From:** B, W, U, M (the mock) or **new**.
- ✱ **duplicate:** two places own the same thing. ⚡ **conflict:** one thing is split, or one word names two things.
- **(guess)** marks an inference, not something read in code or a decision.
- **PROPOSED (Dn)** marks a node or a move that waits for the developer's decision Dn (§6.2). The text says where the item lives until then (its **provisional home**). Version 2.1 has none left.
- **D1-D31** are decisions (§6); all are answered (D29-D30 in v2.2, D31 in v2.2.2). **D-S1-D-S7** are the scope bar's decisions (§6.0); all are answered (D-S7 in v2.2.2). None is open. **E1-E8** are the rule's exceptions (§1.3). **V1-V12** are the cross-cutting views (§1.6).
- **[D]** a definition branch, **[I]** an instance branch, **[V]** a view, **[R]** rules (§1.4).
- **LAB** a row only the Lab has. **DEV** a developer row that also exists in Unity (it never ships to visitors).
- **A1 #12** means item 12 of audit A1. **F7** means A5's fix 7 unless another audit is named.

Paths: `B:` is `proj_guides/_4.2_TileStories_Lab/lab_src/src/`, `W:` is `proj_guides/_archive/_4.1.2_Prototype/lab_src/js/`,
`U:` is `TileStories/Assets/Framework/Editor/POIEditor/`, `M:` is the mock file. `Runtime/…` and `R:` are under `TileStories/Assets/Framework/`. `WCD` is `R:Core/WallConfigData.cs`, `CCD` is `R:Core/CardConfigData.cs`.

---

## 0 · The tree at a glance (the target)

The eight tabs and their order were accepted on 2026-11-17 (D2 + D7, call 19). The nodes D18-D28 add were accepted the same day (§6.0).

**0 · Editor tools** (outside the tabs, numbered: D18) · Undo / Redo, the wall picker and Save, **the scope bar** (the editing scope for every tab, v2.2), Profile differences [V], the preview bar, the Scene view, the steps and accordion bars, Find, the assistant's panel (later), Unity's developer chrome. A tab gets a Test node only when it gets its first whole-tab tool (today: 2.7, 4.0, 7.6).

1. **App** · the app around every wall
   1. Profiles [D] + [R] · audiences and visit lengths (their definitions), the interests' emphasis rule; Try as a visitor; What an audience changes [V], What a visit length changes [V]
   2. Design system [D] · What a theme changes [V]; the theme per mode (colour, type, spacing and shape, depth, motion and touch) and **the app's default** (theme, mode, depth, motion level: what a new wall starts with, D23); fonts and UI icons; the UI components shared by several screens or by screens and cards, each with options, declared properties, words (Aa) and demo; Free colours (LAB)
   3. Screens [I] + On-tap looks [D] · Start, **Onboarding (the whole first run, D28)**, Main AR screen, On tap (with **its looks** [D]), Explore menu, Settings and You, Capture and share (planned), **Album (D21)**
   4. Sound and haptics [D] · UI sounds, haptics, feedback events, the audio mix
   5. Policy [R] · what plays at once, device tier and comfort, the visitor gate (read only), the second reviewer, the pack tier budgets and the Wi-Fi rule (the packs: 5.5, D22)
   6. On every wall [I] · App-level Media here; App media (several walls only); cross-wall routes [V]. (Looks shared by several walls sit in each domain's "On every wall" group, D27.)
   7. Feedback [D] · what the visitor tells the museum and what the app measures: the form's service, Suggest a correction · Add something, when the opinion is asked, study mode (SUS, UEQ-S, the experiments), automatic metrics and the consent's words; the Lab's live log
2. **Marker Config** [D] (was "Global Scene") · the wall's marker system: how every marker looks and behaves
   1. Categories (and their interest labels)
   2. Hierarchy Levels (layers, picks, each level's own declared values)
   3. **Labels and tags** (was "Labels, Text & Fonts"; the marker label looks and **the one family of tag looks**, D25)
   4. Markers · the marker looks, the wall's default picks (**they vary by Style and Mode**, call 37 a; on All, one column per theme, D24 amended), badge categories, the condition scale, **Symbols**
   5. Orientation · LOD · Zoom · Displacement
   6. Select, Filter & Search (behaviour, and the finding parts with their Aa)
   7. Test (was "Test & validate")
3. **Places** [I] · three lists: **The wall**, **Zones**, **POIs** (the list holds their order)
   1. The wall · identity, Tracking, standing spots, budget, rights, Start from a kit, **Media**, On the wall, Everything on this wall [V], **Questions** (about several places, D19), **Theme** (the app's default, or this wall's declared override, slot by slot, D23)
   2. A zone · its shape, **Media**, On the wall
   3. A POI · 1 Identity, 2 Position and shape, 3 Marker look, **4 Media**, 5 On the wall, 6 Buttons on tap, 7 Card, 8 Guide script (with its Questions), **9 Audiences and times** [V] (a review view, D26 amended), 10 Lenses
4. **Detail Card** [D] · the design every card and page follows
   0. Test (LAB) · 1. Card · 2. Sections · 3. Blocks · 4. Motion and card effects · 5. Templates · 6. Card Controls · 7. See it as
5. **Library** · the wall's media, across every home, and the wall-wide media tasks (D22)
   1. All media [V] · 2. Media looks [D] · 3. Framework stock (read only) · 4. Wall Kits (copied) · **5. Packs** [R] · **6. Labels, credits and partners** [R] · **7. Authoring** [R] (later)
   - help, not a section: the Kinds and cues reference
6. **Experiences** [I] · across places, in an order or with a goal
   **0. Shared rules** [R] (D21) · 1. Routes · 2. Games (each with its **Media**, D20; **Collections**, D21) · 3. Moments
7. **Guide** [D] · the mascot and everything it says or does on its own
   **0. Media** (D20) · 1. The mascot · 2. The tour · 3. Games on the tour · 4. The mascot speaks up · 5. Ask the mascot · 6. Test (LAB)
   - read only: Lines that play media [V]
8. **Languages & Terms** · the wall's languages and its shared words
   1. Languages [D] · 2. Terms [D] · 3. Texts check [V]

### 0.1 · How the Editor draws this tree (the outline, call 23)

The developer must see in 2 seconds what each tab holds and how it is organised.
- **A tab opens as an outline.** Under its first line (§0.2), its level-1 nodes are open, and each level-2 part is one collapsed line: its name, a short sub (what it holds), and a count where it lists things ("12 POIs", "7 parts"). Nothing deeper opens by itself. **Two exceptions** keep the first sight free of fields: a level-1 node that holds only rows (no level-2 parts), and a planned node, stay one collapsed line with their count ("7 rows", "4 to do"). A list heading (§4.3) always opens. **The first visit costs more clicks, and that is accepted** (the developer, 2026-11-18): a POI's card blocks are 4 clicks the first time (Places › the POI › 3.3.7 Card › The blocks), then 1, because the Editor remembers; no jump link is added. The Editor remembers what the developer opened. Open to level and Find stay as tools.
- **A list tab shows its list.** Places opens on three headings, **The wall**, **Zones** and **POIs**, each list's items collapsed; a POI opens on its own sections (3.3.1-3.3.10), collapsed. Experiences opens on Shared rules, Routes, Games and Moments; the Library on its sections, with All media as a list. The list's order is the data's order (Move earlier / Move later, §2.3); there is no separate picker.
- **The final tree is drawn now.** Every node in §4 is in the Editor, in its place, whether built or not. A **planned node** (nothing built) is dimmed and marked with the round that builds it ("PLANNED · P5.3"); opened, it lists its parts as TODO lines. A **partly built node** shows its built parts, then one **TODO** line for each part of its "Owns" column not built yet, naming its round. Planned nodes are never grouped into one "Later" line.
- **Edit in place, next to the thing (call 75, the developer: "very important, for everything").** A list of things is drawn as its accordion directly, never as a summary table with the accordion after it: each collapsed row is the table's line (its symbol, its name, its key values, its count of users), and opening it edits that thing right there. Every option, word and demo sits inside the element it configures, next to it (element- and domain-centric, as the code is): never split into a second place, a separate settings list, or a summary that repeats the rows. A cross-cutting view (§1.6) reads the homes and links back; it never holds an editable copy.
- **The parts and their TODO lines come from this index.** The Lab's `editor/tree.js` places every part on its node; a TODO line's text is the part's name in the node's "Owns" cell. When a round builds a part, its TODO line goes.

### 0.2 · Each tab's first line

Each tab opens with one line under its name: what it owns and, where it borders another tab, what it does not.

| Tab | Its first line |
|---|---|
| 1 App | The app around every wall: profiles, the design system, the screens, sound, policy and feedback. A wall's own values are in Places › The wall. |
| 2 Marker Config | How every marker on this wall looks and behaves. A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall. |
| 3 Places | The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library. |
| 4 Detail Card | The design every card and page follows. A place's blocks and words are in Places › its POI › Card. |
| 5 Library | All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A record is edited here; its uses name it. |
| 6 Experiences | Routes, games and moments across places, in an order or with a goal. The places themselves are in Places. |
| 7 Guide | The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script. |
| 8 Languages & Terms | The wall's languages and its shared words. Every other word is edited where it is used. |

---

## 1 · The ownership rule

### 1.1 · The rule

> A thing lives at the **lowest common owner** of everything that uses it. It is edited there: that is its **home**.
> Every other place shows it as a reference: "Paço · 3D viewer · Edit in the Paço ›".
> When a second owner starts using it, the Editor **offers** to move it up one level ("Move up", one Undo step; accepted, call 19). It is never copied.

**Who counts as a user** (new in v2, F13; A6 #1-#3):
- **Users are places** (a POI, a zone, the wall, the app) that show or play the thing in their own Media here or on their own card.
- **Readers never move a home.** Routes, games, moments, the Guide, audiences and views read a place's things. A route stop that shows the Paço's 3D model, a quiz rally that asks the Paço's questions, a guide line that fires the Paço's animation: the thing stays in the Paço.
- **Links and cues are not users.** A link ("Show it on the wall") is an action of its source Media here (EFFECTS §8.12). A cue says when something plays.
- **A new item's home** is the lowest place that holds every place using it. **An existing item stays where it is** until the author moves it (D15). Meanwhile both places show "Outside its home".
- **Containment:** a zone holds a POI only when the POI's position lies inside the zone's shape. Otherwise the next owner up is the wall.
- **Experiences own only their own things:** a route's or a game's page-only media and words (EFFECTS §8.14).

**Two questions give the home:**
1. **How low?** List the users (places, above), then take the lowest owner that holds them all: block → POI → zone (by containment) → wall → app → framework. EFFECTS §1 says the same for uses: "a use picks a preset at the smallest scope that holds everything it touches" (`EFFECTS_ORGANISATION.md:17`).
2. **Which domain?** At that level, take the tab of the system that draws it:
   - markers, their labels, tags and symbols → Marker Config;
   - cards and pages, and the parts only cards use → Detail Card;
   - the screens around the wall, the UI parts several screens share, the theme → App;
   - the mascot, and the UI only the guide draws → Guide;
   - **a media file or component → the Media of the place it belongs to** (Places, a route, the Guide). Only **media looks** live in the Library. (Version 1 said "media → the Library": that was wrong, A5 S1.)
   - one place → Places;
   - one route, game or moment → Experiences;
   - the wall's languages and shared words → Languages & Terms.

**The app default and the wall's own value** (D23, accepted 2026-11-17, for every setting): a setting's **app default** lives in App (in the node of its domain: the theme's in 1.2, the On-tap layout's in 1.3). It is the value a new wall starts with. A wall that needs another value sets a **declared override**, shown on the wall's own node ("Overridden · Reset"); the data stays per wall. Q14 states it as a tie-break.
- **Slot by slot** (v2.2): a wall's own value overrides the app's **one slot at a time**. A slot is the base (All) or one profile's own value (Playful's, Family's; §1.4 Profile values). The app holds "All: Plain, Playful: Doodle"; the wall sets All to Gold; a Playful visitor on that wall still sees Doodle. The wall's field on All shows "Playful differs: Doodle (from App) ↺", and each wall slot carries its own "Overridden · Reset". Every slot the wall has not touched keeps following the app. The same holds for a hierarchy level's value (2.2) over the wall's default (2.4), and for a POI's value over the level's and the wall's.
- **A field keeps its declaration at every owner that sets it** (v2.2.1): a level's or a POI's pick of a field that varies by theme may hold Playful's own value too. A Playful own value at the wall's default reaches every level and POI that has not set Playful's; their field on All shows "Playful differs: Storybook (from the wall) ↺".

This is how the developer's code analogy maps:
- **Places and Experiences are the entities' pages.** Each POI has its identity, media, card, script and words.
- **Marker Config, Detail Card, App › Design system and Guide are the domains' shared parts.** They are the components a POI's page uses.
- **No tab is a type folder.** Version 0 had two (one Library › Looks list, and "translations → Languages & Terms"). Both stay removed.

### 1.2 · Checked against every kind of thing

| Thing | Its users | Lowest common owner → its home | Holds? |
|---|---|---|---|
| Media file | the places that show it | that place → Places › the place › Media (`media/pois/<poi>/`, EFFECTS §7) | Yes |
| Media component, with its configuration (D9) | the places whose Media here show it | that place → its Media. A route's page-only media → Experiences › the route (EFFECTS §8.14). A wall effect with no file is a component too (EFFECTS §8.17). | Yes |
| A part of a media item | — | configuration → the component's home; presentation → its media look (5.2); placement → the Media here; a link → its source Media here. See §2.2's table and its "why" test. | Yes (new, A2 F6, A4 B.2) |
| Media look ("3D viewer · Kids") | every component of that kind on the wall | the wall, media domain → Library › Media looks | Yes, with E1 |
| Marker look, label look, tag look | the levels, POIs and On-tap layouts that pick it | the wall, marker domain → Marker Config › Markers, › Labels and tags (one tag family, D25) | Yes, with E1 |
| Card-part look (element look, block layout, card motion, interaction, card effect) | blocks on every card and page | the wall's card design → Detail Card | Yes, with E1 |
| On-tap look (layout, button group) | the levels, the POIs, the app's default | App › Screens › On tap (a layout picks its tag look from 2.3, D25) | Yes, with E1 |
| **Look asset** (a file a look draws with: font, UI icon, marker symbol, ring sprite, edge strip, imported motion file, UI sound) | the looks that use it | the look's domain, at the wall or higher: fonts and UI icons → 1.2; symbols and ring sprites → 2.4; strips and motion files → 4.4; UI sounds → 1.4; the mascot's models and pictures → 7.1 | Yes, with E1 (new, A3 step 8b, F12) |
| Theme tokens and UI components | everything | the app → App › Design system | Yes |
| Template, Wall Kit | none live: it is copied | Detail Card › Templates; Library › Wall Kits | E2 |
| UI word ("Read more") | its UI part | the part's foldout, Aa, every language, at the part's definition | Yes (`B:editor/texts.js:2`) |
| Content word (the Castelo's "The Story" text) | its block | Places › the POI › Card › the block, one box in the scope bar's language (v2.3.13) | Yes (`B:editor/components.js:127`; `CCD:422`) |
| Words inside a component (hotspot labels, animation names, link and button labels) | the component | the component's fields, every language, at its home | Yes (new, A6 #14) |
| A translation of either | the same word | the same field: a language is a field, not a place | Yes, plus the Texts check (V1) |
| A POI's name and summary | its marker, card, search, the guide | Places › the POI › Identity, every language | Yes (DC34) |
| A fact about a place (category, level, condition, readiness, solemn) | its marker, card, filters, the guide | Places › the POI › Identity | Yes (new, A3 S8, A2 F12) |
| Term, synonym group | search, every card, the guide | Languages & Terms › Terms | Yes, with E7 |
| One POI's extra search words | search | Places › the POI › Identity › keywords | Yes (F6) |
| Language list | every word | Languages & Terms › Languages | Yes |
| A tour step's line, a remark or joke about one place | that place | Places › the POI › Guide script | Yes (F15) |
| A line no single place owns (a tip; a wall-wide or zone remark) | the mascot | Guide › The mascot speaks up | Yes (A6 #13) |
| A route stop's line | that route | Experiences › the route | Yes |
| Quiz question about one place | the tour's quiz, rallies, a Knowledge Check (readers) | Places › the POI › Guide script › Questions | Yes (D12) |
| Quiz question about several places | the tour's quiz, rallies, Knowledge Check blocks (readers) | the wall (a zone holds no questions) → Places › the wall › Questions (D19) | Yes |
| The guide's music tracks and voice recordings | the guide | Guide › 0 · Media (`media/guide/`, D20) | Yes |
| A game page's own media | that game | Experiences › the game › Media (`media/games/<game>/`, D20) | Yes |
| A rule or default shared by every route, or by every game of a type | every route or game of that type | Experiences › 0 · Shared rules (D21) | Yes |
| A pack, a label rule, a partner, an authoring job | the wall's media | Library › 5.5, 5.6, 5.7 (D22) | Yes |
| A word that changes by audience or visit length (on a part, a block or a step) | its holder | the same word field: the holder declares that the word varies by audience and visit length; Family's or Quick's version is that profile's own value, edited with the scope bar (§1.4 Profile values; D26 amended) | Yes |
| A profile's own value of any field (Playful's default card edge, Fun's pace, a block's Shown on Quick) | the field's holder | the field itself, at its home: an own value beside the base (All). The views V8-V11 list them; they never store a copy | Yes (new, v2.2) |
| The definitions of an option (an audience's name, age band; a visit length's name and About minutes; never a style or a visit length per audience, call 36 c) | every field that varies by it | App › Profiles (1.1), E7; not scoped by the bar ("Defines every audience") | Yes |
| What a visit length changes in a feature (which levels show at rest, how much of a story the card shows, the Deep dive row, how many pointers, the longest tour Explore lists) | that feature | the feature's own field, as Quick's, Classic's or Deep's own value: 2.2, 4.3, 4.6, 1.3 (D31, 2026-11-18; never a column in 1.1) | Yes (v2.2.2) |
| A look several walls share | the walls that pick it | the "On every wall" group of its domain's look list (D27) | Yes, E1 |
| Cue, kind, gesture, action type, record schema | every use | code → help where it is chosen | Yes |
| Marker defaults (per-category, per-level tables) | every marker of the wall | Marker Config | Yes |
| Route, game, moment | itself; it references places | Experiences › it | Yes |
| Hunt target | one game | a zone (EFFECTS §8.1) → Places › the zone | E5 |
| App policy, the visitor gate | every wall | App › Policy | E3 |
| A wall's budget value, tracking, rights | the wall | Places › the wall | Yes |
| Framework and app defaults (words, looks, stock media) | every wall that keeps them | shown read only at the thing's home | E4 |
| Category, level, badge, condition, section, topic tables | every marker, card, search, filter | named homes, E7 | E7 |
| The theme's app default, and a wall's own theme values | every wall; one wall | the default → App › Design system; a wall's other value → a declared override on Places › the wall › Theme, slot by slot; stored per wall, `D.wall.theme` (D23) | Yes (the app-default pattern, §1.1) |

### 1.3 · Exceptions: where the rule bends, and why

| # | Exception | Why |
|---|---|---|
| E1 | **Looks and look assets never go below the wall.** A look used by one POI still lives in its domain tab, shown "Used by 1". A symbol made for one POI joins the wall's symbol set (2.4). A look several walls share moves up to the "On every wall" group of the same domain list (D27), never to an App bucket. | A look exists to keep things the same. A look owned by one POI is a per-POI override in disguise: "Values are never overridden one by one per POI" (`_4.2_Lab_Merge_Plan.md:59`). Each look carries a Calm and a Reduced form and a cost (EFFECTS §1). One-use looks show "Used by 1" and the domain's list can filter "Used by 0 or 1" (A6 #8). |
| E2 | **Copied arrangements live where they are picked from:** card, block and page templates in Detail Card › Templates; **Wall Kits** in Library › Wall Kits (amended, F20). They are applied at the instance (Places › the POI › Card, an Experiences page, Places › the wall › Start from a kit). Detail Card shows "Picked in" links (A6 #9). | A copy has no live users to own it. |
| E3 | **App policy and the visitor gate have no lower owner on purpose.** | A wall may only be quieter, never louder (EFFECTS §1). |
| E4 | **Framework and app defaults have no owner in the Editor** (amended, A3 T5). They show at the home of what they default: a word's placeholder and ↺, a look's "based on vN". The app's own wording of a word (the app's string table) is the middle level of the chain: it is edited at the same Aa with the scope "On every wall". | Unity's word chain: wall → app → framework (`CardStrings.cs:4-10`). |
| E5 | **Everything with a position lives in Places,** even when one game or route is its only user (a hunt zone). | One map, one georeference and one budget per place. |
| E6 | **The rule decides where you edit, not which file stores it.** One `config.json` per wall and one `CardStrings.asset` stay. Media files are the one case where the home is also a folder (EFFECTS §7), so Move up moves the file. | Splitting files per POI would harm saving, Undo and loading. |
| E7 | **Wall vocabularies are shared by definition.** Each has a named home (sharpened, A5 S5): categories and interests' labels 2.1; levels 2.2; badge categories and the condition scale 2.4; sections and families 4.2; topics 4.7; partners 5.6; Terms and synonym groups 8.2; audiences and visit lengths 1.1. A new vocabulary lives in the tab whose feature it was made for. A vocabulary row may hold its own values (a level's size): it is a definition row, not a look (A3 G24). | A per-place copy would split one vocabulary in two. "Uses them most" (v1) cannot be measured. **P10.7t (call 145 g):** interests are the wall's interests (8.2, kind Interest), tagged on the blocks and rolled up to the place (`placeInterests`); categories are what a place is (2.1). The topics list (4.7) is no longer a home: 4.7 reads 8.2. |
| E8 | **A cross-cutting task gets a view, not a home** (§1.6). | Translating a wall, auditing licences and checking the budget need many homes at once. |

### 1.4 · Definitions and instances

The developer's addition (2026-11-17): "For UI components we can also have tabs that define components (buttons, icons, elements, blocks, pages) with style and composition. The client simply uses the instance and, if it wants, overrides something."

| Tab · branch | Role | What it defines or holds |
|---|---|---|
| App › Profiles, Policy | **[D]** + **[R]** (Profiles: the audiences and visit lengths are a vocabulary, E7, plus the interests' rule and the views V8 and V11); Policy **[R]** | the audiences and visit lengths and their definition columns (a visit length: Shown as, About minutes; D31); what each one changes elsewhere is listed by V8 and V11 (v2.2: those values live on their fields; v2.2.2: a visit length's behaviours too, D31); how much plays at once |
| App › Design system | **[D]** (+ V9, a view) | tokens, look assets (fonts, UI icons), the shared UI components |
| App › Screens | **[I] + [D]** | the app's screens (instances); On tap also defines its looks [D] |
| App › On every wall | **[I]** | App-level Media here and App media |
| Marker Config | **[D]** | the marker system: looks, tables, defaults, symbols |
| Places | **[I]** | the wall, zones and POIs: picks, uses, cards, content, media, facts |
| Detail Card | **[D]** | element looks, block kinds, block layouts, card motions and effects, card controls, templates |
| Library › All media | **[V]** | every home's media |
| Library › Media looks | **[D]** | each media kind's looks |
| Library › Framework stock | read only | the framework's media |
| Library › Wall Kits | copies | sets of looks and Media here copied onto a wall |
| Library › Packs, Labels, credits and partners, Authoring | **[R]** | the wall's media rules: what downloads when, how media is labelled and credited, how media is generated (D22) |
| Experiences › Routes, Games, Moments | **[I]** | routes, games, moments, their pages and their media |
| Experiences › Shared rules | **[R]** | the defaults every route, or every game of a type, starts with (D21) |
| Guide | **[D] + [R]**, and instances of its own | the one mascot, its behaviour, its rules; its own lines and its Media (7.0) are instances it owns |
| Languages & Terms › Languages, Terms | **[D]** | the wall's languages and shared vocabulary |
| Languages & Terms › Texts check | **[V]** | every visitor word |

**The developer's list, mapped:**
- buttons, icons, controls and sheets used by several screens → App › Design system;
- elements (title, paragraph, caption row) → Detail Card › Blocks (element looks); picture and media rows → Library › Media looks;
- blocks → Detail Card › Blocks;
- pages → Detail Card › Card, Sections, Card Controls, Templates.

**Overrides: the rule (D17, accepted in call 19), with v2's clarifications.**

| Rule | Detail |
|---|---|
| **Declared properties only** | A definition lists what an instance may set: its content (text, a media or icon swap), show / hide of a declared part, a declared variant, and for a use: intensity, placement and cue. Everything else stays the definition's. |
| **Intensity is for the wall only** | EFFECTS §8.4 (accepted): in cards and pages, Calm and Reduce Motion pick the variant, and intensity does not apply. Placement is the anchor, offset and corners on the wall; in a card the block's position is its placement (A4 C2, A6 #6). A Unity row Motion's "strength" is a declared property of the card motion (4.4), not a media intensity. |
| **A media swap is content** | On a block, choosing which component a Media here cell shows is content, not an override (A6 #5). |
| **An undeclared change is a new variant** | "Save as a new look…" makes a named look at its owner (E1), prefilled with the change. It copies the changed values onto the same framework base, so variants stay one level deep (EFFECTS §5.5; A4 C3). Duplicating a look to make a new named look is allowed; copying a thing to give it a second home is not (A2 F33). |
| **Every override is visible** | On the instance: "Overridden · Reset" (bold + blue bar + ↺, `_4.2_Lab_Merge_Plan.md:60`). On the definition: "Used by N · N overrides" (V3, a widget on every definition, not a view). |
| **Templates and Wall Kits are outside this rule** | They are copied. |

**Checked against what exists:**

| Where | What it does today | Fits? |
|---|---|---|
| Unity block instance | `variant`, `display`, `emphasis` and field values per block (`CCD:402-415`), falling back to the Block Library (`CCD:369-389`) | **Yes:** declared properties. |
| Unity Component Overrides | a block overrides Page chrome switches and the Open Row words (`R:Blocks/Elements/BlockSurfaces.cs:72`, `CCD:145-148`) | **Yes** (DC33). |
| Unity element rows (new in v2, A3 S33-S34) | each row sets the element kind's closed **Row options**, a Motion (effect + strength) and a Tap (`U:SpecificMarker/…ElementRowEditor.cs:37-76`) | **Yes:** declared properties. Unity has no named element looks yet; when added, a row picks one. |
| B's linked block layouts | "A pattern owns its rows' styles; a marker only fills its content" (`B:editor/components.js:106`) | **Yes.** |
| B's element looks | a row picks a named look; a new one is a copy (`B:editor/shell.js:72`) | **Yes.** |
| W's per-POI On tap values | distance, tag, action, focus per POI (`W:23_tab_specific.js:123-127`) | **No:** each becomes a pick of a named On-tap look (DC21). |
| W's per-row Wall Life Reduce motion | a use stores its own reduced state (`W:22_wall_life_rows.js:58`) | **No:** removed; the look declares its Reduced form and still (call 18; A2 F25). |
| Unity UI Toolkit | `<AttributeOverrides>` on UXML instances (general knowledge, not verified here) | **Yes,** if each view's options class lists the declared properties. |

**Profile values: the scope bar's rule (new in v2.2, accepted 2026-11-17; `research/PROFILE_CONTEXT_EDITING.md` v2 §6-§7).** A field may hold a different value per profile (Playful's card edge, Family's words, Quick's Shown). There is no per-field opt-in and no override button: **everything follows the bar** (P1).

| Rule | Detail |
|---|---|
| **The bar decides where an edit lands** | "An edit lands in the slot named by the bar's tabs, for the options the field declares; for every other option it lands in All." Each of the five edit tabs (§4.0) starts at **All**, which edits the **base**: the value every profile uses unless it has its own. Picking a value (Playful) tints the Editor, and every edit lands in Playful's **own value**. |
| **The framework declares what a field varies by** | In code, per field definition (Unity: `[VariesBy]`, §5.8), never by the author. A field ignores the options it does not declare: while the bar is on one, it shows "Same for every theme" (or audience, visit length). **On the peer tabs (Language, Mode) no field shows that mark** (D-S7, 2026-11-18): the Editing line says once what the tab can change. The declared families are in the table below. |
| **Peers and layers** | **Peers** (Language; Mode for the theme's tokens, every token a mode may change, colours, shadows, blur and scrim alike, and for a picture's optional dark version): every value has its own box. The bar shows one option, so only its box shows (v2.3.13: a word is one box in the bar's language), the other language as a muted read-only line under it (the scope bar's "The other language under a word"); an empty box is ⚠ and counted in "⚠ n empty". **Layers** (Theme, Audience, Visit length): a base plus a few own values. On All the base shows, with a chip per profile that differs ("Playful: Doodle ↺"); on a value, that profile's value: its own, or the base in grey "from All". ("Peer" and "layer" are doc and code words; the screen never says "layer" for them, §2.3.) |
| **The phone shows what you edit** | On All the phone shows the base (for the peers: the wall's Opens in language and Default Mode, named beside All: "All · phone: EN"); on a value it shows that profile. Text size, Motion (the visitor's Reduce Motion pick, not the author's motion level) and the Screen reader stand-in are **preview only**: never an edit target. **Theme on All** previews the base, even on a wall that opens in Playful (otherwise an edit on All would land where the phone does not show it); the bar says so beside All ("All · this wall opens in Playful"). |
| **The marks** (one widget, every tab) | **Base**; **From All** (grey italic); **Own** (bold label + blue bar + "Playful ↺": the same look as D17's "Overridden · Reset"); **Same for every …** (a neutral tag, on the Theme, Audience and Visit length tabs only; on Language and Mode the Editing line says it once, D-S7); **Check** (amber: "All changed since: was Plain, now Gold · Keep · Use All's"); **Conflict** ("Family's words win over Quick's here", opens both); **Defines an option** (1.1, 8.1: columns, not scoped); **View only** (every field disabled, in the bar's tint). |
| **↺ and Use for all** | ↺ on the field, or on a chip in All, clears that profile's own value (back to All's). **Use for all** makes the value All's and removes the own value; if another profile still has its own, the toast says so ("Premium keeps its own: Classic ↺"). **Where Use for all is offered** (v2.2.1): in the toast, in the views (V8-V11), and in the Own mark's small menu ("Playful ↺" opens: Back to All's · Use for all themes), so an own value written earlier can still be made everyone's without a toast. **On a combined own value** (Family + Quick), Use for all makes it the base for everyone and removes that combined value; own values of Family alone or Quick alone stay, and the toast names them ("Family keeps its own"). |
| **The toast** (D-S2) | Only when an edit **creates** a new own value ("Saved for **Playful** only. Every other theme keeps **Plain**. Undo · Use for all themes"), or **changes everyone while the bar is on a profile** ("Saved for **every theme**: this setting is the same for all themes. Undo"), the peer tabs included ("Saved for **both modes**", "Saved for **every language**": with no per-field mark there, the toast is the warning, D-S7). Never on All, never when editing an existing own value. One at a time, under the bar. Undo names the scope: "Undo: Card edge → Doodle (Playful only)". |
| **Combined slots** | With two layer tabs off All, on a field that declares both, the write lands in the combined slot ("Family + Quick ↺"). Words and Shown declare audience and visit length; default-look picks, the wall's closed theme choices and some component options declare theme and audience, so "Playful + Family ↺" can exist on them too (v2.2.1: v2.2 said only words and Shown, against its own table). |
| **Which own value wins** (D-S3) | (1) The own value that names the most options (Family + Quick beats Family). (2) Ties: **Theme, then Audience, then Visit length**, with a Conflict mark wherever this rule decided. (3) **Owners**, slot by slot: a POI's own value beats its hierarchy level's, which beats the wall's, which beats the app's, which beats the framework's (D23, §1.1). ("Owners", not "levels": a level is a hierarchy level, 2.2.) (4) Peers last, **one box at a time**: for each language, the most specific slot whose box is filled wins; only when no slot has that language does the language's fallback chain apply. Dark → light where the dark version is optional. |
| **Conflict** (v2.2.1, confirmed) | The mark shows only where rule (2) decided: two own values that name the same number of options both match the previewed profile (Family's and Quick's words, before a Family + Quick value is written; Playful's and Family's pick on a field that declares theme and audience). Writing the combined value removes the conflict (rule 1 decides). |
| **Counts** (v2.2.1, confirmed) | A tab's count ("Playful 12") counts every own value that names that profile on the open wall, at every owner it reads (app, wall, levels, POIs), including the default-look picks (2.4's Playful marker pick counts). A combined own value counts in each tab it names. The Language count counts missing boxes instead ("PT 3 missing"). |
| **No locked visit length** (call 36 c, v2.3.10) | The dimensions are independent: an Expert visitor picks any visit length, and no audience sets the style or the visit length. Each starts on its own visitor default (1.1). |
| **A word's own value, one language at a time** (v2.2.1) | Writing PT with the bar on Family creates Family's own value with **only the PT box filled**; its EN box stays empty and shows the base's EN in grey "from All" (it is not copied). The Texts check does not list an empty box of an own value as missing: it falls back to the base's same box (rule 4). **Check** compares box by box: `basedOn` is kept per peer box (guess at the shape: `{"en": "h:…", "pt": "h:…"}`), so translating the base into PT flags only own values that have a PT box, never their EN. |
| **The wall's own theme and mode** (v2.2.1) | Which theme and which mode a wall (or the app default) opens in **vary by nothing**: they choose the default profile, so they cannot be keyed by it. An audience's opening theme is 1.1's definition column, not an own value. The other closed choices (accent, roundness, density, glass, motion level) vary by theme and audience. On a wall that opens in Playful, the bar's Theme tabs mean the same as everywhere: All is the base, Premium and Playful are those themes' own values (a visitor may still pick Premium in Settings). |
| **The tint** (v2.2.1, as written) | Every off-All edit tab tints the Editor, Language and Mode included: a translator on PT sees the tint, because each edit lands in the PT box only. |
| **The peer tabs mark nothing per field** (D-S7, accepted 2026-11-18: B) | With the bar on a Language or Mode value, a field that does not declare that option carries **no** "Same for every …" mark. **The Editing line says it once**: "Editing: Dark · Dark changes only the theme's colours, shadows, blur and scrim, and dark pictures; other edits apply to both modes" (every token a mode may change, as the table below says); "Editing: PT · PT changes only words; other edits apply to every language". **The toast stays**: an edit to such a field shows "Saved for both modes" (or every language). Such fields stay editable (not View only). **Theme, Audience and Visit length keep the per-field mark**, where a fork is the real risk. |
| **What a theme may change** (D-S4, D-S5) | **Words never vary by theme**; tone follows the audience. **Values inside a look never vary by theme** (or by any profile): a theme changes **default-look picks and declared component options, in every domain**; another value is another named look (E1, "Save as a new look…"). The theme's tokens still differ per theme: Premium's and Playful's token sets are the theme's own values. |
| **One home** | A profile's own value is stored **on the field at its home**, never in the option's node. An audience's pick of a look, the mascot's liveliness, the guidance's pace and ratio, a kind's option for Family, a word's Family version and a block's Shown are own values at 2.x, 4.x, 5.2, 7.x, the part's Aa, 3.3.7 or 3.3.8. The views V8-V11 list and edit the same values (§1.6). |
| **Storage: peers inside, layers outside** | A value holds its peers (`{en, pt}`, `{light, dark}`). The layers are keys beside it: `{"all": …, "by": {"theme:playful": {"v": …, "basedOn": …}}}`; keys `option:value`, joined with `\|` in a fixed order (theme, audience, length). A field with no own value stays a plain value (wrapped on its first own value, unwrapped when the last is reset). `basedOn` (the base, or a hash for long text) drives Check. The same record at app, wall and POI. B's `D.words.ov` moves onto the fields; `hidden` per audience and a step's `len` become **Shown**. |
| **Never scoped** | The definitions of an option (1.1's audiences and visit lengths, 8.1's languages: "Defines every audience"; their visitor words, such as Shown as, are still language peers); facts, positions, tracking, rights, policy numbers, the order of places. The scope itself is Editor state (`ui`), never saved with the wall; the Editor opens on All. |

**What each field family may vary by** (declared by the framework; "--" means never):

| Field family | Theme | Mode | Language | Audience | Visit length |
|---|---|---|---|---|---|
| Theme tokens (1.2, developer rows) | layer | **peer** (every token a mode may change: colours, shadows, blur, scrim; v2.2.1) | -- | -- | -- |
| A wall's closed theme choices (accent, roundness, density, glass, motion level: 1.2's app default, 3.1's override; a style's own option is its cells', call 33 h) | layer | layer | -- | -- (call 37 a) | -- |
| Which theme and which mode a wall opens in (1.2's app default, 3.1's override) (v2.2.1) | -- | -- | -- | -- | -- |
| **Each domain's default-look picks** (the wall's marker picks 2.4, the card sheet 4.1, the section style's start, divider and motion 4.2, the card's edge and light 4.4, media looks 5.2, the On-tap layout 1.3, the mascot 7.1), **and every owner's pick that overrides them** (a level's 2.2, a POI's 3.3.3, a block's look pick 3.3.7; §1.1) | layer | layer | -- | -- (call 37 a) | -- |
| Component options a component declares; **each component declares which of the two** (the Album on 1.3: theme; navigation tabs, the selected-chip style, button size: theme; Talkativeness's pace and ratio (Audience × Visit length) and "Azu the mascot" 7.4, the mascot's liveliness and character 7.1, the tour games' rows 7.3, Explore's order 1.3, Knowledge Check's Try again 4.3: audience) | layer | -- | -- | layer | -- |
| An experience's icon (6.1, 6.2; W's Playful-only icon, guess at the declaration) (v2.2.1) | layer | -- | -- | -- | -- |
| UI words (a part's Aa) | -- (D-S4) | -- | **peer** | layer | layer |
| Content words (blocks, steps, a component's words) | -- | -- | **peer** | layer | layer |
| **Shown** of a block, row or tour step (3.3.7, 3.3.8) | -- | -- | -- | layer | layer |
| **What a visit length changes in a feature** (D31, v2.2.2; were 1.1's columns): a level's **Shown at rest** (2.2), the Story block's **Story length** (4.3), the **Deep dive row**'s Shown (4.6), Pointing's **How many** (1.3), Explore's **Longest tour** (1.3), Tell me more's deep parts (7.2, B's `deepDive`) | -- | -- | -- | -- | layer |
| Media records (captions, alt text; a picture's dark version, later) | -- | peer (optional, falls back to light) | **peer** | -- | -- |
| A look's own values (a marker look's outline width) | -- (D-S5) | -- | -- | -- | -- |
| Facts, positions, tracking, rights, policy numbers, the order of places | -- | -- | -- | -- | -- |
| The definitions of an option itself (1.1, 8.1): numbers and switches (a visit length's About minutes; an audience's age band and start visit length) | -- | -- | -- | -- | -- |
| The visitor words of a definition (an audience's or visit length's Shown as, a category's label, a level's name) (v2.2.1) | -- | -- | **peer** | -- | -- |

A row of this table is the most a family may declare; each field declares its own subset in code (a component option may declare theme only, audience only, or both).

### 1.5 · Moving up

- **When:** a second **place** uses a thing whose home is a lower place (§1.1). Example: the Torre's card shows the Paço's 3D model. A route, a game or the Guide reading it is not a second place.
- **What the Editor does:** "Outside its home" in both places and in Library › All media; the home offers "Move up to the wall", or to a zone that contains both. One Undo step. The id never changes.
- **Shared files** (A6 #3): moving a component up offers to move its files. A file still used by a component that stays is left in place and shows "Outside its home".
- **App-level uses on a one-wall app** (A6 #4): the media stays in the wall's Media; "Move to App" applies when a second wall arrives (EFFECTS §8.18). With one wall there is no App media home.
- **Looks** move up only across walls: "Move to App" puts the look in its domain list's "On every wall" group (D27).
- **Never a copy.** "Duplicate" exists for blocks (EFFECTS §8.11), for templates on apply, and to make a new named look ("Duplicate as a new look", the same action as "Save as a new look…").
- **Moving down** (guess, low priority): "Move down to the Paço" when one place is left. Looks never move down (E1).
- Offered, never automatic: D15 (accepted).

### 1.6 · Cross-cutting views: edit at home, see across

1. **A view stores nothing.** Each row is the value at its home, with "Lives in …" and "Edit in its home ›".
2. **Creating, deleting and moving happen only at home.** A view's "Add" first asks for the home.
3. **A view edits in place only when the task is bulk by nature** (translating, reviewing, approving). It edits the same stored value (`B:editor/words-tab.js:36`). A second editable copy of one switch is not allowed: B's What's in view switch is owned by 7.4; 7.5 shows its state with "Edit ›" (A1 C).
4. **Each view lives in one tab:** the domain of its task. One exception: **V10 Profile differences** crosses every option and every tab, so it lives in 0 · Editor tools, like Find.
5. **A data warning** shows on the row it is about. The tab's load or save alert lists the warnings, each with "Go to" (A3 W8). No separate node.

| View | The task | Lives in | Edits in place |
|---|---|---|---|
| V1 Texts check | translate a wall; find missing, Check and Draft words; export (opened by the bar's "PT 3 missing") | Languages & Terms › 3 | the words, every language (D16) |
| V2 All media | find a file; audit licences, AI records, review states; Unused, Outside its home; review queue; "Ready for visitors · media" | Library › 1 | review state, licence (bulk) |
| V3 Used by N · N overrides | before editing a shared thing, see what changes | **a widget** on every look, layout, component, file, term (not a view of one tab) | nothing |
| V4 Everything on this wall | the budget; what plays where | Places › the wall | nothing |
| V5 Lines that play media | which guide lines start media | Guide | nothing |
| V6 Hints | the guidance as the card shows it | Detail Card › Card Controls | nothing |
| V7 A rally's questions | what a quiz rally will ask | Experiences › Games › the rally | nothing |
| V8 What an audience changes ("What Family changes") | every own value of one audience: picks, words, Shown, grouped by home (opened by the bar's "Family 9") | App › Profiles (1.1) | ↺ and Use for all, one by one or in bulk (v2.2: a view again; A5 A.4 had made it [R] while 1.1 stored the picks) |
| V9 What a theme changes ("What Playful changes") (new, v2.2) | every own value of Premium or Playful, grouped by home (opened by the bar's "Playful 12") | App › Design system (1.2) | ↺ and Use for all, one by one or in bulk |
| V10 Profile differences (new, v2.2) | the whole wall: every field with an own value, by option, with filters (opened by the Editing line's "Differences 21") | 0 · Editor tools (§4.0) | ↺ and Use for all, in bulk |
| V11 What a visit length changes (new, v2.2) | the same for Quick, Classic or Deep (opened by the bar's "Quick 4"), including the behaviours D31 moved onto their fields (Shown at rest 2.2, Story length 4.3, the Deep dive row 4.6, How many and Longest tour 1.3) | App › Profiles (1.1) | ↺ and Use for all, one by one or in bulk |
| V12 Audiences and times (removed, v2.3.14) | none: each audience's words are its own cells, edited with the scope bar on that audience; the empty ones are the bar's ⚠ n empty and 8.3's Empty filter | (3.3.9 removed) | Draft with AI: 8.3, a content row of one audience |
| 1.6's cross-wall routes | which routes cross walls | App › On every wall | nothing; edited in 6.1 (F23) |

### 1.7 · Verdict: does organising by domain suit the Editor?

**Mostly yes** (unchanged from v1). The audits found no case where the domain rule itself fails. They found:
- **unclear boundaries** between siblings (search in three nodes, sound in three, the first run in three): v2 draws each line (§4);
- **missing words in the rule** (readers, look assets, the parts of a media item, app versus wall): v2 adds them (§1.1, §1.2, §2.2);
- **missing nodes** where a feature had no home: added by D18-D28 (accepted 2026-11-17, §6.0).

**Type buckets left after v2:** none in the Editor. In code (out of scope): Unity's `U:LivePlayModeConfig/` and `U:Shared/` (§5.8); B's `editor/` folder.

**The tab list:** the accepted eight stand. D22 widened the Library's role (packs, labels, authoring); no decision changed the tab list.

---

## 2 · The model in one screen

### 2.1 · The model, from code to visitor

(Renamed from "the layers": in the Editor, "layer" now means a marker layer only, §2.3.)

| # | Part | One sentence | Home | Needed? |
|---|---|---|---|---|
| 1 | **Kinds** | What a thing *can* be and do: controls, knobs, presentations, Calm and Reduced forms, cost, default cue, **declared properties**. Written in code. | Code; help in every "Add…" menu | Yes |
| 2 | **Media content** | **Media files** (one record each) and **media components** (files plus their configuration, or a wall effect with no file, D9). | A file's record: Library › All media (5.1, its one home); a component: its home's Media (Places, a route, the Guide) | Yes |
| 3 | **Looks** | A named way *one kind* looks and behaves in *one presentation*. Linked. | The tab of its domain (D3); the theme in App › Design system | Yes |
| 3b | **Look assets** | Files a look draws with: fonts, icons, symbols, sprites, strips, motion files, UI sounds. | The look's domain (§1.2) | Yes (new) |
| 4 | **Templates and Wall Kits** | Ready-made arrangements, **copied** on apply. | Detail Card › Templates; Library › Wall Kits | Yes |
| 5 | **Instances** | One place's or page's content, picks and declared-property overrides. Each "Media here" is one instance. | Places; Experiences | Yes |
| 6 | **Experiences** | Routes, games, moments: they read places and own their pages. | Experiences | Yes |
| 7 | **App policy** | How much plays at once, device tiers, budget rules, what the visitor may change. | App › Policy; App › Screens › Settings and You | Yes |
| 8 | **Visitor settings** | How little: the visitor's choices (`P`), which only make things quieter. | The phone's Settings; the Editor says what is offered | Yes |

Kinds are several registries, one idea, all code: block kinds (`R:Blocks/BlockKindDefinition.cs`), element kinds (`R:Blocks/Elements/ElementRegistry.cs`, `B:core/catalogues.js:3`), media component kinds (M:360), cues (M:431), action types (`W:01_data.js:122-136`), Wall Life kinds (`W:01_data.js:31-41`; now wall-effect media kinds, DC29), marker shapes.

### 2.2 · The words for the parts

**Block, template, look, component** (unchanged from v1):

| Word | Is | Linked or copied | Example |
|---|---|---|---|
| **Media component** | files + configuration, shown by a kind's controls; lives in its home's Media | referenced by every Media here that shows it | "Paço · 3D viewer", home: the Paço |
| **Look** | named settings of one kind in one presentation; lives in its domain's tab; may reference look assets and media by id, never holds content (A1 B8) | **linked**; instances set declared properties only (D17) | "3D viewer · Kids" |
| **Block** | one cell of a page: a kind with this page's content; may hold Media here cells | an instance | the Paço card's "Then and now" block |
| **Template** | a ready-made list of blocks or rows, with looks, no content | **copied** on apply | "AR point" starter |

**The parts of a media item** (new in v2: A4 B.2, A2 F6, A5 F16, A6 #5-#6):

| Part | Home | Examples |
|---|---|---|
| **Record** (what the file is, legally and technically) | the file's record, Library › 5.1 (its one home; every use names it by `media:<id>`) | type, source, licence, AI record, evidence and certainty, LODs, still, label, review state, pack tier, versions, credit, alt text, captions and transcript per language, audio description, focal point (A1 #44) |
| **Configuration** (what this one item is) | the component, at its home's Media (D9) | model file, fallback, title, Animations, hotspots and pins, image-tour points, 360 `start_heading`, `start_yaw`, a gallery's pictures, Compare's two pictures and labels, a Wall Life piece's subject, sprite, cloth colour, cover patch, interior box |
| **Presentation** (how its kind shows; shared, named) | its media look, Library › Media looks (E1) | fit, auto-spin, which controls show (rotate, zoom, move, in room, gyro), gallery layout and marks, the viewer's counter, captions on at start, Dragging or Turning the phone, lighting, speed, reveal style, the rise, the Reduced form and still |
| **Placement** (where this showing sits) | the Media here, on its surface (3.3.5, 3.3.7, 6.x) | anchor shape, offset, scale of the showing, height, Compare's corners and wall picture, a sound's area and falloff, the spot this one effect is best seen from (the wall's safe standing spots are 3.1), "screen edge" for a screen guest (DC23). A sprite's drawn size is presentation, not placement |
| **Use** (when and how strong) | the same Media here | the look it picks, cue, intensity (wall only) |
| **Link** (one showing opens another) | an action on the **source** Media here; it stores its own look **and its own placement on the target surface**, and counts against the budget while open (EFFECTS §8.12) | "Show it on the wall" (default On, call 14; its offset, scale, height), "See the windows open" |

**The "why" test** for a per-item difference (it settles A2 F6 against A5 F16): ask why this item differs.
- **Because of the content** (this model has no interior; this licence forbids AR; this picture's subject sits left) → **configuration** or **record**, at its home.
- **Because of the presentation** (children get fewer controls; this wall is calmer) → **a look** (pick another, or "Save as a new look…").
- **Because of where or when it shows** → the **Media here**.
- A kind's own behaviour once it plays (how far a hinge opens, closing when out of focus, speed) is **presentation**: it is "how it shows", not "when it starts" (the cue).
- A media item's own files (a particle or agent sprite, a texture) are its **configuration**, even when its look draws them (they are not look assets).
- A media item's **sources** are part of its record. A Sources block lists its page's records; 3.1's Sources hold only the wall's general bibliography (guess).

### 2.3 · One word per concept (the glossary, D1)

D1 was accepted in call 19. Version 2 adds the rows the audits found. "Retired" words must not appear on screen, in briefs or in new docs.

| Concept | Word on screen | Code / data | Retired words, and collisions resolved |
|---|---|---|---|
| where a thing is edited | **Home** ("Lives in …", "Edit in its home ›") | the owner's node | -- |
| moving a home to a higher owner | **Move up** ("Move to App" across walls) | changes `home` (guess) | **Never for list order.** W's ↑ (`W:24_tab_app.js:364-373`) becomes **Move earlier / Move later** (A2 F8), drawn as ↑ ↓ buttons on each row with those words as their accessible names and tooltips (P3.5a2) |
| a home that no longer holds every user | **Outside its home** | computed | -- |
| a place that shows or plays a thing | **User** | -- | routes, games, the Guide, audiences, views are **readers** (§1.1) |
| the tab of the wall's marker system | **Marker Config** (call 23) | the Lab's tab id stays `global` (internal) | "Global Scene" (W's and Unity's name: Unity keeps it until Unity resumes); "Markers", "Marker Settings" ("Settings" is the visitor's screen), "Presets" (retired), "Styles" (too narrow) |
| a property a definition lets an instance set | **Declared property**; "Overridden · Reset" | the kind's or look's option list | -- |
| the value a setting has on every wall unless a wall overrides it; a new wall starts with it | **App default** ("This wall uses: the app's default (Premium)") | at the App node of its domain | "provisional" app picks (DC30); a wall's other value is a **declared override** (D23) |
| a file | **Media file** | `D.media[]`, `media:<id>` | "Element" for a file (M:275) |
| a row atom of a block (title, paragraph, caption row) | **Element** | U `BuiltInElements`, B `KINDS` | "UI element" for anything the phone shows → **part** (A5 A.5) |
| anything the phone shows that has its own foldout (component, control, element, screen piece) | **Part** (its words: "on its part's Aa") | -- | "UI element" in older docs and memories means this |
| files + configuration | **Media component** | `D.library.components[]` (proposed) | "Component" alone for media (M:296; 5.1 v1) |
| a button, chip, sheet, toast… | **Component** (UI) | U `Runtime/UI/Components/` | W's "Tag components / Action components" → **Tag looks / Button groups** |
| the main screen's bar of the app's destinations | **Action bar** (its look: 1.2; its buttons: 1.3) | W `Navigation` (`W:32_design.js:341`) | W's "Navigation" / "navigation bar" for it: **Navigation bar** is only the card's bar of sections (4.6) |
| a cell of a page | **Block** | U `BlockKindDefinition` | "Panel" for a block (M:320) |
| a glass / solid surface | **Panel** (a UI component) | `W:32_design.js:330` | the guide's dock is the **Guide panel** (a Guide part, 7.2) (A1 B4) |
| a block kind's group (content, media, actions…) | **Family** | U `navigation.families` (`CCD:162`) | -- (A3 D16) |
| a named group of families, shown in the card's section bar | **Section** | U `navigation.bar.items` (Bar Groups, `CCD:275-297`), B `D.card.sections` | Unity's "Sections" foldout is the **section style** (4.2) |
| a named look of one kind | **Look** | `EffectDefinition` | "Preset" (M:335; B's guidance "Preset" and its **Guidance level** retired, call 45: Talkativeness; W's and EFFECTS' "Wall Life presets" and "time-of-day presets" → **Wall Life looks**, **time-of-day looks**, v2.2.1; EFFECTS' "a use picks a preset", quoted in §1.1, means a look), "style" (W styles, B element styles, "On-tap styles"). Three fixed names keep "style" because none is a named look: the **section style** (4.2, what every section shares), a level's **Label style** (2.2, its label values over 2.3), the Locate button's **Style** option (4.6, a closed option) |
| Premium / Playful | **Theme** (and "the theme's tokens"); B's "Look and mode" → **Theme and mode**; the scope bar's tab **Theme** | ThemeAsset, `D.theme`, a wall's `D.wall.theme` | "Look" for the theme (W's and B's profile bar, B's "Look and mode") (A2 F8, A4 #95); "theme" for a route's subject → its **topics** (4.7). A theme never picks another domain's looks (D24) |
| Restyle's repaint choice | **Art style** | -- | "Look" (A4 #95) |
| an element kind's closed options set per row (Unity) | **Row options** | `ElementKindDefinition` StyleFields | Unity's row "Look" part (A3 S33) |
| a ready-made arrangement, copied | **Template** (**Card starter** for a whole card) | U `BlockTemplates`, `CardStarters` | -- |
| a copied set of a wall's looks and uses | **Wall Kit** | `WallKit` | "Template" (A4) |
| a linked layout of element rows | **Block layout** | B `D.blocks.patterns` | "Pattern" (`B:core/state.js:96`, `B:editor/setup-note.js:3`, `B:editor/marker-tab.js:78`) |
| how a card lays out its sections (Scroll / Accordion) | **Card layout** | `navigation.layout` (`CCD:206`), `D.card.cardCfg` | "Layout" alone; also **On-tap layout** (a look). Never bare "Layout" (A3 C.3) |
| "this media, on this surface, with this look, when this happens" | **Media here** | `EffectUse` | "use" on screen. In this index "a use" is shorthand for one Media here, and its **Use** part (§2.2) is the look it picks, its cue and intensity; a **user** is a place (§1.1) |
| what this one media item is | **Configuration** | the component | -- (§2.2) |
| how a media kind shows | **Presentation** (its look) | the media look | -- |
| where a showing sits | **Placement** | the Media here | -- |
| one showing opening another | **Link** | an action of a Media here | "copy" |
| a file a look draws with | **Look asset** | per domain | -- |
| when something plays | **Cue** | `EffectCue` | W's "**Trigger**" (`W:22_wall_life_rows.js:55`) (A2 F8); W's "Trigger now" button is a row's demo ▸ (**Play now**) |
| the guide's narrated tour of one place | **Tour** | `D.tour.guideSteps` | -- |
| a point inside an image tour | **Image-tour point** | the component | "image-tour stop" (clashed with Route stop, A5) |
| a walk across places | **Route**; its parts **Route stops** | `D.wall.routes[]` | W's "Tours & routes"; the cue "Tour step" → **Route stop** |
| a wall-wide timeline the visitor starts | **Moment** | `D.wall.moments[]` | -- |
| a set of places the visitor collects (Playful's tile album) | **Collection** (a game, 6.2); its screen is the **Album** (1.3) | `D.wall.games[]` (proposed) | "album" for the sets (D21) |
| a moment several visitors see together (later) | **Shared moment** | -- | (A4 #74) |
| the mascot's appearances | **the mascot's moments** | `B:guide/person.js:94` | -- |
| a 3D model's clips | **Animations** | the component | W's 3D "Moments" (`W:23_tab_specific.js:48`) |
| a named haptic + sound for an event | **Feedback event** | `D.card.fb` → `D.app.feedback` (guess) | 1.4 "the moments table" (A5 F10) |
| glow, pulse on a marker | **Marker effect** | U `EffectDefaults` (`WCD:248`) | "Effects" alone (U Global Scene) |
| a marker's own entrance | **Intro** | `MarkerRevealEffect` | "reveal" for a marker (A4 #16) |
| the wall's entrance effect ("Tiles turn in") | **Wall reveal** (a wall effect) | -- | -- |
| edges, dividers, light, moving effects on cards | **Card effect** | B `D.blocks.effects` | "Effects" (`B:editor/components.js:90`); v1's "Edges and dividers" is now part of Card effects (A1 B10) |
| an effect played on the wall | **Wall effect** (a media component kind) | `EffectDefinition` | -- |
| point, region, tag, model of a level | **Layer** (marker layers only) | `hierarchy_levels` | a hero's **depth layers** (always "depth layers"); Today's map's layers → **map sheets**; EFFECTS' "five layers" stays a doc term (A5 A.5); a **layer option** (Theme, Audience, Visit length, §1.4) is a doc and code word only, never on screen |
| the label or small card on the wall beside a marker | **Tag** ("tag at rest", "tag on tap"); one family of **tag looks** in 2.3 (D25) | W `D.app.tap` | lens "topic tags" (v1 3.3.10) and "tagged" → **topics**; W's "Tag components" → tag looks |
| what a block, row or step is about (See it as) | **Topic** | `D.wall.tags` (`B:audiences/lenses.js:6`) | "tag" for lenses |
| the wall overlay of present-day streets | **Today's map** | `TodaysMapKind` | -- |
| a POI's present-day location, map link and street view | **Map and directions** (component and block) | W "Today on the map" (`W:23_tab_specific.js:52`); block `today_map` (BLK) | "Today on the map" (A2 F8, A4 #62) |
| a part's words, every language | **Aa** | B `D.words.tx` | Unity's level button "Aa" (a label **style**, `U:GlobalScene/…GlobalScene.cs:259`) → **Label style** (A3 G25) |
| a block's visitor-facing preview row on the card | **Preview** | U `ElementPreview.cs:21`, B "Preview on the card" | the developer nodes "Preview & Test", "Test & validate" → **Test** (A3 C.3) |
| the Lab's bar under the phone | **preview bar** (an Editor tool) | `B:phone/preview-bar.js` | -- |
| the bar above the tabs that picks the profile being edited and previewed | **Scope bar** (an Editor tool, §4.0) | `ui` scope beside the `P` stand-in; Unity `SessionState` | "profile bar" (v2.1), "context bar"; the bar's "Look" → **Theme**, "Time" → **Visit length** |
| the first tab value of each edit option: the base, for every profile | **All** ("Editing: All (every profile)") | `all` | "Default" for it: the **App default** is a level (D23), not a profile; All exists at every level |
| a profile's own value of a field, beside the base | **Own value** ("Playful ↺"; "Saved for Playful only") | a key of `by` (`theme:playful`) | "override" for it: an **Overridden** mark is a level's (D23) or an instance's (D17) value |
| an option where every value has its own box (Language; Mode for the theme's tokens and a picture's dark version) / one with a base and a few own values (Theme, Audience, Visit length) | **Peer** / **layer** option: doc and code words only | -- | on screen nothing names them; "Layer" on screen is a marker layer |
| the tag on a field the bar's option cannot change | **Same for every theme** (audience, visit length); never on the peer tabs, where the Editing line says it once (D-S7) | the field's declaration | -- |
| make a profile's value everyone's, removing the own value | **Use for all** ("Use for all themes") | -- | -- |
| an own value whose base changed after it was written | **Check** ("All changed since: was Plain, now Gold · Keep · Use All's") | `basedOn` | not the **Texts check** (a view, 8.3) nor **Knowledge Check** (a block kind) |
| two own values that match one profile, and which won | **Conflict** mark ("Family's words win over Quick's here") | -- | -- |
| whether a block, row, tour step, place, card section or guidance item or group shows; its tags: the visit length it starts from and its audiences (v2.3.15; sections and the guidance v2.3.16) | **Shown** (the same word as a part's Shown switch; its picks From Quick, From Classic, Deep only, Never) | the item's `tags` `{len, aud}` | B's `hidden` per audience, "Hidden"; a step's "Not on Quick", "Deep only" |
| the scope bar's row that says whether a value written for one option also fills the other options' empty cells | **Filling an empty field** (For everyone · Only this option) | `ui.scopeFill` | "View only" (retired with call 36 d), "Use for all" |
| a word's one box, in the scope bar's language, with the same word in the other language under it | **word box**; the line under it: **the other language** (the scope bar's row **The other language under a word**: Shown · Hidden) | `ui.wordOther` | "· EN" / "· PT" rows, "PT missing", "source line" |
| the reviews of own values | **What Playful changes** (V9), **What Family changes** (V8), **What Quick changes** (V11), **Profile differences** (V10) | computed | -- |
| play the app as one visitor would, Auto theme included | **Try as a visitor** (App › Profiles) | -- | an "Auto" tab in the bar (D-S6) |
| a Lab stand-in for a phone or visitor condition | **stand-in** ("the device tier stand-in") | `LAB`, `P` stand-in | the bare policy words (device tier, battery saver) name 1.5's rules, never the stand-ins |
| a place's damage level (intact … unknown) | **Condition** | `status_*` (`WCD:579-595`) | "Status" (A2 F8, A3) |
| Ready / Coming soon | **Readiness** | -- | "Status" |
| Quick / Classic / Deep | **Visit length** (also the scope bar's tab) | `D.app.times` | "Time" (W, B's profile bar) (A4 #72) |
| the share of a place's story a visit length reads (Quick inside Classic inside Deep) | **Story length** (the Story block's option, which varies by visit length: 4.3, D31; v2.2.1 had it as a 1.1 column. A place's own shorter text is its block's own value for that visit length, 3.3.7, reviewed in 3.3.9; D26 amended) | W `W:01_data.js:167-176` | "layer" (W's "Card text layer"; "layered stories"): Layer is for marker layers only |
| time-of-day looks and the time cue | **Time of day** | -- | "time-of-day presets" (v2.2.1) |
| who is visiting: Expert (the default), Fun (an option of the profile; also the scope bar's tab) | **Audience** | `D.app.audiences` (definitions, 1.1), `P.profile.audience` | W's "Visitors"; "Who's exploring" is the question that asks it (1.3), not the option. In §1.1 an audience is a **reader**, never a user (v2.2.1) |
| a tap's or the guide's emphasis | **Focus** | -- | the Editor's "Focus on what I edit" → **Follow my edits** (A2 F8) |
| the texts Ask answers from | **What it reads** | `B:agent/agent.js:151-160` | Ask's "Library" (A1 B13) |
| the visitor's chosen topics of interest | **Interests** (categories marked as interests, 2.1) | W `INTEREST` (`W:34_profiles.js:139`) | -- |
| the author's motion setting: Follow, Calm, Reduced (a closed theme choice: the app default 1.2, a wall's override 3.1) | **Motion level** | `D.wall.theme.motion` (`B:services/motion.js:4`) | other motions are prefixed: **card motion**, **jump motion** (A3 C.3). v2.1 gave this word to the visitor's setting while 1.2 and 3.1 used it for the author's; the code means the author's (v2.2.1) |
| the visitor's own choice: Phone or Reduced | **Reduce Motion** (Settings and You); the scope bar's preview tab is **Motion** | `P.profile.motion` | "Motion level" for it (v2.2.1) |
| what Reduce Motion does to a transition: Fades or Cuts | **Under Reduce Motion** (1.2) | `D.app.motion` | -- |
| a step of the marker hierarchy | **Level** (Hierarchy Levels, 2.2) | `hierarchy_levels` | other "levels" are always prefixed: **Motion level**, the condition scale's levels. App, wall, level and POI as places that hold a value are **owners** (D-S3 rule 3), never "levels" (v2.2.1) |
| the period sound bed | **Sound of the place** | -- | -- |
| labels and help the author reads | **Editor words** (one language, app-agnostic; never in Aa or the Texts check) | Editor code | -- (A2 #18, A1 #5) |
| "Effects" with no qualifier | -- | -- | **retired**: always Marker, Card or Wall effect |

---

## 3 · Where does X go? (the decision tree)

Ask in order. **The first yes gives the home.** Each yes-branch ends in one node, or in a sub-rule that ends in one node.
Built from A5's proposal (§E.2) plus A1 B1-B5, A2 F1-F6, A3 step 5 / 6 / 8b and A4 B.1. Where they differ, the choice is noted.

**Q0 · Is it more than one thing?**
→ **Split it** into its parts and route each part from Q1: the kind (code), its look, its look assets, its content (files, configuration, words), its use (Media here: placement, cue, intensity), a link, the visitor's offer, a rule, a Lab tool.
Example: "a wall-wide night effect at 19:00" = a kind (code) + a look (5.2) + a use with a time cue (3.1 On the wall).

**Q1 · Is it code with no value an author sets?** (a kind, a cue, a gesture, an action type, a record field's schema, a fixed rule with no number to edit)
→ **Code.** It shows only as help where it is chosen ("Add…" menus, the "When" picker, the Kinds and cues reference).
- If the author sets defaults or values for it, route those on (a new block kind's defaults → 4.3, except how its media shows → 5.2, Q14; a card control's options → 4.6).
- Editor and developer machinery (build gates, importers, generators, Dev menus) is not this question's code, even with no value: → Q2a.
- A rule with an editable number is not code: route it on (Q13, Q14). A policy rule's number and its app default (loops in view, the budget rules) → 1.5; a wall's lower value → 3.1 (E3); a game's rule → Q13.
- A device workaround the author may switch (Android earbud check) → 1.5; one the author never sees → code.

**Q2 · Is it a tool of the Editor itself, a stand-in, or a Lab or developer tool?** (Asked before the visitor question, so a stand-in for a visitor choice never lands on a phone screen: A1 B1, A2 F1.)
- **a) It works on the Editor or on every tab** (Undo, Save, the wall picker, Find, the steps and accordion bars, Show each row's demo, each tab's json box, the scope bar, Profile differences (V10), the preview bar and its stand-ins, Lab walls, the clock "Today is", the device tier, battery, offline and slow-network stand-ins, the Scene view and its overlays, the assistant's panel, Unity's build gates, project-wide importers, generators and Dev menus) → **0 · Editor tools**, outside the tabs (§4.0, D18).
  - A stand-in for a visitor setting (`P`) that **several tabs** read → the scope bar: an edit option (Theme, Mode, Language, Audience, Visit length) is also what the phone previews; Text, Motion (the visitor's Reduce Motion) and Screen reader are its preview-only group. One that **one tab's tests** read (Tips, Games on the tour) → that tab's Test node (c). A stand-in for the **phone or the network** (device tier, battery saver, offline, slow network, the camera) → the preview bar. The preview bar shows the phone's language and Reduce Motion, but the scope bar sets them (v2.2.1).
  - Which profile an edit lands in is never a row's own control: the scope bar decides it for every tab (§1.4 Profile values).
- **b) It tunes, demos or tests one feature** (a row's demo ▸, a part's demo content, Free colours, the kit page background, the mascot's model tools, Voice in this browser, Play now (W's Trigger now), Ask's keys and test console, Names on the points, Unity's per-section Test sub-foldout) → **it stays on that feature's foldout**, badged LAB or DEV (A1 B2; "one foldout per part: options, Aa, demo").
  - A demo stays on the foldout it is opened from, even when it shows other features' parts (an audience row's preview of the sticker and the album stays on that audience row, 1.1).
  - An import or export for one thing (Import wall art, a printable QR poster) sits on that thing's row at its home.
  - When a Unity section splits across nodes, its Test sub-foldout goes with the section's main node (Navigation → 4.6; Default Media → 3.1 Media). One whose section dissolves (Card Texts) is dropped: each Aa's demo covers it.
- **c) It tests a whole tab** → **that tab's Test node** (2.7, 4.0, 7.6), including Unity's Card Container › Test, whose tools act on the whole card (→ 4.0). A tab with no Test node gets one with its first whole-tab tool (D18).
- Its values never go in `D` when the visitor would see them: LAB values in `LAB`, Unity DEV values in Editor-only state (A3 C.2-3).

**Q3 · Is it a check, list or bulk task across many homes that stores nothing?**
→ **The view of its task's domain** (§1.6): Texts → 8.3; media audits → 5.1; the budget → 3.1 (V4); lines that play media → Guide (V5); hints → 4.6 (V6); a rally's questions → 6.2 (V7); one audience's or visit length's own values → 1.1 (V8, V11); one theme's → 1.2 (V9); every own value of the wall → 0 · Editor tools (V10); one place's audience and visit-length versions → 3.3.9 (V12). A new view is added to §1.6's table first. A data warning shows on its row (§1.6 rule 5).

**Q4 · Is it the visitor's own switch, stored in `P`: the row on the phone, not the options it picks among?** (Sharpened: A5 F5, A2 F2.)
→ **The visitor (`P`).** Its Editor part:
- the **offered** row, on the screen that asks it: App › Screens › Settings and You, or › Onboarding (the whole first run, D28);
- the author's **default**, at its home.

The options the visitor picks among (languages, audiences, visit lengths, interests, voices, text steps) are not the switch: route them on (Q5, Q14).

**Q5 · Is it a language, a locale, a glossary term, or a synonym group (words search treats as the same)?** (Before the word question: A5 F6, A3 G50.)
→ **Languages & Terms:** a language or locale → 8.1; a term or synonym group → 8.2.
- A synonym for one POI only → that POI's keywords (3.3.1).

**Q6 · Is it a word the visitor sees?** (Editor words are not: one language, in the Editor's code, A2 F3.)
→ **It lives with its holder, in every language.** Find the holder with the sub-rule, then put the word there:
1. a word that **names a definition** (a category, level, section, audience, visit length, look the visitor sees) → that definition's row;
2. a word **on a part** → that part's Aa, at its definition (Q7 finds it). An instance that changes it sets a declared content property (D17). The app's wording for every wall → the same Aa, scope "On every wall" (E4);
3. a **place's content** → its block, step or component field (3.3.4, 3.3.7, 3.3.8). **A place's name, summary and keywords → 3.3.1** (its label, tag, Header and search show them). An audience's or visit length's version of a place's word → the same field, as that profile's own value (3.3.7, 3.3.8); 3.3.9 only reviews it (V12);
4. a **line about one place** (a step, a remark, a joke, a game word, a question with its answers, hints and explanation) → that place's Guide script (3.3.8). A question about several places → 3.1 Questions (D19). A line no single place owns (a tip, a wall-wide or zone remark) → 7.4. The tour's own generic lines → 7.2. A mascot line on a page of an app screen (onboarding) → that page's words, 1.3 (D28). A route stop's line → 6.1, even when the stop is at a place;
5. a **file's** caption, credit, alt text → its record or component (3.3.4 or its home);
6. a word of a route or game page → Experiences › it.

The most specific sub-rule wins: a line the mascot says is rule 4, never rule 2.

**Words that change by audience or visit length** (a screen's line for children, a place's Quick story): the word **varies by audience and visit length**, declared by its part or block kind (never by theme: D-S4). There is no second home and no column per audience: with the scope bar on Family (or Quick), the same field holds that profile's own version (§1.4 Profile values; D26 amended). Every language stays a peer box of the same word. V8 and V11 list them across the wall; 3.3.9 lists one place's (V12).

**Q7 · Is it a part the visitor sees (a component, a control, a piece of a screen)?** Define it at the lowest owner of its uses (A5 F8, A4 B.1, A1 B4). The most specific bullet wins: the finding, guide and card-entry bullets come before "one screen only".
- a **finding** part (the Search box, the Filters button, results, no-results words, the minimap, voice search and whether it is on) → 2.6. Where am I's "Near …" line is the main screen's own word (1.3);
- drawn **only by the guide** → Guide, built from 1.2's components: captions' look, the highlight, the trail, the teleprompter (words during a tour), a tip's bubble → **7.1** Speech on screen; the Guide panel, the ✦ button and its menu, the spotlight, the demo hand, the beat card, the tour end → **7.2**; the coach mark → **7.4**;
- a guide entry **placed on a card** (Start the guide on the Header, the Guide block) → 4.3; how it glows to invite → 7.2;
- used **only in cards and pages** → Detail Card: a control → 4.6, an element → 4.3, the sheet's card settings and the **Mini player** (the card's audio, which stays after the sheet closes) → 4.1; 1.3 only places it; its "With the screen locked" row is 1.5's rule (Q14 sound);
- used on **several screens, or on screens and cards** → 1.2 Design system;
- used on **one screen only** → that screen (1.3).

Placing an existing part on a screen (where, in what order, shown or not, its declared properties) → that screen (1.3). This is one part's instance, not a second definition.
A media viewer's or player's presentation pieces (the counter, captions on at start, Fit) are not parts: → Q8, 5.2. The viewer itself, its words and whether it is shown stay with the part (4.6).

**Q8 · Is it a named look of one kind (edit once, all change), or a raw value several components share (a token)?**
First, two tests (A3 G6, A1 B5):
- a **row of a wall vocabulary** (category, level, badge category, condition, section) is not a look, even with an icon, colour or size → Q14 (E7);
- a **closed option on one definition** (the Locate button's Style: Floating pin / Pin + label / Glass + ping) is not a named look → that definition's node; **unless** it says how a media kind shows (the viewer's counter, captions on at start, Fit): that is presentation → 5.2. The value one instance sets, or the look it picks, is a declared property at the instance (3.3.7 for a block or row; 3.3.3 for a marker).

Then take **the domain that draws the whole thing**. A medium inside it is referenced, not owned (A2 F5): the region look declares its fill's media options. A 3D model shown as a level's model layer is media, not a marker drawing: its look is 5.2.
- a token (colour role, type step, spacing, shadow, blur, scrim, motion timing and easing, touch threshold) → **1.2**;
- a UI component's look → where Q7 defines the part;
- a marker's point, region, badge, outline, marker effect, its intro, how the marker itself reacts to a tap or to focus → **2.4**; a marker label or a tag (at rest or on tap: one family) → **2.3** (D25);
- a non-media element or a block layout → **4.3**; a card motion, an interaction or a card effect → **4.4**; the card sheet and top band → **4.1**; a section's style → **4.2**; a card control's variant → **4.6**;
- an On-tap layout (it picks a tag look from 2.3), a button group, what appears around a tapped marker → **1.3 On tap**;
- a **media** kind in any presentation, in a card or on the wall (picture and media rows: Picture … Scroll Story and the Animation row; the viewer and player, wall effects, Wall Life, the wall reveal, a model on the wall, the sound of the place, time-of-day looks) → **5.2**; a media look picks its motions from 4.4;
- the mascot, including its seasonal looks and when they apply → **7.1**;
- a named sound, haptic or feedback event → **1.4**.

Always at the wall or higher (E1). A look shared by several walls → the "On every wall" group of the same domain list (D27).
A theme never picks another domain's look. **A default that differs by style or mode is a default-look pick that varies by Style and Mode** (declared by the framework; never by the audience, call 37 a), in that domain's own default picks, in **every** domain: 2.4, 4.1, 4.2 (the section style's start, divider and motion), 4.4 (the card's edge and light), 5.2, 1.3 On tap, 7.1 (D24 amended, D30 answered). Playful's pick is Playful's own value, set with the scope bar on Playful; Family's pick is Family's own value (example 11). A level's, POI's or block's own pick of the same field may hold own values too (§1.1). **A look's own values never vary by profile** (D-S5): a different value for Playful is another named look, which Playful's pick then names.
**Which card pick?** The card's outer edge and its light → 4.4's default picks; the divider between sections → 4.2's section style; a divider row inside a block → its element look (4.3).
An instance that wants a different value: only a declared property (D17); otherwise "Save as a new look…" at the look's home.

**Q9 · Is it a look asset: a file a look draws with?** (A3 step 8b, A5 F12.)
→ **The asset list of the look's domain:** fonts (UI and marker labels: one library; a font a language needs is in the same library) and UI icons → 1.2; marker symbols and outline ring sprites → 2.4 Symbols; edge strips, divider pictures and imported motion files → 4.4; UI sounds → 1.4; a screen's own picture (the souvenir frame) → that screen (1.3); the mascot's models and pictures → 7.1.
Never below the wall: a symbol made for one POI joins 2.4's set ("Used by 1"), and the POI picks it in 3.3.3.
Not a look asset: a media item's own files (a sprite, a texture), even when its look draws them → Q11, configuration (§2.2).
A wall's own fonts join 1.2's one library; Unity's "Stop Using Wall Fonts" is dropped (there is no per-wall font list).

**Q10 · Is it a ready-made arrangement, copied when applied?** (F20.)
→ a card, block or page template → **4.5**; a Wall Kit → **5.4**. It is applied at the instance (§1.3 E2).

**Q11 · Is it media content: a media file, or a media component (files plus configuration, or a wall effect with no file)?** (A4 B.1.)
→ **Its home's Media:** the lowest place that holds every place using it (users, not readers, §1.1). An existing item stays until moved (D15).
- Homes: a POI (3.3.4), a zone (3.2), the wall (3.1), a route (6.1), a game (6.2 › its Media, D20), the Guide (7.0, D20), App (1.6; several walls only; with one wall, the wall).
- **Sub-rule: which part of the media item is it?** Use §2.2's table and its "why" test: record or configuration → the home; presentation → 5.2; placement and use → the Media here (Q12); a link → its source Media here.
- **Not media:** a file the visitor never sees (tracking reference photos, the wall mesh) is data of its owner (3.1 Tracking). Visitor content (photos or reactions visitors leave, later) is never Media: its switches and moderation → 1.5.

**Q12 · Is it a showing of media, or anything with a position on the wall?**
→ **The surface it shows on:**
- on the wall → Places › the place › On the wall (3.1, 3.2, 3.3.5);
- quick buttons on a tapped marker → 3.3.6;
- a card block → 3.3.7;
- an experience page → Experiences › it;
- the screen's edge (a screen guest that is not the mascot) → the place's On the wall, placement "screen edge" (DC23).

Media drawn **inside a marker** (a region look's fill) is not a Media here: the POI sets it in 3.3.3 as the look's declared media.
A block kind's **default** placement (Place in AR's distance, height) → 4.3; one showing's placement → its Media here. A **link's** placement on its target (the offset, scale and height of "Show it on the wall") stays with the link, at its source Media here (3.3.7). A sound's radius and falloff are placement on its Media here.

Anything with a position → Places (E5): a point the visitor sees as a marker → a POI (3.3.2); a shape or point with no marker and no card (a hunt target, a sound area that belongs to no single place) → a zone (3.2); the georeference, tracking and the safe standing spots → 3.1; an anchor or offset of one showing → its Media here (3.1, 3.2, 3.3.5).

**Q13 · Is it a route, game or moment, a setting of one, or a rule shared by every route or every game of a type?**
→ one route, game or moment → **Experiences › it**. A rule shared by every route, or by every game of a type → **6.0 Shared rules** (D21); a game sets its own value as a declared override. A set of places the visitor collects → a **Collection** game (6.2); its collectible pieces are the game's Media; its screen → 1.3 Album (D21).
- Not an Experience: a game the mascot plays **during the tour** → 7.3 (its rules) and 3.3.8 (its words per place).

**Q14 · Otherwise: list the places and systems that use it (users), take the lowest common owner, then the domain:**

| Lowest common owner | Home |
|---|---|
| one POI, zone or the wall | Places › that place, in its foldout (3.1; 3.2; 3.3.1-3.3.10) |
| the list of places and their order | the Places lists (The wall · Zones · POIs) |
| one route, game or moment | Experiences › it |
| the mascot, or the guide's rules | Guide |
| every marker of the wall (a system, a default, a table) | Marker Config |
| every card or page (chrome, sections, a block kind's defaults) | Detail Card |
| the screens around the wall, the UI several screens share, what plays at once, every wall | App: the audiences' and visit lengths' definitions 1.1 (their values of other fields, a visit length's behaviours included, are own values on those fields, §1.4, D31); the theme, tokens and shared UI 1.2; screens 1.3; sounds and haptics 1.4; policy 1.5; media and Media here on every wall 1.6 |
| the wall's media as a whole (what downloads when, how it is labelled and credited, how it is generated) | Library: packs 5.5 (their tier budgets stay in 1.5); labels, credits, partners 5.6; authoring 5.7 |
| nobody: framework code | code (Q1) |

Tie-breaks for Q14:
- **App or wall? The app-default pattern** (F17, D23; for every setting). Ask two things.
  - **Must it be the same on every wall** (policy rules, the visitor gate, the screens and their parts)? → App only; no wall override. Exception, E3: a wall may be **quieter**. A policy number a wall lowers (its budget value, quiet hours) is that wall's override, in 3.1; 1.5 holds the rule and the app default.
  - **Otherwise:** the **app default** lives in App, in the node of its domain (the theme's in 1.2; the On-tap layout's in 1.3). A **wall's own value** is a **declared override**, shown on the wall's node with "Overridden · Reset" (Reset returns to the app default). It overrides **slot by slot** (§1.1): a wall that sets All keeps the app's Playful value unless it also sets Playful's. The wall's node is Places › the wall for a value about the wall as a whole (3.1 Theme), or the wall-level defaults of its domain tab for a value of that system (2.4's default picks for marker, label, tag and On-tap looks; 2.2 per level). The data stays per wall; the app default is what a new wall starts with.
  - A setting with no app default (a wall fact: tracking, rights, standing spots) → Places › the wall.
  - Domains with no App node (Marker Config, Detail Card, the Library) have no app default: a new wall starts from the framework's defaults (E4) or a Wall Kit (E2).
- **Which wall-wide node?** A value of the marker system → Marker Config. A value of every card → Detail Card. A fact about the wall itself (identity, tracking, budget value, rights, standing spots) → Places › the wall. The AR view's zoom (range, gestures), which the markers follow → 2.5; its on-screen zoom buttons → 1.3.
- **A block kind's defaults:** how its media shows (Fit, Scale Mode, Keep model, captions on, which controls show) → 5.2; the block's own defaults (hero motion pick, words on picture, rows, Place in AR's distance and height) → 4.3 (DC19). A source choice (Gallery's "Pictures from", Audio Guide's "Chapters") is the component's configuration (Q11), not a kind default.
- **Account-wide settings** (authoring's providers, caps and spend) → 5.7, stored once and shown on every wall (E6). They are not App policy.
- **Sound:** what plays at once, audio overlap, earbuds, the locked screen → 1.5. The app-wide audio mix and ducking rule, UI sounds, haptics, feedback events → 1.4. The guide's music settings (bed, volume, under the voice) → 7.1. Which feedback event or sound a moment plays is a pick at that moment's node: a card event → 4.1; a marker tap → the On-tap layout (1.3); a hunt's find → 6.2; a screen's event → that screen (1.3). Sounds played on the wall → their Media here (A1 B11, A3 D7, A4 #71).
- **A fact about a place** (name, summary, keywords, category, level, condition, readiness, solemn, and whether it takes part in a system: search, the minimap, pointers) → 3.3.1. **How its marker looks** (picks) → 3.3.3 (A3 S8).
- **Vocabularies** → their named homes (E7).
- **A value for one theme, audience or visit length** (Playful's card edge, Fun's pace, a block hidden on Quick) is never a separate thing: route the field, then set the value with the scope bar (§1.4 Profile values). If the field does not declare that option, it is "Same for every …" (on Language and Mode the Editing line says so, not the field, D-S7): a different value needs another named look (Q8) or a framework change to the declaration.
  - **What a visit length changes in a feature** (D31, 2026-11-18) is always an own value on that feature's field, set with the bar on Quick, Classic or Deep; 1.1 holds only what defines a visit length (Shown as, About minutes). Which levels show at rest → each level's Shown at rest (2.2); how much of a story the card shows → the Story block's Story length (4.3); the Deep dive row → its Shown (4.6); how many pointers → 1.3 Pointing's How many (one cap: Quick's 2 is Quick's own value); the longest tour Explore lists → 1.3 Explore's Longest tour. A new behaviour that changes by visit length follows the same rule. (v2.2.1's interim rule, which kept these as 1.1 columns, is retired.)

**If two homes seem right:** you have two things (Q0), or a definition and an instance (§1.4). **If none fits:** the tree is missing a node. Update this index first (§8).

### 3.1 · Worked examples

| # | Thing | Home |
|---|---|---|
| 1 | A new image of a POI | Q11 → Places › the POI › Media. A Media here cell on the card shows it (Q12). Library › All media lists it. |
| 2 | A new carousel kind | Q1 code. Its looks: Q8 → 5.2 › In a card. |
| 3 | A new card layout | Three things (Q0). How every card lays out its sections → 4.1 Card layout (Unity's Navigation › Layout, `CCD:206`). A ready-made sequence of blocks → 4.5 Card starters. A linked grid of rows in one block → 4.3 Block layouts. |
| 4 | A new button look | Q8 → where Q7 defines the button: used on several screens → 1.2 › Buttons. W's second button look in On tap (`W:24_tab_app.js:415-420`) is dropped. |
| 5 | The guide's new line | A tip → 7.4 › its item. A step or a remark about one place → 3.3.8. A route stop → 6.1 › the stop. Every language in the same field. |
| 6 | A new route, also one that crosses walls | Q13 → 6.1 (stored in `app.json` when it crosses walls); 1.6 lists it read only. |
| 7 | A game's rule | Fixed → code. A tour mini-game → 7.3. A standalone game → 6.2. Every game of a type → 6.0 (D21). |
| 8 | A wall-wide night effect | Q0: kind (code); its look "Warm dusk" → 5.2 › On the wall; its use and time cue → 3.1 › On the wall. |
| 9 | A new UI word | Q6 → its part's Aa, at the part's definition (Q7). A new language → 8.1. |
| 10 | The visitor's text size | Q4 → `P.profile.text`, offered in 1.3 Settings and You; the text steps → 1.2 › Type. |
| 11 | A 3D model's look for kids | Q8 → 5.2 › "3D viewer · Kids". The Family audience picks it: 5.2's default 3D viewer pick, with the scope bar on Family (Family's own value); V8 lists it in 1.1. |
| 12 | A block type | Q1 code + its defaults and declared properties → 4.3. Its uses → 3.3.7, Experiences. |
| 13 | Today's map | Kind: code. Its look → 5.2. Its use → 3.1 › On the wall, cue Button. Its menu entry → 1.3 Explore menu. Its map sheets → its component's configuration (3.1 Media). |
| 14 | A marker shape | Shape types: code. Drawing one → 3.3.2. Its look → 2.4. The default per level → 2.2. A shape's look pick → 3.3.3. |
| 15 | A cue | Q1 code; picked on a Media here row ("When"). |
| 16 | The Castelo's "The Story" text in Portuguese | Q6 → 3.3.7 › The Story block, its PT box (on the bar's Language All, beside EN; on PT, alone with the EN source line, D16 amended). The Texts check shows the same value. |
| 17 | The Paço 3D model's animations | Q11 → 3.3.4 › "Paço · 3D viewer" (configuration). |
| 18 | Which media is AI-made and not yet approved? | Q3 → 5.1, chips "AI-made" + "In review". |
| 19 | One block hides its page's breadcrumb | 3.3.7 › the block, its declared Page chrome switch. |
| 20 | One POI wants a bigger, gold marker | Q8: "Save as a new look…" makes "Point · Gold large" in 2.4; the POI picks it in 3.3.3. |
| 21 | The search box's placeholder | Q6 → holder: the Search box → Q7 finding part → 2.6's Aa. |
| 22 | A font for headings and marker labels | Q9 → 1.2 › Type › Fonts; 2.3's label looks pick it. |
| 23 | A custom symbol for the Torre | Q0: the file → Q9 → 2.4 Symbols ("Used by 1"); the pick → 3.3.3. |
| 24 | "Place it in your room" off for one model | Q11 sub-rule, "why" test: because of the content → the component's configuration (3.3.4). Which controls the kind shows → 5.2. The visitor's button → 1.3. |
| 25 | The Paço's audio, also used by a route stop page | Q11: the route is a reader → stays in 3.3.4. |
| 26 | The measured alignment error of a wall | Q14 a fact about the wall → 3.1 › Tracking (A2 F13). The Lab's simulated error → 2.7 (Q2c). |
| 27 | Show each POI's anchor error on the scene (developer) | Q2a → Scene view overlay (Editor tools). |
| 28 | The coach mark "Tap a glowing building" | Q6 → a line no single place owns → 7.4 (its item; its line varies by audience, set with the scope bar). 1.3 Help keeps the tracking hint. |
| 29 | Video captions on at start | Q8 → presentation → 5.2 (the Video look). 4.6 Video player keeps its words and Shown. |
| 30 | When another sound starts (switch or queue) | Q14 sound tie-break → 1.5. |
| 31 | A doodle card edge for Playful only | Q8: the "Doodle" edge is a card effect look → 4.4. Playful's pick: 4.4's default edge pick with the scope bar on Playful (Playful's own value; D30 answered). The toast says "Saved for Playful only". |
| 32 | A Story block hidden for Family on Quick visits | the block's **Shown** (3.3.7), with the bar on Family + Quick: the combined slot "Family + Quick ↺". 3.3.9 lists it (V12). |
| 33 | Most loops in view, edited while the bar is on Playful | 1.5 (Q1, a policy number). The field does not vary by theme: "Same for every theme", and the toast says "Saved for every theme". |
| 34 | At most 2 pointers on Quick | Q14 "a value for one visit length" → 1.3 Pointing's **How many**, with the bar on Quick (Quick's own value; D31). One cap: 1.1 holds none. V11 lists it. |
| 35 | Most loops in view, edited while the bar is on Dark | 1.5, as example 33; on a peer tab the field carries no mark (D-S7): the Editing line says "other edits apply to both modes", and the toast says "Saved for both modes". |

### 3.2 · A5's 80 test items, re-run on this tree

A5's 35 OK items land where they did (A5 §D, regression check). Its 45 failures now land as below.

| A5 items | Node |
|---|---|
| 1 (a new audience) | 1.1 |
| 5 (segmented control), 6 (icon), 7 (font), 8 (scrim), 20 (swipe threshold) | 1.2 (Q7, Q9, Q8 token) |
| 10 (an onboarding screen) | 1.3 Onboarding (D28) |
| 11 (found-it haptic) | 1.4 feedback event; the hunt picks it |
| 12 (page-turn sound) | 1.4 the sound + 4.1 the card's pick (Q0) |
| 13 (loops cap), 14 | 1.5 |
| 16 (souvenir frame) | 1.3 Capture and share (Q9) |
| 17 (Place it in your room for the Paço) | 3.3.4 (the "why" test) |
| 18 (pointer style) | 1.3 Main AR (one screen) |
| 21 (the wall's default On-tap layout) | 2.4 default picks; the app default stays in 1.3 |
| 22 (this wall's theme and mode) | the app default 1.2; this wall's other value: an override on 3.1 Theme (D23), slot by slot |
| 24 (gold serif label) | 2.3 |
| 28 (search placeholder) | 2.6 Aa |
| 29 (measured alignment error) | **3.1 Tracking** (A2 F13 chosen over A5's 2.7: the value is measured per wall on a device; 2.7 keeps the Lab's simulated error) |
| 35, 36 (media used by a route; by a second place) | 3.3.4 (readers stay; a second place offers Move up) |
| 40 (kids' story text) | 3.3.7, the Story block's Family version (an own value, v2.2); 3.3.9 reviews it |
| 41 (a Paço question also in a rally) | 3.3.8 |
| 42 (a question comparing two POIs) | 3.1 Questions (D19) |
| 43 (a Paço-only remark) | 3.3.8 |
| 44 (one POI's custom symbol) | 2.4 Symbols + 3.3.3 pick (A3 chosen over A5's "the POI's Media": a symbol is a look asset, E1, and Unity already stores it in the wall's icon library, `U:SpecificMarker/…SpecificMarker.cs:388`) |
| 46 (block kind), 51 (card control) | code + 4.3; code + 4.6 |
| 49 (picture-row look) | 5.2 |
| 52 (Navigation Bar labels) | 4.6 (a card-only part; the app's action bar is a different part, 1.2) |
| 57 (licence-expiry field) | schema code; the value 3.3.4; the chip 5.1 |
| 58 (audit) | 5.1 |
| 60 (Wall Kit) | 5.4 |
| 61 (Warm dusk at 19:00) | 5.2 + 3.1 On the wall |
| 63 (route across walls) | 6.1 |
| 66 (default scoring for every rally) | 6.0 Shared rules (D21) |
| 69 (German voice) | 7.1 (8.1 only reads coverage) |
| 70 (mascot outfit) | 7.1 |
| 71 (guide music track) | 7.0 Media (D20) |
| 74 (Places developer row) | Scene view overlay (Q2a) |
| 75 (Library Lab row: slow network) | preview bar (Q2a) |
| 76, 77 (Japanese, pt-BR) | 8.1 |
| 78 (term), 79 (one POI's synonym), 80 (Texts filter) | 8.2; 3.3.1; 8.3 |

**Score (v2):** 75 of 80 landed on one node (94 %); 5 (10, 22, 42, 66, 71) waited for D18-D28. With the decisions taken they land too. Version 2.1's independent re-run of all 80 is in §10. Version 2.2 re-routed the items the scope bar touches (1, 13, 21, 22, 40): 40 moved from 3.3.9 to 3.3.7 (§10.6). A5's caveat stays: 21, 22, 36 and 52 need one fact (the wall count, whether it was moved, whether the option is declared).

### 3.3 · The mock v3's 15 ambiguities (A6), settled

| A6 # | Question | v2 answer |
|---|---|---|
| 1 | Does a route page about a place move its media up? | No: routes are readers (§1.1). |
| 2 | Do links count as uses? | No: a link is an action of its source Media here (§1.1, §2.2). |
| 3 | Move up with shared files | The component offers to move its files; a file still used by components that stay is left, "Outside its home" (§1.5). |
| 4 | App-level media in a one-wall app | The media stays in the wall's Media; the use stays App-level (1.6); Move to App with a second wall (§1.5). |
| 5 | A block's media swap or the Media here's content? | Content: the Media here cell picks the component (§1.4). |
| 6 | Placement versus surface; intensity | Placement is where on the wall; intensity is for the wall only (§1.4). A card Media here declares its cue and its look pick. |
| 7 | The hero's name and summary | The hero shows the POI's name and summary (3.3.1) by default; an own title is a declared property of the Header block (3.3.7) (A1 B12). |
| 8 | One-use card-part looks | Allowed ("Used by 1"); the look list filters "Used by 0 or 1"; looks never move down (E1). |
| 9 | Templates: Apply where? | At the instance; Detail Card shows "Picked in" links (E2). |
| 10 | "What it does" per kind or per presentation | Per presentation of each use: 5.1 may list one component in two groups (a view). |
| 11 | Buttons on tap versus the On-tap look | The On-tap look owns the layout and "At most N"; which buttons a POI has is 3.3.6 (D10). A button's media plays In a card (EFFECTS §8.12) with the look its button cell picks; Automatic uses the kind's default In a card look. |
| 12 | Who owns an Explore entry's word? | The menu (1.3); it defaults to its target's name, and the entry may set its own (a declared content property). |
| 13 | A wall-wide guide line that fires media | The line → 7.4 (no single place owns it). The media → its target's On the wall, cue Guide line (EFFECTS §8.8). |
| 14 | Texts check coverage of component words | Hotspot labels, animation names, link and button labels are content words of the component; the Texts check lists them (filter "Media") (8.3). |
| 15 | Undo grain for text | One Undo step per field edit, committed when the field loses focus (guess: neither kit was checked) (§8). |

---

## 4 · The index (the target tree, in detail)

Each table is one tab. Columns: the node; its **role**; what it **owns** (its home); what it **never owns**, and the sibling that does; its **data**; its **Unity** counterpart; where it comes **from**.

### 4.0 · 0 · Editor tools (outside the tabs)

v1 listed three of these "outside the tabs". Version 2 lists all the audits found. D18 (accepted) numbers the area "0 · Editor tools". A tab gets its own Test node only when it gets its first whole-tab tool (Q2c).

| Group | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| Editing | Undo / Redo; the wall picker (which wall and config file is open); Save (the Lab saves as it goes) | anything in `D` | `ui`, history | Undo / Redo (`U:POIEditorToolWindow.cs:616-626`); Config path (`:555-560`); Save All to JSON + Copy to StreamingAssets (`:600-614`) | B `B:editor/shell.js:26-41`; W shell:43-45; A3 W2a, W4 |
| **The scope bar** (`editor/kit.js` scopeBar) | **the editing scope for every tab** and what the phone previews (§1.4 Profile values), one profile with the phone's Settings (`P.profile`, call 32 D1). **Five tabs**, fixed, in this order, each listing **only its options** (no All, no base: every option is equal, call 33 a), the **visitor's default** marked (a dot; its home 1.1 The visitor's defaults): **Style** (Premium · Playful), **Mode** (Light · Dark), **Language** (the wall's languages), **Audience** (Expert · Fun), **Visit length** (Quick · Classic · Deep). The dimensions are independent (call 36 c): nothing is locked, no audience moves another tab. A follow pick in Settings (Phone for Mode or Language) shows the option it resolves to, tagged "· Phone". **Every Editor edit lands in the cell of the bar's options**, whatever they are (calls 35, 36 d). **⚠ n empty** (call 33 c, v2.3.10), shown only while a declared cell is empty: it opens the list of every empty cell by its row's name and options ("Card layout and top band › Top band · Premium · Dark"), each a link that puts the bar on those options and opens the row. **Preview only**, set apart: **Text size** (Phone · S · M · L · XL) and **Reduce motion** (Phone · On): not dimensions. **A pick in the phone's Settings** (D1): **Moves the bar** (the default) / Only previews (the bar keeps its options, its edits land in them; a line says so, with "Back to the bar"). **Filling an empty field** (call 33 b, v2.3.10): **For everyone** (the default: a value written for one option also goes into every other option's empty cell; a cell that has a value is never touched) / **Only this option**; a clear is never copied. **The other language under a word** (v2.3.13): **Shown** (the default: under each word's box, the same word in the other language, muted and read only) / Hidden. **⚠ n empty** also counts the wall's words empty in the bar's language (v2.3.13). Later rounds: the counts and the review views (b3), the tint | the stored values (→ each field's cells at its home); what a field may vary by (→ code, the framework's declaration); the visitor's real choice (→ `P`, 1.3 Settings); the defaults themselves (→ 1.1 The visitor's defaults); the options' definitions (→ 1.1, 8.1); a ↺ per field (none: Undo is the one way back, its label naming the field and the options, call 36 e) | the bar's preferences and hold in `ui` (`scopeSettings`, `scopeFill`, `wordOther`, `scopeHold`; never saved with the wall); the profile in `P` | a toolbar on the POI Editor window; its preferences in EditorPrefs; the ⚠ a warning icon beside a row's label | `B:editor/kit.js` scopeBar, rowWarn; `B:editor/shell.js` (the Undo step's name); `B:editor/plan.js` edFindRow; `W:34_profiles.js:122-127`; `research/PROFILE_CONTEXT_EDITING.md` §7.1 |
| Profile differences (V10, new in v2.2) | [V] the whole wall's own values: every field with one, by option, with filters, ↺ and Use for all in bulk; opened from the Editing line's "Differences N" | the values (→ each field at its home); one option's list (→ V8, V9, V11) | computed | new | `research/PROFILE_CONTEXT_EDITING.md` §7.6 |
| The preview bar | Follow my edits, Start the app, Later launch, Device, Camera, Lab wall (Ribeira / Belém), the clock "Today is", the phone and network stand-ins (device tier, battery saver, offline, slow network), its Shown switch; it **shows** the phone's language and Reduce Motion read only (v2.2.1) | a feature's own demo (→ its row); the phone's language and Reduce Motion (→ the scope bar's Language and Motion, which set them: one value each, v2.2) | `LAB.phone`, `LAB` | none | `B:phone/preview-bar.js:10-24`; `B:guidance/editor.js:963`; `B:screen/device.js:31`; `B:world/markers.js:21`; W device, Play, HUD, keys help, camera sliders (shell:12-21; `W:12_device.js:119-127`) |
| The Scene view | the Phone or Scene switch; Wall, Style, Precision and Life modes; drawing tools; handles (a model's offset, Compare's corners, Wall Life anchors); overlays (show regions, anchor error); "✦ Add effect" | **every value it writes** (→ Places: shapes, anchors, corners, offsets; Marker Config: style previews) | `ui` | Unity's own Scene view: Move and rotate markers, the Verified lock (`U:SpecificMarker/…MarkerSceneEdit.cs:16-167`); Focus in Scene (`…SpecificMarker.cs:180-185`) | call 14; W shell:5-30; A4 #36 |
| Editor navigation | **the outline** (§0.1: how each tab opens, what it remembers, the planned nodes and TODO lines) and each tab's first line (§0.2); the steps bar; the accordion bar (Collapse all, One open at a time); Open to level, Find, category chips; Show each row's demo; each tab's json box (read only: what that tab stores); the file:// notice | a row's own demo content (→ its foldout, Q2b); Editor words (→ the Editor's code) | `ui` | none | `B:page/page.html:7-11`; `B:editor/accordion.js:23-35`; `B:editor/card-tab.js:11-12`; `B:editor/demo.js:62` |
| Unity-only chrome (DEV) | streaming path, marker prefab, the rig's wall-mesh field (the mesh itself is 3.1's data); Load and Clear Rig; the Play / Build gate; the dev-feature build check; Reset Hidden Messages; the Dev, Fonts and Log menus; Regenerate USS, Regenerate Default Media, Rebuild Font Atlases; the `.vtt` importer; generators (project-wide machinery, Q1-Q2a; an import for one component sits on its row, Q2b) | what they import or build (captions → their component, 3.3.4; fonts → 1.2; the theme's USS → 1.2) | Editor-only | `U:POIEditorToolWindow.cs:148-235, 561-595`; `E:DevFeatureBuildCheck.cs`; `E:DevTools/*`; `E:Fonts/*`; `E:Theme/ThemeUssGenerator.cs` | A3 W2b-W9, T3, T7, T10-T13 |
| The assistant's panel (later) | the panel where the Claude / MCP assistant works (LAB ONLY) | its jobs, providers and spend (→ 5.7 Authoring, D22); its outputs (→ Drafts at their home's Media) | -- | -- | A4 #68 |

### 4.1 · App

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 1.1 Profiles | [D] vocabulary (audiences, visit lengths, E7) + [R] (interests) + [V] (V8, V11) | **The visitor's defaults** (call 33 e, v2.3.9; v2.15.0): each dimension's option the phone starts on, one row each, marked on the scope bar: Style and Mode as references to 1.2 › Theme and mode (their home, D23), Language (Phone · the fallback: `D.wall.langs.opensIn`, shown in 8.1 as a reference), Audience (`D.app.defaultAudience`: Expert), Visit length (`D.app.defaultLength`); a change moves the preview onto the new default; the **audiences**, Expert (the default) and Fun (name, Shown as, age band: Fun 7-11, Expert 12+; never a style or a visit length: the dimensions are independent, call 36 c; never a design value: the audience changes only content, call 37 a) and **visit lengths** (Shown as, About minutes: D31, v2.2.2; the behaviour columns POIs at rest, Story length, Deep-dive block, Pointers at most and Longest tour left for their features' fields): definition rows, not scoped by the bar ("Defines every audience", §1.4); **What an audience changes** (V8) and **What a visit length changes** (V11): every own value of one audience or visit length across the wall (picks, words, Shown), with ↺ and Use for all; **Try as a visitor** (plays one visitor's own resolution, Auto included; built: Try; a LAB demo on this foldout, Q2b); **Interests**: the emphasis rule (glow and ★ on markers, first among pointers) | **an audience's or visit length's values of other fields** (v2.2: own values at the field's home, set with the scope bar): a look pick (→ that domain's default picks: 2.4, 4.1, 4.4, 5.2, 1.3, 7.1), the mascot's liveliness and character (→ 7.1), how much the mascot speaks (→ 7.4 Talkativeness: the pace and the ratio, call 45), a kind's option such as Knowledge Check's Try again for Fun (→ 4.3, A4 #60), a word's version (→ its holder, D26 amended), a block's or step's Shown (→ 3.3.7, 3.3.8); **what a visit length changes in a feature** (D31: own values at the feature's field): which levels show at rest (→ 2.2 Shown at rest), how much of a story the card shows (→ 4.3 Story length), the Deep dive row (→ 4.6), how many pointers (→ 1.3 Pointing's How many), the longest tour Explore lists (→ 1.3 Explore), Tell me more's deep parts (→ 7.2); a look's values (→ 2.x, 4.x, 5.2, 7.1); the theme's tokens (→ 1.2); the interest list, i.e. which categories are interests, and their labels (→ 2.1); where and how the visitor is asked (→ 1.3 Onboarding, Settings and You); the pointers and their cap (→ 1.3 Pointing; 1.1 no longer caps them, D31) | `D.app.audiences`, `D.app.times` (`B:core/profile.js:23-30`); B's `D.app.audiences.<a>.character`, `.mascotLife`, `.hidden` move onto their fields (`.guidancePreset` is gone, call 45: Talkativeness's cells, 7.4) (guess at the shape, §1.4), `.roundness`, `.density` and `.ornaments` are gone (call 37 a); the audiences are `expert` and `fun` (call 33 d: Fun Family's values, Expert Explorer's); `.look` and `.time` are gone (call 36 c: no audience sets the style or the visit length); of `D.app.times` (`B:core/profile.js:28`) only `minutes` stays: `shortTour` and `deepDive` become each tour step's Shown (3.3.8) and Deep's own value of 7.2's Tell me more deep parts (`B:audiences/audiences.js:38`, `B:guide/tell-more.js:20`), and W's `levels`, `card`, `deep_blocks`, `pointers`, `tour_max` (`W:34_profiles.js:335-339`) move to 2.2, 4.3, 4.6 and 1.3 (D31, v2.2.2); `D.app.onboarding` split (the options here, the page in 1.3) | `config.json` app settings (new) | B `ap:prof` (`B:editor/app-tab.js:55-81`); W `W:34_profiles.js:313-346` **P10.2 (call 121 f):** each visit length owns two definition rows, **Stops at most** and **A stop's telling at most** (`D.app.times.<len>.stops`, `.stopS`; Quick 4 / 60 s, Classic 7 / 120 s, Deep 12 / 180 s); Classic and Deep fill a stop with its deeper parts (Tell me more) up to that budget. **P10.7t (calls 143, 147 a):** "visit lengths" become **Depth** (Quick · Normal · Deep; PT Rápida · Normal · Aprofundada): Tells (passive: importance 1-3, 1-6, all), Places (a hierarchy rank per level), Prepared beyond (+1 level, +2 importances by default; `D.app.depth`). **Retired:** About minutes, Stops at most, A stop's telling at most. The interest list → 8.2, kind Interest. **P10.7w (call 153 d):** Prepared beyond: prepared places show as quieter markers with no name; each further tap on the card's More opens as many importances more, to the place's end. |
| 1.2 Design system | [D] + [V] (V9) | **What a theme changes** (V9: every own value of Premium or Playful across the wall, with ↺ and Use for all); **Theme and mode**'s first rows: the Style and the Mode a new visitor starts on (`D.app.theme.style`, `.mode`: the theme's own picks, a wall's own start in 3.1; v2.15.0); **the theme** (Premium, Playful) per mode, edited with the scope bar (Theme All = the base, `Theme.default`; Playful = Playful's own values; light and dark side by side as peers on Mode All): colour roles (incl. `labels`, `tags`, glass, panels, icon buttons), type and the text steps (**Small labels**: the eyebrow and every group's Label caps, which follows the look, G23, v2.3.5), spacing and shape, **depth, motion and touch** (shadows, blur, scrim, timing, easing, touch thresholds; **Tint: cue**, read-only, and the gradient role `--ts-fade-card`, G15-G16, v2.3.5; the chrome's step-back and parallax over the camera, A4 #20); Under Reduce Motion (Fades / Cuts) and the app's Reduce Motion default (call 13); **the app default** (D23): the style and the mode the visitor starts on (their rows in 1.1 The visitor's defaults, reference rows here, v2.3.9), accent, roundness, **Block cards**, density (and the **card gutter** it sets, read-only), **Control edges**, **Shadows**, glass, depth and motion level (v2.3.3), the values every wall shows unless it declares an override (slot by slot), and what a new wall starts with; the closed choices vary by Style and Mode (call 37 a; a style's own option, Playful's Cobalt, Round, Solid, is its cells' value, edited with the bar on that style, call 33 h; an empty cell shows the style's own value, call 37 b), except the style and mode picks themselves, which vary by nothing (§1.4); **look assets:** Fonts (one library for the UI and the marker labels; each face row holds its pick, its Aa and its Unity key: the display face per look, the body face; v2.16.0), UI icons (the one line set; Playful's doodles too, P4) (built in P3.3b2, v2.3.4); **the UI components shared by several screens, or by screens and cards:** button, icon button, chip (the row's **Edge fade**, G14), segmented (grows with its words, a list of rows when a word does not fit, G22; the thumb on the control edge, G24), switch, slider, row and list, tile, panel, sheet (its stops, grabber), top bar, the **action bar**'s look (W's "Navigation": current tab, bar, fill, labels), dialog, messages (toast, banner; the **Cue surface** Ink / Glass, G18), badge, progress, loading (the **Tiles** option Azulejo / Plain, G20; the skeleton on the hair line, G19), bubble, choice, the **Stamp** (a place's tile of the wall: the album, its sticker, Collect; v2.16.0), the type roles (with **Question**, v2.16.0), the **Media frame** (every block picture: corner, dim in dark, arch, bleed, caption; v2.3.3), the Reconstruction label and "How we know" sheet; each with options, declared properties, Aa, demo; **the card-only parts** (navigation bar, Locate pin, Open Row, section opener, block frame, page foot, Next up) are registry components too, shown here only as reference rows to their home in 4.1, 4.2 or 4.6 (v2.3.2) (a component's options vary by Style and Mode where it declares so, §1.4); **LAB rows:** Free colours (peers on Mode All, scoped by the bar's Theme), the kit page background, Additions for the ThemeAsset. | a part used on one screen (→ 1.3); one audience's or visit length's list of own values (→ 1.1, V8, V11); every own value of the wall (→ V10, 0 · Editor tools); only in cards (→ 4.3, 4.6); only by the guide (→ 7.1, 7.2); finding parts (→ 2.6); media looks (→ 5.2); marker symbols (→ 2.4); the app's destinations (→ 1.3 Main AR); the audiences' definitions (→ 1.1); a wall's own theme value (→ 3.1 Theme, a declared override, D23); the marker looks each theme starts with (→ 2.4's default picks, D24), and every other domain's per-theme default picks (→ that domain, D30); a media effect's Reduced form and still (→ its look, 5.2). A wall that must be calmer lowers its **motion level** (3.1 Theme, a declared override, D23, E3); there is no separate Wall Life switch; the card's Navigation bar (→ 4.6) | `D.theme` (`B:core/theme.js:18`); the app default (guess: `D.app`; each wall's value stays in `D.wall.theme`, D23); `D.app.motion` (`B:services/motion.js:14`) | ThemeAsset, `Theme.default.uss`, `CardTokens.uss`, `Runtime/UI/Components/`; FontKeyLibrary (`R:UI/World/Markers/FontKeyLibrary.cs`) | B `ap:look`, `ap:depth`, `ap:free` (`B:editor/app-tab.js:47-96`); W `W:32_design.js:300-350`, `W:24_tab_app.js:538-560`; call 17 **The tour balloon (P9.0, call 106 b; read only, awaiting approval):** the Bead, Caption and Panel sizes, the string, the spring (`--ts-duration-spring`). |
| 1.3 Screens | [I] + [D] | **Start** (loading lines, its words, its own picture). **Onboarding: the whole first-run flow** (D28): its pages (hello, who is exploring, how long, the theme, interests, the camera), their order, the questions and offered rows (W's "Ask the look" → Ask the theme; Ask who, Ask how long, Ask interests; quick icons; language icon), launch, Skip and memory rules, Playful's decoration, and every page's words (the mascot's line on a page is that page's words; B's First pages merge here). **Main AR screen:** the action bar (arrange; its buttons, which are the app's destinations; the mascot's slot), the finding parts as one reference row (each finding part's switch, place and words are 2.6's, v2.16.0), On the wall's "Visitor may change On the wall" (Settings › On the wall), where the card's Mini player sits after the card closes, Where am I (the minimap's place, "Near …"), Help (the tracking hint), Names on the wall offered, Pointing (its look, when it leaves the screen, **how many** (the one cap on pointers; it varies by visit length: Quick's cap is Quick's own value, D31; was 1.1's Pointers at most, W's `pointers`), pick by, from level, how far), Zoom buttons (A3 G36). **On tap:** the app's default layout pick (it varies by Style and Mode, §1.4, call 37 a; a wall's other pick: 2.4, the app-default pattern, slot by slot), the base button order and Auto rule (D10), button labels and short labels, when the phone moves, Ask field; **its looks [D]:** On-tap layouts (what appears around the marker: ring, pulse, spotlight; the tag look it picks from 2.3 and its placement; actions; distance; **screen card**, a pick of 4.1's declared "opens at", A2 F17), button groups (radial, capsule, in the tag, dock, tiles; at most; labels under icons); **Coming soon on the wall** (badge, line; call 14, A4 #32). **Explore menu** (entries; an entry's word defaults to its target's name; their order, which may vary by audience: W's "Games first", games before tours for children; **Longest tour**: tours longer than it, by each route's minutes (6.1), are left out; it varies by visit length, D31; was 1.1's column, W's `tour_max`). **Settings and You** (**Settings shows**: read only, each choice the visitor may change, switched inside the element it offers: the guide's voice, speed, music, captions and mascot in 7.1, Haptics and sounds in 1.4, the language in 8.1, On the wall on Main AR, Help and about with the first pages here (v2.16.0, call 75 d); the areas and every offered row: Tips and Games on the tour (A1 #124), Downloads, Detail level, Sound of the place, hand gestures; the "How to use the card" entry, which opens 7.4's walkthrough; Audience in Settings words; You: stats, My list (the one list every ♥ writes; P10.7d: its rows in the route's order with Go, the same sheet as Main AR's list pill)). **Capture and share** (planned: tools, the souvenir frame, label and credit layout, share targets). **Album** (D21; on per theme, call 14: a declared option that varies by theme, §1.4): the screen that shows the visitor's Collection games, their progress and stickers, and its Explore entry. **Onboarding's Where to ask** (call 145 a, `_4.7` §6.7): How long, Interests and Exploring together each At the start · In the tour (the default) · Never (Who's exploring keeps its own: At the app's start · On the first card · Never); In the tour, How long is the first route's panel, Interests and Exploring together in-tour asks (their moments passive, their words in 6.0 › Azu's offers). **Settings** gains Your visit › Exploring together, The guide › Quiz along the tour (shown while 6.2's Along a route allows it) and Suggestions (From this visit · What I look at · Off), and "Show me tips and questions again". **Album:** its medals are a reference row to 6.2 › Medals. | the first run's options (→ 1.1 audiences and visit lengths, 2.1 interests, 8.1 languages); the mascot's look and manner (→ 7.1) and its tips (→ 7.4); the sets of places (→ 6.2 Collection games); tag looks (→ 2.3); the finding parts' options and words, and whether voice search is on (→ 2.6); the Mini player itself (→ 4.1); a wall's or level's On-tap pick (→ 2.4 default picks, 2.2); a POI's buttons (→ 3.3.6); tag colours (→ 1.2); how the marker itself reacts (→ 2.4); the card's soon state (→ 4.6); the coach mark (→ 7.4); the ✦ button's options and its menu (→ 7.2); the mascot's portrait (→ 7.1); what an entry opens (→ Experiences, Places) | `D.app.settings` (`B:core/state.js:32`), `D.app.main`, `.explore`, `.tap`, `.soon` (W); On-tap looks in the look registry | UI Toolkit screens (new); `zoom_settings.show_ui_buttons` (per wall today, E6) | W `W:24_tab_app.js:375-530`, `W:31_main.js:24-163`; B `ap:set` (`B:editor/app-tab.js:100-107`) **P10.2:** Where am I's mini-map and the route's **wall strip** are one element (`world/wall-strip.js`; Unity `WallStripView`, UI Toolkit): folded to a bar, open on a tap, open in the rest view where it is the mover; Settings' Auto means "during a route". **P10.4 (call 129 d, `_4.5` E1):** Main AR screen › **The wall's welcome** (a foldout inside Main AR screen, `world/wall-welcome.js`): The welcome (On / Off), The wake (The wall wakes / None; a WallMoment, 6.3's pick later), Play (On / Off; a gentle soon until 6.2's games), Watch the wall (On / Off), Try; its words (Aa, owner `ap:welcome`); data `D.app.welcome`; Unity `WallWelcome`, a `WallMoment` Timeline (PROPOSED). **P10.5:** Album › Sets is passive, taken from the wall's sections (a set: its places and finds; a detail stamp only by looking, `zone:<id>`; a set complete offers Hear the set's story; Expert: no stickers); You › Expert shows Places seen n of m. **P10.6:** Onboarding › Who's exploring gains **Ask Exploring together** (On / Off; `D.app.onboarding.askTogether`): "Exploring together? Yes, together / Just me" beside Who's exploring; the answer `P.profile.together` (Unity `FamilyMode` PROPOSED). **P10.7:** Album › **Stamps** gains **Route stamps** (automatic, one per route) and **Badges** (an accordion, each badge's name in place, its rule a code declaration; data `D.wall.badges`: Explorer, Religious Lisbon, Royal Power, Survivor of 1755, Connoisseur; `P.found` keeps `route:` and `badge:` entries); Expert's You shows Stamps n / m, no sticker. Later: the badges may move into 6.2's Collection game once D21 is built. |
| 1.4 Sound and haptics | [D] | haptics, strength, sounds (named **UI sounds**, look assets), volume, **feedback events** (was "the moments table": a named event → haptic + sound; a game, card, screen or On-tap layout picks one; among them "The mascot knocks", the haptic Double knock), **the audio mix**: the app-wide ducking rule (the voice ducks music and the sound of the place) | what plays at once (→ 1.5); the guide's music settings, incl. how far it sits under the voice (→ 7.1); sounds played on the wall (→ their Media here); which sound a card event plays (→ 4.1); which event a marker tap plays (→ 1.3 On tap) | `D.card.fb` (`B:phone/feedback.js:2`) → `D.app.feedback` (guess) | AudioSource one-shots; native haptics | B `s4h` (`B:editor/card-tab.js:111-116`) |
| 1.5 Policy | [R] | **what plays at once:** showcase moments at once, loops in view, audio overlap (switch or queue), when earbuds disconnect, with the screen locked, the Android earbud check (A1 B11, A3 D7-D8); device tier, battery saver, lower the phone, freeze the frame, the budget rules; the second reviewer (Off; On for institutions); hand tracking used; the visitor gate (read only); the pack tier budgets, "offer before the visit on Wi-Fi", Showcase streaming; social switches for shared moments and visitor content, and its moderation (later; visitor content is never Media). | a wall's budget value and other quieter overrides, such as quiet hours (→ 3.1, E3); a kind's cost (→ code); a wall's marker effects on or off (→ 2.4); the mix (→ 1.4); the packs and the pack meter (→ 5.5, D22); the label rules (→ 5.6) | `D.app.policy` (proposed; M:233) | `EffectDirector`, `EffectGateRule`; `CCD:351, 355` | M (M:921-945); A1 #73-74; A3 D7-D8; A4 #52, #75 **Comfort** (`pol:comfort`, P9.0): the dead zone, the grace before Away (1 s), the tilt for Lowered (45°), the longest phone-up (45 s), Lowering the phone (Rest view, the default / Pause the tour). **During a tour: the rest of the wall** (Dimmed, the default / As is; P9.1, call 110 a): the spotlight on the told place. |
| 1.6 On every wall | [I] | App-level Media here (uses that play on every wall); **App media**, the home of media shared by several walls (with one wall, it stays in the wall's Media, §1.5); cross-wall routes, a read-only list [V] (F23). | wall-level media (→ 3.1); routes (→ 6.1); looks several walls share (→ the "On every wall" group of each domain's look list, D27) | `app.json` (M:398) | `EffectUse` at App scope | M (M:942-944) |
| 1.7 Feedback | [D] | **What the visitor tells the museum and what the app measures** (round The developer's notes): **Where messages go** (the form service and its form's name: Unity Web3Forms, to the museum's email); **Suggest a correction · Add something** (On · Off: every card's foot; a correction picks its block, then the field, the text now and the text proposed, the language and the app's version; read by a person, applied by hand in the POI Editor); **Ask for an opinion** (At a tour's or a route's end · At a route's end only · Never: five stars and a comment under What next?'s keepsakes, once a visit); **Study mode** (Off · On) with **SUS** and **UEQ-S** (their words the standard's, never edited) and **the experiments** (an accordion: How places show (Markers · Outlines), The visit length (Quick · Classic), The style (Premium · Playful), each Off · On: one option a visitor, picked from the anonymous id, kept for the visit, logged on every event); **Automatic metrics** (On, after consent · Off) and **the event's fields** (read only: the one schema); the consent's words (Aa); **the live log** (LAB ONLY: the outbox, Export JSON, the sheet's CSV) | a place's Learn more links (→ 3.3.7); the feedback events' haptics and sounds (→ 1.4) | `D.app.feedback` (endpoint, content, ask, study, sus, ueqs, metrics, experiments[]); the visitor's `P.fb` (consent, id, session, variant, asked) | FeedbackSettings (asset), FeedbackOutbox (Web3Forms; Unity Analytics; the study sheet by a Google Apps Script), ConsentView, ExperimentRule, MetricsLogger (PROPOSED) | the developer's notes (call 226) |

### 4.2 · Marker Config [D]

The wall's marker system: how every marker looks and behaves (was "Global Scene"). A POI only picks (Places). **Not the wall itself:** the wall's identity, tracking, standing spots, budget, rights, kit, media, questions and theme are Places › The wall (3.1). Its first line says so (§0.2).

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 2.1 Categories | [D] vocabulary | the category table: label (every language), colour, symbol pick, its keywords column, its **interest label** (optional; A2 F15) | a POI's category (→ 3.3.1); the symbol files (→ 2.4 Symbols); the emphasis rule (→ 1.1) | `category_styles` (`WCD:93, 381-408`; `label_by_language` `:392`) | Marker › **Category Symbols** (`U:GlobalScene/…MarkerDesign.cs:57-133`), `DefaultCategoryStyles` | W `cats` (`W:21_tab_global.js:10-11`); U **P10.7c:** a category's use count includes the places that have it as Also. |
| 2.2 Hierarchy Levels | [D] vocabulary (each level's picks override the wall's defaults, 2.4) | each level: name (every language), priority, layers (point, region, tag, model), its picks (point, region, tag, model and On-tap looks), **its own declared values over the wall's defaults**: size, show label, label style (over 2.3), marker effect picks, spin ring, reveal delay and duration, facing (over 2.5), keywords (A3 G24-G27, A2 F23, F36); **Shown at rest** (whether the level's POIs show on the main AR screen before a tap; a tapped POI always shows): it varies by visit length, so Quick's "the top level only" is Quick's own value Off on every lower level (D31; was 1.1's POIs at rest, W's `levels`) | the looks (→ 2.3, 2.4, 1.3, 5.2) | `hierarchy_levels` (`WCD:466-533`) | Hierarchy Levels (`U:GlobalScene/…GlobalScene.cs:109-372`); its "Aa" button → **Label style** | W `levels` (`W:21_tab_global.js:154-159`); U **P10.7t (call 145 d):** each level gains **Priority** (`D.wall.levels[i].priority`; Hub 1, Landmark 2, Detail 3; `_2.3`'s rules) and a passive "Used for" line; one reader `levelRank(p)` for the fill, the search's tie-break, the pointers and the labels. **P10.7w (call 153 e):** The wall's levels gain each level's **Name** (every language), **+ Add a level** (a new level goes last, its Priority the next number) and each level's **Remove** (its places fall back to the last level; one Undo step each; disabled with one level left). |
| 2.3 Labels and tags (was "Labels, Text & Fonts", D25) | [D] | the **marker label looks**: shown (always, on tap, off), chip or halo, gap, size, face (a pick from 1.2's Fonts), position (A2 F10); **the tag looks, one family** (D25): label, chip, card, immersive, panel; a level's tag layer uses one at rest, an On-tap layout picks one on tap | a label's or tag's words (→ 3.3.1 the name and summary); label and tag colours (→ 1.2 `labels`, `tags` roles); the fonts (→ 1.2); which tag look a tap shows (→ the On-tap layout, 1.3); the wall's default label and tag picks (→ 2.4). **Who picks a label look:** a point look names one; a level's Label style (2.2) overrides it; a POI's pick (3.3.3) overrides the level's | `label_*` (`WCD:55-66`); tag looks in the look registry (proposed) | `LabelsAndFonts.cs`; tag looks new | U; B locked (`B:editor/global-tab.js:8`); W `W:21_tab_global.js:14, 22`, `W:33_markers.js:251-253`, `W:24_tab_app.js:429-438` Each tag look gains its **Playing** state (`tag:playing`, P9.0): the On tap tag as the tour balloon on the wall. |
| 2.4 Markers | [D] | **the marker looks:** point, region (with its fill's nested media options: fit, opacity, plays; A2 F5), badge, outline, marker effects (pulse, ripples, halo, beacon), intro, idle, **how the marker itself reacts to a tap** (A2 C6); each named, based on a framework look vN ("base updated: review"), "Used by N · N overrides"; **the wall's default picks** (point, region, label, tag, On-tap layout, marker effects on): fields that **vary by Style and Mode** (§1.4, call 37 a); on the bar's All they show the base with one chip per theme that differs, the "one column per theme" of D24 (Premium → Classic, Playful → Storybook; D24 amended: a theme never picks them, Playful's pick is Playful's own value here); the **badge categories** table; **the condition scale** (part Condition: each step's words, order, outline (its level and line style, one choice) and badge symbol; read by the marker's status ring and badge, and by the card's Status and Compare Points, whose default look draws the same badge and line); **Symbols:** the wall's symbol set and outline ring sprites (`MarkerAssets/`), a one-POI symbol ("Used by 1"), the framework's symbols read only | a POI's pick (→ 3.3.3); a level's pick (→ 2.2); label looks (→ 2.3); the category rows (→ 2.1); what appears around a tapped marker (→ 1.3 On tap); a model's look on the wall, wall effects, the wall reveal (→ 5.2); UI icons (→ 1.2); the Coming soon badge and line on the wall (→ 1.3) | marker fields (`WCD:16-48`), `effect_defaults` (`:248-366`), `badge_categories`, `outline_levels` (`:97-101, 412-462`), `marker_icon_library_resources_path` (`:87`); the marker looks in `D.effects.looks` (kinds point, region, marker effect: W's styles and the phone's pin and found rings), the default picks in `D.effects.picks` | `MarkerDesign.cs`, `Effects.cs`; `SpriteKeyLibrary` (`IconLibrary.asset`); `MarkerSymbolTexturePostprocessor.cs` | U; B locked; W point styles (`W:33_markers.js:220-263`), region styles (`W:21_tab_global.js:51-147`) |
| 2.5 Orientation · LOD · Zoom · Displacement | [D] | how markers face, thin out, cluster and make room; **zoom behaviour** (range, gestures; the markers follow the zoom) | the zoom buttons (→ 1.3 Main AR); a level's facing (→ 2.2); which levels show at rest on a visit length (→ 2.2 Shown at rest, D31) | `WCD:656-790` | `Orientation.cs`, `LodZoom.cs`, `Displacement.cs` | U; B locked |
| 2.6 Select, Filter & Search | [D] | **what search and filters find and how they behave:** selection, matching, typo tolerance, facets and dimming, results and views, recent searches, search suggestions (the suggested next place is 7.4's), "places / places and questions", keyword fields, voice search; **the finding parts**, each with its switches (shown and where), its options and its Aa, in its own foldout (v2.16.0: the switches moved here from 1.3 Main AR): **Search box** (Search: at the top / off, Voice, "Near …"), **Filters button** (Filter button, Category filter: where the chips sit), results panel, no-results messages, voice indicator, **Wall mini-map** (when and where, Places on the map; size, projection, bounds) (A1 B6, A3 G44-G48) Explore's filter sheet's **Still standing** (a place's Today, 3.3.1). The search's empty field shows **For you** before Highlights once the visit has signals (6.0 › Suggestions decides; 2.6 only hosts it). | the main screen's other parts (→ 1.3 Main AR, which shows the finding parts as a reference); synonym groups (→ 8.2); a POI's keywords (→ 3.3.1); a table row's keywords (→ 2.1, 2.2, 2.4); the answers to questions (→ 7.5) | `select_filter_search`, `search_fields` (`WCD:133-141`) | `SearchFilter.cs` | U; B (`B:editor/global-tab.js:4, 11`) **Built (P10.7b):** the **Search box** foldout: Suggestions (On / Off), What it finds (Places / Places and sections, the default / Everything with the hunt's details), Recent searches (On / Off), a passive line for the rows' code declarations (at most 5, 4 at text L; Ask last; one typo from 5 letters; near you first), the passive "every place can be found" check, and its words (Aa, owner `g:10s`). One finder `world/find-plan.js` (Unity `TileStories.Find` PROPOSED), one row `placeRow`, the grid combobox. The results panel, no-result messages, recent searches and suggestions are built. **P10.7c:** the Search box gains **Filters** (Categories and sections / Categories / Sections / Off) and **The map** (On / Off), plus two passive rows: the strip and the loupe's declarations (the strip at the panel's foot; a 160 pt square loupe, 200 at text L, 28 pt above the finger, at the 44 pt scale rounded up) and the check "every place can be tapped in the loupe". The Filters button keeps only "Filter button" (it opens the search on its chips); the old Category filter row (`lenses.at`) is removed: Filters is its one home. One reader `findCatOk` for the markers, the pointers and the mini-map. Unity: `WallLoupe`, `LoupePlan` PROPOSED. **P10.7e:** Search box › **Voice** is Fills the field (the default: the field's microphone, on Main AR and in Explore, writes what is said as typed text; the Lab's stand-in when the browser has no recogniser) / Opens Ask (the old microphone) / Off; **What it finds** defaults to Everything (a running game hides its answers and offers its hint row; a detail found outside a game opens its own docked card with Show me). The Filters' facets grow interests and the 1755 fate (Explore's filter sheet, the same `ui.findFilter`), one reader `facetFilter` (`FacetFilterRule` PROPOSED). |
| 2.7 Test (was "Test & validate") | [LAB] | the Lab's simulated alignment error; notes on the Style and Precision views. Unity's per-section Test sub-foldouts stay at the end of each section (DEV, Q2b). | the measured alignment error (→ 3.1 Tracking); the Reduce Motion stand-in (→ preview bar) | `D.test` (W) → `LAB` | DomainTest per section (`U:Shared/…DomainTest.cs:28-44`) | W `rs_test` (`W:21_tab_global.js:39-42`) |

### 4.3 · Places [I]

Three lists, one heading each (§0.1): **The wall** (one item, 3.1, named by the wall: "Ribeira"), **Zones** (shapes with no card, 3.2) and **POIs** (each opens a card, 3.3). **The POIs list holds only points with a card;** a point on the wall with no card (a view, a stretch of arcades) is a zone, never a POI. The tab opens with the three headings open and their items collapsed; a POI opens on its sections 3.3.1-3.3.10, collapsed. There is no separate picker.
- **The lists** own the list of places and **the POI order**: the POIs list's order, changed with Move earlier / Move later on each row (Unity's ↑ ↓, `U:SpecificMarker/…SpecificMarker.cs:195-209`; guess: the visitor sees it as the "N." numbering; A3 S3).
- Every Media here is edited here, on its target (EFFECTS §5.9). Every media item made for a place is edited in that place's **Media**.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 3.1 The wall | [I] | name and config; **Tracking:** Immersal map id, reference photo, planes and photo poses (EFFECTS §8.5), georeference, GPS unlock radius, QR code, fine-lock reference photos per panel (with light and review date; never shown to visitors, so not Media), the **measured alignment error**, field-test results (read only); **safe standing spots**; Budget (value + meter); **Rights and permissions** (artwork licence, scanning permission); **quieter overrides** of 1.5's numbers (quiet hours; E3, Q14); Sources: the wall's general bibliography (guess; each media item's sources are in its record, §2.2); **Start from a kit** (applies a Wall Kit, "Compare with the kit"); **Media** (home `media/_wall/`, incl. the wall's own stock); **On the wall** Media here; Everything on this wall (V4); **Questions** (D19): the bank of questions about several places (quiz, guess, hints), read by the tour's quiz, rallies and Knowledge Check blocks; **Theme** (D23): "This wall uses: the app's default (Premium)", and the wall's declared overrides of the theme's closed choices (theme, mode, accent, roundness, Block cards, density, Control edges, Shadows, glass, depth, motion level; v2.3.3), **slot by slot** (§1.1): each slot (All, Playful's, Family's) "Overridden · Reset" on its own, and a slot the wall has not set shows the app's ("Playful differs: Doodle (from App) ↺") | the budget rules (→ 1.5); the marker system (→ Marker Config); look assets (→ their domain); the Lab's simulated error (→ 2.7); the themes and the app default (→ 1.2); a question about one place (→ 3.3.8) | `D.wall` (`WCD:11-12`); `D.wall.theme` (`B:editor/app-tab.js:82-86`); `D.wall.questions` (P10.7); M `walls[]` (M:237-255) | `WallConfigData`, `ImmersalWallTracker`; `media_resources_path`, `default_media_library_resources_path` (`CCD:24-28`) | M; W `W:21_tab_global.js:5-9`; B `s1m` (`B:editor/texts.js:51-53`); A4 #79-83 **The leash** (`wall:leash`, P9.0): the standing spot's distance and the leash shown as "1.2 m ≈ 25°" (one distance built; Safe standing spots still to do). **On the wall › each scene** (`wsc:<id>`, P9.1, call 111): Told at, Scope (Wall / Region), Length · Quick / Classic / Deep, Sensitive notice, Minimum age, Haptics under Reduce Motion, The offer, The quiet line, The rebuilding line, Mood (Solemn, read only), Its record, and each Part with its forms (the build checks them). The scene foldout (P9.2, call 113): **For this visit** (read only: the plan for the scope bar's visitor, what is dropped and why); each **Part** shows its seconds per visit length, its shortest time, versions and layer; six **Sound** rows (a clip from the Library's sound records, a volume). **Budget: 25, approved for the demo wall** (call 117 c; a scene counted alone). The scene foldout gains **The fall plays** (code / H2 video / H2 GLB; H2's GLB the default, call 117 a) and **Plays now** (P9.3), **The cracks play** (the code hairlines / H2c's crack mask) and **Cracks now** (P9.4). **The wall's scale** (`wall:scale`, P10.1): Not verified / Verified and its length (passive); the routes' walks and the pointer's distance read it (the first piece of Tracking). **Built (P10.5):** *The wall's sections*: **Cut into N sections** (one Undo step; each section's story kept by its number), the real wall's count (C5: 8) shown passively, the current sections; the Lab's wall cut into 4, each named from its places. **P10.6 (call 137 a):** the Lab wall ships hand-written section names (Up on the hill, At the castle's feet, By the river, Towers and domes); Cut into N still names its sections from their places. **P10.7:** **Questions (D19) built** (`D.wall.questions`, tree part `wall:questions`): questions about several places, each in place: its answer (a place or a section), its choices, its explanation, Fun / Expert, EN / PT, Shown. **P10.7w:** the Lab's short wall is cut into 4 sections, the Lab's default **long wall** (six copies of the picture, 12 places, Lab only; the preview bar's Long wall switch, `?wall=short` for the older tests) into 6, one per copy. |
| 3.2 A zone | [I] | name, shape (area, line, point: a hunt target, a sound area, any shape or point with no card); **Media** (`media/zones/<zone>/`); **On the wall** A find's **Motif** (8.2 kind Motif): the place in its section shows it, the medals and suggestions read it. | a card or a Guide script (zones have none: a line about a zone → 7.4) | `D.wall.zones[]` (P10.5; M:256) | `WallZone` | M, new **Built (P10.5) as a list node, Zones** (`D.wall.zones[]`; Unity `WallZone`, `WallSection`): a **section** owns its name, right edge, standing spot, its set (passive) and its story; a **find** owns its name, shape (a box for now), the find tag, A repeated pattern and its Reader line. Never: a find's words (in place on 6.2, stored on its first zone). Opening a zone makes it current; while 3.2 is open the phone's wall draws the sections. **P10.6:** a find's **Reader line** is live for G9 (the Reader's psst, "For the grown-up"); the eight Lab finds have theirs. |
| 3.3.1 POI · Identity | [I] | name and summary (**every language**, DC34); **what the place is:** category, level, keywords (and one-POI synonyms), **Readiness** (Ready / Coming soon), **Condition** (has one, level, %, unknown), **Solemn point** (A1 #45); **whether it takes part** in search, the minimap and pointers; reactions on or off (later, guess) **What it is**: Category · Also (up to 2) · Level · Condition · Today · Built; **Its facts**: People (each with a role) · Style · Function · Motifs (pickers from 8.2), the Interests' roll-up plus its own picks; **Linked places**: the author's own links and the code's top 3 proposals, each with its reason, its strength and Confirm · Edit the why · Hide, "n more, weaker", + Link a place, the passive marks (it replaces 3.3.8's This point's picks). | the tables (→ 2.1, 2.2, 2.4); its marker's look (→ 3.3.3) | `pois[]` (`WCD:540-608`) | Marker Style › Category, Hierarchy Level; Outline › status; Summary & Keywords (`…SpecificMarker.cs:347-624`) | W `W:23_tab_specific.js:16-27`; U **P10.7b:** **Keywords** built, EN / PT in place (part `pl:keywords`); the search reads them with Terms' synonym groups (8.2). **P10.7c:** **Category** built: a main select plus **Also** chips (at most two, one Undo step each; `placeCats`). |
| 3.3.2 Position and shape | [I] | position, facing, the Verified lock, lat / lon (derived), region shapes, knots | the shape types (→ code); a shape's look pick (→ 3.3.3) | `poi.position`, `poi.world.shapes`, `editor_rotation_*` | Position (`U:SpecificMarker/…PositionTabs.cs:59-123`), `MarkerSceneEdit.cs` | W `W:23_tab_specific.js:20, 63-96`; U |
| 3.3.3 Marker look | [I] | **picks only, plus declared properties:** layers over its level's, point look, region look per shape, label look, badge category, custom symbol (picked from 2.4's Symbols), On-tap layout (default: its level's), a region look's declared media (the file from 3.3.4) | values (→ 2.3, 2.4; E1, D17); category, level, condition (→ 3.3.1) | `poi.world.point_style`, `on_tap.tap_layout`, `badge_category`, `has_custom_symbol` (`WCD:591-608`) | Marker Style › Use Custom Symbol; Badge Style (`…SpecificMarker.cs:368-399`) | W `W:23_tab_specific.js:23-25, 69, 121`; U |
| 3.3.4 Media | [I] | the components made for this POI (`media/pois/<poi>/`), incl. effects with no file: **the list of the place's media blocks, each a link** that opens its block's foldout on 3.3.7, where its configuration is edited in place (v2.17.0: the Gallery's pictures and each picture's focus point, Then & now, 3D, 360, the Audio Guide's cover); the "Map and directions" component; Add; Move up | each file's record (→ 5.1, its one home: a reference row); where it plays (→ 3.3.5-3.3.7, Experiences); presentation (→ 5.2); look assets (→ their domain) | `D.media[]`, `D.library.components[]`, each with a `home` (proposed) | Media Library (new); `*Kind` (M:361-394) | M (M:275-319); W `W:23_tab_specific.js:46-54` **+ Make media** (`pl:make`, P9.3, call 115): the flow in one foldout (kind, source and generator, the quote line, Generate → a job card, Add the files → Draft takes). |
| 3.3.5 On the wall | [I] | this POI's Media here on the wall: the look it picks, intensity, placement (anchor shape, offset, corners), cue, links | configuration (→ 3.3.4); the Reduced form (→ the look, 5.2) | `D.wall.mediaHere[]` (proposed) | `EffectUse` | M; W Wall Life rows (`W:22_wall_life_rows.js:51-57, 82-83`) Each use gains **Points at the content** (Yes / No; P9.1): Expert plays only those in a tour; the Cue's help names Tour step / Guide line. Each use with a file template gains a passive **Plays:** line and **Make media for this use** (the flow inline; 2 clicks to a job card; P9.3). |
| 3.3.6 Buttons on tap | [I] | the quick buttons when the marker is tapped: Automatic or By hand (D10); show or hide per POI; each button cell's look pick (In a card) | the base button order and the On-tap layout (→ 1.3 On tap) | surface `buttons` (M:410-412) | new | M; W `W:23_tab_specific.js:128-133` |
| 3.3.7 Card | [I] | Sections hidden on this card; Card starter (apply); **one foldout per block, its content in place** (v2.15.0, call 75 d: the Header's content first, the Story's page rows, an embedded block's words under Ends with; no Pages, no Page of; v2.17.0: **a media block's media** in its foldout: the Gallery's pictures and focus points, Before and After's pictures, the 3D model, the 360 picture, the Audio Guide's cover and chapters); the blocks in order with their picks and **declared properties** (Unity: variant, display, emphasis, Component Overrides, Row options, row motion and tap; B: Section, Entrance, Tap, Frame, Reading time, Open Row words, Page chrome); each block's content in every language, **with its own versions per audience and visit length** (Family's, Quick's, Family + Quick's: own values set with the scope bar, D26 amended); each block's and row's **Topics** beside its Shown (the wall's topics it is about, 4.7; v2.16.0: 3.3.10's matrix folded in); each block's and row's **Shown** (its tags: a visit length From Quick · From Classic · Deep only · Never and its audiences, in its own slot; a chip on its row when restricted, the row dimmed with its reason when the bar leaves it out; v2.3.15, call 34; replaced B's `hidden` per audience and the Story block's Story length; until P3.5b6 the table **Shown to each audience**, B's `hidden`); its **Media here cells** and their links (Show it on the wall, default On); the Header's own title (default: the POI's name); a Knowledge Check's picks from its place's bank or the wall's (3.3.8, 3.1; A4 #59); the Sources block; the Learn more block (the place's links, 3.3.7 › Learn more, wherever the author places it; v2.38.0: + Add block offers every kind but the Header); the pages (Story, Gallery, Header); the card's warnings A block's **Facts** beside its Interests (the people and styles its words name, a draft accepted in place). | kinds' defaults and card-part looks (→ 4.3, 4.4); media looks (→ 5.2); templates (→ 4.5); a file's caption, credit, licence, poster (→ 3.3.4); questions (→ 3.3.8, 3.1 Questions); what each audience reads (its own cells of each word, with the scope bar: no review node); the audiences and visit lengths (→ 1.1) | `D.poi.card` (`B:core/content.js:3`), `D.poi.story`, `D.poi.hero`, each field with its `by` own values (§1.4; proposed); U `pois[].card`, `BlockInstanceData` (`CCD:402-451`) | Card Content, `CardStarter.cs`, `ComposedBlock.cs`, `ElementPreview.cs`, `ElementRowEditor.cs` | B `B:editor/marker-tab.js:17-109`; U **P10.7t:** the importance dropdown (`kImp`: 1-10 in the three groups' colours, Never after the table) on each block's collapsed row; a block's Tell me more importance in its foldout; Topics becomes Interests. |
| 3.3.8 Guide script | [I] | the place's tour: its **source** (Written / From the card), steps, one foldout each (v2.16.0; Does, Shown, Topics, Order, Says, mood, **the mascot's gesture** (an Expression gesture: At the start / At the end / At a word, the word tapped in the line, with its mark), **the line** (Normal / Secret: Azu whispers, a "psst" bubble; one Secret a place, with its mark), **Kind** (the one row that asks the visitor: Normal / Request / Quiz, Quiz only on a block with a quiz; a Request: Asks the visitor to (Tap / Drag / Turn / Swipe), On (the whole block or an interactive part of it), the rung lines Remind / Come closer / Knock / I'll show you says, with marks for the scope bar's audience and motion), Spots it names, After the gesture (a Request's or a Quiz's), Tell me more, its quiz question; each step's **Shown**, its tags (From Quick · From Classic · Deep only · Never, and its audiences; Never is the one way to leave a step out, call 21), which replaced B's per-step Time "Not on Quick" / "Deep only" and Keep / Skip; each step's words with their own versions per audience and visit length, set with the scope bar); **Questions** (the place's one bank: quiz, guess, each question's answers, hints and explanation); the place's game words (Don't say it!'s word and span; Find it's point, step and name); jokes; remarks about this place; Suggested questions; **the tour's end for this place** (its picks, its end block, its own questions) (A1 B3) (The tour's end's This point's picks moved to 3.3.1 › Linked places.) | the tour's rules (→ 7.2); the games' rules (→ 7.3, 6.2); lines no single place owns (→ 7.4); questions about several places (→ 3.1 Questions) | `D.tour.guideSteps` (`B:guide/tour.js:7`), `D.tour.tours.<poi>.src`, `tourQ`, `tourGuess`, `tourWord`, `tourFind`, `ptJokes`, `D.guide.tePicks.<poi>`, `teBlock.<poi>` | GuideTour (new) | B `B:guide/tour.js:165-180`, `B:guide/autotour.js:497-541`, `B:guide/tour-end.js:280-288`, `B:guidance/editor.js:842-1279`, `B:guide/dock.js:287` Each step shows its **Where** (P9.0): a passive line "On the wall · from its kind" (or the quieter stage when a part is missing, said in the line), with the step's pick in the same row. Each step gains **On the wall** (P9.1, study C2; the Gesture row's pattern): From its block / None / a use / Scene, at the start / at the end / at a word, with passive marks. The Gesture and On the wall rows' **At a word** store a word per version (language × audience, P9.2): tapped in the version the scope bar shows, each version listed, "not set" where none (it plays at the step's start). **P10.7t:** the importance dropdown on each story row's and written step's collapsed row (a step that reads its block shows "n · from its block"); the head shows the passive times (shortest · Quick · Normal · Deep), the place's level, its interests and its checks. |
| 3.3.10 Lenses | [I] | the lenses' state here (Lenses, Shown from: references to 4.7) and **what is tagged here**, its count and each tagged block, story row and step a link to its own foldout (v2.16.0: the topics are picked in each item's Topics row, 3.3.7, 3.3.8) | the topics (→ 4.7); an item's topics (→ its Topics row, 3.3.7, 3.3.8) | `D.wall.tags` (`B:audiences/lenses.js:6`) | new | B `B:audiences/lenses.js:47-52` |

### 4.4 · Detail Card [D]

The design every card and page follows (D2). No place's content lives here.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 4.0 Test (was "Preview & Test") | [LAB] | the demo card (Tile on every card, Demo components), Saved answers and Forget; Unity: Show demo card, Demo point and stop, Reset saved card state, Open Gallery (DEV) | Show each row's demo and the preview bar (→ Editor tools); a part's own demo (→ its foldout) | `LAB.test`, `LAB.rowDemo`; Unity's `demo_card` → Editor-only state | Card Container › Test (`U:DetailCard/…DetailCard.cs:90-160`) and each section's Test | B `s0` (`B:card/hints.js:51-54`, `B:card/controls.js:40`) **P10.2:** the preview bar sits under the phone and folds to "EDITOR ▸"; it gains **Crowd in front** (developer-only: the next stop blocked) and the moves' help ("?": drag pans, wheel or pinch zooms, Alt+drag turns, Shift+wheel tilts, arrows pan, Ctrl+arrows turn, + / − zoom); the Lab's phone column is the screen's height and resizable (Lab only, `phone/lab-column.js`). |
| 4.1 Card | [D] | **Sheet** (enable, opens at, half max, full, tap outside, the phone's Back); **Card layout** (Scroll / Accordion, Open one at a time, top band, swipe strips; A3 D17, D20); **Sound**: which named sound (1.4) the card plays on each card event (F11); **Next card peek** (at Peek, a chip names the next point in the wall's order and a tap opens its card at Half; rebuilt in P3.3a, v2.3.2; Unity's `peek_next_card`, a slice of the next item, is Card layout's Swipe strips); **Mini player** (its look, resume, keep audio); the card's default-look picks (the sheet and top band) vary by theme and audience (§1.4, D30) | what plays at once, earbuds, locked screen (→ 1.5); the sheet component (→ 1.2); default mode and Reduce Motion (→ 1.2); languages (→ 8.1); media folders (→ 3.1); the Mini player's place on the main screen (→ 1.3) | `D.card.cardCfg` (`B:card/sections.js:8`); `container` (`CCD:329-361`), `navigation.layout`, `accordion_one_open` (`CCD:206-208`) | Card Container; Navigation › Shape › Layout | B `s1` (`B:editor/card-tab.js:19-24`; `B:card/controls.js:28-39`); U |
| 4.2 Sections | [D] vocabulary | all sections (open or cards, glass light, rim light, block order, families and group by, Next up); **the section style** (start and divider: picks of 4.4's card effects; motion: a pick of 4.4's card motions; colour, intensity, tint depth; replay; vary; its start, divider and motion picks are default-look picks that vary by Style and Mode, §1.4, call 37 a); each section: name (every language), icon, chosen icon, colour, start, its **Shown** (the tags) and On the bar, its **families** (A3 D13, D16, D18) | the named edges and motions (→ 4.4); the navigation bar part (→ 4.6); a place's hidden sections (→ 3.3.7) | `D.card.secCfg`, `D.card.sections` (`B:card/sections.js:9-10`); `sections` (`CCD:90-116`), `navigation.bar.items`, `families`, `block_order`, `group_by` (`CCD:159-164, 222-297`) | Sections; Navigation › Bar Groups, Block Order, Families | B `s2` (`B:editor/card-tab.js:28-46`); U |
| 4.3 Blocks | [D] | each block kind: offered, default variant, its options and **declared properties** (an option the kind declares may vary by Style and Mode, a design option, or by the audience, a content option, call 37 a: Knowledge Check's Try again, on for Family, is Family's own value, A4 #60; §1.4), default words (Aa), its preview on the card, its full page, its demo; the kind's own defaults (hero motion pick, words on picture, rows; Place in AR's default distance and height (a model's real size: its component, 3.3.4; a showing's scale: its Media here)); the Story block's **Story length** (how much of a place's story the card shows where the place wrote no own version for that visit length: one line, the main story, the main story and its extras; Quick ⊂ Classic ⊂ Deep): it varies by visit length (D31; was 1.1's column, W's `card` "Card text"; the options are W's, B has no such field); **element looks** for non-media elements (title, eyebrow, heading, lede, paragraph, callout, pull quote, list, map, timeline, swatch row, divider, spacer), with Aa and demo content; a picture element's own **Frame** and **Width** set that picture's shape and bleed and win over the app's Media frame (→ 1.2; v2.3.3); **block layouts** (linked, D4); the guide's entries on a card: Start the guide on the Header, the Guide block (A1 B4) The Related block's **Points from**: Linked (the place's Linked places, 3.3.1) · Nearest. The **Learn more** block (v2.38.0): Look Rows · Chips; its links are the place's (3.3.7 › Learn more). | media kinds' looks and media defaults (fit, scale mode, keep model, captions on) (→ 5.2); a place's blocks (→ 3.3.7); the controls (→ 4.6); what the guide does when started (→ 7.2) | `D.card.blockDefs` (`B:card/blocks.js:20`), `D.blocks.styles`, `.patterns` (`B:core/state.js:70, 96`); `kinds`, `field_defaults` (`CCD:369-387`) | Block Library (`…DetailCard.cs:200-298`) | B `s3e`, `s3p`, `s3b` (`B:editor/components.js:92-113`; `B:editor/card-tab.js:102-108`); U Each kind gains **In the world** (P9.0, call 106 d): its default stage and the allowed ones, declared once in `blocks/registry.js`, with its ▸ demo on the wall. **Inline › In the world:** Out of the wall (the flip tile, the default) / In the balloon (P9.1). |
| 4.4 Motion and card effects | [D] | the named **card motions** (entrance, transition, with the scroll, emphasis, imported, by itself), interactions, **card effects** (edges, line dividers, light: fade, tone, living glass, rim light; moving: reveal, drift; A1 B10), the card's arrival transition and the dim behind it; their **look assets** (imported animation files, edge strips, divider pictures); **the default card-effect picks** (the card's edge and its light), which vary by theme and audience (Playful → "Doodle" is Playful's own value, D30; §1.4); **Ornaments** (guess, from B's audience field `ornaments`: Stickers, Base or Off: the eyebrow tile, the drop cap, the dividers), a declared option that varies by theme and audience (v2.2.1) | timing and easing tokens (→ 1.2); a section's own start and divider picks, i.e. the divider between sections (→ 4.2); a divider row inside a block (→ its element look, 4.3); a control's own motion option (→ 4.6); haptics (→ 1.4) | `D.blocks.motions`, `.inter`, `.effects` (`B:core/state.js:34-61`) | new (looks) | B `s4m`, `s4i`, `s4f` (`B:editor/components.js:46-89`) |
| 4.5 Templates | [D] copied | Card starters; Block templates; Page templates for experience pages; each shows "Picked in" | block layouts (→ 4.3); Wall Kits (→ 5.4); applying (→ the instance) | `block_templates` (`CCD:57, 128`); starters in code | `BlockTemplates.cs` (drawn inside the Block Library foldout, `…DetailCard.cs:251-252`), `CardStarters.cs` | U; B (`B:editor/marker-tab.js:51, 78`) |
| 4.6 Card Controls | [D] | each card-only part as one foldout (options, declared properties, Aa, demo): Navigation bar, Section pager, Open Row, **Expand Row** (shows 4.1's Open one at a time), Back, Breadcrumb, Top bar, Page chrome (the page chips' **Section dot**, Hide on page chips by default, G13, v2.3.5), Locate button (its Style is a closed option), Sticky action, Glossary popup, Term page, Contents sheet (built), Placed model chip (A3 D11), **Deep dive row** (a row on every card: sources, dates and more stories; its Shown varies by visit length: base Off, Deep's own value On, D31; was 1.1's Deep-dive block, W's `deep_blocks`, `W:30_tap.js:254`; not a block a place adds), **jump motion** (A3 D21b), **Page foot (Previous / Next)** (one part, v2.3.2), section opener, block frame; **Loading and states**, incl. the soon state and its page text (call 14; the card's own pick and its mascot and AR scan states; the skeleton, tiles and spinner are 1.2's component, a reference row, v2.3.4); Hints (V6); the Picture viewer's and Video player's **words and Shown** (the viewer itself; its counter and captions on at start are 5.2's) | the viewer's and player's look values, captions on at start, the counter (→ 5.2); Settings (→ 1.3); a term's content (→ 8.2); the generic components (→ 1.2) | `D.card.ctl` (`B:card/sections.js:17`), `D.card.states`; `navigation`, `CardComponentSettings` (`CCD:140-191`), `strings` (`:37`) | Navigation Bar, Locate Button, Card Components; Card Texts dissolves into each Aa (DC31) | B `s5` (`B:card/controls.js:62-95`; `B:editor/texts.js:71-83`); U |
| 4.7 See it as | [D] vocabulary | lenses on or off, the minimum topics, on the story page too, shown from; **the wall's topics**, one foldout each (its words, Remove, how many it tags; v2.16.0) (a route picks its topics from them) | a place's topics (→ 3.3.10) | `D.card.lensCfg`, `D.wall.lenses` (`B:audiences/lenses.js:2-5`) | new | B `s8` (`B:audiences/lenses.js:37-46`) **P10.7t:** its list is read from 8.2 (kind Interest, a passive line); the chips offer only the interests the card's blocks carry. |

### 4.5 · Library

The wall's media domain: one view across every home, plus what no place owns (D14) and the wall-wide media tasks (D22). Per wall for now.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 5.1 All media | [I] | **every file's record, its one home** (`D.media[]`, `core/media.js`): source, licence, credit, AI record, evidence and certainty (How we know), LODs, still, disclosure label (a fixed rule), review state, pack tier, a picture's focus point (set on 3.3.4); every record of every home (Wall, Zones, POIs, Routes, Games, Guide, App, Framework stock), with a "Look assets" filter for licence audits; group by home or by what it does (per presentation); chips (type, review state, Unused, Outside its home, AI-made, licence); search; bulk review and licence; the review queue; the "Ready for visitors · media" line; "Used in N places" (a Go to each use) | a component's configuration (→ its home's Media, 3.3.4); where a record plays (→ its uses) | `D.media[]` | Media Library window (new) | M (M:851-873); A4 #51, #53 New kind **Sound effect** (P9.2): source, AI prompt, credit (the quake's five, ElevenLabs Sound Effects). **The Review queue** (`mk:queue`, P9.3): takes on the wall beside the code twin, check chips, Approve; record rows Made by, AI record (derived from `make`), Input rights, On the wall, Code twin; the label derived on approval (call 115 e). |
| 5.2 Media looks | [D] | each media kind's named looks, In a card and On the wall: the **presentation** (§2.2: shown controls, defaults, gallery layouts, the viewer's and player's options, captions on, the counter (the viewer's: Progress dots with "2 of 4", v2.3.3)); wall effects' looks (Warm dusk, the Wall Life looks, the wall reveal, time-of-day looks, portals, art styles); a model's look on the wall (base, shadow, occluder, the rise; its scale is the showing's placement); the sound of the place's look; each with Calm, Reduced and a still; based on vN; **each media kind's default look pick** (In a card, On the wall), which varies by theme and audience (§1.4, D30; a look's own values never do, D-S5) | content, configuration, records (→ their home); marker, card-part and On-tap looks (→ 2.4, 4.3-4.4, 1.3); media drawn inside a marker (→ 2.4) | `D.effects.looks` and `D.effects.picks` (`core/effects.js`: the looks with no older home, by kind, Wall Life's here); media kinds (proposed); B's media element looks move here (DC5) | `EffectDefinition`, `EffectLibrary` | M (M:881-888); W model styles (`W:21_tab_global.js:23`); B `B:editor/components.js:99-100`, `B:card/blocks.js:44-50` New Wall Life looks (P9.3): Living panel, The sky breathes, The river flows, Depth layers, A sound on a region, A carriage crosses. |
| 5.3 Framework stock | read only | the framework's stock media | the wall's own stock (→ 3.1 Media) | `CardMediaLibrary` | `CardDefaultMedia.cs` (framework table) | B `s6m`; U (`…CardDefaultMedia.cs:47-81`) |
| 5.4 Wall Kits | copies | framework kits (read only) and the wall's own kits: sets of looks and uses copied onto a wall | applying a kit (→ 3.1 Start from a kit); card templates (→ 4.5) | (after P6) | `WallKit` | EFFECTS §5.7 |
| 5.5 Packs (D22) | [R] | the packs (Essential, Showcase…): what each holds (by each asset's pack tier), what is offered before the visit, the pack meter (each pack's size, its records summed; against 1.5's tier budget after the merge) | an asset's pack tier (→ its record, 5.1); the tier budgets, the Wi-Fi rule and Showcase streaming (→ 1.5); the device stand-ins (→ the preview bar) | (proposed) | new | PLAN:83; A4 #54 |
| 5.6 Labels, credits and partners (D22) | [R] + [D] vocabulary (partners) | the label rules (when the Reconstruction label and the AI disclosure show, by evidence and certainty); the **partners** (name, logo, reuse terms: a vocabulary the records pick, E7; a partner several walls share: open, D29); the credits page's contents (computed from the records and the partners) | the label component and its words (→ 1.2, its Aa); a file's credit, licence and evidence (→ its record at its home); the credits screen (→ 1.3 Settings and You › Help and about); the Sources block (→ 3.3.7) | (proposed) | new | A4 #50, #78 |
| 5.7 Authoring (D22, later) | [R] | generation jobs and their queue; providers; "paid jobs ask first", monthly caps, the spend meter (providers, caps and spend are account-wide: stored once, shown in every wall's 5.7, E6); the style guide and prompt templates; the assistant's jobs and guardrails | the outputs (→ Drafts at their home's Media); the assistant's panel (→ 0 · Editor tools); keys (never in the Editor; Ask's Lab keys are 7.5's LAB rows) | (proposed) | new | A4 #66-#69 **Authoring v0 built** (P9.3): `mk:providers` (key found yes / no, never the key; prices with their date), `mk:kinds`, `mk:caps` ($10 a month per provider, the spend meter), `mk:style` (the wall's palette, negatives, motion rules), `mk:templates`, `mk:jobs`. Still TODO: the assistant's jobs and guardrails. |
| help | -- | the Kinds and cues reference | nothing editable | code | the kind registries | M (M:889-899) |

### 4.6 · Experiences [I]

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 6.0 Shared rules (D21) | [R] | the defaults every route, and every game of a type, starts with (a quiz rally's scoring, a hunt's found-by distance, a Collection's reward); a route or game sets its own value as a declared override **Suggestions** (call 145, `_4.7` §6.4): On / Off, Learn from this visit, the ranker's and the gates' code declarations (passive), the moments (passive) and their words (Aa). **Azu's offers**: How often (Rarely · Sometimes · Off) for every unprompted offer (the ambient offer, a look suggestion, the in-tour asks), the asks listed with their moments (passive), the pace's declarations, the asks' words (Aa). | one route's or game's own settings (→ 6.1, 6.2); the tour's mini-games' rules (→ 7.3); fixed rules (→ code) | (proposed) | new | A5 F22 **Built (P10.2):** Routes › **At each stop**, by visit length (Go on by itself / Ask / Choices; Quick goes on, Classic and Deep offer Choices) and **When a stop is blocked** (Another first, the default / On the picture / Wait); data `D.wall.routeRules`; Unity `RouteRules`, `CrowdRule` (proposed). **Built (P10.3):** Routes › **The line** (Along the foot, the default / On the path zone, drawn along the foot until Places › 3.2 Zones exists / Off; `D.wall.routeRules.line`; Unity `RouteLineView` PROPOSED: a LineRenderer along the foot or a Splines path zone) and **The ambient offer** (passive, a fixed rule: 12 s holding a place with no route, once a place a visit; `AmbientPivotRule` PROPOSED). **P10.4 (call 129 a):** The ambient offer becomes the author's switch, **On / Off**, with **Look for** (6-30 s, 12 by default); a route rule with its own pace, outside Guidance's tip spacing; data `D.wall.routeRules.ambient`. **P10.5:** **Games** › the hunt: found by (hold 1.2 s or a tap), the hints' pace (the ladder ×2), the reward (a detail stamp); passive code declarations. **P10.6:** Games gains **Put it back: pieces and snap** and **Put it back: comfort** (passive) and **With a family** (Roles / Off; `D.wall.gameRules.family`). Unity `SnapRule`, `FamilyRoles` PROPOSED. **P10.7:** Games gains the rally's answer rule (hold 1.2 s once the phone has moved, a tap, or a choice; a near miss counts), its scoring (Expert one try and a score; Fun two tries and stars) and its route rhythm (never the first stop, at most 2 / 3 / 5 a route, or one finale), and the sort's tries (3) and cards (Fun 4, Expert 6; eras group uncertain dates); code declarations. **P10.7d:** Routes › **The visitor's time** (passive, a fixed rule: the visitor sets the time and may take places out, nothing is cut for them, during a tour only the places still to come change, past their time Azu says it once a place with Change the time; `RoutePlanner.Refill`, `RoutePlanner.OverNotice` PROPOSED); the panel's words in place (owner Experiences › The visitor's time). **P10.7e:** Games · "Search during a game: hides the answers and offers a hint" is a code rule (`IFindHider` PROPOSED on WallHunt, WallQuest), not yet a passive row here (proposed: one passive line under Games). |
| 6.1 Routes | [I] | name, type, topics (picked from 4.7), minutes, icon (it varies by theme: Playful's icon is its own value, §1.4), stops (a target place, a line in every language, a page of blocks); **Media** (`media/routes/<route>/`); routes that cross walls (stored in `app.json`) | the wall media a stop fires (→ Places, cue Route stop); topics (→ 4.7) | `D.wall.routes[]` (proposed; M:443-456) | new | M; W `W:26_tab_experiences.js:5-8` **Built as a list node (P10.0, call 118):** the items are the routes, the automatic "A tour of the wall" first (from the places with a card, left to right). Owns **Who leads** (Azu / You, in order / You, open; all three play since P10.3: `RouteLeadRule`, `OpenCircuitRule` PROPOSED), **Made from** (from the places), each stop's minutes per visit length (passive; Deep plays Classic's plan until P10.2), the route's words (start, arrival, links by direction, end, "Next along the wall", Explore's line), **Try**. Data `D.wall.routes[]`. Unity PROPOSED: WallRoute, RouteStop, RouteRunner, WallRouteBuilder, VisitPlanner. Still TODO: written routes, topics and icon (P10.9), the route line and the wall strip (P10.1). **P10.1 (call 121):** **Order** (passive, derived from Type and Who leads; the work plan's taxonomy names read-only), **each stop's Role** in place (— / Opens / Finale / Opens and ends; `D.wall.routes[].roles`), **From here** (passive: the scope bar's visitor at the preview's position), **The route's rules** (passive tokens), **Try from here**; `D.wall.routes[].type` (List). Still TODO: Type: Story and its start on the picture (P10.3). Planned for 6.0 Shared rules: the route rules and "The line: Along the foot / On the path zone / Off". **P10.2:** Plays at and From here show the fitted plan (`routeFit`: honest minutes, stops shortened, "For next time"); a story route never drops. **P10.3:** **Type** (List / Story; `D.wall.routes[].type`): a story keeps its order, never drops, and starts at its first stop (Walk there / Start here on the picture; `RouteStoryStart` PROPOSED); Order names "the nearest place not yet seen" for You, open; a stop wakes after 1.2 s in the middle of the view. The time left never fits below the route's Quick plan (call 126 b). **P10.4:** **The welcome** (passive, one line): what the wall's welcome would offer now to the scope bar's visitor: its doors in their order (Continue the tour (stop n of m) and Start again when this route is kept, else Take the tour · its minutes), the tour's real minutes; its home App › 1.3 › The wall's welcome. **P10.7t:** Plays at shows the three references' real times; passive rows for the notches and the checks; each stop's seconds and blocks per level. The fill block by block replaces the budgets (call 143 h). **P10.7d:** the read-only item **Your own route (the visitor's)** after the authored routes, not counted as a route (`edItems`' read-only item): Made from (My list), Its rules (the same planner, ties in the wall's order, nothing dropped, a move keeps the visitor's order, Let Azu order it, one place is Take me there), Who leads (Azu, or I'll explore them myself), Make it mine (on a route's sheet in Explore; not a Story); its words in place (owner Experiences › Your own route). No setting: the visitor's route has no author. **P10.7e:** the read-only item gains **Make it a route** (a button: the preview phone's My list becomes a new written route in the planner's order, one Undo step; `WallRouteBuilder.CopyStops` PROPOSED); its rows say "the guide", never the default name. |
| 6.2 Games | [I] | hunts (targets, found by, reward), quiz rallies (which places, scoring; V7), **Collections** (D21: a set of places the visitor collects, Playful's tile album; its reward and sticker; its collectible pieces, such as 3D tiles, are the game's Media), each with its page and icon; **its Media** (`media/games/<game>/`, D20) **Medals**: an accordion in place (name, icon, Counts, Facet, Value, How many, the locked hint, + Add, the passive checks). The quiz rally's **Along a route** is the most the visitor may turn on, with **Ask in the tour** (On / Off) beside it. | questions (→ 3.3.8 one place, 3.1 Questions several); hunt zones (→ 3.2); the tour's mini-games (→ 7.3); the defaults of every game of a type (→ 6.0); the Album screen (→ 1.3) | `D.wall.games[]` (P10.5; M:457-462) | new | M; W `W:26_tab_experiences.js:12-15` **Built (P10.5) as a list node** (`D.wall.games[]`; words owner `exp:hunt`): the automatic hunt first (Automatic · from the finds · 8 finds): Order (open by default), Quick plays (6), each find in place (Shows as crop / riddle, the crop, its riddle, When found, Where → 3.2), the reward (passive), Shown, Try. Unity `WallHunt` + `FindRule`. **P10.6:** a list of several kinds: Find it on the wall; **Put the tiles back** (Kind, Its section, its pieces in place as the scope bar's audience plays them, Shown, Try; Unity `WallPuzzle`, `PuzzlePlan`); **Azu's lost tiles** (Kind, Its opening, Lost things (the template), its clues in order: each The find, The clue, The story, For the grown-up; Its ending, The reward (passive), Shown, Try; Unity `WallQuest`, `QuestClue`, `QuestPlan`). The hunt's finds gain For the grown-up. Later: Expert's quest "The merchant's lost letter"; written hunts and places as finds. **P10.7:** **Quiz rally** (its questions read in place, Its places Asked / Left out, How many per visit length, Scoring from 6.0, Along a route Off / A question at each stop / One finale, Shown, Try; Unity `QuizRally` over `GuideQuestion`) and **Timeline sort** (Automatic · from the timelines, each card in place: its words the Timeline event's; On a route; Tries from 6.0; Shown; Try). **P10.13 (call 205 (2)):** **Guess the year** (Kind, Made from → 3.1 › Questions' kind Year, Scoring (passive), Shown, Try; Unity `QuizQuestion.Kind.Year`, `YearScoreRule`, `GuessYearView`) and **Which came first?** (Kind, Made from (passive: the Built years), Shown Fun only / Never, Try; Unity `SortPlan.PairMode`), moved from 3.1 › Time › Games through time, which keeps a passive line. Open: where "games per route" is owned (here, or Guide › 7.3 as `_4.5` §5.3 says). |
| 6.3 Moments | [I] | named orders of existing Media here, by reference (D11); how one starts (the visitor; a date: later) and Shared (later) | a single toggle (→ 3.1 On the wall, cue Button); a continuous control such as a time slider (→ the kind's control, code, with its look in 5.2; A2 F31) | `D.wall.moments[]` (proposed) | Timeline (guess) | W `W:26_tab_experiences.js:9-11` |
| 6.4 Stories | [I] | the stories across places (one Story record on beats: When + Where + What; kind, how sure, hook, teller, the end, Look up); the first row lists every card's story (read only, "Edit in its card ›"); the acts and the show's parts are read by reference, never copied (D11) | a one-place story (→ 3.3.7 its Story block); the story words (→ 7.2 Stories); an act's own media (→ 6.3, 3.1 Time); the shelf (→ 1.3, later) | `D.wall.stories[]`; a card's Story block | StoryDefinition, StoryBeat (PROPOSED) | `_4.9` §5.1, §5.6 (B3) |

### 4.7 · Guide [D]

B's six sections (`B:editor/guide-tab.js:15-21`). Each guidance item carries its own words (`gd:i:*`, `B:core/words.js:413-414`). Any value keyed by a place is not the Guide's: it lives in Places › the POI › Guide script, and the Guide shows it read only with "Edit in the Paço ›" (A1 B3).

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 7.0 Media (D20) | [I] | the Guide's media home (`media/guide/`): music tracks and voice recordings, each with its record (credit, licence); Add | the mascot's models and pictures (→ 7.1, look assets); the music and voice settings (→ 7.1 Voice and guide); media a guide line fires on the wall (→ its target's Media) | `media/guide/`; `D.media[]` with `home` guide (proposed) | new | call 19; A5 F21 |
| 7.1 The mascot | [D] | who; **look** (the character per audience: its 3D model, its still picture, preview; the 2D sources were removed in call 93; its models and pictures are look assets; model tools LAB); **voice and guide** (call 4: voice sets, coverage, speaking now, speeds, speed, a line with no recording, spoken answers, voice of the answers, ElevenLabs model; **music**: bed, volume, under the voice, the track it plays (a pick from 7.0; its credit is the file's record); **captions** on; Voice in this browser LAB); **speech on screen** (captions' look, highlight, trail, glide, words during a tour and the teleprompter, height, a tip's bubble); manner (**where the mascot waits while the words scroll**: Beside the words, the default, or By the ✦, call 27, v2.3.6; the mascot's character and liveliness vary by audience: Family's are Family's own values here, were 1.1's picks, B `character`, `mascotLife`); the mascot's default look pick varies by theme and audience (§1.4, D30); its voice set may vary by audience where the framework declares it (a children's voice; guess); **Visitor may change it** under The voice, Speed, Music bed, Captions and Character (`D.app.settings.guide`: whether Settings › The guide offers each; 1.3 Settings shows them read only, v2.16.0); **seasonal looks** and when they apply; **the mascot's moments**, on any screen (its portrait in the action bar's disc, the Mascot peek on the screen's edge; A2 F34-F35); **gestures** (the gesture library, `mascot/gestures.js`: look at, lean, lean on the edge, sit on a block's edge and hop over a block (Placement; the last three chosen by the placers, `mascot/placement.js`: their knobs, the case each ▶ shows, the marks "no free edge" / "edge has words"), point, wave, think, celebrate, shrug and whisper (Expression; celebrate after the visitor's own right answer or find, shrug when Ask has no answer, whisper for a Secret line; `mascot/expression.js`; **while an Expression gesture plays: grows to** 1.25, under Calm 1.1, never under Reduce Motion, nor for the tour's point, nor where the grown figure would cover words, with its marks and the shrug as its ▶; with the guide's panel at Full the gesture plays on the panel's avatar), remind, come closer and knock on the glass (Attention, played by the ladder; the knock is not the long press's fall), weight shift and look around (Idle: Idle variety On / Off per audience, Fun only), one foldout each, edited in place: what it does, its last decision, its knobs (the clamps, the ease, the duration; a clip's share at the motion level Calm), Under Calm, Under Reduce Motion, its budget (most a place, cooldown, while the visitor reads), its Unity key, Asked by; the liveliness' gain (size, how often) once above them; each ▶ plays it on the guide's mascot through the director (a demo: no budget, no reading rule); a mark on each collapsed line for what does not play now and why); **asking the visitor** (the insistence ladder, one per audience, set with the scope bar: Stops at, one foldout per rung (Remind, Come closer, Knock, I'll show you) with its time, What happens ▶, Its line here ▶, Try, its own words) Captions › **Ask when the sound is off** (On / Off: the in-tour ask, `_4.7` §6.7). | the visitor's own choices (P, never here); its slot in the action bar (→ 1.3); the music and voice files (→ 7.0); the Guide panel and the spotlight, demo hand, beat card (→ 7.2); the app-wide ducking rule (→ 1.4) | `D.guide`, `D.guide.voice`, `D.guide.gestures`, `D.guide.gestureGain`, `D.guide.gestureGrow`, `D.guide.ladder`, `D.guide.idleOn` (`B:core/state.js:12-21`) | `GuideConfig`, `GuideVoiceSettings`, `AzuGesture`, `GestureLibrary`, `AzuDirector`, `AzuLadder`, `RequestRunner` | B `B:guide/mascot-profile.js:37-46`, `B:mascot/azu3d.js:85-91`, `B:editor/guide-voice.js:10-28`, `B:guide/tour.js:151-158`, `B:guide/highlight.js:60-63`, `B:mascot/size.js:18`, `B:mascot/gestures.js`, `B:mascot/director.js`, `B:mascot/placement.js`, `B:mascot/expression.js`, `B:mascot/attention.js`, `B:mascot/idle.js`, `B:editor/guide-gestures.js`, `B:editor/guide-ladder.js` **Words during a tour** gains **In the balloon** (P9.0; the default, provisional, Q6 a; at text L and in the card the teleprompter). |
| 7.2 The tour | [D] | fixed rules; tour from the card (with AI, words a step, teaser words, the mascot's intro lines per block kind); Tell me more (whether it offers its deep parts varies by visit length: Deep's own value On, D31; was B's `deepDive`, `B:guide/tell-more.js:20`); the tour's end (its rules and templates' words); **the Guide panel** (look, words, voice moving, speed button, starts at, controls at Mini, the talk button, sounds, suggested questions shown, the tour controls' words); the **spotlight**, the **demo hand** and the **beat card**; **Ways in:** the Guide button (icon, side, label folds), **the ✦ menu and its entries** (Things to try, How to use the card, What next?), "the mascot stands on the wall only during a tour" (call 11), Start the guide glows (the entry itself: 4.3), Continue the tour; focus; the tour's movement; **a quiz's wait** (Quiz hint, Insists, Waits, its words) | a place's script, its tour source and its end picks (→ 3.3.8); captions and music (→ 7.1); the Header's Start button and the Guide block (→ 4.3) | `D.guide.*`, `D.tour.tours` | GuideConfig | B `gt1` (`B:guide/tour.js:149-162`, `B:guide/autotour.js:495-508`, `B:guide/tour-end.js:278-291`, `B:guide/dock.js:272-285`, `B:world/guide-button.js:136-139`) **In the world** (`gt:world`, P9.0): Where the tour plays (On the wall, the default with the camera / In the card) and the balloon's size per stage. |
| 7.3 Games on the tour | [D] | on, one beat per, at most a tour (a cell by Visit length: Quick 2, Classic 3, Deep 5), its **Shown** (the tags), **the games' own Liveliness** ("As the mascot" or Calm: which games play, `B:guidance/editor.js:1074`; not the mascot's liveliness) (these vary by audience, set with the scope bar); each game's rules and its Shown (the tags) (the quiz, guess the year, Don't say it!'s tap window and false taps, Find it's give up and hint after, the breather); asking during a game | per-place words and questions (→ 3.3.8); standalone games (→ 6.2); the mascot's own liveliness (→ 7.1, v2.2.1) | `D.guidance` group `ontour` | new | B `B:guidance/editor.js:1066-1251`, `B:guide/game-ask.js:320-332` |
| 7.4 The mascot speaks up | [D] | overall (Guidance; **Talkativeness**: the pace, a tip at most every N s, and the ratio, each kind's weight at the start and at the end of the visit, both by Audience × Visit length, set with the scope bar (call 45); Remember across visits; Show less; the cue room, freshness, the learning); the app's groups and each item with its words (content words: they vary by audience, set with the scope bar; a returning visit's line, a variant on the tip) and its Shown (the tags, in Only if); its **mascot's gesture** (in Show, with its mark); Show less on an App tip (Overall); no preset, no Talkativeness multiplier, no kind's cap or gap (call 45); "Azu the mascot" (whether the mascot joins the coach mark and the tips) varies by audience too (W's Visitors row); What's in view (its one switch); Fun (joke picks, seasonal lines; seasonal looks: 7.1); sequences (How to use the card); **the coach mark** (A2 F27); lines no single place owns; **the suggested next place** (the mascot's suggestion; the ✦ menu's "What next?" opens it, 7.2); First pages: a reference row, "Edit in App › Onboarding ›" (D28) | a line about one place (→ 3.3.8); the "In Settings" entry (→ 1.3); the first-run flow and its words (→ 1.3 Onboarding) | `D.guidance` (`B:guidance/catalog.js:21`) | `GuidanceCatalog` asset | B `B:guidance/editor.js:140-1040` |
| 7.5 Ask the mascot | [D] | what the visitor sees (answers from, link cards, trace); Ask about the view (shows What's in view's state, "Edit ›" to 7.4); **What it reads** (was "Library"); its tools, targets and actions; the engine; Services and keys, the test console, **Names on the points** (LAB rows, kept in `LAB`, Q2b) | the guidance switch What's in view (→ 7.4); the whole-tab test tools (→ 7.6) | `D.agent` (`B:agent/agent.js:2`) | GuideConfig (Ask) | B `B:agent/agent.js:143-165`, `B:world/camera-ask.js:70-72` **P10.7e:** the agent's tool `make_route` is **`list_add`** (Add to my list, its policy Suggest in place; the planner orders the places at Go, never the agent); Ask about the view's Make me a route chip offers the places nearest the view for My list, and a time asked ("a 20-minute route", "only 30 more minutes") sets the visitor's time to its nearest notch. |
| 7.6 Test (was "Preview & Test") | [LAB] | the voice test, Show next now, Why not now?, Log, the visitor (new visit, leave for 31 min, reset), Details, Simulate a visit; the visitor-settings stand-ins only the Guide reads (Tips, Tips stay, Games on the tour) | Start the app and the clock (→ the preview bar); the Screen reader stand-in (→ the scope bar's preview group); Names on the points (→ 7.5, a LAB row) | `LAB`, `ui` | none | B `B:guide/voice-test.js:29-36`, `B:guidance/editor.js:264-280`, `B:agent/scenes.js:69` |
| read only (V5) | [V] | Lines that play media | editing them (→ Places, on the target) | computed | -- | M (M:817-822) |

### 4.8 · Languages & Terms

The wall's languages and shared words. No word's home is here except a term's own words.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 8.1 Languages | [D] | the languages, locales, fallback, another region (Opens in: a reference row to 1.1 The visitor's defaults, its row, v2.3.9); **Ready for visitors** (read only: words, voice coverage, grammar pack, alt text and captions N of M) | the voices (→ 7.1); the visitor's language (→ `P`); media readiness (→ 5.1) | `D.wall.langs` (`B:services/language.js:22`) | `LanguageService`; `card_settings.languages` (`CCD:21`) moves here (DC32) | B `w1` (`B:editor/words-tab.js:38-75`) |
| 8.2 Terms | [D] | one list: glossary terms and **synonym groups**; each term's words, definition and page in every language; Used by; Try a word Each term's **Kind**: Glossary · Synonyms · Person · Style · Era (a span of years, an optional Short name) · Function (a short phrase) · Motif · Interest; a passive "Used by n places". | one POI's keywords (→ 3.3.1); keyword fields (→ 2.6); the glossary popup's and Term page's look (→ 4.6) | `D.wall.terms` (`B:card/terms.js:3`); `glossary` (`CCD:40`) + `synonym_groups` (`WCD:142`) | `CardGlossary.cs`; Synonym Groups (`…SearchFilter.cs:180-185`) | B `w2` (`B:editor/words-tab.js:44-53`); U **P10.7t:** rows have a kind; the interests (kind Interest: the seven) are listed here with "+ Add an interest". |
| 8.3 Texts check | [V] | nothing of its own. Every visitor word (interface; content; **words inside components**: hotspot labels, animation names, link and button labels; quiz questions, jokes, audience words, the hero's title, Open Row words, topic names) with "Lives in" and Go to; filters (Missing a language, Interface, Content, Media, New, Retired, App texts); edits the same value (D16); ↺ to the app's wording, then the framework's; export / import | a word's home; Editor words; LAB tools' words (A1 #5) | computed over `D.words.tx` and every content field | `CardStrings.asset`, `card_settings.strings` (`CCD:37`), every `LocalizedEntry` | B `w3` (`B:editor/words-tab.js:55-60`); U Card Texts as a view |

---

## 5 · The inventory map (every existing foldout, mapped)

Targets use version 2's node numbers (§4). The last column gives the audit items each row settles. Rows that were "pending Dn" in version 2 now name their final home and the decision (Dn), accepted 2026-11-17. Items the audits found OK keep version 1's mapping and are listed by group only.

### 5.1 · B (the merged Lab, audit A1: 181 items, 54 not OK)

**Done (merge P3.5a, `EDITOR_MIGRATION_MAP.md` §5.1):** the Lab's Editor is this tree. One registry, `B:editor/tree.js` (`ED_TABS`, `ED_NODES`,
`ED_PLAN`), and one engine, `B:editor/plan.js` (`edDraw`), draw the eight tabs in §0's order; every row sits on one node (`data-node="<id>"`,
the ids are this index's numbers), the planned nodes show the round that fills them, and `tests/test10x` holds the registry to §4 (ids,
names, order). The rows below are where each B item sits now; the scope bar's rows (§4.0, P3.5b) and the items marked P4 / P5.3 are not built.

**The Lab's node foldouts** (a node kept from today's foldout keeps its id; the others are `n:<id>`): 1.1 `ap:prof`; 2.2 `g:6`, 2.3 `g:0`,
2.6 `g:10`; 3.3.8 `m3`, 3.3.10 `m5`; 4.0 `s0`, 4.1 `s1`, 4.2 `s2`, 4.3 `s3`, 4.4 `s4`, 4.6 `s5`, 4.7 `s8`; 7.1 `s7mascot`, 7.2 `gt1`,
7.3 `gd:g:ontour`, 7.4 `gt4`, 7.5 `gt3`, 7.6 `gt0`; 8.1 `w1`, 8.2 `w2`, 8.3 `w3`. The Lab's tab ids: `app`, `global`, `places`, `card`,
`library`, `exp`, `guide`, `words`.

**Outside the tabs**

| B today | v2 home | A1 items |
|---|---|---|
| Undo / Redo; the steps bar; the accordion bar; Open to level, Find, category chips | Editor tools (§4.0) | #1, #6, #7, #8 |
| The profile bar (`B:editor/kit.js:96-123`) | Editor tools › **the scope bar** (v2.2): "Look" → Theme, "Time" → Visit length; each edit tab gains All; Auto leaves the bar (→ 1.1 Try as a visitor); Text and Motion become preview only; the edit scope for every tab, not only 1.1 and 1.2 | #2 |
| The preview bar and the rows modules add to it (Start the app, Later launch, Device, Camera, Wall); its Shown switch (`B:editor/texts.js:49`); Show each row's demo, On marker, Focus on what I edit → "Follow my edits" (`B:editor/demo.js:62`; `B:editor/card-tab.js:15-16`) | Editor tools | #3, #4, #69, #70 |
| The preview bar's own words (`s0bar`, `B:core/words.js:30-35`) | Editor words: not in the Texts check (B gives them their own owner kind) | #5 |
| Aa and Demo toggles; the json boxes; the file:// notice; the setup note (uses "Specific Marker" and "Patterns": old words) | as v1 | #9-#12 OK |

**Global Scene** (`B:editor/global-tab.js:2-11`)

| B today | v2 home | A1 items |
|---|---|---|
| Labels, Text & Fonts; Orientation; LOD, Zoom, Displacement; Hierarchy Levels; Badge; Outline; Effects (locked) | 2.3; 2.5; 2.5; 2.2; 2.4; 2.4; 2.4 (marker effects) | #13, #15-#20 OK |
| Marker (locked): shape and icon | 2.4; **its category table → 2.1** (citation fix) | #14 |
| Select, Filter & Search, incl. minimap and voice; › Search box; › Filters button | 2.6 (behaviour and the finding parts); 1.3 places them | #21, #23, #24 |
| › Synonym Groups (a link) | 8.2 | #22 OK |
| Onboarding hints › Wall hint (a link) | 7.4 | #25 OK |

**Places** (B's Specific Marker, `B:editor/marker-tab.js` and 12 modules)

| B today | v2 home | A1 items |
|---|---|---|
| Marker select; Position & Visual; Sections on this card; the card, its blocks, warnings, starter; Pages; Story rows, links, duplicate, checked | the Places tree; 3.3.2 / 3.3.3; 3.3.7 (starters' definitions 4.5, layouts 4.3) | #26, #27, #29-#41 OK |
| › each placed block's Section, Entrance, Tap, Frame, Reading time | 3.3.7, now named in its owns list | #32 (OK, words added) |
| Labels (locked, `:33`) | the label's words = the POI's name → 3.3.1; its label look pick → 3.3.3 | #28 |
| Header › Title · EN / PT (`:89`) | 3.3.7, the Header's own title, a declared property; default: the POI's name (3.3.1) | #42 |
| Header › Focus across, Focus down (`:92`) | 3.3.4, the picture's focal point in its record | #44 |
| Guide script › Solemn point (`B:mascot/azu2d.js:117`) | 3.3.1 Identity | #45 |
| a step's mood, Spots it names, After the gesture; Suggested questions | 3.3.8, now named | #52, #54, #55, #61 (OK, words added) |
| Guide script › steps, Says, Time, Tell me more, quiz, guess, hint, Don't say it! word, Find it, jokes | 3.3.8 | #46-#51, #53, #56-#60 OK |
| Audiences (the words per audience, once `D.words.ov`; the Hidden / Shown table, `D.app.audiences[a].hidden`) | the words: each word's own Language · Audience cells, edited with the bar (v2.3.14); the Hidden / Shown table: 3.3.7 Card › Shown to each audience until P3.5b6's tags | #62, #63 (OK) |
| Lenses › the topic list | 4.7 (B draws it in Places today: B moves it) | #64 OK |
| Lenses › the tag matrix | 3.3.10 (its words: "topics") | #65 OK |

**Detail Card** (`B:editor/card-tab.js`, `components.js`, `texts.js`, `demo.js`, the `card/` and `audiences/` modules)

| B today | v2 home | A1 items |
|---|---|---|
| 0 · Preview & Test; Demo card; Saved answers | 4.0 Test | #66-#68 OK |
| 1 · Card › Sheet, Look | 4.1 (Look → "Card layout and top band") | #71, #72 OK |
| 1 · Card › Sound: When another sound starts, When earbuds disconnect (`B:card/controls.js:36-37`) | 1.5 Policy | #73 |
| 1 · Card › Mini player (`B:card/controls.js:38-39`) | the part, its look, resume and keep audio: 4.1 (Q7); With the screen locked: 1.5; its place on the main screen: 1.3 | #74 |
| 1 · Card › Media: Media folder, Own stock media (`B:editor/texts.js:51-53`) | 3.1 the wall › Media (B moves it) | #75 OK |
| 2 · Sections | 4.2 | #76-#81 OK |
| 3 › Elements: text, data and structure kinds | 4.3 element looks | #82 OK |
| 3 › Elements: the media and interactive kinds' looks (Picture … Scroll Story, `B:editor/components.js:99-100`) | 5.2; the card motions they pick (Transition, With the scroll, By itself) stay 4.4 | #83 |
| 3 › Elements › each kind's Aa | 4.3 | #84 OK |
| 3 › Elements › each kind's Demo content (`B:editor/texts.js:27-28`) | stays on its element's foldout (4.3; a LAB demo, Q2b) | #85 |
| 3 › Patterns | 4.3 Block layouts | #86 OK |
| 3 › Blocks: each kind's own options, preview, full page, Aa, demo | 4.3 | #87 OK |
| 3 › Blocks › the media kinds' Look and media options; Video's Captions (`B:card/blocks.js:44-50`) | 5.2 (presentation; Q14 "a block kind's defaults"); a source choice such as Gallery's "Pictures from" or Audio Guide's "Chapters" is the component's configuration at its home; the block keeps one Media here cell (D13) | #88 |
| 3 › Blocks › Place In AR (`B:card/blocks.js:56-59`) | distance and height: 4.3 (the kind's default placement, Q12); a model's real size → its component (3.3.4); its scale on the wall → its Media here's placement | #89 |
| 4 · Motion › Imported animation's File (`B:editor/components.js:46`); Effects › Import an edge, Own strip picture (`:89`; `B:card/elements.js:115`; `B:card/controls.js:22`) | 4.4 look assets | #91, #95 |
| 4 · Motion, Interaction; Effects › Edges, Line dividers | 4.4 | #90, #92, #93 OK |
| 4 · Effects › Light (Fade, Tone, Living glass, Rim light), Moving (Reveal, Drift) (`B:editor/components.js:82-87`) | 4.4 card effects | #94 |
| 4 › Feedback | 1.4 (B moves it) | #96 OK |
| 5 · Card Controls: Top bar, Navigation bar, Contents sheet (built), Section pager, Open Row, Back, Breadcrumb, Page foot (Previous / Next), Hints, Loading & states, Sticky action, Placed model chip, Glossary popup, Term page | 4.6 | #97, #99-#102, #104, #105, #107-#109, #112-#114 OK |
| 5 › Settings panel (a note) | 1.3 Settings and You (B moves it) | #98 OK |
| 5 › Expand Row › Open one at a time (`B:card/controls.js:84`) | 4.6 Expand Row, showing 4.1's one value | #103 |
| 5 › Locate Button › Style (`B:card/controls.js:89-90`) | 4.6 (a closed option, not a named look) | #106 |
| 5 › Picture viewer › Counter; Video player › Captions (`B:card/controls.js:93-94`) | 5.2; 4.6 keeps their words and Shown | #110, #111 |
| 6 · See it as | 4.7 | #115 OK |

**App** (`B:editor/app-tab.js`, `B:audiences/audiences.js`, `B:mascot/size.js`)

| B today | v2 home | A1 items |
|---|---|---|
| Profiles, Audience table, Time table | 1.1 ("Time" → "Visit length"): the definition columns. An audience's character and mascot liveliness (`character`, `mascotLife`) become own values of 7.1's fields (v2.2, §1.4), its Guidance level (`guidancePreset`) 7.4's Talkativeness cells (call 45); its roundness and density become own values of 1.2's closed choices, and its Ornaments (`B:editor/app-tab.js:62`) an own value of 4.4's Ornaments (guess) (v2.2.1); its look and time stay definition columns; V8 lists the own values. The Time table keeps only `minutes` (About): `shortTour` ("A short tour") becomes each tour step's Shown, Quick Off (3.3.8), and `deepDive` becomes each Deep-only step's Shown (3.3.8) and Deep's own value of 7.2's Tell me more (D31, v2.2.2); V11 lists them | #116-#118 OK |
| Who's exploring (`B:audiences/audiences.js:62-63`) | its choices and their words: 1.1; the page, Where to ask, Try: 1.3 Onboarding (D28) | #119 |
| Audience in Settings (Aa) | 1.3 Settings and You | #120 |
| Look and mode (→ "Theme and mode"); Depth and motion (write `D.wall.theme`, `B:editor/app-tab.js:82-86`) | the app default: 1.2; this wall's other value: a declared override on 3.1 Theme (D23) | #121, #122 |
| Under Reduce Motion | 1.2 | #123 OK |
| Settings (offered rows) | 1.3; add the offered rows for Tips and Games on the tour | #124 OK |
| Free colours (LAB; already saves into the bar's look and mode, `B:editor/app-tab.js:39-52`) | 1.2, a LAB row on its foldout: light and dark side by side on Mode All (peers), scoped by the bar's Theme | #125 |

**Languages & Terms** (`B:editor/words-tab.js`)

| B today | v2 home | A1 items |
|---|---|---|
| Languages; Terms; Try a word; Texts check | 8.1; 8.2; 8.2; 8.3 (B's list must add the hero's title, quiz questions, jokes, audience words, Open Row words, topic names) | #126-#131 OK |

**Guide** (`B:editor/guide-tab.js`, `B:guidance/editor.js`, and the `guide/`, `mascot/`, `agent/`, `world/` modules)

| B today | v2 home | A1 items |
|---|---|---|
| Who; Voice and guide; Speech on screen; Manner; Moments | 7.1 | #133, #136, #139-#141 OK |
| Look: characters and styles | 7.1 (Q8: the mascot's look) | #134 |
| Look › Model tools (LAB): Import…, Generate from a picture | 7.1, LAB rows; the files they make are look assets of 7.1 | #135 |
| Voice in this browser (LAB) | 7.1, a LAB row | #137 |
| Music (B draws it in 7.1; v1 said 7.2) | 7.1 Voice and guide (call 4); the track files: 7.0 Media (D20) | #138 |
| The tour: fixed rules, tour from the card, what each block says, Tell me more, the end, Continue, focus, movement, invite | 7.2 | #142, #143, #145-#147, #154-#157 OK |
| Tour from the card › Tour of {point} (`D.tour.tours.<poi>.src`, `B:guide/autotour.js:497`) | 3.3.8 (the tour's source); 7.2 shows it read only | #144 |
| The tour's end › This point's picks, The block, own questions (`B:guide/tour-end.js:280-288`) | 3.3.8 | #148 |
| Guide panel (`B:guide/dock.js:272-285`) | 7.2 Guide panel | #149 |
| Captions › Shown (`B:guide/tour.js:158`) | 7.1 Voice and guide (call 4); its look in 7.1 Speech on screen | #150 |
| Ways in › Guide button (`B:world/guide-button.js:136-139`) | 7.2 Ways in; its slot in the action bar: 1.3 | #151 |
| Ways in › Start the guide: Shown; glows (`B:guide/tour.js:149`; `B:guide/hero-start.js:30`) | Shown: 4.3 (a Header option); the glow: 7.2 | #152 |
| Ways in › Guide block › Shown (`B:guide/tour.js:150`) | 4.3 (a block kind; add it to the Block Library) | #153 |
| Games on the tour; each game's rules; asking during a game | 7.3 | #158, #159, #161, #163, #164 OK |
| Don't say it! › the word and span; Find it › the point, step, name (`B:guidance/editor.js:1233-1249`) | 3.3.8 (one editor; 7.3 shows them read only) | #160, #162 |
| The mascot speaks up: overall, app groups, each item, content, fun, How to use the card | 7.4 | #165, #167-#171 OK |
| Overall › Things to try (in the ✦ menu) (`B:guidance/editor.js:1014`) | 7.2 Ways in › the ✦ menu | #166 |
| How to use the card › In Settings, In the ✦ menu (`B:guidance/editor.js:888-889`) | the Settings entry: 1.3; the ✦ entry: 7.2 | #172 |
| First pages (`B:guidance/editor.js:895-935`) | 1.3 Onboarding (D28); 7.4 keeps a reference row | #173 |
| Ask the mascot: what the visitor sees, Ask about the view, Knowledge ("Library" → "What it reads"), the engine | 7.5 | #174, #175, #177, #178 OK |
| Ask about the view › Names on the points (`B:agent/scenes.js:69`) | 7.5, a LAB row (moved out of `D.wall.camCfg` into `LAB`; Q2b) | #176 |
| The engine › Services and keys, Test console (LAB) | 7.5, LAB rows | #179 |
| Preview & Test | 7.6 Test; Start the app and Today is → the preview bar | #180 OK |
| The visitor's settings (stand-ins): Tips, Tips stay, Games on the tour, Screen reader on (`B:guidance/editor.js:278-280, 1166`) | Tips, Tips stay, Games on the tour: 7.6; Screen reader: the scope bar's preview group (read by several tabs, Q2a) | #181 |

**Index entries with no B item** (A1 §A.6; v1 citations fixed): 4.1 Next card peek is gone from B (`B:card/controls.js:27`) but Unity has it (kept, marked); "6 · Shared Content" is gone from the tab (`B:editor/texts.js:43`); Detail Card's "7 · Guide" is gone (`B:editor/guide-tab.js:109`); 4.0's reference marker and Focus are not drawn; the Top bar's Settings button is dropped (`B:card/controls.js:62`).

### 5.2 · W (the frozen World Editor Lab, audit A2: 314 items, 88 not OK)

Tabs: **App · Global Scene · Specific Marker · [Detail Card] · Experiences · [Guide] · Decisions** (`_archive/_4.1.2_Prototype/lab_src/shell_body.html:48-54`; the tab dispatch is `W:28_editor_shell.js:13`). Version 1 listed "Global, Specific, Experiences, App, Decisions" and cited `:12`: fixed (A2 #10).

**Outside the tabs and the kit**

| W today | v2 home | A2 items |
|---|---|---|
| Editor header (wall and config file); Load & Populate Rig; Save All to JSON (shell:43-45) | Editor tools (Unity-only chrome for Load) | #1, #2, #3 |
| Profile bar › Look, Mode, Audience, Time (they also pick which variant the rows save into), Text (`W:34_profiles.js:122-127`) | Editor tools › the scope bar: Theme (was Look), Mode, Audience, Visit length (was Time), each with All; Text preview only | #5-#9 |
| Undo / Redo; Scene views; Device; Play; keys help; HUD; scene tools; camera sliders; the row scope tag; a foldout plays its demo | Editor tools; 3.3.2 for the scene tools; §1.4 marking | #4, #11-#17, #19, #21 OK |
| Help "?" texts (`W:20_editor_kit.js:2-35`) | Editor words (one language; not Aa) | #18 |
| List controls: ↑ "Move up", ⧉ Duplicate, "used by N" (`W:24_tab_app.js:364-373`) | "Move earlier / later"; ⧉ on a look is "Duplicate as a new look" (the same action as "Save as a new look…", §1.5); "used by N" is V3 | #20 |

**App tab**

| W today | v2 home | A2 items |
|---|---|---|
| 0 · Profiles (`W:24_tab_app.js:468`) | 1.1 (the tree's Q4 no longer catches it) | #23 |
| Visitors › Shown as, Look (the theme the audience opens with, for the visitor's Auto); Time › Shown as, About | 1.1, definition columns (not scoped by the bar) | #24-#28, #31-#37 OK |
| Time › POIs at rest, Card text, Deep-dive block, Pointers at most, Longest tour (`W:34_profiles.js:335-339`) | v2.2.2 (D31): each is an own value of Quick, Classic or Deep on its feature's field: each level's Shown at rest (2.2); the Story block's Story length (4.3); the Deep dive row's Shown (4.6); 1.3 Pointing's How many (one cap: W's "the smaller of the two" retires, DC42); 1.3 Explore's Longest tour. V11 lists them | (in #31-#37) |
| Visitors › Children's text, Azu the mascot, Games first (`W:34_profiles.js:326-328`) | v2.2: each is a field elsewhere with the audience's own value. Children's text is dropped: an audience reads its own version wherever one is written (§1.4). Azu the mascot (joins the coach mark and tips) → 7.4; Games first (games before tours) → 1.3 Explore menu's order. V8 lists them | (in #24-#28) |
| Visitors › Coach line, per audience (`W:34_profiles.js:329`) | 7.4, the coach mark item's line, which varies by audience (set with the scope bar) | #29 |
| Visitors › Preview (Sticker earned, Tile album); Interests › Preview chips; Coming soon › Preview; Settings and You › Preview | each row's own demo (▸), LAB, on the foldout it is opened from (Q2b): Visitors and Interests 1.1; Coming soon, Settings and You 1.3 | #30, #39, #148, #158 |
| Interests › Emphasis (`W:34_profiles.js:342`) | 1.1 Interests | #38 |
| The interest list with its own labels (`W:34_profiles.js:139`) | 2.1, an "interest label" column on each category (A2 F15 chosen over A4 #96's guess "the topics": W keys interests to categories) | #40 |
| Design system: look and mode, colour, colour roles, type, spacing, depth and motion, buttons, panels, chips, navigation (current tab, bar, fill, labels, page titles), sheets (grabber); fixed tokens; Playful's tokens and kit | 1.2 | #41-#44, #46-#65, #67-#69, #71, #72, #74, #76-#78 OK |
| Look and mode (→ "Theme and mode") › **Markers** (a theme dresses every marker, `W:32_design.js:306`) | 2.4's default picks: Playful → Storybook is Playful's own value (the "one column per theme" is their All view, D24 amended) | #45 |
| Components › Lists and messages (`W:32_design.js:335`) | 1.2 (messages, badges, loading, progress; call 17) | #66 |
| Navigation › Destinations (`W:32_design.js:341`) | 1.3 Main AR › action bar (the destinations); 1.2 keeps the bar's look | #70 |
| Sheets › Opens at (`W:32_design.js:346`); On-tap style › Screen card (`W:24_tab_app.js:393`) | 1.2 the sheet's stops; 4.1 the card's "opens at"; the On-tap look picks 4.1's declared property | #73, #144 |
| Kit page background (`W:32_design.js:117-120`) | 1.2, a LAB row | #75 |
| Azu's images | 7.1 | #79 OK |
| Playful-only icon per experience (`W:35_kids_kit.js:23-24`) | each experience's icon field (6.x), which varies by theme (Playful's icon is its own value, §1.4); 1.2 owns the icon set | #80 |
| 2 · Start › Loading lines | 1.3 Start | #81 OK |
| Start words, per audience (`W:32_design.js:266-269`); Main AR words, per audience (`W:31_main.js:64, 99`) | each part's Aa; the word varies by audience (declared by the part), and the children's version is its own value, set with the scope bar on Family (D26 amended): the screen's own words (the hint, "Near …") on 1.3; the search placeholder on the Search box, 2.6 | #82, #119 |
| 3 · Onboarding › Show onboarding; screen words; the audience example card | 1.3 Onboarding | #83, #90 OK |
| Onboarding › Ask the look (→ "Ask the theme"), Quick icons, Ask who, Ask how long, Ask interests, Language icon (`W:24_tab_app.js:472-477`) | 1.3 Onboarding (the screen that asks, Q4; D28) | #84-#89 |
| Playful onboarding decoration: Azu says "Olá!", parallax (`W:36_kids_flows.js:14-45`) | the page's content: 1.3 Onboarding (D28); the mascot's look 7.1 | #91 |
| 4 · Main AR › Search, Filter button, Category filter (`W:31_main.js:128-131`) | 1.3 places them and sets their declared properties (shape, voice, gear); the parts, their options and words: 2.6 (A1 B6 and A3 chosen over A2 F11, which put the parts in 1.2: they are used only for finding, and Unity keeps them in Select, Filter & Search) | #92, #95, #97 |
| Search › Shape, Voice, Settings gear; Where am I; Action bar rows; Help › wall hint; Pointing | 1.3 | #93, #94, #96, #98-#103, #105, #106, #108, #110-#118 OK |
| Action bar › Azu (mascot button / plain / off) (`W:31_main.js:160`) | 1.3 the slot; 7.1 the portrait; 7.2 the ✦ button's options | #104 |
| Help › Coach mark (`W:31_main.js:138`) | 7.4 (as B's Wall hint) | #107 |
| Wall labels › Label colours (`W:31_main.js:140-141`) | 1.2 `labels` role; the label looks 2.3; "Names on the wall" offered 1.3 | #109 |
| 5 · On tap: base elements, labels, Shows, actions, button groups, On-tap layouts, when the phone moves | 1.3 On tap (rows at `W:24_tab_app.js:375-449, 480-489`; v1 cited the heading `:482-484`) | #120-#131, #133-#143, #145, #146, #149, #150 OK |
| 5 · On tap › tag looks (`W:24_tab_app.js:429-438`) | 2.3, the one tag family; an On-tap layout picks one (D25) | (in #127-#143) |
| Tag components › Tag colours (`W:24_tab_app.js:438, 550`) | 1.2 `tags` role | #132 |
| Coming soon › Badge, Line, Page text, per audience (`W:24_tab_app.js:510-511`) | badge and line on the wall: 1.3 On tap; page text: 4.6 Loading and states (call 14; A4 #32 chosen over A2 F9's "all to 4.6": the badge and line show in the world view); per audience: the words vary by audience, set with the scope bar (D26 amended) | #147 |
| 6 · Explore menu; 7 · Settings and You; the phone's Settings rows; the You screen; Sticker earned | 1.3; 1.4 for the sticker's haptic and chime | #151-#157, #159, #161, #162 OK |
| Tile album: its sets and its Explore entry (`W:36_kids_flows.js:5-11, 65-93`) | the sets: Collection games, 6.2; the screen and its Explore entry: 1.3 Album (D21); the Collect block is 4.3 (call 16) | #160 |

**Global Scene tab** (`W:21_tab_global.js`, `W:33_markers.js`, `W:22_wall_life_rows.js`)

| W today | v2 home | A2 items |
|---|---|---|
| 1 · Wall › Config, Wall mesh; Geo-reference | 3.1 | #164, #165, #167 OK |
| Wall › Alignment error, measured (`W:21_tab_global.js:7`) | 3.1 Tracking; 2.7 holds the Lab's simulated error | #166 |
| Categories; Text & Fonts (W row added to 2.3's From, `W:21_tab_global.js:14`) | 2.1; 2.3 | #168-#171 OK |
| Point styles: default, table, name … badge, effect, intro (`W:33_markers.js:220-263`; v1 cited `W:21_tab_global.js:17-23`) | 2.4 | #172-#182, #188-#193 OK |
| Point style › Label, Label style, Label size, Label face, Label position (`W:33_markers.js:251-253`) | 2.3 label looks; the point look names one (a level's Label style and a POI's pick override it) | #183-#187 |
| Region styles: table, precision, line, vertices, fill, motion | 2.4 | #194-#210, #214-#222 OK |
| Fill (media) › Fit, Opacity, Video plays (`W:21_tab_global.js:109-111`) | 2.4: the region look declares its nested media options | #211-#213 |
| Tag styles, planned (`W:21_tab_global.js:22`) | 2.3 tag looks, one family (D25); a level's tag layer picks one (2.2) | #223 |
| Model styles, planned (`W:21_tab_global.js:23`) | 5.2 (a model's look on the wall); the level's model layer picks it (2.2) | #224 |
| 3 · Levels: name, layers, point, region and On-tap picks; Reveal delay | 2.2 ("reveal delay" now named) | #225-#230 OK |
| 4 · Life › Wall Life rows table; Add a row (`W:22_wall_life_rows.js:10-32, 64-70`) | split (A2 F24): the kind is code; the piece (prefab, painted art, content settings) is a wall-effect component at the place's Media (3.1, 3.2, 3.3.4); its look 5.2; its use On the wall | #231, #232 |
| Row › Kind, Lives, Made with; Name; Anchor; Trigger → **Cue**; Every, Delay | code; On the wall | #233-#237 OK |
| Row › Reduce motion (per row); Wall Life › Settings › Reduce motion (`W:22_wall_life_rows.js:58, 72`) | removed: the look's Reduced form and still (5.2, call 18); the visitor's choice is `P`; a calmer wall lowers its motion level (3.1 Theme, D23), with no separate Wall Life switch | #238, #243 |
| Row › K5 Particles: Sprite, Count, Speed | Sprite: configuration (3.1 Media; not a look asset, Q9); Count, Speed: 5.2 | #239 |
| Row › K6 Screen guest (Mascot peek) | when the guest is the mascot: 7.1 the mascot's moments; another guest: its place's On the wall, placement "screen edge" (DC23, Q12) | #240 |
| Row › Prefab path, Edit prefab (`W:22_wall_life_rows.js:60-61`) | the component at the place's Media | #241 |
| Row › ▶ Trigger now (→ "Play now") | the row's demo (▸), LAB | #242 |
| Wall Life › Settings › Show regions (Lab) | Editor tools › Scene view overlay | #244 |
| Ambient sound, planned (`W:21_tab_global.js:32`) | the clip: Media; its use (volume = intensity, cue): On the wall; the visitor's row: 1.3 ("Sound of the place"); 1.4 never owns it | #245 |
| 5 · Behaviour: Orientation, LOD, Zoom, Displacement, Select, Filter & Search (locked) | 2.5; 2.6 | #246-#250 OK |
| Wayfinding helpers, planned (`W:21_tab_global.js:36`) | edge arrows: 1.3 Pointing; numbers and seen marks: 2.4; favourites: `P` + 1.3 You; "suggested next" is the mascot's suggestion: 7.4 (a route's own next stop is 6.1's order) | #251 |
| 6 · Test › Reduce motion (a Lab stand-in) | Editor tools › the preview bar (phone Reduce Motion) | #252 |
| Test › notes | 2.7 | #253 OK |
| config.json, live (mixes styles, Wall Life, profiles, On tap, levels) (`W:29_json.js:15`) | split: each tab's json box shows only what that tab stores (0 · Editor tools › Editor navigation) | #254 |

**Specific Marker tab → Places**

| W today | v2 home | A2 items |
|---|---|---|
| POI header; Identity; Position; Presentation's split; At rest › region and point picks, Content (Ready / Coming soon → Readiness); Shapes, knots, Capture and Apply | 3.3.1-3.3.3 | #255-#265, #267, #269-#271, #273-#275 OK |
| At rest › Layers over the level (`W:23_tab_specific.js:23`) | 3.3.3, now named | #262 (OK, words added) |
| At rest › Status (`W:23_tab_specific.js:27`) | 3.3.1 **Condition** | #266 |
| Shapes › per-shape Style pick (`W:23_tab_specific.js:69`) | 3.3.3 | #268 |
| Shape › Media pick, "Load an image or video…" (`W:23_tab_specific.js:87-90`) | the file: 3.3.4; the region look's declared media, set in 3.3.3 (media drawn inside a marker is not a Media here, Q12) | #272 |
| On tap › Overrides: Distance, Tag component, Action component, Focus (`W:23_tab_specific.js:123-127`) | removed: the POI picks a named On-tap look (3.3.3), or "Save as a new look…" in 1.3 (DC21, D17) | #276-#279 |
| On tap › Buttons per POI | 3.3.6 | #280 OK |
| Alive › Export wall canvas, Import wall art (`W:22_wall_life_rows.js:81`) | the component's row at 3.3.4 Media (an import for one thing sits on its row, Q2b) | #281 |
| Alive › Wall Life rows table, Add a row (K1-K5) | split as #231 | #282, #283 |
| Row › Anchor shape; Trigger, Every, Delay | 3.3.5 | #284, #285 OK |
| Row › Reduce motion | removed, as #238 | #286 |
| K1 Repaint › Look | the use picks a 5.2 look | #287 OK |
| K1 Reveal, Reveal time, Edge feather, Strength; K2 Subject, Cloth colour, Wave, Speed, Cover patch; K3 Open angle, Duration, Interior box, Close on unfocus; K4 Sprite, Size, Speed; K5 Sprite, Count, Speed (`W:22_wall_life_rows.js:39-43`) | by the "why" test (§2.2): **configuration (3.3.4):** K2 Subject, Cloth colour, Cover patch; K3 Interior box; K4 and K5 Sprite (a media item's own file, not a look asset). **Look (5.2):** K1 Reveal, Reveal time, Edge feather; K2 Wave, Speed; K3 Open angle, Duration, Close on unfocus (the kind's own behaviour); K4 Size (the sprite's drawn size), Speed; K5 Count, Speed. **The use's intensity (3.3.5):** K1 Strength | #288-#292 |
| Row › Prefab path, Edit prefab | the component at 3.3.4 | #293 |
| Row › ▶ Trigger now (→ "Play now") | the row's demo (▸), LAB | #294 |
| Content for actions: 3D model file, Animations (was Moments), 360, **Map and directions** (was "Today on the map"), Then & now, Quiz | 3.3.4; Quiz → 3.3.8 | #295, #296, #298-#302 OK |
| 3D model › Visitor may rotate, zoom, move (`W:23_tab_specific.js:47`) | 5.2 (which controls the kind shows); a restriction because of the content → configuration (3.3.4) | #297 |
| Card (locked); config.json; the POI's media; the wall's media list | 3.3.7; Places' json; 3.3.4; each file's home | #303-#305, #307 OK |
| A POI's story in layers per visit length, plus a children's version (`W:01_data.js:167-176`) | the Story block's own values for Quick, Classic or Deep and for Family (3.3.7, set with the scope bar); how much of the story a visit length shows where no own version is written is the Story block's Story length (4.3, D31); 3.3.9 reviews them (D26 amended) | #306 |

**Experiences and Decisions**

| W today | v2 home | A2 items |
|---|---|---|
| Tours & routes (its "theme" → its topics, picked from 4.7); Moments; Games; Capture & share | 6.1; 6.3; 6.2; 1.3 | #308-#310, #312 OK |
| Wall layers, planned, with a time slider (`W:26_tab_experiences.js:16`) | a Media here with the cue Button (3.1 On the wall); its file 3.1 Media; the time slider is the kind's control (code, its look 5.2); a named order would be a Moment (A2 F31) | #311 |
| Decisions | dropped (call 14) | #313, #314 OK |

### 5.3 · U (Unity's POI Editor, audit A3: 155 items, 76 not OK incl. 32 developer rows)

Three tabs: Global Scene, Specific Marker, Detail Card (`U:POIEditorToolWindow.cs:18-23`, buttons `:363-391`).

**The window and the other tools**

| Unity today | v2 home | A3 items |
|---|---|---|
| Config path; Save All to JSON, Copy to StreamingAssets | Editor tools › Editing | W2a, W4 |
| Streaming path, marker prefab, wall mesh; Load and Clear Rig; the Play / Build gate; the dev-feature check; Reset Hidden Messages | Editor tools › Unity-only chrome (DEV); the wall mesh itself is 3.1's data, the rig only points at it | W2b, W3, W6, W7, W9 |
| Config validation alerts on load and save (`U:ConfigData/…ConfigValidation.cs:15-224`) | each warning on its row; the alert lists them with Go to (§1.6 rule 5) | W8 |
| Regenerate USS; Regenerate Default Media; Rebuild Font Atlases; the `.vtt` importer (its captions belong to the component, 3.3.4); Dev Log menus; generators | Editor tools › Unity-only chrome (DEV) | T3, T7, T10, T11, T12, T13 |
| ThemeAsset inspector; knobs; CardStrings; CardMediaLibrary | 1.2; 1.2 (the wall's pick: D23); E4; 5.3 | T1, T2, T4, T6 OK |
| An app's own CardStringTable (`Assets/Apps/LivingRoom/…CardStrings.asset`) | E4 "framework and app defaults": edited at each Aa with the scope "On every wall"; ↺ goes to the app's wording, then the framework's | T5 |
| SpriteKeyLibrary (framework `IconLibrary.asset`, `ShapeLibrary.asset`) | marker symbols and shapes: 2.4 Symbols (read only); UI icons: 1.2 | T8 |
| FontKeyLibrary (used by the labels and the theme's type) | 1.2 Fonts (one library); 2.3 picks | T9 |
| Moving markers in the Scene view; the Verified lock | 3.3.2 (written from the Scene view) | W5, W10 OK |

**Global Scene** (each section ends with a Test sub-foldout, `U:Shared/…DomainTest.cs:28-44`)

| Unity today | v2 home | A3 items |
|---|---|---|
| Each section's **Test** sub-foldout (Labels, Marker, Orientation, Badge, Outline, Effects, Hierarchy, LOD, Zoom, Displacement, Search) | stays at the end of its section, DEV (Q2b); its saved preview values move to Editor-only state (§5.8) | G4, G10, G14, G17, G20, G22, G29, G34, G37, G40, G51 |
| Labels › Marker Label gap, size | 2.3 | G1 OK |
| Labels › Font picker, Add font; the wall's font list, Stop Using Wall Fonts (`…LabelsAndFonts.cs:44-88`) | the fonts: 1.2 Fonts (one library); the pick: 2.3. The wall's own list merges into 1.2's library, so "Stop Using Wall Fonts" has no target | G2, G3 |
| Marker: background shape, icon colour, size | 2.4 | G5 OK |
| Marker › **Category Symbols** table (`…MarkerDesign.cs:57-94`) | **2.1** (a vocabulary, not a look; v1's §5.3 never named 2.1: fixed) | G6 |
| Keywords columns of the Category, Badge, Outline and Level tables | each table's own column (2.1, 2.4, 2.2); 2.6 owns the keyword fields | G7, G27 |
| Category names per language | 2.1 | G8 OK |
| The wall's icon library (`MarkerAssets/`, ring PNGs) (`…SymbolTable.cs:10-34`) | 2.4 Symbols | G9 |
| Orientation; Badge; Badge categories; Outline; Outline types; Effects | 2.5; 2.4 | G11-G13, G15, G16, G18, G19, G21 OK |
| Hierarchy Levels: name, priority, add | 2.2 | G23, G28 OK |
| Hierarchy Levels › their values: size, show label, effects, spin ring, reveal (`…GlobalScene.cs:129-305`) | 2.2, the level's own declared values (E7) | G24 |
| Hierarchy Levels › "Aa" Marker Label Style popup | 2.2 label style over 2.3; rename the button "Label style" | G25 |
| Hierarchy Levels › Facing Override | 2.2 (over 2.5) | G26 |
| LOD; Displacement | 2.5 | G30-G33, G38, G39 OK |
| Zoom: range, double tap, transition (`…LodZoom.cs:360-379`) | 2.5, the zoom behaviour (the markers follow it) | G35 |
| Zoom › Show On-Screen Buttons (`…LodZoom.cs:380`) | 1.3 Main AR › Zoom buttons | G36 |
| Select, Filter & Search: enable, selection, search behaviour, keyword fields | 2.6 | G41-G43, G49 OK |
| Search › No-Results messages; Filters; Results & Views; Voice (`…SearchFilter.cs:95-166`) | 2.6 (the parts and their Aa); 1.3 only places them | G44, G45, G46, G48 |
| **Minimap** (`…SearchFilter.cs:132-155`) | 2.6; 1.3 places it | G47 |
| Keywords & Synonyms › Synonym Groups | 8.2 (Q5 now names synonym groups) | G50 |

**Specific Marker → Places**

| Unity today | v2 home | A3 items |
|---|---|---|
| Add a POI, name, copy, delete; Position (Verified, facing, coordinates); Badge category; Summary; keyword lists; Found by (a view); Card Content, starter, blocks, warnings, add, from a template; the open block's fields; the composed block's template, rows, Page chrome, Preview, Open Row override, Reading time | 3.3.1-3.3.3; 3.3.7 (apply) and 4.5 | S1, S4-S7, S10, S12, S14-S31, S35-S40 OK |
| Focus in Scene | Editor tools › Scene view (DEV); the Lab's twin is "Follow my edits" | S2 |
| The POI list order ↑ ↓ (`…SpecificMarker.cs:195-209`) | the Places POIs list (Move earlier / Move later) | S3 |
| Marker Style › Category; Hierarchy Level (`…SpecificMarker.cs:347-360`) | 3.3.1 (v1's §5.3 said 3.3.3: fixed) | S8, S9 |
| Marker Style › Use Custom Symbol and its sprite (`:368-390`) | the switch and pick: 3.3.3; the sprite: 2.4 Symbols ("Used by 1") | S11 |
| Outline › Has status, level, %, unknown (`:404-494`) | 3.3.1 Condition | S13 |
| Element row › media items: File, Caption, Credit, poster (`…ElementRowEditor.cs:148-207`) | the file and its record, the component's captions: 3.3.4; the row holds a Media here cell (3.3.7 never owns them) | S32 |
| Element row › Look part; Motion part (`…ElementRowEditor.cs:37-64`) | 3.3.7, declared properties ("Row options"; the motion is picked from 4.4) | S33, S34 |

**Detail Card**

| Unity today | v2 home | A3 items |
|---|---|---|
| Card Container, row by row (`…DetailCard.cs:62-87`; v1 sent it all to 4.1: fixed): Enable, Open At, Half Height Max, Full Height, Top Band, Blocks, Tap Outside, Keep Audio Playing, Peek Next Card → 4.1; Languages → 8.1; Media Folder → 3.1 | as listed | D1, D2, D4-D6, D10 OK |
| Card Container › Default Mode (`:69`; `CCD:50` and `ThemeAsset.cs:20`) | the app default: 1.2; a wall's other value: an override on 3.1 Theme (D23, DC35) | D3 |
| Card Container › Audio Overlap; Android Earbud Check (`:79-80`) | 1.5 | D7, D8 |
| Card Container › Reduce Motion (`:81`) | 1.2 (the app's default, call 13); the visitor's switch: 1.3 Settings | D9 |
| Card Container › Placed Model Control (`:83-87`) | 4.6 | D11 |
| Each section's **Test** sub-foldout; Card Container › Test (Reset saved card state, Preview Language, demo card, Open Gallery) | at the end of each section, DEV (Q2b); a split section's Test goes with its main node (Navigation → 4.6, Default Media → 3.1 Media); Card Texts › Test is dropped (DC31); Card Container › Test acts on the whole card → 4.0 (Q2c); Preview Language is removed (call 13) | D12, D14, D22, D24, D28, D31, D34, D36, D39 |
| **Sections** (a section style: start, divider and its image, colour, intensity, tint, motion, replay, vary) (`…CardSections.cs:22-60`) | 4.2, the section style (start, divider and motion pick from 4.4) | D13 |
| Navigation › Navigation Bar; When Navigation Shows; What a Jump Does | 4.6 | D15, D19, D21 OK |
| Navigation › **Bar Groups** (`…CardNavigationBar.cs:101-211`) | 4.2 (each section) | D16 |
| Navigation › Shape › Layout (Scroll / Accordion); How They Look › Open One At A Time | 4.1 Card layout | D17, D20 |
| Navigation › Block Order, Families, Group By | 4.2 | D18 |
| Navigation › Jump Motion | 4.6 (a control's own option) | D21b |
| Locate Button | 4.6 | D23 OK |
| Block Library: kind, family, enabled, default variant; Templates (drawn inside it, `:251-252`) | 4.3; 4.5 | D25, D27 OK |
| Block Library › field defaults (`…DetailCard.cs:260-298`) | how the media shows (Fit, Scale Mode, Keep Model On Switch) → 5.2; the block's own (hero motion pick, words on picture, rows) → 4.3 | D26 |
| Card Components (Open Row emphasis, Page Chrome) | 4.6 | D29, D30 OK |
| Card Texts; app texts | each Aa; 8.3 is the view (DC31) | D32, D33 OK |
| Glossary | 8.2 | D35 OK |
| Default Media › Default Media Library (the wall's own stock) (`…CardDefaultMedia.cs:43`) | **3.1 the wall › Media** (v1's §5.3 and §5.6 sent all of Default Media to 5.3: fixed) | D37 |
| Default Media › Framework defaults | 5.3 | D38 OK |

### 5.4 · Planned and future features (audit A4: 96 items, 64 not OK)

Sources as A4 names them: `PLAN` (the merge plan), `EFF`, `MS`, `R1`-`R6`, the maps `SCR`, `BLK`, `MED`, `CMP`, `THM`, `LM`, `DR` in `lab_src/`, and `M`.

| Phase | Planned item | v2 home | A4 items |
|---|---|---|---|
| P3 | "Additions for the ThemeAsset" (the proposed tokens the developer approves) | 1.2, a LAB row | #2 |
| P3 | Card-only components (Open Row, page foot, section opener, block frame, Locate pin, Mini player); Picture viewer and media frame | 4.6 (the Mini player: 4.1, Q7); the viewer's and frame's look values: 5.2, their words: 4.6 | #3 |
| P3 | The guide's own UI (the Guide Dock and panel, talk button, captions and teleprompter, spotlight, demo hand, highlight, beat card, tour end) | captions' look, teleprompter, highlight: 7.1 Speech on screen; the panel, talk button, spotlight, demo hand, beat card, tour end: 7.2 (Q7); built from 1.2's components | #4 |
| P3 | The ✦ guide button | its options and menu: 7.2 Ways in; its slot: 1.3 Main AR; "the mascot on the wall only during a tour": 7.2 | #5 |
| P4.0 | On-tap looks | 1.3 On tap (superseded text: §5.6) | #11 |
| P4.0 | Wall Life presets ("Bird crossing", "Cloth in the wind") | 5.2 On the wall: Wall Life kinds are wall-effect media kinds (DC29 settled) | #12 |
| P4.0 | Wall Life uses (anchor, cue, delay, every) | On the wall (3.1, 3.2, 3.3.5) (superseded text: §5.6) | #13 |
| P4.0 | Trigger now (→ "Play now"); show regions (LAB) | the row's demo (▸); Editor tools › Scene view | #14 |
| P4.0 | The level table's marker-effects column, reveal 0-2 s | 2.2, now named | #15 (OK, words added) |
| P4.0 | The wall reveal versus the marker's intro | the wall reveal: 5.2 (a wall effect); the marker's Intro: 2.4 | #16 |
| P4.0 | Effects with no file (glint, particles, window light, "1 November morning") | a component at the place's Media; its use On the wall | #17 |
| P4.0 | `EffectDefaults.effects_enabled` | 2.4 (the wall's default picks: marker effects on) | #19 |
| P4.0 | The card's arrival transition and the dim behind it; the chrome's step-back and parallax over the camera | 4.4; 1.2 depth, motion and touch | #20 |
| P4.0 | Framework looks are versioned ("base updated: review") | each look's node, "based on vN" | #23 (OK, words added) |
| P4 | Onboarding and Choose versus the guidance's First pages | 1.3 Onboarding owns the merged flow; 7.4 keeps a reference row (D28) | #25 |
| P4 | Search "places / places and questions" | 2.6; the field's place 1.3; the answers 7.5 | #27 |
| P4 | The coach mark | 7.4; 1.3 Help keeps a link row | #28 |
| P4 | Explore's sections | 1.3 Explore menu (its entries); what they open: the Experiences tab (superseded text: §5.6) | #29 |
| P4 | Coming soon: badge, line, page text per audience, the card's soon state | badge and line: 1.3 On tap; the soon state and page text: 4.6; per audience: the words vary by audience, set with the scope bar (D26 amended) | #32 |
| P4 | Per-audience UI words (`D.app.soon.{adults, children}`) | the part declares that the word varies by audience; Family's version is its own value at the same Aa, set with the scope bar (no column per audience; D26 amended) | #33 |
| P4 | The album, the sticker, the sets, Collect as its face | the sets: Collection games 6.2; the screen: 1.3 Album (D21); the Collect block: 4.3 (call 16); the sticker's feedback: 1.4 | #34 |
| P4 | The condition scale and rings, read by the Status block | 2.4, now named | #35 (OK, words added) |
| P4 | The Scene view (Phone or Scene switch, modes, drawing tools, handles, "✦ Add effect") | Editor tools › Scene view | #36 |
| P4 | Lab walls (`LAB.wall`) | Editor tools › the preview bar | #37 |
| P5 | `model_3d`'s fields | split by §2.2: model, fallback, title, Animations, start yaw → configuration (3.3.4); fit, auto-spin, rotate / zoom / move → 5.2; on_wall → a link; offset, scale, height → the Media here's placement; the rise → a 5.2 look the use picks (superseded text: §5.6) | #40 |
| P5 | "Show it on the wall", default On | a link on the card's 3D Media here (3.3.7), default On (call 14) | #41 |
| P5 | Compare's corners and wall picture | the Media here's placement (On the wall) | #43 |
| P5 | Gallery looks, marks; the viewer's Counter | 5.2 | #44 |
| P5.3 | `D.media` records | 3.3.4 and every home's Media (superseded text: §5.6) | #47 |
| P5.3 | Alt text, captions and transcript per language, audio description | 3.3.4's record, now named | #48 (OK, words added) |
| P5.3 | The Reconstruction label and "How we know" sheet | 1.2 (app components used by the card, the wall, full screen and photos); their content from the record | #49 |
| P5.3 | The label rules, the AI disclosure words, the credits page | the rules and the credits' contents: 5.6 (D22); the disclosure words sit on the label's Aa (1.2); the credits screen is 1.3 Settings and You › Help and about | #50 |
| P5.3 | The second reviewer | 1.5, now named | #52 (OK, words added) |
| P5.3 | "Ready for visitors · media" for one wall | 5.1 (a view) | #53 |
| P5.3 | Packs and the pack meter | 5.5 Packs (D22). Each asset's pack tier stays in its record (3.3.4); the tier budgets and the Wi-Fi rule stay in 1.5. | #54 |
| P5.3 | Library Lab tools (device tier, battery, offline, slow network, Reduce Motion, Calm) | Editor tools › the preview bar | #55 |
| P6 | Knowledge Check's `questions` and `explanation` | the block picks questions from its place's bank (3.3.8), a declared property; no copies | #59 |
| P6 | Knowledge Check's Try again, on for Family only | 4.3, the kind's declared option, which varies by audience: on is Family's own value, set with the scope bar on Family (v2.2; v2.1 said 1.1); V8 lists it | #60 |
| P6 | The `today_map` block kind versus Today's map | glossary: "Map and directions" (the block and component) versus "Today's map" (the overlay) | #62 |
| P6 | Sources as the evidence for "How we know" | each media item's sources are its record (§2.2); a Sources block (3.3.7, a route page) lists its page's records; 3.1 Sources holds the wall's general bibliography (guess) | #63 |
| after | Generation jobs; providers, "paid jobs ask first", monthly caps, the spend meter; the style guide ("style bible") and prompt templates | 5.7 Authoring (D22); providers, caps and spend are account-wide: stored once, shown in every wall's 5.7 (E6) | #66, #67, #69 |
| after | The Claude / MCP assistant | its panel: 0 · Editor tools (LAB); its jobs and guardrails: 5.7 (D22); its outputs are Drafts at their home's Media | #68 |
| after | The period sound bed (Sound of the place) | files: the place's Media; look: 5.2; use: On the wall, its area and falloff as placement (§2.2); a sound area with no card: a zone (3.2); the visitor's row: 1.3; ducking: 1.4 (the mix) | #71 |
| after | Time of day (presets, "lit like now", photo crossfades, the time cue) | looks 5.2; uses 3.1 On the wall; photos 3.1 Media; the Lab clock: the preview bar; the word "Visit length" for Quick / Classic / Deep | #72 |
| after | Shared moments; a wall event on a date; reactions left at a place | 6.3 (starts on a date, Shared: declared properties); the social switches and moderation 1.5; reactions on or off per POI 3.3.1 (guess) | #74 |
| after | Hand gestures (Hand lens, Point at) | the cues and fallbacks: code; whether used: 1.5; the visitor's off switch: 1.3 Settings (offered row) | #75 |
| after | Wall Kits, "Start from a kit", "Compare with the kit" | 5.4; applied in 3.1 (E2 amended) | #77 |
| after | Partners (Museu de Lisboa, CHAIA / Évora; reuse terms) | 5.6 (D22) | #78 |
| after | The wall's rights (artwork licence, scanning permission); GPS radius and QR; safe standing spots | 3.1, now named | #79, #81, #83 (OK, words added) |
| after | The field test's results | 3.1 Tracking (read only) | #80 |
| after | Fine-lock reference photos per panel | 3.1 Tracking (not Media: never shown to visitors, Q11) | #82 |
| after | "Place it in your room" | the control: 5.2; the Explore entry: 1.3; a content restriction: 3.3.4 | #87 (OK, words added) |
| cross | A game page's own media | the game's Media, 6.2 (`media/games/<game>/`, D20); place media is shown by reference | #88 |
| cross | A question about several places | 3.1 Questions (D19) | #89 |
| cross | A route that crosses walls | 6.1; 1.6 lists it | #90 |
| cross | App-level looks (several walls) | the "On every wall" group of each domain's look list (D27) | #91 |
| cross | Links between surfaces | the source Media here (§2.2) | #92 |
| cross | The Guide's Media foldout (call 19) | 7.0 Media (D20) | #93 |
| cross | "Look" names three things | glossary: Theme, Look, Art style | #95 |
| cross | The visitor's interests: who defines the list | 2.1 (interest labels) and 1.1 (the rule) | #96 |

A4's 32 OK items keep v1's homes (1.2's component registry, the marker looks in 2.4, policy in 1.5, the cue list in code, Start, Main AR, Settings and You, the Map and directions component, portals, Today's map, and so on).

### 5.5 · M (the organisation mock)

The mock is now version 3 (A6). Its line numbers below are the v2 mock's, kept from version 1, and were not re-checked.

| Mock | v2 home |
|---|---|
| Card › Card of (POI); Panels of this card (M:810-816) | 3.3.7 (D2) |
| Guide › Lines that play media; Route stop lines (M:817-822) | V5; 6.1 |
| Marker › Places tree, inspector, On the wall, Buttons on tap, Georeference, Everything on this wall (M:764-803) | 3.1-3.3 |
| Languages & Terms (M:823-826) | 8: words edited in place; 8.3 is the view |
| Global (M:827-829) | 2 holds the marker system; the theme is 1.2 |
| App › Policy, budget, visitor gate, On every wall, App Library, App-level routes (M:921-945) | 1.5; 3.1 (budget value); 1.6 |
| Library › Elements, Components (M:851-873) | each home's Media + 5.1 |
| Library › Panels; Presets; Kinds reference, Cues (M:874-899) | dropped (D2); each domain's looks (D3); help |
| Experiences › Routes, Games (M:903-919) | 6.1, 6.2 |

### 5.6 · Planning text superseded (new in v2, A4 B.6)

Builders read the maps, not only this index. **Cite this table in every brief.** Where a planning document says the left column, follow the right.

| Source says | Follow instead | Why |
|---|---|---|
| `SCREENS_MAP.md` P4.2: "On-tap styles defined in Global Scene" (`SCR:204-210`) | App › Screens › On tap › its looks (1.3) | D3, call 19 |
| `research/R5_authoring_layers.md`: point styles, region looks, On tap, Wall Life and Effects as Library sections (`R5:314-328`, `:381-388`) | each look in its domain's tab (2.4, 1.3, 5.2) | D3 |
| `SCREENS_MAP.md` P4.3: "Global Scene › Wall Life" holds the wall's rows (`SCR:168`) | Places › the wall / zone / POI › On the wall; the pieces in Media; the looks in 5.2 | call 19, §5.2 above |
| `SCREENS_MAP.md` decision 11 and call 14: the Experiences tables fold into App › Explore (`SCR:540`) | the Experiences tab; Explore holds only the entries | D7 |
| `MEDIA_MAP.md` §2.1: the 3D configuration in the Card tab's kind and the POI's 3D block (`MED:152`), decision 2 (`MED:318`); call 14 "the 3D config lives in the card block" | the media component at its home's Media (D9), split by §2.2 | call 19 |
| `_4.2_Lab_Merge_Plan.md` P4.0: "the Library tab's preset half" (`PLAN:80`); EFFECTS §5.8: "One Library tab holds assets and presets" | looks in their domains; the Library holds media looks only | D3, D14 |
| `_4.2_Lab_Merge_Plan.md` P5.3: `D.media` records and the pack meter "in the Library tab" (`PLAN:83`) | records at their home (3.3.4 and every Media); packs: 1.5 until D22 | D14; D22 |
| `research/R3_features_organisation.md`, `MEDIA_SOURCING.md`: a seventh tab "Media" with Library, Review, Jobs, Packs, Labels (`R3:247-271`; `MS:70, 75`) | Library: 5.1 (with review), 5.2-5.4; Packs 5.5, Labels 5.6, Authoring (jobs) 5.7 | D7, call 19, D22 |
| `R3`: "Specific Marker › a block's asset row becomes a picker on the Library" (`R3:274`) | "Add" at the place's Media; the block holds a Media here cell that points at the component | D13 |
| EFFECTS §7: "Marker › the place › On the wall"; "Marker › the POI › Buttons on tap"; "Card" (the mock's tab names) | Places › the place › On the wall; Places › the POI › Buttons on tap; Places › the POI › Card | D2 |
| EFFECTS §7: "The home does not limit where an element is used" | still true for use; a second place now offers Move up (D15) | call 19 |
| EFFECTS §8.10: "Every visitor-facing word is translated in Languages & Terms" | every word is edited at its home; the Texts check (8.3) lists and edits the same value | D16 |
| EDITOR_INDEX v1: "media → the Library" (§1.1); 1.4's "moments table"; 7.2 owns music; 2.7 owns the measured alignment error; 1.5 owns packs; 4.6 Contents sheet "(planned)" | §1.1 of v2; "feedback events"; 7.1 (call 4); 3.1 Tracking; 5.5 (D22); built | A5 S1, F10; call 4; A2 F13; A4 #54; A1 #100 |
| EDITOR_INDEX v2: every "provisional home" and "pending D18-D28" (packs in 1.5, the wall's theme picks in 1.2, First pages in 7.4, tag looks in 1.3 On tap, the guide's music files in 7.1) | the final homes of v2.1 (§6.0) | D18-D28 |
| `SCREENS_MAP.md`, W: "tag looks" in On tap | 2.3 Labels and tags (one family; On-tap layouts pick one) | D25 |
| EDITOR_INDEX v2.1: "the profile bar … picks which variant the rows of 1.1 and 1.2 edit"; a part's Aa with "one column per audience"; 3.3.9 owning a place's words per audience and visit length; 1.1 owning an audience's named picks; 2.4's "one column per theme" as stored columns; B's `hidden` per audience and a step's "Not on Quick" / "Deep only" | the scope bar edits every tab (§4.0); every profile's value is an own value of the field at its home (§1.4 Profile values); 3.3.9 and V8 are views; **Shown** per block, row and step | P1-P3, D26 amended, D24 amended (v2.2) |
| `research/PROFILE_CONTEXT_EDITING.md` version 1: the per-field "⑂ Vary by theme" opt-in (option D) | no per-field opt-in or override button: everything follows the bar; the framework declares what a field may vary by | P1 (v2.2) |
| EDITOR_INDEX v2.2.1: 1.1's visit-length columns POIs at rest, Story length, Deep-dive block, Pointers at most, Longest tour; Q14's interim rule that kept them there; DC42's "the smaller wins"; W's "Pointers at most … the smaller of the two"; B's `shortTour`, `deepDive` as Time columns | own values of Quick, Classic or Deep on each feature's field: 2.2 Shown at rest; 4.3 Story length; 4.6 Deep dive row's Shown; 1.3 Pointing's How many (one cap); 1.3 Explore's Longest tour; steps' Shown (3.3.8) and 7.2 Tell me more | D31 (v2.2.2) |
| EDITOR_INDEX v2.2.1 (§1.4 as written): "Same for every mode" (or language) on every field the peer tab cannot change | no per-field mark on Language and Mode; the Editing line says it once; the toast stays | D-S7 (v2.2.2) |

### 5.7 · Duplicates and conflicts, re-checked

| # | Kind | What | v2 status |
|---|---|---|---|
| DC1 | ⚡ word | "Element" = a UI atom and a media file | Settled (D1): Media file; Element = a block's row atom; "part" for any UI piece |
| DC2 | ⚡ word | "Component" names five things | Settled (D1): Media component; Component (UI); Tag looks, Button groups |
| DC3 | ⚡ word | "Panel" = a block, a surface, the guide panel | Settled: Panel (UI); Guide panel; never a block |
| DC4 | ✱ | A POI's card in three places | Settled (D2): 3.3.7 |
| DC5 | ⚡ | Media kinds defined three times | Settled (D13); B's media element looks → 5.2 |
| DC6 | ✱ | Named looks in six homes | Settled (D3): one registry, each look in its domain |
| DC7 | ⚡ | Patterns linked, templates copied | Settled (D4): Block layout, Template |
| DC8 | ⚡ | The 3D configuration's home | Settled (D9): the component |
| DC9, DC10, DC31 | ✱ | Card words, glossary, media homes, Card Texts in Detail Card | Settled; Unity's Default Media split (A3 D37) |
| DC11, DC12 | ✱ | Two Settings; haptics under the card | Settled: 1.3; 1.4 |
| DC13 | ⚡ word | "Tour" | Settled (D1): Tour, Route, Route stop, image-tour point |
| DC14 | ⚡ | Experiences as a tab | Settled (D7) |
| DC15 | ⚡ | Games in three places | Settled; per-place game words now edited only in 3.3.8 (B had two editors: DC36) |
| DC16 | ⚡ word | "Moments" names four things | Settled: Moment, the mascot's moments, Animations, Feedback events, Shared moment |
| DC17 | ⚡ | The wall record split three ways | Settled: 3.1 |
| DC18 | ✱ | Buttons on tap | Settled (D10) |
| DC19 | ⚡ | The viewer's and player's options | Settled and extended: every presentation value (captions on, counter, Fit, Scale Mode) → 5.2; words and Shown → 4.6 |
| DC20 | ✱ fine | Hints, a view | V6 |
| DC21 | ⚡ | W's per-POI On-tap overrides | Settled: picks |
| DC22 | ⚡ | The guide's music outside the media homes | Settled (D20): 7.0 Media |
| DC23 | ⚡ | Wall Life K6 "Screen guest" | **Settled in v2** (A2 F35): the mascot → 7.1's moments; another guest → On the wall, placement "screen edge" |
| DC24 | ✱ fine | B's locked copies of Unity's sections | Fine |
| DC25 | ⚡ | "Lens" | Settled: B keeps "lens" |
| DC26 | ⚡ | Code lists as Library content | Settled: help |
| DC27 | ⚡ code | Guide foldouts built inside Detail Card's document | A ratchet (plan §2) |
| DC28 | ⚡ word | "Effects" | Settled: Marker, Card, Wall effect; "Effects" alone retired |
| DC29 | ⚡ | Wall Life kinds versus the mock's wall kinds | **Settled in v2** (A4 #12, A2 F24): Wall Life kinds are wall-effect media kinds; one list in code (guess) |
| DC30 | ⚡ scope | The App tab writes the wall's theme picks | Settled (D23): the app default in 1.2; a wall's override on 3.1 Theme |
| DC32 | ⚡ | Languages in two places | Settled: 8.1 |
| DC33 | ⚡ | Unity's Component Overrides | Fits D17 |
| DC34 | ⚡ | A POI's name and summary in one language | 3.3.1, every language (guess that names are translated) |
| **DC35** | ✱ new | The colour mode in two Unity fields (`CCD:50`, `ThemeAsset.cs:20`) | Settled (D23): the app default in 1.2; a wall's override on 3.1 Theme |
| **DC36** | ✱ new | B edits Don't say it!'s word in 3.3.8 and 7.3 (`B:guidance/editor.js:1233-1240`, `:1256-1279`) | 3.3.8 only; 7.3 shows it read only |
| **DC37** | ✱ new | What's in view: one switch, editable in 7.4 and 7.5 (`B:world/wall.js:43`) | 7.4 owns it; 7.5 shows its state |
| **DC38** | ✱ new | Open one at a time in Card › Look and Expand Row (`B:card/controls.js:84`); Unity's in Navigation | 4.1 owns it; 4.6 shows it |
| **DC39** | ✱ new | The search box and filters in three nodes (1.2, 1.3, 2.6) | 2.6 owns; 1.3 places |
| **DC40** | ✱ new | The first run in three homes (1.1, 1.3, 7.4) | Settled (D28): 1.3 Onboarding; 1.1 the options; 7.4 a reference row |
| **DC41** | ✱ new | Sound rules in three nodes (1.4, 1.5, 4.1) | 1.5 what plays at once; 1.4 sounds and the mix; 4.1 the card's picks |
| **DC42** | ⚡ new | Two caps on pointers: "Pointers at most" (1.1) and "How many" (1.3) | **Settled (D31, v2.2.2):** one cap, 1.3 Pointing's How many; a visit length's cap is its own value there (Quick's 2). 1.1's column and "the smaller wins" retire (v2.2.1: "fine: 1.1 only caps them") |
| **DC43** | ⚡ new | Two systems decide what a tap does to a marker: the marker look's focus and the On-tap look's focus (`W:21_tab_global.js:144`; `W:30_tap.js:3`) | the marker look owns how the marker itself reacts (2.4); the On-tap look owns what appears around it (1.3) |

### 5.8 · Unity: what would change (nothing is built now)

| Area | Today | With version 2 |
|---|---|---|
| The window's tabs | Global Scene, Specific Marker, Detail Card | the eight tabs (D7); Global Scene → **Marker Config** (call 23); Specific Marker → **Places**, with The wall · Zones · POIs lists and a **Media** foldout per place; each tab opens as the outline (§0.1) |
| Global Scene | marker looks in `MarkerDesign.cs`, `Effects.cs` | nothing moves. The Category Symbols table is shown as 2.1; the level's "Aa" button is renamed "Label style"; the looks gain "Used by N · N overrides" and "based on vN" |
| Fonts | a wall font library for the labels (`WCD:66`) and the theme's FontLibrary (`ThemeAsset.cs:115`) | one font library in 1.2; 2.3 picks from it |
| Symbols | the wall's icon library in `Assets/Apps/<Wall>/MarkerAssets/` (`WCD:87`) | stays: it is 2.4's Symbols (a look asset home outside `media/`) |
| Zoom buttons | `zoom_settings.show_ui_buttons`, per wall | shown in 1.3 Main AR; stored where it is (E6) |
| Detail Card › Card Container | one foldout | split: 4.1, 8.1, 3.1, 1.2 (Default Mode, Reduce Motion), 1.5 (Audio Overlap, Earbud Check), 4.6 (Placed Model Control) |
| Detail Card › Navigation, Sections | Layout, Bar Groups, Families, Block Order in Navigation; the section style in Sections | 4.1 (Layout, Open one at a time); 4.2 (Bar Groups, Families, Block Order, Group By, the section style); 4.6 (the bar, Jump Motion). A documented mapping of `navigation.bar.items` and `families` (`CCD:162, 275-297`) to 4.2 is needed |
| Detail Card › Card Texts | one list (`DetailCard.cs:53`) | removed; each component gains an Aa reading `card_settings.strings` by key. Needs a key → owner map (B has `TXOWN`, `B:core/words.js:417`); the app string tables need one too (A3 T5) |
| Detail Card › Glossary, Default Media | `DetailCard.cs:54-55` | → 8.2 (merged with `synonym_groups`); the wall's own stock → 3.1; the framework's → 5.3 |
| Block media fields | `BlockFieldValue.asset`, `asset_by_language`, `BlockItemFieldValue.asset` (`CCD:426-451`); element rows' file, caption, credit, poster | references: a Media here cell → a media component with its captions and record (D9, D13) |
| Element rows | Look, Motion, Tap parts per row | unchanged: declared properties ("Row options") |
| Block instances | `variant`, `display`, `emphasis`, Component Overrides | unchanged (D17); each kind lists its declared properties in `BlockKindDefinition` |
| Developer settings saved in `config.json` | `outline_preview`, `demo_field`, `displacement_demo`, `search_demo` (`WCD:70-78, 151`), `effect_defaults.preview` (`:261`), `orientation_settings.edit_mode_preview_enabled`, `card_settings.demo_card`, `preview_language` (`CCD:43-47`) | move to Editor-only state; `preview_language` is removed (call 13) |
| Visitor words in one language | `BadgeCategoryEntry.label` (`WCD:418`), `OutlineLevelEntry.label` (`:443`), `HierarchyLevelEntry.level_name` (`:474`), `SearchFieldDefinition` labels, `no_results_message` (`R:Core/SelectFilterSearchSettings.cs:77-79`), a POI's `name` and `summary` (`WCD:540, 560`) | localized lists like `label_by_language`, where the visitor reads them (a runtime check is needed; the badge label is confirmed, `…MarkerDesign.cs:164`) |
| The colour mode | `card_settings.default_mode` (`CCD:50`) and `ThemeAsset.defaultMode` | the app default, plus an optional wall override (DC35, D23) |
| Reduce Motion | `container.reduce_motion` (`CCD:358`) | the app's motion setting (1.2, call 13) |
| Languages | `card_settings.languages` (`CCD:21`), also read by Global Scene | edited in 8.1; stored where it is (E6) or as `wall.languages` (to decide when Unity resumes) |
| The theme's knobs | no field for a wall's pick (`ThemeAsset.cs:28`, "not generated yet") | the app default in the app's settings; an optional override per wall in `WallConfigData` (D23) |
| The wall's identity | `wall_name`, `immersal_map_id` (`WCD:11-12`) have no Editor row | 3.1 rows |
| Media | one folder per wall (`media_resources_path`) | sub-folders per home (`_wall/`, `zones/<zone>/`, `pois/<poi>/`, `routes/<route>/`, `games/<game>/`, `guide/`; D20); a `home` field (guess: one `library.json` per wall) |
| AR placement | `ArPlacementRequest.BlockKey` | a component key (D9) |
| Data files; the word chain; content words | one `config.json` per wall; wall → app → framework; `BlockFieldValue.text` | unchanged (E6, E4) |
| Per-section Test sub-foldouts | 26 of them (`U:Shared/…DomainTest.cs`) | unchanged (DEV, Q2b) |
| **Profile values** (new in v2.2; `research/PROFILE_CONTEXT_EDITING.md` §7.12) | none: a wall's theme knobs have no per-profile field; Unity's Localization keeps the other locales as variants | **Storage:** a serializable `Profiled<T>` (`T all; List<OwnValue<T>> own`); an `OwnValue` holds `string key` (`theme:playful`, `audience:family\|length:quick`), `T value`, `string basedOn`, and for words `source` and `reviewed`. Peers stay inside `T`: a `LocalizedString` (String Table locales and their fallback), a `ModePair<T>` (light, dark). Unity serializes generic fields since 2020.1 (general knowledge). **Declaration:** `[VariesBy(Option.Theme \| Option.Audience)]` on the serialized field, read by the drawer and the resolver; a field without it is never scoped. **One resolver:** `ProfileResolver.Resolve(Profiled<T>, ProfileContext, levels)`, run once per profile change, beside today's profile resolution; slot by slot across framework, app, wall and POI (D23). **One drawer:** a `ProfiledDrawer` draws every state of §1.4 (the own mark copies the prefab-override look: bold + blue bar). **A toolbar** on the POI Editor window is the scope bar; the scope lives in `SessionState` (Editor-only, reset to All when the window opens); the tint is a USS class on the window's root. **The toast:** a UI Toolkit element under the toolbar with Undo and Use for all (`EditorWindow.ShowNotification` has no buttons, general knowledge). **Undo:** `Undo.RecordObject` with the scope in its name ("Card edge → Doodle (Playful only)") |
| The theme's knobs (with profile values) | Premium and Playful are knob options of one ThemeAsset (`B:core/theme.js:193-300` in the Lab) | they are the theme's own values (Theme All = `Theme.default`); they keep the ThemeAsset's form, and the token test pins them |
| Editor code folders | `GlobalScene/`, `DetailCard/`, `SpecificMarker/`; `LivePlayModeConfig/` (one applier per domain); `Shared/` (Global Scene's defaults) | a guess, not for now: rename `SpecificMarker/` → `Places/`; move each applier and default into its domain folder when touched (a ratchet) |

---

## 6 · The decisions

### 6.0 · Accepted by the developer

- **Call 19 (2026-11-17)** accepted version 1 in full: the ownership rule with Move up offered, never automatic; the eight tabs; Detail Card holds the design and Templates, Places holds each card; a medium's configuration lives in its component (D9); each place has a Media foldout; the Library is a browser plus media looks, stock and Wall Kits (D14); looks in their domain (D3); declared-property overrides (D17); words in place, the Texts check edits the same value (D16); D1, D4, D10, D11, D13. Every builder places a new row in a node of this tree, or updates the index first.
- **D18-D28 (2026-11-17)**, answered by the developer after version 2. The questions as asked are in §6.4.

| # | Decision | Accepted answer |
|---|---|---|
| D18 | Editor tools and Test nodes | **A.** The outside area is numbered **0 · Editor tools** (§4.0). A tab gets a Test node only when it gets its first whole-tab tool (today 2.7, 4.0, 7.6). |
| D19 | Questions about several places | **A.** **Places › the wall › Questions** (3.1), read by rallies, tours and Knowledge Check blocks. |
| D20 | Media homes for the Guide and games | **A.** **Guide › 0 · Media** (`media/guide/`: music, recordings) and a **Media** foldout on each game (`media/games/<game>/`). |
| D21 | Shared rules; the tile album | **A.** **Experiences › 0 · Shared rules**. The album's sets become a **Collection** game (6.2); its screen is **App › Screens › Album** (on per theme). |
| D22 | What else the Library holds | **A.** Library **5.5 Packs**, **5.6 Labels, credits and partners**, **5.7 Authoring**. App › Policy keeps only the tier budgets and the Wi-Fi rule. |
| D23 | A wall's theme | **A hybrid, changed by the developer** ("deciding the defaults of the app's general configs could stay in the App, not in Places"). (1) The theme's definitions **and the app default** (Premium / Playful, light / dark, depth, motion level, and the other closed choices) are edited in **App › Design system**. (2) **Places › the wall › Theme** only shows "This wall uses: the app's default (Premium)", plus a declared override when a wall needs another value ("Overridden · Reset"). (3) The data stays per wall (`D.wall.theme`); the app default is the value a new wall starts with. Q14 states the pattern for every setting: **the app default lives in App; a wall's own value is a declared override shown on the wall.** |
| D24 | May a theme pick the markers' look? | **A. No.** Marker Config › Markers' default picks get one column per theme. **Amended in v2.2** (below). |
| D25 | Where the Tag look lives | **A.** One tag family in Marker Config; 2.3 is renamed **"Labels and tags"**; On-tap layouts pick from it. |
| D26 | Words and stories by audience or visit length | **A.** A part may declare audience words (its Aa gets one column per audience). The POI's node 9 becomes **"Audiences and times"**, for a place's story by visit length (its **story length**). **Amended in v2.2** (below). |
| D27 | Looks shared by several walls | **A.** An **"On every wall"** group inside each domain's look list. |
| D28 | Who owns the first run | **A.** **App › Screens › Onboarding** owns the whole first-run flow. Guide › First pages becomes a reference row. |
| Renames | (not objected to) | "Preview & Test" / "Test & validate" → **Test**; "Look and mode" → **Theme and mode**; the guidance "Preset" → **Guidance level**; "Focus on what I edit" → **Follow my edits**. |

- **D29 (2026-11-17)**, accepted after v2.1: **A.** Every vocabulary list (partners, Terms, categories, topics) gets the "On every wall" group of D27, in its own domain (§6.2).
- **The scope bar (2026-11-17)**, answered by the developer on the profile context study (`research/PROFILE_CONTEXT_EDITING.md` v2). Applied in v2.2; the rule is §1.4 "Profile values", the bar is §4.0.

| # | Question | Accepted answer |
|---|---|---|
| P1 | Opt in per field, or does every edit follow the bar? | **Everything follows the bar.** Version 1's per-field "⑂ Vary by theme" opt-in is rejected; no field has an override button. |
| P2, P3 | Which options are edit targets? | **Theme, Mode, Language, Audience and Visit length**: five edit tabs, each starting at **All** (the base). **Text size and Motion are preview only.** |
| P4-P7 | Simple, robust against mistakes, quick | **The scope bar model:** picking a profile tints the Editor and every edit lands in that profile; the phone shows what you edit; the framework declares per field what it may vary by; peers (Language; Mode for colours) and layers (Theme, Audience, Visit length); the field marks, ↺, the tab counts, "Check" and the review views (V8-V11); the **Shown** field per block and tour step; D23's wall override replaces the app's value **slot by slot**; storage "**peers inside, layers outside**". |
| D-S1 | Looking at a profile without editing it | **A.** A **View only** switch in the bar. |
| D-S2 | When the toast appears | **A.** Only when an edit **creates** a new own value, or changes everyone while the bar is on a profile. |
| D-S3 | Which own value wins when two match | **A.** The most specific own value wins; ties go **Theme → Audience → Visit length**, with a Conflict mark where the rule decided. |
| D-S4 | Do words change per theme? | **A. No.** Tone follows the audience: a word varies by language, audience and visit length only. |
| D-S5 | May a look's own values differ per theme? | **A. No.** Themes change **default-look picks and declared component options in every domain**; another value means another named look. **This answers D30.** |
| D-S6 | Theme "Auto" in the bar | **A. No Auto.** The bar's Theme is All, Premium or Playful; **Try as a visitor** lives in App › Profiles (1.1). |
| D16 amended | Words in place, every language | On the bar's Language **All**: every language's box, side by side (unchanged). On a language: **that box only, with the source as a grey line** above it. The Texts check still edits the same value. |
| D24 amended | The markers' per-theme defaults | The "one column per theme" is **the All view** of a field that varies by theme (and audience): Playful → Storybook is Playful's own value of 2.4's default pick. A theme still never picks another domain's look. |
| D26 amended | Words and stories by audience or visit length | A word **varies by audience and visit length**, declared by its part or block kind, and is edited **with the bar**: no column per audience, no second home. The values live on the blocks and steps (3.3.7, 3.3.8) and at each part's Aa; **3.3.9 "Audiences and times" becomes the place's review view** (V12: what each audience and visit length reads and sees here, with bulk Check and Draft). |
| D30 answered | Per-theme defaults outside Marker Config | **Yes, in every domain** (D-S5): each domain's default-look picks (2.4, 4.1, 4.4, 5.2, 1.3 On tap, 7.1) and its declared component options vary by theme (and audience). A look's own values never do. |

- **D31 and D-S7 (2026-11-18)**, answered by the developer after the v2.2.1 re-check. Applied in v2.2.2; the questions as asked are kept in §10.7, the re-route is §10.8.

| # | Question | Accepted answer |
|---|---|---|
| D31 | What a visit length decides: 1.1's columns, or own values on the fields? | **A, widened.** 1.1 keeps only the **true definitions** of a visit length (Shown as, About minutes; an audience's start visit length stays an audience column). **Every behaviour column becomes a visit-length own value on its own feature's field**, Story length included (§10.7's A had kept it in 1.1): POIs at rest → each level's **Shown at rest** (2.2); Story length → the Story block's **Story length** (4.3); the Deep-dive block → the **Deep dive row**'s Shown (4.6); Pointers at most → 1.3 Pointing's **How many** (DC42's "the smaller cap wins" retires); Longest tour → 1.3 Explore's **Longest tour**. Q14's interim rule is removed. B's `shortTour` and `deepDive` follow the same rule (steps' Shown, 3.3.8; Tell me more, 7.2). V11 lists every one. |
| D-S7 | The "Same for every …" mark on the peer tabs | **B.** On **Language and Mode** no field carries a per-field "Same for every …" mark. **The Editing line says it once** ("Dark changes only the theme's colours, shadows, blur and scrim, and dark pictures; other edits apply to both modes"), and **the toast stays** ("Saved for both modes"). Theme, Audience and Visit length keep their per-field marks. |

- Earlier, still in force: D2 + D7 (2026-11-17); D5, D6, D8, D12 settled by the rule; every Media here is edited on its target (EFFECTS §5.9); five surfaces; a block belongs to one page (EFFECTS §8.11); one Settings, one sound service; define, assign, place (plan §2); the Decisions tab dropped (call 14); the Card tab's Preview language row removed (call 13); App media only with several walls (EFFECTS §5.3); looks linked, templates copied.

### 6.1 · Applied in v2 (no decision needed)

These are clarifications, sharper boundaries, glossary and citation fixes, and new rows inside existing nodes. Where audits disagreed, the choice and its reason are given. What version 2.1's verification applied is in §10.4.

1. **The decision tree** is rebuilt (§3): Q0 split first; Q1 code only when no author value; Q2 Editor and Lab tools before the visitor; Q3 views; Q4 the visitor's switch, not its options; Q5 languages and terms before words; Q6 word tie-breaks; Q7 where a part is defined; Q8 looks with the vocabulary and closed-option tests; Q9 look assets; Q10 copies; Q11 media with its parts; Q12 showings; Q13 experiences; Q14 lowest owner with the app-versus-wall tie-break. (A5 F1-F23; A1 B1-B5; A2 F1-F5; A3 steps 5, 6, 8b; A4 B.1.)
2. **Users versus readers** (§1.1): only places move a home; routes, games, the Guide, audiences, views, links and cues never do. Zone containment, shared files, App-level uses on one wall (A5 F13; A6 #1-#4).
3. **Look assets** live with their look's domain, never below the wall: fonts and UI icons 1.2, symbols and ring sprites 2.4, strips and motion files 4.4, UI sounds 1.4, the mascot's models 7.1 (A3 8b, A5 F12, A1 B8). *Choice:* a one-POI symbol joins 2.4's set (A3), not the POI's Media (A5): a symbol is a look asset (E1), and Unity already stores it in the wall's icon library.
4. **The parts of a media item** and the **"why" test** (§2.2): record, configuration, presentation, placement, use, link (A4 B.2, A2 F6). *Choice:* the "why" test settles A2 F6 ("a per-component switch is a look property") against A5 F16 ("it is configuration"): a difference caused by the content is configuration; one caused by presentation is a look. **Intensity on the wall only** (EFFECTS §8.4); variants one level deep (§5.5).
5. **Search and filters** (DC39): 2.6 owns their behaviour and the finding parts (Search box, Filters button, results, no-results words, minimap, voice) with their Aa; 1.3 places them; 1.2 owns the generic controls. *Choice:* A1, A3 and A5 against A2 F11 (parts in 1.2): the parts are used only for finding, and Unity keeps them in Select, Filter & Search.
6. **Per-place data drawn in the Guide tab** moves to 3.3.8: the tour's source, the tour's end per place, Don't say it!'s word, Find it's point (A1 B3; DC36).
7. **The guide's UI** (the Guide panel, captions, the ✦ button and its menu, highlight, focus, demo hand) is the Guide's; guide entries placed on a card (Start the guide, the Guide block) are 4.3; the ✦ button's slot is 1.3 (A1 B4, A4 #4-#5, A2 F34). **Music and captions settings sit in 7.1 Voice and guide** (call 4; v1 said 7.2).
8. **Sound** (DC41): 1.5 what plays at once, overlap, earbuds, the locked screen; 1.4 UI sounds, haptics, feedback events (was "the moments table"), the mix and ducking; 4.1 the card's sound picks (A1 B11, A3 D7-D8, A5 F10-F11, A4 #71).
9. **Detail Card's lines:** Card layout and Open one at a time → 4.1; sections, Bar Groups, families, block order, the section style → 4.2; jump motion, the Placed model chip, Expand Row → 4.6; light and moving card effects → 4.4; every media presentation value (captions on, counter, Fit, Scale Mode) → 5.2 (A3 D11-D26; A1 B5, B10).
10. **Places:** Identity owns what the place is (category, level, Condition, Readiness, Solemn); 3.3.3 holds picks only; 3.1 gains Tracking (incl. the **measured** alignment error), standing spots, rights, Start from a kit; the tree owns the POI order. *Choice:* the measured alignment error goes to 3.1 (A2 F13), not 2.7 (A5): it is measured per wall on a device; 2.7 keeps the Lab's simulated error.
11. **Marker Config:** a category row is a vocabulary, not a look; levels hold their own declared values; label looks in 2.3 (a point look names one; a level's Label style and a POI's pick override it, in that order); the region fill's nested media options in 2.4; Symbols in 2.4; how the marker itself reacts to a tap in 2.4, what appears around it in 1.3 (A3 G6, G24-G26; A2 F5, F10, C6).
12. **Coming soon** follows call 14: the badge and line on the wall 1.3, the card's soon state and page text 4.6. *Choice:* A4 #32 over A2 F9 ("all to 4.6"), because the badge and line show in the world view. The **coach mark** → 7.4 (A2 F27, A4 #28). **Zoom buttons** → 1.3 (A3 G36).
13. **Wall Life** is split (kind, piece, look, use); the per-row Reduce motion is removed (call 18); DC23 and DC29 settled (A2 F24-F25, F35; A4 #12).
14. **Wall Kits** live in 5.4 and are applied from 3.1 (E2 amended, F20); cross-wall routes are edited in 6.1 and listed in 1.6 (F23).
15. **The app's defaults:** default mode and the Reduce Motion default → 1.2 (A3 D3, D9); the app's own wording of words → E4 at each Aa (A3 T5).
16. **Interests:** the rule in 1.1, the list as an interest label on 2.1's categories. *Choice:* A2 F15 over A4 #96 (a guess at "the topics"): W keys interests to categories.
17. **Lab and developer rows:** a tool for one feature stays on its foldout, badged LAB or DEV (Free colours, model tools, keys, Unity's per-section Tests); a tool for every tab is an Editor tool; a whole-tab tool goes to the tab's Test node. *Choice:* A1 B2 over A5 F4 ("move them to test nodes"): it keeps "one foldout per part: options, Aa, demo". Adding Test nodes was D18 (accepted: only with a tab's first whole-tab tool).
18. **The marks:** 1.3 is [I] + [D]; V8 is [R] (v2.2: a view again, §1.6); V3 is a widget; 5.3 read only; 5.4 copies (A5 A.4).
19. **The glossary** resolves every collision found (§2.3): Move up versus Move earlier / later; Theme versus Look versus Art style; Cue (was Trigger); Tag versus Topic; Today's map versus Map and directions; Aa (words only); Preview versus Test; Family and Section; Layer; Panel and Guide panel; Element and Part; Condition and Readiness; Visit length and Time of day; Feedback event; Card, Marker and Wall effect; Wall reveal and Intro; Guidance level; What it reads; Row options; Card layout.
20. **Citations fixed** (§9.1); **the superseded planning text** listed (§5.6); **inventory rows** for B, W, Unity and the plans (§5.1-§5.4).
21. **A6's 15 points** answered (§3.3), including the Undo grain (a guess) and the Texts check's coverage of component words.

### 6.2 · D29-D30 (both answered, 2026-11-17)

Found by the verification (§10). Neither changes the tab list. The answers are in §6.0; the questions are kept for the record.

**Opened by the v2.2.1 re-check, answered 2026-11-18:** D31 (what a visit length decides: A, every behaviour column becomes an own value on its feature's field) and D-S7 (the "Same for every …" mark on the peer tabs: B, the Editing line says it once). The answers are in §6.0, the questions in §10.7; neither changes the tab list. The interim rules (Q14's visit-length tie-break; the per-field mark on every tab) are retired in v2.2.2.

#### D29 · Vocabularies several walls share
**Accepted 2026-11-17: A.** Every vocabulary list (partners, Terms, categories, topics) gets the "On every wall" group of D27, in its own domain.

**The feature:** a vocabulary is a wall's shared list: categories, Terms, topics, partners (E7). With a second wall, some entries are the same everywhere. For example, the Museu de Lisboa lends material to two walls, or "azulejo" is a Term in both. D27 gave looks an "On every wall" group, and App › On every wall holds media, but nothing holds a vocabulary entry that several walls share. Today each wall would need its own copy, which the rule forbids.
**Question:** where does a shared vocabulary entry live?
- **A (Recommended):** extend D27: each vocabulary list (2.1, 4.7, 5.6, 8.2) gets the same **"On every wall"** group, and "Move to App" moves an entry there. **Why:** it is the pattern looks already use, so one mechanism serves every shared definition.
- **B:** App › On every wall holds every shared vocabulary entry. One place to look, but it brings back a type bucket in App.
- **C:** decide when the second wall arrives. Until then each list is per wall (true today).

#### D30 · Per-theme defaults outside Marker Config
**Answered 2026-11-17 (D-S5 A, applied in v2.2):** every domain's default-look picks and declared component options vary by theme (and audience), set with the scope bar; a look's own values never vary by theme, and another value is another named look. The developer's wider model, the scope bar, came from this question (`research/PROFILE_CONTEXT_EDITING.md` v2; §1.4 Profile values, §4.0).

**The feature:** D24 says a theme never picks another domain's looks; instead, Marker Config's default picks get one column per theme (Premium → Classic markers, Playful → Storybook). Other domains have the same need: Playful may want a doodle edge on cards (Detail Card), or a sketchier gallery look (Library › Media looks). The decision named only markers.
**Question:** do other domains' defaults also get one column per theme?
- **A (Recommended):** **yes, the same pattern everywhere:** each domain's default-look row (4.1 for the card, 4.4's default card effects, 5.2's default media looks, 1.3's default On-tap layout) gets one column per theme. **Why:** one rule for every domain, and the theme stays tokens only.
- **B:** markers only. Elsewhere Playful must come from the theme's tokens (colours, shapes, the doodle icon set) alone.
- **C:** decide when Playful's card and media looks are designed (P3-P5).

### 6.3 · Version 1's decisions, for the record

D1, D3, D4, D9-D11, D13-D17 were written out in version 1 §6.3 and accepted as recommended (call 19). Their text is not repeated here; the tree, the rule and the tables above carry their answers.

### 6.4 · D18-D28 as they were asked (decided 2026-11-17)

Kept for the record: each explains the feature first, then the options. The answers are in §6.0; every node, row and table above already follows them.

#### D18 · Editor tools and test nodes
**Answer (2026-11-17): A.**
**The feature:** besides the app's settings, the Editor has its own tools: Undo, Save, the wall picker, the profile bar (a stand-in for the visitor), the preview bar under the phone, the Scene view, and test grids. Version 2 already gives each one a home: a tool for one feature stays on that feature's foldout; a tool for every tab sits outside the tabs; a tool for a whole tab goes to that tab's Test node (only Global Scene, Detail Card and Guide have one today).
**Question:** do we add numbered nodes for them?
- **A (Recommended):** number the outside area "0 · Editor tools" (with its own table, §4.0), and add a tab's Test node only when that tab gets its first whole-tab tool. **Why:** every tool the audits found already has one home, so new Test nodes would start empty.
- **B:** also add a Test node at the end of every tab now (App, Places, Library, Experiences, Languages & Terms). Uniform, but five empty nodes (A5 F4).
- **C:** keep v1's wording: an unnumbered "outside the tabs" list.

#### D19 · Questions about several places
**Answer (2026-11-17): A.**
**The feature:** the tour's quiz and quiz rallies ask questions. Each place has one question bank (accepted, D12). Some questions compare places: "Which of these buildings survived 1755?" No place's bank fits them.
**Question:** where do they live?
- **A (Recommended):** a bank for the wall, **Places › the wall › Questions**, which rallies, tours and Knowledge Check blocks read. **Why:** a question lives with what it is about, like one-place questions; the wall holds both places, and anything can reuse it without a copy.
- **B:** the game owns its own cross-place questions (Experiences › Games). Simple for one rally, but a tour or a second game cannot reuse them.
- **C:** no cross-place questions.

#### D20 · Media homes for the Guide and for games
**Answer (2026-11-17): A.**
**The feature:** each place has a Media foldout that holds its files. Call 19 lists the Guide among them, but the Guide tab has none: its music tracks and voice recordings sit inside the rows of "The mascot". Game pages may also need their own pictures or sounds.
**Question:** do we add them?
- **A (Recommended):** add **Guide › 0 · Media** (`media/guide/`: music, recordings; the mascot's models stay its look assets) and a **Media** foldout on each game (`media/games/<game>/`), like a route's. **Why:** call 19 already promises the Guide's; every owner then works the same way.
- **B:** the Guide's Media only; game pages show place media by reference.
- **C:** neither: the Guide's files stay as rows in "The mascot".

#### D21 · Games: shared rules, and the tile album
**Answer (2026-11-17): A.**
**The feature:** some settings apply to every game of a type, such as a quiz rally's default scoring or how close counts as "found". Separately, Playful's tile album collects tiles as the visitor finds places: it has its own screen (call 14: on in Playful) and its face on the card is the Collect block (call 16). Neither has a node.
**Question:** where do they go?
- **A (Recommended):** **Experiences › 0 · Shared rules** (defaults for every route and every game of a type); the album's sets of places become a **Collection** game in Experiences › Games; its screen becomes **App › Screens › Album** (on per theme). **Why:** each part sits with its domain: a set of places with a goal is an Experience; the screen is App's.
- **B:** no Shared rules (each game sets its own; defaults in code); the album is only an App screen, with its sets inside it.
- **C:** Shared rules as in A; the album as in B.

#### D22 · What else the Library holds: packs, labels, authoring
**Answer (2026-11-17): A.**
**The feature:** the plans add three wall-wide media jobs. **Packs:** which media downloads before the visit, and its size against the budget (the plan's P5.3 puts the pack meter in the Library; v1 put packs in App › Policy). **Labels and credits:** the rules for the "Reconstruction" label, the partners who lent material (Museu de Lisboa, CHAIA / Évora) and the credits page. **Authoring:** paid generation jobs, providers and their monthly spend, a style guide, and the assistant that drafts media.
**Question:** where do they go?
- **A (Recommended):** three Library sections: **5.5 Packs** (App › Policy keeps only the tier budgets and the Wi-Fi rule), **5.6 Labels, credits and partners**, **5.7 Authoring** (its outputs are always Drafts at their home's Media; the assistant's panel is an Editor tool; keys never enter the Editor). **Why:** all three are wall-wide media tasks, which is the Library's role (D14), and P5.3 already says "in the Library tab".
- **B:** packs stay in App › Policy (v1); label rules go to Policy too; authoring stays outside the Editor until it is built.
- **C:** a separate Media tab (R3's proposal). Not recommended: it reverses the accepted eight tabs.

#### D23 · Where a wall's theme picks are edited
**Answer (2026-11-17): a hybrid, the developer's.** The developer asked: "deciding the defaults of the app's general configs could stay in the App, not in Places, don't you think?" So: the app default is edited in App › Design system; the wall shows it and may declare an override (see §6.0).
**The feature:** the themes (Premium, Playful) are defined once in App › Design system. Each wall picks its accent, default theme, default mode, roundness, density, glass and motion level (stored per wall: `D.wall.theme`; Unity calls them "a wall's closed choices"). Today they are edited in the App tab ("keep until a second wall", DC30). Unity also stores the default mode twice (DC35).
**Question:** where are they edited?
- **A (Recommended):** **now, in Places › the wall › Theme** (its picks); App › Design system keeps the themes and the app's default. **Why:** the data is already per wall, the rule puts a wall's picks at the wall, and moving them later is rework.
- **B:** in App › Design system while there is one wall, written as an exception (E9); they move with the second wall.
- **C:** make them app-wide now: one pick for every wall (`D.wall.theme` → `D.app`).

#### D24 · May a theme choose the markers' look?
**Answer (2026-11-17): A.**
**The feature:** in W, choosing the Playful theme also dresses every marker in the "Storybook" point look (`W:32_design.js:306`). A theme sets the app's colours, type and shapes; marker looks belong to Marker Config.
**Question:** may a theme pick a marker look?
- **A (Recommended):** **no;** Marker Config › Markers' default picks get one column per theme (Premium → Classic, Playful → Storybook). **Why:** the marker system keeps its defaults in one table, and a theme stays tokens only.
- **B:** yes, a theme may pick looks of other domains (W today). Simple, but the theme becomes a second home for marker defaults.
- **C:** an audience picks it (App › Profiles), not the theme.

#### D25 · Where the Tag look lives
**Answer (2026-11-17): A.**
**The feature:** a Tag is a small label or card anchored on the wall beside a marker. W shows it at two moments: at rest (a level's tag layer, planned) and when the marker is tapped (On tap's tag looks: label, chip, card, immersive, panel).
**Question:** one family of tag looks, or two, and where?
- **A (Recommended):** **one family in Marker Config › Labels, Text & Fonts** (renamed "Labels and tags"); levels use it at rest, and On-tap layouts pick a tag look from it. **Why:** one tag looks the same at rest and on tap; a tag is the marker's label grown bigger.
- **B:** two families: tags at rest in Marker Config, tags on tap in App › On tap (v1's inventory).
- **C:** one family in App › On tap; levels pick from it.

#### D26 · Words and stories that change by audience or visit length
**Answer (2026-11-17): A.**
**The feature:** some screen words change with the audience: the Start screen's line for children, Coming soon's text, the search placeholder. A place's story also changes with the visit length (Quick within Classic within Deep), plus a children's version (W). Today a part's Aa holds one value per language, and Places › the POI › Audiences holds a place's words per audience only.
**Question:** how do we hold them?
- **A (Recommended):** a part may **declare audience words**: its Aa then shows a column per audience, and App › Profiles lists them (V8). Places › the POI › 9 becomes **"Audiences and times"**: what each audience and each visit length reads. **Why:** each word stays with its holder, and W's layered stories get one home.
- **B:** one word key per audience on the same Aa; visit lengths only choose which blocks show (a declared "shown from" per block); no rename.
- **C:** no per-audience screen words; layered stories as separate blocks.

#### D27 · Looks shared by several walls (later)
**Answer (2026-11-17): A.**
**The feature:** today there is one wall, so every look lives at the wall. With a second wall, a look both use must move up ("Move to App" is accepted, EFFECTS §8.18), but no node holds app-level looks.
**Question:** where do they go?
- **A (Recommended):** each domain tab's look list gets an **"On every wall" group**; Move to App moves a look there. **Why:** looks stay in their domain (D3); one App bucket would bring back version 0's Library › Looks.
- **B:** App › On every wall holds every app-level look and media.
- **C:** decide when the second wall arrives.

#### D28 · Who owns the first run
**Answer (2026-11-17): A.**
**The feature:** the first run is the pages before the wall: hello, who is exploring, how long, the theme, interests, the camera. W builds it as App › Onboarding (fixed questions). B builds it as the Guide's First pages (pages the mascot presents, with launch and skip rules). The plan merges them in P4 ("Onboarding, merged with B's First pages"). Version 1 lists both, so one flow has two homes (DC40).
**Question:** which tab owns it?
- **A (Recommended):** **App › Screens › Onboarding** owns the merged flow: its pages, order, questions, launch and skip rules, and their words (the mascot's line on a page is that page's words). The Guide owns the mascot's look and manner, and its tips. App › Profiles owns the options asked. **Why:** it is one flow of app screens, as the plan's P4 says; one home. Supported by A2, A4 and A5.
- **B:** **Guide › The mascot speaks up › First pages** owns the flow; App › Onboarding becomes a reference row (A1's proposal). It keeps B's code where it is.
- **C:** split: App owns what is asked and the layout; the Guide owns the order, launch, Skip and memory (A4's proposal). Two homes for one flow.

---

## 7 · Answers to the developer's questions (version 1, still true)

- **Q1 · Elements:** the mock's elements are **media files**, each edited at its home; Library › All media groups them by home.
- **Q2 · Components:** grouped by home; All media can switch to "what it does".
- **Q3 · Panels versus the Card tab:** Detail Card is the design; Places › the POI › Card is the instance; "Panels" are blocks.
- **Q4 · Looks versus templates:** looks are linked, each in its domain; templates are copied.
- **Q5 · Kinds reference:** help where a choice is made.
- **Q6 · Organise by domain?** Yes; the audits found unclear boundaries and missing nodes, not a failure of the principle (§1.7).
- **Q7 · Languages close to the client?** Yes: every word at its holder, every language side by side on the scope bar's Language All (a language tab shows its box with the source line, D16 amended); the Texts check is the bulk view.
- **Q8 · Styles as low as possible?** Down to the wall, never lower (E1); instances set only declared properties.

---

## 8 · How to use this index (for agents and the developer)

0. **Every round reads this index and the structure map before it plans** (`.clinerules/00-process.md`, "Two maps before every plan"). The plan names, for each new or moved piece, its folder and the node its Editor rows sit on.
1. **Before you add an Editor row, find its home with §3** (Q0-Q14). Name its node in §4. If no node fits, two fit, or a clearer place exists, **write the proposed index change, with why, in the plan and the final report**, and never invent a place. **The Architect owns this index:** it decides each proposal (accept and edit the index, change it, or reject it with why) and asks the developer only when a proposal changes the tree's shape (a new tab or top-level node, a move between tabs).
2. **Check §5.6 before following a planning document.** If it says an old home, follow the new one.
3. **One home per thing.** A row never copies another node's data. Other tabs show a reference ("Edit in Places › the Paço ›") or a view (§1.6).
4. **Definitions and instances.** An instance sets only declared properties (D17); anything else is "Save as a new look…".
5. **Users move homes, readers never do** (§1.1). Move up is offered, never automatic.
6. **Each new row states, in its brief or commit:** its node; its data path (`D.*`, `P.*`, `LAB`, or the media records); its demo (▸); its one **Undo** step (one per field edit, committed when the field loses focus: a guess until the Editor kit is checked, A6 #15); its Unity counterpart (or "new"); its words (which part's Aa or which field, every language); **what it may vary by** (theme, mode, language, audience, visit length, or nothing: §1.4's table; the framework declares it, never the author); LAB or DEV if it is a tool.
   - **No row adds its own profile switch, column per audience or "override for Playful" button.** The scope bar decides where every edit lands (§1.4 Profile values).
7. **Labels and messages name things, never ids** ("Paço · 3D viewer", not `c_paco_3d`).
8. **Editor words** (labels and help the author reads) are one language, app-agnostic, and never in Aa or the Texts check.
9. **A design question becomes an option with a default,** placed by this tree (the framework rule).
10. **When a decision of §6.2 is taken,** update this file: move it to §6.0, replace its PROPOSED marks and provisional homes, and cite it. Re-run §10's test items that touch it.
11. Keep `PROTOTYPE_STRUCTURE.md` (code homes) and this file (Editor homes) in step. The Lab's `editor/tree.js` draws this tree: a node added or moved here is added or moved there in the same round, with its TODO lines (§0.1).

---

## 9 · Not verified

- **The code was not re-read for version 2.** New citations come from the audits (read on 2026-11-17). B's `src/` is being edited, so B's line numbers may shift.
- **The mock** is now version 3; this file's M citations are the version 2 mock's.
- **Proposed data, none in code yet:** `D.media`, `D.library.components`, the look registry, `D.wall.mediaHere`, `.zones`, `.routes`, `.games`, `.moments`, `D.app.policy`, `D.app.feedback`; the `home` field; `media/guide/` and `media/games/`; one `library.json` per wall.
- **Guesses:** that POI names need translating (DC34); that the visitor sees the POI order; that a block layout could declare show / hide per row; Move down; the Undo grain; reactions per POI; wall-level Sources; the token Worker under 7.5; one list of wall kinds in code.
- **Not checked by any audit:** whether the visitor reads the badge, condition, level and keyword-field labels (A3 C.2-4); the hunt's own Editor rows (none in B); Unity's real window (no MCP); the help texts' wording.
- **UI Toolkit's `<AttributeOverrides>`** comes from general Unity knowledge (§1.4).
- **The scope bar (v2.2) is a study's model; nothing is built.** The `by` storage shape, the moves of `D.words.ov`, `hidden` and `len` onto the fields, and the Unity names (`Profiled<T>`, `[VariesBy]`, `ProfileResolver`, `ProfiledDrawer`) are proposals. The toast's timing is a guess. B's profile code (`B:core/profile.js`) was read only through the study, and `B:audiences/audiences.js` only searched (its `hidden`, `len` and per-audience fields, `:36-38, 79-113`); W's Visitors rows were read for v2.2 (`W:34_profiles.js:322-329`).

### 9.1 · Citations fixed in version 2

| Version 1 said | Correct | Found by |
|---|---|---|
| W's tabs "Global, Specific, Experiences, App, Decisions" at `W:28_editor_shell.js:12` | App · Global Scene · Specific Marker · [Detail Card] · Experiences · [Guide] · Decisions (`shell_body.html:48-54`); dispatch at `W:28_editor_shell.js:13` | A2 #10 |
| 2.3's "From" without W | W `W:21_tab_global.js:14` | A2 #171 |
| 2.4's W point styles at `W:21_tab_global.js:17-23` (the heading) | rows at `W:33_markers.js:220-263` | A2 §C |
| W's On-tap looks at `W:24_tab_app.js:482-484` (the section list) | rows at `:375-393` (layouts), `:429-438` (tags), `:446-449` (button groups) | A2 #127-#143 |
| W's Wall Life at `W:21_tab_global.js:30` only | rows at `W:22_wall_life_rows.js:10-83` | A2 #231-#294 |
| §5.1: B's Marker (locked) → 2.4 only | shape and icon → 2.4; the category table → 2.1 | A1 #14 |
| §5.3: Unity's Global Scene → "2.2-2.6" (never 2.1) | Category Symbols → 2.1 | A3 G6 |
| §5.3: Unity's Card Container → 4.1 | row by row: 4.1, 8.1, 3.1, 1.2, 1.5, 4.6 | A3 D3, D7, D11 |
| §5.3, §5.6: all of Default Media → 5.3 | the wall's own stock → 3.1; the framework's → 5.3 | A3 D37 |
| §5.3: Navigation → 4.6; Sections → 4.2 | Layout and Open one at a time → 4.1; Bar Groups, Families, Block Order → 4.2; the section style → 4.2 | A3 D13-D20 |
| §5.3: Marker Style → 3.3.3 | Category and Level → 3.3.1; the rest → 3.3.3 | A3 S8-S9 |
| 4.0's Unity column "none" | Unity has a Test sub-foldout per section and a Card Container Test | A3 B.5 |
| 4.5: Templates as a Detail Card foldout | drawn inside the Block Library foldout (`…DetailCard.cs:251-252`) | A3 C.1 |
| 4.6 "Contents sheet (planned)" | built (`B:card/controls.js:76-81`) | A1 #100 |
| B entries that no longer exist: Next card peek, 6 · Shared Content, Detail Card's 7 · Guide, 4.0's reference marker and Focus, the Top bar's Settings button | removed in B (`B:card/controls.js:27, 62`; `B:editor/texts.js:43`; `B:editor/guide-tab.js:109`); Next card peek kept for Unity (`…DetailCard.cs:82`) | A1 §A.6, A4 |
| §1.1 "media → the Library" | media → its home's Media; media looks → the Library | A5 S1 |
| 7.2 owns the guide's music | 7.1 Voice and guide (call 4; B draws it there) | A1 #138 |
| 2.7 owns "the measured alignment error" while §5.2 sent W's Wall fold to 3.1 | 3.1 Tracking (measured); 2.7 (simulated) | A2 #166 |
| 3.3.3's data includes `status_level_key` while 3.3.1 owns "status" | Condition in 3.3.1 only | A2 #266, A3 S13 |
| 1.5 owns "packs and the pack meter (P5.3)" while `PLAN:83` says "in the Library tab" | 5.5 Packs (D22); listed in §5.6 | A4 #54 |
| §1.5's "Duplicate exists for blocks (§8.11)", §6.0's "a block belongs to one page (§8.11)", 3.1's "photo poses (§8.5)", the hunt target's "(§8.1)", the route media's "(§8.14)": pointed at this file's §8 | EFFECTS §8.11, §8.5, §8.1, §8.14 | v2.1 (§10) |

---

## 10 · Verification (2026-11-17)

A second, independent check of version 2 with the developer's answers to D18-D28. The verifier did not write version 2.

### 10.1 · Method

1. **The decisions were applied first** (§6.0). The file was frozen as the baseline.
2. **Every test item was routed through §3 exactly as written**, question by question; the first yes gives the home. Each answer path was recorded (for example "Q0 split: file Q11 → 3.3.4; pick Q14 → 3.3.3"), then compared with §4 and §5. A1-A4 were routed by two separate readers who saw only the file and the audits, not this verifier's opinions.
   - A5's 80 items (A5 §B);
   - every item A1-A4 marked not OK (54 + 88 + 76 + 64 = 282);
   - A6's 15 points;
   - **20 new items** no audit tried, mostly cross-domain: a seasonal mascot outfit; a photosensitivity warning before a video; a printable QR poster; the haptic on a marker tap; a route's walking time; a Playful-only card edge; a video's audio description; quiet hours on one church wall; a "photo spot" with no card; the mascot's name per language; visitor photos on a card; a CJK font for Japanese; block order by visit length; "hide from the minimap" per POI; an opening-hours banner; a 3D model shared by two walls; a zone sound that fades with distance; a picture inside a quiz question; a children's mascot voice; Explore's order per theme.
3. **Verdicts:** **one landing** (and it agrees with the tables); **two-ways** (the literal text allows two nodes); **no node**; **disagrees** (the tree and the tables differ); **open** (waits for a decision).
4. **The structural checks** (§10.3) were run by hand and by script.
5. **Fixes were applied in two rounds.** After round 1, a fresh reader re-routed all 66 items that had failed against the fixed text. Round 2 fixed what that reader still found.

### 10.2 · Scores

| Source | Items | Before: one / two-ways / no node / disagrees | After round 1 (independent re-run) | After round 2 |
|---|---|---|---|---|
| A5 (80 items) | 80 | 75 / 5 / 0 / 0 | 79 one | 80 one |
| A1 not OK | 54 | 41 / 11 / 0 / 2 | 50 one | 54 one |
| A2 not OK | 88 | 76 / 10 / 0 / 2 | 84 one | 88 one |
| A3 not OK | 76 | 61 / 14 / 1 / 0 | 74 one | 76 one |
| A4 not OK | 64 | 52 / 10 / 0 / 2 | 59 one, 1 open | 63 one, 1 open (D29) |
| A6's points | 15 | 15 / 0 / 0 / 0 | 15 one | 15 one |
| New items | 20 | 11 / 9 / 0 / 0 | 18 one, 1 open | 19 one, 1 open (D30) |
| **Total** | **397** | **331 one (83 %)** / 59 / 1 / 6 | **379 one (95 %)**, 16 failing, 2 open | **395 one (99.5 %)**, 2 open |

The round-2 figure is the verifier's own re-routing of the 16 items against the fixed text. A third independent run was not made.

Four items still need one fact before they route, as A5 warned: A5 21, 22 and 36 (the wall count; whether the item was moved), and the "photo spot" (does it show as a marker?). With the fact, each has one home.

### 10.3 · Structural checks

| Check | Before | Fixed |
|---|---|---|
| Every node has "owns" and "never owns" | 4.0's Editor navigation and Unity chrome, 6.0, 7.0 and 5.5-5.7 had "--" | all filled (script check: none empty) |
| Each "never owns" names a sibling that really owns it | 3.3.7 sent media looks to 4.3; 3.3.6 said "the layout"; 1.1 and 2.1 both decided which categories are interests; 1.3 never placed the Mini player; 2.3 and 2.4 both owned the default label pick; 4.0's Unity chrome and 3.1 both held the wall mesh | each points at the real owner; script check: every "→ n.n" target exists |
| No thing claimed by two nodes | the above, plus: voice search (1.3 and 2.6); the Guide panel in dark (1.2's Panel owns it, G36, v2.3.7; 7.1 shows a reference); the Mini player (4.1, 4.6 and 1.3); the viewer's counter (4.6 and 5.2); a model's scale (5.2 and the placement); Names on the points (7.5 never owns, 7.6 owns, while Q2b says the feature's foldout) | one owner each |
| Role marks | 1.1 and 5.6 hold vocabularies but were [R] only; 7.0, 6.0, 5.5-5.7 had none | 1.1 and 5.6 [R] + [D] vocabulary; new nodes marked |
| Glossary: one meaning, no retired word | "theme" also named a route's subject; "layer" also named the visit length's text ("Card text layer"); "navigation bar" named both the app's bar of destinations and the card's section bar; "use" and "style" were retired yet used; "Trigger now" kept the retired "Trigger"; the "Status block" kept the retired "Status" | **topics** for routes; **Story length**; **Action bar** vs **Navigation bar**; "use" and "style" keep only stated meanings; **Play now**; the Status block noted for renaming (§10.4) |
| Exceptions and views agree with the tree | E3 ("a wall may be quieter") had no route; E7 left out audiences and visit lengths; Q14 said "every wall → App" with no App node named | Q14's tie-break states E3; E7 lists 1.1; Q14's App and Library rows name their nodes |
| Tree at the top, per-tab tables, inventory agree | the decisions' nodes (D18-D28) were PROPOSED in all three | aligned; no PROPOSED or pending mark left |
| Internal references | §8.1, §8.5, §8.11 and §8.14 pointed at this file's §8 (they mean EFFECTS §8); §5.2's "(§1.6)" for json boxes cited a rule §1.6 does not have | fixed (§9.1, last row) |
| Tab order | App · Marker Config · Places · Detail Card · Library · Experiences · Guide · Languages & Terms in §0, §1.4 and §4 | correct |

### 10.4 · What the fixes changed (all clarifications, sharper boundaries, tie-breaks, or rows inside existing nodes)

| Area | Change |
|---|---|
| Q1 | Editor machinery (build gates, importers, generators) goes on to Q2a; an editable number is routed on (policy 1.5, a wall's lower value 3.1, a game's rule Q13) |
| Q2 | the json boxes are Editor navigation; visitor stand-ins: read by several tabs → the profile bar (Screen reader moves there; v2.2: the scope bar's preview group), by one tab's tests → that Test node; a demo stays on the foldout it opens from; imports and exports for one thing sit on its row; split or dissolved Unity sections' Test sub-foldouts have a stated home; Card Container › Test → 4.0 |
| Q6 | a place's name, summary and keywords → 3.3.1; a question's answers, hints and explanation → 3.3.8; a route stop's line → 6.1; a mascot line on an onboarding page → 1.3; rule 4 beats rule 2 |
| Q7 | bullets ordered (most specific wins); the guide's parts mapped to 7.1, 7.2 or 7.4; the Mini player → 4.1; presentation pieces of a viewer go to Q8 |
| Q8 | 4.3 versus 4.4 split; closed options that are media presentation → 5.2; an instance's value → 3.3.7 / 3.3.3; a level's model layer is media (5.2); seasonal mascot looks 7.1 |
| Q9, Q11 | a media item's own sprites are configuration, not look assets; a wall's fonts join 1.2; tracking photos and the wall mesh are not media; visitor content is never media (1.5 moderates it) |
| Q12 | screen-edge guests; media inside a marker; a kind's default placement; a link's placement; sound radius; which Places node a position goes to |
| Q13 | the tour's mini-games are not Experiences (7.3); a Collection's pieces are its Media |
| Q14 | App and Library rows name their nodes; the Places tree owns the order; E3 quieter overrides in 3.1; domains with no App node start from the framework (E4); zoom; a block kind's media defaults → 5.2 and source choices → configuration; account-wide authoring → 5.7 (E6); sound picks per moment; facts about a place include "takes part in search, minimap, pointers" |
| §2.2 | placement, link, "why" test and sources sharpened |
| Tables | 1.1, 1.2, 1.3, 1.4, 1.5, 2.2, 2.3, 2.4, 2.6, 3.1, 3.2, 3.3.1, 3.3.6-3.3.9, 4.3, 4.6, 5.2, 5.6, 5.7, 6.2, 7.1, 7.2, 7.4-7.6 and 0 · Editor tools: rows and never-owns aligned with the above |
| Moves of v2 choices (not developer decisions) | Names on the points 7.6 → 7.5 (a LAB row, Q2b); Screen reader stand-in 7.6 → the profile bar (v2.2: the scope bar); Place in AR's "size" left 4.3 (real size 3.3.4, scale = placement); a model look's "scale" left 5.2 (placement) |

### 10.5 · What remains open

- **D29** and **D30**: both answered (§6.0). Their two waiting items now land: A4 #78 → 5.6's "On every wall" group (D29); the Playful card edge → 4.4 (D30; §3.1 example 31). See §10.6.
- **Doubts the verifier could not settle from the file:**
  - the Status block's on-screen name (the glossary retires "Status"; the block may show more than the condition);
  - whether the profile bar should gain a Screen reader stand-in (it is a visible Lab control). v2.2 keeps it in the scope bar's preview group; the study's bar (§7.1) does not list it (§10.6);
  - that providers, caps and spend are account-wide (A4 suggests so; not checked in code);
  - the guesses §9 already lists (Undo grain, the wall's general Sources, reactions per POI).
- **Not re-read:** the code and the mock v3 (as §9); line citations come from the audits.

### 10.6 · Version 2.2 re-check: the scope bar (2026-11-17)

**Method.** The scope bar's changes were applied first (§1.1, §1.4, §1.6, §2.3, §3, §4, §5, §6.0). Then every item those changes touch was re-routed through §3 as written, by the editor of v2.2 (not an independent reader), and compared with §4 and §5. Q0 splits count as one item when each part lands on one node.

**Result: 61 items re-routed; 61 land on exactly one node.** 9 land on a different node than in v2.1 (▲: A1 #62, #63; three of W's Visitors columns; A2 #306; A5 #40; A4 #60; example 11). 2 that waited on D29-D30 now land. The ▲ in the A1 #116-#118 row marks fields inside those items that moved; the items themselves stay in 1.1. Not an independent run: a fresh reader should repeat it before builders rely on it.

| Items | Route | Node |
|---|---|---|
| A1 #2; A2 #5-#9 (B's and W's profile bar: Look, Mode, Audience, Time, Text) | Q2a | 0 · Editor tools › the scope bar (Text: its preview group) |
| A1 #181 (Screen reader stand-in) | Q2a | the scope bar's preview group |
| A1 #116-#118 (Profiles, the audience and time tables) | Q14, vocabularies (E7) | 1.1, the definition columns; B's per-audience `guidancePreset`, `character`, `mascotLife` → 7.4, 7.1 own values ▲ |
| A1 #119 (Who's exploring) | Q0: the choices Q14; the page Q4 | 1.1; 1.3 Onboarding |
| A1 #62, #63 (B's Audiences: words per audience, Hidden) | Q6 rule 3; Q14 "a value for one audience" | 3.3.7 / 3.3.8 (words, Shown) ▲; 3.3.9 lists them (V12) |
| A1 #121, #122; A3 D3, T2 (the theme's knobs, Default Mode, depth and motion) | Q14 app-or-wall | 1.2 (Premium and Playful are the theme's own values); a wall's value: 3.1 Theme, slot by slot |
| A1 #125 (Free colours) | Q2b | 1.2, LAB row, scoped by the bar |
| A2 #24-#28 (W's Visitors columns) | Q14 | Shown as, Look: 1.1. Children's text: dropped (own values replace it) ▲. Azu the mascot: 7.4 ▲. Games first: 1.3 Explore menu ▲ |
| A2 #29 (Coach line per audience) | Q6 rule 4 | 7.4 |
| A2 #31-#37 (W's Time rows) | Q14, vocabularies | 1.1 |
| A2 #45 (a theme dresses every marker) | Q8 | 2.4, Playful's own value of the default pick |
| A2 #80 (Playful-only experience icon) | Q13 | 6.x, the icon field (varies by theme) |
| A2 #82, #119; A2 #147; A4 #32, #33 (screen words, Coming soon words and UI words per audience) | Q6 rule 2 | each part's Aa (1.3, 2.6, 4.6), Family's own value |
| A2 #306 (W's stories by visit length and for children); A5 #40 (kids' story text) | Q6 rule 3 | 3.3.7, the Story block's own values ▲ (v2.1: 3.3.9) |
| A4 #34 (the album, on per theme) | Q7 one screen | 1.3 Album (a declared option that varies by theme) |
| A4 #60 (Try again, Family only) | Q14 "a value for one audience" → Q1 sub-rule (a kind's default) | 4.3 ▲ (v2.1: 1.1) |
| A4 #72, #95 ("Visit length" and "Theme" as words) | glossary | §2.3 (the bar says Theme, Visit length) |
| A4 #78 (a partner several walls share) | Q14, vocabularies; D29 | 5.6, "On every wall" group (was open) |
| A5 #1 (a new audience) | Q14 | 1.1 |
| A5 #13 (loops cap), edited on Playful; §3.1 example 33 | Q1 → 1.5 | 1.5, "Same for every theme" |
| A5 #21 (the wall's default On-tap layout) | Q14 app-or-wall | 2.4 (varies by theme and audience); the app default 1.3 |
| A5 #22 (this wall's theme and mode) | Q14 app-or-wall | 1.2; 3.1 Theme, slot by slot |
| §3.1 examples 10 (text size), 16 (Story in PT), 28 (coach mark) | Q4; Q6 rule 3; Q6 rule 4 | `P` + 1.3; 3.3.7 PT box; 7.4 |
| §3.1 example 11 (a 3D look for kids) | Q8; Q14 "a value for one audience" | 5.2, the look and its Family pick ▲ (v2.1: the pick in 1.1) |
| v2.1's new items: a Playful-only card edge; the mascot's name per language; a children's mascot voice; Explore's order per theme; block order by visit length | Q8; Q6 rule 1; Q14; Q7; Q0 | 4.4 (was open, D30); 7.1 (a language peer); 7.1, Family's own value (guess: the voice set declares audience); 1.3 Explore menu ("Same for every theme" unless declared); 4.2 block order (does not vary) + each block's Shown in 3.3.7 |
| New in v2.2: a tour step skipped on Quick; a Story block hidden for Family on Quick (§3.1 example 32); the On-tap "Open the card" word for Family, in PT | Q6 rule 4 / Q14; Q14; Q6 rule 2 | 3.3.8 the step's Shown ▲ (was its Time); 3.3.7 Shown, combined slot; 1.3 On tap's Aa (Family's own value, the PT peer box) |

**What broke, and the fixes:**

| Check | Found after applying the rule | Fixed |
|---|---|---|
| One home | 1.1 owned "each audience's named picks" while §1.4 stores every own value on its field; 3.3.9 owned a place's words per audience and visit length while 3.3.7 "never owned" them; B's `hidden` per audience and a step's `len` were a second home for "which blocks show" | 1.1 keeps only the definitions (and V8, V11); 3.3.7 and 3.3.8 own the words and **Shown**; 3.3.9 is a view (V12) |
| Never-owns names the real owner | 1.2 sent "an audience's picks" to 1.1; 3.3.7 sent "what each audience reads" to 3.3.9; 7.6 and the inventory sent the Screen reader stand-in to "the profile bar" | each points at the field's home, 3.3.9 (review only) or the scope bar; script check: every "→ n.n" target exists |
| No thing claimed twice | the preview bar's phone language and phone Reduce Motion against the scope bar's Language and Motion | one value each; the scope bar sets it, the preview bar shows it |
| Glossary | "layer" (marker layers only) against the study's "layer options"; "override" against "own value"; "Check" against the Texts check and Knowledge Check; "All" against "App default"; "profile bar" and the bar's "Look" / "Time" | layer options are doc and code words only; own value ≠ declared override; Check named apart; All is a profile slot at every level; scope bar, Theme, Visit length |
| Views | V8 was [R] (it listed picks 1.1 stored); §1.6 rule 4 had no place for a wall-wide view; Q3 did not name the new views | V8 is a view again; V9-V12 added; V10's exception stated; Q3 names them |
| Markdown | a pipe inside code in two table rows (the storage keys) | escaped; script check: every table row has its header's column count |

**Left open by the re-check (does not fit the study as written):**
- The study's bar (§7.1) has no Screen reader stand-in; v2.1 had moved it into the bar. Kept in the preview group.
- W's "Children's text" switch is dropped; the study does not mention it.
- An experience's icon (6.1, 6.2) is neither a default-look pick nor a component option in the study's §6.1 table; v2.2 lets it vary by theme as W does.
- 4.4's "default card-effect picks" are new rows (D30); whether the cards' default edge is distinct from 4.2's section divider pick needs the builder's check.
- B's audience fields `guidancePreset`, `character`, `mascotLife` are mapped by name only (7.4, 7.1).

### 10.7 · Version 2.2.1 re-check: an independent reader (2026-11-17)

**Method.**
1. The reader did not write v2.2 and saw only this file, the study (`research/PROFILE_CONTEXT_EDITING.md` v2 §6-§7) and, to settle three meanings, B's code (`B:core/profile.js:21-66`, `B:audiences/audiences.js`, `B:services/motion.js:1-15`, `B:guidance/editor.js:1074`) and W's profile rows (`W:34_profiles.js:318-340`).
2. **40 new items** that touch the scope bar were written, each a realistic thing to add, and routed through §3 exactly as written (the first yes gives the home), then compared with §1.4's "may vary by" table and the node rows of §4. **One landing** means one node and one slot rule; a Q0 split counts as one when each part lands once. A route that lands on one node but where the author's wish is refused by a rule (a Playful-only word) still counts as one landing.
3. **The 9 items §10.6 marked ▲** were re-routed the same way.
4. **The structural checks** were run by hand and by script (every "→ n.n" target).
5. The fixes were applied, then all 49 items were routed again against the fixed text by the same reader (not a third reader).
6. **The organisation mock's builder's 12 questions** were answered in the file where they are clarifications; two are decisions.

**The 40 items**

| # | Item | Route (§3 as written) | v2.2 | v2.2.1 node |
|---|---|---|---|---|
| 1 | Playful's accent for chips | Q8 token / closed choice | one | 1.2, Playful's own value |
| 2 | A shadow under the sheet, in dark mode only | Q8 token | **two-ways**: §1.4 said Mode peers are "colours", the table said every token | 1.2, the token's dark box |
| 3 | Family's words for On tap's "Open the card" | Q6 rule 2 | one | 1.3 On tap's Aa, Family's own value |
| 4 | The Paço's Gallery block hidden on Quick | Q14, a value for one profile | one | 3.3.7, the block's Shown, Quick |
| 5 | The no-results message in PT | Q6 rule 2 → Q7 finding part | one | 2.6's Aa, the PT box |
| 6 | The mascot's liveliness for Family | Q14, the mascot | **two-ways**: 7.1 and 7.3 both owned "liveliness" | 7.1 (7.3's is the games' own Liveliness) |
| 7 | Playful's default card edge | Q8 | one | 4.4's default edge pick, Playful |
| 8 | Belém: Playful's accent Gold, over the app's Playful value | Q14 app or wall | one | 3.1 Theme, Playful's slot ("Overridden · Reset") |
| 9 | Showcase moments at once, edited with the bar on Family | Q1 → 1.5 | one | 1.5, "Same for every audience" |
| 10 | A Playful-only icon for the Kings' walk route | Q13 | **disagrees**: 6.1 said it varies by theme, the table had no row | 6.1 (row added) |
| 11 | Every Knowledge Check gives Family a hint after one wrong answer | Q14, a block kind's defaults | one | 4.3, Family's own value |
| 12 | Point · Classic's outline thicker in Playful | Q8, D-S5 | one | 2.4: a new named look, and 2.4's default point pick for Playful names it |
| 13 | The preview bar's phone language | Q2a | **two-ways**: the preview bar "owned" it, the scope bar "sets" it | 0 · Editor tools › the scope bar's Language |
| 14 | A Screen reader stand-in | Q2a | one | the scope bar's preview group |
| 15 | Family's Guidance level | Q14, the mascot | one | 7.4, Family |
| 16 | A tour step told only on Deep | Q6 rule 4 / Q14 | one | 3.3.8, the step's Shown (base Off, Deep On) |
| 17 | Playful's tag at rest as a bubble, on a wall whose levels pick their tag look | Q8 | **two-ways**: 2.4's default pick or each level's pick (2.2); the table named only 2.4 | 2.3 (the look) + 2.4's Playful pick, which reaches every level slot by slot (§1.1) |
| 18 | A dark version of a POI's picture | Q11 | one | 3.3.4, the record's dark box |
| 19 | The tint colour the Editor takes for Playful | Q2a | one | the scope bar |
| 20 | Family starts on Quick | Q14, vocabularies | one (the column was missing) | 1.1 (column added) |
| 21 | Ornaments: Stickers for Family, Off for Expert (B's audience field) | none fits | **no node** | 4.4 Ornaments (guess) |
| 22 | Expert's roundness Sharp | Q14 app or wall | one | 1.2, Expert's own value |
| 23 | "Let's play!" on Start, for Playful only | Q6 rule 2 | one | 1.3 Start's Aa; "Same for every theme" (D-S4): the toast says so; Family's words are the way |
| 24 | Explore lists games first for Family | Q7 one screen | one | 1.3 Explore menu's order, Family |
| 25 | The tour's own intro line, shorter on Quick | Q6 rule 4 | one | 7.2, Quick's own value |
| 26 | A "Deep dive" row on the card, shown only on Deep | Q14 | **two-ways**: 1.1's Deep-dive block or the part's Shown | 1.1 (interim tie-break; D31). **v2.2.2:** 4.6, the Deep dive row's Shown, Deep (§10.8) |
| 27 | At most 2 pointers on Quick | Q14 | **two-ways**: 1.1's Pointers at most or 1.3's How many with Quick's own value | 1.1 (interim; D31). **v2.2.2:** 1.3 Pointing's How many, Quick (§10.8) |
| 28 | Only the top levels' POIs at rest on Quick | Q14 | **two-ways**: 1.1's POIs at rest or an own value on 2.2 / 2.5 | 1.1 (interim; D31). **v2.2.2:** 2.2, each level's Shown at rest, Quick (§10.8) |
| 29 | A Playful seasonal mascot outfit | Q8 | one | 7.1: the seasonal look, and the mascot's default look pick for Playful |
| 30 | A children's voice for Family | Q14, the mascot | one | 7.1 (guess at the declaration) |
| 31 | The `tags` colour role, different in Playful and in dark | Q8 token | one | 1.2: Playful's own value holding {light, dark} |
| 32 | This wall's motion level Calm for Family | Q14 app or wall | **two-ways**: "Motion level" named both the author's level (1.2, 3.1) and the visitor's setting (glossary, the bar's preview tab) | 3.1 Theme, Family's slot |
| 33 | The Family audience's name in PT ("Família") | Q6 rule 1 | **disagrees**: the table said definitions vary by no language | 1.1, its PT box (row added) |
| 34 | Playful's default gallery look in a card | Q8 | one | 5.2's default pick, Playful |
| 35 | Playful's card sheet top band | Q8 | one | 4.1's default pick, Playful |
| 36 | A doodle divider between sections in Playful | Q8 | **two-ways**: 4.2's section style divider or 4.4's "default divider" | 4.2's section style, Playful |
| 37 | Family's wording of a Paço quiz question | Q6 rule 4 | one | 3.3.8 Questions, Family's own value |
| 38 | The Album only in Playful | Q7 one screen | one | 1.3 Album, Playful |
| 39 | This wall opens in Dark for Family only | Q14 app or wall | **disagrees**: 1.2 said every closed choice varies by audience, its list includes mode; the table left mode out | 3.1 Theme; the mode pick varies by nothing ("Same for every audience") |
| 40 | The Torre's marker pick, different in Playful | Q8 → the POI's pick | **disagrees**: §1.1 said slot by slot holds for a POI, the table listed only default picks | 3.3.3, Playful's own value |

**The 9 items v2.2 moved** (▲ in §10.6), re-routed: A1 #62 → 3.3.7 / 3.3.8 words; A1 #63 → 3.3.7 Shown; W's Children's text → dropped; Azu the mascot → 7.4; Games first → 1.3 Explore; A2 #306 → 3.3.7; A5 #40 → 3.3.7; A4 #60 → 4.3; example 11 → 5.2 (the look and Family's pick). **9 of 9** land where §10.6 says, before and after the fixes.

**Score**

| Set | Items | v2.2 as written: one landing | After the v2.2.1 fixes |
|---|---|---|---|
| New scope-bar items | 40 | **26 (65 %)**: 9 two-ways, 4 disagree, 1 no node | **40 (100 %)**; 3 of them (26-28) by an interim tie-break that D31 may move (D31 answered: they moved in v2.2.2 and each still lands once, §10.8) |
| §10.6's moved items | 9 | 9 | 9 |
| **Total** | **49** | **35 (71 %)** | **49 (100 %)** |

The after-score is this reader's own re-routing of the fixed text, not a third reader's.

**Structural checks**

| Check | Found | Fixed |
|---|---|---|
| No node claims what another owns | the preview bar "owned" the phone language and Reduce Motion that the scope bar sets; 7.1 and 7.3 both owned "liveliness" (B has two fields: the mascot's, and the tour games' "As the mascot / Calm"); 4.4 owned "the default divider" while 4.2's section style picks the divider; 1.1's visit-length columns and the fields' own values both decide pointers, POIs at rest and the deep-dive row | the preview bar shows them, never owns; 7.3 names "the games' own Liveliness"; 4.4's defaults are the card's edge and light, and Q8 says which card pick is which; 1.1's columns stay by a tie-break, D31 asks (v2.2.2: D31 answered; the columns moved onto their fields) |
| Every "→ n.n" target exists | script: 53 distinct targets, all exist | -- |
| Glossary, no collision | **layer**: only the doc and code word for the option family, as stated; **theme**: which theme a wall opens in was listed as a closed choice that varies by theme and audience; **look**: "Wall Life presets", "time-of-day presets" kept the retired "Preset"; **audience**: no row at all; **preset**: as for look; also **Motion level** named the visitor's setting in the glossary and the author's level in 1.2 and 3.1 (B's code: the author's, `B:services/motion.js:4`); **level**: D-S3 rule 3 called app, wall and POI "levels" | theme and mode picks vary by nothing (§1.4); Wall Life looks, time-of-day looks; an Audience row; Motion level (author), Reduce Motion (visitor; the bar's tab "Motion"), Under Reduce Motion (Fades / Cuts); a Level row, and rule 3 says "owners" |
| §1.4's table against D-S4, D-S5 and the nodes | D-S4 (no theme words) and D-S5 (no look values) agree. Against the nodes: 4.2's section style picks, B's Ornaments, an experience's icon, a level's or POI's pick, a definition's words in each language, and the theme and mode picks were missing or wrong; the component-options row read as "every option varies by both" | rows added or corrected; one sentence says a row is the most a family may declare, each field declares its subset |
| Nothing says audiences hold picks in 1.1 | Q14's table still said "audiences, visit lengths and their picks 1.1"; 1.1's data column did not move B's `roundness`, `density`, `ornaments` | both fixed |
| Q6 and Q8 against §1.4 | Q6 agrees (words by language, audience, visit length; never by theme). Q8 said "varies by theme" only and left out 4.2 and the owners' picks | Q8 says theme and audience, adds 4.2, the owners' picks and the card-pick tie-break |

**The organisation mock's builder's 12 questions**

| # | Question | Answer | Where |
|---|---|---|---|
| 1 | Use for all only reachable on a new own value? | **Clarified:** the Own mark's ↺ opens a small menu, Back to All's · Use for all, besides the toast and the views. (Applied as a clarification of where an accepted action is offered; the developer may veto.) | §1.4 "↺ and Use for all" |
| 2 | Conflicts only where two own values both match? | **Confirmed**, and named: two own values naming the same number of options (Family's and Quick's; also Playful's and Family's on a pick that declares both). A combined value removes it. | §1.4 "Conflict" |
| 3 | Does "Playful 2" count 2.4's marker default? | **Confirmed:** every own value naming the profile, at every owner the wall reads; a combined value counts in each tab. | §1.4 "Counts" |
| 4 | Default-look picks vary by theme and audience? | **Confirmed** (study §6.1, D-S5); a component option declares its own subset. | §1.4 table; Q8 |
| 5 | PT under Family: copy EN or leave it empty? | **Leave it empty:** it shows the base's EN in grey; resolution is box by box (the most specific slot with that box filled wins, then the language chain). | §1.4 "Which own value wins" (4), "A word's own value" |
| 6 | Check fires when the base is only translated? | **No:** `basedOn` per peer box (guess at the shape); adding the base's PT flags only own values with a PT box. | §1.4 "A word's own value" |
| 7 | Expert values: Expert alone, or Expert + Deep? | **Expert alone**; the lock is a profile fact, not a slot. Expert's own value beats Deep's (rule 2, with a Conflict mark). | §1.4 "Expert's locked visit length" |
| 8 | Use for all on Family + Quick? | **Everyone** (the base); the single own values stay and the toast names them. | §1.4 "↺ and Use for all" |
| 9 | A wall that opens in Playful: what do All and Premium mean? Are its Theme rows unscoped? | All is still the base and Premium still Premium's own values; the phone on All shows the base, with "this wall opens in Playful" beside All. The wall's theme and mode picks vary by nothing; its other closed choices vary by theme and audience. | §1.4 "The phone shows", "The wall's own theme and mode"; 1.2 |
| 10 | Tint for Language? | **As written, yes:** every off-All edit tab tints, Language included. | §1.4 "The tint" |
| 11 | "Same for every mode" on every field? | **Decision D-S7** (below; answered 2026-11-18: B, no per-field mark on Language and Mode). | §1.4 "The peer tabs mark nothing per field" (v2.2.2) |
| 12 | Move up from the Torre's card showing the Paço's 3D viewer; routes: no offer? | **Confirmed:** the Torre is a second place, so the home offers Move up (to a zone holding both, or the wall); a route page is a reader and offers nothing (§1.1, §1.5). | -- |

**What the fixes changed** (all clarifications, sharper boundaries, tie-breaks or rows inside existing nodes): §1.1 (owners' picks keep the declaration; levels in the chain); §1.4 (Mode peers are every token a mode may change; the phone on Theme All; combined slots also on picks that declare theme and audience ("Playful + Family"), which v2.2's text denied against its own table; Use for all's places and the combined case; rule 3 "owners"; rule 4 box by box; Conflict, Counts, Expert, a word's own value, the wall's own theme and mode, the tint; the table: tokens listed, theme and mode picks, 4.2, owners' picks, component subsets, an experience's icon, a definition's words); §2.3 (Look/preset, Time of day, Audience, Motion level, Reduce Motion, Under Reduce Motion, Level, peer row); Q2a (phone and network stand-ins → the preview bar; the preview bar shows, the scope bar sets); Q8 (theme and audience, 4.2, owners, which card pick); Q14 (the App row; the visit-length tie-break); 0 · Editor tools (the scope bar's Motion and tint; the preview bar's never-owns); 1.1 (the start visit length; B's `roundness`, `density`, `ornaments`); 1.2 (theme and mode picks); 4.2; 4.4 (edge and light; Ornaments); 5.2 (looks, not presets); 7.3 (the games' Liveliness); §5.1 (B's audience table).

**Decisions**

**D31 · What a visit length decides: 1.1's columns, or own values on the fields?**
**Answered 2026-11-18: A, widened** (Story length moves too; 1.1 keeps Shown as and About minutes). Applied in v2.2.2 (§6.0, §10.8).
**The feature:** each visit length (Quick, Classic, Deep) has columns in App › Profiles that change other features: POIs at rest (which marker levels show), Story length, Deep-dive block (a "Deep dive" row on the card), Pointers at most (a cap on 1.3's pointers), Longest tour (Explore leaves out longer tours). The scope bar can now hold Quick's own value on any field, so "2 pointers on Quick" could be written in two places. Today's interim rule (Q14) keeps the columns and forbids the second copy.
**Question:** where does a visit length's effect on another feature live?
- **A (Recommended):** keep in 1.1 only what defines the visit length (Shown as, About minutes, Story length as the share of the story, the audience's start visit length); move each behaviour column onto its feature as an own value that varies by visit length: Pointers at most → 1.3 Pointing's How many (DC42's "the smaller wins" goes away); POIs at rest → each level's "shown at rest" (2.2); Longest tour → 1.3 Explore; Deep-dive block → that row's Shown (4.6). **Why:** one home, as §1.4 says ("never in the option's node"); V11 lists them all; the author edits a feature where it is drawn.
- **B:** keep every column in 1.1 as today; only new behaviours become own values. Two patterns for one idea.
- **C:** decide when the Lab builds V11 (What a visit length changes).

**D-S7 · The "Same for every …" mark on the peer tabs (Mode, Language)**
**Answered 2026-11-18: B.** Applied in v2.2.2 (§6.0; §1.4 "The peer tabs mark nothing per field").
**The feature:** with the bar on Dark, only the theme's tokens and a picture's dark version can change; on PT, only words. As written, every other field shows "Same for every mode" (or language), which is most of the Editor, and each edit there shows the toast "Saved for both modes".
**Question:** how do the peer tabs mark fields they cannot change?
- **A:** as written: every such field shows the tag.
- **B (Recommended):** on Mode and Language, fields that do not declare that option carry no tag; the Editing line says it once ("Dark changes only colours and dark pictures; other edits apply to both modes"); the toast still appears on such an edit. Theme, Audience and Visit length keep the per-field tag, where a fork is the real risk. **Why:** the tag is noise when almost every field has it, and the line and toast keep the safety.
- **C:** on Mode and Language, fields that do not declare that option are read only, like View only. Safest, but a translator could not fix a number without going back to All.

**Still open**
- ~~D31 and D-S7, above~~: both answered 2026-11-18 (§6.0), applied in v2.2.2.
- Guesses this re-check added: B's Ornaments in 4.4; the experience icon's declaration (from W); `basedOn` per box; the children's voice declaration (from v2.2).
- A look's value edited with the bar on Playful saves for every theme (D-S5) and the toast says so. Offering "Save as a new look…" beside that tag would be the D-S5 route in one click; not applied, because it is new behaviour.
- A quiz question shown only to Family: questions declare audience words but no Shown; not applied.
- §10.6's open items: the experience icon now has its row; the 4.2 / 4.4 divider is settled (Q8); the Screen reader stand-in stays in the preview group.
- The after-score was not re-run by a third reader.

### 10.8 · Version 2.2.2: D31 and D-S7 applied (2026-11-18)

**Method.** The two answers were applied first (§6.0; §1.2, §1.4, §1.6, §2.3, Q14, §3.1, §4.0, the nodes 1.1, 1.3, 2.2, 2.5, 3.3.9, 4.3, 4.6, 7.2, §5.1, §5.2, §5.6, §5.7). Then the three items §10.7 routed by D31's interim tie-break were routed again through §3 as written, by the editor of v2.2.2 (not an independent reader), and compared with §1.4's "may vary by" table and the node rows.

| # (§10.7) | Item | Route (§3 as written in v2.2.2) | Node | Lands once? |
|---|---|---|---|---|
| 26 | A "Deep dive" row on the card, shown only on Deep | Q7: a part used only in cards → a control, 4.6 (the Deep dive row); the value for Deep: Q14 "a value for one … visit length" → the same field's Shown, with the bar on Deep | **4.6**, the Deep dive row's Shown (base Off, Deep's own value On) | **Yes.** 1.1 never owns it (→ 4.6); 3.3.7 owns the Shown of a place's blocks and rows, and 4.6 says the Deep dive row is not a block a place adds |
| 27 | At most 2 pointers on Quick | Q7 one screen: Pointing is the Main AR screen's (1.3); Q14's D31 bullet names the same field | **1.3**, Pointing's How many, Quick's own value 2 | **Yes.** 1.1 never owns the cap (→ 1.3); DC42 is settled with one cap; no "smaller wins" rule is left |
| 28 | Only the top levels' POIs at rest on Quick | Q8's first test: a level is a vocabulary row, not a look → Q14: every marker of the wall → Marker Config; Q14's D31 bullet → each level's Shown at rest | **2.2**, each lower level's Shown at rest, Quick's own value Off | **Yes.** 1.1 never owns it (→ 2.2); 2.5 never owns it (→ 2.2); 3.3.1's "takes part in" is a per-POI fact, not a visit length's |

**Result: 3 of 3 land on exactly one node**, now by the rule rather than by an interim tie-break. Each is an own value of a visit length on its feature's field, so V11 lists it and the bar's "Quick N" count includes it.

**Other items D31 touches**, checked the same way: W's Time rows (A2 #31-#37: Shown as and About → 1.1; the five behaviour rows → 2.2, 4.3, 4.6, 1.3, 1.3); B's Time table (A1 #116-#118: `minutes` → 1.1; `shortTour`, `deepDive` → the steps' Shown in 3.3.8 and 7.2's Tell me more, a Q0 split whose parts each land once); A2 #306 and A5 #40 (still 3.3.7; the share a visit length shows is now 4.3's Story length, not 1.1's); §3.1 example 34 (1.3). All land once.

**D-S7 moves no item:** it changes a mark, not a home. The items that edit on a peer tab (§10.7 #2, #5, #13, #18, #31; §3.1 examples 16 and 35) land where they did; on Language and Mode a field that does not declare the option shows no tag, the Editing line says it once, and the toast still warns on an edit that changes everyone.

**Structural checks:** every new "→ n.n" target exists (1.3, 2.2, 3.3.8, 4.3, 4.6, 7.2); no node other than its field's home claims Shown at rest, Story length, the Deep dive row, Pointing's How many or Longest tour (1.1, 2.5 and 3.3.9 name them as never owned); the "may vary by" table has one new row (visit length only) and the definitions row names what 1.1 keeps.

**Left open:**
- **Story length** is a new field on 4.3's Story block (W's "Card text" options: one line, the main story, main and extras); how it works beside a place's own Quick text (it applies only where no own version is written) is this index's reading, for the builder to check.
- **Shown at rest** is per level (D31's A named "each level's 'shown at rest'"); W's one select (top 1, top 2, every level) becomes one own value per lower level, so "Quick N" counts each.
- **The Deep dive row's** contents (W: sources, dates and more stories) are not defined; they may read the place's Sources block (3.3.7). Not applied.
- Not re-run by an independent reader.
