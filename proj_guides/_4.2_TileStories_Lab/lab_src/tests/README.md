# The Lab's tests, by feature

What each test file in this folder checks, by the modules it covers. How to run them, the tiers and the guarded runner:
`../README.md` ("Prove it", "Levels"). Each module's test files: the last column of `../PROTOTYPE_STRUCTURE.md`'s module table.

- *The sheet and the card's chrome* (`phone/sheet`, `phone/grabber`, `phone/redraw`, `card/chrome-pinned`, `card/locate`):
  `tests/test8f.js` checks the sheet's gestures, the pinned close and settings, the demo card's X, and that a change moves no
  frame.
- *The demo card and the hints* (`card/demo-card`, `card/hints`): `tests/test8g.js` checks the demo's flow, each hint (its
  moment, Off, Reduce Motion, one at a time: through Guidance's scheduler), Card Controls > Hints as a view, and How to use the card.
- *Loading & states* (`card/states`): `tests/test8h.js` shows every state in every look, light and dark, and measures its
  words' contrast.
- *Audiences* (`audiences/audiences`): `tests/test8l.js` checks the overrides and their fallback, the review rule, the looks,
  the guide's length, Settings, the first card and the coverage. *Lenses* (`audiences/lenses`): `tests/test8m.js` checks the
  chips, what steps aside, the heading rule, the scroll that stays, the guide by lens and 3.3.10's links to each tagged thing's Topics row (a real click on the quiz's).
- *The guide:* the read-along (`guide/readalong`, `guide/voice`): `tests/test8i.js` checks the voice that loads late, each
  light style, the glide, Reduce Motion and the words' contrast. Focus (`guide/focus`): `tests/test8j.js` checks the
  spotlight, the zoom to each spot, Azu's arm, a scroll, Reduce Motion and drawing a spot. The guide as a person
  (`guide/person`): `tests/test8n.js` checks the page, the introduction, pause and resume of the voice, a failing voice, a quiz's
  wait (a step of Kind Quiz: its hint, a right answer mid-sentence celebrated and its After words, the asks again, then it moves on, no
  hand), a scroll and the placing. The Guide Dock (`guide/dock`): `tests/test8o.js` checks the
  dock's heights, the bubble and the block's words, the talk button (a stand-in recogniser), the conversation, Classic and
  the words' contrast. The recorded voices and the Voice test (`guide/voice`, `guide/voice-test`): `tests/test8r.js` (needs
  two voice sets rendered by voicebench) checks the recorded playback, its word times, pause, mute, an unrendered line and
  the Voice test.
- *The mascot:* one source, the 3D models (the 2D sources were removed in call 93); where the 3D does not draw, every host shows
  the model's still. Its face and play (`mascot/face`, `mascot/play`): `tests/test8k.js` checks each gesture on Azu, the moods,
  the mouth (the model's mouth morphs' target), the blink, the moments and their limits, Calm and Solemn. The peek and the walk
  (`mascot/peek`, `mascot/walk`): `tests/test8q.js` (WebGL by SwiftShader) checks [peek] the rise from behind the told block with
  the live canvas in its box, [walk] the walk with the live canvas and its walk clip, its arrival, Ask about the view's walk (and
  Walks to the wall Off), Reduce Motion's cut, [editor] the rows and the Try's walk by a real click, [fallback] the still in the
  peek and the walker with the models blocked (a mutation: the walker and the peek left out of the hosts turns three checks red).
  The 3D Azu (`mascot/azu3d`): `tests/test8w.js` (WebGL by SwiftShader, needs the network for three.js) checks that no source is
  offered, the model's clips and morphs, its frame, each state's clip, the mouth, the blink, the peek, Reduce Motion, Import (the
  real GLB and a bare one) and, with no network, the Editor's line and the model's still in the guide. The models
  (`mascot/models`): `tests/test8x.js` (the same) presses each card of Model: the model swaps in with its seven clips, four morphs
  and front arm, is drawn and fits its frame, waves on Play a clip, opens its mouth on A; a model seen before comes from the
  cache; Import still replaces the chosen one (with a mutation: a swap that does nothing turns eight checks red; `CAP=<dir>`
  keeps a capture of each model in the guide). Size and character (`mascot/size`): `tests/test8z.js` presses Size and a
  Character (the model) per audience (a mutation: a character never applied). The real mouth (`mascot/mouth`): `tests/test9b.js`
  checks that a recorded Azure line follows its curves on the audio's clock (the model's Open morph), a live ElevenLabs answer
  opens by its loudness, a recorded set without curves from a file falls back to the letters (a mutation: a player that ignores
  the curves turns three checks red).
- *The world:* Ask about the view (`world/camera-ask`): `tests/test8p.js` checks the pill, the pins, the context, each
  suggestion (the route chip fills My list on the Lisbon wall, P10.7e), the hunt, moving the phone, the model's tools (its list_add
  offers places for My list) and a card opened from a pin. The test wall and the guide's
  button (`world/wall`, `world/guide-button`): `tests/test8s.js` checks the test wall, the pan and zoom, Azu's remarks and
  their taps, the button's rules and the rise to Full. The markers on the picture (`world/markers`): `tests/test8v.js`
  checks the markers at rest, after a real drag and a zoom, the Ribeira wall's points, the Wall button and the markers'
  scene in the console (with a mutation: markers left where they were turn it red).
- *Ask Azu, the live agent* (`agent/agent`, `agent/tools`, `agent/console`): `tests/test8t.js` checks the agent with a test
  double and with fetch faked for Gemini and the Claude API (no network): each policy, wrong ids, citations, the fallbacks,
  the wall, the Editor and the console; `tests/test8t_live.js [dir]` asks the real model with this computer's key (by hand
  only: it spends the quota). Its test scenes (`agent/scenes`): `tests/test8u.js` checks the trace, the names on the points,
  the remark that follows the camera and the test scenes with their checks; `tests/test8u_live.js [dir]` presses Run all
  scenes with the real model, then drags the wall and types a question, as the developer does by hand. The live answers'
  voice (`services/voice-live`): `tests/test9a.js` checks it with ElevenLabs faked (a real MP3, even letter times) and the Azure
  Speech SDK faked: the request, the audio as a live line, the words, the mouth on the voice's shapes, the tour's lines
  untouched, a refused key handing the answer on (a mutation: a mouth that ignores the voice turns two checks
  red). The order of sources (`services/voice`, `services/voice-live`): `tests/test9c.js` (ElevenLabs and Azure
  faked, no network) checks the default (recorded, then live, then the phone's voice), a recorded line from its file, a line the set
  lacks by the live voice with a key and by the phone's voice without, a refused key, the phone's voice chosen, Speaking now's words
  for each, pause / resume / mute / stop on a recorded, a live (also while it is being made) and a device line, the
  scroll-follow pause, and each answer once in the conversation (`MUTATE=1 node tests/test9c.js` breaks the order: 17 checks
  turn red). The guide's controls (`guide/dock`, `guide/controls`, `world/guide-button`, `editor/demo`, `guide/guide-scenes`):
  `tests/test9da.js` presses the controls as a finger does: Pause and Stop at Mini, Compact by a swipe and back by the ✦, the hide
  chevron, Stop's toast and its Continue the tour (step N of M) (the one offer; the step and the sentence), Ask first, Previous replaying the sentence; the ✦ and every item of
  its menu (on the card and on the wall), a tap on Azu (it plays; the menu or the hint only when asked), the hint at most once a visit,
  the label folding after 4 s; and the fixes (Azu 0 px over words,
  the mouth of a paused recorded line, the wall's answers in the one order). `MUTATE=1 node tests/test9da.js` makes the toast's Resume
  start the tour again from the start: the named checks turn red; a drag whose element has no box after 3 s fails one named check and the
  file goes on. `tests/test9dd.js` (about 140 s, its last two sections, split when the live 3D Azu took test9da past 300 s): the contrast of
  the guide's controls, light and dark (words 4.5:1, controls 3:1), the seven guide scenes and the mascot's four gesture scenes (the edge lean and its hop, the sit, celebrate, shrug) in Ask Azu's console pressed as the developer does. `tests/test9db.js`: its Editor rows' values on the phone; every
  row of the Guide tab and 6 · Audiences showing its demo (a press on each label, a change; `tests/test9dc.js` presses the second half of
  the labels, the same code with `HALF=2`), and the self-test failing a row without one.
- *The Guide tab and the guidance* (`editor/guide-tab`, `guidance/catalog`, `guidance/scheduler`, `guidance/service`,
  `guidance/present`, `guidance/editor`, `guidance/scenes`): `tests/test9e.js` checks the scheduler's `gdPick` alone on a fake clock (each
  gate and rule by itself, deterministic), then on the page with the visit's clock moved by hand: the opening once a visit (its look: 2
  lines, 7:1, 0 px over words, not under the ✦, light, dark and in Portuguese); Tap a marker 20 s after the opening and only once the
  phone has been still 1.2 s, never during a real drag on the wall, beside the nearest marker (Azu pointing, the ring 3:1 on the wall's
  picture), again after 25 s, at most 3 a visit, never after a card opens (this visit and the next, until Reset the visitor), never at
  the same time as Azu's remark; Mascot Off's plain bubble; Reduce Motion; no pill on the wall, Marker Config's link; the Guide tab's
  sections and every Guide row (90 rows and 15 foldouts); each Guidance row declaring its demo, one row pressed a foldout (an item's nested foldouts counted as the item's; call 108 a; the ×10 chip); Show next now and
  the visitor; the five scenes in Ask Azu's console. `MUTATE=1 node tests/test9e.js` makes the scheduler ignore Done when: the checks
  named [Done when] turn red. `tests/test9ea.js` runs its sections 10 and 11 (the Guide tab, 4 · Guidance's rows,
  defaults and demos; the same code, `PART=2`).
- *Guidance: the stage of the visit, the learning and the memory* (the same modules, `guide/tour`'s `tourStep.ended`, the `view.opened` of `world/guide-button` and `world/camera-ask`): `tests/test9f.js` checks each gate, limit and learning rule alone on `gdPick` with a fake clock (a touch in the last 0.8 s, the card's first 1.5 s, the dock at Full, a system state, quiet in a tour but Between steps, never over its own target; the pace, a tip at most every N s from the last one's start; no cap or gap of a kind; three ignored ×2, a dismissed App tip ×3, a dismissed Content item's group resting, Fewer like this); the stage and the score (the kinds' weights: the ratio of Expert · Classic, a straight line from the start to the end; Along the visit, freshness, fit, ties, deterministic); the learning and the memory on the page (Remember across visits Off, Leave for 31 min, Reset the visitor, each item's memory, the features used); two items (Ask about the view beside the ✦ and A tour of {point}: 2 lines, 7:1, 0 px over words, light, dark, Portuguese; spoken once the guide has been heard, its word lit; their taps); the bubble's tap, swipe and long press by the mouse; the 15-minute script (App first, then Content; at most 2 a minute at a pace of 30 s; none over a sentence); Why not now? word for word the scheduler's; every Editor row's demo with its ×10 chip, the read-backs and the Log; five scenes in Ask Azu's console. `MUTATE=1 node tests/test9f.js` makes the score ignore the stage of the visit (the kinds' weights and Along the visit at ×1): the checks named [the stage] turn red.
- *Guidance: Azu's remarks and the ✦ hint as items* (the same modules, `world/guide-button`'s `menu.opened`, `mascot/play`'s `mascot.poked`, `world/wall`'s link row): `tests/test9g.js` checks each rule of the two items alone on `gdPick` with a fake clock (Content › What's in view, one item a point of the wall: settled in the middle 1.2 s, never while panning, once a visit for each point, only its own point and only in the middle, the group's gap 7 s standing in for Content's, at most 12 a visit, the group's On, the 3 lines in turn and a point with a card's own, spoken as the kind; App › The wall › The ✦: after 4 pokes or 25 s idle, Lively only, never Solemn, once a visit, done when the ✦ menu opens, wherever the ✦ is, never both it and Ask about the view in the visit's first minute, the Editor's order); a remark keeps the pace after a tip, either way (from one start to the next), and the yield (pure and on the page); the remark's look (2 lines, 7:1, 0 px over words, light, dark, Portuguese), spoken with its word lit, its taps (a point with a card: its tour; any other: Ask about the view about it); The ✦ after 4 real clicks on Azu (not after 3, once a visit), after 25 s idle (a touch or the phone moving starts it again); Tap on Azu = Points to the ✦ at once (a pull, the tip showing gives way); the ✦ menu ending it for good, and a tap on its bubble opening the menu; no timer of their own; Ask › Ask about the view › Azu comments as a link row (its On / Off the group's, its button to What's in view); every row's demo with its ×10 chip, the read-backs; Why not now? and the Log naming each point's remark; the words and their owners; two scenes in Ask Azu's console. `MUTATE=1 node tests/test9g.js` makes the scheduler ignore the pace for the remarks: the checks named [pace] turn red.
- *Guidance: the card's cues and How to use the card* (the same modules, `card/hints`, `card/locate`, `phone/grabber`, `world/guide-button`'s How does this work?): App › The card (cues) and App › How to use the card (a walkthrough, pulled only). `tests/test9h.js` checks each cue's rules alone on `gdPick` with a fake clock (the Grabber nudge at the card's opening at Half, past the touch and the card's first 1.5 s, and only then; the Locate label once a visit or every card; the Navigation Bar, Before / After, Swipe strips and Underlined words at a pause with their element in view; a touch, a scroll, the card's first 1.5 s, a panel, a tour; Reduce Motion skipping the moving ones; never on the wall; the group's On; Done when a step of How to use the card is seen; a cue is not a tip for the tips' limits; the walkthrough's steps never the scheduler's); a cue and a tip never at once and the cue room (5 s) between them, either way, none between two cues (pure, and on the page: The ✦ on the card while a Before / After comes into view); How to use the card from Settings and from the ✦ (real clicks, Guidance Off: no gate stops a pull), a step seen retiring its cue; How does this work? on the card (the walkthrough) and on the wall (one bubble beside the nearest marker, 2 lines, 7:1, 0 px over words or the ✦, its chip Open a card 44 px, light, dark, Portuguese; the chip opens the card); its entries following the group; Card Controls > Hints as a view (Edited in Guidance, its links opening the group and a cue, no control of its own, reading Guidance's values) and the names `D.card.hints.on` and `D.card.ctl.locate.label` reading Guidance's values; every row's demo (the cue on the card, the walkthrough from a step, the Cue room's ×10 chip), the read-backs, the words and their owners, no Hints code of its own; two scenes in Ask Azu's console. `MUTATE=1 node tests/test9h.js` lets the cues past the one-at-a-time gate: the scheduler's [at once] check turns red (the page's stay green: the service never asks the scheduler while a tip or a cue shows, a second lock).
- *Guidance: the simulator and Talkativeness* (the same modules, `audiences/audiences`'s `audience.set`): the simulator, Talkativeness (the pace and the ratio, cells by Audience × Visit length) and the ×10 demos. `tests/test9i.js` checks [ratio] the ratio as data (Expert · Classic App 55 → 10, Content 40 → 80, Fun 5 → 10; a change moves `gdScore`, pure; no Mix), its 3 × 2 table typed by real keys writes the bar's cell only, the kind's read-back and its line follow; [pace] the pace on `gdPick` (from one tip's start; ×2 after three ignored), the context reads the visitor's cell, a real key on its slider writes the bar's cell only, the group and its "varies" marks, Overall's order; App › Profiles with no Guidance level; [aud] Fun tapped in Who's exploring and Expert in Settings put their own cells in force; each scripted visitor's timeline on Expert · Classic against its expected counts and order (Instant, in the page: First visit 14 tips in 15 min, App 5, Content 6, Fun 3, no two tips closer than 50 s; Fast learner 11; Idle 9 with the pace ×2 and ×4; Tour lover 9 and four tours; Expert 8, Content after Welcome back), deterministic, through the real `gdPick`; a slower pace (90 s) quieter, a faster one (20 s) 3 a minute; the timeline (lanes, dots apart or merged, it fits); a dot tapped by the mouse showing its item on the phone, a merged count's list, a drag scrubbing to the scheduler's own words, Play ×30; a change to the pace re-running the simulator and naming what moved, the pace's countdown demo, every Talkativeness row's demo, a ratio cell's demo playing what moved; the three scenes in Ask Azu's console. `MUTATE=1 node tests/test9i.js` ignores the ratio and the pace (every weight 100, no pace): the checks named [ratio] and [pace] turn red.
- *Guidance: the look and the full item form* (the same modules, `guide/focus`'s shared cut-out, `guide/dock`'s `dockThread.html`): `tests/test9ja.js` and `tests/test9jb.js` (the item form's buttons) check the scheduler's rules alone on `gdPick` (the visitor's Tips: All / Essentials only / Off; Only if: the audience, a returning visit, has / has not used, the latest second; When on an event; After a dismissal; Must be on screen No); Says (variants in turn, never the same twice in a row; an audience's line; the returning visitor's; `{point}` `{year}`); each Focus (None, Glint, Ring, Spotlight at the item's Dim, the marker and its name in the cut-out) and the Spotlight offered only for Essentials and walkthrough steps (disabled with its reason, a Ring when not allowed, said in the read-back); the hop (a 0.45 s arc) and Walks to it (their end beside the marker, 0 px over it or its words); the ghost finger (a tap, 0 px over words, the marker or the bubble; Off; a drag across a Before / After; a swipe on a strip); each Button chip's action by a real click (Show me, Start the tour, Open the card, Ask about the view; 44 px); Reduce Motion's still versions; Tips stay until tapped (30 s later still there, its 44 px close button); the screen-reader stand-in (announced, never spoken); the dock's Tips (✦ › Ask, real clicks); Settings › The guide › Tips and Show the tips again with its Undo toast (no popup); every button, select and number of the item form pressed once by a real click, and its own buttons (a variant, an audience's line, a returning line, a chip's ×, ▸); each named warning made to appear, then fixed (kind Off, Only if contradicting itself, Done when already true, a line too long in Portuguese, a line said twice, no words), with its badge; each template; Duplicate, Delete and Undo; the drag reorder (a real drag) changing the tie-break and an In order group's sequence; every row's demo; the four scenes in Ask Azu's console. `MUTATE=1 node tests/test9j.js` offers the Spotlight on any item and makes Delete's Undo do nothing: the checks named [spot] and [undo] turn red.
- *Guidance: Fun* (the same modules, `mascot/play`'s Moments and jokes, `world/camera-ask`'s hunt, `world/guide-button`'s band, Specific Marker › Guide script › Jokes): `tests/test9k.js` checks the Moments through the scheduler (between steps only, Lively only, never on a Solemn point, once a card, 5 min apart; no Moment without the scheduler); a joke after pokes (real clicks on Azu), its variants rotating (the least seen); a point's joke when it settles, none for a point without one; the treasure hunt invitation (Family only, after a card, once a visit; its chip starts the real hunt; done when found); each seasonal window with Today is, and the 1st of November never a joke; the Solemn gate for every Fun item with Why not now?'s words; Calm and Lively only; the Fun lane and the sixth visitor's timeline (Instant, in the page); Guide › Mascot's link rows; the ✦ 0 px over words on the card past the hero; every row's demo; the five scenes in Ask Azu's console. `MUTATE=1 node tests/test9k.js` removes the Fun kind's Solemn gate: the checks named [solemn] turn red. `test8k` checks the Moments and the joke through the guidance.
- *Guidance: the first pages* (the same modules, `audiences/audiences`'s Where to ask and `audience.asked`): the Page form, Start the app, Who's exploring's Where to ask. `tests/test9l.js` checks, on round L3g's order (the choices, Azu's welcome, the camera's panel over the wall's photo), the scheduler's gate and the pages' data alone (the order's three rules, a first run's pages for each Where to ask and the camera's permission, the Opening message's short line, the run under 30 s); the run in order by real taps (Start the app on the preview bar, Choose with the language switching the app's language and Fun setting its pace, Let's go, Azu's welcome and its two ways in, On my own, the camera's panel and the phone's request, the wall with the short line, then Tap a marker; the scheduler quiet meanwhile); Skip on the choices (never past the welcome) and Continue without camera (the wall's photo with its Turn on the camera mark); Who's exploring alone and its own Skip; the camera already allowed (no panel); Guide me remembered for the wall's welcome; the camera refused (the panel says so, never the wall's guide while it shows), Continue with the photo (the flat wall, or Explore by App › 1.3.4), Open Settings; 44 px, 4.5:1 and 0 px over the words, light and dark; Where to ask's three values by real clicks (the first card asking or not); a later launch (no pages, Welcome back) and Remember across visits Off (the pages again); Reduce Motion and Mascot Off; Preview & Test's Start the app and the visitor's line; + Add guidance's Page template (before the camera) and the drags within the three rules (real drags); every row's demo; the four scenes in Ask Azu's console. Start is Off there (test15q [flow] owns Start and the consent). `MUTATE=1 node tests/test9l.js` lets a refused camera go on to the wall: the checks named [camera] turn red.
- *Guidance: the visitor's pull* (the same modules, `world/guide-button.js`'s Things to try, `agent/agent.js` and `agent/tools.js`'s show_how, `guide/guide-scenes.js`'s menu scene): `tests/test9m.js` checks Things to try's rows from the App items that teach (one a feature, in the Editor's order, In Things to try Yes where an item Teaches), the count and the ticks from the same memory as Done when or the feature used ([Done when]), the "how do I…" match in English and Portuguese (a history question matches none); the ✦ menu's Things to try by real clicks on the card and on the wall (44 px), Hidden (Settings › The guide's link still opens it); the sheet (the count, the rows and their words, a panel; Show me and ✕ 44 px, 4.5:1, nothing over its words, light, dark, Portuguese; the ticks following the memory; the all-done line, the rows staying ticked, the menu still opening it); each Show me from the sheet (Before / After by a real click: the card at it, a drag; strips: a swipe; the Navigation Bar and the Locate Button: a tap; Open a card from the card: the wall's marker; Ask about the view and the ✦ menu: the ✦; Pause the guide: a tour at Mini and ⏸), the scheduler quiet while it plays, no memory written, 0 px over the wall's words; Tips Off and Essentials only ([tips off]: no pushed tip, Things to try still there, its Show me playing); In Things to try per item (the Editor's button) and one row a feature; Ask Azu's "how do I…" offline (typed in the dock by real keys: the feature's words, a Show me card 44 px that plays, the item seen and not done; Portuguese; a history question with no card; on the wall); show_how in the page with no network (its schema, result, the card, the item seen, a wrong feature refused; a test double as the live agent calling it; policy Off: no tool, no rule); Settings › The guide's link; Fewer like this's toast line on an App group and not on a Content group; the visitor's line and Overall's row; every row's demo (and by real clicks); the words and their owners; the four scenes in Ask Azu's console. `MUTATE=1 node tests/test9m.js` makes Tips Off hide Things to try too: the checks named [tips off] turn red.
- *The guide panel's Looks* (`guide/dock`, `guide/controls`, `guide/voice`, `guide/tour`'s music, `world/guide-button`,
  `mascot/play`'s prop, `guidance/scheduler`'s Fun hold, `editor/demo.css`'s ▸): `tests/test9o.js` checks each Look (Paper glass, Ink
  glass, Player sheet, Teleprompter) at Mini and Open, light and dark (its parts, inside the phone, 0 px over the words told and over
  its own words, 44 px, 4.5:1); the speed chip's seven steps by real taps (the voice's rate follows); Previous / Next part, Pause /
  Play, Stop and its Undo; a real drag on the progress bar (the knob and the time follow the finger; the stop and the sentence on
  release); the bars moving while the voice speaks and still when paused; the teleprompter's lines moving up, Aa, Read all, Words Off;
  a typed question (real keys), a suggestion, the keyboard; the ✦ growing into the panel and back by real taps (hidden while it shows),
  Reduce Motion's crossfade; Fun held during a tour (pure and on the page) and a Moment's prop beside Azu, 0 px over any words, waiting
  with no room; the music (the volume and the ducking from the gain, the manifest's tracks looping, the visitor's choice, the credit for
  a credited track only, Music credits); the green ▸ (22 px, 3:1) and every row's demo by a real click on it. `MUTATE=1 node
  tests/test9o.js` lets Fun through during a tour: the checks named [fun hold] turn red. The tracks: `../music/tracks.js` (the
  Architect's approved ones, with their licences; a credited one carries its credit line).
- *Fun › On the tour* (`guidance/catalog`, `guidance/scheduler`, `guidance/service`, `guidance/present`, `guidance/editor`,
  `guidance/scenes`, `mascot/play`'s props, `guide/dock`'s star, `world/guide-button`'s Your N questions): `tests/test9p.js` checks the tour's
  plan alone on `gdTourPlan` (deterministic; its rhythm and caps by length; never two seams in a row nor in the first 20 s; pairs whole; its
  words) and its gates (Solemn, Calm, a screen reader, Games on the tour, two Not nows, never over a sentence, Fun's hold never holding a
  beat); the quiz's question picking (steps heard, one a third), the speech match, the guess's bands, the prop by date; on the page the
  promise and its star in every Look at Mini and Open, Deal / waiting / No quiz by real taps, the quiz (a right and a wrong answer by tap, one
  by the recogniser's text, Not sure, Show me, the score lines, the best kept, Skip, too few saved), a skipped step dropping its beat, the
  breather (the glass beside Azu 0 px over words, 8 s Go on, A question first and Back to our story), Guess the year (a real drag, Tell me,
  the two pins), the two-Not-now rule, Settings' Games on the tour, the Editor's rows and the plan line, every row's demo (a real click on
  a sample), Draft with AI with `sampleFn` stubbed and Reviewed, and the eight scenes. `MUTATE=1 node tests/test9p.js` lets the plan ignore
  the tour's cap and rhythm: the checks named [cap] turn red.
- *Fun › On the tour: Don't say it! and Find it on the wall* (the same modules, `mascot/play`'s `azu.tap` / `azu.tickled`, `world/wall`'s drag): `tests/test9q.js` checks the plan alone on `gdTourPlan` (the card's own quiz step skipped while the quiz is promised and kept when it is not, the pair as one beat, Don't say it! In a step with its two seams and nothing inside them, Find it on the wall at the seam after its step and on the wall only; the gates: a screen reader, Calm, Expert, a word said once, not reviewed, no word, a span not in the tour, a language without its word), the word suggestions with their counts and spans in EN and PT and the rules they bend, the slips' matcher, the Editor's warnings; on the page the promised quiz (the step skipped, the promise's chips up while step 1 is told at Mini, Compact and Open, 0 px over its words, No quiz bringing the step back), Don't say it! by real clicks on Azu (the announce, the word card and its chips, a false alarm with no poke, the window from the word time, a catch and its pip, a second tap ignored, Previous never counting twice, a tap after the window's end, the result and the slip played back, the result lines, the quiz's callback), Pause freezing a window, Heard it! at Compact and with Mascot Off, the screen reader, a language change, Portuguese with its own word; Find it on the wall (a real drag to the point and the 1.2 s settle, the hint's direction, I give up at 20 s with Azu at the edge, the wall lost, the wall only); every row's demo by a real click on a sample, the Guide script's word with its suggestions and Reviewed, the words and their owners. `tests/test9qs.js` presses the thirteen scenes in Ask Azu's console (the voice at 1.5 once each tour's plan is made). `MUTATE=1 node tests/test9q.js` makes the tap window ignore its end: the checks named [window] turn red.
- *The Guide tab's organization* (`editor/guide-tab`, `editor/card-tab`'s `edCardDoc("guide")`, `editor/texts`, `guidance/editor`,
  `mascot/face`, `mascot/play`, `agent/agent`, `card/hints`): `tests/test9r.js` checks the six sections in order with their names (1 · Azu, 2 · The tour,
  3 · Games on the tour, 4 · Azu speaks up, 5 · Ask Azu, 6 · Preview & Test last; the Cookie inside the breather, `gd:var:water`); each foldout under its parent, by id; no foldout without a row
  or a word to edit, no section with a single row, NO DEMO for none; every row key and foldout id of the recorded list
  `tests/guide_rows_r13.json` still there, but the ones it names as taken out (Water break after; the Mascot section gt2 and Tour
  controls s7tour, taken apart); the levels (1 the sections, 2 their foldouts, an item's groups never by level); an
  item opened by a real click shows its group headers only, each with its changed count (Essential clicked: 1; Reset: 0; the default
  clicked: 0); Says as one list (a real PT edit is Languages & Terms' word and its Go to opens the item's Says; + Add a variant; Remove and its
  Undo); a point's own field's link (a real click) opening Specific Marker › Guide script at the word and at a step's quiz question; a stored
  open state of an earlier id (gd:fun > gd:g:ontour; gt2) opening its place; the tab's names at its top; a foldout added later landing at the end of 2 · The
  tour with a console warning; no guide foldout in Detail Card; the Guide tab's draw time, faster than drawing the whole Detail Card
  document, measured in the same page (the recorded draw in `guide_rows_r13.json`, printed beside). `MUTATE=1 node tests/test9r.js` leaves Ask about the view out of its place: the checks
  named [moved] turn red.
- *The design pass of the AI guide* (the look of every guide surface measured; its rules hold in
  `guide/dock.css`, `guide/person.js` and `guide/dock.js`, `agent/agent.css`, `agent/scenes.css`, `guidance/present.css`, `audiences/audiences.css`):
  `tests/g15lib.js` holds the rules as arithmetic, measured on what the app really drew (installed in the page as `G15`): every guide
  target's hit area 44 × 44 (probed with `elementFromPoint` 20 px each side of its centre and its box at least 43.5 px, so a hit area
  larger than its drawing counts and a layer over it does not; a target wholly under another layer is listed, not judged; Show less by
  its own tap area, grown right, up and down, and a tip's words by their own text: each word's middle reaches the words, never the
  control); every guide
  text 4.5:1 against the fills really behind it (a gradient: each stop; a word painted by its background, the read-along: its stops; a
  glass panel with no opaque fill: over the card's paper, white and black); 0 px between each bubble, beat card, strip, Azu, the ✦ row,
  the panel (not at Full: it is the whole text) or a focus ring's stroke and the words being told (the told block's word boxes in view,
  the captions' current line; a word the panel already hides is not judged); inside the phone at 390 × 844 and 390 × 712 (its edges, the
  notch's 47 px, never partly under the panel); one focal point (a bubble, Azu's bubble, the panel's bubble, a beat card, the ✦ menu, a
  first page or Things to try: at most one); the phone at rest: an audit that saw the words' roll (the teleprompter's line change, `.gd-tp.tp-up`, 24 px up from .35 opacity) is taken again once it has landed (`G15.rolling`: a line mid-roll measures 1.8-2.5:1, the same line at rest 8.5:1). `tests/test9s.js` opens each surface by the app's own functions or real taps (the ✦ and its
  menu on the card and the wall, Azu beside a marker and on the card, the panel's four Looks at Mini, Compact and Open, the focus on a
  block; light for every Look, dark for Ink glass, 712 for Ink and Paper glass) and Reduce Motion; `tests/test9sc.js` the focus on a
  spot in a picture, the guidance's Glint, Ring and Spotlight on a marker, the bubbles (Tip, Invitation, Remark, Moment, Mascot Off's plain bubble) and the
  first pages with Welcome back; `tests/test9sd.js` Ask Azu (typed, the talk button's states, an answer with its link cards and trace,
  Show me) (one table in test9s.js); `tests/test9sb.js` every beat card played by the tour itself (the
  promise and its strip, the quiz and its verdict, Guess the year's slider and pins, Don't say it!'s announce, word card and result,
  Find it on the wall's seek ring, hint and Azu at the edge, the breather, the cookie) in Ink and Paper glass at Mini and Compact. Each
  check is named `[rule] <nn> <surface>` so a red one says which. `CAP=<dir>` saves every state (`<nn>_<surface>_<look>_<height>_<theme>.png`;
  with CAP every Look and theme). `MUTATE=1 node tests/test9s.js` makes the panel's question chips 36 px tall and draws Azu 170 px to the left over the
  told words, `MUTATE=1 node tests/test9sb.js` makes a beat card's chips 36 px: the checks named [44 px] (and [0 px]) turn red.
- *Mascot Off's signed bubble, a name mid-sentence, Azu after a step jump* (`world/guide-button`, `guidance/present`, `core/words`' `nameIn`,
  `guidance/catalog`, `world/camera-ask`, `guide/person`, `guide/dock`'s `azuPlace`): `tests/test9se.js` checks Mascot Off (no Azu picture
  beside the ✦ on the card past the hero and on the wall, light and dark, Guide button = Azu only showing the ✦; the plain bubble of a tip
  and a remark signed by a small ✦: present, inside the bubble, 0 px over its words, not a tap target, aria-hidden, and the design pass's rules
  on it; Guide button = ✦ only with the mascot on signed too; Azu beside the ✦ with the mascot on); a point's name mid-sentence with a lower-case article (EN and PT, a slot mid-sentence, after a colon, at
  the start kept, a name with no article; on the page a remark about the Torreão on the wall with the point's label still "The Torreão";
  Azu's introduction, What am I looking at? and the hunt); Azu 0 px over the words after a quick step jump (`stopSpeech();G.i=j;runStep()`),
  6 repeats at g1, g5, g7, light and dark, once Azu stands still and 1.5 s later (`G15.azuInk`: the card's words under Azu's whole box).
  `MUTATE=1 node tests/test9se.js` puts Azu back beside the ✦ and unsigns the bubble, writes every name as written, and never places Azu
  again after its step's start: the checks named [mascot off], [article] and [azu] turn red. `CAP=<dir>` saves the changes at 390 px. Its [azu] check is `tests/test9sf.js` (the repeats 1-3) and
  `tests/test9sg.js` (the repeats 4-6, `REP0=3`), with the same check and mutation.
- *The automatic tour* (`guide/autotour.js`, `core/content.js`'s `KWORDS` and `POINTS`, `card/blocks.js`'s `blockSays`,
  `guide/tour.js`'s `tourMinutes` and the Guide script's Does / Keep / Order, `world/camera-ask.js`'s points with a card, `card/pages.js`'s
  quiz tap): `tests/test9t.js` switches the Ribeira card to From the card by the Guide tab's own row and checks its tour in EN and PT
  against the test's own arithmetic ([teaser] step 0 at the hero, two sentences at most, the name and the minutes; [blocks] every block with
  something to tell in the card's order; [skip] Audio Guide and Practical Info none; [cap]; [twice]; [links]; [minutes] 170 words a
  minute and 0.7 s a line, on the hero's button too; [card words] the page's own atCheck); [follows] the Gallery's 🗑 and + Timeline in
  Specific Marker: the tour follows; [play] the tour through the hero's Guide button and the panel's Next, every step's words in the
  captions and the focus on its block, the steps that ask the visitor (Requests on the flip card and the before and afters, the Quiz) done by real taps and drags, each the visitor's own, the games on
  the tour planned on its steps; [mine] Make it mine (a real click), an edit typed in a step's box kept through Regenerate of another, the
  changed-blocks notice and Add them in the card's order, Dismiss, and Ribeira asking first; [ai] the model stubbed (never the live one):
  nothing asked until the box is ticked, the stored lines with their template lines, a new number kept as the template, Use the template
  line, no model said in the row; [point] the Torreão's pin opening its card, A tour of {point} with its minutes and its tap starting
  that tour, the city on the hill still "has no tour". `MUTATE=1 node tests/test9t.js` drops the teaser, leaves the Gallery out and says
  a link twice in a row: the checks named [teaser], [blocks] and [links] turn red.
- *The automatic tour's facts, links, short tours, hero words and crops* (`guide/autotour.js`'s fact keys and links, `guide/tour.js`'s
  `tourLength` and the teaser's pictures, `guidance/catalog.js`'s short line, `core/words.js`'s `nameJoin`, `guide/person.js`'s hero placing,
  `card/hero.js`'s crop): `tests/test9t.js` also checks [facts] no fact twice in the four points' tours, EN and PT, by the test's own fact keys
  (numbers, dates, decades, numbers in words, proper names; a reference year; a bare year repeating a date; the point's name), the page's
  atCheck agreeing and the named cases (Ribeira's story on its link alone, the Torreão's facts and timeline, the Tagus's River); [links]
  every link from its block's own words or the neutral one, at most 6 words, none of the generic links, never twice in a row, and the
  Editor's step list showing each link with its source; [short] under 2 minutes "a short tour" in the teaser, the hero's button, the
  invitation and the Editor, from 2 up the minutes; [hero words] the hero's eyebrow, title and line clear of the panel, the bubble and Azu
  at the teaser at Mini (`G15.hero`, `tests/g15lib.js`), the four tours and the written g0, the Start button hidden while the tour plays;
  [crop] each point's hero a crop of the wall around its point (the wall's file, its size and offset by the test's own arithmetic, at
  Full and Half, three different, kept during the teaser); [follows] adding a Timeline (its dates all told by the story: no step) and a
  Dialogue (its step with the neutral link). `MUTATE=1` also turns the fact rule off, makes "Look at this." the neutral link, takes the short-tour words away, leaves
  the hero at the top with its Start button and draws no crop: the checks named [facts], [links], [short], [hero words] and [crop] turn red.
- *The automatic tour's intro lines, the PT articles and the lengths* (`guide/autotour.js`'s intro sets and skipped blocks, `core/words.js`'s
  `at_in_*` words, `guide/tour.js`'s Guide block, `world/guide-button.js`'s ✦ menu, the PT names in `card/hero.js`, `core/content.js`,
  `world/markers.js`, `world/camera-ask.js`, `agent/tools.js`'s start_tour): `tests/test9t.js` also checks [intro] every step's intro line
  from its kind's set (the words the Editor edits), at its step's start, never twice in a tour, the point's name in at most two (every line
  made a {point} line: the third says "this place" / "este lugar"), under 20 words, a leading line going on into the block's own words with
  its content kept, none of the link phrases, no line repeated across the four tours, EN and PT, and the Editor's step list showing each
  line and its set; [nothing new] Ribeira's Quick Facts with no step, shown skipped with why; [article] "O Terreiro do Paço", "O Paço da
  Ribeira" (the hero, the marker, the teaser) and the real invitation "Uma visita curta ao Terreiro do Paço?"; [length] the ✦ menu's Start
  the tour and the Guide block's line saying the same length as the hero's button and the invitation; [edit] a line typed in its EN box
  said by the next tour, + Add a line, Remove, Back to the defaults and the row's ▸ by real clicks. `MUTATE=1` also says an intro twice,
  puts a lone Quick Facts step back with no row saying why, takes the article away, writes the Guide block's 3 min and reads the lines
  from their defaults: the checks named [intro], [nothing new], [article], [length] and [edit] turn red too.
- *The point's name, one fact, the teasers; the saved place and Tell me more* (Part A: `core/words.js`'s "The Ribeira Palace" and the
  Guide block's title, `guide/autotour.js`'s teaser openings and one fact; Part B: `guide/saved-place.js`, `guide/tell-more.js`, the deep parts in
  `guide/autotour.js`, the ways in of `card/hero.js`, `world/guide-button.js` and `guidance/`): `tests/test9t.js` also checks [name] "The Ribeira
  Palace" as written on the hero, the marker, the wall's point and the teaser's start, "the Ribeira Palace" mid-sentence (the story's intro line, the
  ✦ menu's and the pill's Ask about, Ask Azu's context to the model, stubbed); [one fact] the One fact set and the fact as a sentence ("Keep this one
  in mind: it was lost on 1 November 1755.", PT "…: foi perdido a 1 de novembro de 1755."), two facts keeping the facts set; [teaser] the four tours
  opening differently, EN and PT, each a line of the set, the length still said; [block] the Guide block's title naming the point on every card
  (its base turns the saved place Off: its offer would change the hero's Start). `tests/test9u.js` and `tests/test9ub.js` (test9ub: [expiry], [changed], [rows], [blocked]) check Part B through the app's own controls:
  [deep] each step's deep part, the words its rule left out, only the card's words, none where there is nothing deeper; [facts] no fact twice with
  every deep part heard (the test's own fact keys, the four points, EN and PT) and a card made for the deep pass; [minutes] the short version's
  length, both in the Editor's list; [more] the chip only where there is more (44 px, inside the phone, above the panel), Next as Skip ahead, a
  real tap: More coming, the deep part after the line, then on; [pace] three Tell me more in a row: deep first; three Skip ahead: lighter; Start
  deep for: Everyone; [edit] a written step's Tell me more typed in Specific Marker said; [ask] "tell me more" typed (real keys) and spoken (the
  recogniser stand-in), the model stubbed and never asked for it; [offer] a tour stopped at step 5, the page reloaded (a place is offered on the next visit only): the hero, the ✦ menu and A
  tour of {point}? offering "Continue the tour (step 5 of 7)" and "Start again", PT too; [continue] each way in: "Where we were: …" (the step
  before's words, no new fact), then that step; [again]; [finished]; [expiry] by Preview & Test › Today is (7, 30, 1 days, Never); [changed] the
  step gone (the Gallery's 🗑) and another source (the Ribeira's Written), the notice once; [rows] Remember Off, Tell me more Off, each row's ▸;
  [blocked] storage blocked: no error, nothing kept for the next visit, the Editor saying so; within a visit nothing is offered (the tour's own Resume carries on). `MUTATE=1 node tests/test9t.js` also writes the name
  without its article, says one fact with no line of its own, gives the teaser one opening and the Guide block a title without the point: [name], [one fact],
  [teaser], [block] turn red; `MUTATE=1 node tests/test9u.js` takes the recap away (Continue from the start), never forgets a place, never goes
  deep and turns the fact rule off: [continue], [pace] and [facts] turn red, and in test9ub [expiry].
- *The one way back into a stopped tour; a gallery's Tell me more* (`guide/saved-place.js`'s one offer, `guide/controls.js`'s toast, `world/guide-button.js`'s
  menu, `guide/autotour.js`'s gallery deep part, `card/blocks.js`'s `kindWords`): `tests/test9u.js` [offer] and [continue] check the one way back into
  a stopped tour: a Stop within the visit (the panel's Stop, real taps): the Stop toast, the ✦ menu, the hero and A tour of {point}? all offer
  "Continue the tour (step N of M)" and "Start again", and Continue (a real tap in each) goes back to the step and the sentence with no recap; on a
  later visit (a reload) the same words, and Continue says "Where we were: …" first; Start again from the toast clears both places.
  `tests/test9t.js` [gallery more] checks a gallery's deep part: its lead from its set (Azu's intro lines › A gallery's Tell me more, EN and PT), the
  pictures' own captions said one after another without their medium (no "a painting of", no list's colon), only the card's words and the lead, under
  its cap, no fact twice; [block words] every block kind's
  preview and full page drawn with words of its own that lack a field fall back field by field to the kind's (a Dialogue with no lines says the
  kind's lines), no error; `MUTATE=1` puts the list back ("In its pictures: a painting of …") and the words object by object: [gallery more] and
  [block words] turn red.
- *The tour's end* (`guide/tour-end.js`, `guide/tour.js`'s `tourEnd.answer`, `guide/controls.js`'s Stop bar, `world/guide-button.js`'s
  What next?, `guide/autotour.js`'s After the tour set, `world/camera-ask.js`'s categories): `tests/test9v.js` checks [showcase] the showcase whole
  between the card's top (47 px) and the panel by the test's own arithmetic: the quiz not played, the quiz played (a real tap) and so the gallery,
  a block picked, the hero; [asks] Azu's bubble a line of After the tour (EN and PT), warm, spoken, never twice in a row, faded; [panel] at most
  34 % of 844 px, above the bottom bar, inside the phone, no sideways scroll, every target 44 px, its words 4.5:1, light and dark; [header] the
  length the hero's button says, the quiz's star; [questions] 2-3 chips from the point's own or the templates, none a sentence the tour said, a
  heading the tour told word for word gives none, a real tap asks (stubbed); [ask] the field and the microphone, and Ask from the panel keeps the card's scroll and runs no step,
  the panel back when it closes; [nearby] the points with a card first, then the places without, each picks -> category -> distance (the test's own), a tap flies to the point and opens its card with its invitation, whose tap starts its tour; [minimal] the chevron, the
  swipe, the pill, Done, the ✦ menu's What next?; [written] the written tour and a tour from the card end the same way; [stop bar] the Stop bar's
  three choices (44 px, light and dark), each by a real tap, the paused panel and its Continue; [editor] each of its rows by a real click and its ▸;
  [reduced motion]. `MUTATE=1 node tests/test9v.js` asks through the ✦ menu's path (the tour restarted), forgets the quiz was played, turns the answered rule off, ignores the distances and makes the
  Stop bar's What next? do nothing: the checks named [ask], [showcase], [header], [questions], [nearby] and [stop bar] turn red.
- *Asking during a game* (`guide/game-ask.js`, `guidance/present.js`'s game clock, `guide/ask.js`'s `goTo.answer` and `askPrompt.text`,
  `world/guide-button.js`'s `gbAsk.answer`, `guide/autotour.js`'s Back to the game set): `tests/test9w.js` checks [today] every case of the table pausing: the
  tour's quiz (the panel raised; its own microphone, a question heard with no choice matched going to Ask), Guess the year (the keyboard), the breather (its 8 s), Don't
  say it! (its clock), the card's own quiz outside a tour (the ✦ menu's Ask keeping its place, Tap on Azu's menu, What next?'s field) and a Poll; [pause] Guess the year's
  clock and 8 s still by the test's own readings, the slider unmoved by a real drag, the chip 44 px, no scroll, no restart; [back] Back to the game by a real tap and Back by
  itself (a bar), the clock on within 100 ms of where it stopped, a line of the set never twice in a row, a tap cancelling Back by itself; [about] the detection at Loose,
  Normal and Strict, EN and PT (about the question, a short one, a near miss, something else, a choice named, a hint asked) and the model's context with the game, its
  question, the rule and the hint (stubbed); [ladder] hint 1 from the card's words with Show me, a written hint, hint 2's faded choice and Guess the year's band, step 3's
  Tell me (told, no star: the quiz's score 2 of 3) and I'll try, the words in Portuguese, the card's quiz's hint in the story with Show me there and back; [off]; [stop]
  (the Stop bar's Continue back to the step); [no spoiler] the paused quiz's answer never in an answer, EN and PT, in figures and words, offline and from the model (stubbed), the model told the answer it must never say; the card's own quiz pausing only once started (Play the quiz), before that its hint with nothing paused; [editor] the foldout's rows, each changed by a real click changing the signature and playing its demo, the Back lines' ▸, a
  question's own hint typed in Specific Marker and said; [reduced motion]. `MUTATE=1 node tests/test9w.js` freezes no clock, knows no question about the question and checks no
  answer for the right one: the checks named [today], [pause], [back], [about], [no spoiler] and [ladder] turn red.
- *One mascot, one voice* (`guide/mascot-profile.js`, `services/voice-coverage.js`, `guide/hero-start.js`, `services/voice.js`'s default set and
  `noRec`, `editor/guide-tab.js`'s 1 · The mascot, `core/words.js`'s `{name}`, `guidance/present.js`'s beat card at the hero, the tail on the head and Guess the
  year's time, `card/locate.js`'s room for its label): `tests/test9x.js` checks [settings] 1 · The mascot's foldouts in order (Who, Look, Voice, Speech on
  screen, Manner, Gestures, Moments) with their rows, the link rows (Ask's answers, Captions), every row's ▸ pressed by a real click; [name] a new name typed (real keys)
  shows on the panel, its ask field, the player's eyebrow, a game's card, the ✦'s name, the pill, the first introduction and What next?, EN and PT, and no "Azu"
  left in the Guide tab's text and help; [voice] the default set Ryan · Duarte by its id (a set with more lines does not take its place), every line of the
  Ribeira Palace's script recorded and Coverage empty but for the live lines, the first introduction and the quiz promise said by the recorded source (the audio
  stubbed); [audit] no module but the voice service (`services/voice.js`, its Editor rows listing the device's voices) touches the device voice or picks a voice, the live Azure voice is the set's Ryan / Duarte; [intro] the words (warm,
  no "Now", no "tap Ask", about 8 s by its recording) naming the control on the screen (the arrow at Mini, the face in Player sheet, the ✦ at Compact); [promise]
  the quiz promise's card under the hero's line, EN and PT; [tap here] the tail's tip on the mascot's head within 4 px (the test's own figure from the opaque
  pixels of what shows: the live 3D canvas, else the still), the mascot leaning and pointing at the marker; the bubble beside the head when a side of it is free, above it only when
  neither is (the test's own arithmetic: the bubble's box beside the head inside the phone, over no marker), at the wall's own pan (no side
  free: the phone's edge, the Torreão's marker) and panned to a free side; [card] the Ribeira Palace opened by a real tap: the mascot left of Start, nothing over anything
  (the hero's words, the mascot, Start, Find it on the wall, the pin), each text whole, 44 px, the glow and its pulse, gone after a real tap, PT; [guess] 14 s,
  18 s the first time, the two Editor rows; [reduced motion] the glow alone; Tap here. at the same places, no hop. `MUTATE=1 node tests/test9x.js` picks the set by its count, uses an
  introduction with "Now" and "tap Ask", leaves the hero's words under a beat card, takes the hero's mascot away, moves the tail off the head and waits 8 s: the checks named
  [voice], [intro], [promise], [card], [tap here] and [guess] turn red.
- *The Editor as an accordion* (`editor/accordion.js`, `editor/guide-tab.js`, `guide/hero-start.js`'s glow option, the reviewed
  rows in `guide/person.js`, `world/wall.js`'s row placed by `GUIDE_PLAN`, `agent/agent.js`): `tests/test9y.js` checks [collapsed] a fresh page, the Guide tab opened by a
  real click: the six sections collapsed, one line each (34 px: number and name, a sub-line on one line, a quiet count), all six in the first screen, no foldout
  open, no chip row, Collapse all and One section open at a time; [open] a real click opens one, the others as they were, its foldouts collapsed, remembered
  after a re-render and a trip to another tab, One section open at a time On closing the others, Collapse all; [links] Ask about the view's link to What's in
  view and Captions' Highlight link (real clicks) opening their path and landing under the pinned headers; [sticky] by the test's own arithmetic at 5 wheel
  steps: the section's header at 0 px, the foldout's at its bottom, no overlap, one line each on opaque colours, a row scrolled to under them, a third level not
  pinned, a real tap on each pinned header back to its start, still open; [review] the rows the review placed and named, each where it says, each with its ? and its
  ▸ (pressed: the demo on the phone); [glow] Once per visit, On every new card and Off by real clicks, each by real taps on the Ribeira Palace's marker, its
  Start and the Torreão's pin, and the row's ▸ playing its demo. `MUTATE=1 node tests/test9y.js` opens the sections by level, unpins the headers, leaves the
  Lab's wall row in Ask about the view and ignores the glow option: the checks named [collapsed], [sticky], [review] and [glow] turn red. [card & global], the Detail Card and Global tabs
  as accordions too (collapsed by real clicks, a section alone, two headers pinned by the wheel's arithmetic, Languages & Terms' Go to into each).
- *Speech on screen and the panels* (`guide/highlight`, `guide/teleprompter`, `guide/panel-look`, `guide/dock`'s Open and ±10 s,
  `guide/controls`' `seekBy`, `guidance/present`'s bubble that follows, `guide/tour-end`'s mascot, `guide/game-ask`'s after-the-quiz line and chip):
  `tests/test9z.js` checks [highlighter] one painter for the bubble, the teleprompter, the panel and the block (a hook count), the glide eased (sampled
  mid-way, between the words, on the in-out curve), the tail's fade, reduced motion; [panel] Open at most half of 844, its words at most 20 px, every
  target 44 px, nothing cut; [seek] ±10 s by real taps across a step, the time shown, the Mini's back 10 s; [bubble] the tail on the walking mascot's
  head within 4 px, a tip's bubble with the hop (within 4 px of the head as its bone carries it: the head's box measured at the first frame, moved
  with the bone's projected point); [teleprompter] the words there and in no bubble, the told block above it, the line before fading,
  Full script; [looks] every word 4.5:1 on each look, light and dark, Follows the theme; [what next] the mascot covers nothing; [quiz ask] the
  off-topic answer and the warm after-the-quiz line, EN and PT; [chip] 8 px from its eyebrow; [editor] each of its rows and its ▸. `MUTATE=1` turns
  them red (the glide instant, ±10 s dead, nothing follows, no teleprompter, the theme always Dark, the words 30 px, the mascot on the panel's edge,
  every question about the quiz, the chip never moved).
- *The tour as a demo of the app* (`guide/demo-hand`, `guide/tour-scroll`, `card/page-open`, `guide/focus`'s left bar,
  `editor/card-tab`'s switches): `tests/test10a.js` checks [hand] during a tour (the flip card to the story, the tour going on) the hand
  starting about 2 cm away (60-130 px; the module says 88), its tip ending within 6 px of the ripple and the ripple on the preview's centre,
  then one click on the preview as a visitor's tap fires it and the same opening, never over the words told on any frame; a visitor's real
  touch on the card removing it and pausing, Resume going on; [scroll] every frame monotonic, eased (the first 15 % of its time under 12 %
  of the way), no frame over 12 %, 0.42-1.3 s, the pill near the bottom going down and near the top going up, gone after; [opening] the
  page's rectangle starting at the preview's and growing, the same for a visitor's real tap, back closing into the preview with the card
  where it was; [blocks] the before and after, the 3D model, the flip card and the gallery's strip changed and back, once per block per
  tour (a Request's block left to the visitor; its step made Normal, the hand shows it), never under a held finger; [focus] the bar in the margin (6 px from the block, its drawn
  height), 3:1 at its faintest light and dark, nothing outside the block darker (the test's own luma, before and during), Dim the rest
  still dimming; [reduced motion]; [editor] each of its rows by real clicks and its ▸; [switches] no Foldouts row on the Detail Card tab, One
  section open at a time closing the open section. `MUTATE=1 node tests/test10a.js` starts the hand on its target, makes the scroll a
  jump, drops the opening zoom, the blocks in use and the bar and dims the rest: the checks named [hand], [opening], [scroll], [blocks],
  [focus] and [reduced motion] turn red.
- *The state's roots and Undo / Redo* (`core/state`, `core/undo`, `core/util`'s paths, `editor/shell`'s one write
  point, `world/guide-button`'s Settings › The guide, `phone/settings`' Forget): `tests/test10b.js` checks [roots] no `S`, `D`'s parts
  named after their Unity homes, `P`, `ui`, `LAB`, a path naming its root; [undo] an Editor change by a real click is one step, the
  top bar's Undo showing the card as it was and Redo as changed, typing a field (real keys) one step for the whole edit, Ctrl+Z / Ctrl+Y
  outside the field showing the old and the new title on the phone, Ctrl+Z inside a field the field's own, the open point's tour still
  its written tour after an undo, at most 300 steps; [never] the visitor's choices on the phone (Settings › The guide, Dark: real taps),
  a tap on the grabber and the self-test's walk take no step; [visitor] Settings writes `P.guide`, never `D.guide`, the guide speaking
  at the visitor's speed and voice, Forget back to the author's. `MUTATE=1 node tests/test10b.js` makes the Editor's changes take no
  step: the [undo] checks turn red.
- *The local server and the assets out of the page* (`tools/serve.py`, `build.py`, `core/assets`, `mascot/azu3d`,
  `mascot/models`, `agent/agent`'s photo, `guidance/present`'s figure, `editor/shell`'s line): `tests/test10c.js` checks [http] the page
  from http://localhost:8642/lab_src/ under 5 MB, every `assets/` file it names answering; [glb] the 3D mascot's model loaded from its script (`.glb.js`), parsed
  and drawn; [photo] Photo of the view reading its canvas back (a JPEG); [figure] the mascot's picture measured from its pixels;
  [local] this computer (labLocal); [file] opened from disk the page running with its 3D mascot (from its script) and no line, then a photo
  asked for not sent and the Editor's one line "Open with tools/serve.py for Photo of the view and the measured mascot". `MUTATE=1 node tests/test10c.js`
  makes the line never show: the last [file] check turns red.
- *The screen router, the devices and the publish* (`screen/router`, `screen/device`, `screen/explore`,
  `tools/publish.py`): `tests/test10d.js` checks [order] a marker opening the card (the sheet, no screen change), a page and its back
  arrow (a screen returned to leaves the history), Explore from the wall's button and back; [back] the top overlay first, then the
  sheet, then the screen before, then nothing; [overlays] Settings by the card's chrome, the ✦ menu and its Ask about the view by real
  taps, in `ui.overlays` in order, no flag of their own; [event] one `screenChanged` per change, none for the same state; [routed] the
  check's count 0; [explore] the non-AR path by real taps: No camera, Explore (no wall, every point with a card in the wall's order), the
  Torreão's card at Full, its tour from the hero's Start until the guide speaks a line, back and the card's close to Explore, Camera
  back to the wall. `MUTATE=1` makes back ignore the overlays, tells every change twice and never turns the camera off: [back], [event]
  and [explore] turn red. `tests/test10e.js` checks [buttons] W's device buttons by real clicks (a click picks, a second turns), [size]
  each device's size and its frame scaled to fit, [stops] the card's stops in portrait by the test's own arithmetic (Peek H - 64, Half
  H x (1 - Half max), Full 0, closed below), [land] landscape's full-height side sheet at the right, hidden when closed, [guide] the tour
  from the hero's Start with its dock and the card inside the phone, in every device; `MUTATE=1` never recognises landscape: [land] turns
  red. `tests/test10f.js` stages the publish list in a temp folder and opens it at a host that is not this computer: [list] its files,
  never out-private, a packed set by its packs, within the limits; [page], [voice] a recorded line from its pack plays, [music];
  [served] every file an extension the host serves (the models as `.glb.js`), [glb] the chosen model from its `.glb.js` with no `.glb` in the layout and
  no other model asked for; `MUTATE=1` leaves the packs and the models' scripts out: [voice] and [glb] turn red.
- *The one voice service and its coverage* (`services/voice`, `services/voice-live`, `services/voice-coverage`,
  `editor/guide-voice`, `world/guide-button`'s Settings › The guide, `guide/controls`, `guide/game-ask`, `guidance/catalog`'s `gdPace` and `gdRatio`,
  `guidance/present`'s split lines, every module that says a line): `tests/test10l.js` (Node, no browser) runs the resolver
  `guideVoiceFor` on every rule: [order] a line recorded, live, then the phone's voice or Silent; an answer live first, never Silent; [live]
  the live voice from the set (Azure, ElevenLabs, Edge as Azure, Gemini as Ryan / Duarte) or the provider the author names; [keys] no key,
  the published Lab; [device] the author's device voice or the best; [visitor] an offered set replaces the author's, the phone's voice
  speaks the answers too, a set not offered or a voice not offered is ignored; [speed] the visitor's, Off, the AudioSpeedRule lists, the
  chip's Next; [label] the set's name, a stand-in said. `MUTATE=1`: [order], [live], [visitor] and [speed] turn red. `tests/test10m.js`
  by real taps: [every] Settings › The guide › Sonia · Raquel changes every speaker (a step, a tip, a beat, an answer, the tour's end,
  Back to the game; `voiceNow()`), D untouched, and the phone's voice moves them all to the device, the answer included; [forget] Forget
  clears `P.guide` and Ryan · Duarte speaks again; [keep] Pause / Play, 10 s back, the speed chip and Back to the game keep the recorded
  source, the clip at its word; [published] no live voice in the published Lab, labelled; [audience] the scope bar's and Settings'
  Fun leave D unchanged, D.guidance included (Fun's Talkativeness cells read with `pv`). `MUTATE=1`: every group turns red. `tests/test10n.js`:
  [offer] every voice offered covers 100 %, one line short leaves the offer and Settings, ElevenLabs and Edge developer-only; [edit] a step's
  After the gesture typed (real keys) shows in Coverage with its owner; [composed] the live lines with how and owner, the bounded counts
  recorded, the quiz's score and Don't say it!'s callback and false taps said as their own lines; [owners]; [script] `voicebench/script.json`
  is the registry. `MUTATE=1`: [offer], [edit], [composed] and [owners] turn red.
- *The language service and the voice's Editor and Settings* (`services/language`, `phone/settings`, `phone/preview-bar`,
  `editor/words-tab`, `editor/guide-voice`, `editor/app-tab`, `world/guide-button`): `tests/test10o.js` (Node, no browser): [resolve]
  `langResolve` over every rule (the pick offered or not, the phone's exact locale, its code, another region with Use it / The fallback,
  Opens in = The fallback, a fallback the wall lacks, pt-BR as a wall language, an empty list); [word] `wordFor`: the language's text or nothing
  (an empty word shows nothing, no other language stands in; blank is empty; a list per language, an empty one []; no entry: the key); [format] `fmtNum` 1,5 / 1.5, `fmtList` with the tour's "and", the serial comma only in English,
  French's own "et"; [packs] the plain form for a language with no pack, the missing parts, `withLang` put back even on an error, nothing
  emitted. `MUTATE=1`: [resolve], [word], [packs] turn red. `tests/test10p.js`: [click] Settings › Português by a real tap: the panel,
  the hero, a tour step's caption and the speed chip 1,5×, a tip, the tour's end, the phone's lang pt-PT, the recognition's and the AI's
  locale; [forget] Forget brings the opening language back; [phone] the preview bar's phone at pt-BR opens in Portuguese, Same language
  another region = The fallback English, Opens in = The fallback English, each with Undo; [locale] a locale picked reaches the phone, the
  AI and the recognition, Undo; Ready for visitors; [nopack] French added by real clicks: Not ready, no grammar pack, a name as written,
  "et", 1,5, the automatic tour's facts read plainly; no right-to-left language to add; [sweep] the Portuguese sweep over the card's stops,
  the story page, Contents, Settings, Explore, a tour step, a tip and the tour's end: no text all in English. `MUTATE=1`: [click], [phone],
  [nopack], [sweep] turn red. `tests/test10q.js`: [editor] Voice and guide's rows in order, every label whole, every keyed row with its
  ▸, Coverage's ▸ on its line, Offered to visitors; [set] the voice set picked reaches the phone and Undo returns it; [offer] App ›
  Settings › The voice Off: no voices in Settings and the visitor's voice gives way, the language Off, each with Undo; [mascot] offered,
  turned Off by the visitor (a real tap), Forget, not offered; [carry] Don't say it! said once reads "once" / "uma vez", recorded in
  both sets, and `inventory.json` lists no `D.guide.voiceSet`. `MUTATE=1`: [set], [offer], [mascot], [carry] turn red.
- *The card's chrome* (`components/card`, `components/surfaces`, `card/chrome`, `card/chrome-pinned`, `card/peek`,
  `card/sections`, `card/controls`, `card/contents`, `card/locate`, `card/pages`, `phone/sheet`, `editor/texts`, `editor/focus`):
  `tests/test10z.js` (about 95 s): [chrome] the 17 chrome parts each drawn by its registry component in Premium and Playful x light and
  dark (real clicks on the scope bar), every colour, font size, corner and padding they paint a resolved token, the bar with no inline
  style and no class but the registry's; [rows] each part's foldout on its index node (4.1, 4.2, 4.6), opened by a real click, rings its part on
  the phone, 1.2's reference rows, no TODO line for a part that is built; [targets] the back button, the page chips, close and settings 48 pt each (a
  real click near the back's edge goes back); [clear] at Half and Full, 7 scrolls each, nothing floating over the words above the bar
  (I6); [dev-only] the demo tile absent in the visitor's view, present in the Editor's (I7); [labels] the nav bar the hero shows (barAfterHero)
  keeps `--ts-navbar-gap` between its labels, tight (13 px) for PT at L and Playful PT at M (calls 91 a, 93 a). `MUTATE=1` turns every check red.
- *The global styles and the blocks* (`core/theme`, `components/media`, `components/surfaces`, `components/type`,
  `card/blocks`, `card/elements`, `card/card-base`, `card/hero`, `card/pages`, `core/base`, `editor/app-tab`, `editor/shell`):
  `tests/test11a.js` (about 55 s): [tokens] each G1-G12 token and role with its approved value in Premium and Playful
  x light and dark, read on the phone, and each role through its Editor row (Control edges, Block cards, Shadows, Density) by real clicks;
  [media] every block picture of the demo card drawn by the Media frame, no radius of its own, the dim clear in light and 8 % in dark, the
  app's Arch and Bleed reaching the Story's picture; [edge] the answers, options, choices, segmented and chips on --ts-control-edge, 3:1 or
  more on the rendered pixel in the four looks, Quiet the hairline again; [floor] nothing under 13 px at Text S and no px font size in their
  style files; [knobs] Compact reaching the block padding and the gutter, Roundness and Block cards every block radius, Shadows
  Off every block shadow; [status] Verified and Draft badges, the quiz's ✓ and ✗; [dense] the Status scale, the viewer's counter, the
  Hold ring's word and the picture tags at Text L in the four looks; [rows] their rows on 1.2 and their click counts. `MUTATE=1`:
  [tokens], [media], [edge], [floor], [knobs], [status], [dense] turn red.
- *The card's states, cues and panels* (`card/states`, `card/hints`, `card/terms`, `phone/settings`, `audiences/*`,
  `screen/explore`, `components/type`, `components/talk`, `components/lists`, `components/registry`'s icons, `editor/app-tab`'s Fonts and UI
  icons): `tests/test11b.js` (about 4 min): [states] each loading look, the banner, the toast, the done button, the bubble, the empty
  and lost states drawn by their registry parts in the four looks (real clicks on the Editor's looks and Try), on their tokens, and no
  literal in `card/states.*`; [cues] the tip the message, the ring the halo ring, the glow the ring tint, the sweep and the slide one pulse
  on the swing curve, Reduce Motion (a real click) turning the ring and the glow still, the tip a fade, the sweep and the slide skipped,
  the AR scan's loops stopped under Reduced and Calm; [terms] the popup's CSS out of `editor/` and read by the ratchet, a real tap on a
  word opening the anchored Panel on its tokens in the four looks; [panels] Settings, See it as at Text S (13 or more), Who's exploring
  with the Family ornament, Explore, each by real taps on their tokens; [assets] 1.2's Fonts and UI icons reached by real clicks
  (counted), each Aa in its look's font token, every icon uiIcon()'s, no inline <svg> icon in their files, no TODO line left for them.
  `MUTATE=1`: [states], [cues], [terms], [panels], [assets] turn red.
  `tests/test11c.js` (about 2.5 min, in the core set) and `tests/test11d.js` (about 3 min): [reach-card] the reach test's card half
  (COMPONENT_MAP §4; one module, `tests/reachcard.js`, in two files to stay near 3 min each): every card part of §4's table read with the
  scope bar's real clicks, each value equal to its resolved token: 11c in Premium and Playful x light and dark, with the fixed values
  the same in light and dark, a static scan of the listed parts' rules for literals, and §4's table and the parts one list; 11d at Text S
  and L, as Family and Expert and under Reduced (a part §4 marks "--" for an option skipped there), the loops still under Reduced, each
  value following its token when the token changes. [reach-blocks] every block kind's values (its parts in the block registry, one entry
  per kind of the block library; the build fails a kind missing there) read on the demo card in the same profiles, each equal to its token.
  `MUTATE=1` (the Settings sheet's ground and the quiz's question written as literals) turns [reach-card] and [reach-blocks] red.
  `tests/test11e.js` (about 1.5 min): the global styles G13-G24, the guide's Settings groups, the guide's panels: [chips] G13 the
  page chips' ✓ without a dot (the Section dot row's real clicks), the kit's filter chips with theirs; G14 an overflowing row's edge fade and
  end padding, gone at its end, none on a row that fits; [fade] G15 the top band on --ts-fade-card in light and dark; [cues] G16 the cue tint
  60 on the bar's ring, G17 Reduced holding the ring still then fading it, G18 the tip on Ink and a toast on glass; [loaders] G19 the hairline
  skeleton, G20 the Tiles option by real clicks, G21 the tonal done; [segmented] G22 no word broken at Text XL and a list of rows with a ✓
  when a word does not fit, G24 the thumb's control edge at 3:1 on the rendered pixel; [labels] G23 Settings' labels capitals in Premium,
  sentence case in Playful; [settings-guide] the guide's groups in the named slots on the segmented and the switch, each changed by a real
  tap; [dock] no literal in the guide's panels' CSS and the dock's parts on their tokens in the four looks; [floor] the hero's Start and the
  Guide block 13 at Text S; [icons] no inline <svg> icon in the guide's files. `MUTATE=1` turns every group red.
  `tests/test11f.js` (about 1.5 min): the guide's parts on the registry: [guide-parts] each part of the dock, the beat card, the toasts, the tour end, the game row, the ✦ menu and Ask about the view carries its component's class, and one option of its component (a real click on its row in App › 1.2) changes it on the phone; [reach-guide] those parts read their tokens in Premium and Playful x light and dark; [cchips] Ask about the view's suggestions are chips (44 px hit areas, the chip's ground and words, a real tap asks); [dock-xl] at Text XL the open dock's eyebrow overlaps no control and is whole, in the four Looks; [sicon] the section icons are uiIcon()'s; [cchips] also the chips whole and side by side, [ask-words] the Ask button's words whole (a full-width Button wraps them) and [beat-card] the beat card's floating padding, gap and overlay elevation. MUTATE=1 turns each red.
  `tests/test11h.js` (about 50 s; Node, Python and one browser walk): the regions and the ratchet: [ratchet] the theme's
  ratchet on a fixture in a temp copy (one literal of each kind fails, named; a literal in a comment, a zero duration not counted;
  `easing:"cubic-bezier(` once; the json the regions alone, written only when missing; `{}` strict; a json naming literal counts re-allows
  none; `--lower` never raises; a new region an increase; an open marker fails);
  [regions] every region pair closed, and in ten phone states (the wall, the card, Settings, the tour and its dock, the tour's end, a
  beat with the Editor's chip, the OS alert and Settings stand-ins, Who's exploring, the Demo screen) no element inside the phone takes a
  style from a `LAB ONLY` rule but inside a Lab mark (a class or id only `LAB ONLY` rules name); [art] `mascot/play.js`'s `DATA` region
  builds `AZPROPS` from the props' palette `PROP_ART`, the page uses them, and every prop rasterised is 0 px from the recorded base
  (f4aae3c, read from git); [dead] `.vseg`, `.gdmove`, the removed mascot sources' names and `.bt-bar`'s `4s` absent, referenced nowhere;
  [lint] the Unity lint skips `LAB ONLY` and reads `DATA` (a fixture), and every rule it skips styles no phone element. `MUTATE=1` turns
  every check red (an earlier ratchet and lint from git, a phone rule wrapped in a region, a palette colour changed, the dead code put back).
  `tests/test11i.js` (about 1 min; Node and one browser walk): the phone's literals on the tokens, G31 and G36, the focus
  ring: [long] `--ts-duration-long` 1.1 s (0.2 s Reduced, 0 Cuts) and the glint, the mascot's walk and the demo finger reading it;
  [motion] no duration, curve, colour or small-size literal in its files (the ratchet's patterns), the ratchet below its recorded
  base, and the changed values on the phone equal to their tokens (the page's opening 500 / closing 360 by a real tap); [focus] a real Tab
  onto a phone button rings it in the accent, Halo (a real click on App › 1.2) the same full accent with the cue's tint as the halo's, the accent 3:1 on every
  ground in the four looks; [floating] the beat card the Bubble's Floating form, no guide rule on its room or depth, 1.2's Form row moving
  the other bubbles only; [darkpanels] no `D.guide.darkPanels`, the guide's panel and teleprompter Aurora and the tour end None in dark,
  1.2's row changing the guide's only, the Guide tab's reference row going to 1.2; [shadows] present.css's depth shadows on the tokens and
  tagged, every `@keyframes` tagged, no shadow on the strip in dark; [clicks] the clicks to the two rows from a fresh tab (2 and 3).
  `MUTATE=1` turns each group red.
  `tests/test11j.js` (about 40 s; Node, Python and one browser walk): the Halo ring, the reactions' home, the ratchet at
  zero, publish running the checks: [halo] a real click on App › 1.2 › Focus ring = Halo and a real Tab onto a phone chip, in Premium and
  Playful, light and dark: the ring the full accent (2 px, alpha 1), 3:1 and more as seen and on every ground; the halo one element on
  the ring's outer edge, the render outside the ring tinted and the gap inside it untouched; Accent the default, no halo; [reactions]
  every reaction rule and keyframe in `mascot/reactions.css`'s DATA region, once, none elsewhere; the 3D Azu's live canvas and the
  still on the same name, length, curve and count for each, the recorded base's (git); [zero] the four literal kinds 0 in every file, the
  json the regions alone, a literal added outside a region (a temp copy) failing even when a json names an allowance; [publish] on a temp
  copy of the Lab (its layout: `lab_src/`, `voicebench/` with `pack.py`, `music/`), `publish.py --stage` stages when the checks pass and refuses (nothing staged, the check named) when the ratchet fails.
  `MUTATE=1` turns each group red.
  `tests/test11k.js` (1 s, Node): the scope core (`core/scope.js`), about 40 rows: [declare] by kind (design =
  Style · Mode, words = Language · Audience) or the row's own dimensions, "*" one key or index, the shipped declarations; [key] only
  the field's dimensions, in the fixed order; [read] the Fun cell for Fun, an empty cell empty (never another option's), a dimension a
  field does not vary by ignored, a plain value in a declared field an error; [write] For everyone (the default fill, "Filling an empty
  field") fills the EMPTY cells only, Only this option one cell, a clear its own cell only (never copied), later
  edits reach only the cell edited, Only this option one cell, "at" another option's cell; [cells] one per combination, the options
  data (an audience added gives an empty cell), scopeEmptyAll every empty cell of the fields set; [expand] plain values into every cell, "*" over a list, a wall field not set left
  absent. `MUTATE=1` (an empty cell falling back to another option's value, the fill copying over values) turns [read] and [write] red.
  `tests/test11l.js` (about 45 s): expand-all: [same] for all 48 combinations of the options (style x mode x
  audience Expert · Fun x visit length x language) the phone's signature (the self-test's `modelSig`: card, demo, story, gallery; the
  root's theme classes; the mascot) equals the one recorded on its base commit with its three audiences turned into Expert · Fun
  through its own data (Expert as its Explorer with Expert's words, Fun as its Family; `tests/test11l_base.json`; `RECORD=1` with
  `LAB_PORT` on a copy of that commit writes it), so the migration changes nothing else; [one] one cell written with Only this option
  (the divider for Playful · Dark, the accent for Premium · Dark, the mascot for Expert) changes exactly its own combinations, and put
  back all 48 match again. `MUTATE=1` (a section's start
  read as the raw field, its move to `pv` skipped) turns [same] red.
  `tests/test11m.js` (about 25 s): the scope bar and the one profile, by real clicks and
  taps: [bar] the five tabs list only their options, one default each, no All, Text size and Reduce motion apart with the rows "A pick
  in the phone's Settings" and "Filling an empty field", no view-only mark; [follow] the phone follows each tab, Expert not locked;
  [settings] a Settings pick moves the bar, and on Only previews it holds, its edits landing in the bar's cell (Back to the bar);
  [phone] a follow pick shows as followed ("· Phone"), Fun leaves the style and the visit length; [edit] off a default a click on
  a row lands in that option's cell, one Undo step, Undo puts it back, a 1.1 default moves the bar; [words] Settings' groups in W's order in EN and PT, the bar's option words from the word table, no Appearance / Time /
  System / Follow the phone, the guide's Captions bar; [names] no `"look|`, `"Appearance"`, `appearance_`, `time_` or `profileBar`
  in src/, the knob `style`, neither of the framework's two retired keys. `MUTATE=1` (a Settings pick always held; an edit landing in
  the phone's cell, not the bar's) turns [settings] red.
  `tests/test11n.js` (about 65 s): editing on any option and the dimensions independent, by real
  clicks, keys and taps: [edit] on Playful · Dark, Shadows › Strong lands in that cell only and the phone shows it at once; [undo] the
  Undo button reads "Undo: Shadows → Strong (Playful · Dark)", Undo puts the cell back, Redo names it, an undeclared change reads
  "Undo"; [fill] For everyone fills only empty cells, Only this option writes one, a clear (Delete) is never copied; [warn] an
  emptied cell (Top band, Premium · Light) shows the ⚠ (passive, its tooltip the options and the style's value) and "⚠ 1 empty", the
  list names it and opens its row on those options, the phone shows the style's own Fade there, filling it (Glass) clears both; the Guide tab's draw within 10 % of the draw
  without the ⚠ check; [indep] a new visitor and Fun on Premium · Classic, Mode's default Phone, Expert not locked, the audience
  changing neither the style nor the visit length, Settings' Style Premium · Playful, 1.1 without the audiences' Style and Visit
  length; [names] no `lengthLocked`, `length_locked`, `style_auto`, Style "auto", length follow pick or view-only line in src/.
  `MUTATE=1` (the fill overwriting, Fun setting the style, the Undo label without its options) turns [fill], [indep] and [undo] red.
  `tests/test11o.js` (about 25 s): design only by Style and Mode, by real clicks and a real key:
  [playful] on Playful · Light, App › 1.2's Accent Garden, Roundness Sharp and Glass Blurred camera each reach the phone at once (its
  class and token), in that cell alone, no style pick over a cell; [design] Expert and Fun (the bar) change no class,
  token or ornament of the phone in Premium and Playful, Light and Dark, and 1.1's audience foldouts have no Roundness, Density nor
  Ornaments; [migrate] every design field (the card's named looks, each section's start) declares Style · Mode with its four cells,
  each the shipped value, and a table keyed by the three earlier audiences is re-keyed on load to Explorer's of its style; [empty] Delete on
  Accent (Playful · Dark) leaves the cell empty and the phone on Playful's own Cobalt, the ⚠ reading "Empty for Playful · Dark: uses
  the Playful style's value.", an empty component option shows its style's default, an empty word is "" with the "sees nothing" ⚠;
  [names] no audience roundness, density or ornaments, no style option's picks or reader of one over a cell, no `aud-` class in src/.
  `MUTATE=1` (a style's own option over the cell, Expert's Sharp, an empty design cell showing nothing) turns [playful], [design] and
  [empty] red.
  `tests/test11p.js` (about 25 s): the audiences Expert · Fun and one Editor redraw on load,
  by real clicks and taps: [load] from navigation to the load event the Editor is drawn at most twice (counted on `#ed`), the late
  arrivals fold into one draw after it, and every tab draws (a click on each); [names] the bar's Audience tab, 1.1's audience foldouts
  and visitor's defaults, Settings' Who's exploring? and onboarding show Expert · Fun / Especialista · Diversão with their lines,
  Expert the default, Skip on it; [words] every field's words (the story, the guide's steps, the guidance lines) for Fun equal
  Family's on the base commit and for Expert Expert's, EN and PT, against `tests/test11p_base.json` (recorded on the base commit's copy: Fun's
  raw text exactly, Expert's as read, the glossary's mark on "corner tower" its one raw difference); [values] Fun = Family's values
  at the base (Lively, the Family preset, every guidance item), Expert = Explorer's (the quiz shown), the quiz block shown for both on
  the phone, the simulator's "Fun on a Solemn wall"; [rekey] an older config's explorer / family / expert cells re-key on load
  (Expert takes Explorer's, Fun Family's, the earlier Expert's dropped), a table on Expert · Fun left as it is; [none] no family or
  explorer audience in src/ but the one migration rule, nor in the page's lists. `MUTATE=1` (Fun falling back to Expert's words,
  Expert's hidden quiz kept, each late arrival redrawing on its own) turns [words], [values] and [load] red.
  `tests/test11q.js` (about 75 s): the word boxes, by real clicks and keys: [box] on EN the Story
  paragraph (the Ribeira Palace's r2) is one box with the EN text, labelled "Text", the PT text under it read only, on PT the reverse;
  typing on PT (real keys) changes only `.pt` and the phone on PT shows it at once, one Undo step; [pairs] across every tab (every
  foldout and every part's words open, a written step, a term, the Header page) no row labelled "· EN" / "· PT" and no EN / PT column
  but the Texts check's; [other] the bar's "The other language under a word" on Hidden (a real click) takes the line from under every
  box (Places, the Guide tab), Shown brings it back; [empty] the PT word emptied (Ctrl+A, Delete) shows nothing on the phone on PT, a ⚠
  on its row, +1 on the bar's "⚠ n empty", whose list names it and opens its row; EN untouched; no "missing" mark on a part's words;
  [widget] every input, text area and select bound to one language carries `data-kw` (the two tables that compare the languages on
  purpose and the Lab's browser voice per language apart), and only `editor/kit.js` writes it. `MUTATE=1` (a box writing both
  languages, a "Name · PT" row kept, the line ignoring Hidden) turns [box], [pairs], [widget] and [other] red. (Read on Expert, the
  default audience: the paragraph's cells are `en|expert`, `pt|expert`, …)
  `tests/test11r.js` (about 30 s): words by audience, by real clicks and keys: [cells] every
  declared content word a four-cell table (en|expert, en|fun, pt|expert, pt|fun), each cell through `pv` the same as the phone's
  reader (`wordFor`), every family declared once by its kind, the interface words two cells; [edit] the bar on Fun · PT, real keys in
  the Story paragraph's box change only `pt|fun`, the phone on Fun · PT shows it at once, Expert · PT keeps its text, one Undo step;
  [fill] For everyone fills the other audience's empty cell of the same language only, never a cell with words, Only this option
  keeps it in its cell, a clear never copied; [same] every word `test11p_base.json` pins, Expert and Fun, EN and PT, as recorded;
  [draft] the AI draft's mark on its cell's box only, Still right (a real click) clears it; [list] one word of each listed
  family emptied for Fun · EN: the bar's count +8 and its list, the Texts check's Empty and each row's ⚠ agree, the phone on Fun shows
  no hero title; [none] no `D.words.ov`, `setOv`, `ovMap`, `ovState`, `hashOf`, `OV_BASE` or `|| x.en` in src/, no reader iterating a
  word's keys, no 3.3.9 in the tree or the index. `MUTATE=1` (an edit writing both audiences), `2` (Fun falling back to Expert's
  cell) and `3` (the topic names left out of the count), one a run, turn [edit] / [fill], [list] and [list] red.
  `tests/test11s.js` (about 2 min): what shows as tags: [same] for each of the 6 combinations
  (Expert / Fun x Quick / Classic / Deep) the phone shows what it showed on the recorded base (`tests/test11s_base.json`, `RECORD=1`):
  the card's blocks and story rows, the tour's steps in order, Tell me more's pace for a tour lover, the places (pins, Near); an older
  config (a block and a row hidden for Fun, a skipped step) migrates on load and shows the same; [tags] one tag shape on blocks, rows,
  steps and places, a new block (a real click) for everyone, the one reader alike for every kind and the phone following it for each;
  [edit] real clicks on the quiz block's Fun and a step's Deep only hide them on the Fun phone and Classic's tour at once, one Undo
  each; [signals] the chip on restricted items only, the rows the bar on Fun · Quick leaves out dimmed with their reason; [long] A
  first sentence over the limit: Kept whole says Expert's r2 in full with its "runs long" mark, Cut with "…" cuts it; [none] no
  hidden[, step len, shortTour, deepDive or Keep / Skip store in src/. `MUTATE=1` (the reader ignoring the audiences, Deep-only shown on
  Classic, Kept whole cutting) turns [same], [tags], [edit] and [long] red.
  `tests/test11t.js` (about 7 min): the guidance's own columns on the framework's dimensions,
  and Talkativeness: [same] for each of the 6 combinations Simulate a visit gives every scripted visitor the
  base's timeline and a tour's plan is the same, and every guidance word Expert and Fun hear in EN and PT is the base's
  (`tests/test11t_base.json`, `RECORD=1` from the shipped defaults: the developer approves the timelines); an older config (Per audience
  lines, an item's audience, a beat's audiences and tour length, the three caps, a section's shown) migrates on load and gives the same;
  an older config's Guidance level, Talkativeness, breathing room, limits, kinds' caps and gaps, Mix and audiences' levels migrate into
  the pace's and the ratio's cells (each audience the set it had in force), no key of the older config left; [pace] the pace typed with the bar on
  Fun · Quick (real keys) writes that cell only, Fun · Quick's simulated visits keep every two tips that far apart, every other
  combination the base's, one Undo; [ratio] Content's weight at the start typed with the bar on Expert · Classic brings Content's first
  tip earlier there, every other combination the base's; [words] a tip's Says typed on Fun · PT by real keys writes its pt|fun
  cell only, no Per audience line or "+ Expert / + Fun" button; [tags] a real click tags Tap a marker Expert only: it never plays
  on Fun (the simulator, the scheduler's reason), its chip and its dimmed row; At most a tour edited on Quick (a real key) changes
  Quick's cell only; the group's Shown gates the tour's plan; [less] Show less on an App tip (real taps) opens the Tips levels, the
  level picked is the one Settings › Tips shows and the scheduler reads, never on a Content or Fun tip; the link ends the words' row: Ask about the view's bubble keeps its place, tail and height as without the link (one row, and two rows with
  room), the link wraps to a row of its own at the words' left edge only when the last row is full (one row taller by its own line),
  its tap area its own (grown right, up and down by --less-r, -u, -d, never left over the words), the touch target each way,
  hit inside its four edges and by a real tap above the link; [section] Stories tagged Deep
  only leaves the card and the bar on Quick, its chip and dimmed row, back on Deep; [azu] the mascot 0 px over the words at Expert's
  r2 step (light, dark); [none] no `auds`, `saysAud`, `tourLen`, `perQuick`, `perDeep`, "+ Expert / + Fun" button, the introduction's
  review flag or a section's `shown` in src/; no preset, Talkativeness multiplier, audience's Guidance level or kind's cap and gap in
  src/ or in the page, App › 1.1 with no Guidance level row. `MUTATE=1` (a guidance item that ignores its tags, a pace number written to
  every visit length, Show less writing a value Settings does not read, Show less on a row of its own, the pace read from Expert's cell
  for everyone, the ratio ignored) turns [same], [tags], [less], [pace] and [ratio] red.
  `tests/test11u.js` (about 1 min): "varies" on every declared row (`editor/kit.js` rowVaries, kVaries,
  kWordVariesCells): [varies] App › 1.2 › Chip › Selected with every cell Tint has no mark; Fill clicked with the bar on Playful marks
  the row on Premium too, passive (a span, `.rvaries`), its tooltip naming the options and both values in the row's words; 7.4 › The
  quiz promise's Says, the same for Expert and Fun and differing only between EN and PT, is marked on neither language; its Fun line
  typed differently (real keys, the bar on Fun) marks it on Expert too, the tooltip naming both audiences' words; 7.3 › At most a tour
  with every visit length 3 has no mark, → on Quick (a real key) marks it, ← back clears it; The pace marks itself from its path, The
  ratio passes its 6 paths (one mark each); the mark never makes a row taller (`editor/kit.js` kVariesPlace,
  kWordMarks, rowWarn): [height] after a real key marks 7.3 › At most a tour on Quick, on every tab at level 9 every row and table row
  that shows the mark is as tall as with every mark hidden and no row moves; no mark covers its label's words or chips, its ▶ or the
  control; Accent's mark sits after its words, At most a tour's at the edge before its slider, Roundness's after its words (its P hidden); the quiz promise's
  Says has its mark in the row's label cell, on the line of "Says", the box's top unchanged; [warn] the ratio's App · At the start
  emptied on the bar's options gives the ratio's row one ⚠, the cell's; [cost] on every tab (level 9) the mark's own time inside the draw is
  at most 10 % of it (or 2 ms) and its placing pass at most 10 % (or 5 ms), each tab's draw printed. `MUTATE=1` (the mark ignoring the
  cells and a word counting its languages; no placing pass; the row-level ⚠ from a table's first path; or one of them,
  `MUTATE=varies|height|warn`) turns [varies], [height] and [warn] red.
  `tests/test11v.js` (about 1.5 min): the effects foundation (`core/effects.js`, `editor/looks.js`, `tools/effects_check.js`),
  Show less's control and the P tag: [resolve] a use's values from its look and the intensity (Strong scales a wall use's strength knob, never a
  card use's); over every look x level x Fades / Cuts x floor (2400 cases) the gate is never louder than its floor nor than the level
  before; Reduced gives Rise no travel and the fade's duration (Cuts: 0); a real click on the preview bar's Phone motion puts every
  entrance on the card in its Reduced form and stills the wall's pin, and back; [library] Library › 5.2 › Looks by kind by real clicks:
  15 kinds counted, Birds over the roofs used by 1, its How many typed (a real key) reaches the look and the wall's use, one Undo puts
  both back, a kind homed elsewhere links to 4.4, a use's Go to opens Places › The wall; [build] the effects check passes on the tree,
  fails a copy where Rise lacks Calm (named) and a wall over its budget; [less] "Tap here." in each Show less look and a long tip: the
  control at the end of the last line, smaller than the words, 4.5:1 or more, a real tap on each word's middle never opens the Tips
  levels, a real tap on the control does; a tip the visitor asked for shows none (On help the visitor asked for: Off), and does when On;
  [p] the tag is P with its tooltip; Roundness hides its P, "varies" after its words; Glass keeps both; no row needs the dot. `MUTATE=1`
  (the gate ignoring the level and the floor; the resolver reading copies taken at load; the check not asking for Calm; Show less's
  44 x 44 tap area; P never hiding; or one of them, `MUTATE=resolve|library|build|less|p`) turns every section red.
  `tests/test11w.js` (about 30 s): W's world on the effects foundation (`world/geometry.js`, `world/places.js`,
  `world/world.js`, `world/wall-life.js`, `world/on-tap.js`, `editor/world-rows.js`), on the Lisbon 1755 wall: [draw] every shown
  place's point and region looks come through `effectResolve` in one frame; the wall ink on the Twin-tower church's outline and its
  point drawn; the outline's own pick of the quiet look takes the ink off, its pick back puts it back; the ink the same in light and
  dark, the label chip following the theme; under Reduced every point and region look in its quieter form; [life] the uses play
  (birds, guest, curtain, the night facade); never more loops at once than the policy (3, then 1 with a use waiting); Reduced and Calm
  still every loop, Reduced shows the night facade at once, Calm keeps it; [tap] a real click on the Twin-tower church opens On tap in
  its look (Immersive: the picture, Story, Tour, Ask); a real click on Story opens the card at its opening stop; a drag opens nothing;
  a click on the empty wall closes it; the Arched gate shows a chip and a capsule; a pulse becomes its ring under Reduced; [labels]
  every row of the world's parts (2.4, 2.2, 3.1, 3.3.3, 3.3.5, 1.3) and of Library 5.2's Wall Life looks has a word label, and the
  forms read in words; [regress] the World Lab's regress checks for these parts, ported (the wall to the phone and back, corner
  smoothing, the wall ink in both modes, brackets and spotlight looks, five point looks and the Glass chip default, every level's point
  pick, the badge marks per condition, the fallback to the wall's default region look, the six Wall Life templates, the shutters on
  focus). `MUTATE=1` (a place's look read straight; the director ignoring the policy; Story opening nothing; a knob's label its code
  name; no corner smoothing and the inverse projection off; or one of them, `MUTATE=draw|life|tap|labels|regress`) turns every section red.
  `tests/test11x.js` (about 55 s): the panorama the Lab opens on, Main AR, the camera, B's markers, Explore and Coming soon
  (`screen/main.js`, `world/pointing.js`, `world/camera.js`, `world/markers.js`, `screen/explore.js`, `card/states.js`): [open] the Lab
  opens on the Lisbon 1755 panorama, screen `main` (no `card`); the Ribeira Palace is the point with B's card on it; a real click on its
  point opens On tap and on Story the card at Half; the Wall switch goes panorama › Ribeira › Belém › panorama; [chrome] the search, the
  bar (Explore, the ✦ in its middle slot, Settings) and the pointers in Premium and Playful, light and dark; by real clicks the search
  finds a place (camera turned, On tap open) and hands a question to Ask about the view; the filter's chips dim the others and the
  pointers follow; the bar's Explore and Settings; the zoom buttons; turned away, the hint and the mini-map, a tap on the map turns back;
  a pointer turns the camera to its place; [camera] a side view turns the picture and moves the points; a lifted On-tap part (Floating
  panels) moves apart from its place with the needle between, a flat one does not; a real click from the side hits its place; [markers]
  B's two markers drawn by the point looks through the resolver, a level's pick changes the drawing, Locate's found ring plays (blinks
  under Reduced); [explore] without the camera Explore is home (Places, Tours, no Games or Moments, no Ask row), its search filters, a
  Places row opens the card at Full, a Tours row plays the tour on the rest view of the wall's photo (call 106 a), closing or the tour stopped goes back to Explore; [soon] a place not ready shows its
  badge, a real click opens its card's Coming soon state, Back to the wall closes it; [regress] W's checks for the screens and the camera
  (unproject inverts the projection from the side, the needle on its marker, pointing off / best / all, a bar of one button hidden, the
  hint only when away). `MUTATE=1` (Story at Peek; no bar buttons; the camera ignoring its pose; a marker's look read straight; the camera
  always on; Coming soon opening nothing; the inverse projection off; or one of them, `MUTATE=open|chrome|camera|markers|explore|soon|regress`)
  turns every section red. The bar's You opens You; the preview bar is docked above the phone.
  `tests/test11y.js` (about 100 s): Start, Onboarding's Choose among the first pages, Settings and You, the album, the
  wall's labels, Explore (`screen/start.js`, `screen/choose.js`, `phone/settings.js`, `screen/you.js`, `screen/album.js`,
  `world/labels.js`, `screen/explore.js`): [start] "Start the app" shows Start, a real click on Start hands over to Hello; [onboard] the
  first pages are one set (Hello, Choose, the camera, the wall), real clicks on Choose set the style, the audience, the visit length and
  an interest, the scope bar shows them, Let's go answers Who's exploring; One question per page splits Choose and Who's exploring alone is
  the first card's own screen; [you] the bar is Explore · ✦ · You, You opens, its Settings row opens W's areas with The guide among them,
  On tap's Save lands in Saved and its row turns the phone to the place with its tap; [album] in Playful a real click on Story counts the
  place found and shows the sticker, the album and the card's Collect show the same count, Collect opens the album, in Premium no album;
  [labels] across the panorama (phone upright and turned, the four looks) no two labels overlap and none is cut at the screen's edge, with
  Displacement Off some overlap, labelsPlace separates two labels on one spot; [explore] Explore lists every place with Coming soon on the
  not-ready ones, a real click opens a soon state or a card; [regress] W's checks (Skip on Choose keeps the defaults and the camera's
  request still comes, On the wall Off hides its area, the visitor's mini-map Off / Always, Names on the wall Off, Forget clears Saved and
  the finds). `MUTATE=1` or one of `start|onboard|you|album|labels|explore|regress` (Start keeping the visitor; Choose out of the run; the
  bar's You going nowhere; a card's opening finding nothing; the labels where their looks put them; Explore with only the places with a
  card; the visitor's preferences ignored) turns its section red; run them one at a time (together, the first stops the run).
  `tests/test11z.js` (about 65 s): Compare and the gallery, On tap's media buttons, Start's loading screen, Sounds and Vibration, the first
  pages' foldout (`media/compare.js`,
  `media/gallery.js`, `world/on-tap.js`, `screen/start.js`, `phone/settings.js`, `phone/feedback.js`, `editor/tree.js`): [compare] the wipe's
  rule holds 0.02-0.98, a real drag moves the wipe inline (the card's Before and After block) and full screen (its ⤢) with both sources (Two
  pictures, The tiles on the wall), stopping at 0.02 and 0.98, Then's box as wide as the wipe, no clip-path, no `.ba`; [gallery] the card's
  Gallery opens as a Peek strip, One at a time pages by a real swipe and a tap opens the viewer there, the viewer pages by a swipe; [ontap] On
  tap shows Then & now and Gallery as round buttons in the look's one row with Story, Tour, Ask and Save, a real click on each
  opens its full-screen host and its close goes back to the wall, a place without the block shows no button, Off hides one; [start] a first run shows Start's button, a later launch a loading screen that hands
  over by itself; [sound] Settings › Sound and motion's Sounds and Vibration each silence only their channel of feedback(), each shown while
  App › 1.4 uses it; [onb] the first pages' foldout on App › 1.3 › Onboarding, 7.4 only its link. `MUTATE=1` or one of
  `compare|gallery|ontap|start|sound|onb` (the wipe unclamped; a swipe never turning; no media row; Start always with its button; the switches
  ignored; the first pages on 7.4) turns its section red.
  `tests/test12a.js` (about 3 min; WebGL by SwiftShader, three.js 0.160.0 from jsdelivr): 3D and 360, On tap's one row, the Locate
  pin under a full-screen medium (`media/stage.js`, `media/model.js`, `media/panorama.js`, `world/on-tap.js`, `card/peek.js`): [3d] the card's
  3D Model block, its full screen and the model on the wall at the Ribeira Palace each draw the one model, parsed once; an edit of Start
  yaw by its own field on Places › 3.3.4 reaches all three; a real drag on the wall's model turns it yaw only (the wall does not pan) and the
  card shows the same yaw; [rise] the showcase's The lost building rises grows its drawn pixels over the clip, Stands shows at once, Calm
  fades and Reduce Motion shows it at once (the gate); [360] a real drag turns the panorama, inline across and full screen both ways;
  [ontap] 3D and 360 are round buttons in the one row, a real click on each opens its full-screen host, the close goes back to the wall,
  3D Off hides it; [locate] the Locate pin shows at Half and hides under Compare, the viewer, 3D and 360 full screen, back on their close.
  `MUTATE=1` or one of `3d|rise|360|ontap|locate` (the wall's own copy of the configuration; the gate ignored; a drag that never turns the
  panorama; no 3D and 360 buttons; the pin over the full screen) turns its section red.
  `tests/test12b.js` (about 2.5 min; WebGL by SwiftShader): the Media Library v0, On tap's second row, the gallery's focus
  point (`core/media.js`, `media/library.js`, `tools/media_check.js`, `world/on-tap.js`, `world/labels.js`, `world/pointing.js`,
  `media/gallery.js`): [records] every use names a record by `media:<id>` and it resolves, no module reads a file name (no `IMG` / `ASSETS`,
  no `assets/` path outside the records and the look assets), every picture the card draws is a record's file; [label] every
  reconstruction on the card shows its Reconstruction label in Premium and Playful, light and dark, on top and 44 px to tap, none on a
  record that is no reconstruction; a real tap opens How we know (How sure on demand, Close); the wall's model shows its own and the
  labels and edge pointers keep clear of it; [ready] the media check warns in the Lab and fails a published build, naming the record;
  every record approved, it passes; Library › 5.1's Ready for visitors line, a real click on Review › Approved and its Undo; 5.5's pack
  meter; [still] a moving record without a still fails the published build and shows on the line; [ontap] 8 buttons wrap, Story, Tour,
  Ask and Save on top, the media below, each inside the phone and 44 px, no sideways scroll; 5 keep one row; [focus] a real click on
  the picture on 3.3.4 sets its focus point, One at a time crops the portrait print with that point in view. `MUTATE=1` or one of
  `records|label|ready|still|ontap|focus` (a block names a file; the label pass never runs; the check ignores the review; the check
  ignores the still; the rows never wrap; the crop ignores the focus) turns its section red.
  `tests/test12k.js` (about 2 min): the mascot's gestures, by real starts of the tour, real taps on the phone and real clicks on the
  Editor (`mascot/gestures.js`, `mascot/director.js`, `mascot/azu3d.js`, `mascot/models.js`, `guide/dock.js`, `guidance/present.js`,
  `editor/guide-gestures.js`, `core/effects.js`): [director] each rule of the director read from its own decision (`gesture.decided`):
  one moving thing at a time (the tour's point replaces its wave, a wave asked while the point plays is skipped), the reading lock (a
  muted tour: a gesture that does not arrive with its words waits, the point plays), the budget (twice a place) and the cooldown (20 s) over four starts, a real touch
  cancelling the gesture in play, Calm and Reduce Motion giving the record's own form, the liveliness' gain (Calm: × 0.6, once a place,
  40 s), one event per decision; [look] on the explorer and the soldier (its Mixamo bones read from its GLB): the head bone's turn,
  measured on the bone against its clip pose, pointing at five targets within 0.5° (clamped at 30° and 25°), the body's lean (half
  the turn, at most 12°), layered on the moving clip, eased under Follow, set at once and not following under Reduce Motion, the liveliness' gain applied once (Calm 0.6 × Lively's turn and lean, near
  and far); [host] the
  one live canvas in the tip's figure on the wall (its still hidden, the head on the tip's target, the figure measured from the canvas's
  pixels), the still on the hero's row, the tour's figure during a tour, never two hosts; [editor] 7.1 › Gestures by real clicks (eight
  gestures with family and ▶, Look at's rows, the two Calms named apart), each click after the Editor's draw settles and each read
  after the foldout's own toggle and drawn body, Wave's ▶ through the director (its decision, the wave clip), the passive mark under Reduce
  Motion and gone after it; [wave] the tour's wave decided before its first words show and played with the voice off, the reading rule
  holding after it; [size] an Expression gesture grows the figure to 1.25 about its feet (eased in and back, measured each frame), 1.1 at
  the motion level Calm and with the mascot Calm, none under Reduce Motion, never the tour's point, the grown figure over no word, and
  on the Ribeira Palace's tour each step's decision (grown, or not where the grown figure would cover words). `MUTATE=1` or one of
  `director|look|host|editor|wave|size` turns its section red (each rule of the director removed
  from its source, the look's depth made huge and the gain applied twice, the tip's figure left out of the hosts, the ▶ and the marks cut off).
  `tests/test12l.js` (about 1 min): Azu's placement gestures, measured by the file's own arithmetic on the pixels that show
  (`mascot/placement.js`, `mascot/peek.js`, `mascot/azu3d.js`'s stance, `guidance/present.js`'s `gdSolve`, `guide/dock.js`'s `azuPlace`,
  `editor/guide-gestures.js`): [edge] the wall's Tap here. at the Ribeira Palace's own pan (no place beside the marker leaves the bubble a
  side): the edge lean chosen, 35-70 % of the figure in the phone, the head in view, side on, the bubble inward on a free side, its tail on
  the head (4 px); Reduce Motion the same place, no arc, the pose at once; [sit] the told block's visible surface (the tour, step 2): the
  figure's part that shows over no word and no picture; the peek on Quick facts (its old place, on the element's box, over the guide block's
  words) rises at a point of the surface that covers none; [hop] the tour's change of side over the told block: the figure's bottom, from the animation's keyframes, clears the
  block's top where it is over it; Calm lower and still clear; Reduce Motion a fade with no arc; [editor] 7.1 › Gestures' three placement
  records with their ▶ and Unity keys, Lean on the edge's ▶ (a real click) taking Azu to its case, the sit's passive mark on a block whose
  edge has words (the gallery's step).
  `tests/test16m.js` (Node only, under a second; round WC-L2): Guiding to the place's pure rule (`world/edge-guide.js`): [stage] In view ·
  Edge < 2 m · Squeeze 2-4 m · Burst ≥ 4 m (behind the phone too), another pair moves the steps; [edges] the first crossing, four edges
  and the corners; [look] Away/Lost burst, Lowered rests; [lights] the squeeze 1 -> 0.7, the blink, the chevron and glow lights. MUTATE.
  `tests/wcl2_prints.js` (Playwright, ~2 min): the WC-L2 prints (design_review/wcl2/) with their measured claims, the small panel's tap
  (WP-71), D8.
  `tests/test12o.js` (Node only, under a second): the tour on the wall's pure rules run as the page runs them (`world/edge-guide.js`: the leash and
  the look-away, folded there in WC-L2; `world/tour-stage.js`): [leash] the leash from the standing spot's angle and back, the dead zone, the anchor at
  home in it and clamped to the leash out of it; [spring] critically damped (never past its target, within 2 % at 0.35 s, one long frame
  the same: the closed form), Fun's one soft overshoot, the string's sag and thinning; [look] the five states, the grace, the Lowered
  hold, the return only in the dead zone, which steps wait; [stage] the step's Where, its kind's, the balloon, the missing part one stage
  quieter, Reduce Motion, the size per stage and one size up. `MUTATE=1` or one of `leash|spring|look|stage` turns its section red.
  `tests/test12p.js` (about 3 min): the tour on the wall by real clicks and drags (`world/world-tour.js`, `world/world-stage.js`,
  `world/tour-scenes.js`, the router's tour action, `guide/tour.js`'s `tourOnWall`): [start] a click on the palace then On tap's Tour: the
  card closed, the balloon beside the palace, its string, Azu on a ledge, the Mini with Rest; In the card as before; [sizes] the Caption
  (two lines, the word lit, the teleprompter hidden; text L the other way round), Quick facts pinned with their leader lines, the flip card's tile, the quiz in the Panel (60
  %), a click on the Bead; [spring] the dead zone, the slide, the thinner string, Reduce Motion at once; [away] the grace, the docked Bead
  and arrow, Azu at the edge, a wall step holding and saying where to look, the return; [rest] Lower the phone's rest view, Pause the
  tour, the Mini's Rest and Live, the longest phone-up's tip; [card] ⤢ to Half and Back to the wall at the same step; [kinds] the declarations, the wipe on the wall
  and its Request by a real drag, the fall to the balloon and its line, What next? in the balloon; [editor] the rows at their nodes and
  their demos, the five console scenes. `MUTATE=1` or one of `start|away|card|kinds` turns its checks red.
  `tests/test12q.js` (about 4 min): the wall acts (rounds P9.1-P9.2, calls 110, 111, 113: `world/wall-moments.js`, `world/step-onwall.js`,
  `world/wall-scene.js`, `mascot/expression.js`'s Gesture row, `guide/tour.js`'s line versions): [rules] (Node) the step's world use for
  each audience, the step's pick at its version's word, a scene's plan (each part at its seconds per visit length, a part that does not
  fit dropped and its time taken out, the versions, the region without water or fire, the stills, the sounds at their parts, Calm low,
  haptics, minimum age), the shake's decay, the build check, the word per version and its migration, a kind's fall; [onwall] the ship
  at "river", decoration hidden from Expert, the row's At the start by a real click; [word] a word tapped in Expert · EN and in Fun · EN
  (the scope bar's audience by a real click) each kept, a version with none "not set", the Fun tour at Fun's word, an older position
  migrated; [quake] the offer, Just tell me, Show me with the tour's sound on (the six parts drawn, each sound played once at its part
  with its pan, pulses, the lines, lowered on in the rest view), Skip muted (the sounds silent and why), Fun on a Quick visit (no river,
  no fire), Calm's five stills, Reduce Motion on a tier 1 phone; [lines] the registry; [editor] the rows (the scene's For this visit,
  parts and sounds; the step's versions) and their demos. `MUTATE=1` or one of
  `rules|onwall|word|quake|parts|sound` turns its checks red.
  `tests/test12r.js` (about 3 min): the tour on the wall's look and its last fixes (rounds P9.1-P9.2, calls 110, 113 c-e: `world/world-tour.js`,
  `world/world.js`'s spotlight, `world/wall-life.js`'s avoidance, `world/world-stage.js`'s flip tile, `world/pointing.js`,
  `guide/tell-more.js`): [spot] the spotlight against As is (a real click in App › 1.5), the loops paused, the balloon a string's gap from
  the palace on no other name, Azu beside it; [life] the tram never drawn over the palace or its name; [dock] the pill with the name and
  arrow, the phone-up's tip; [ptr] the other places' pointers dimmed, at their edge, none hidden, under the balloon's layer; [azu] one
  Azu: the Bead shows the step's icon; [tm] Tell me more clear of the told place's name and marker, in a step and while the scene plays;
  [flip] the tile by a real click, done by the visitor, no Tile marked: the Panel; [scenes] tw_spot, tw_flip, tw_onwall and tw_word from
  the console (the last two test12q's, run here so test12q stays under 300 s).
  `MUTATE=1` or one of `spot|life|flip|ptr|azu|tm` turns its checks red.
  `tests/test12n.js` (about 4 min): Azu's attention, by real tours and real clicks on the Ribeira Palace's flip card step made a Request,
  its ladder shortened to seconds (`mascot/attention.js`, `mascot/idle.js`, `editor/guide-ladder.js`, `guide/demo-hand.js`'s `dhDo`):
  [request] a click elsewhere does not complete the step and holds the ladder's clock; a click on the flip card completes it (celebrate
  decided) and the tour goes on; [ladder] Fun's rungs in order at their clock times, the figure grown (1.1-1.25); Expert's Remind, then
  I'll show you; Reduce Motion's still forms, no growth; a touch elsewhere ends the rung in play and holds the clock; [knock] Fun's two
  ripples inside the phone and the knock's haptic once (its double pattern), Expert none; the knock clip in all five GLBs; named apart from
  azFall; [show] no tap of the hand while a finger is held down, then one, through the card's own click (it turns), and the tour goes on;
  the console's scene "a Request on the flip card (Expert)" passes; [idle] never in a place's first 20 s, never while the visitor reads,
  one of each in eight chances (then the cooldown), none for Expert or under Reduce Motion; [editor] the Request's rows and marks, the
  ladder's five rungs with both audiences' times. `MUTATE=1` or one of `request|ladder|knock|show|idle|editor` turns its section red (any
  touch completes, the stop ignored, no knock effects, the hand never acts, no idle rule, no marks).
  `tests/test12m.js` (about 1 min): Azu's expression, by real tours, a real tip and real taps (`mascot/expression.js`, `mascot/director.js`,
  `mascot/gestures.js`, `mascot/azu3d.js`, `mascot/peek.js`, `mascot/placement.js`): [row] a step's Gesture row at its start, its end (its
  line heard) and a word (the read-along at that word): the director's decision at that moment; muted at a word the skip "the visitor
  reads", as the row's mark says; under Reduce Motion the still form, the figure held (two frames the same), as the mark says; [tip] a
  tip's gesture decided as the tip lands; [clips] celebrate, shrug, whisper and sit in all five GLBs; celebrate only after the visitor's
  own action (none through the tour, one on a real tap on the quiz's right answer, none on a wrong one), asked at its four hooks only and
  shrug at its two; [secret] the psst bubble (the bubble's secret kind) beside the head with the whisper in play; a second Secret line at
  the place plays as a normal line and its row's mark says so; [sit] the sit box's bottom on the block's visible surface (the file's own
  walk, 1 px), the front arm in its own canvas over the card with opaque pixels below the edge, no word covered; [avatar] with the
  guide's panel at Full, Ask's shrug (a real question it cannot answer) and celebrate play on the panel's avatar (the live canvas in its
  head), back on the tour's figure after; the tour's change of place there a fade, at Peek the glide. `MUTATE=1` or one of
  `row|tip|clips|secret|sit|avatar` turns its section red (the avatar left out and the panel never covering, the word ignored, the tip's gesture dropped, celebrate never asked, every Secret line
  played, the edge on the element's box and no front arm). `MUTATE=1` or one of `edge|sit|hop|editor` turns its section red (the edge never chosen, the sit spot ignoring the words,
  the hop ignoring the block, the ▶ and the marks cut off).
  `tests/test12j.js` (about 3 min), `tests/test12jb.js` and `tests/test12jc.js` (about 2-5 min each: the ▶ walk, one profile each), one file in three by its own sections (each under 300 s): every kind's parts in the reach table and the whole demo card in the
  matrix, with Place In AR's still, the credits and Compare Points, by real input on the demo card, the Ribeira's card and the Editor's own controls
  (`tools/block_check.js`, `src/blocks/registry.js`, `core/media.js`, `media/library.js`, `card/blocks.js`, `editor/marker-tab.js`):
  [reach] the build's [reach] on the tree (28 kinds complete) and on copies of the table with one part missing (each fails, named);
  each kind's 4.3 foldout opened by a real click draws its options' rows and its Label; [matrix] the demo card in the four looks at
  text M and L, PT and EN, re-themed in one page: every block drawn, no two blocks overlapping, nothing past the card's edges but a
  bleed, no text clipped by its own box, none under 13 px; each ▶ of each kind's 4.3 rows (a real click) rings its part in view (test12jb: Premium light EN M; test12jc: Playful dark PT L); test12j also:
  [ar] Place In AR's frame and the 3D frame show the model's still (its record's), a real pick of another Still on 5.1 reaches Place
  In AR; [credit] the record's credit in PT and EN under the gallery and Before and After, in How we know (a real tap), 5.1's
  Credit typed reaches the phone; [compares] a Compare Points block added by a real click, its Compares row on 3.3.7 (a real pick)
  changes the place the phone compares. `MUTATE=1` or one of `reach|matrix|ar|credit|compares` (test12j) turns its section red; the ▶ walk is not mutated.
  `tests/test12i.js` (about 2 min): the Media, Guides and AR blocks on one media frame, by real input on the demo card, the Ribeira's card and the Editor's own controls (`components/media.js`,
  `media/gallery.js`, `media/compare.js`, `media/model.js`, `media/panorama.js`, `card/elements.js`, `card/blocks.js`,
  `editor/marker-tab.js`, `media/library.js`, `components/talk.css`, `guide/tour.js`): [gallery] the shared Full screen on each frame,
  the picture in view's caption and credit (its record's) following a real scroll, the viewer saying them; [ba] the shared control and
  its Then picture's caption; [video] its tag, the main Play at its middle, its caption, the drift at rest (none under Reduce Motion,
  none with At rest Still by a real click); [model] its tag, the shared control, the label clear of the tag; [pano] its tag, no Play,
  the card's width, its sweep at rest (Still holds it); [rest] Video and 360 differ at rest, measured; [audio] the cover with the same
  Play, a real tap plays, Cover None; [main] Place In AR's main Button equal to Actions' in the four looks, no `.arfocal`, the reuse
  ratchet at 0; [wrap] "Pouco útil" and the pill's minutes on one line (PT, text L); [compare] the names are places.js's, a rename
  reaches the block; [story] Continue reading only after a real half read; [editor] each media block's media in its 3.3.7 foldout,
  3.3.4's links, a real cover click, 5.1's Caption typed reaches the phone. `MUTATE=1` or one of
  `gallery|ba|video|model|pano|rest|audio|main|wrap|compare|story|editor` turns its section red.
  `tests/test12h.js` (about 1 min): the Play and Community blocks, the Editor's in-place rows and the
  wall's 3D under the card, by real input on the demo card, the card on the wall and the Editor's own controls (`card/blocks.js`,
  `components/lists.js` Stamp, `components/type.js` Question, `components/registry.js` thumb icons, `screen/album.js`,
  `audiences/lenses.js`, `editor/app-tab.js`, `guide/tour.js`, `media/model.js`, `tools/inplace_check.js`): [kc] one Progress segment
  per question, a real answer's ✓ / ✗ and its line, Next lights the next; [poll] a real vote turns the answers into bars as wide as
  their percents, the vote chosen with its ✓, the votes line; [collect] no own picture (the Stamp), a real Add turns the stamp and the
  button, Open the album opens it; [feedback] the set's thumb icons, no emoji, a real tap and its thank-you line; [question] one
  Question role and one chosen ring across the four; [inplace] a block's Topics row (a real click) reaches the phone's See it as, 3.3.10
  links it, the check fails a slot table on a copy; [settings] 7.1's Visitor may change it (real clicks) takes the voice off the phone's
  Settings and back, 1.3 Settings shows it read only; [stage] the card at Half covers the wall's 3D at every point of the hero's top
  band. `MUTATE=1` or one of `kc|poll|collect|feedback|question|inplace|settings|stage` turns its section red.
  `tests/test12g.js` (about 4 min): the Stories, Visit and Navigation blocks, the vocabularies on them
  and the Editor edited in place, by real input on the demo card and the Editor's own controls (`card/blocks.js`,
  `card/hero.js`, `card/contents.js`, `components/lists.js`, `components/talk.js`, `world/places.js`, `world/world.js`, `editor/*`,
  `tools/inplace_check.js`): [timeline] Rail of pictures, the dates' numerals, the snap, a real swipe moves the lit dot; [dialogue] Bubble
  and Chip components, the visitor's bubble hugging its words in the accent; [map] the place in words, never coordinates; [related] PT
  names, each place's 2.1 symbol and category word, the snap; [info] one column of values, See more / See less by a real tap, the trace
  after a redraw; [sources] a real tap marks a footnote chosen and says what it gave; [contents] List rows that jump by a real tap; [badge]
  a step's Colour (a real pick) reaches the marker's disc and Status's badge, every symbol 4.5:1 on its disc in the four looks; [status]
  the place's own condition; [header] the 2.1 symbol and words, a real edit of 2.1 reaches it; [lost] Lost's own faint, broken ring;
  [inplace] the check on the tree and on a copy, no tables on 2.1 / 2.4 / 3.3.7 / 8.1, 4.3's Section row moves a block and 4.2 links it;
  [embed] Ends with and the embedded quiz's words typed in 3.3.7 reach the phone. `MUTATE=1` or one of `timeline|dialogue|map|related|
  info|sources|contents|badge|status|header|lost|inplace|embed` turns its section red.
  `tests/test12f.js` (about 2.5 min): the wall's vocabularies, by real input on the Editor's own controls
  (`world/places.js`, `world/world.js`, `card/blocks.js`, `editor/world-rows.js`, `world/on-tap.js`, `screen/explore.js`, `screen/main.js`,
  `tools/vocab_check.js`): [one] a category's symbol (its select) and words (typed) on 2.1 reach the wall's marker, On tap, the filter
  chip, Explore and Quick Facts; Lost's outline, badge and words on 2.4 reach the marker's ring and badge, Status, Compare and the guide's
  words; Used by links to each user and each links back (real clicks); [badge] five steps, five symbols, one disc colour, + Add a step
  read by the badge, the Scale and the Ring, one Undo; [card] As on the markers by default (badge, dotted or full line, word, year;
  Compare a row per place), PT at text L in the four looks (inside, unclipped, the badge 4.5:1), Scale and Ring by their controls; [copy]
  the lists' check on the tree and on copies (own words, a colour, a key mapping fail, named; a pick passes); [facts] Category and level
  (EN, PT, its symbol), Related's three sources from the wall's places. `MUTATE=1` or one of `one|badge|card|copy|facts` turns its
  section red.
  `tests/test12e.js` (about 3 min): the About blocks, on the real card and the demo card by real input
  (`card/blocks.js`, `card/hero.js`, `card/elements.js`, `card/demo-card.js`, `phone/shell.js`, `components/type.js`,
  `tools/block_check.js`): [ratchet] Actions, Inline and Story at 0 literals and 0 re-implemented parts; [header] the title on the hero
  size (Large) and the display size (Regular, its control), the eyebrow's digits on the numerals face, the drift playing with motion on
  and still under Calm and Reduce Motion, a real wheel lifting the words away (never under Reduce Motion nor with Scroll depth Off, its
  control), no empty item under the demo card's Header; [inline] the Fun Fact's cue (icon and hint, 4.5:1 on its plate), the back on its
  own plate, a real click turning it by scale X (no 3D, the faces swapped at the middle, aria-pressed) and back, Cross-fade (its control
  on the Flip Card style) and Reduce Motion fading it; [story] one row, the Button "Continue reading · N min left" (EN, PT) with no Open
  Row, a real click opening the story, "beira-rio" on one line in the four looks, Continue reading Off bringing the Open Row back;
  [facts] Rows in PT at text L in the four looks, every value on one line, the values' ends and the labels' starts lined up, Grid by its
  control; [actions] one main button across the block, the quiet ones side by side and each on one line, EN and PT at text L in the four
  looks, Circles on the Icon button; [names] no English place name on PT (Compare's two looks, Related's two looks, Neighbours, the
  Compare page), Compare in Playful dark at full strength once its entrance has played. `MUTATE=1` or one of
  `header|inline|story|facts|actions|names` (the drift ignores its look's form; the turn never scales; the Story keeps its Open Row;
  Rows drawn as a grid; the actions stacked; the places' PT names in English) turns each section red.
  `tests/test12d.js` (about 2 min): the blocks' shared rules on the demo card by real input (`blocks/registry.js`,
  `card/blocks.js`, `card/controls.js`, `card/pages.js`, `media/gallery.js`, `phone/shell.js`, `world/world.js`, `tools/block_check.js`):
  [names] no key and no Editor name on the phone, EN and PT (Up next, a page's top bar after a real click, its chips, Contents' rows);
  [label] the label row's Auto / None / Own words by their controls; [openrow] each kind's Open Row words (the Story's read with Continue
  reading Off: with it On the Story shows its Continue reading Button instead, test12e), 44 pt, the arrow its own element still under
  Reduce Motion, the Gallery's opens it; [strip] a real wheel snaps the Timeline's strip to the inset, the Gallery's
  dots follow; [chosen] Poll, Feedback (thumbs and stars), See more / See less, Collect leave their state, one question role; [scale]
  the step bar (Lost 5, Damaged 3) and the marker's outline from the same steps; [audio] the empty bar's own track, 3:1 against the fill
  in the four looks, Play grows it; [nest] a tap in the Story's embedded quiz never opens the Story, its Open Row does (Continue reading Off); the
  build's [nest] on copies. `MUTATE=1` or one of `names|label|openrow|strip|chosen|scale|audio|nest` turns each section red.
  `tests/test12c.js` (about 3 min; WebGL by SwiftShader): the blocks' High items on the demo card, by real input, and the blocks'
  build checks (`card/blocks.js`, `card/elements.js`, `world/wall.js`, `core/theme.js`'s `tapMoved`, `tools/block_check.js`,
  `src/blocks/registry.js`): [tap] the gesture kinds open from their Open Row only, a press under the tap slop turns nothing, a real drag
  turns the 3D preview and opens nothing; [hotspot] a pin's tap shows its note and marks it chosen, the card stays (with Tap = Open its
  page too, by its control), a second tap closes it; every pin 48 pt and 4.5:1 in light and dark, Plate and Section colour; [audio] the
  bar and the captions span the player, the speed is a chip, the chapters 48 pt rows that do not touch, Play plays and the speed steps,
  nothing overflows at PT and text L; [quiz] a wrong answer's ✗ and the right one's ✓, the line "Actually… why", Next question to 2 of 3,
  "Correct!"; [locator] each mark at its place on the wall (1 px), This place on the lit mark, You are here at the camera's place and
  following it, gone without the camera; [status] the scale by default (Lost marked, no percentage), the Ring (by its control) empty for
  Lost and full for Intact, Compare's caption per point in both looks; [literal] the tree passes, a written position in the Wall Locator
  and a px in Status's CSS fail, named; [reach] a kind missing from the table and an entry with no value fail, named; [reuse] the
  tree passes, Status drawing its own button fails (allowed 0), Actions one past its ratchet fails; App › 1.2 › Components › Choice's
  Used by N blocks equals the blocks drawing it on the card, a real click on a link opens its foldout on 4.3. `MUTATE=1` or one of
  `tap|hotspot|audio|quiz|locator|status|literal|reach|reuse` (the gesture kinds open from the whole preview; a pin's tap shows nothing; the
  player in one row; the quiz with no line and one question; the marks at written places; the ring counts the damage; the literal
  patterns ignored; the reach check ignored; the reuse patterns ignored and no block counted as a user) turns its section red.
  `tests/bar.js` (a helper, no checks): the one place the tests drive the Editor's scope bar (`#pbar`) by real clicks: `bar(p, k, v)`
  (`k` a dimension, or `settings`, `fill`, `other` for the bar's three rows),
  `barSel`, `barGroup` (a tab's options, pressed, disabled, its default, its follow tag), `barPressed`, `barDefaults`,
  `barLine` (the hold's line), `barBack` (every dimension back on its default, real clicks on the marked options). The 19 files that click the bar
  (reachcard, test8f, 8l, 8z, 10h, 10j, 10k, 10m, 10s, 10u, 10v, 10w, 10z, 11a, 11b, 11e, 11f, 11i, 11j) go through it, so a change of
  the bar changes this file.
  `tests/test11g.js` (about 20 s): where the mascot waits while the words scroll, on a 390 x 712 phone: [azu-place] A, a real tap on Next: while the card scrolls the mascot's place and laid-out box hold, it moves at most once after landing and rests over no told word; the row's default and a real click on it; B, with no free room beside the told words, it parks in the foot band standing behind the ✦ (its column over the ✦'s), no layer drawn over it, over no word seen. MUTATE=1 (a per-frame placement) turns A red.
- *The component registry* (`components/registry`, `buttons`, `chips`, `controls`, `lists`, `surfaces`, `messages`, `talk`,
  `type`, `card`, `editor/app-tab`'s Components, `core/theme`'s D2-D9 and card metrics): `tests/test10v.js` [registry] the 27 components
  (the 20 app components and the card parts, which have no app option: their home is the Detail Card) with their Unity homes, defaults and kit
  sections; [editor] every value of every option clicked in App › Design system › Components (path, one Undo
  step, the kit page at the part, the class, a different drawing, a ▸ demo) and Undo; [kit] the parts by real clicks and drags; [sizes]
  the buttons 40 / 48 / 56, icon buttons 36 / 44 / 52 in 48, the switch 52 x 32 / 24, the slider's knob 28, the chip 32 in 48, the tail
  12, rows 56 / 72, the grabber 36 x 5, the dot 8, the bar 6, the dialog over the sheet; [theme] the look's picks and Playful's frames
  served; [faces] the chip's 500 drawn with Unity's Medium face (embedded and loaded; its words wider than the 400's, narrower than the
  600's). `MUTATE=1` drops the option classes, widens the switch to 51 px, unlays Playful's frames and takes the 500 face out: [editor],
  [sizes], [theme] and [faces] turn red. `tests/test10w.js`, the reach test's first half: [list] every component in the test and every component class registered;
  [reach] every colour, font size, corner and padding a resolved token in the four profiles (real clicks on the scope bar); [follows]
  each component changes with the mode and the look; [text] Text L x 1.2 on every text; [static] no literal in `components/*.css`.
  `MUTATE=1` (a literal chip ground and button radius, the tile off the kit page) turns [list], [reach], [follows] and [static] red.
  `tests/test10g.js` [D2-D9] and [card] pin the approved sizes, the Lab-only layers, the four awaiting sizes and decision 1's winners.
- *The motion service* (`services/motion`, `core/theme`, `core/profile`, `phone/preview-bar`, `editor/app-tab`,
  `editor/kit`, every module that moves): `tests/test10r.js` (Node, no browser): [rule] `reduceMotionFor` over the level (follow, calm,
  reduced) x the visitor (phone, reduced) x the phone (on, off), its why; [kinds] every kind at Follow, Calm, Reduced (Fades and Cuts):
  Calm stops only the ambient loops, a video and a 3D spin, Reduced fades or cuts a transition, an entrance, a travel and a flash, the
  gate only ever quieter, the six kinds the effects read, an unknown kind an error; [asked] every `motionOf("<kind>")` in `src/` in the table,
  no `reduceMotion()` call outside the service; [tokens] the Reduced option's 0.2 s fade and its cut set at 0 s, the fade token, Calm,
  `profileResolve`'s `{reduce, calm, why}`, `motionEase`. `MUTATE=1`: [rule], [kinds] turn red. `tests/test10s.js` (the motion's reach
  test, by real clicks): [levels] Motion level › Calm (no infinite animation on the phone, the page opening still zooms), › Reduced (the
  tokens at 0.2 s; the page opening, a tour step with the dock and the mascot hold only finite opacity animations of at most 0.2 s; the
  sheet's stop jumps), each one Undo step and Undo back; [cuts] Under Reduce Motion › Cuts: its ▸ opens the Story's page under Reduced
  with no animation, the tokens at 0 s, Undo; [phone] the preview bar's Phone motion with the visitor's pick The phone's ("the phone",
  the scope bar says it, no Undo step); [bar] the scope bar's Motion › Reduced ("the visitor"), › Phone: moving again.
  `MUTATE=1`: [levels], [phone], [cuts] turn red.
- *The guide's palettes on the theme* (`guide/*.css`, `guidance/present.css`, `world/camera-ask.css`, `world/guide-button.css`,
  `agent/agent.css`, `guide/dock.js`, `guide/panel-look.js`): `tests/test10t.js` (Node, no browser) scans the guide's 27 files: [palettes]
  no palette of its own declared or read (the dock's `--ink`…, `--bt-*`, `--tl*`, `--sk*`, `--hl*`); [literals] no colour literal outside
  their `LAB ONLY` regions (read from the region-stripped text: the regions are the one list) and the guide's share of the ratchet 0; [roles] every `--ts-*` read exists in the table, every other `var()` a named non-colour slot;
  [darks] no visitor file paints a dark ground of its own (I12); [glass] every blur the app glass's, tagged for Unity's camera-blur shader.
  `MUTATE=1` turns each red. `tests/test10u.js` (the guide's reach, real clicks on the scope bar): [reach] every colour the dock (four
  Looks, Mini and Open), the teleprompter, the ✦'s menu and the tour's end paint, in Premium and Playful x light and dark, is a resolved
  theme value; [follows] each part changes with the mode and with the look; [glass] Playful's own glass shows under Glass
  Solid (cream / navy, no blur), and Premium's Glass › Solid (a real click, one Undo step) keeps Premium's colour with the blur at 0.
  `MUTATE=1` (a literal on Ink glass, a tint on Solid) turns [reach] and [glass] red.
- *The theme on Unity's tokens* (`core/theme`, `editor/app-tab`, `phone/redraw`, `phone/settings`, `guide/panel-look`):
  `tests/test10g.js` (Node, no browser, 1 s; round L2b: the Lab -> Unity token contract is Unity's ThemeParityTests' now, so its
  [unity], [count], [accents], [proposed], [card], [call10], [call15] and [D2-D9] left): [contrast] Premium and Playful x light and dark x
  five accents composed in linear light (body 7:1 on every ground, the dark --ts-surface-2 Unity's #26231F; other text 4.5:1; On tap's
  composed bodies' words 4.5:1 on their own ground, the line's core 3:1 on its halo); [resolve] Playful's component options its cells, a
  knob the cell of the phone's Theme and mode; [palette] (V7a) each style's named palette, its roles resolving to their old values; [rekey]
  an older config's style: cells read as their Theme's. MUTATE=1 turns each red. `tests/test10h.js` checks by real clicks [mode] Settings › Dark and the preview
  bar's ☾ swap the phone's one mode class (Unity's dark ground and ink, no Undo step), the App tab's Default mode = Dark darkens a visitor
  on Follow the phone (one step, undone); [one] no `dark` class or `.dark` rule, no `P.dark`, no card mode, accent or roundness, no
  style but the theme's setting a token, every Editor preview marked in the phone's mode; [look] App › 1.1 › Theme a visitor starts on = Playful: its class (Balloons), its
  picks, Fredoka titles and the cobalt accent on the phone, Undo and Redo; [accent] App › Accent = Garden on the Story block's Open Row,
  undone; [knobs] Roundness and Density on the card's pictures and Explore's gaps; [tabs] (V7a) 1.2 Styles' tabs move the bar's Theme, Light ‖ Dark its
  Mode, an edit lands in that cell alone, Materials' pane, a style no Theme uses read only, 1.1 › Themes › Premium = Balloons; [index] 1.2's
  nodes in the index's names, no Glass or Block cards row. `MUTATE=1` keeps the
  mode light, ignores the wall's picks and adds a module's own `.dark` rule: every check group turns red.
- *Every Editor row's demo* (`editor/demo`, the rows' modules: `editor/card-tab`, `card/controls`, `card/blocks`,
  `card/pages`, `card/states`, `card/hints`, `editor/texts`, `editor/components`, `editor/marker-tab`, `mascot/face`, `guidance/editor`):
  `tests/test9n.js` checks that the self-test's NO DEMO check walks every tab and finds no row without a demo but its named exemptions
  (each with its reason); a row's demo taken away in the page (Card Controls, a block's option, Guide › Preview & Test, a marker's
  block) or a row added with none (Detail Card, Specific Marker) is reported NO DEMO with its tab; a sample of each kind of row, two or
  more a section, by real clicks (a change and a press on the label ▸): the phone in that row's view and state, the part ringed (a
  type row, a colour row and its Open Row in view, a motion played once, a block's option with the block in view, a page option, a
  section, Card Controls, the loader after its wait, the Guide's simulator rows, a marker's block, Solemn point, Page of); the demo
  starting within one frame of the change and ringing 60 ms later, or right after the browser paints the change when that takes
  longer (the redrawn Editor's frame); Show each row's demo = Off. `MUTATE=1 node tests/test9n.js` drops
  the Specific Marker tab from the NO DEMO check: the checks named [every tab] turn red.
- *Make media and the wall's file hosts* (`core/media`, `media/make`, `world/wall-hosts`, `media/make-scenes`, round P9.3):
  `tests/test12s.js` (Node, 1 s) checks the record's pure rules: the AI record derived from make, the label rule (Animated with AI,
  Reconstruction · AI), the four new checks, the quote, the providers' rights, the ladder and Make media's kinds (MUTATE: label, checks,
  quote, ladder). `tests/test12t.js` checks the flow by real clicks (a use -> Make media for this use -> Generate: a job card in 2 clicks;
  Add the files by a real file pick; a take on the wall; Approve: its label), 5.7 Authoring's rows, and Ask Azu's six scenes pressed in
  the console (mm_make, mm_review, mm_video, mm_layers, mm_glb, mm_sound), the ✦ off the palace's marker after a tour stops (MUTATE:
  flow, ladder, layers, sound, avoid). Round P9.4: test12s adds [heroes] (the approvals, the fall's default GLB, H2c's cracks, the
  budget 25), [proto] (the CC BY-SA photos' records for the prototype only: the shipped stage names each one) and [credits] (the
  photos' credit, the credits page's lines, the files the publish stages; MUTATE proto); test12t's [flow60] draws the flow look at a
  set time straight into its own canvas (no wait, nothing else in the pixels) and its [scenes] add mm_sprite; mm_glb plays H2's GLB
  and reads How we know's credit; mm_review's label sits clear of the names and markers; tw_quake (test12q) plays H2c's cracks.
- *A route across the wall* (`world/route-plan`, `world/wall-route`, `world/route-scenes`, round P10.0, call 118): `tests/test12u.js`
  (Node, 1 s) checks the pure rules: the route record (the automatic one first, Azu leading, who leads declared), the automatic route
  from the Lab's wall (the four places with a card, one stop per card, left to right; a card's own place first; a new place joins), the
  link's way, a stop's trim (the entry, the exit and the show always, whole steps in order, the first that does not fit cut at a
  sentence end, never a step that asks) and the plan (Quick's and Classic's budgets, the walks, the total; Deep later) (MUTATE: order,
  show, cut, pace). `tests/test12v.js` plays the route by real taps: Explore › Tours' row, the plan (Quick about 5 min), the words (the
  start, the links by the way the next place lies, the arrival, the end; Fun's and Expert's), the card and back at a stop, the link
  (the next place named on the edge pointer, the ordinary pointer stepped aside, Azu walking; Reduce Motion: no walk), the arrival,
  the Mini's Stops and a jump, the end's What next?, the rest view without the camera, Experiences › 6.1 Routes, the voice registry
  (MUTATE: budget, link, pointer, walk, jump); the console scene `wt_route` presses the same controls. Round P10.0's small fixes:
  test12b's [ready] holds the published build to call 117 b (it refuses the prototype-only records, each named, and passes once they
  are taken out) and its [label] the standing model's label to the wall labels' spot rule; test12t's [download] the job card's
  Download through the viewer's save.
- *The flexible route and the way along the wall* (`world/route-plan`, `world/wall-route`, `world/route-resume`, `world/route-way`,
  `world/route-scenes`, round P10.1, call 121): `tests/test12w.js` (Node, 1 s) checks the planner with the study's §4.4 examples as
  fixtures: the metres and the derived order kind, example A from 15 m (2, 1, 3, 4) and on the short plane (1, 2, 3, 4), example B with
  its Finale from 12 m (4, 3, 2, 1, 6, 7, 8, 5) and after the detour from 17 m (7, 8, 6, 2, 1, 5), the kept order, the ties, the pins
  and the sweep above 12 stops, `routeCutState`'s three outcomes, the state machine's events, the measured walk (MUTATE: story,
  first, pins, tie, cut). `tests/test12x.js` plays it by real clicks: the console's `wt_flex` first, then Real length, the visitor
  stood by the palace, Explore's row (the palace, the gate just behind, then right; the start line; the line's beads in the wall's
  pixels; From the beginning), From the beginning by a real tap, the pointer's distance (Real length, unverified, Places › 3.1's
  Verified), the line's drawing (Reduce Motion at once), a real reload mid-stop (Explore's row and the ✦ menu offer Continue, the
  recap first), 6.1's rows (Order, Role in place with one Undo step, From here, Try from here with the Finale last) (MUTATE: plan,
  detour, offer, save, far). Round P10.1 changed P10.0's runner: `test12v` stands the visitor at the wall's start before Explore's
  tap (no pose now) and, after the jump to the last stop, lets the stops it went past play first (a jump plans again); the console's
  `wt_route` does the same. Part F of the round (the core run after P10.0): test10b's [roots] gains `D.authoring` (call 114), test10c's
  [http] the 7th model (call 116's fixture), test10f's [list] the six fixtures by name (calls 116, 119).
- *The strip, the time left and crowds* (`world/route-plan`, `world/wall-route`, `world/route-choices`, `world/route-crowd`,
  `world/wall-strip`, `phone/lab-column`, round P10.2, calls 121, 123): `tests/test12y.js` (Node, 1 s) checks the planner's new rules with
  the study's example B: the time-left fit (no limit; 13 min shrinks the convent; 8 min shrinks all, drops none; 5 min drops the convent
  and the house, 7, 8, 6, 5; the Finale never dropped), Quick's cap (4, 6, 7, 5), a story never dropping, Keep them all, the fit inside
  `routeReduce` (a jump's stop never dropped), Skip (Seen it, Later; Later offered once within a section), the blocked stop (to the
  end, before a Finale, tried again after 3 min; a story keeps its order), the measured pace and the deep fill (MUTATE: drop, shrink,
  blocked, later, pace, deep). `tests/test12z.js` plays it by real clicks: the console's `wt_time` first (the strip folded and open,
  Skip with Seen it and Later, Crowd in front, +2 min until a stop shrinks and a named drop is offered, Deep's longer stop), Settings'
  Wall mini-map Off and Auto, the rest view's strip and its glide, Quick's Go on and Classic's Choices with End here, 6.0's and 1.1's
  rows, the Lab's log, a measured walk, the review notes (the arch model's real size under Real length, the held pointer off Azu), and
  the Lab's phone column at 1366x768 and 1920x1080 (the phone at the column's width, the column scrolling, the page never: round L2; the Preview's fold across a reload, the handle, the keys)
  (MUTATE: strip, rest, choices, log, pace, model, shell, keys). The phone's column puts the preview bar under the phone, so a test's
  click on the page scrolls with `block: "nearest"` (test12x, test12z): centring the bar scrolled the phone's top out of the window.
  test11l was recorded again: one named change, Explore's route row's honest minutes (#away).
- *You lead, the ambient offer, a story's start, The line and the floor* (`world/route-plan`, `world/route-lead`, `world/route-ambient`,
  `world/route-way`, `world/wall-strip`, `world/wall-route`, round P10.3, call 126): `tests/test13a.js` (Node, 1 s) checks the planner's new
  rules with the study's example B: You, open's nearest unseen chain (from 12 m and from 19 m, two places woken out of order, ties, no
  position), the wake (1.2 s, not 1.1 s; another place restarts it; the ambient pivot's 12 s; what may wake in order and open), the time
  left's floor (60 s left with a 300 s floor: a whole route at Quick, nothing dropped; without it, drops; the last stop never dropped), a
  story never dropping nor reordering, and rule 8's start (MUTATE: nearest, wake, floor, story, start). `tests/test13b.js` plays it by
  real clicks: the console's `wt_lead` first (You, in order woken by walking after 1.2 s, You, open out of order then the nearest unseen,
  the ambient offer once after 12 s and never twice, a story started on the picture), 6.1's Who leads and Type (one Undo step), 6.0's The
  line and the ambient row, the lead (the toast, no balloon, the line, guidance quiet, the strip's Go there waking a stop), You, open's
  ticks, a story's Walk there, The line Off and On the path zone, the floor after +2 min, and the three marks of the P10.2 review
  (Playful's start balloon, Azu off the Reconstruction label, the drop line's first sentence) (MUTATE: wake, nearest, ambient, story,
  line, floor, marks). The floor, the drop offer and the stops cap are retired (call 143 h): +2 min cuts and drops nothing, and `wt_time`
  checks that the clock running on keeps every stop. With all three leaders playing, `test12v`'s two
  [editor] checks read Who leads without "later" and the route's line "You, in order leads".
- *The wall's welcome, the ambient switch, the drop line's minutes, You, open's icons and the P10.3 marks* (`world/wall-welcome`,
  `world/route-plan`, `world/wall-route`, `world/route-resume`, `world/route-ambient`, `world/route-choices`, `world/wall-strip`,
  `world/route-way`, `world/pointing`, `world/wall-life`, round P10.4, call 129): `tests/test13c.js` (Node, 1 s) checks the welcome's door
  order (Take the tour, Play with its soon, Watch the wall, Just look around; a route kept: Continue first, Start again beside it; the
  author's doors Off), the notice past the visitor's time that replaced the late joiner (call 143 h: the minutes past, once a place, never
  a cut) and the visit's clock (the welcome starts it, a route only when none has) (MUTATE: doors, late, clock). `tests/test13d.js` plays it by real
  clicks: the console's `wt_welcome` first (Start the app, the wall wakes, the four doors, Play's soon, Continue first after a later launch,
  a later start's real minutes, the ambient offer Off), 1.3's The wall's welcome rows (The wake None, one Undo step), 6.0's The ambient offer
  and Look for, 6.1's The welcome line, the wake by the preview bar's Start the app (a row of the wall brighter in its light, a tap skips
  it), guidance quiet and no Opening message, the clock from the welcome, Play / Watch the wall / Just look around, Continue after a later
  launch, a later start by +2 min and Explore (the start line says the plan's real minutes), the ambient offer Off then On with Look for 6 s
  typed, no drop offer at a stop's end (retired, call 143 h), You,
  open's icon beads, the told place's name an obstacle for the pointers and an offer an avoid box for Wall Life (MUTATE: wake, continue,
  clock, late, ambient, drop, icons, told, offer). Start the app is now followed by the welcome, so test9l, test9s, test11y, test11z and
  the gd8 console scenes, which test the guidance's own start (its first words the Opening message), turn the welcome Off.
- *The wall's sections, the hunt, the album by looking, 6.0 and 6.2, and the P10.4 marks* (`world/zone-plan`, `world/zones`,
  `world/wall-hunt`, `screen/album`, `world/wall-strip`, `world/wall-welcome`, round P10.5, calls 118 b and e): `tests/test13e.js` (Node,
  1 s) runs the zones' pure rules on the Lab wall's real places and finds, read from their files: C5's count (8 for the real wall), the cut
  into 4 named bands with their standing spots, the sets from the sections (a soon place never blocks, a find counts at any of its zones),
  the hunt from the finds (Quick 6, the forms, never a crop of a pattern tile, the 1.2 s hold, the ladder at x2) and the two kinds of stamp
  (MUTATE: cut, sets, hunt, stamp). `tests/test13f.js` plays it by real clicks and drags: the console's `wt_hunt` first (Play on the
  welcome, a crop then a riddle, the ring held, a tap, the ladder, a set's story, the strip's chapters), 3.1's Cut into 5 and its Undo, 3.2
  Zones (a zone's line opened is current, the wall draws the sections), 6.0's Games and 6.2's hunt with its Try, Explore's Games and the ✦
  menu, the hold by a drag, a tap and a miss, A hint to I'll show you (no stamp), the pause for Ask, Reduce Motion's still ring and text
  L's taller crop, the rest view's still form (a click on the photo), the album's two stamps and Expert's Places seen, the welcome's two
  marks (the palace label off Azu, the doors as tonal buttons) and the strip's chapters (MUTATE: cut, hold, tap, stamp, ladder, still,
  marks, chapters). test13d and `wt_welcome` check Play's gentle soon on a wall with no game (the hunt's Shown: Never); test11y's album set
  is the section At the castle's feet (Castle hill, Arched gate) and its sticker is checked for Fun (Expert has none); test11x's Explore without the camera has
  Places, Tours and Games; test8u counts the wall tour's 6 scenes; test8q's [peek] counts an overlap under 1 px as touching (`AZ_SIT_TOUCH`;
  MUTATE=touch: 0, red). test9x's [voice] is red until the hunt's new lines are rendered in the voice sets.
- *Put the tiles back, the quest "Azu's lost tiles", the family roles, call 137 and the P10.5 marks* (`world/game-plan`, `world/wall-puzzle`,
  `world/wall-quest`, `world/game-family`, `world/zone-plan`, `world/zones`, `world/wall-welcome`, `world/wall-strip`, `world/wall-hunt`,
  round P10.6, calls 118 c, 137): `tests/test13g.js` (Node, 1 s) runs the games' pure rules on the Lab wall's real places, finds, section
  names and the quest's clues, read from their files: the puzzle's forms and pieces (the riverside section's finds first, apart, inside), the
  snap and the magnet, Lost things' draft and the clue order, the Reader's psst, Pass the phone! and the stars, the sections' hand-written
  names and a new cut's (MUTATE: snap, order, roles, names). `tests/test13h.js` plays it by real clicks and drags: the console's `wt_quest`
  first (Play offers the quest, the sneeze, the roles, a find held, its tile dragged back with a clink, Pass the phone!, a hint to I'll show
  you, the end's five stamps and stars, Put the tiles back from 6.2's Try), Fun's snap and a drop far off, Expert's tighter snap, Calm and
  Reduce Motion (no bob, a fade), a Solemn point (no game), the rest view's photo, Expert's Play (the hunt) and the quest's order, Exploring
  together? and the roles On / Off, 6.2's three games, the quest's clues and Lost things with its Undo, 6.0 and 1.3's rows, the sections'
  names on the strip and a new Cut, Azu stepping aside at text L, the doors' hairline and Expert's registered rungs (MUTATE: snap, clink,
  order, roles, side, names). `wt_hunt` presses the hunt in Fun's Play offer.
- *The quiz rally, the timeline sort and the route's stamps* (`world/game-plan`, `world/wall-questions`, `world/wall-rally`, `world/wall-sort`,
  `screen/album`, `screen/you`, `world/wall-route`, round P10.7, call 140): `tests/test13i.js` (Node, 1 s) runs the rules on the Lab wall's real
  places, the wall's question bank, the cards' Timeline events and the badges, read from their files: the questions per visit length and
  audience, at a stop, a place left out; an answer right, wrong, near, nothing; Try again; the eras, a try's marks, 3 tries, the Fun and
  Expert decks, the stops' cards kept, the first order never sorted; the badges (MUTATE: pick, near, sort, badges). `tests/test13j.js`
  plays it by real clicks and taps: the console's `wt_rally` first (Expert's Play opens the rally: held, tapped, chosen, a near miss; a
  question at a stop of the tour of the wall; the route's stamps and Explorer; the timeline sort with a wrong try, then right, the
  fly-back), Fun's Try again and stars and Expert's score, the pause for Ask, the rest view's photo, Quick's tour with a card a stop and
  the sort at its end, Reduce Motion and text L, the stamps' sticker, panel and Expert's count, the Editor's rows and the voice registry
  (MUTATE: near, stop, tries, pause, still, stamps). test13h's 6.2 list starts with its three games (the rally and the sort follow).
- *Search: one finder, suggestions as you type, one list* (`world/find-plan`, `world/find`, `world/find-scenes`, `world/places` placeRow,
  `screen/you` My list, `screen/main`, `screen/explore`, `agent/tools`, round P10.7b, call 141 a): `tests/test13k.js` (Node, 1 s) runs the
  finder on the Lab wall's real places, keywords, sections, finds and Terms, read from their files: accents folded, a word's prefix before a
  substring, one typo from 5 letters only when nothing matches, keywords and synonyms, a category's name, a section and a detail, near you
  first, a game's hidden ids, the bold marks, Recent and the agent's any-word mode (MUTATE: fold, prefix, typo, cat, section, near,
  hidden). `tests/test13l.js` types in the real field: the console's `fs_suggest` and `fs_keys` first, then Playwright's own keys (Down,
  Right, Enter, Escape twice, the live region), the rows' cap (5, 4 at text L), Coming soon with no ♥, no result and Did you mean, Fun's
  Near you and Expert's Recent with its ✕, Forget, Explore without the camera (places only, the list stepping aside, a row at Full, a ♥ on a
  row), the one list (On tap's ♥, a suggestion's ♥, My list's ♥), the agent's find, 1.3.7's switches (Suggestions, What it finds with a game's
  hidden id, Recent), 3.3.1's keywords typed in place, Azu's no-result line said once and the 14 registered lines, [redraw] (round L-dup)
  "pa" kept with its rows and the focus through renderPhone, configChanged and profileChanged, Explore's "church" through renderPhone,
  another screen closing it (MUTATE: keys, live, list, recent, hidden, say, keywords, redraw). test11x's search checks read the same field.
- *The visit's time: importance, the real times and the Editor* (`world/route-plan` the fill, `core/scope` the importance and M3, `world/places`
  levelRank and interestRollup, `world/visit-time` the Depth, `world/wall-route` the plan, `editor/kit` kImp, round P10.7t, calls 143, 145,
  147): `tests/test13o.js` (Node, 2 s) runs the study's fixtures (`_4.6.1` §5) on the rules as the page runs them: M3 on the Lab's data gives
  the study's table (the hearts, the guard, Tell me more 7 / 8, the new Deep blocks 9; each stand-in card read as its own blocks of the
  study plus the Deep ones: the Story and Practical Info blocks added since are new content); the wall tour at 2.0 / 4.8 / 6.2 / 7.2 min with Ryan's
  word times; 27 notches, Quick at 10, Normal at 20, Deep at 26, the nearest notch, the scene by level; the authors' order; My list 1.2 / 3.7 /
  4.8 / 5.8; Normal without the Domed church 5.1; the 20-place example 13.7 / 57.7 / 76.6 / 90.0 and 30.1 min (routeRefill); a level's Priority
  in the fill and the finder; the interest bonus; the over-time notice (MUTATE: m3, fill, notch, order, rank, interest, scene, refill).
  `tests/test13p.js` (about 60 s) clicks on the page: the console's `vt_rank` (a step's dropdown in two clicks, a level's Priority, Quick at the
  start and the card's More), a block's dropdown on its collapsed row (the table of 1-10, a digit, Escape, Never, one Undo step), the place's
  passive times moving, 6.1's references, notches and checks, 2.2's Priority and Used for, the Depth's places with no level prepared, the
  Quick card and its More, the words (the real minutes, Normal, Depth, the 12 registered lines) (MUTATE: open, times, prepared, more, normal).
- *The long Lab wall, the phone fitted to the column, the keyboard's stand-in* (`world/long-wall`, `phone/lab-column`, `phone/lab-keyboard`,
  `world/visit-time` the prepared places and More, `screen/choose` the Depth line, `editor/world-rows` 2.2's levels; round P10.7w, call 153):
  the Lab opens on its long wall, so every test written for today's short wall pins it in one place (`tests/pw.js` labUrl: `?wall=short`
  unless a test asks `{ wall: 'long' }`). `tests/test13q.js` (Node, 1 s) builds the long wall as the page does: 12 places on 3840 units, today's
  seven once and five copies with their own ids and names, each on its painted building, two a copy; the study's 44 pt rule at the loupe's
  scale; six sections, one a copy, with their names and stories; the finds in their copies; the short wall built back and the long one again
  (MUTATE: shift, pair, cut, short). `tests/test13r.js` (about 60 s, on the long wall) clicks on the page: the console's `lw_walk` (a walk by
  drags, a search typed on the keyboard's stand-in, the loupe on the strip, the six chapters, Long wall to the short wall and back); the
  column at the default width at exactly scale 1, a real drag of its edge growing the phone, the column scrolling; the keyboard's stand-in on
  the field's focus, a key typing, gone with the focus; Quick's prepared places quieter with no name; the Depth line said at the start; More
  opening more on each tap to the card's end; 2.2's + Add a level and Remove (one Undo step each) (MUTATE: column, keyboard, prepared, say,
  more, levels).
- *Search: the map with its loupe, the filters, the summary card* (`world/loupe-plan`, `world/wall-loupe`, `world/wall-strip` wstFindHtml,
  `world/find` filters, `world/find-plan` filter rules, `world/on-tap` docked, `world/pointing` target, `world/places` placeCats, round P10.7c,
  calls 143 k, 145 B4, 141 a, 147 Q1): `tests/test13m.js` (Node, 1 s) runs the geometry and the filter's rules on the real 22.47 x 1.14 m wall
  and the Lab's own: the strip (18.2 pt tall, 15.9 pt a metre; the Lab's 93 x 64 thumbnail), the loupe at 84 pt a metre (1.90 m, 32 pt
  margins, its frame 30 pt; − / + 47.7 and 127; text L's 200 pt), the Lab's 160 pt a metre with every pair 44 pt apart, the centre within
  96-297 pt, the layout with the keyboard up (the strip 492-516, the loupe 304-464) and down, the height budget (372 / 452 under 457; the
  two bands 476), the crop at the wall's ends, the leader clusters, the filter (Also, several, a section, the counts) (MUTATE: strip, scale,
  steps, clamp, layout, cluster, also, filter). `tests/test13n.js` drags, clicks and types on the page: the console's `fs_loupe` first,
  then the strip at the panel's foot (93 x 64, the match lit, a ♥ badge; a click picks nothing), a real drag (the 160 px loupe 28 px above
  the strip, following the finger inside 96 px of each side, its frame, staying on release, a fine drag inside, + and −, ✕, a new letter, the
  field's focus kept), text L's 200 px, Fun's round glass, Expert's ticks, Reduce Motion's fade, the docked summary card and its pointer
  target, the hand-over to the anchored tag, the chips' counts and combinations, a greyed chip, a chapter, the pill, the screen reader's
  slider, 1.3.7's Filters and The map, 3.3.1's Also by a real click (one Undo step) and the filter's empty line with the 8 registered lines
  (MUTATE: follow, stay, gap, dock, target, filter, also, focus). test11x's filter check and test12f's [one] press the search's chips.
- *Go, your own route, the time panel and the time left* (`world/route-mine`, `world/time-panel`, `world/route-plan` the visitor's order,
  Make it mine's copy, Fun's step, the refill and the place bar's out, `world/wall-route` want and out, `world/long-wall` a copy one level
  below, round P10.7d, calls 141 a, 143, 147, 156): `tests/test13s.js` (Node, 1 s) runs the study's worked examples on the real-length wall:
  the plan from 12.0 m (the palace, the twin church, the domed church; 8.4 m, the cost 20.6; the twin church first 27.2), the visitor's order
  kept (domed first: 19.8 m, about 11 m more), one place, a long list (14), Make it mine's roles, Fun's one-minute step, the refill of the
  places to come only and the place bar during a tour (MUTATE: kept, extra, notchby, copy, refill, out). `tests/test13t.js` (about 3 min, on
  the long wall) clicks and types on the page: the console's `fs_go`, `fs_reorder`, `vt_panel` and `vt_left` first; My list's pill, the
  plan on the wall, Move up by the keyboard, I'll explore them myself; Explore's clock, Quick, the slider dragged by the mouse, ArrowLeft and
  its `aria-valuetext`, a place out (transparent and dashed), the last place kept; Fun's A bit more; On tap's Take me there leading to a
  place that wakes on arrival; the start balloon's Change the time and the Mini's Stops' time left; the new voice lines in EN and PT, Fun
  and Expert; 6.1's read-only Your own route and 6.0's line (MUTATE: order, bar, slider, fun, take). Rewritten to the new model: test13n
  [card] (Take me there is on), test13l [list] (My list in the planner's order), test13r [depth] (a copy one level below its source).
- *Search everywhere: games, the mic and Ask, Explore merged with its filters, the removals* (`world/find-plan` the hidden count and
  `facetFilter`, `world/ask-plan`, `world/find` the hint row, the mic, the filter sheet, `world/on-tap` a detail's card, `world/camera-ask`
  Ask filling My list, `screen/explore` the merged order, `world/route-lead` the wake band, `phone/lab-mic`, `check_structure.js` the
  removals, round P10.7e, calls 141 a, 150, 159): `tests/test13u.js` (Node, 3 s) runs the pure rules on the Lab wall's real fixtures: the
  hunt's hidden answer never listed and counted for the hint row (places and sections still found), the 1755 fate from the condition
  scale's ends, `facetFilter` (main and Also, any within a facet, every facet chosen, the counts with their own facet left aside), the time
  asked in EN and PT and its nearest notch, `askPlaces`, and the structure check's removals at 0 (MUTATE: hid, fate, any, across, also,
  minutes, more, removed). `tests/test13v.js` (about 90 s, on the long wall) clicks and types on the page: the console's `fs_game`, `fs_ask`,
  `fs_explore` and `fs_wake` first; the hunt's hint row typed by the keyboard and its rung; the detail's card and Show me; the field's
  microphone and the Lab's stand-in, 1.3.7 › Voice's three values; Ask's route chip, Add and Go; Explore's filter sheet without the camera and
  the wall's reader after it; the list pill's heart; 6.1's Make it a route with its Undo step; the new lines in EN and PT, Fun and Expert
  (MUTATE: hint, show, mic, list, facet). Moved to the new names: test13k [hidden]'s mutation, test13m [filter] (`facetFilter`,
  `findFacetCounts`), test13n [filter]; test11y [explore] (the places grouped by section), test12v's tap (Tours scrolled into view), test13l [voice] (22
  search lines), test13t [lines] ("Let the guide order it"), test8t (the agent's `list_add`, its ten words) and test8u (`list_add`; the
  console's scenes counted to 115).
- **The facets, the graph and the medals** (`world/suggest-graph`, `world/suggest`, `world/suggest-scenes`, `world/game-plan` the medals,
  `screen/album` `D.wall.medals`, `card/terms` the facet kinds, `world/places` the demo facts, round P10.7f, calls 145 b, e, g): `tests/test13w.js`
  (Node, 1 s) runs the graph on the study's fixtures (`s47/graph.js`: the seven places, their demo facets, the two own links): a value's
  specificity (1.00 / 0.68 / 0.45), the 9 proposed edges of the 17 pairs sharing a facet, the five with a card at 0.98, 0.97, 0.94, 0.72,
  0.55 with their reasons and tiers, the gate's years hidden (0.98 -> 0.97), a hidden pair struck through and never back, each place's top
  3, the dots, Fun's confidences, and the eleven medals' coverage on the Lab's real `D.wall.medals` (MUTATE: spec, noisyor, threshold, top,
  hidden, medal). `tests/test13x.js` (about 45 s) clicks on the page: the console's `sg_graph` and `md_lost`; the page's graph; Its facts'
  Filippo Terzi on the castle proposing the twin church with its line (one Undo step); Explore's Still standing; 8.2's facet kinds and
  + Add; 6.2 › Medals' How many and its check; a block's Facts draft accepted; the Related block's Linked source (MUTATE: confirm, hide,
  facts, today, medal). Moved to the new model: test13u [fate] (Ruin reads Lost), test13v [ask] (the chip fills its 20 minutes, at most 5),
  test13i ([badges] now test13w [medals]; its places regex reads an Also), test11y and test13j (the medal stamps, 6.2's Medals item, 1.3's
  reference), test9v [nearby] (the picks are the palace's Linked places), test10q [editor] [set] [offer] (one published Azure set: Ryan ·
  Duarte offered, Sonia · Raquel this computer only; the pick on a complete stand-in set).
- **The suggestions' engine, the moments, the one pace and the in-tour asks** (`world/suggest-plan`, `world/suggest-moments`, `world/tour-asks`,
  `world/suggest-scenes`, round P10.7g, calls 145, 164, 166): `tests/test13w.js` (Node) also runs the engine on the same fixtures: [rank] the
  ranker's top 3 per place (§4.5, MMR, offered at 0.40; Fun's top 1 on the domes), [session] the visit's three steps (the domed church
  "worship, from the Twin-tower church"; Fun's step 3; the half-life; the gates; Not this kind), [pace] the one pace (an ambient offer at
  3:00 holds the ask until 7:00; the ask first; three asks; the first minutes; a Solemn scene and 2 min after; two ignored double the
  gap; silence keeps the default) and [gate] the Lab's gate with its Economic Also at 0.98 (MUTATE adds prior, mmr, memory, order, asks,
  silence, solemn). `tests/test13y.js` (about 3 min) presses the developer's controls: the console's `sg_stop`, `ask_quiz`, `ask_pace`
  and `sg_fun`; What next?'s For you at a tour's end on the wall and the search's For you (a real tap opens one); Settings › The guide ›
  Suggestions Off and back; App › 1.3's Where to ask and 6.0 › Azu's offers' How often, each one Undo step (MUTATE: add, pace, ask, fun,
  foryou). Moved: test13u and test13m (the gate's Economic Also: two Economic places), test13x [facts] (0.98), test11y (Choose asks the
  look only by default: its onboarding checks set Where to ask At the start), test8u (the console's scenes counted to 121).
- **The wall comes alive: the moments, the show, Dusk and the sound walk** (`world/moment-plan`, `world/wall-show`, `world/sound-walk`,
  `world/moment-scenes`, round P10.8, calls 115, 170): `tests/test13z.js` (Node, 1 s) runs the moments' rules on the Lab wall's real
  moments and uses: [order] the parts in time order (the build check names them out of order), [auto] 6.3's Automatic row left to right,
  [quick] Quick's 45 s (each part sooner, its own run, a part at the end left out), [forms] Calm's four stills cross-faded, Reduce Motion's,
  Fun's beats, [pace] one show a visit, 10 min from a show or a scene, never two shows in a row, How often Off leaving the finale alone,
  [budget] the show counted alone (20 of 25), the moment uses out of the ambient budget, [dusk] one by one under 3 light changes a
  second, Calm and Reduce Motion, [walk] the sound walk's shares and equal-power gains (MUTATE: order, auto, quick, pace, budget, walk).
  `tests/test14a.js` (about 2 min) presses the developer's controls: the console's `wl_show`, `wl_calm`, `wl_glow`, `wl_walk`; 6.3's list
  and the show's parts in place, + Add a part one Undo step, Try; 3.2's section sound (the market's H6 bed and its +12 dB); 3.3.2's shapes' Role; call 170's
  names, the central band and `sg_stop` (the castle added comes next); What next?'s For you eyebrow above its row (MUTATE: fire, finale,
  calm, glow, walk). Moved: test12f, test12j, test12g, test12e, test13h (Castle Hill, call 170 b), test8u (the console's scenes counted
  to 125), test9o and test11e (the tours' music on by default: the Explorer track at 75 %), test12s (ElevenLabs SFX at 11
  credits a second), test13b's wt_lead (the palace, heard, gives its look offer: P10.7g W3, call 170 c), test13d (the palace unheard for
  the ambient offer's own timing).
- **The city through time and the show for everyone** (`world/time-plan`, `world/wall-acts`, `world/show-watch`, `world/time-scenes`, round
  P10.9, calls 118 Q8, 173, 174): `tests/test14b.js` (Node, 1 s) runs the pure rules on the Lab wall's real scene and moments: [acts] the
  four acts in order at Normal and Deep, the quake shifted after act 1; [quick] acts 1-3 in 40 s on the region; [stills] one still an act;
  [slider] the acts' four stops on the Years axis, continuous; [finale] 45, 75, 90 s; [notnow] never offered again the same visit; [end] the tour's end at the show's spot as a soft
  rule (call 177 c: the walk to the spot counted; a finale, a story, a jump unchanged); [shots] the shots and the
  film (the show's span first, call 177 b, never the whole long wall; each arrival, the palace last; Calm slower, Reduce Motion cuts); [spot] back, side, there, a long wall's
  reachable target (MUTATE: acts, quick, stills, slider, notnow, end, shots, spot). `tests/test14c.js` (about 5 min) presses the
  developer's controls: the console's `ct_acts`, `ws_film`, `ws_ar`, `ws_quick`, `hero_wall`; Not now by a real click; Places › 3.1's
  Acts in place, 6.3's How to watch (one Undo step), Make media's library-first sources (MUTATE: acts, film, spot, aim, notnow, hero).
  Moved: test14a's `wl_show` (the offer's Show me and Not now: the film kept for the scenes, `wmsSetup`), test8u (the console's scenes
  counted to 130).
- **The end's keepsakes** (`screen/capture-plan`, `screen/capture`, `screen/visit-card`, `screen/capture-scenes`, round P10.10, calls 118 Q9,
  177): `tests/test14d.js` (Node, 1 s) runs the pure rules with the route state's reducer on the Lab wall's places: [path] the walked log
  (arrived, a detour's place; a skipped stop never in it) and the path as walked (the detour flagged, a revisit, one visit for the same
  place twice); [card] Fun's stamps, Expert's score only when a quiz was played, the places seen and fewer names at text L, the author's
  Off; [offer] once a visit at the route's end, never from Only in What next? or Off; [frame] the credit line always, Fun's stickers and
  find count; [keep] the photo only (MUTATE: path, card, offer, frame, keep). `tests/test14e.js` (about 5 min) presses the developer's
  controls: the console's `end_postcard`, `end_selfie`, `end_card`, `end_editor`; [share] the download when there is no share sheet (a
  real download); [private] no request off this computer, nothing written to storage; [motion] Calm's freeze with no flash, text L's
  stacked buttons and fewer names; [editor] App › 1.3 › Capture and share in place (one Undo step); [spot] call 177 c's spot on 3.1, the
  planner's metres and the good spot from it (MUTATE: offer, share, flash, spot). Moved: test14b [end] (the show's spot) and [shots] (the
  span's opening), the console's `ws_film` (the view holds the show's span), test8u (the console's scenes counted to 134).
- **The wall's time, and the city grows** (`world/time-plan`, `world/time-control`, `world/time-wall`, `world/time-scenes`, round B1, calls 178,
  181): `tests/test14f.js` (Node, 1 s) runs the pure rules on the Lab wall's real axes, places, records and cards: [at] timeAt and timeYear on
  the stops; [visible] Fun's four stops (1147 among them), Expert's all; [parse] the one date parser; [place] before, standing, struck, gone (Built, Lost in,
  the condition); [proposals] 1300, 1590, 1662 from Built and the pictures, never a stop's date or a recent year, never a hidden one; Accept
  in time order; [problems] the real wall clean, a stop out of order, an act off the axis, the acts out of its order; [depicts] proposed and
  own, the Today label check; [clock] no move without `by`, one `timeChanged`, home; [when] the palace in depth's When (MUTATE: at, visible,
  parse, place, proposals, problems, depicts, clock, when). `tests/test14g.js` (about 2 min) presses the developer's controls: the console's
  `tm_grow`, `tm_home`, `tm_fun`, `tm_cue`, `tm_editor` and `ct_acts`; [keys] the track's End and ArrowLeft and its screen reader words;
  [card] the palace's true Today; [editor] 3.1 › Time, 2.4 › Through time (one Undo step), Lost in, Depicts (MUTATE: grow, home, fun, cue,
  editor). Moved: test14b [slider] (the acts' stops on the axis), test13i [sort] (`parseDate`), the console's `ct_acts` (the time control).
- **The wall in the world, today's city on the tiles, and the time's sweep, rings and highlight** (`world/geo-plan`, `world/geo-osm-lab`,
  `world/geo-wall`, `world/map-layers`, `world/geo-scenes`, `world/time-plan`, `world/time-control`, round B2, calls 178, 184): `tests/test14h.js`
  (Node, 2 s): [fit] a synthetic wall from a known strip camera recovered within 1 %; [worst] a moved point raises the worst; [fold] two
  crossed points fold, named; [streets] a street's baked points on the camera's projection, and back through `wallToGeo` within the fit's
  median; [credit] the map records credited (ODbL); [google] Google refused as a bake source; [when] the layers' When is Today; [api] the
  door of São Paulo, the site's 3.4 km, the today record and its migration; [sweep] each Built year on its own beat in time order, Calm
  slower, Reduce Motion steps; [zoom] the quake's highlight and its zoom; [along] three sections each its own scale along the river, each
  stretch's slope within 2 %; [panel22] the 22 m panel's ten sections along a 12 km river, every slope within 2 %, the two directions
  inverse; [blend] the Lab section split in two, the eye gliding with no jump, each section's own camera at its middle (MUTATE: fit,
  worst, fold, streets, credit, google, when, sweep, zoom, along, blend). `tests/test14i.js` (about 2 min) presses the developer's controls: the console's `tm_sweep`, `tm_rings`, `tm_highlight`,
  `geo_points`, `geo_streets`, `geo_shore`, `geo_spots`, `geo_time`; [forms] Fun, Reduce Motion, text L; [editor] Georeference, Highlights,
  Where it stands today (one Undo step), the painted spot, 5.2's Map layer looks (MUTATE: sweep, rings, highlight, points, streets, shore,
  spots, time). Moved: test14f [visible] and the console's `tm_fun` (Fun's four ticks), `tm_grow`'s and `ct_acts`' waits (the sweep runs),
  test13x (3.3.1's Today row at `today.state`), test8u (the console's scenes counted with B2's 8).
- **The beat: stories on the wall and like a film** (`world/story-plan`, `world/story-show`, `world/story-editor`, `world/story-scenes`, round B3,
  calls 178, 187): `tests/test14j.js` (Node, 1 s): [record] one reader (S1 on 6.4, the palace's and the square's card stories by reference
  to their rows, the acts, the show); [lengths] Quick within Classic within Deep; [profiles] Fun, Expert, PT, Calm, Reduce Motion, text L,
  a legend's kind line; [when] a beat's stop and zoom stop, an act's stop; [where] a part, a frame in cm, a marker, a spot today, an act's
  region; [problems] the build's checks on copies; [ref] an act's and a row's words read by reference; [reach] the cards, 6.4, the acts,
  the finale, the offer (MUTATE: lengths, profiles, problems, ref, reach). `tests/test14k.js` (about 2 min) presses the developer's
  controls: the console's `st_wall`, `st_film`, `st_pombal`, `st_square`, `st_editor`; [forms] Fun, Reduce Motion, Calm, text L, PT in the
  reel; [ways] the ✦ menu's A story here, the finale's Tell me the story, How we know (MUTATE: wall, film, pombal, square, editor, forms,
  ways). Moved: test8u (the console's scenes counted with B3's 5).
- **More routes: the story route, the cameo's prop, topic routes, the Butterfly** (`world/story-route`, `world/route-stack`, `world/route-themes`,
  `mascot/props`, `world/story-route-scenes`, round P10.11, calls 178, 190): `tests/test14l.js` (Node, 1 s): [links] S5's stops are its links;
  [lengths] Quick 3, Classic 4, Deep 5 stops; [choice] the one dilemma's branches, never in the flow; [cameo] the captain's hat and the man's
  cameo voice; [end] the callback; [stack] push, take, find, the max; [themes] a topic with 3 places, the ranking; [problems] a link to no
  place (MUTATE: links, lengths, choice, stack, themes). `tests/test14m.js` (about 2 min) presses the developer's controls: the console's
  `rt_story`, `rt_choice`, `rt_theme`, `rt_butterfly`, `rt_prop`, `rt_editor`; [forms] Reduce Motion, PT's Butterfly, no camera (MUTATE:
  story, choice, theme, butterfly, prop, editor, forms). Moved: test8u (the console's scenes counted with this round's 6).
- **Time 80 %: the zoom into 1755, the day, the visitor's hour, time in the card, a step that moves time** (`world/time-plan`, `world/time-day`,
  `world/time-card`, `world/time-day-scenes`, `media/compare`, `world/step-onwall`, `world/sound-walk`, `world/route-stack`, round Time 80 %,
  calls 178, 184, 193): `tests/test14n.js` (Node, 1 s): [zoom] the zoom's hours, the clock's hands, a zoom tag, J3's telling; [day] the Day
  axis's looks and blend, Night's floor over every pixel, Dawn and Dusk never darker, the glide under 3 light changes a second; [sun]
  `sunPhase` at known Lisbon hours; [offers] the real hour and 1 November; [card] an event's stop, the life line; [step] a step's Go to a
  time; [when] a list of tags (the lanterns, the carriage), a use resting out of its When alone (MUTATE: zoom, day, sun, offers, card,
  when). `tests/test14o.js` (about 4 min) presses the developer's controls: the console's `tm_zoom`, `tm_day`, `tm_now`, `tm_card`,
  `tm_step`, `rt_butterfly` (call 193 b); [pills] no wall pointer over Explore (call 193); [forms] Fun, Reduce Motion, text L, PT; [editor]
  3.1 › The day, 5.2 › The time of day, Two stops, Its life line, Go to a time, a sound's When (MUTATE: zoom, day, now, card, step,
  butterfly, pills, forms, editor). Moved: test8u (the console's scenes counted with this round's 5).
- **80 % Stories: the shelf, the weave, the endings, the tile comic, myth or fact, S2 and S3** (`world/story-shelf-plan`, `world/story-shelf`,
  `world/story-weave`, `world/story-shelf-scenes`, `world/story-plan`, `world/story-show`, `world/time-plan`'s cyclic day, round 80 %
  Stories, calls 178, 196): `tests/test14p.js` (Node, 1 s): [stories] S2 and S3's lengths, media and ends; [shelf] every story once by
  section, n of m heard; [heard] the memory kept across visits only when allowed; [weave] the wall tour's spine (hook, teaser paid off at its
  next stop, callback, cameo; Fun one, Quick none); [ends] never two asks in a row; [offer] a story's first place, the 4 min gap; [day]
  night on to dawn (MUTATE: shelf, heard, weave, ends, offer, day). `tests/test14q.js` (about 5 min) presses the developer's controls: the
  console's `st_shelf`, `st_weave`, `st_offer`, `st_myth`, `st_comic`, `st_card`; [forms] PT, Fun's stars, text L's panel (MUTATE: shelf,
  weave, offer, myth, comic, card). Moved: test14o's `tm_day` (night › dawn forward), test8u (the console's scenes counted with this
  round's 6).
- **80 % · The map: from the wall to the city, today's city from the painter's eye** (`world/geo-way-plan`, `world/geo-way`,
  `world/city-screen`, `world/geo-rise`, `world/geo-way-scenes`, `world/story-shelf-plan`'s card pick, round 80 % · The map, calls 178, 199):
  `tests/test14r.js` (Node, 1 s): [bearing] distances and bearings against hand-worked values; [facing] the arrow hidden until Verified,
  bearing minus facing; [url] only the destination; [words] Fun's walk or tram, Expert's km and compass; [here] the museum past the wall's
  right end; [mappx] a spot on a static map; [pick] the card's 3 stories (MUTATE: bearing, facing, url, words, here, mappx, pick).
  `tests/test14s.js` (about 6 min) presses the developer's and the visitor's controls: the console's `st_more`, `geo_here`, `geo_go`,
  `geo_city`, `geo_rise`, `geo_wipe`, `geo_quiz`; [forms] Fun's treasure map, text L's list first (MUTATE: more, here, arrow, go, save, city,
  rise, wipe, quiz). Moved: test8u (the console's scenes counted with this round's 7).
- **80 % · Play and extras: the time loupe, journeys, A day in 1700, Guess the year, several phones** (`world/time-play-plan`, `world/time-loupe`,
  `world/time-journey`, `world/time-games`, `phone/session-plan`, `phone/shared-play`, `world/play-scenes`, round 80 % · Play and extras, calls 178, 202):
  `tests/test14t.js` (Node, 1 s): [loupe] the rim's stops and pick, the circle; [changed] What changed and What stayed, the find held 1 s;
  [year] right, close, far, Fun's choices; [ask] set_time's parse; [era] a place's eras and the filter; [journey] the through-time journey is
  the acts' plan, the authored journey, the build's check; [day] the Day axis along the show; [session] the cleaned messages, a find once per
  phone, the late joiner, the Gallery by date and Fun's pairs (MUTATE: loupe, changed, year, ask, era, journey, day, session).
  `tests/test14u.js` (about 5 min) presses the developer's and the visitor's controls: the console's `tm_loupe`, `tm_journey`, `tm_dayshow`,
  `tm_guess`, `tm_ask`, `mp_two`; [stamp] the postcard's postmark (MUTATE: loupe, journey, day, guess, ask, two, stamp). Moved: test8u (the
  console's scenes counted with this round's 6).
- **P10.13 · The whole prototype fits together: the matrix pass** (`world/matrix-scenes.js`, `tests/mxlib.js`, round P10.13, calls 115, 178, 205):
  one console scene a row (`mx_*`: every route, game and moment, each started by its own control) played through 14 columns (the four looks;
  Fun, Classic, Expert; Quick, Calm, Reduce Motion; text L; a detour and back: the Butterfly for a route, Ask about the view for a game, a
  place tapped for a moment; time moved; two phones); each cell works, breaks or n/a with its reason, and a `MATRIX` line per row (the
  table of `_4.11` §7). `tests/test14v.js` (about 4 min): the routes (mx_tour, mx_topic, mx_story_route, mx_mine); `tests/test14w.js`
  (about 4 min): mx_hunt, mx_rally, mx_puzzle, mx_quest; `tests/test14x.js` (about 4 min): mx_sort, mx_guess, mx_pairs, mx_today;
  `tests/test14y.js` (about 3 min): mx_acts, mx_day (with item 204's check: the show drives the day's looks, Night with its floor), mx_reel,
  mx_shelf (MUTATE: shown, every row's part reported outside the phone; rows, the ✦ menu's rows free to shrink again: the rows started from
  the ✦ menu break at Fun and text L). Every cell's part and the ✦ menu before its tap are read by `mxOverlap`: no row over the next, none
  squeezed below its words. Stale expectations updated in the same round (each says the call
  that changed it): test8t (set_time), test9da, test9m, test9h (the wall's moments in the ✦ menu), test10g, test10i, test11k (pipe), test12u
  (the routes' record), test13j (6.2's list, call 205), test13u (two mutations on one line), test14g (Time's foldouts).
- **80 → 100 % · The wall and Time** (calls 178, 207, 208; `_4.11` §8.1, §8.2, §9 q9): `tests/test14z.js` (about 2 min) through the
  developer's controls: [ids] Accept a stop before the wall's 1758 and Undo it (real clicks): the wall stays at 1758 (G.time holds stop
  ids); [rules] Home after a pause (a real pick, an 11-minute pause, a real tap: home; Never: it stays) and one control on screen (Today's
  city from the control's chip closes it; Through time from the ✦ menu closes the city bar); [looks] Library › 5.2 › Looks by kind › Time
  of day looks (3), Dusk's Strength typed reaches the wall's look through the resolver, one Undo; Dusk warm (a mid grey's red over its blue
  by 40+), never darker; one Day axis a wall; [dial] Fun's lever and the yawn at night (real arrow keys), Expert none; [ruler] Fun's tick
  words inside the control and clear of each other (wrapped under their pictures), each its picture, the guide on the thumb; Expert's eras, True spacing (a real click: c. 1700 at 62.9 %); [card]
  the palace at 1758: In 1758, "In 1758: in ruins", a 1758 block first away from home, the Timeline's Now and the Split's pictures from the
  data; [wall] the Lost tag Short "–1755", the whole words in focus, Full, On focus; the camera at 0.3 with no page error (MUTATE: ids,
  pause, one, cond, eras, lever, ends). Stale expectations updated (each naming the change): test11v (its copy of src/ is the whole folder,
  the kinds 19: the map layers since B2 and the time of day since q9), test14o (the day's looks in Looks by kind; its mutation on the
  library's look), test14h (Calm's sweep an era at a time), geo_time in `world/geo-scenes.js` (one control: the city bar's own ⌂).
- **80 → 100 % · Time, part 2** (calls 178, 208, 210, 211; `_4.11` §8.2): `tests/test15a.js` (about 40 s) through the developer's
  controls: [eras] Expert's eras at text M and L, each its words whole in its bracket (name, short form or initial), the bracket as tall
  as its words, none under a highlight's name; a real tap on the narrow Philippine era shows its full title, a second hides it; [label] the
  model's Reconstruction label never over the open time control, the loupe or the city bar, back when it closes; [lead] a tour step that
  moves time says it first (Expert the move and the date, left out when the step's words say its year; Fun the lever), EN and PT, call
  208; [zoom] the day after shows Le Bas's engraving with its caption and credit, the shaking none; a real pick on 09:30's picture row
  shows it, one Undo (a real click) takes it away; a use tagged to Noon fits only while the zoom shows Noon; [lit] Lisbon's sunset (30
  November about 17:17, 21 June 21:05), the museum open 10:00-18:00, Expert's offer says both, Fun's neither; [date] 13 June the
  fireworks, Christmas the bells, another day none, the walk's tick hears the date; [stops] Two stops: Now on the 1580s the place's
  tiles, Today its picture [short] (Time, part 3, item 214) an era's own Short name: Manueline's "Manu." at text M, the rule's "Man." at L
  (the ladder: name, own short, the rule's cut, initial), typed in Languages & Terms › Eras › Medieval (real keys) the ruler reads it
  (MUTATE: eras, label, lead, zpic, stops, short).
- **80 → 100 % · Time, part 3** (calls 178, 211, 213, 214; `_4.11` §8.2): `tests/test15b.js` (about 2.5 min) through the developer's and
  the visitor's controls: [loupe] the glass fades in, its edge arrow points at the next change and goes when a real drag puts the
  change inside, held there it is found and ticked in Expert's list (the section's name, each change's How we know: the patch its file's
  evidence, a lost place what stands in its place today), Fun no list, the glass stays as a scene starts, a film story closes it; [stamp]
  the Time detective's own art once held; [day] A day in 1700's day is data (its shares give the rule's numbers; a real edit of Morning's
  share in 6.3 moves the day, one Undo), Expert's bell in the top bar (Prime · Dawn, Vespers · Dusk; Dusk's bell typed in 3.1 reaches
  it), Fun's guide wakes the city (dy_wake, delighted); [m1] the palace's model sinks into the tiles past 1755 and rises back, Reduce
  Motion a cut; [g1] the sort's landed cards stay on the time control's track, numbered at their years; [j3] The morning of 1 November
  is a 6.3 journey over the zoom (five hours, no problems, Classic and Expert at Normal and Deep), Watch the morning (a real tap) plays
  it, its end the quiet then the rebuilding line at 1758; [dates] the year's sounds' rows have their demo and reach the signature
  (MUTATE: arrow, list, stamp, day, bell, sink, lands, j3, quiet). Stale expectations updated (naming the change): test14n (J3's telling
  is the journey `journey:morning_1755`, its home world/time-play-plan.js loaded), `tm_zoom` in `world/time-day-scenes.js` (the story's
  id).
- **Decision pass, step 1: the sheets' gaps** (calls 226, 230): `tests/test15h.js` (about 2 min), by the Editor's and the visitor's own
  controls: [normal] one name for the middle length (1.7's experiment Quick · Normal, 6.4's From Normal and Plays in, no Classic in four
  tabs nor the console's scenes, the key `classic` kept); [spots] the standing spots' rules, 3.1 › Tracking › Safe standing spots (the
  floor plan, + Add a spot and Remove by real clicks, one Undo step each), a tour's start naming the place's spot once a visit, A step
  back past Too close and its way out, none during the show's good spot; [beats] 6.4's + Add a beat, Move earlier, Its place (the old
  part cleared) and Remove by real clicks, one Undo step each, the dilemma moving as one; [stops] 6.3's + Add a stop (the axis's next,
  its line a new word, the journey check clean) and Remove, one Undo step each, none on a scene's journey. `MUTATE=1` turns normal,
  spots, beats and stops red. `tests/test9m.js` [half]: the card's ✦ menu at Half offers the card's rows only (no wall game, no A story
  here, no moment), the wall's menu has them (`MUTATE=1` offers a game at Half: red).
- **M2 review (the developer's notes of 2026-12-01: notices, pointers, On tap in the world)**: `tests/test15j.js` (about 45 s): the console's scenes (world/ontap-scenes.js) pressed as the developer presses them, then real clicks: [system] the app-state notices' one solid look and dock, their ground per style and mode, Icon tile by its row; [pointers] at most 2, the target first, the tour's bead counted; [row] Story, Guide, Save, Media, the chooser, 1.3 › Buttons by real clicks (add a button, pick its action, it plays; a 6th warns; remove); [world] the float on the wall beside its place, its line, its clearances, turned 30°, docked at 20 cm, Placement and Line by their rows, the Line's cell per style; [shape] plaque and bubble; [enter] the entrance and its Calm and Reduced forms; [reach] free spots vs docked on the short and the 22.5 m wall (REACH lines). MUTATE=1 turns each section red.
- **On tap, the developer's review (round L3b)**: `tests/test15nb.js` (about 4 min): [body-stays] [greyed] [cascade] [visible] [turn] [slide] [string] [picture] [lines] [selected] [off-wall] through the console's `ontap_*` scenes and real clicks on 2.7 and the Preview strip (its header lists each); `MUTATE=1` turns [body-stays] and [picture] red.
- **On tap's composer (round L2b, R3 On tap)**: `tests/test15n.js` (about 4 min): [compose] every Body x Buttons place x Line x Sub-buttons
  x Layers (2,688) in Premium and in Playful, closed and with Media's kinds open: inside the band, buttons 44 pt, no words on words, 4.5:1 on
  their ground (COMPOSE lines: the counts, the docked, the warnings hit); [looks] `ontap_recipes` (9 recipes x 4 looks) and `ontap_matrix`;
  [fallback] the named warnings, and by real picks on 2.7's Compose (Arc + Hide: "Arc round the marker needs a marker: using Small dot", the
  dots, Back to the recipe, Undo); [recipes] the round trip and the Recipe row's one pick; [idle] the bob: rest centres hit at 8 phases, at
  most 4 pt, a real press holds it 1 s, Calm half, Reduced still, one loop slot; [turn] `ontap_turn` and the hinge at 45 deg; [guard] the frame
  guard's rule and order. MUTATE=1 drops Line None's needs check: [fallback] red.
- **The app shell on one registry (round L2c, L2's hand-off)**: `tests/test15o.js` (about 30 s): [plano] the Plano tab lists every _6.0 §4.2 block with its status chip, nothing writes; [bar] shell_bar and 1.3.4's item list by a real pick (one Undo step, the 6th's warning); [lists] shell_lists (Choose, Settings, Explore per audience) and 1.3.6 › Sections on the scope bar's audience; [guide] a tip's Button from the registry; [mini] shell_mini and a real close of a playing card; [offline] net_forms and one row per registered form; [cues] the record D.app.cues, 1.2.5's channels, 1.4's reference; [traits] 1.1's traits, Distances by a trait (MUTATE: bar, mini, plano). test15n also: the 12 recipes (W's looks merged, addendum 2), a fresh first run's default per Style, Card only in ontap_recipes; test11w and test11x read the composer's float.
- **The visitor's state as save slices (round L2d)**: `tests/test15p.js` (about 40 s): [slices] the twelve slices in `_6.0` §3's order, packs kept, `P.suggest` session only; [forget] the console's forget scene: only `P.packs` left, a new id, consent unasked, no saved place; [visitor] Settings › Help and about › New visitor by real taps (one question, Start again · Cancel; Cancel keeps My list); [editor] the Editor's Forget is the same New visitor; [tips] Show me tips and questions again = guidance's named partial clear. MUTATE=1: Forget skips the routes slice ([forget], [visitor], [editor] fail). test15o's [cues] (round L2d): 1.4 holds the channels and all 13 cues, each Try (a real click) plays its cue; 1.2.5 Motion no cue row.
- **The developer's notes on V1b (round V1c)**: `tests/test15y.js` (about 1.5 min): [icons] AR and 3D glyphs where they are used, a glyph per AR state; [dots] each status its `--ts-dot-*` token, 3:1 on its ring; [open] the AR button, the gear and the AI button lift with a halo outside while their panel is open; [panel] the AR status panel by real taps (its rows, Connection from the network and the packs, the camera refused, Find the wall again, Settings › AR, a tap outside folds it, its three Editor rows); [azu] the AI button alone, the mascot apart, one AI panel from either growing out of it, no "hey", the jump in and out by real drags, Settings › In ✦; [mini] one AI button after 8 redraws of a minimised tour; round V1d: [one-azu] one Azu shown in every state (wall, Mini, tour at Half and minimised, the AR and AI panels, resting in the AI button); [sheet] with the Mini Azu stands above it and comes back after, no wall name under it, a landscape phone keeps the AI button; [tabs] every Tab bar tab shows its word in the four formats; [ink] the contrast checker counts icons, placeholders and the wall's labels. `MUTATE=1` turns [dots], [open], [panel], [azu], [mini], [one-azu], [sheet], [tabs] red (about 2 min).
- **The wall screen and the card, redesigned (round V1b)**: `tests/test15x.js` (about 3 min): [top] the search, the gear and the AR button on the bar's grid, the gear's Settings = You's; [ar] the AR button's dot and glyph per state, its panel out of the button and folded back, Use the wall's photo and Back to AR; [card] X · Screen ‖ Wall · ⌄, the Mini above the bar with the guide on, Wall for a tour and a story (Panel, Fan), Screen back; [azu] Azu dragged to an edge and its Settings twin; [rows] each new row on the phone; [glass] the round's pieces over pictures 4.5:1 / 3:1 on the worst pixel, 4 looks x sunlit and shaded. `MUTATE=1` turns [top], [ar], [card], [glass], [azu] red. Round V7h1 [ar]: the AR button open while a panel shows, the panel on the style's "A panel enters" preset (MUTATE=v7h1).
- **The markers on the real wall and the wall's keep-out, validated for M3i and M3j (round V4)**: `tests/test15w.js` (about 2 min), the long wall swept along: [land] a phone held sideways shows the wall's names, none under the bar's rail; [keepout] no shown name under an edge pointer; [offedge] no name drawn past the screen's edge; [timeland] the ✦'s time control opened on a phone held sideways stands on the screen, left of the rail, the names over it shown. MUTATE=1 or land, keepout, offedge, timeland. test11y [labels] meets the action bar's whole box (a sideways phone's rail), MUTATE=rail.
- **Settings, Explore and You as validated for M2b5 and M2b6 (round V3)**: `tests/test15v.js` (about 1 min): [scene] the console's `shell_settings` (the dim, a tap on it closes, Adaptive Off's held line, a fixed area kept); [dim] the gear and a tap beside the sheet on a tablet held sideways; [help] How to use the card a Help row; [areas] App › 1.3.3 › Settings shows › Areas; [you] four numbers two by two on a phone, one row on a tablet. `MUTATE=1`: [scene], [dim], [you] turn red.
- **The L1c hand-off and the page that fits the screen (round L2)**: `tests/test15m.js` (about 2 min): [offer] the guide's offer waits while On tap's panel is open and comes after it closes; [words] its line at most 14 words for every place, EN and PT, Fun and Expert; [nav] the Navigation bar in the Navigation family with its two users' reference rows (1.2.4); [pointer] the main screen's pointers are the kit's Pointer, the target ringed; [card] the Tile on the Card, its tag and summary on Panel; [preview] the Preview at the Editor's top (Also in Unity, each tooltip naming Unity; Lab only), folding by a real click; [fit] the page never scrolls at 1366x768 and 1920x1080, Run the self-test on 1.2.6; [picker] the toolbar's wall picker by a real pick. `MUTATE=1` turns [offer], [pointer] and [fit] red. test12z's [shell] now asserts the page fits and the Preview's fold (the fold chip retired).
- **The kit finished on the flow (round L1c)**: `tests/test15k.js` also [tilt] (words at most 1 degree, pictures and stickers 1.6-2.6), [panel] (the picture's bleed, the title 1.6 x body, Playful's 56 main disc), [tail] (RoughFrame's tail within 4 pt of the line's end), [morph] (On tap into the card: one picture, the title mid-path; Reduced a cross-fade), [cues] (`ds_cues`), [focus] (the one ring), [sun] (`ds_sun`); about 75 s. `tests/test15l.js` (about 270 s): [contrast] the first flow x 4 looks x 3 camera walls (as photographed, sunlit, shaded) measured on what is drawn (words 4.5:1, large words and icons 3:1), WORST lines; [bright] Bright light on the sunlit wall only. `MUTATE=1` reds each.
- **The design direction on the first flow (round L1b)**: `tests/test15k.js` (about 45 s): [families] the console's `ds_components` (components/ds-scenes.js): chrome, content and system notices in Premium / Playful x light / dark, each pair apart in at least 2 of ground, face and shape, no notice glass, serif or drawn, the content serif with the motif or drawn; [presets] each shared preset on its tokens, Reduced a 0.2 s fade, Still none; [roles] On tap's role colours in Playful (one saturated fill) and Premium's white pill on the picture; [flow] `ds_flow` in Premium light. `MUTATE=1` turns [families], [presets] and [roles] red.
- **M2 to 100 % (the developer's answers of 2026-12-01: Services and the app shell)**: `tests/test15i.js` (about 2.5 min), by the preview
  bar's, the visitor's and the Editor's controls: [offline] the Network stand-in (mobile data, slow, offline), the banner, its OK and the
  Offline mark, a metric waiting in the outbox, Ask's offline reading with Azu's line, a Learn more link that waits, the live voice's no
  network, Back online sending what waited, 1.5 › Without a network; [slow] Ask waiting the slow seconds, then the slow line; [noar] the
  No AR stand-in (the flat wall and its mark; Explore when 1.3 says so); [consent] the four short lines, More and the privacy sheet, the yes
  withdrawn by its switch, Settings › Privacy; [motion] the Reduce motion line and Motion level's help; [ontap] On tap's Aa and the scope
  bar's ⚠ empty rows opening the App tab (On tap, Settings); [sound] 1.4's UI sounds and Cues as accordions, a cue's Try, 4.1 › Sound's
  pick, the mix's Quieter; [packs] the offer once after the consent, the Wi-Fi rule (Download waits on mobile data), Remove, the budget's
  warning on 5.5, Sound of the place silencing the walk; [a11y] 8.1's alt text and captions per language, Go to, the Media frame's label;
  [bar] the action bar's look as design cells and Explore's games before the tours for Fun. `MUTATE=1` turns each section red.
- **The developer's notes: Feedback, roles and the small adds** (calls 225, 226; `_4.11` §8.13): `tests/test15f.js` (about 2 min):
  [plan] the pure rules (the readable message, the event schema dropping any other field, the variant pick, SUS, UEQ-S, the visitor's
  sheet row and CSV, `sessionApplies` and the roster); [correct] the console's fb_correct and Add something by real clicks and keys;
  [learn] Learn more's three links, a real click opens one, 3.3.7's + Add a link with one Undo step; [learnblock] (call 229) 3.3.7's
  + Add block › Learn more by a real click, mid-card its three links (one opened by a real click), the foot keeps none, Chips three chips; [consent] the consent after Start,
  No thanks sends nothing, Yes an anonymous id and the card's event; [study] the console's fb_study (the variant on every event, SUS 75,
  UEQ-S 2 / 2, the study's row) and the presence experiment; [editor] App › 1.7's rows, Study mode by a real click and Undo; [roles] the
  Guide with a follower and the big screen (two frames): they follow the years and the scene, Explore keeps its own, Back to the guide
  re-joins, the roster counts. `MUTATE=1` turns plan, correct, learnblock, consent, study and roles red. `tests/test15g.js` (about 70 s): [numbers]
  2.3's Numbers by a real click, the same as Today's city; [rank] a filter's places 1.3x, the rest 0.8x, Off none; [state] (call 229)
  Today's city: each pin and list row with the wall marker's condition badge in its colour, the legend from the scale; [street] Go see it's Street View link; [river] adds_river and Reduce Motion's still water; [caption] a real click on a
  caption lights its place, 3.1 lists the two stand-ins; [story] end_story and the ship and a stroke by real clicks; [clip] the chip,
  Record's ten seconds, the preview, Share; [challenge] end_challenge, the welcome's line, 6.2's Today's code the desk's. `MUTATE=1` turns
  numbers, rank, state, river, caption, story and challenge red.
- **80 → 100 % · The map, part 3** (calls 178, 222, 223; `_4.11` §8.3): `tests/test15e.js` (about 2 min) through the visitor's and the
  Editor's own controls: [crowd] Today's city at the painting's east end, Expert and Fun at text M and L: no word under the phone's chrome
  or off the screen, the edge arrow's words by their arrow and You are here clear of them, no wall name under the chrome, no pointer showing
  under the badge; [pick] 3.1's map picker by a real click, snapped, one Undo step; Alt free; [nudge] the arrows on the picker (Shift 10 m),
  a burst one Undo step; a pressed handle on the Lab's wall selected (the place under it never tapped) and nudged; [today] 3.3.1's Pick on
  the map; [spot] M16's + Add a spot, named from the open map data, an answer the questions can pick, one Undo step; [wikidata] the
  proposals by name, Accept links, Refuse keeps out, a place's point gone comes back new; [proposer] the painting's ends and river, Accept
  a softer point; [oldmap] Expert's 1650 plan drapes Tinoco's plan over the east end, its credit, Fun no switch, the record public domain
  with its nine points. `MUTATE=1` turns each red (crowd, pick, snap, nudge, today, spot, wikidata, proposer, oldmap). test14h gains
  [along], [panel22] and [blend] (Node). Stale expectations updated: test8p's route chip and the model's list_add (P10.7e: My list, on the
  Lisbon wall; 33 words), test12h's [stage] (the card's top band: Stories here since round 80 % Stories), test13o's stand-in cards (the
  study's blocks, each card's own); test11a's [media] green by the fix (the Today Map drawn by the Media frame). With the new look and
  use: test14h's [when] counts five map uses, test14i's [editor] six Map layer looks; test15d's [rise] taps the painting itself, never the
  phone's chrome (a pointer now sits under the direction badge).
- **80 → 100 % · The map, part 2** (calls 178, 219, 220; `_4.11` §8.3, §8.2's S1): `tests/test15d.js` (about 3 min) through the visitor's
  controls: [rise] Fun's cells pop with soft ticks, Expert's real tap names a building's height, the sources line; [name] the palace's today
  one true name (the Praça do Comércio) on the card's Visit, its Today Map, Today's city's list, Go see it and show_today; [edge] its spot
  past the painting's east end held at that edge with "0.7 km east", never at a false spot; [offer] Lit like now waits while show_today's
  answer is open and comes once it closes; [beds] the night watchman (bed, caption, steps then bell) and the dawn birds, quieter at Calm,
  the records CC0 from Freesound; [names] Expert's street names (none over a pin or another) and scale bar, Fun's few big names on the dark
  treasure map; [filter] the search's filters on the pins and rows; [fly] Show me on the wall flies, Calm cuts; [route] the route's line
  over its casing, Fun's trail to an X; [chalk] Fun's chalk lines, Expert's glow, the knob Off; [where] three Where today questions, a real
  tap's Warm or Cold with the metres off, then Colder and Warmer, Expert's pin dragged onto today's spot answering right, Fun no pin.
  `MUTATE=1` turns each red (name, edge, offer, beds, names, filter, fly, chalk, rise, where). Stale expectations updated by call 220 (the
  palace's true today): test15c [today] and [ask], the scene `geo_go`'s visit card check.
- **80 → 100 % · The map and the card's today** (calls 178, 216, 217; `_4.11` §8.3, §8.4): `tests/test15c.js` (about 1 min) through the
  visitor's controls: [today] the card's Today Map and Today's city name the palace's spot alike, one edit reaching both; [gallery] Order By
  date, its year band, a real click opening the viewer on the same picture; [story] the square's Story block its own picture; [here] You are
  here on the Wall Locator (Expert's Madre de Deus line) and in the welcome; [held] a place held in view with Today's city on; [ring] the
  ring inside the phone, no two on one spot, none unverified, Off or at text L; [swing] the arrow's swing, none under Reduce Motion; [go]
  Expert's times and opening line, the phone's map app's geo: URL by a real click, Fun's one Let's go!; [step] a tour step's today form;
  [ask] show_today in the live manifest and offline; [end] the route's end offer, a real click opening today's city. `MUTATE=1` turns each
  red. test15b gains [m1]'s sink curve (`sinkcurve`) and [g1]'s marks off the labels (`landrow`); test8t counts eleven tools.

- **The app shell, M2 ready (round L2e)**: `tests/test15q.js` (about 4 min): [instruments] (round L3h) a child's visit: the guardian's page says why (Under 13, you decide), and after the child's yes the look and the visit start on Playful and Fun; [flow] (round L3g) the entry rethought by real taps from Start the app: Start hands over by itself, the consent first (its two lists, No left and Yes right the same size), the look page and its picks at once, the visit page, Azu's welcome and its two ways in, the camera's panel over the wall's photo, Allow then finding and the lock, Guide me starting the tour, On my own, Continue without camera and its Turn on the camera, Skip on the look page; [path] (round L3d) PT in tu and the wall's own words over the framework's, Choose's title by the audience, the camera page's demo in the four formats, the ✦ on the sheet's foot over nothing with Azu yielding, Explore's Turn on the camera row and its tap, the pack offer's surface and its stepping away, a landscape phone's pointers clear of the rail (redo: the console's entry scenes, Explore with the camera refused, the device buttons); [entry] (round L2f) Start's words in the mode's own ink on the page's ground with the picture clear over the top third, the consent a page on the entry's backdrop with its four buttons on the screen and Yes and No the same width, its four short lines, the first pages and Who's exploring on the backdrop, Choose's Let's go on the screen with four questions, in the four formats; the small controls measured by their hit area (the component's unseen box of at least the touch target); [formats] every shell state (Start, the first pages, the camera refused, the wall's chrome, Explore, You, Settings, Help and about, the consent, the card at Half, a notice, the Mini player) in the four formats: its format's class, no word outside the screen or clipped, every control 44 px both ways, nothing under the safe area, the rule as data; [unprompted] the registry (36 records, each with class, pacing, node, Unity owner), the rules (system notices first, safety over a notice, one at a time, the visitor's answer), on the phone (the network banner holds the ask back, a look shown holds it), the burst's order, the dock's order, no old pacer left; [instruments] without consent nothing written and every feature on, a child's path (guardian, then assent) by real taps, the readable session id and version in Help and about, Adaptive Off recorded and held, one event of each declared M2a kind read back from the session's file, a card's dwell and blocks, no profile in the remote copy outside study mode, Export sessions; [publish] tab 9's lines from the rows' check, + New wall by real clicks, one test a button (Create wall, Cancel, X, Esc, Enter). MUTATE=1: no format classes, notices ignored by the manager, no line written to the session's file: [formats], [unprompted], [instruments] turn red.
- **The wall in the four formats and the AR states, validated (round V1)**: `tests/test15r.js` (about 30 s): [hero] the card's Stories here list under the hero, never before it (the place's title at Half on the phone); [near] the search's "Near ..." line only once the wall is found (plain words while Finding and Finding it again); [offer] a landscape phone: the guide's offer low beside the rail's ✦, over no notice under the search; [peek] a landscape phone: Opens at Peek opens the side sheet (Half); [clip] the search's words end in an ellipsis. `MUTATE=1` turns every check red. `tests/test10e.js` [land] now asks the side sheet to leave sideways (top 0, off the trailing edge).
- **On tap and Wall Life, validated (round V2)**: `tests/test15s.js` (about 40 s): [tablet] a tablet's balloon grows with its words, the eyebrow on one line (`core/theme.js` D.theme.formats); [band] a long PT name: the balloon's words end above `TAP_DECL.balloon_band` of its height (`world/on-tap-compose.js` tcpFit); [const] Constellation's buttons plate has no "Media" header; [leave] the off-screen pointers wait while the float recedes (`world/on-tap.js` tapExit: `tap-leaving`), then come back; [media] Fan-out with Arc fan: Media's kinds in front of the words' piece (tapDepth). `MUTATE=1`: the tablet's width removed, the band ignored, the header back, the old exit, the kinds at z 0: every check red.
- **One version of each thing (round L-dup)**: `tests/test13l.js` [redraw] (above); `tests/test15l.js` [measure]: dark ink (#333) over black,
  grey and white thirds: the worst pixel the black one (1.66:1), never the white (`MUTATE=measure`: the lightest pixel taken, red; the walk
  skipped); the walk's [contrast] measures each part on its worst pixel, the one nearest the ink. test11x [chrome] presses the one Filters
  button (`data-fdfilter`) and finds the chips ending in More filters; the console's `fs_explore` reaches the sheet through More filters.

- `test16a` (Node, 1 s, round V7c): the Glass style's tokens: [linalpha] the linear opacity's CSS alpha (0.86 -> 0.646), [glass] Glass's tint and opacity per mode, the one derived --ts-glass-over / --ts-glass-read, Balloons none, Bright light a floor; [cell] the opacity's design cell per Theme and Mode; [overlays] every light translucent ground under words keeps 4.5:1 composed linearly over the dark glass on a sunlit tile; [onedensity] no glass piece with a density of its own. `MUTATE=lin|overlay|density`.
- `test16b` (about 1 min, round V7c): [letter] the rule per letter (dsLetterPass); [measure] dsInkMeasure per letter on drawn grounds; [floor] the readability floor on specimen e (Premium dark) and the Glass opacity's warning under it by typing; [onetoken] one glass colour over the camera on e; [options] Volume, Cloud, Cloud drift (still under Reduce Motion) by real clicks, one Undo step; [newmat] + New material: Cancel, Create material, read only until worn, picked, Undo. `MUTATE=letter|floor|density`.
- `test16c` (Node, 1 s, round V7d): the Balloons style's tokens and frames: [balloontok] Balloons light solid and opaque, its 2.8 px line, Round 30 / 34, Marigold (#FFB14A, navy words; as text 4.5:1, as a ring 3:1), Glass's ring its accent; [frames] the generated sprites from the tokens (face, line, lip, shine), the bundles, Outline Hand-drawn W writes nothing. `MUTATE=opaque`, `MUTATE=frames`.
- `test16d` (about 1 min, round V7d): Balloons on every piece: [nomix] specimens a, b, e in Playful light, every piece solid, no blur, the generated frames; [touches] Materials › Balloon's Tape, Sign post and Outline by real clicks, one Undo step each, Undo back; [greyed] 1.2.1 Tokens › Balloon: Balloons' values, Glass greyed with the reason, each option's demo. `MUTATE=1`.
- `test16h` (about 2 min, round V7f1): the AR screen, part 1: [mini] one Mini, two states by real taps (minimised in the bar's place with the top row and no dock; on the wall with ⌄ and the panel; the capsule, -10 s and the caption while the guide talks; the name opens Half); [capsule] a tap pauses and resumes (the glyph), -10 s; [stop] the guide speaking, X: "Stop the visit?" with the Mini kept, Continue, then Stop ends the tour and the card; silent X closes at once; [popout] a step with a picture shows it above the Mini (a wall sheet), the next step hides it, its tap opens Half; [panel] the guide panel's same rect from the AI button and from Azu, a full-width sheet above the bar; [position] App › 1.3.4 › Composer › Mini position by real clicks moves the capsule (AI button / Mini), one Undo step. `MUTATE=1` turns each family red. Round V7h1: [onbar] On tap open: the bar stays with the AI button in its slot, the top row waits, Explore by a real tap, the drop halo over the bar's AI button; [toprow] the filters button in the field at rest, "Search or ask" whole, Settings a gear.
- `test16i` (about 1 min, round V7f2): the AR screen, part 2, the world's classes and the wall panel (`world/world.js`, `world/wall-panel.js`, `world/card-wall.js`, `card/mini-player.js`, `world/on-tap.js`): [band] one band (the old bands gone), the guide panel bounds it, no name meets it, markers under it hide; [solver] On tap and the tablet place through `wpSpotSolve`; [size] V9's table and the tablet at 2 m (scene `v7f2_dist2`); [turn] cap 30 on yaw 0/20/30/45/-60, the tablet and On tap at 45 deg; [ladder] the order, a marker under the tablet hides, its anchor never, no name meets it; [tablet] by the card's Wall toggle: the card itself, no header or buttons, the hero to the edge, the lit sentence with the guide; [moved] a real drag, Back to its place, a double tap; round V9L2 [clients]: Azu's own size typed in 7.1 makes him bigger and no other client moves, 2.5's default cap reaches the empty panels, On tap's own cap wins for On tap only, Own · Reset empties a field (one Undo step each). `MUTATE=1` turns each family red.
- `test16j` (about 2 min, round V7d3): the styles' cleanup: [nolocal] the theme ratchet's style selectors and style checks (10 and 4 left, none in the moved domains) and the style still deciding on the phone (the hills, the toggle's pick, the AR panel); [aurora] Glass's Aurora by a real click; [balloonpick] Balloon picked for the icon button by a real change; [azusolve] one solver with Azu's feet; [line] the tablet's line hides a chip. `MUTATE=1` turns each family red.
- `test16g` (about 2 min, round V7d2): the right styles: [onedensity] Premium light and dark, every glass piece over the camera on the one `--ts-glass-over`, the five glass tokens resolve to it, no blur, light 82 %; [balloonsdark] Playful dark opaque; [roles] the seven role colours at 4.5:1 with their inks, light and dark, and each role's button paints it; [tilt] only the loose pieces (pointers, Mini, a dialog's panel; its buttons straight), never the bar, the sheet or a row of buttons, nothing in Premium; [shine] the line, chip and panel sprites carry the shine oval, both modes; [catdot] Playful tags tinted by kind, each with its category's colour dot ringed in the tag's ink, the wall's names with room for theirs; Off: none; Premium keeps its dots (round V7h1); [essentials] 1.2.1 Style essentials writes Materials › Balloon's outline in one Undo step, the chip follows Light ‖ Dark, Glass shows its opacity. `MUTATE=1` (or a list) turns each family red.
- `test15z` (about 3.5 min, round V7b): the design system's variants and chain: [variants:<id>] each family's kinds x states x contexts on its specimen in Glass light, Balloons light and Glass dark (drawn, its state shown, disabled quieter, every word and icon at its contrast on what is drawn); [chain] 1.2.7 Dialog's Main button lists the configured buttons and + New…, + New… copies, picks and opens, one Undo; [newstyle] + New style, read only until picked, its class and its base's, Undo; [specimen] every component row's demo opens its specimen. MUTATE=variants|chain|newstyle|specimen.
- `test17a` (about 2 min, round L-DC3): the card's flow and the guide's panel in the card: [header] ✕ · Screen | Wall (none picked at Half) · chevron, no grabber, the section bar at Full only once scrolled; [flow] Screen → Full, ↓ → Half → Mini, Mini ↑ → Half, Wall → tablet + Mini, Mini ↑ back; [strip] the panel at Half and Full (caption, ↺, Azu ring, bars, ⏸, ↑; one Azu; Azu's tap pauses), ↑ opens the options trimmed (WP-125), the chevron returns. MUTATE=1 breaks one thing per family.
