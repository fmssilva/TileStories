# U-ST6 · CC and 1× saved for every item (Média as client of the choices) · S · cross-domain (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Settings lead; **the Média lead co-signs at the go** (Média files are touched).

What it does:
- The item page's CC and 1× become the visitor's remembered choices (MD-651/652/654, SE-26).
- Their first global save says the one-time line (U-ST3's host).
- Both stay visible in every item mode that has them (SE-38).
- The **wall half** (1× on the world row, CC as a word) is **pending dev (a)**. Its code is the world row's, which is U-MD10's (not in `Media/Runtime/Page` today), so here it is only the rule's list.

Read it whole first. Then read:
- `_ledger.md`, `U-ST1_go.md`, `U-ST3_go.md` (as built);
- `plans/U-MD/U-MD6b_go.md` and `U-MD7b_go.md` (the item page and its time rows as built);
- `decisions/media.md`: MD-73, MD-230, MD-591, MD-651..654;
- `decisions/settings-explore-you.md`: SE-19, SE-26, SE-38.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Media --focus Runtime/Rules Runtime/Page Runtime/Data` · `python tools/ctx.py Services --focus Runtime/Choices Runtime/Settings`.

**Order and gates:** after U-ST1 (the registry) and U-ST3 (the line host), and **after U-MD6c**: both touch the item page's buttons; one Unity owner. It may run before U-ST4/5.

## Look reference
- `screens.json` **st-13** (the one-time line) and **st-14** (left half: the screen row as built, unchanged; right half: the wall row, pending dev (a)).
- Video: `1× · −10 · ❚❚ · +10 · ✓ CC`. Audio: `1× · −10 · ❚❚ · +10 · ✓ Words`.
- Canonical prints: `proj_guides/domains/media/screens/md-03-item-video.jpg`, `md-04-item-audio.jpg` must stay identical on screen.

## Goal
1. **Declare** in Media's registrations: `visitor.view.captions` (on · off; default = the kit's `item.captions`, MD-591) and `visitor.view.speed` (the kit's speeds list; default 1×). The owner is Media; the words come from the existing `md_cc` / speed keys.
2. **Read:**
   - at item start, captions = `VisitorChoices.Value("visitor.view.captions")` (the visitor's ?? the kit's), replacing the kit-only read at `MediaItemPage.cs:280`;
   - speed likewise at `:329`.
   - The card's own players (`CardVideoService`, `CardAudioService`) read the same keys. Card is a client, read only: one line each, named.
3. **Write:** the CC tap (`:320`) and the 1× tap (`:313`) call `VisitorChoices.Set(...)`, then `SavedForEveryHost.Say(key, words)`:
   - «Captions on for every video» / «… off …»;
   - «1.5× for every video and audio»;
   - the second line «Change it any time in Settings › Sound and motion».
4. **Always visible:**
   - `KindCommandsRule` keeps speed and captions for every video/audio item on screen (as today).
   - **Pending dev (a):** remove the «world leaves 1× out» rule (MD-230), so the world row lists `speed` and `captions` as a word. The world row's view is U-MD10's: if it does not exist yet, this is only the rule's output + its test, named «view → U-MD10».
   - When the kit's `speeds` is off, the 1× pill hides (the author's choice): keep it, named.
5. Words for the line: the new keys in `Media.words.json` (EN + PT).

## What exists
| Piece | State |
|---|---|
| `KindCommandsRule` (speed, ±10, play, captions/words; world leaves 1× out) | existe: Media/Runtime/Rules/KindCommandsRule.cs:14 |
| `MediaItemPage` taps (`:313` speed, `:320` captions), kit reads (`:280`, `:329`) | existe: Media/Runtime/Page/MediaItemPage.cs |
| `TimeRows` (1× pill, CC check pill `md_cc`) | existe: Media/Runtime/Page/TimeRows.cs:35 |
| Kit `item.captions` On, `item.speeds` narration | existe: Media/Runtime/Data/MediaKitData.cs:67-69,131-132; MediaKitRule.cs:46-47 |
| visitor save of captions/speed | nada encontrado |
| world row view | nada encontrado in Media/Runtime/Page (U-MD10) |

## Index change (the Architect applies at the go)
- 1.2.12 › Item page › «Captions at start» help: «the visitor's own choice wins once they tap CC».
- 1.3.3 «How visitors like to view» lists Captions and Speed (MD-653).
- (a) 1.2.12 world row: 1× stays.

## Steps
1. Declarations + reads (prints md-03/md-04 identical).
2. Writes + the one-time line (st-13).
3. (a) Rule change + test, if accepted.
4. Walk: CC off on one video → the next video starts without captions; relaunch keeps it; New visitor → the kit's default again.

## Tests
- PlayMode, changed: `MediaItemTimeSceneTests` (CC off persists across items and a relaunch; 1.5× likewise; the line shows once).
- EditMode, changed: `KindCommandsRuleTests` ((a): world lists speed).
- Kept: `MediaItemPageSceneTests`, `RulePurityTests`.
- **Planted break, seen red once:** the item reads the kit only (the visitor's choice ignored) → `MediaItemTimeSceneTests` red; revert.

## Stop condition
Stop when the md-03/md-04 sheets are identical on screen, the st-13 sheet's diff list is filled, the walk holds across a relaunch, and the filters are green.

## Report
`round-close` + sheets + the walk's four steps.

## Open questions (recommendation taken; go on)
1. Speed: one key for video and audio (rec.: yes, «for every video and audio») vs one each.
2. The card's own video/audio (not the item page) should read the same keys. Rec.: yes (one preference, SE-19), one read line each in Card, named in the report.
