# E · Config and design system, bottom-up (2026-12-01, read-only)

Sources: the brief's list + `structure_B.md`. Paths are under `lab_src/src/`. Line numbers are as of today; the builder was editing On tap during the audit, so its lines may move.

## 0. Verdict
- **L0 tokens and L1 looks are sound as data:** 290 tokens, 10 knobs / 26 options, a cell per style × mode. **Only 17 tokens have an Editor row** (2 parts) + 5 free colours (LAB); "The theme's tokens (DEV)" is not drawn in the Lab.
- **L3 components are clean:** 30 in the registry, 0 literal colours, and the only px in their CSS are `× 1px` unit casts. Each has a sub-foldout in 1.2, with no States, Parts or Enter/exit row. 10 have no entrance or exit.
- **L4 composites are mostly code.** Only On tap has the target pattern (finished during this audit).
- **The action registry exists** (`actionDef`, 11 actions), but **4 parallel catalogues** bypass it: the action bar, the ✦ menu, the guidance buttons, and the keepsakes' acts.
- **No generic item-list row.** About 24 files hand-roll their own move, remove and add.
- **Off-kit leaks** are mostly in the guide UI: `guidance/present.css` (16 hex, 378 px), `guide/dock.css` (98 px). Also 45 inline `<svg>` outside the icon set and about 31 local enter/exit keyframes.
- **Unity:** generator and ThemeController exist; Playful ✗, 0 knob classes, 0 shared components, no ActionRegistry. M2 step 0 lacks **the registry and the item list**.

## 1. Layers

### L0 tokens (`core/theme.js` `D.theme`)
| Family | Lab | Editor row today | Missing |
|---|---|---|---|
| Colour roles | 149 | 5 Free colours (LAB, `editor/app-tab.js:45`); `--ts-on-scrim-3` | a role × cell table (DEV); literals in guidance 16, card 21, guide 16 hex |
| Tints · Gradient | 6 · 1 | 4 tint rows in `ap:depth` | gradient row; Unity kinds |
| Type sizes | 20 | none | table |
| Space | 10 | Card gutter (read only) | table; 566 px literals in guidance, 334 in guide |
| Radius | 8 | through Roundness | read-only table |
| Line / outline | 4 | none | "Lines and outlines" row |
| Shadow / elevation | 11 | `--ts-shadow-ring`, `-text` | table per Shadows option |
| Glass | 23 | through the Glass knob | table |
| Motion | 12 | 4 durations + 1 easing | family row; ~31 local keyframes |
| Effects (alphas) | 3 | none | row |
| Layers | 5 (LAB) | none | read-only row |
| Sizes | 38 | 4 balloon rows (Guide-owned) | table; balloon rows → 7.2 |
- **Not findable:** tokens sit among knobs in "Depth and motion" (`editor/app-tab.js:153`); "Additions" is a summary list, not a mark per token.

### L1 looks: knobs × style × mode
| Knob | Options | Changes |
|---|---|---|
| style | premium · playful | its own option of every knob; Fredoka; text ×1.0625; outline 2; hard shadow; frames |
| accent | heritage · azulejo · terracotta · garden · cobalt | `--ts-accent*`, measured 7:1 |
| roundness · cards | sharp/soft/round · medium/large | radius s-xl · `--ts-radius-card` |
| density · edges | comfortable/compact · clear/quiet | spaces one step down, gutter 16 · `--ts-control-edge` |
| shadows · focus | off/standard/strong · accent/halo | shadow recipes · focus ring |
| glass · motion | blur/solid · follow/calm/reduced | app glass · `MOTION_KINDS` forms, duration sets |
- Every knob is a design cell (`core/theme.js:476`), and a wall overrides it per cell (3.1.1). ✓ One owner. 5 component options also vary by style. ✓
- **Gap:** style and accent sit in `ap:look`, the other 8 in `ap:depth` among tokens. Styles are not a list (a style's own options show only as help text).

### L2 primitives
| Primitive | Exists | Editor | Missing |
|---|---|---|---|
| Fonts | 5 keys `THEME_FONTS` | `ap:fonts` | — |
| Type roles | 11 roles (`components/type.js`) | as a component in `ap:comp` | belongs with the primitives |
| Text steps | S/M/L/XL, 13 pt floor | none (passive) | read-only row |
| UI icons | 85 (`components/registry.js:59-108`) | `ap:icons` | 45 inline `<svg>` in 15 files (`card/effects.js` 9, `world/guide-button.js:6`, `card/controls.js:8-9`…) |
| Playful frames | 9 × flat/raised × light/dark (`components/frames.css`) | none | read-only row + slices (DEV) |
| Surfaces | glass/solid/photo/ink, aurora, elevation 1-3 | inside Panel | own row |

### L3 components (`components/registry.js`, 30)
| Component | Variants (per-use props) | Sub-parts | States | Author options | Enter / exit |
|---|---|---|---|---|---|
| Button | main/tonal/glass/outline/text/soft; S/M/L; fit/full; over-media | icon, label, ✓ mark, after | pressed, disabled, focus, done | Shape | press only |
| Icon button | S36/M44/L52; glass/plain/outline/main | glyph, label, +N | pressed, selected, disabled, more | Shape; Surface (cell) | press only |
| Chip / chip row | filter/suggestion; scroll/wrap | dot, icon, value | on, off | Selected (cell), ✓; Edge fade | colour |
| Panel | glass/solid/photo/ink; anchor; nested | aurora light | — | Dark panels' light (pick), Inside a card | **none** |
| "Card" | none generic: Tile + On-tap tag cards in `world/on-tap.css` | — | — | Tile Surface | none |
| Sheet | peek/half/full | grabber, head, body, foot band | stops | Grabber, Opens at | slide 0.36 s |
| Toast / banner | toast/banner/system; tone | icon, actions, sub | — | Cue surface, Place | **none** |
| System notice | `message` form system, compact | status edge/tile | info/warn/ok | App-state notices | **none** |
| Dialog | — | title, words, actions | — | Actions | **none** |
| List row | lead icon/dot/picture; role menu | tile, title, line | button | Dividers | none |
| Nav bar | card part, `home 4.6`; raised/pill/underline/bold; floating/dock/full | items, disc | current | **none in 1.2** (card 4.6 + action bar 1.3 each hold options) | icon |
| Tabs | = Segmented thumb/fill, 2-5 | thumb | chosen, disabled | Selected (cell) | colour |
| Slider | value marks | thumb, track, end words | — | Its value | none |
| Toggle | Switch | knob | on, disabled | ✓ on the knob | colour |
| Progress | bar/dots/segments/ring/countdown/count | — | value | Count in words | eases |
| Bubble | speech/floating; tail ×5; chat speakers; secret | ✦ sign, actions, typing dots | typing | Signed, Form (pick) | **none** (dots only) |
| Tag / badge | badge/count/tag; accent/soft/correct | — | — | Tags on a picture | **none** |
| Pointer | **not a component**: `world/pointing.js` has 0 `compHtml` | chip/dot/arrow | — | 1.3 Pointing | — |
- Card parts stay at 4.6, except **Nav bar: 2 users** (card, action bar) → lowest owner 1.2.
- Sub-foldouts (`editor/app-tab.js:220`): Options, Used by, Each use sets, Unity; **no States, Parts, Enter/exit.**

### L4 composites (file:line in §3)
| Composite | Items as data `{action, icon, word}`? | One registry? | Add/remove/reorder in the Editor? |
|---|---|---|---|
| On tap | ✓ `D.app.onTap.buttons/media/found` | ✓ `ACTION` + `offers(p)` | ✓ `wrTapList` (`editor/world-rows.js:247`) |
| Action bar | keys only (`D.app.main.buttons.items`) | ✗ `MAIN_BAR`, 7 own `go()` | 5 fixed selects |
| ✦ menu | ✗ order and conditions in code; `pipe("gb.items")` | ✗ `GBICO`, `gbGo` if-chain | ✗ |
| Guidance item's button | closed list | ✗ `GD_BUTTONS` (5) | a pick |
| What next? sections | ✓ on/off + order | n/a | own ▲▼ code |
| What next? Small actions | ✗ | ✗ | ✗ |
| Keepsakes / share / clip | ✗; `pipe("cap.acts")` | ✗ `CAP_MAKE` | ✗ |
| Card top bar, sticky | ✗ close/settings, locate | ✗ `CARD_TOP_ACT` | switches only |
| Search bar | tools via `pipe("main.searchTools")` | ✗ | switches |
| Onboarding | first pages ✓; questions, quick icons ✗ | — | flags only |
| Settings | areas ✗; named slots | slots | switches at owners |
| Explore | booleans; order in code | `pipe("explore.secs")` | ✗ |
| Guide bubble | Bubble + local CSS (`guidance/present.css`) | — | 7.x rows |
| Card header (hero) | Listen shown/hidden (`card/blocks.js:76`) | — | 4.x |
- **Registered actions (11):** card, tour, guide, ask (`screen/router.js:67-76`), save (`screen/you.js:16`), media (`world/on-tap.js:56`), then_now, gallery, model_screen, pano (`media/*.js`), take (`world/route-mine.js:132`).
- **Not yet actions (22):** the bar's 6, the ✦ menu's 6, guidance's 2 (show, hunt), the keepsakes' and What next?'s 8.

### L5 screens
- `screenDef` / `overlayDef` (`screen/router.js:18-25`): each `draw()` is code; parts join by named `pipe()` points.
- **Layout as data:** card sections ✓, What next? ✓, first pages ✓, On tap ✓. Explore order, Settings areas, the Main chrome, Start ✗.

## 2. Proposal 1: the config architecture
- **Tab 1 App.** 1.2 splits into 6 sub-nodes (3.1.x style; 1.2.6 is LAB), 1.3 into 8 (this also answers C's "1.3 has 78 rows").
- **Lowest owner:**
  - tokens, looks, primitives, components and motion presets → 1.2;
  - a composite's items and its per-use props → its screen's node in 1.3 (or 7.2 for the ✦ menu, 4.6 for the card's bar);
  - the actions → one view, 1.3.1.
- **Modes:** every design row is a cell row; the scope bar picks style × mode. **Edit in place:** tokens are one accordion per family; "Additions" becomes a mark on each token row.

```json
{"number":"1.2","name":"Design system","owner":"services","block":"M2","nodes":[
 {"number":"1.2.1","name":"Looks","parts":["ap:look"],"rows":[
  {"name":"Styles (list)","data":"D.theme.knobs[knob=style]","mark":"new","help":"Premium · Playful: each its own option of every knob (read only), fonts, frames"},
  {"name":"Style a visitor starts on","data":"D.app.theme.style","mark":"moved: split from 'The style and the mode…'"},
  {"name":"Mode a visitor starts on","data":"D.app.theme.mode","mark":"moved"},
  /* one row per knob, data D.app.theme.<knob>, a design cell; moved: split from 'The app's closed choices' and ap:depth */
  {"name":"Accent"},{"name":"Roundness"},{"name":"Block cards"},{"name":"Density","help":"+ Card gutter (read only)"},
  {"name":"Control edges"},{"name":"Focus ring"},{"name":"Shadows"},{"name":"Glass"},{"name":"Motion level"}]},
 {"number":"1.2.2","name":"Tokens","flag":"DEV","parts":["ap:tok"],"rows":[
  /* one (list) row per family, data D.theme…<family>, each token × cell, an Addition mark on its row; all new */
  {"name":"Colour roles","mark":"absorbs 'The theme's tokens', Free colours (LAB edit mode), --ts-on-scrim-3; contrast badge"},
  {"name":"Tints · Gradient","mark":"absorbs 4 tint rows"},{"name":"Type sizes"},{"name":"Space","mark":"absorbs Card gutter"},
  {"name":"Radius","mark":"read only per Roundness option"},{"name":"Lines and outlines"},
  {"name":"Shadows and elevation","mark":"absorbs --ts-shadow-ring, -text"},{"name":"Glass"},
  {"name":"Motion","mark":"absorbs 4 durations + ease-in-out"},{"name":"Effects alphas"},{"name":"Sizes"},{"name":"Layers","flag":"LAB"},
  {"name":"Additions for the ThemeAsset","mark":"moved → the mark + a family 'only additions' filter; ap:adds retired"}]},
 {"number":"1.2.3","name":"Primitives","parts":["ap:fonts","ap:type","ap:icons","ap:frames","ap:surf"],"rows":[
  {"name":"Fonts","mark":"moved (ap:fonts)"},
  {"name":"Text steps (read only)","mark":"new"},
  {"name":"Type roles","mark":"moved from Components (type)"},
  {"name":"UI icons","mark":"moved (ap:icons)"},
  {"name":"Playful's doodles in UI icons","status":"later · M2","mark":"moved"},
  {"name":"Playful frames (read only)","mark":"new","help":"9 × flat/raised × light/dark; slices DEV"},
  {"name":"Surfaces","mark":"new","help":"glass · solid · photo · ink grounds, elevation 1-3, aurora"}]},
 {"number":"1.2.4","name":"Components","parts":["ap:comp","ap:c:<id>"],"rows":[
  {"name":"Components (list)","mark":"moved; each gains › Variants › Parts › States (read only, demos) › Enter and exit (a 1.2.5 pick)"},
  {"name":"Components › Navigation bar","mark":"moved up from 4.6 (2 users)"},
  {"name":"Components › Pointer","mark":"new (from world/pointing.js)"},
  {"name":"Components › Card","mark":"new? (Q4)"},
  {"name":"The card-only parts → 4.6","mark":"kept (6 parts)"},
  {"name":"Components › Map","status":"later · M4-M7","mark":"kept"}]},
 {"number":"1.2.5","name":"Motion","parts":["ap:motion"],"rows":[
  {"name":"Enter and exit presets (list)","mark":"new","help":"Rise · Pop · Fade · Exit fade: from, distance, duration, easing tokens; Calm and Reduced forms"},
  {"name":"Under Reduce Motion","data":"D.app.motion.reduced","mark":"moved from ap:depth"},
  {"name":"The tour balloon's sizes","mark":"moved → 7.2 gt:world (Guide owns it)"}]},
 {"number":"1.2.6","name":"Lab tools","flag":"LAB","parts":["ap:free"],"rows":[{"name":"The kit page","mark":"new link"}]}]}
```
```json
{"number":"1.3","name":"Screens","nodes":[
 {"number":"1.3.1","name":"Actions [V]","parts":["ap:acts"],"rows":[{"name":"The app's actions (list, read only)","mark":"new","help":"name, owner, icon, words, offered when, Used in (links)"}]},
 {"number":"1.3.2","name":"Start and first run","parts":["ap:start","ap:onb","s8onb","gd:g:pages"],"rows":[{"name":"Onboarding › Questions (item list)","mark":"new"},{"name":"Onboarding › Quick icons (item list)","mark":"new"}]},
 {"number":"1.3.3","name":"Settings and You","parts":["ap:set","s8set","s5settings","set:help","ap:you"],"rows":[{"name":"Settings › Areas (item list)","mark":"new; slots kept"}]},
 {"number":"1.3.4","name":"Main AR screen","parts":["ap:main","ap:bar","ap:point"],"rows":[{"name":"Action bar › Buttons (item list)","data":"D.app.main.bar.items","mark":"moved: replaces the 5 'Button n' selects"},{"name":"Action bar › Fill · Labels · Shape","mark":"kept (per-use props of Navigation bar)"}]},
 {"number":"1.3.5","name":"On tap","parts":["tap:looks"],"rows":[{"name":"Buttons · Media · From the search (item lists)","mark":"in the Lab; replaces 'The base button order'"}]},
 {"number":"1.3.6","name":"Explore and Today's city","parts":["ap:explore","ap:city"],"rows":[{"name":"Explore › Sections (item list)","mark":"new; replaces 'Where it sits'"}]},
 {"number":"1.3.7","name":"What next? and keepsakes","parts":["ap:whatnext","ap:capture","ap:capstory","ap:clip"],"rows":[{"name":"Sections (item list)","mark":"moved to the shared row type"},{"name":"Small actions (item list)","mark":"new"},{"name":"The keepsake's buttons (item list)","mark":"new"}]},
 {"number":"1.3.8","name":"Album","parts":["ap:album"]}]}
```
- **Elsewhere (new):** 7.2 `gt:ways` › The ✦ menu (item list); 4.6 › Top bar buttons (item list), Sticky action (a pick); a guidance item's Button becomes a registry pick (moved from `GD_BUTTONS`).
- **Row kind:** `"kind":"itemList"` in `EditorIndex.json`. `render_index.py` renders it as "(item list)". Rule 7: the developer's decision.

## 3. Proposal 2: the action registry and the item list
**Records**
```
ActionDef { key, name, owner, icon, word, scopes:[place|app|guide|keepsake|card],
            offers(ctx)?, label(ctx)?, stays?, pin?:"first", run(ctx) }
ItemRef   { action, icon?, word?, on? }   // icon/word fall back to the action's
ItemList  { items: ItemRef[], max?, scope } // the max is declared in code; over it = an Editor warning, never a lock
ctx       { place?, card?, why, from, host }
```
- **Registration.** Lab: a domain calls `actionDef` at load. Unity: its Host calls `ActionRegistry.Register(def)` at boot; Services.Ui owns it (plan §2: upward needs go through a lower registry).
- **No code change to bind:** the author picks any action whose `scopes` include the list's; a new domain action shows in every matching dropdown.
- **Dynamic entries** (Continue step 5 of 13, the owed quiz, What next? first): `label(ctx)`, `offers(ctx)`, `pin`; never the menu's code.
- **The Editor row "item list"** (one helper, `itemList(path, scope, max)` in `editor/kit.js`):
  - each item is a foldout: Action (dropdown from the registry) · Icon (the line set) · Words (Aa) · On/Off · Move earlier/later · Remove;
  - "+ Add" takes the first unused action;
  - ⚠ an unknown action or one over the max;
  - one Undo step per edit; demo: the composite opens with the item ringed;
  - the model: `wrTapList` (`editor/world-rows.js:247-266`).
- **Should use it** (hard-coded today):

| Place | Today | file:line |
|---|---|---|
| Action bar | `MAIN_BAR` catalogue, 5 slots | `screen/main.js:24-30`; `editor/app-main.js:7,17` |
| ✦ menu | `GBICO`, `gbItems` conditions, `gbGo` if-chain, label if-chain | `world/guide-button.js:8,68-77,80-82,84-93` |
| Guidance button | `GD_BUTTONS`, `GD_BTN_WORD` | `guidance/catalog.js:379-380`; `guidance/present.js:76` |
| What next? Small actions | again/quiz/done/cont | `guide/tour-end.js:149-154` |
| Keepsake sheet | share/selfie/postcard/card | `screen/capture.js:175-181` |
| Clip | share/again | `screen/clip.js:29` |
| Card top bar, sticky | close/settings; locate | `card/chrome.js:5,11-12`; `card/chrome-pinned.js:5`; `card/controls.js:153` |
| Onboarding | questions, quick icons | `screen/choose.js:20-28` |
| Settings | areas | `phone/settings.js:53+`; `editor/app-tab.js:259-273` |
| Explore | section order | `screen/explore.js:53` |
| Search tools | `pipe("main.searchTools")`, zoom | `screen/main.js:41-55` |
| On tap | ✓ done (reference) | `world/on-tap.js:41-62` |
- The other ~24 bespoke list editors move to `itemList` when touched.

## 4. Unity path
| Layer | Unity | Milestone · step |
|---|---|---|
| L0 | `ThemeAsset`: +98 proposed, +13 approved, kinds tints/shadows/gradients; `CardTokens.uss` reads roles only | M2 step 0 #1 |
| L1 | one generated `Theme.default.uss`: `.ts-mode-<m>`, `.ts-style-<s>.ts-mode-<m>`, `.ts-<knob>-<opt>`, `.ts-text-<step>`, `.ts-motion-reduced`; `ThemeController` sets classes from `ProfileRule` | M2 step 0 #2 |
| L2 | `FontKeyLibrary` + Fredoka; `SpriteKeyLibrary` icons (85 + the 45 inline); 34 Playful PNG 9-slice; shadow sprites; aurora | M2 step 0 #3 |
| L3 | `Services/Runtime/Ui/Components/<Family>/XxxView` (`[UxmlElement]`), one USS per family; option → `ts-<cls>--<key>-<val>`; author options in `AppComponents` JSON (scope cells); `UiMotion.Enter/Exit(el, preset)` | M2 step 0 #4, #5; gallery #6; `UiKitGuardTests` #8 |
| Registry | `Services.Ui/Router/ActionRegistry` + `ItemRef`/`ItemList` records (Data, inert) + `ActionRegistryTests` (every item's action registered, icon + word) | **new: M2 step 0 #4b**, before #7 |
| Editor | PoiEditor `ItemListField` (ReorderableList) for `kind:itemList`; the Tokens family table; States/Parts read-only rows | **new: M2 step 0 #6b** |
| L4 | one JSON record per composite, views from kit views only: `ActionBarConfig`, `SettingsConfig`, `OnboardingConfig` | M2 #7 |
| | `OnTapConfig {buttons, media, found}` · `StarMenuConfig` · `WhatNextConfig`, `KeepsakeConfig` | M3 · M4-M7 · M9+ (the pilot's postcard earlier) |
| L5 | UXML per screen from kit views; `ScreenRegistry`/`OverlayRegistry` | M2 #7 (Start, Choose, consent, Settings); Main AR M2/M3 |

## 5. Gaps
| # | Gap | Size | Lands |
|---|---|---|---|
| 1 | The Tokens node: family accordions × cell (DEV), contrast, Addition mark; absorbs the 17 rows and Free colours | M | Lab round before M2 |
| 2 | 1.2 split into 1.2.1-1.2.6, 1.3 into 1.3.1-1.3.8 in `EditorIndex.json` (rule 7) | S | index, before M2 |
| 3 | One `itemList()` Editor helper; On tap moved onto it | M | Lab round |
| 4 | Action bar: `MAIN_BAR` → 7 `actionDef` + an item list | S | Lab round |
| 5 | ✦ menu as data: 10 actions with `offers`, `label`, `pin`; `gbGo` removed | M | Lab round |
| 6 | `GD_BUTTONS` → registry picks (show, hunt become actions) | S | Lab round |
| 7 | Small actions, keepsake, clip and card top bar → item lists | S | Lab round |
| 8 | Onboarding questions, Settings areas, Explore sections → item lists | M | Lab round |
| 9 | Shared enter/exit presets (decision 4) in the Lab, replacing ~31 local keyframes; toast, dialog, panel, bubble, notice gain them | M | Lab round; Unity M2 #5 |
| 10 | Component sub-foldouts: Variants, Parts, States, Enter/exit rows | S | Lab round |
| 11 | Nav bar → a shared component (2 users); Pointer → a kit component | S | Lab round |
| 12 | 45 inline SVGs → the icon set | S | Lab round |
| 13 | Guide UI off-kit (`guidance/present.css`, `guide/dock.css`) | L | Lab round before the Guide block (M4-M7) |
| 14 | Balloon sizes 1.2 → 7.2 | S | index |
| 15 | Unity ActionRegistry + ItemList records + `ItemListField` | M | M2 step 0 (new #4b, #6b) |
| 16 | Already planned: theme data, generator classes, Playful (#1-#3, M); 23 component views + card-part rules (#4, L); literal ratchet: 16 colours, ~166 px, ~148 `Color()` (#8, S) | — | M2 step 0 |

## 6. Questions
1. **One registry or two?** structure_B plans `ActionRegistry` plus `OfferRegistry` (the ✦ menu and Explore rows). **Rec:** one `ActionRegistry`. An "offer" is an item in a list plus `offers(ctx)`, so there is one place where a feature becomes a button.
2. **What happens when a list exceeds its cap?** On tap warns and shows the first 5. **Rec:** every list gets the same treatment: a declared `max` in code, a warning in the Editor, never a lock.
3. **Can the author add a Style?** Today Premium and Playful are declared in code and the Editor shows them as help text. **Rec:** keep styles declared in the ThemeAsset, because a style needs fonts, frames and contrast tests. 1.2.1 lists them read-only and edits each style's own knob options in its cells.
4. **Should "Card" be a kit component?** The On-tap tag cards (compact, immersive, floating panel) are local to `world/on-tap.css`. **Rec:** yes: a Card component (thumb, eyebrow, title, line, actions = an item list) built on Panel. On tap, Tile and the summary card would then all use it.
5. **Are tokens editable by the author in Unity?** **Rec:** no. Tokens stay DEV rows, pinned by tests. The author changes the look only through the knobs (1.2.1) and the component options (1.2.4), which keeps every change measured for contrast.
6. **Where do the ✦ menu's dynamic rules live?** Today "What next? first after a tour" and "quiz owed" are decided in code. **Rec:** in the actions: `pin:"first"` plus `offers(ctx)`. The list keeps only the author's order and On/Off.
