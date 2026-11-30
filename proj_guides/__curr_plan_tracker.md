# Plan tracker: Lab round · The developer's notes: Feedback, session roles and the small adds, to "decided" (calls 225, 226)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- The developer's notes". Scratch: `...scratchpad\fb\` (print `fb\cap\notes.png`;
outputs `fb\out\`). One heavy run at a time (the `HEAVY_RUNNING` lock, holder `fb-builder`; stop a batch by killing its process tree).
No git writes. 8642 stays up. Do not touch `__cond.md`, `IPCE/`, `___todo.md`, `__night_diary.md` (read only), `.secrets`,
`keys.local.js`, `voicebench/.env`, `out-private`, `hero/scripts/__pycache__`. $0: no paid or network calls (Web3Forms, Unity Analytics,
Apps Script named as the Unity path only; the Lab sends to a local outbox). Stickers and brushes drawn in code / SVG. No Unity code,
no size work. Every item to "decided" only (data shape, Editor rows, main flow through the real controls, one print per look, Unity
path); polish and rare cases to the Unity backlog. Order: 1, 2, 3, 4, 5, then the reruns. If long: finish 1 and 2, hand off 3 and 4 here.
Core tier not due.

## Plan (short)
- **1 Feedback** (new folder `src/feedback/`; App › 1.7 Feedback, a new index node; `_4.11` §1, §2, §3, §8):
  - `feedback-plan.js` (pure, Node-testable): the readable message (`fbMessageText`), the one event schema (`fbEvent`, `FB_EVENT_FIELDS`),
    the anonymous id, the variant pick (`fbPick`: a hash of the id and the experiment, kept for the visit), SUS and UEQ-S scores,
    the visitor's sheet row (`fbSheetRow`, the Apps Script's one row a visitor).
  - `feedback.js`: `D.app.feedback` (the form's endpoint name, content form on, when to ask, study mode, SUS, UEQ-S, experiments,
    metrics, consent words), `P.fb` (consent, anonymous id, variants, asked), the Lab outbox (`LAB.outbox`: a list shown in the
    Editor, Export JSON), consent sheet (on start.done, non-modal, nothing sent before Yes), metrics from existing events, experiments
    applied (style, visit length through the profile; Markers vs Outlines through `world.presence`), the Editor part `ap:feedback`.
  - `feedback-content.js`: the card's foot (Suggest a correction · Add something; Learn more links), the pick-a-block mode, the short
    form (where: place › block › field, current, proposed, language, version), Learn more as one row family `place.learnMore`
    (3.3.7's part `pl:learnmore`).
  - `feedback-opinion.js`: stars + comment once a visit at the author's moment; study mode's SUS then UEQ-S after it.
  - `feedback-scenes.js` (Lab only): the console's scenes.
- **2 Roles** (`phone/session-plan.js` pure: role and mode fields, `sessionApplies`; `phone/shared-play.js`: the Guide chip, the
  follower's Follow · Explore and Back to the guide, the big screen frame `#display`; 6.0 › Shared play › Roles).
- **3 Small adds**: `world/place-numbers.js` (2.3 Numbers; the same numbers as Today's city), `world/topic-rank.js` (a topic route or a
  filter raises its places a size; `world.placeRank`), fate colours (city-screen pins + legend; 2.6's row), Street View (Go see it),
  `world/under-river.js` (Fun; Calm and Reduce Motion still), `world/caption-anchors.js` (3.1 › On the wall › Caption anchors; two
  stand-ins; tap lights the place with a line).
- **4 The end**: `screen/postcard-story.js` (stickers, text, finger brush: 3 brushes, 6 theme colours, Undo; Share), `screen/clip.js`
  (Record 10 s mock, preview, Share), `screen/challenge.js` (6.2 › The month's challenge; welcome + album; the desk screen with its code).
- **5** reds 1-4 touch, each with the call that changed it.
- **Tests**: new test15f (feedback + roles), test15g (the adds + the end); reruns alone: 15e, 15d, 14v-y, 10x, 10y, 9x.

## Steps
- [x] plan: rules, maps (by grep: EDITOR_INDEX §0, §4.1; PROTOTYPE_STRUCTURE rules and rows), code read; build at 0 (fb/build0.txt)
- [x] 1a feedback-plan.js (pure) + 35 words (LABSTR, owner ap:feedback)
- [x] 1b feedback.js: outbox (LAB.outbox), consent (start.done, non-modal), metrics (card, route, scene, keepsake, error), experiments (presence via `world.presence` in world.js; style, length via the profile), App › 1.7 (tree node + index row); look l1 ok (fb/cap/l1_*)
- [x] 1c feedback-content.js: the card's foot (Learn more: `place.learnMore` on the Ribeira Palace, 3 drafts; Suggest a correction · Add something), pick-a-block, the form (contenteditable: the structure check counts a textarea as an Editor widget), 3.3.7's `pl:learnmore`
- [x] 1d feedback-opinion.js: What next?'s stars row (te.top, under the keepsakes), the sheet, SUS, UEQ-S (scores: sus 75 for 4/2 alternating, ueq 2/2 for all 6)
- [x] 2 roles: session-plan `sessionApplies`, `sessionRoster`, role/mode fields; shared-play: spRole, Follow · Explore, Back to the guide, the big screen #display (tablet_l, band), 6.0 › Roles, Add the big screen; look l2: led (years, scene), explore kept its own, back re-joined
- [x] 3 small adds: `world/place-numbers.js` (2.3 Numbers via `world.labelName`; `placeNumber` the one home, city-screen reads it; 2.6 Markers by the visit's topic via `world.placeRank`: 1.3x / 0.8x), fate pins (`placeFateKey` in places.js: same · changed · gone, the condition scale's colours; 2.6 Today's city · Pins; legend), Street View (`GEO_WAY_RULES.url.streetview`, Go see it's button), `world/under-river.js` (Fun, the gaze point 3/4 down past the river line, Calm/RM still via "ambient loop"; 3.1 row), `world/caption-anchors.js` (`D.wall.captions` two stand-ins, tap lights the place with a line; 3.1 accordion)
- [x] 4 the end: `screen/postcard-story.js` (+css: stickers ship/ravens/tile/star/heart as paths, 3 brushes, 6 theme colours, words, Undo, Done; `cap.acts` pipe in capture.js; 1.3 part `ap:capstory`), `screen/clip.js` (`cap.chips` pipe; Record 10 s mock, preview frame, Share; 1.3 `ap:clip`), `screen/challenge.js` (+css: `D.wall.challenge`, welcome + `album.top` pipe in album.js, the desk screen, `challengeCode`; 6.2 `exp:challenge`); look l3 ok
- [x] scenes (feedback/feedback-scenes.js: fb_correct, fb_study, adds_river, end_story, end_challenge); test15f 20/20 (about 3 min)
- [x] test15g 13/13 (about 70 s); MUTATE=1: test15g 9 red (fate's mutation then csFate off: red), test15f 7 red + roles (spRole "": red)
- [x] print fb/cap/notes.png (fb/compose.py; roles from fb/look2b.js, three pages of one browser)
- [x] docs: PROTOTYPE_STRUCTURE (10 rows), tests/README (15f, 15g), EDITOR_INDEX 2.37.0 (1.7 node + rows), `_4.11` §1, §2 (+2.8), §3, §8.13, merge plan 227
- [x] reruns alone (fb/rr/summary.txt, 12:08-12:32): 15e 12/12, 15d 12/12, 14v 5/5, 14w 5/5, 14x 5/5, 14y 5/5, 10x 40/40, 10y 37/37, 9x 28 + 0 fails
- [x] final build at 0 (12:32), no strays, report

## Notes
- The structure check counts a `<textarea` anywhere as an Editor widget: the visitor's multi-line fields are contenteditable with role textbox.
- The Lab's frames (Add a phone) sized only when the iframe carries the theme classes; the print's role frames come from three pages of one browser.

## To the Unity backlog
- The validated Portuguese SUS (Martins et al. 2015) and the UEQ's official Portuguese; the real Web3Forms key in the build settings; offline queueing of the outbox.
- Under the river's art (sprites, an Animator), its gaze from the tracked pitch; caption anchors' real spots on the 22 m panel; Street View's coverage check.
- The clip's real recorder; stickers as a designed set; the challenge's printed monthly code list.
- Roles over real networking (QR join, the kiosk build of the big screen); the Lab's frame sizing.
