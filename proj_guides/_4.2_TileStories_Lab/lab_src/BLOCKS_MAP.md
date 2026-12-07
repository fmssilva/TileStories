# The Blocks Map: every Detail Card block, its components, and P6's order

Version 0. **Audited at commit `b76edf2`** ("Brief merge P2.3a and the parallel blocks map in the worker guide"). B's code was read
from `git archive b76edf2`, not from the working tree, where the P2.3a builder is changing `src/`. Unity was read on disk
(`TileStories/Assets/Framework/Runtime/`, read only). Nothing was run: no browser, no tests, no captures. The pictures are the existing
ones: `../design_review/sbs_09_card_body.jpg`, `sbs_10_text_L.jpg`, `sbs_11_tablet.jpg`, `issues_1.jpg` and `DESIGN_REVIEW.md`.

This is the same kind of map as `VOICE_MAP.md`, for the card's blocks. Merge **P6** (`_4.2_Lab_Merge_Plan.md` §3, the P6 row) builds
from it: "each block is rebuilt only from P3's components and the tokens, with round 23's design decisions". Round 23's check
(`_3.8_guidance_plans/check_round23_blocks.md`, H1-H6, M1-M13) was written on 2026-11-14, before the merge; §1.5 checks each item
against the merged Lab and the calls since. Names: **B** = this Lab, **W** = the World Editor Lab. "(guess)" marks a judgement that
was not measured. **PROPOSED** = a new option, token or Unity change for the developer to approve. References are `src/<path>:<line>`
at `b76edf2` and `Runtime/<path>` (Unity; `Blocks/` = `Runtime/Blocks/`, `Views/` = `Runtime/UI/Blocks/`).

## 0 · Summary
- **B has 28 block kinds (Learn more, `learn_more`, added by call 229: the place's links, Feedback's data, placed anywhere on the card); Unity has 35, plus one the LivingRoom app registers** (`size_comparison`). 26 of B's map one to one onto
  a Unity key. B's **Inline** has no Unity kind: it is the developer's merge of 2026-10-31 (`core/catalogues.js:72`, `GONE`), which
  folded Rich Text, Pull Quote, Process Steps, Fun Fact and Person into patterns of elements. Unity still has those five, plus
  Story Chapters, Zoom Image, Show On Wall and Swatches, which B merged elsewhere (§1.4). Those 9 kinds hold 29 of the 108 block
  instances in Unity's LivingRoom `config.json`.
- **B's blocks are one file of strings.** `card/blocks.js` (227 lines, 37 KB) holds every kind's options (`KOPT`), preview
  (`KPREV`), defaults (`D.card.blockDefs`), words for the guide (`blockSays`) and Editor rows. The drawing lives in
  `card/elements.js` (119 lines, 21 KB), `card/pages.js`, `card/interactions.js`, and the CSS of `card/card-base.css` and
  `card/blocks.css`. In those two CSS files the ratchet counts **80 colour literals and 41 small type sizes**, and the Unity lint
  flags a `clip-path`, 3D rotates, `perspective`, 7 untagged keyframes and 7 soft shadows. No block has a test file of its own.
  They are tested through the self-test's card walk, test9t (the tour from the card) and the row demos (test9n).
- **Unity's blocks are a registry**:
  - `BlockKindDefinition` (key, family, variants, fields, display modes, label key, open-words key) in `Blocks/BuiltInBlocks.<Family>.cs`;
  - one view per kind under `Views/<Family>/`, 6,602 lines of C# in all;
  - one USS per family, with 0 hex colours and 9 px literals in all;
  - their sizes in `UI/Screen/Cards/CardTokens.uss` (157 tokens).

  B already has Unity's visitor name for every kind: the 35 `kind_*` strings sit in `core/realstrings.json`, but nothing uses them,
  so the visitor reads Editor names ("Media · Before and After", round 23's M3).
- **The rename to Unity's keys (§2) is one pass at P6's start.** It touches:
  - 27 source files (about 300 names, quoted or as keys);
  - 10 test files and `tests/shots8b.ps1`;
  - `tools/review/inventory.json`;
  - three `D` roots keyed by name (`D.card.blockDefs`, `D.guide.atRule`, `D.card.sections[].kinds`);
  - and the docs.

  B's option values become Unity's variant keys at the same time (`grid` → `grid_hairline`, `multi` → `multiple_choice`…). A Node
  test pins both lists against `BuiltInBlocks.*.cs`, as P1b's token test pins `Theme.default.uss`.
- **Round 23 at the merged Lab (§1.5):**
  - all 6 High and 12 of the 13 Medium items are still valid in the code;
  - 9 of them were reshaped by later calls (48 pt targets by call 9, W's components by call 7, the media by call 14 / P5, the wall by P4);
  - M11 is no longer a block issue;
  - M6 is half done by P1b (text steps and type tokens exist; the blocks still write their own sizes).
- **P6 in 6 rounds (§4):**
  - P6.1: the keys, a block registry (`src/blocks/`, Unity's `BlockKindDefinition` shape), and the rules every block shares;
  - P6.2-P6.5: four rounds, family by family, each with its pages, its Editor rows and demos, its tests and its matrix captures;
  - P6.6: the closing (the build refuses a block literal, the reach test is complete, the full tier).
- **What blocks P6 (§6):**
  - P3, with the developer's approval of COMPONENT_MAP §2.3's 25 component options; the theme gate approved only tokens;
  - P4, for the wall's real positions and the album;
  - P5, for the media components.

## 1 · Every block kind

### 1.1 · How B makes a block today
- **The kind list:** `LIB` (`core/catalogues.js:50-71`), 27 rows `[family, name, keep/new, why, built from]`. Families are Unity's
  (About, Stories, Media, Guides, AR, Play, Community, Visit, Meta, Navigation).
  - The card's **sections** are the wall's own grouping: `D.card.sections` (`card/sections.js:11-16`), with about / stories / media /
    listen / play / visit, each holding `kinds:[…]` by name.
  - Unity's `CardStrings` retired its family names for the same reason ("sections are the wall's own now").
- **The Block Library** (`D.card.blockDefs[<name>]`, `card/blocks.js:20-22, 67-70`). Per kind, it holds:
  - `offered`;
  - `enter`: the entrance motion;
  - `tap`: page / orow / expand / nothing;
  - `orow`: the Open Row's look;
  - `page`;
  - `chrome`, `crumb` and `prevnext` for its page;
  - `frame`: normal / featured / quiet;
  - `o.<key>`: its own options from `KOPT`, where `look` is the default variant.
- **A placed block** (`D.poi.card[i]`, seeded in `core/content.js`). It holds:
  - `kind` and `id`;
  - `grp`;
  - `enter` / `tap` / `orow`, each "inherit" or its own;
  - `pattern` (Inline only);
  - `c`: its own words, falling back to the kind's `KWORDS` field by field (`card/blocks.js:100`).
- **Drawing:** `blockPreviewHtml` (`:4-19`) asks `blockPreviewHtml.answer`, where `KPREV[kind]` answers (`:177-183`), then
  wraps the result in `.bprev` with the Open Row, the frame (`frameOf`, `:185`) and the entrance (`wrapMv`).
  - Media kinds call `renderEl(<element kind>, kstyle(...))` (`card/elements.js:6-45`).
  - Their gestures are wired in `card/interactions.js`.
  - Their page is `kpageBody` (`card/pages.js:46-55`, the router's `kpage` screen).
- **The Editor:** Card tab › Blocks & Components › Blocks › a kind (`edCard.html`, `card/blocks.js:83-91`; `editor/card-tab.js:55-59,
  106-109`). The rows:
  - Offered on this wall;
  - its own options (`koptRows`, `:75-82`);
  - Frame;
  - Entrance;
  - Tap, and Open Row when the tap is Only the Open Row;
  - Page chrome, Breadcrumb and Previous / Next.

  Then its Preview on the card and its Full page. **One demo builder for every row** (`blockRowDemo`, `:216-227`):
  - the block in view, ringed (the marker's card, else the demo card);
  - an option of its page opens the page at that part;
  - Entrance replays it.

  The marker's own placement rows are in Specific Marker (`editor/marker-tab.js`).
- **The guide reads blocks** through `blockSays` (`card/blocks.js:109-125`) and the tour rules `AT_RULES` (`guide/autotour.js:20-45`,
  `D.guide.atRule[<name>]`), both keyed by name.

### 1.2 · How Unity makes one
- **Registry:** `BuiltInBlocks.Register` (`Blocks/BuiltInBlocks.cs:20-58`) calls `registry.Register(<definition>, () => new
  <Kind>BlockView())` for each of the 35 kinds. An app adds its own through the same call (`Apps/LivingRoom/Scripts/LivingRoomBlocks.cs:33`).
- **A definition** (`Blocks/BlockKindDefinition.cs:7`): Key, Family, Format, Needs, IconKey, LabelKey (`kind_*`), OpenWordsKey,
  DisplayName, Variants, DefaultVariant, Fields, DisplayModes, ShowsFor.
- **A placed block** (`Core/CardConfigData.cs:402-415`, `BlockInstanceData`): `key`, `kind`, `variant` (empty = the Block Library's
  default, `BlockKindSetting.default_variant`, `:369`), `display` (inline / expandable / takeover), `emphasis` (normal / featured /
  quiet), `fields`.
  - B's `frame` is Unity's `emphasis`.
  - B's per-kind `look` is `default_variant`; a marker's own look is `variant`.
  - B's `tap` maps only partly onto `display`: expand = expandable; page = the full view, `BlockFullView`; nothing = inline. "Only the
    Open Row" has no Unity value (guess).
- **Views:**
  - `Views/<Family>/<Kind>BlockView.cs`, built in C#, with no UXML;
  - BEM classes `card-<name>__<part>`;
  - one USS per family (`About.uss` 503 lines, `Media.uss` 1,193, `Play.uss` 476…);
  - the sizes as `CardTokens.uss` tokens (`--ts-hotspot-pin`, `--ts-status-ring-size`, `--ts-choice-border`, `--ts-stamp-size`…).
- **Reduce Motion** is the only profile input a view reads (`IBlockView.cs:69`, `ReduceMotion`), in Header and the composed Story
  only. Audience and text size reach the views through the theme alone (no view branches on them).
- **The POI Editor** draws each kind's fields from its definition (`Editor/POIEditor/DetailCard/POIEditorToolWindow.BlockFieldDrawer.cs`).
  Kind-specific code is warnings only (`SpecificMarker/POIEditorToolWindow.CardContent.cs:265-330`: actions, compare_points, header,
  poll, dialogue, knowledge_check).
- **Tests:** about 60 EditMode files (`Framework/Tests/Editor/Blocks/`, `BlockKindRoundTripTests` over every kind) and a PlayMode
  gallery per family (`Framework/Tests/Runtime/CardGalleryTests.<Family>.cs`).

### 1.3 · The kinds, one row each
Columns:
- **B files and literals** are at `b76edf2`.
- **Built from** names COMPONENT_MAP §2's components: Button, Icon button, Chip (row), Segmented, Switch, Slider, List and row, Tile,
  Panel, Badge and tag, Progress, Bubble / chat message, Choice, Type roles; and B kept: Open Row, Media frame, Picture viewer, Hero words.
- **Own Editor rows** are the kind's `KOPT` rows. Every kind but Header also has the shared rows of §1.1, and the demo is
  `blockRowDemo` unless the row says otherwise.
- **Round 23** lists the items of §1.5 that touch the kind.

| Unity key (B's name) | B files and literals | Built from (P3) | Own Editor rows · demo | Unity view (lines) | Round 23 |
|---|---|---|---|---|---|
| `header` (Header) | `card/blocks.js:28-32, 189-198`, `card/hero.js`, `card/hero.css` (13 hex), `card/blocks.css:34-40` (`.hlisten` `#1A1814` on white 0.92, `.hsplit em`, `.hloop` on black 0.55, `heropan` / `herozoom` 26-28 s) | Hero words (B kept), Button (glass L: Start / Continue), Badge and tag (`over-media`: "3D", "▶ loop", Then / Now), Icon button (`hero`) | Hero look (7), Hero motion (4), Words on the picture (3), Spotlight zoom; the Listen row removed (`:210`) · the card at `.hero` | `HeaderBlockView` (482) + `HeroWordsOnPicture` (271); default variant **`text_only`** (B: parallax) | M11 (no longer a block issue), Low (an empty 22 px item); DESIGN_REVIEW X11 / X12, E5 (eyebrow 13) |
| `inline` (Inline) **no Unity kind** | `card/blocks.js:8-10` (elements and patterns), `KWORDS.Inline` (`core/content.js:47`), `card/card-base.css:79-85` (`.flip`: `perspective`, `preserve-3d`, `rotateY`, `cubic-bezier`) | Type roles and elements, Media frame, Panel (the callout's plate) | none of its own (a pattern and its styles: Blocks & Components › Patterns / Elements) · the block | Unity's `rich_text` (79), `fun_fact` (103), `pull_quote` (63), `process_steps` (96), `person` (83); `ComposedBlockView` (344) composes elements for `story` | M4 (the flip) |
| `story` (Story) | `card/blocks.js:11, 37-40, 139-142` (inline `style=` image 170 px, radius 12; `.capfade` a **mask**), `card/story.js`, `card/pages.js:57-58` (`.chapbar`), `card/blocks.css:12-13` | Media frame, Type roles, Button (text / tonal S: Continue reading), Progress (`segments`, the chapters), Open Row | Preview (Automatic / Custom), Page layout (One scroll / Chapters), Continue reading (`starts` removed) · the page for layout | `ComposedBlockView` (344); `story_chapters` merged in (§1.4) | M9; the fade mask needs `FadePainter` (`unity: ramp`) |
| `quick_facts` (Quick Facts) | `card/blocks.js:7, 34-35, 130-134` ("c. 1500" and "1755" written into the Big numbers look), `card/card-base.css:35-36`, `card/blocks.css:7-8` | Type roles (the serif values), Badge and tag (Chips look), List and row (Grid on hairlines) | Look (Grid / Chips / Big numbers), Show category | `QuickFactsBlockView` (76) | Low (PT "1 de novembro de 1755" wraps); Keep (serif values) |
| `status` (Status) | `card/blocks.js:33, 95, 127-129` (`ring()`: an SVG with `font-size="14"`; the 5 levels as inline `T()`), `card/blocks.css:5-6` | Progress (`ring`, PROPOSED), Segmented-looking scale (read only: Badge row, guess), Type roles | Look (Ring / Scale) | `StatusBlockView` (138); tokens `--ts-status-0…4`, `--ts-status-ring-size` 56, `Rings/*.png` | **H6** |
| `actions` (Actions) | `card/blocks.js:36, 135-138` (inline `T()` "Read the story", "Share", and a Lab note shown to the visitor: "Pinned at the card's foot…"), `card/blocks.css:9-11` | Button (tonal S; `main` for the focal one; `width: full` for Sticky, PROPOSED), Icon button with its label (Circles = W's action button) | Look (Pill row / Circles / Sticky) | `ActionsBlockView` (92), `FooterVariants` sticky_cta | M12 (one accent), Low ("Share" wraps alone) |
| `timeline` (Timeline) | `card/blocks.js:41-43, 143-146`, `card/pages.js:47` (the page's events in **English only**, no `T()`), `card/card-base.css:75-77`, `card/blocks.css:3-4` (`.hstrip` snap) | Tile (event cards), Chip row's strip (scroll + edge), Type roles | Preview look (Strip / Vertical), Now point, A picture per event | `TimelineBlockView` (148); default **`vertical`** (B: strip); `highlight_now` | M1, DESIGN_REVIEW I19 (the page: four rows, then the foot mid-screen) |
| `compare_points` (Compare Points) | `card/blocks.js:147` (`ring(100)` and `ring(20)` written in) , `card/blocks.css:14` | Progress (`ring`), Type roles (a caption) | none | `ComparePointsBlockView` (85); field **`axis`** (what it measures) | **H6** |
| `dialogue` (Dialogue) | `card/blocks.js:148`, `card/pages.js:48`, `card/blocks.css:15-16` (`color-mix`), inline `T()` "Ask about the opera" | Bubble / chat message, Choice (the replies) | none · its page | `DialogueBlockView` (219), `card-dialogue__bubble` | Keep (the bubbles) |
| `gallery` (Gallery) | `card/blocks.js:44, 149`, `card/elements.js:26-29, 79-88` (carousel), `card/gallery.js`, `card/pages.js:60-62` (viewer), `card/blocks.css:47-49` (viewer `#0B0A09`, `#F1EEE8`, `#555`, `#666`, `#BDB6AA`) | **P5's Gallery component** (`media/gallery.js`, MEDIA_MAP §2.4), Media frame, Progress (`dots` / count), Picture viewer | Look (a Carousel style: Peek strip / One at a time / Grid / Filmstrip / Stack), Pictures from (Its own / Every picture on the card) · the viewer for Counter | `GalleryBlockView` (245), `PictureViewer`, `CarouselElement` | M1 (dots), M10 |
| `before_after` (Before and After) | `card/elements.js:33`, `card/interactions.js:5`, `card/card-base.css:50-55` (**`clip-path`**, white knob, labels on black 0.6) | **P5's Compare component** (`media/compare.js`), Badge and tag (`over-media` labels), Slider-like handle (the block's own) | Look (Slider: Start at) | `BeforeAfterBlockView` (125) | Keep (the model for gesture blocks) |
| `hotspot_image` (Hotspot Image) | `card/elements.js:34` (pins at inline `left/top`, `animation:none` inline), `card/pages.js:53`, `card/card-base.css:56-61` (white pin, `var(--fam)` ink, `pinp` pulse) | Icon button-like pin (the block's own: a numbered disc), Panel (`anchor`, the note), Media frame | Look (Pins: Pulse / Still) · its page | `HotspotImageBlockView` (280); `--ts-hotspot-pin` 28, loupes; field `opens_block` | **H2**, H1 |
| `video` (Video) | `card/elements.js:30`, `card/pages.js:49` (chapters "0:00 The square" in English only), `card/blocks.css:43-45` (`#000`, `#111`, `#555`, `#fff`) | Icon button (`main`, Play), Progress, Chip (chapters), Button (Transcript), Badge and tag (`over-media`) | Look (a Video style), Captions (As the player / On / Off) · its page for Captions | `VideoBlockView` (174) + `VideoPanel` (244); `--ts-video-letterbox` | Low (Video and 360 alike at rest) |
| `model_3d` (3D Model) | `card/elements.js:35, 100`, `card/interactions.js:6` (a picture moved by a drag), `card/card-base.css:62-63` (`#111` plate) | **P5's Model component** (`media/model.js`), Media frame, Badge and tag (rotate badge), Button ("Put it on the wall") | Look (a 3D style: Fit, Auto spin), See it in the room · its page | `ModelTurntableBlockView` (60) + `PreviewBlockView` (413) | **H1**, M5 |
| `panorama_360` (360 Panorama) | `card/elements.js:36, 101`, `card/interactions.js:7`, `card/card-base.css:63-64` | **P5's Panorama component** (`media/panorama.js`), Badge and tag (the hint) | Look (Look around by: Dragging / Turning the phone) · its page | `PanoramaBlockView` (106) + `PreviewBlockView` | **H1** |
| `audio_guide` (Audio Guide) | `card/elements.js:31, 99` ("1x" a second disc), `card/blocks.js:155` (chapters, inline `T()`), `card/card-base.css:37-43` (42 px Play, `prog` 8 s keyframes), `card/blocks.css:19` | Icon button (`main` L, Play), Slider (the scrubber), Chip (`value`: the speed), List and row or Chip row (chapters), Type roles (captions) | Look (an Audio style: Player bar / Chip, Speed button, Captions), Chapters | `AudioGuideBlockView` (212) + `AudioScrubber` (86); variants player / **hero_chip** | **H3** |
| `place_in_ar` (Place In AR) | `card/blocks.js` KPREV.place_in_ar (the model's still in the Media frame, the Button main) | Button (`main`, `width: full`), Media frame | Distance, Size, Height, Times the marker, When the visitor picks another point | `PlaceInArBlockView` (111) | M12; MEDIA_MAP decision 3 (it reads the 3D Model block) |
| `knowledge_check` (Knowledge Check) | `card/blocks.js:51-54, 104, 156-160` (true / false and picture looks as inline `T()`), `card/pages.js:52`, `card/card-base.css:44-47` (`.ok` `#1F6B3A`, `.no` `#8A2C1D`: colour alone), `card/blocks.css:16, 20-22` | **Choice** (result marks ✓ / ✗, `picture`, layout list / grid / true-false: PROPOSED), Button (Next question, Try again), Progress ("1 of 3"), Badge (score) | Question type, Appears, Score, Retry · its page for Score / Retry | `KnowledgeCheckBlockView` (297); fields **`questions`, `explanation`**, `show_after_viewed` | **H4** |
| `poll` (Poll) | `card/blocks.js:161`, `card/blocks.css:16-17` | Choice (result fill and percent, `--ts-result-fill`) | none | `PollBlockView` (186), variant `bars`, `PollRule.MaxOptions` | M2 |
| `collect` (Collect) | `card/blocks.js:162` (the tile SVG at 40 px), `card/blocks.css:23` | Button (`state: done`, PROPOSED), Progress (bar), Badge (the stamp) | none | `CollectBlockView` (157), `--ts-stamp-size` 56 | M2 |
| `feedback` (Feedback) | `card/blocks.js:55, 163-164` (colour emoji 👍 👎, ☆), `card/blocks.css:24-25` | Choice (thumbs), Icon button (stars), Toast or the done state ("Thank you") | Answer with (Thumbs / Stars) | `FeedbackBlockView` (160) | M2, **M13** |
| `wall_locator` (Wall Locator) | `card/blocks.js:60, 166-167` (dots at written `left:12/34/58/81 %`, "You are here" at 46 %, English point names), `card/blocks.css:27-28` (`repeating-linear-gradient`, `color-mix`) | Type roles, Badge (labels as children of their marks), an icon ("You") | Look (Strip / Neighbours) | `WallLocatorBlockView` (230); `--ts-locator-*` | **H5** |
| `today_map` (Today Map) | `card/blocks.js:61, 168-169`, `card/elements.js:39` (the map SVG: `#9FC1D6`, `#2E5870`, "Tagus"), `card/card-base.css:72-73` (`#E9E4D8` / `#2A2721`), `card/blocks.css:29` | Media frame (the map is an authored picture), Button (Directions), Type roles | Look (Map / Then and now) · its page | `TodayMapBlockView` (140); variants **static / bridge** (bridge = B's Then and now) | Low (raw coordinates) |
| `related` (Related) | `card/blocks.js:62-63, 170-172` (point names in English only), `card/blocks.css:4, 30` | Tile, Chip row's strip, List and row (Next along) | Look (Strip / Next along the wall), Points from (By hand / Same category / Nearest) | `RelatedBlockView` (188); field `source` | M1 |
| `practical_info` (Practical Info) | `card/blocks.js:16` (in `blockPreviewHtml`, not `KPREV`), `card/card-base.css:48` | List and row (label / value), Button (text: See more / See less) | none (Tap defaults to Expand here) | `PracticalInfoBlockView` (82) | M2, M7, Low (values 75 vs 71 px) |
| `sources` (Sources) | `card/blocks.js:64, 173-174` (the sources written in), `card/blocks.css:31` (`#1F4A2A`, `#6B5313` on `#fff`) | List and row, Badge (`status` tone: Verified / Draft, PROPOSED) | Look (List / With confidence) | `SourcesBlockView` (92), field `content_status` | Keep (the quiet list) |
| `nav_contents` (Contents) | `card/blocks.js:65, 175-176` (prints `b.kind`: Editor names), `card/blocks.css:32` | List and row (trailing `tick` and `meta`, PROPOSED) | Rows (Sections first / Every block), Read ticks | `NavContentsBlockView` (309); rows `sections_first / every_block` | M3; Keep ("n of m read") |

**Not a kind:** Up next, between sections (`card/sections.js`, `card/controls.css:15-17`), is card chrome (P3.3). It prints the kind's
name (M3), so P6.1's visitor names reach it.

### 1.4 · Unity's kinds that B has no kind for
| Unity key | Instances in LivingRoom's `config.json` | Where B put it (`GONE`, 2026-10-31) |
|---|---|---|
| `rich_text` | 7 | Inline: the patterns Text / Text with headings (`card/elements.js:76`) |
| `fun_fact` | 4 | Inline: a callout with Tap to Flip, or the Postcard style (`st46`) |
| `pull_quote` | 3 | Inline: the Pull Quote element |
| `process_steps` | 2 | Inline: the List element in its Steps style (`st47`) |
| `person` | 3 | Inline: a pattern (a picture with "show the next heading's initial", `noimg`) |
| `story_chapters` | 2 | Story's Page layout: Chapters |
| `zoom_image` | 3 | Gallery: the viewer zooms |
| `show_on_wall` | 3 | The card's Locate button (card chrome) |
| `swatches` | 2 | An element (Swatch Row) |
| `size_comparison` (the app's own) | 2 | none: an app kind. It is Unity's extension point (`LivingRoomBlocks.cs:33`). The Lab shows the same idea for elements ("An app may register its own element kinds", `card/elements.js:110`) |

The plan's "38 views" (`_4.2_Lab_Merge_Plan.md` §2) counts differently from the disk. On disk there are 35 framework views, the
abstract `PreviewBlockView`, and the app's `SizeComparisonBlockView`.

### 1.5 · Round 23's items, checked against the merged Lab
**Status:** "valid" = still in the code at `b76edf2`; "changed by" = a later call or phase reshapes the fix; "done" = no work left.
Since 2026-11-14, `src/card/` changed only in P0 (the move), P1a (the state roots, the router) and P1b (tokens, profile, kit). None of
those changes touched a block's behaviour.

| Item | Status | What P6 does now |
|---|---|---|
| H1 3D / 360: a drag opens the page | valid (`card/blocks.js:66-69`: page kinds default to Open its page; `card/interactions.js:6-7`). **Changed by P5:** the gesture becomes the real turntable / panorama (MEDIA_MAP §2.1-2.2) | P6.1: one shared tap rule (a tap is under 10 px of movement, a fixed rule); gesture kinds default to Only the Open Row (decision 2). P6.5 applies it to `model_3d`, `panorama_360`, `hotspot_image` and `before_after` |
| H2 Hotspot pins | valid (`card/card-base.css:58`: 28 px, white, `var(--fam)` ink, 2.19:1 in dark). **Changed by call 9:** the hit area is the 48 pt target, not 44 | P6.5: the pin's ink a fixed dark on white, or the family colour with `--ts-on-accent` (both measured 4.5:1); the visual 28 (`--ts-hotspot-pin`) in a `--ts-touch-target` hit area; H1's rule |
| H3 Audio Guide row | valid (`card/card-base.css:37-43`, `card/elements.js:99`). **Changed by call 9** (48 pt) and **call 12** (the speeds are `AudioSpeedRule`'s presets; the block's Speed button row already offers Narration / Wide / Off) | P6.5: two rows (Play `main` L, title and time, speed as a Chip with its value; then the full-width scrubber), captions below, chapters as 48 pt rows or chips on an inset strip |
| H4 Knowledge Check | valid (`card/card-base.css:47`: colour alone). Unity already has the parts: `--ts-correct` / `--ts-wrong` (in the Lab's table), the `explanation` field and the `questions` list. Rows 48 (call 9) | P6.4: Choice with ✓ / ✗ marks and the explanation line ("Not quite: it was Manuel I"); Next question; Unity's fields by their keys |
| H5 Wall Locator | valid (`card/blocks.js:167`: written positions, "You are here" under no dot). **Changed by P4:** the wall's real POI positions exist after P4.1 (SCREENS_MAP §1.3-1.4) | P6.3: marks placed from the wall's positions; "This place" on the lit mark and a person icon "You", each label a child of its mark; the default look (decision 5) |
| H6 Status and Compare rings | valid (`card/blocks.js:129`: `ring(100)` for Lost; `:147` rings with no caption). Unity has the 5-step `--ts-status-0…4` and Compare's `axis` field | P6.2 / P6.3: the ring counts what survives; the scale as the default (decision 4); a caption under each Compare ring from `axis` |
| M1 Swipe strips snap at x = 0; dots don't follow | valid (`card/blocks.css:3`). Gallery **moves to P5** (`media/gallery.js`) | Fixed rule: snap to the inset. P6.3 for Timeline and Related; P5 / P6.5 for the Gallery's dots |
| M2 Taps that leave no trace | valid (no handler for Poll, Collect, Feedback or See more in `src/card/`) | P6.3 (See less, the chevron turned), P6.4 (Poll's results, Collect "Added" with the stamp, Feedback "Thank you") |
| M3 Editor names shown to visitors | valid (`card/pages.js:5, 16`, `card/contents.js:12-13`, `card/blocks.js:176`). The Lab already holds Unity's `kind_*` names | P6.1 (§2.3) |
| M4 Fun Fact flip | valid (`card/card-base.css:79-85`, CSS 3D). LANG_MOTION_MAP: Reduced = a fade | P6.2: a turn icon and "Tap to turn"; the back on its own plate; the turn as a scale X 1 → 0 → 1 (Unity: Native) |
| M5 3D plate #111 | valid (`card/card-base.css:62`). **Changed by P5** (the real model on the stage) | P6.5: the plate on `--ts-surface-2` with a hairline; the rotate badge; P5 draws the model |
| M6 No shared type scale, button shape or radius | **half done:** P1b gave the type tokens and the text steps (`--ts-text-step`); the blocks still write their own sizes (the ratchet: 41 small sizes in `card-base.css` + `blocks.css`). **Changed by call 7** (W's type roles, COMPONENT_MAP row 20), **call 15** (radii: the roundness sets; pills `--ts-pill-radius` 24, chips 16) | P3.3 maps them to the nearest token (COMPONENT_MAP decision 7); P6 builds each block on the type roles and Choice |
| M7 Labels on some blocks only | valid | P6.1: a label row on every block (decision 9) |
| M8 The Open Row | valid (`card/card-base.css:31-33`). Unity has a per-kind `OpenWordsKey`; 48 pt (call 9); its nudge is an "ambient loop" (LANG_MOTION_MAP: off under Calm and Reduced) | P6.1: words per kind ("See all 4 pictures"), 48 pt, the arrow its own element |
| M9 Story preview | valid (`card/blocks.js:142`) | P6.2: one row "Continue reading · 4 min left"; a non-breaking hyphen in PT titles |
| M10 Dark pictures at full brightness | valid | P6.1 (a shared rule): decision 8 |
| M11 Demo card's top band | **no longer a block issue:** the demo card is Lab-only (DESIGN_REVIEW I7, marked developer-only in P3.3); the card's band is P3.3's top bar | -- |
| M12 Place In AR's glow | done: Place In AR draws the app's main Button (Actions' one emphasis rule); `.arfocal` and its ring are gone | done (P6.5) |
| M13 Colour emoji | valid (`card/blocks.js:164`). Unity draws icons as `CardIcons.VectorGlyph` | P6.4: line icons (a fixed rule, no option) |
| Low | all valid: Share wraps; Practical Info's values; See more's chevron; raw coordinates; Video vs 360 at rest; the body font's slashed zero; PT's long date; uneven block spacing; the empty item under the demo Header | each in its family's round; block spacing is one token (`--ts-block-gap` 24) in P6.1 |
| Keep | all kept | Before and After stays the model for gesture blocks (P5's Compare keeps its feel) |
| Patterns | gestures vs tap (P6.1's rule), strip edges (fixed rule), answers with no state (P6.4), Editor names (P6.1), targets under 44 (call 9: 48), Lab effects with no Unity path (flip, fade mask, `color-mix`: §3.1 of COMPONENT_MAP) | -- |

## 2 · The rename: B's names to Unity's keys
MEDIA_MAP §6 recommends the rename at P6's start, and call 14 accepted that. It is one pass with no alias (`00-process`: no shims).

### 2.1 · Names, and option values to variant keys
| B's name | Unity key | B's option values → Unity's variant / field keys |
|---|---|---|
| Header | `header` | look: compact → `compact`, text → `text_only`, parallax → `image_parallax`, split → `split_then_now`, spotlight → `spotlight_crop`, video → `video_loop`, model → `model_turntable`; motion → field `hero_motion`; words → `words_on_picture`; zoom → `zoom` |
| Inline | `inline` (**PROPOSED**, decision 1) | -- |
| Story | `story` | layout scroll / chapters: B only (Unity's chapters are `story_chapters`); preview, resume: B only (PROPOSED fields) |
| Quick Facts | `quick_facts` | look grid → `grid_hairline`, chips → `chips`, big → `big_numbers`; cat no / cat / catlevel → `show_category` none / category / category_and_level |
| Status | `status` | ring / scale: the same |
| Actions | `actions` | pills → `pill_row`, circles → `circles`, sticky → `sticky_cta` |
| Timeline | `timeline` | strip → `horizontal`, vertical → `vertical`; now → `highlight_now`; pics: B only |
| Compare Points | `compare_points` | (`rings`) |
| Dialogue | `dialogue` | (`choices`) |
| Gallery | `gallery` | the Carousel style's layout peek → `carousel`, grid → `grid`, film → `filmstrip`, stack → `stack`, one → `one` (PROPOSED, MEDIA_MAP decision 10); from: B only |
| Before and After | `before_after` | (`slider`); `start`, `before_label`, `after_label` |
| Hotspot Image | `hotspot_image` | (`numbered`; Unity's `loupes` has no B look) |
| Video | `video` | (`inline`; Unity's `chapters` is B's page); captions → `captions_on` |
| 3D Model | `model_3d` | (`turntable`); fit, spin → `fit`, `auto_spin`; room → `on_wall` (MEDIA_MAP §2.1) |
| 360 Panorama | `panorama_360` | gyro off / on → `drag` / `gyro` |
| Audio Guide | `audio_guide` | alook bar / chip → `player` / `hero_chip` (guess: B's Chip is not pinned to the hero), speed → `speeds`, acap → `captions_on`; chapters: B only |
| Place In AR | `place_in_ar` | dist → `offset_from_wall_cm`, size real / height / times → `scale` real_size / height_cm / marker_multiple, height → `height_cm`, times → `marker_multiple`, keep → `keep_on_switch` |
| Knowledge Check | `knowledge_check` | qtype multi / tf / pic → `multiple_choice` / `true_false_swipe` / `image_choice`; appears → `show_after_viewed`; score, retry: B only |
| Poll / Collect / Feedback | `poll` / `collect` / `feedback` | Feedback: thumbs / stars, the same |
| Wall Locator | `wall_locator` | strip / neighbours, the same |
| Today Map | `today_map` | map → `static`, thennow → `bridge` |
| Related | `related` | strip → `carousel`, next → `next_along_wall`; from → `source` (guess on its values) |
| Practical Info | `practical_info` | (`rows`) |
| Sources | `sources` | list → `list`, confidence → `with_confidence` |
| Contents | `nav_contents` | rows sections / every → `sections_first` / `every_block`; ticks: B only |

**The shared fields:** B's `frame` → `emphasis`; the Block Library's `o.look` → `default_variant`; a marker's own look → `variant`;
`tap` stays B's (it holds Only the Open Row; PROPOSED as a Unity field beside `display`, guess).

### 2.2 · Every place it touches
Counted at `b76edf2`. A quoted name is `"Gallery"` or `"3D Model"`.

| Where | What | Count |
|---|---|---|
| **The catalogues** | `LIB` and `GONE` (`core/catalogues.js:50-72`); `KOPT`, `KPREV`, `PAGE_KINDS`, `KOPT_PAGE` (`card/blocks.js`); `KMIN` (`card/contents.js:15`); `KWORDS` (`core/content.js:45+`); `AT_RULES` (`guide/autotour.js:20-45`); the kind → element style map (`editor/components.js:121`); `GA_KIND` (`guide/game-ask.js:31`, the visitor's names: it folds into `kind_*`, §2.3) | in the files below |
| **`D` roots keyed by name** | `D.card.blockDefs[<name>]` (`card/blocks.js:20-22, 67-70, 210`); `D.guide.atRule[<name>]` (`guide/autotour.js:46`); `D.card.sections[].kinds` (`card/sections.js:11-16`); `D.poi.card[].kind` and the other points' cards (`core/content.js`, 8 `kind:` entries); `LAB.demoCard` (derived, `card/demo-card.js:9`) | 3 D roots, 1 LAB |
| **`ui` defaults** | `ui.sel.blockDef="Story"` (`card/blocks.js:23`), `ui.pageKind="Timeline"` (`card/pages.js:22`), `ui.sel.block` (`core/state.js:109`) | 3 |
| **Comparisons and lookups in `src/`** | `card/blocks.js` 94 quoted + 8 unquoted keys (`blockDefs.Inline`, `KPREV.Dialogue`, `KOPT_PAGE={Story:…}`); `guide/autotour.js` 64; `core/content.js` 35; `core/catalogues.js` 25; `card/pages.js` 14 + 1; `editor/marker-tab.js` 11; `guide/tour-end.js` 8; `card/sections.js` 7; `guide/game-ask.js` 5; `core/words.js` 5; `editor/card-tab.js` 4; `card/controls.js` 3; `guidance/service.js` 2; `editor/app-tab.js` 2; `card/chrome.js` 2; 1 each in `screen/router.js`, `guide/ask.js`, `editor/shell.js`, `editor/components.js`, `core/state.js`, `core/realstrings.json`, `card/page-open.js`, `card/hero.js`, `card/gallery.js`, `card/demo-card.js`, `card/contents.js`, `agent/agent.js` | about 300 in 27 files |
| **Editor paths** | row keys `D.card.blockDefs.<name>.…`, with spaces today ("`D.card.blockDefs.Place In AR.o.dist`"); the `BEHAVIOUR` regex (`card/blocks.js:92`); the row-demo regex (`:227`); `data-fo="bd:<name>"` foldouts; Undo's history paths | P6.1 |
| **Visitor-visible** | page titles (`card/pages.js:16`), page chips (`:5`), the Contents sheet (`card/contents.js:12-13`), the Contents block (`card/blocks.js:176`), Up next (`card/sections.js`) | 5 places (they become `kind_*`, §2.3) |
| **Hash routes and tools** | `#dcshot=<name>|<lang>` (`card/demo-card.js:12`), `tests/shots8b.ps1` (5 routes); `tools/review/inventory.json` (15 keys, 82 KB, regenerated by `inventory.py`) | 3 files |
| **Tests** | `test9t` 17 + 3, `test9n` 1 + 6, `test8f` 2, `test9u` 2, and 1 each in `test9x`, `test9w`, `test9ub`, `test9da`, `test10h`, `test10a`; `tests/guide_rows_r13.json` (none found) | 10 files + `shots8b.ps1` |
| **Docs and audit** | `PROTOTYPE_STRUCTURE.md`, `README.md`, `STATE_MAP.md` (`blockDefs`), `AUDIT_decisions/_index.md`, `MEDIA_MAP.md`, `audit/report_D_blocks_media_play_visit.md`, `strings.py` | 7 |
| **Voice** | none if only the keys change. The spoken words come from `blockSays` and `GA_KIND`, not from the key. **But** folding `GA_KIND` into `kind_*` changes two spoken names: Status "Status" → "Condition", Story "The story" → "Story". Coverage (test10n) then lists those lines until `render.py` renders them (a few lines) | 2 names |

**Not touched:** the element kinds (`KINDS`, already Unity-like snake case: `model_3d`, `before_after`, `panorama` → Unity has no element
of that name, guess: it stays) and `AGNAME` (`agent/agent.js:77`, the model's words for the card's features, keyed by visitor
words).

### 2.3 · How
- **One table of kinds** in `src/blocks/registry.js` (P6.1), in Unity's shape:
  ```
  blockKind("model_3d", { family:"media", labelKey:"kind_model_3d", openWordsKey:"…",
    variants:["turntable"], defaultVariant:"turntable", fields:{…}, displays:["inline","takeover"],
    page:true, gesture:true, parts:[…], preview(b){…}, pageBody(b){…}, says(b,lang){…}, atRules:[…], minutes:1 })
  ```
  `KOPT`, `KPREV`, `KWORDS`'s defaults, `AT_RULES`, `KMIN`, `PAGE_KINDS` and `KOPT_PAGE` fold into each kind's entry: one home per
  kind (`Feature_Prototyping` step 3). `LIB` becomes the registry's listing.
- **A visitor never reads a key:** every visible name is `TXT(def.labelKey)` (the 35 `kind_*` already in `core/realstrings.json`;
  `inline`'s label is PROPOSED `kind_inline`: "Text" / "Texto", guess).
- **No alias:** a saved `D` from before the rename does not load (the Lab has no saved `D`: `localStorage` holds only the agent's
  keys and the voice ratings, so nothing to migrate).
- **Checks:** a Node test reads `Blocks/BuiltInBlocks.*.cs` and fails on a Lab key or variant that is not a Unity const, other than
  those on the PROPOSED list (`inline`, `one`, the B-only fields); the structure check counts a kind's display name used as a key or in
  a comparison: 0.

## 3 · The reach test's block part
COMPONENT_MAP §4 defines the test: switch each profile option by the profile bar (real clicks), read each visible part's computed
colour, background, border, radius, font size, padding and transition, and check that each **equals the resolved token** and
**changes when its token changes**. A static scan checks that no rule for the part holds a literal. Its "blocks' shared parts" rows
cover the elements, media frames, tags, buttons, chips, choices, badges, progress and sliders inside blocks.

**What P6 adds:** every block kind declares its `parts` in the registry (each part a component instance carrying `data-part`). The
test walks the demo card, which holds every kind (`LAB.demoCard`), at rest and in use, plus each kind's page. **A kind with no
`parts` list, or a part on the phone not in its kind's list, fails the test** (the plan's "a block missing from the reach test fails
it").

**The options:**
- look: Premium / Playful (face, outline, hard shadow, frames);
- mode: light / dark;
- text: S / M / L / XL;
- audience: Family / Explorer / Expert (roundness, density, icon line, type step, motion style);
- motion: Follow the phone / Calm / Reduced (P2.3b).

**The default for every block part:** ✓ on all five, except where the table says otherwise. Text: every text of the block, its labels,
chips and buttons included, not the paragraphs alone (DESIGN_REVIEW S15). Audience: radii from roundness, paddings from density, icons
from the icon line.

| Kind | Its parts (beyond the shared ones) | Not ✓ on every option: fixed, and why | Motion: what each level does |
|---|---|---|---|
| `header` | hero words (eyebrow, title, line), Start / Continue, the look's tags | words and shade **fixed in mode** (on a photo, `--ts-scrim-hero`); tags fixed (over media) | pan / zoom: Calm and Reduced still (ambient loop) |
| `inline` | each element of its pattern; the flip's two faces and its turn icon | -- | the flip: Reduced a 0.2 s fade |
| `story` | picture frame, eyebrow, title, lede, Continue reading, chapter segments | the picture | entrance only |
| `quick_facts` | labels, values (serif), chips, big numbers | -- | big numbers' count-up: Reduced shows the end value |
| `status` | heading, ring or the 5-step scale, the state's words | the 5 step colours follow mode only (Unity: `--ts-status-*` per mode) | -- |
| `actions` | each button (pill / circle with label / sticky), its icon | -- | the sticky's slide: Reduced appears |
| `timeline` | event tiles (picture, date, words), the vertical rail and dots, Now | the event pictures | the strip's scroll snap: none |
| `compare_points` | two rings, their names, the caption | ring colours from the family (mode only) | -- |
| `dialogue` | both bubbles, "You", the reply choices | -- | -- |
| `gallery` | frames, marks (dots / count), caption, the viewer's chrome | the pictures; the viewer **always dark** (a fixed rule) | the turn (transition): Reduced a fade |
| `before_after` | the two labels, the handle and its line | labels fixed (over media); the handle white over pictures (guess: fixed) | the guide's sweep cue: Reduced none |
| `hotspot_image` | pins and their numbers, the note panel | the pin's ink: fixed dark on white, or the family colour (decision of H2) | the pins' pulse: Calm and Reduced off |
| `video` | Play disc, poster frame, length tag, captions, the player bar, chapter chips, Transcript | letterbox and captions **always dark** (`--ts-video-letterbox`) | loop: Calm and Reduced show the poster |
| `model_3d` | the plate, the rotate badge, the fallback picture's frame, Put it on the wall | the model's pixels (not theme) | auto-spin: Calm and Reduced off; the drag kept |
| `panorama_360` | the strip's frame, the hint tag | the panorama's pixels | gyro: kept (the visitor chose it); Reduced: dragging only (guess) |
| `audio_guide` | Play, the scrubber, title and time, the speed chip, captions, chapter rows | -- | progress: **kept** (it tells time) |
| `place_in_ar` | the still's frame, the main button, the note | -- | -- |
| `knowledge_check` | the question, the choices with ✓ / ✗ marks, the explanation line, "1 of 3", Next, score, Try again | ✓ / ✗ colours `--ts-correct` / `--ts-wrong` per mode | the true / false swipe: follow the finger (Reduced: buttons only, guess) |
| `poll` | the question, the choices, result bars and percents | -- | the bars' fill: Reduced at once |
| `collect` | the stamp, heading, progress, Add / Added | the tile's own colours (an azulejo picture, guess: fixed) | the stamp's stamping-in: Reduced appears |
| `feedback` | the question, thumbs or stars (line icons), Thank you | -- | -- |
| `wall_locator` | the strip, the marks, "This place", "You", the neighbours' names and arrows | -- | -- |
| `today_map` | heading, the map's frame, Then / Now labels, coordinates or the place line, Directions | the map picture (authored content) | -- |
| `related` | tiles (picture, name), Next along's row and chevron | the pictures | -- |
| `practical_info` | labels, values, See more / See less and its chevron | -- | the chevron's turn: Reduced at once |
| `sources` | the list, Verified / Draft badges, the count | -- | -- |
| `nav_contents` | rows (sections or blocks), ticks, minutes | section icon colours follow mode only (family) | -- |

**Always outside the test** (not theme): the pictures, the 3D model's and the panorama's pixels, the map picture, a swatch's colour
(content: `card/elements.js:63`, "not bound by the no-free-colour rule").

**The family colours** follow the mode only (COMPONENT_MAP decision 10). The test checks that they do not change with the look, and
that they do change with the mode.

## 4 · The order of work (P6)
The plan gives P6 4-6 rounds. These 6 follow Unity's families, so each round ends with one Unity folder's worth of views specified.
Sizes are the B code that moves (lines / KB at `b76edf2`) and Unity's views as the reference; the new files are guesses.

**Every round, the same frame** (plan §3 "Every round's method"):
- **Build only from P3's components** and `--ts-*` / CardTokens tokens: the round's block CSS starts and ends at 0 literals. The
  family's old rules are deleted from `card/card-base.css` / `card/blocks.css`, not overridden.
- **Each kind's Editor rows** come from its registry entry: its own options, the shared rows, a default, a demo and the ? help.
- **The kind's page** (if it has one) is rebuilt in the same round on P3's top bar and page foot.
- **Words:** every visible word in the word table with its owner, EN and PT, none in the code (the inline `T()` and the English-only
  page words of §1.3 move).
- **Tests** are real input, each with `MUTATE=1`, one file per round (`test12a`…; P5 holds `test11*`), plus the reruns named below.
  The feature tier runs every round; the core tier runs in P6.3 and P6.6; the full tier runs at P6.6.
- **Captures** (`tools/review/state_shots.py`, the demo card by `#dcshot=<key>|<lang>`). For each kind at rest, in use (after the
  real gesture) and on its page:
  - Premium / Playful × light / dark (phone, portrait, text M): 4;
  - text L: Premium light and Playful dark: 2;
  - Family and Expert, Premium light (Explorer is the base): 2;
  - phone landscape, tablet portrait, tablet landscape, Premium light: 3;
  - PT, Premium light: 1;
  - motion as a short frame sequence, at Follow and at Reduced, for the kinds that move.

  That is 12 cells per state, judged as a designer, with fixes until each looks right. Contact sheets go in the scratch folder; the
  chosen ones go to `design_review/` beside `sbs_09`.
- **Voice:** any block word the guide says (`blockSays`, the quiz's Tell me, a flip's back, `GA_KIND`) changes the line registry.
  Coverage (test10n) lists the changed lines until `voicebench/render.py` renders them for both Azure sets (outside `src/`, a few
  hundred characters a round).

| Round | What | Files (B code moved; new) | Tests (new + reruns) | Needs first | Alongside, safely |
|---|---|---|---|---|---|
| **P6.1 · Keys, registry, the shared rules** | the rename (§2) in one pass; `src/blocks/registry.js` (Unity's `BlockKindDefinition`); the visitor's names from `kind_*` (M3) everywhere, Up next included; the shared block frame on P3's parts: label row (M7, decision 9), Open Row with words per kind at 48 pt (M8), the tap rule and the gesture default (H1, decision 2), emphasis (normal / featured / quiet), block spacing `--ts-block-gap`, dark pictures (M10, decision 8); `parts` lists for every kind and the reach test's block frame | new: `blocks/registry.js` (~180), `blocks/frame.js` (~90) + `blocks/frame.css` (~60); touched: the 32 files of §2.2 (mostly mechanical: `card/blocks.js` 227 lines / 37 KB shrinks to the kinds' previews only), 10 test files, `inventory.json`, docs | test12a (Node: keys and variants against `BuiltInBlocks.*.cs`; the registry's shape; mutated); test12b (the tap rule by a real drag of 9 and 11 px; label row and Open Row options; no Editor name on the phone in EN or PT; Undo of each row); reruns test9t, test9n, test8f, test10n | **P3 done** (components and tokens, the ratchet at 0 outside the blocks); P4.3's `main` rename landed (`kpage` is `over:"card"` today) | the core tier on a worktree before it starts; voicebench for the two spoken names |
| **P6.2 · About** | `header` (with P5.2's depth layers if done), `inline` and its patterns (the flip M4, the Postcard), `story` (M9, the chapters' segments), `quick_facts`, `status` (H6), `actions` (M12) | moved: `card/hero.js` 39 / 5 KB, `card/hero.css` 20, `card/story.js`, `card/blocks.css:2-14, 34-40`, `card/card-base.css:35-36, 79-85`, the kinds' `KPREV` / `KOPT` (~45 lines); new: `blocks/about.js` (~300) + `blocks/about.css` (~150). Unity reference: 6 views, about 1,240 lines (`HeaderBlockView` 482 of them), `About.uss` 503 | test12c (each look by real clicks; the flip turns and reads its back; Status's ring counts what survives; Continue reading's one row; the sticky action; PT fits); reruns test9t, test10a (the page opening), the self-test's card walk | P6.1 | Unity read-only checks of the PROPOSED fields; the hero layers cut for the showcase places (P5 / call 11) |
| **P6.3 · Stories, Visit, Meta, Navigation** | `timeline` (M1, I19: the page full and its foot at the bottom), `compare_points` (H6, `axis`), `dialogue`, `wall_locator` (H5, from the wall's positions), `today_map` (place words, not raw coordinates), `related` (M1, the wall's neighbours), `practical_info` (M2, M7, the values aligned), `sources`, `nav_contents` | moved: `card/pages.js:47-48` (the page bodies), `card/blocks.css:3-4, 14-16, 27-32`, `card/card-base.css:48, 72-77`, `card/elements.js:39-41` (map, timeline), the kinds' `KPREV` (~55 lines); new: `blocks/stories.js` (~200), `blocks/visit.js` (~240), `blocks/meta.js` (~50), `blocks/navigation.js` (~70) + CSS (~200 in all). Unity reference: `Stories/` 3 views 452, `Visit/` 4 views 640, `Meta/` 92, `Navigation/` 309 | test12d (strips snap to the inset after a real swipe; the locator's marks at the POIs' wall positions within 1 px; See more / See less; the Timeline page fills, its foot at the bottom; Contents ticks after reading); **core tier** at its end | P6.1; **P4.1** (the wall's positions, the neighbours) | the full tier on a worktree of P6.2's commit |
| **P6.4 · Play and Community** | `knowledge_check` (H4: marks, explanation, Next question, Unity's `questions` list), `poll` (M2: results), `collect` (M2: Added, the stamp; decision 6), `feedback` (M2, M13: line icons, Thank you) | moved: `card/card-base.css:44-47`, `card/blocks.css:16-17, 20-25`, `card/pages.js:52`, the kinds' `KPREV` / `kqHtml` (~25 lines); new: `blocks/play.js` (~260) + `blocks/community.js` (~70) + CSS (~140). Unity reference: `Play/` 3 views 640, `Community/` 160 | test12e (answer wrong then right by real taps: the marks, the line, Next, the score, Try again; a poll's results; Collect stamps and the album counts it; Feedback's Thank you and its kept answer; Forget clears them); reruns test9t, test9w (asking during a game), test9v (the tour's end reads a card's quiz), test10n | P6.1; **the Choice component's result options approved** (§6); P4.4 if decision 6 links Collect to the album | voicebench: the quiz's Tell me and the explanation lines rendered |
| **P6.5 · Media, Guides, AR** | `gallery`, `before_after`, `hotspot_image` (H2, H1), `video`, `model_3d` (H1, M5), `panorama_360` (H1), `audio_guide` (H3), `place_in_ar` (M12; it reads the 3D Model block, MEDIA_MAP decision 3): each block a host of P5's components, with its pages and the viewer | moved: `card/elements.js:26-36, 78-88, 98-101` (~35 lines / 9 KB), `card/interactions.js` (21 / 4 KB, emptied), `card/gallery.js`, `card/pages.js:49-53, 60-62`, `card/card-base.css:37-43, 50-64`, `card/blocks.css:19, 26, 43-49`; new: `blocks/media.js` (~250), `blocks/guides.js` (~120), `blocks/ar.js` (~60) + CSS (~200). Unity reference: `Media/` 6 views + `PreviewBlockView` about 1,400, `Guides/` about 300, `Ar/`'s `PlaceInArBlockView` 111, `Media.uss` 1,193 | test12f (a tap under 10 px opens, a drag turns and never opens; pins at 48 pt open their note; the audio's two rows, its speed chip stepping `AudioSpeedRule`'s presets, its chapters; Place In AR uses the 3D Model's model; captions in dark); reruns P5's test11a / b, test8w / x (WebGL), test10a | P6.1; **P5** (stage, model, panorama, compare, gallery) | voicebench, the hero layers |
| **P6.6 · Closing** | `card/blocks.js`, `card/interactions.js` and the block rules of `card/card-base.css` / `card/blocks.css` gone or holding no block; the build refuses a literal in `src/blocks/` and a kind without `parts`; the reach test over every kind complete; the whole demo card in the matrix; docs | touched: `build.py` / `check_structure.js` (the refusals), the reach test, PROTOTYPE_STRUCTURE, README, STATE_MAP, this map, COMPONENT_MAP's reach rows | the reach test complete (core); **the full tier** | P6.2-P6.5 | -- |

**In all (guess):** 12 new modules (about 1,900 lines of JS and 750 of CSS, tokens only), 6 test files, about 45 files touched (most
of them in P6.1's rename), 6 rounds. P6.6 can fold into P6.5 if P6.5 closes small (5 rounds).

**Why families, and in this order:**
- About first: the hero and the text kinds are what every card opens with, and they need nothing but P3.
- Stories / Visit next: they need P4's wall.
- Play: it needs the Choice component's result options.
- Media last: it waits for P5.

Unity has one folder and one USS per family, so a family's round is one carry-over unit.

## 5 · Open decisions
Each is framed as "which default for this Editor option", with a recommendation.

1. **The Block Library's text kinds: one Inline kind, or Unity's five?**
   - Today B places text, quotes, steps, fun facts and people as **Inline** with patterns (the developer, 2026-10-31). Unity keeps
     five kinds (`rich_text`, `fun_fact`, `pull_quote`, `process_steps`, `person`, 19 instances in LivingRoom).
   - **Recommended: one `inline` kind** (PROPOSED key, Unity's `ComposedBlockView` with no page), its patterns named after the five
     (Text, Fun fact, Quote, Steps, Person).
   - Carrying it into Unity becomes a one-time config migration (each of the 19 becomes `inline` with its pattern), when the
     developer says so.
   - Keeping five kinds would undo a settled merge and give the Lab two ways to place a quote.
2. **Tap, for gesture blocks (3D Model, 360 Panorama, Hotspot Image, Before and After): which default?**
   - **Recommended: "Only the Open Row"** for those four, and Open its page for the others.
   - A fixed rule underneath: a tap is a press that moves under 10 px. That keeps the H1 bug from coming back under any setting.
3. **Header › Hero look: which default?**
   - Unity's default is Text only; B's is Image parallax.
   - **Recommended: Image parallax.** The full-bleed hero is the review's most immersive screen (DESIGN_REVIEW S5), and a hero
     without its picture already falls back to the plain plate (a fixed rule).
   - This is a PROPOSED change of Unity's `DefaultVariant`.
4. **Status › Look: Ring or Scale?**
   - **Recommended: Scale (the 5 steps) as the default** (H6), with the Ring kept as an option that counts what survives.
   - Compare Points uses the same scale, with a caption from `axis`.
5. **Wall Locator › Look: Strip or Neighbours?**
   - Round 23 recommended Neighbours, because the Strip's marks were drawn at made-up positions.
   - After P4 the Strip reads the wall's real positions, so its fault is gone. **Recommended: Strip stays the default** (Unity's
     too), its labels children of their marks; Neighbours stays an option.
6. **Collect: its own stamps, or the album's?**
   - W's album (call 14: on in Playful, a place found when its card opens) and B's Collect block ("stamps across points") are the
     same collection twice.
   - **Recommended: one collection (`P.found`).** Collect is the album's face on the card: "Add to my album", the stamp, "3 of 12".
   - Default: offered where the album is on, so on in Playful.
7. **Knowledge Check › After an answer: which default?**
   - **Recommended: the explanation line shown** (Unity's `explanation` field, a ✓ / ✗ mark and one line, "Not quite: it was
     Manuel I"), with a Next question button.
   - Score: None by default (B's). Try again: Off for Explorer and Expert, **On for Family** (an audience pick, not a value
     overridden per point).
8. **Pictures in dark mode: full brightness or dimmed?**
   - **Recommended: dimmed to about 90 %** by one theme token, PROPOSED `--ts-picture-dim` (an 8 % black over each picture in
     dark, 0 in light). Unity draws it with the same tint on the image.
   - It is a new token, so it needs the developer's approval (the P3 gate did not list it). The other way, a block option, would
     let one gallery glare beside a dimmed one.
9. **The block's label row (M7): which default?**
   - **Recommended: "Auto"** (the kind's visitor name, `kind_*`, as a 13 pt eyebrow) for kinds with no title of their own, and
     **None** for Header, Story and Inline.
   - "Own words" is the third option. Practical Info's Auto reads "Practical info"; round 23 suggested "Visiting", which an author
     can set as Own words.
10. **Audio Guide › Look: the hero chip?**
    - Unity offers `hero_chip` (pinned at the hero's top). B removed the hero's Listen pill so the guide button is the hero's one
      action (`card/blocks.js:209-210`).
    - **Recommended: Player bar stays the default.** Hero chip stays an option, labelled as a second action on the hero (one
      accent per view: it takes the glass style, not the accent).
11. **Timeline › Preview look: Strip or Vertical?**
    - Unity's default is Vertical; B's is Strip.
    - **Recommended: Strip on the card** (pictures make the history readable at a glance), with the page always vertical and M1's
      snap fixed. This is a PROPOSED Unity default.
    - If the developer prefers Unity's calm list, Vertical is a one-value change.

Settled by a rule, not an option:
- the strip's snap to the inset (M1);
- line icons, never emoji (M13);
- 48 pt targets (call 9);
- one accent per view (call 7, M12);
- the Open Row's arrow as its own element and still under Reduce Motion (M8);
- the flip's Reduced fade (LANG_MOTION_MAP decision 7).

## 6 · What blocks
- **P3's component options are not approved yet.** The theme gate (call 15) approved the tokens. Its page says that the 25 component
  options of COMPONENT_MAP §2.3 "need their own list". P6 builds on several of them:
  - Choice's result marks, picture and fill (H4, Poll);
  - Progress's ring, dots and segments (Status, Compare, Gallery, Story);
  - Badge's `correct` and `status` tones (Sources);
  - the `over-media` tag (every label on a picture);
  - row `tick` and `meta` (Contents);
  - Button `width: full` and `state: done` (Actions, Place In AR, Collect);
  - Chip `value` (the audio's speed).

  They block P3.2 first, and so P6.
- **The order:** P6.1 needs P3 done (and P4.3's `main` rename); P6.3 needs P4.1's wall positions; P6.4 needs P4.4's album if decision
  6 is taken; P6.5 needs P5.
- **P2.3a is moving words now.** It is moving `GA_KIND` and the Status levels' inline `T()` into the word table (LANG_MOTION_MAP
  §1.2). P6.1's rename starts from P2.3a's commit, not from `b76edf2`: re-count §2.2 then. The counts may move by a few; the places
  do not.
- **Decision 8's token** (`--ts-picture-dim`) needs the developer's approval if chosen; no other new token is needed:
  - the 48 pt hit areas reuse `--ts-touch-target`;
  - the ✓ / ✗ colours, the 5 status steps, the result fill and the video letterbox are Unity tokens already in the Lab's table.
- **The voice credits:** each round re-renders the lines whose words changed. That is a few hundred characters of Azure F0 a round
  (guess), small against its 0.5 M a month.
- **Unity, later:** decision 1's migration (19 instances), the PROPOSED keys and fields (`inline`, `one`, Story's `preview` /
  `resume`, Timeline's pictures, Knowledge Check's `score` / `retry`, Audio Guide's chapters, `tap`) and the default changes
  (decisions 3, 11) are carried into Unity only when the developer says so.
