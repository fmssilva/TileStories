# The Language and Motion Map: every path that picks a language or moves, and the two services

Version 0. **Audited at commit `86fae77`** ("Settle the voice map's decisions and brief merge P2.1 + P2.2 in the worker guide"). B's
code was read from `git archive 86fae77`, not from the working tree, where the P2.1 + P2.2 builder is changing `src/` (so
`guide/voice.js` and `agent/live-voice.js`, named below, are moving into `services/voice*.js` in that round). The frozen World Lab
(W, `_archive/_4.1.2_Prototype/lab_src`) and Unity (`TileStories/Assets`, Unity 6000.3) were read on disk, read only.

This is the same kind of map as `VOICE_MAP.md`, for the language and the motion. Merge P2.3 (`_4.2_Lab_Merge_Plan.md` §3, the P2
row: "the language and motion services") builds from it. "(guess)" marks a judgement that was not measured. File references are
`src/<path>:<line>` at `86fae77`; W's are `W js/<file>:<line>`.

**Status:** the language half is built (merge P2.3a: §3.1, §4's language and Settings rows, §5 item 1; `P.lang` is gone, the
visitor's language is `P.profile.lang`); the motion half is built too (merge P2.3b: §3.2, §4's motion rows, §5 item 2: `services/motion.js`,
test10r, test10s; `.reduce` is gone). §1 and §2 below are the audit at `86fae77`.

## 0 · Summary
- **The language is one field with no service.** `P.lang` (`core/state.js:92`, `"en"`) appears 108 times in 35 files. The
  word table is one: `D.words.tx`, about 750 keys, each `{en, pt}` (173 framework words from Unity's `CardStrings.asset`, about 580
  of the Lab's own; `core/words.js:383-386`), read by `L()` / `TXT()`. Around it:
  - **7 kinds of writer** of `P.lang` (Settings, the scope bar, the Card tab's preview language, Hello's language chip, deleting
    a language, and the Lab's tools and scenes that switch it for a moment); only the first 2 emit `profileChanged`;
  - **Forget does not reset it** (`phone/settings.js:7`);
  - **the opening language is never resolved:** `D.wall.langs.opensIn` (`card/languages.js:6`, "The phone's language when the wall
    has it") has an Editor row but no reader;
  - **two fallback chains:** `Lbase` (`core/words.js:13`: the language, the wall's fallback, then `en`, then `pt`) and `wordIn`
    (`card/blocks.js:103`: the language, then `en`, ignoring the wall's fallback); Unity has a third (`CardStrings.Find`);
  - **23 `=== "pt"` / `=== "en"` comparisons** in 13 files: 4 visible words outside the table, 9 locale picks written by hand
    (speech recognition, the AI's answer language, the device, ElevenLabs and Azure voices), 8 grammar switches, 2 in the Lab's
    voice test;
  - **18 per-language tables** (articles, prepositions, months, number words, ordinals, stop words, the demo questions), all
    `{en, pt}`: a third language added in Languages & Terms silently gets the English rules or none;
  - **no number, list or date formatting** by language (no `Intl`); the page root has no `lang` attribute.
- **Motion has one resolved switch, `reduceMotion()`, and no service.** `profileResolve` (`core/profile.js:48`) resolves the
  visitor's pick (`P.profile.motion`: phone / reduced), the phone's setting and the wall's motion level (`D.wall.theme.motion`:
  follow / reduced). Around it:
  - **95 calls in 33 files,** each deciding by itself what "reduced" means (skip, jump, a 200 ms fade, a still pose); 10 of them are
    the same `reduceMotion()?"auto":"smooth"`;
  - **two classes for one idea:** `.reduce` on the phone (`phone/shell.js:19`, 76 CSS selectors in 24 files) and the knob's
    `.ts-motion-reduced` (`core/theme.js:308`), which sets the four duration tokens to 0 s: **no CSS reads those tokens** (0 uses of
    `var(--ts-duration…)`), so the knob works only through `reduceMotion()`;
  - **one bypass:** `@media (prefers-reduced-motion)` (`core/base.css:297`) acts on the phone whatever the profile says;
  - **5 animated parts with no reduce rule** (the pin pulse, the found and haptic flashes, the typing dots, the tile-in; §2);
  - **the motion's values are literals:** 239 durations and 50 `cubic-bezier` in the CSS, 18 more in JS, 93 `@keyframes` with no
    `tween:` tag (the Unity lint's ratchet), and four named easings mapped by hand (`card/motion.js:3`).
- **W adds little for the language and three unlinked switches for the motion.** W's `D.profile.language` has no reader at all;
  its motion has `D.ds.motion` (follow / full / reduced), `D.test.reduce_motion` and `D.profile.prefs.motion`, joined in one place
  only (`W js/33_markers.js:163`). P4 ports W's wall onto this map's one service (§2.2).
- **Unity:** the language is chosen per wall (`CardLanguageRule.Shown`, `CardLocalState.Language()` per wall id) and looked up in
  `CardStrings` (wall › app › framework, then the fallback). Reduce motion is one wall bool, `CardContainerSettings.reduce_motion`,
  piped to every view as `BlockBindContext.ReduceMotion`; the visitor's own setting "will join it" (its comment). Neither reads
  the phone (no `Application.systemLanguage`, no OS reduce-motion read). Free names: `LanguageService`, `ReduceMotionRule`,
  `MotionService` (§3).
- **P2.3's size for these two services (guess):** about 50 files, of which about 25 are a mechanical rename (`.reduce` →
  `.ts-motion-reduced`), 2 new. With VOICE_MAP's P2.3 (about 8 files) that is too much for one round: decision 9 recommends a split.

## 1 · Every path that picks a language
### 1.1 · Where the language is chosen and kept
| What | Where | Today | Unity |
|---|---|---|---|
| The visitor's language | `P.lang` (`core/state.js:92`) | `"en"`, a field apart from `P.profile` (THEME_MAP §3 kept it so) | `CardLocalState.Language()` / `SetLanguage(code)`, **per wall** (`KeyPrefix + WallId + ".language"`, PlayerPrefs through `DeviceStateStore`) |
| The wall's languages | `D.wall.langs.list` `[{code, name}]` (`card/languages.js:3`) | en "English", pt "Português (Portugal)"; Add from `LANGPICK` (30 codes, `core/words.js:391`, `card/languages.js:5`, Arabic and Hebrew among them) | `CardSettings.languages` (codes only, default `{en, pt}`); the names are the `language_name_<code>` words |
| The fallback | `D.wall.langs.fallback` | `"en"`; row in Languages & Terms (`editor/words-tab.js:38`) | `CardLanguageRule.Fallback`: the first language of the list |
| The opening language | `D.wall.langs.opensIn` (`card/languages.js:6`) | `"phone"` / `"fallback"`; **its row exists, nothing reads it** (`editor/demo.js:79` says "the Lab's phone always shows the Editor's preview") | none: `CardLanguageRule.Shown` = the visitor's pick › the developer's preview › the first language; no phone language |
| The developer's preview language | the Card tab's Preview language (`editor/card-tab.js:17`, `:86`) | writes `P.lang` itself (the same field as the visitor's) | `CardSettings.preview_language`, developer-only |

**The writers of `P.lang`:**
| Writer | Where | Emits `profileChanged` |
|---|---|---|
| Settings › Language (the visitor) | `phone/settings.js:18` → `card/controls.js:146` | yes |
| The scope bar's Language | `editor/kit.js:118` | yes |
| The Card tab's Preview language | `editor/card-tab.js:86` | **no** (`renderAll` only) |
| Hello's language chip (`D.guidance.items.<hello>.langChip`) | `guidance/present.js:363`, `:390` | **no** |
| Lab-only, for a moment: the voice script, the voice test's lines, guidance's Editor, the words self-test | `guide/voice-script.js:19`, `guide/voice-test.js:3`, `guidance/editor.js:711`, `editor/selftest-texts.js:22` | no (they put it back) |
| Lab-only scenes and shots | `guidance/scenes.js:315-574` (4), `card/demo-card.js:14` | no |
| Deleting a language in the Editor | `editor/texts.js:121` (`P.lang="en"`, the fallback reset to `"en"` too) | no |

**Forget** (`phone/settings.js:7`) clears `P.vis`, `P.kqDone`, `P.guide` and `P.profile`, **not `P.lang`**.

### 1.2 · Every path, its owner and how it picks
Columns: **Reads** = where the language is read; **Bypass** = a place that decides by language outside the table and outside `P.lang`
→ fallback.

| Path | Owner module | Reads | Bypass |
|---|---|---|---|
| **The UI words** (framework and Lab) | `core/words.js` (`D.words.tx`, `TXT`, `TXH`, `L`) | `L()` → `Lbase` (`:13`): `o[P.lang]`, the wall's fallback, `en`, `pt`; the `L.answer` point lets `audiences/audiences.js:26` put an audience's own wording first (`D.words.ov`) | the `en`, then `pt` tail is written in; Unity's order ends with "any language the key has, then the key" |
| **Words outside the table, in a `P.lang` ternary** | `card/states.js:25` ("Save my answer" / "Guardar resposta"), `guidance/present.js:564`, `:582` ("GUESS" / "PALPITE"), `editor/components.js:31` (a demo screen's buttons: "Follow the king") | inline | **4 words** not editable in Languages & Terms, not in `CardStrings` |
| **Words outside the table, as inline `T()`** | `card/blocks.js:127`, `:131` (the Status levels Intact…Lost, "Level N"), `guide/game-ask.js:31` (`GA_KIND`, the block kinds' names), `agent/agent.js:75-76` (the card's features named for the model), `guidance/present.js:346-347` (`GD_SYS`, the system's camera alert: Lab-only, the phone draws its own) | `L()` | not in the table, so no owner, no edit, no coverage (guess: about 20 words) |
| **Authored content** (point names, the demo card's words, the lenses, the suggested questions, the tour's questions) | `world/markers.js`, `world/wall.js`, `world/camera-ask.js:7`, `core/content.js` (51), `audiences/lenses.js:5`, `guide/dock.js:10`, `guide/tour-end.js:22`… | `L()` | none: this is `D` content per language (Unity: `LocalizedEntry` in config.json), as it should be |
| **A block's words** (the card, the automatic tour, the quiz) | `card/blocks.js:103` (`wordIn`), `blockSays`, `kqHtml` | `wordIn(o, lang)`: `o[lang]`, then `o.en` | **a second fallback chain** that ignores `D.wall.langs.fallback` |
| **A point's name in a sentence** | `core/words.js:403-409` (`NAME_ART`, `NAME_JOIN`, `nameMid`, `nameJoin`, `nameIn`) | the `lang` argument or `P.lang` | grammar per language (`en` / `pt`); any other language gets English's articles (`NAME_ART[lang]||NAME_ART.en`) |
| **The automatic tour's sentences** | `guide/autotour.js` | `lang` argument | **9 grammar tables** (`AT_LOWER`, `AT_LEAD`, `AT_PART`, `AT_DAY`, `AT_PREP`, `AT_MEDIUM`, `AT_MONTHS`, `AT_NUMW`, `AT_REF`, `:58-120`) and **6 comparisons** (`:73`, `:95` the list's comma, `:124`, `:185`, `:262`, `:353`); `(AT_X[lang]||AT_X.en)` falls to English's patterns |
| **The tour's end: the questions picked from the card** | `guide/tour-end.js:76`, `:92` | `lang` | `TE_QW`, `TE_PREP` and a regex per language |
| **The guidance's ordinals, stop words, language names** | `guidance/scheduler.js:321` (`GD_ORD`), `guidance/catalog.js:465` (`GD_LANG_NAME`), `:665` (`GD_WORD_STOP`) | `lang` | per-language tables |
| **Ask during a game: tries and the demo question** | `guide/game-ask.js:314` (`GA_TRY`), `:347-348` (`GA_DEMO_Q`, `P.lang==="pt"?"pt":"en"`) | `P.lang` | a table and a comparison (`GA_DEMO_Q` is Lab-only, the row's demo) |
| **Captions, the read-along, the teleprompter** | `guide/tour.js`, `guide/readalong.js`, `guide/teleprompter.js` | the line's text, already in `P.lang` | none |
| **The voice lines** | `guide/voice.js` → `services/voice.js` (P2.1), `services/voice-coverage.js` (P2.2) | the line is keyed by `FNV-1a(lang|text)` | the device voice's locale (`voice.js:49`, `"pt-PT"` / `"en-GB"`), ElevenLabs' and Azure's voice per language (`:43`, `:85`): **3 comparisons**, P2.1 moves them into `guideVoiceFor` |
| **Speech recognition** (Ask by voice, the dock's hold-to-talk) | `guide/tour.js:141`, `guide/dock.js:230` | `P.lang` | `P.lang==="pt"?"pt-PT":"en-GB"` twice: any other language is heard as English |
| **The AI's answer language** | `agent/agent.js:72`, `:92`, `guide/ask.js:27`, `world/camera-ask.js:29` | `P.lang` | four comparisons: the prompt asks for "European Portuguese" or English; any other language gets English |
| **Numbers** | the speed chip (`guide/controls.js:56`, `spd(v)+"×"`), "{0} min" (`reading_minutes`), the quiz's scores, years | `fmt()` (`core/words.js:393`) | **no number formatting:** "1.5×" in Portuguese (it writes "1,5×"); no `Intl` anywhere |
| **Lists** | `guide/autotour.js:95` ("A, B and C": the serial comma only in English) | `lang` | hand-made; `Intl.ListFormat` does it per language |
| **Dates** | authored dates are read, not written: `AT_MONTHS`, `AT_DAY` (`guide/autotour.js:71`, `:117`); the seasons use today's date (`guidance/catalog.js:210`) | `lang` | none shown to the visitor (no formatted date); the reading is grammar (above) |
| **The page's language** | `page/head.html`, `page/page.html` | -- | **no `lang` attribute** on the page or the phone: a screen reader reads Portuguese with an English voice (W hard-codes `<html lang="en">`) |
| **Right-to-left** | -- | -- | Arabic and Hebrew can be added (`card/languages.js:5`) but nothing sets `dir="rtl"` |

### 1.3 · W and Unity
- **W:** `D.profile.language` (`W js/34_profiles.js:16`), written by Settings › Look and reading (`:256`) and the onboarding's
  language quick icon (`:186`, shown when `D.app.onboarding.ask_language`), **read by nothing**: every visible word is English. Nothing
  to port but the onboarding's "Language icon" row (`W js/24_tab_app.js:477`), which P4 brings with W's onboarding.
- **Unity:** `CardLanguageRule` (`Choices`, `Fallback`, `Shown`), `CardContextBuilder.Languages` (sets `context.Language` and
  `FallbackLanguage`), `CardStrings` (`Keys`, `Find`), `CardStringTable` (rows `{key, where, text: LocalizedEntry[]}`),
  `CardStringSources` (an app registers its tables), `BlockFieldReader` and `CardGlossary` (the field and glossary lookups with the
  fallback), `CardVisitorSettingsView` (the Language group, shown with 2 or more languages; `LanguagePicked`). Numbers use
  `CultureInfo.InvariantCulture`; `ElementStyle` asks `CultureInfo.GetCultureInfo(language)` only for small capitals. **No phone
  language** (`Application.systemLanguage` is never read) and no voice language setting.

## 2 · Every path that moves
### 2.1 · How Reduce Motion is resolved today
- **The one rule** (`core/profile.js:48`): reduced when the wall's motion level (or the look's or the audience's pick of the `motion`
  knob) is `reduced`, or the visitor picked Reduced, or the visitor's pick is Phone and the phone asks for it
  (`matchMedia("(prefers-reduced-motion: reduce)")`, `:53`). There is no "always full" (THEME_MAP §3: the phone's setting always
  wins; W's `full` dropped).
- **Its readers:** `reduceMotion()` (`:61`), 95 calls in 33 files, and the class `.reduce` on the phone (`phone/shell.js:19`).
- **The knob's class** `ts-motion-follow` / `ts-motion-reduced` (`core/theme.js:274-281`, `:308`) carries the knob's pick only
  (never the visitor's or the phone's), and its tokens (`--ts-duration*` at 0 s) are read by no CSS.
- **The bypass:** `core/base.css:297` `@media (prefers-reduced-motion:reduce){.mv{…}}` stills the card's entrances by the browser's
  setting, whatever the profile says (the scope bar's Phone cannot be previewed as "off" on a computer set to reduce).
- **The phone's setting cannot be previewed:** the Lab reads the computer's own setting; there is no Lab switch for "the phone asks
  for reduced" (the same for the phone's language, §1.1).

### 2.2 · Every path, its owner, how it reads Reduce Motion, and what it should do
Columns: **Today** = what it does when `reduceMotion()` is true; **Reduced** = what "Reduced" (the visitor's pick, or Phone with
the phone asking) should do; **Wall: Reduced** = the author's level for everyone. Where the two last are the same, the cell says
"same". The families are the motion service's (§3.2, `motionOf(family)`); the Unity column names the existing rule that does the
same.

**Built (P2.3b):** every path below asks `motionOf(<its kind>)` and does what the Reduced column says (a transition's fade is Under
Reduce Motion's, Fades or Cuts); the five parts with no rule have theirs, and so do two the audit missed (the open row's nudging arrow,
the dock's light shapes, whose rule lost to their own selector); Calm stops every ambient loop (the mascot's idle included).

| Path | Owner | Family | Today | Reduced (and Wall: Reduced, the same) | Unity rule |
|---|---|---|---|---|---|
| A block's entrance (Rise, Slide In, Pop, Tilt In, Wipe, by words, by letters) | `card/motion.js`, `card/sections.js:30` (`rv`), `D.blocks.motions` (`core/state.js:20-37`) | entrance | no class, so it is there at once; the `.mv` media rule (`core/base.css:206`, `:297`) | **appear:** shown at once, or a short fade (decision 7) | `ElementMotionRule.Reduced.Still`, `Enters` |
| A carousel's turn (Swipe, Cube, Card Deck, Flip, Cross-fade, Zoom Through) | `card/motion.js:31-42` | transition | the next slide shown at once (`:33`) | **fade** or cut (decision 7) | `ElementMotion` (CarouselElement's `glides`) |
| Motion with the scroll (Parallax, Slow Zoom, Grow In) and the hero's crop pan | `card/motion.js:21`, `card/hero.css:20` | scroll effect | none (`:21` resets the transform) | **off** | `ElementMotionRule.ParallaxOffset`, `HeroMotionRule.Parallax(…, reduceMotion)` |
| A picture moving by itself (Slow Zoom, Pan), the hero's pan and zoom | `card/motion.js:50`, `:53`, `card/blocks.js:190` (`hm-none`), `card/elements.css:27` | ambient loop | none | **off** (the picture still) | `HeroMotionRule.Moves`, `ElementMotionRule.MovesByItself` |
| Emphasis (Shine, Pulse, Float), the floating pin | `core/base.css:181`, `:198`, `card/sections.js:61` | ambient loop | off | **off** | `OpenRowMotionRule.Effective` → plain |
| The tap's feel: a picture tilting under the finger | `card/interactions.js:8` | follow the finger | off | **off** | -- (guess: none in Unity yet) |
| The card's page opening (zoom from the preview) and its way back | `card/page-open.js:27-52` | transition | a 200 ms fade | **fade** (decision 7) | `CardPagerView` (duration 0) |
| The sheet's stops, the grabber's nudge | `phone/sheet.js`, `phone/grabber.js:15` | travel / cue | the stops: (guess) a CSS transition kept; the nudge: no check of its own, its cue item decides (`card/hints.js:33`, `reduce:"skip"`) | the stop **jumps**; the nudge is a cue (below) | `CardChromeView` (`InstantClass`) |
| Jump to a section, Contents, a search hit, the Editor's focus on the phone | `card/contents.js:8`, `card/controls.js:152`, `phone/shell.js:29`, `guide/ask.js:15`, `editor/focus.js:14` | scroll to | `behavior:"auto"` (instant) | **instant** | `NavScrollRule.IsInstant` |
| The Locate button floating | `card/locate.js:6` | ambient loop | no float | **off** | `LocateFabRule.Floats(…, reduceMotion)` |
| The card's cues (hints: the grabber's nudge, Locate's label, the nav bar's ring…) | `card/hints.js:33`, `card/hints.css:5` | cue | per item: `reduce:"skip"` skipped, else it **holds** (merge plan call 25 G17, the motion table's `cue` row: still at full strength for its reading time, then a fade; never a loop, never a 0.2 s flash) | **as the item says** (its Under Reduce Motion field, already an Editor row) | -- |
| The pin pulse, the found flash, the haptic flash | `phone/sheet.css:6`, `:9-10`, `:24-25` | ambient loop / feedback | **nothing: they still move** | the pulse **off**; the flashes a fade | -- |
| The Ask about the view's typing dots | `world/camera-ask.css:15` | ambient loop | **nothing: they still move** | **off** (static dots) | -- |
| The tile-in of the card's controls | `card/controls.css:22-23` | entrance | **nothing** | **appear** | -- |
| The states (loading, done, the scan line, the tiles) | `card/states.css:58-59` | ambient loop | stopped, placed at rest | same | -- |
| **The guide:** the tour's own scroll (`tourScroll`) | `guide/tour-scroll.js:19-26` | scroll to | instant, a short opacity cue | **instant** | -- |
| The read-along's comet and the highlight's glide | `guide/highlight.js:35`, `guide/readalong.js:21` | follow the voice | the highlight steps word by word, no glide | **steps** | -- |
| The teleprompter's lines rising, in and out | `guide/teleprompter.js:34-46` | transition | no rise, a fade | **fade** | -- |
| The dock's morphs (Compact ⇄ Mini, the ✦ into the dock), the bars | `guide/dock.js:82`, `:191-200` | transition | a 200 ms fade | **fade** | -- |
| The focus: the spotlight, the zoom to a spot | `guide/focus.js:27`, `:66` | travel | a fade, no zoom travel | **fade** | -- |
| The mascot's move to the told line, once the tour's scroll lands (it holds while the words scroll; a move begun just before a scroll stops where it is as the scroll starts; call 27) | `guide/dock.js` (`azuPlace`), `guide/focus.css` | travel | a cut: it is at its place at once | **cut** | `MascotService.PlaceBesideTold` on `TourScroller.Landed`, no tween under `ReduceMotionRule.Reduced` |
| The visitor's hand (taps, drags, swipes), its trail | `guide/demo-hand.js:54`, `:62`, `:84` | hand | no hand: the action happens | **no hand** (the result shown; the caption says what was done) | -- |
| The tour's end: its scroll and ring | `guide/tour-end.js:64`, `:186` | scroll to | instant, the ring at once | **instant** | -- |
| Ask during a game: Show me | `guide/game-ask.js:213`, `:266` | scroll to | instant | **instant** | -- |
| The hero's teaser (pictures turning during the intro) | `guide/tour.js:107-108` | ambient loop | off | **off** | -- |
| The guidance's tips: bubble, ring, pointer, Azu's hop beside a marker | `guidance/present.js` (29 calls), `guidance/present.css:64`, `:94` | travel / feedback | no hop, no pointer travel, appear | **appear** | -- |
| The games' timers (the breather's bar, a pip) | `guidance/present.css:240`, `:315` | progress | the bar drains (a plain drain), the pip still | **kept** (it tells time, it is not decoration) | -- |
| The hero's Start "tap me" glow | `guide/hero-start.css` (4 rules) | ambient loop | the glow alone, no pulse | **glow, no pulse** | -- |
| **The mascot:** moods, entrance, lip shapes, the still's bob and hop | `mascot/face.js`, `mascot/play.js`, `guide/person.js:36`, `guide/tour.js:119` (`still`) | mascot | still pose | **still** | -- |
| The tour on the wall's spotlight (round P9.1): the wall outside the told place dimmed, faded in | `world/world-tour.js` (`world.told`: `motionOf("transition")`), `world/world.js` (`worldTourSpot`) | transition | -- | at once | EffectDirector's tour state |
| A step's world use (round P9.1: the ships at the quay) | `world/step-onwall.js` → `world/wall-life.js` (`lifeFire`; the look's forms through `effectResolve`) | wall life (the look's own) | its Calm form (slower) | **still** (the ship standing at the quay for its moment) | the use's prefab (Animator / Spline Animate) |
| A scene on the wall (round P9.1: the earthquake) | `world/wall-scene.js` (`scenePlan`: the form full / calm / reduced) | scene (its own forms, declared part by part; a build check) | four stills cross-faded (1.5 s), the sound low, no haptics | the same stills with 0.2 s fades or cuts (`D.app.motion.reduced`), no haptics unless chosen | WallScene's tracks, each with its EffectDefinition forms |
| The flip card's tile (round P9.1) | `world/world-stage.js`, `world/world-tour.css` (`.wt-flip`: the turn as the front narrows to its hinge and the back opens; `wtGlow`) | feedback (the turn, the visitor's own tap), ambient loop (the glow) | the turn plays; no glow | no turn: the back fades in beside the tile; no glow | a hinged quad (Animator), the glow a sprite |
| The tour on the wall (round P9.0): the balloon's spring along the wall, Azu's hop onto the ledge, the balloon's size change | `world/world-tour.js` (`wtUpdate`, `motionOf("travel")`), `mascot/walk.js` (`azWallStand`), `world/world-tour.css` (`wtFade`) | travel, transition | -- | travel **jumps**: the balloon at its new place at once with the 0.2 s fade (`--ts-duration-spring` 0.2 s under Reduced), Azu appears on the ledge (no hop); Fun's overshoot only while transitions play | `BalloonLeashRule` (the spring's closed form; Reduced: no glide), `ReduceMotionRule.Reduced` |
| The 3D mascot (idle, blink, walk to a point) | `mascot/azu3d.js:41`, `mascot/walk.js` | mascot / 3D | the idle frozen; the walk jumps to the point | **still**; travel **jumps** | (guess: the GuideCharacter scaffold, `UI/World/GuideCharacter/`) |
| The tour's mascot at Full (a change of place) and an Expression gesture's growth (1.25, Calm 1.1) | `guide/dock.js` (`azuTopTo`), `mascot/expression.js` (`expGrowOf`), `mascot/azu3d.js` (stance) | travel / mascot | the move a fade out and in; no growth | **fade**; **no growth** | -- |
| The mouth | `mascot/mouth.js:12` (`mouthHeld`) | mascot | the mouth rests | same | -- |
| The mascot's gestures (look at, lean, point, wave, think) | `mascot/gestures.js` (the records), `mascot/director.js` (`gestureMay` through `effectResolve`) | mascot | each record's Calm form (the look 20° / 15°, the lean 8°); Reduce Motion its still: the look and the lean set at once with no follow, a clip at its first pose | **still** | AzuGesture, AzuDirector (P8.0) |
| The ladder's rungs (remind, come closer, knock) and the knock's ripple | `mascot/gestures.js` (Attention), `mascot/attention.js`, `mascot/azu3d.js` (the growth: the canvas' scale, at most 1.25; each knock a short push), `mascot/attention.css` (`.azknock`) | mascot | Calm: Come closer 8° and 1.1, the knock's clip 0.6 and 1.1; Reduce Motion: poses only, no growth, the knock's haptic kept and its ripple fading without growing | **still** | AzuGesture, RequestRunner, the RawImage's scale, an Image tweened (P8.3) |
| The idle variety (weight shift, look around) | `mascot/idle.js`, `mascot/azu3d.js` | mascot | none at the motion level Calm, none under Reduce Motion, none when the mascot is Calm; Fun only | **none** | AzuIdle (P8.3) |
| The mascot's liveliness (calm / lively) | `guide/mascot-profile.js`, `audiences.<a>.mascotLife` | amount, not reduce | -- | Reduced overrides it: **still** | -- |
| **The onboarding pages** | `audiences/audiences.css:20` | entrance | none | **appear** | -- |
| **Not app motion:** the Editor's scrolls (`editor/accordion.js:34`, `editor/shell.js:126`) | Editor | -- | ignores Reduce Motion | **as is (LAB)** | -- |
| **W, ported in P4:** Wall Life (repaint, flat, hinged, agent, particles, guest) | `W js/08_wall_life.js:15-23` | ambient loop | `D.life.settings.reduce_motion_state` static / hidden, per row `c.reduce` | **as the row says** (its option stays: what "reduced" means for a living tile) | -- |
| W: the regions' intro, idle and focus presets | `W js/05_render_regions.js:127-135`, `W js/06_render_wall.js:21` | entrance / ambient / travel | intro becomes a 0.3 s fade, focus at once | intro **fade**, idle **off**, focus **jumps** | (guess: `World/`) |
| W: the marker effects (pulse, halo, ripple, beacon) | `W js/33_markers.js:95`, `:208-215` (`reducedMotionWall`) | ambient loop | frozen | **off** | `MarkerVisualSettings` (guess) |
| W: parallax, the sticker celebration, the toasts | `W js/36_kids_flows.js:34`, `W css/kids_50_flows.css:229-231`, `W js/30_tap.js:261` | scroll effect / feedback | parallax off; the celebration a 120 ms fade; toasts unchanged | parallax **off**, celebration **fade**, toasts kept | -- |
| W: a video's loop | `W js/02_media.js:35` | ambient loop | plays | **its poster** (Unity already does this) | `HeaderBlockView` (`_reduceMotion`: the poster) |
| P5: 3D media (a model's auto-spin) | -- (P5) | 3D | -- | **no auto-spin**, orbit by hand kept | `HeaderBlockView` (Model3D auto-spin off) |

**The pattern:** the 95 calls do one of five things: skip a movement, jump to its end (an instant scroll, a travel), swap it for a
short fade, still a pose, or stop a loop; 10 of them are the same scroll ternary (counted). How many do each was not counted. Each
module wrote its own. The service gives them one vocabulary (§3.2).

### 2.3 · The motion's values
| What | Where | Today | Unity |
|---|---|---|---|
| Durations | the theme's tokens (`core/theme.js`): `--ts-duration` 0.22 s (Unity's), `--ts-duration-fast` 0.12, `-slow` 0.36, `-slower` 0.5, `-fade` 0.2, `-pulse` 1.8, `-drift` 26, `-long` 1.1 (call 26: the glint, the mascot's walk, the demo finger) | the guide's guidance (`guidance/present.*`, the demo swipe) and the page's opening and closing (`card/page-open.js`'s `poMs()`) on them (P3.4b2); the mascot's moves (its walk slower + emphasis / in-out, its turn slow, a mood's change fade / duration, the peek's rise, the entrance, the prop's entrance and pulse, the bubble) and the wall's markers (the pin's pulse, found by Locate `-long`) on them (P3.4b3); no duration literal is left outside a region (the theme's ratchet fails the build on one) | `ThemeTokenSet.durations`; `Theme.default.uss` has only `--ts-duration: 0.22s` |
| The mascot's reactions | art, not theme motion (call 26): one home, `mascot/reactions.css`'s DATA region: the blink 0.09 s; a poke's giggle 0.8 s in-out, spin 0.8 s, jump 0.7 s (the walker's arrival too), wink and blush (still); a tickle's laugh 0.2 s ×6; the fall 1.7 s; eating 0.25 s ×6, drinking 1.5 s, the prop used 1.5 s, the water drained 1.3 s; the game's flinch 0.5 s and shake 0.6 s; each rule names the 3D Azu's live canvas and the still, so both play the same names; Reduce Motion: no reaction moves | done (P3.4b3; `tests/test11j` [reactions]) | a Rive state each (its keyframes, length and curve) |
| Easings | `--ts-ease` ease-out-cubic (Unity's), `--ts-ease-emphasis` ease-out-back (PROPOSED) (`core/theme.js:37`) | 0 CSS uses; 50 `cubic-bezier` in the CSS, 18 in JS; `easeCss` maps out / inout / overshoot / spring to four curves (`card/motion.js:3`) | `ThemeTokenSet.easings` (`EasingMode`: `EaseOutCubic`, `EaseInOutCubic`, `EaseOutBack`…); only `--ts-ease: ease-out-cubic` |
| The motion level (the author's) | `D.wall.theme.motion` follow / reduced (`core/theme.js:286`), App › Depth and motion › Motion level (`editor/app-tab.js:85-86`) | done (P1b.2) | the bool `CardContainerSettings.reduce_motion` ("motion the visitor did not ask for": a video loop shows its poster); the ThemeAsset's tooltip plans a `motion level` knob (`ThemeAsset.cs:28`) |
| The motion style | standard / expressive, per audience and look (THEME_MAP §3) | **no reader** (P3) | none (guess: a knob option) |
| The Unity lint | `tools/unity_lint_ratchet.json` | 93 `@keyframes` untagged, 43 `cubic-bezier`, 83 `transform: translate` | USS has no keyframes: each needs a `tween:` tag naming its Unity tween |

## 3 · The two services
**Owner module:** the Services layer (`_4.2_Lab_Merge_Plan.md` §2), `src/services/`, beside `services/voice.js` (P2.1).

| File | What it holds | Made from |
|---|---|---|
| `services/language.js` | the resolver, the one writer, the word lookup with one fallback chain, locales, number and list formatting, the grammar packs' registry | `core/words.js` (`L`, `Lbase`, `TXT`'s lookup; the tables stay in `core/words.js`), `card/blocks.js:103` (`wordIn`), the 9 locale comparisons |
| `services/motion.js` | the Reduce Motion rule, the families and what each does under it, durations and easings by name, the scroll behaviour | `core/profile.js:48` (the rule's line), `card/motion.js:3` (`easeCss`), the 10 scroll ternaries |

### 3.1 · The language service (done, P2.3a: `services/language.js`, test10o, test10p)
**The visitor's part:** `P.profile.lang` (decision 1), so the scope bar, Settings, Hello's chip and Forget go through `setProfile`
like every other choice, and one `profileChanged("lang")` follows each change. `P.lang` goes, with no alias.

**The authored part, `D.wall.langs`** (unchanged keys, one new field):
```
D.wall.langs = {
  list:    [{code:"en", name:"English", locale:"en-GB"}, {code:"pt", name:"Português (Portugal)", locale:"pt-PT"}],
                                         // locale (new): the BCP-47 tag for the voices, speech recognition, the AI and numbers;
                                         // filled from LANGPICK when a language is added, editable
  fallback: "en",
  opensIn:  "phone",                     // "phone": the phone's language when the wall has it | "fallback"   (now read)
  near:     "use"                        // a phone in the same language, another region (pt-BR, the wall pt-PT): "use" | "fallback"  (new, decision 2)
}
D.app.settings.language = true           // the visitor may change the language (App tab › Settings, W's shape; decision 6)
```

**The resolver `langResolve(pick, langs, env)`.** Pure (no DOM), so a Node test runs it, like `guideVoiceFor`.
- **env:** `{ phone: "pt-BR" }` (the phone's language; the Lab's preview bar can set it, §4).
- **It returns** `{ lang, locale, fallback, why }`, `why` one of `"picked"`, `"phone"`, `"phone, another region"`, `"fallback"`.
- **Its rules:**
  1. The visitor's pick, when the wall offers it.
  2. Else, with `opensIn: "phone"`: the phone's language when the wall has that exact locale or code; with `near: "use"`, the same
     language in another region (pt-BR → pt).
  3. Else the fallback; else the first language.

**The API** (Lab names; the Unity column in §3.3):
- **Reading:** `langNow()` (`{lang, locale, why}`; every `P.lang` read becomes `langNow().lang`), `langLocale(code)`, `langsOffered()`
  (each with its readiness, §4).
- **Writing:** `setProfile("lang", code)` (the one writer, from `core/profile.js`); `withLang(code, fn)` for the Lab's tools that
  render in another language for a moment (the voice script, the self-test, guidance's Editor), which puts the language back even
  on an error and emits nothing.
- **Words:** `wordFor(o, lang, key, aud)`: the word's one cell, or nothing (calls 37 b, 41 a: an empty word shows the visitor nothing;
  Language and Audience are dimensions like the others, so no other language or audience stands in). The cell is `core/scope.js`'s
  `scopeWordCell`: a content word (kind `words`, merge P3.5b5) is a cell table keyed by its language and audience (`"pt|fun"`), an
  interface word (kind `ui`, the word table) by its language (`{en, pt}`); no key of the word is looked at but that cell's. **The
  tips' words** (merge P3.5b7) are content words in the table: every word a guidance item owns (its Says and their variants, a returning
  visit's line, its chips; declared one by one by `guidance/catalog.js`, a declaration naming the word in full winning over the table's
  `ui`) holds four cells, so a tip's line for Fun is its word's `|fun` cells (the old "line per audience", `saysAud`, and its "+ Expert /
  + Fun" buttons are gone) and `TXT(k)` reads the visitor's audience; the guidance's shared words (Overall's, a group's: Fewer like this?,
  Show less, the Settings rows) stay `ui`. The voice registry lists each audience's cells (`R.auds`). The
  audience is the visitor's (`audienceNow`, cheap: `core/profile.js` `profileAudience`). A blank text or an empty list is empty (a list
  comes back as `[]`); no entry at all gives the key, so the gap shows. `L()`, `TXT()` and `wordIn` (`card/blocks.js`, no `o.en`) call
  it, so the tour from the card, the voice's registry and the games read the visitor's audience too. Unity: `CardStrings.Get` and the
  content table by locale and audience, the fallback chain off for an entry that exists (PROPOSED).
- **The word box (the Editor, merge P3.5b4, `editor/kit.js` `kWords`):** a word is ONE box in the scope bar's language (the bar's
  Language tab) and, for a content word, the bar's Audience (merge P3.5b5: on Fun · PT it shows and edits the `pt|fun` cell); its
  module's listener writes that cell only through `kWordSet` (call 35), and when the edit ends "Filling an empty field" (For everyone)
  copies the text into the other audiences' empty cells of the same language (never another language, never a cell with words). Under it, read only and
  muted, the same word in the other language (the fallback, or the first other language when the bar is on the fallback; "Portuguese
  is empty" when it has none): 0 · Editor tools › **The other language under a word** (Shown, the default / Hidden; `ui.wordOther`). An
  empty box shows the visitor nothing: its row carries the passive ⚠ ("Empty for PT: the visitor sees nothing here.") and the bar's
  "⚠ n empty" counts it (`wordsEmptyAll`: the wall's words of the Texts check's list, `locRefs`), each a link to its row with the bar on
  that language. A word's kind: required (⚠ when empty), optional (Tell me more, After the gesture, a hint, a term's definition, Don't
  say it!'s word: ⚠ only while another language has it) or inherit (the Open Row words: an empty box shows the block's own words).
  Every word of the Editor is drawn by it (`data-kw`, written only there); the one table that compares the languages on purpose stays:
  the Texts check (Languages & Terms › 8.3, the translators' list: a content word a row per audience, its filter Empty, and Draft with
  AI for one audience's row). 3.3.9's audience words are gone (merge P3.5b5): the bar's Audience replaces them. A cell drafted with AI
  carries a passive mark on its box, "AI draft · to review" and its flags, until Still right. The bar's "⚠ n empty" counts every empty
  word cell (every language, every audience for a content word: one list, `locRefs`). Unity: one TextField on the bar's language and
  audience's entry of the LocalizedString, a muted Label under it.
- **Formatting:** `fmtNum(n, {decimals})` and `fmtList(items)`, by the locale (`Intl.NumberFormat`, `Intl.ListFormat`); `fmt()` keeps
  filling slots.
- **Grammar packs:** `langPack(part, lang)` reads what each owner registered (`pipe("lang.packs", …)`: `core/words.js`'s
  `NAME_ART` / `NAME_JOIN`, `guide/autotour.js`'s 9 `AT_*` tables, `guide/tour-end.js`'s `TE_*`, `guidance/scheduler.js`'s `GD_ORD`,
  `guidance/catalog.js`'s `GD_WORD_STOP`). A language with no pack gets **no** pack (the plain form: the name as written, the list
  with commas), never English's (decision 3). `langPackMissing(code)` lists what is missing, for the Editor.
- **The page:** the phone's root carries `lang="<locale>"` (and `dir`, decision 5).
- **Events:** it listens to `configChanged` (`D.wall.langs.*`) and `profileChanged` (`lang`); the `profileChanged("lang")` it
  causes is the only event (no new one).

**The callers that move onto it:**
- the 4 UI words in ternaries and the ~20 inline `T()` UI words (§1.2) → `D.words.tx` with their owners (they then show in
  Languages & Terms and in `CardStrings` when carried to Unity);
- the 9 locale comparisons → `langLocale()`: speech recognition (`guide/tour.js:141`, `guide/dock.js:230`), the AI's answer language
  (`agent/agent.js:72`, `:92`, `guide/ask.js:27`, `world/camera-ask.js:29`: "Answer in <the language's name, its locale>"), the
  device voice (`services/voice.js`'s `voicesFor`, P2.1);
- the grammar comparisons → `langPack()` (`guide/autotour.js`, `guide/tour-end.js:92`, `core/words.js:403-409`);
- the numbers → `fmtNum()` (the speed chip, the minutes, the scores), the list → `fmtList()`;
- the writers → `setProfile("lang")` (Settings, the bar, Hello's chip, the Card tab's preview row: decision 8) and `withLang()` (the
  Lab's tools); Forget clears it with the profile.

### 3.2 · The motion service (done, P2.3b: `services/motion.js`, test10r, test10s)
**No new `D` / `P` field for the switch:** `P.profile.motion` (phone / reduced) and `D.wall.theme.motion` (the knob) stay
(THEME_MAP §3). New:
```
D.wall.theme.motion = "follow"            // follow | calm | reduced   (calm: new, decision 6; the knob's options)
D.app.motion = { reduced: "fade" }        // what Reduced does to a transition: "fade" (0.2 s) | "cut"   (decision 7)
```
Lab-only: `LAB.phone = { reduce: null, lang: null }` (null = this computer's own), the preview bar's stand-in for the phone (§4).

**The rule `reduceMotionFor(prof, level, phoneReduce)`.** Pure; `profileResolve` calls it (the one resolution stays in
`core/profile.js`, the rule's home is the service):
1. The level `reduced` (the wall's, or a look's or an audience's pick of the knob): reduced for every visitor.
2. The visitor's Reduced: reduced.
3. The visitor's Phone: what the phone asks.
It returns `{ reduce, calm, why }` (`why`: `"the wall"`, `"the visitor"`, `"the phone"`, or `""`). `calm` is the level `calm`: no
loop the visitor did not start (Unity's `reduce_motion` today), the rest moves.

**The API:**
- **Reading:** `reduceMotion()` (kept, its 95 callers unchanged), `motionCalm()`, `motionNow()` (`{reduce, calm, why}`, for the
  Editor's notes and the tests).
- **The kinds:** `motionOf(kind)` → `"play"`, `"fade"`, `"cut"`, `"still"` or `"off"`, from one table (`MOTION_KINDS`, §2.2's column;
  a jump is a cut; a cue the item marks Skip is skipped when its kind does not play), the kinds: `entrance`, `transition`, `travel`,
  `scroll to`, `scroll effect`, `ambient loop`, `video`, `3D auto-spin`, `follow the voice`, `follow the finger`, `hand`, `cue`,
  `feedback`, `progress`, `mascot` (P4.0's effect resolver reads the same names, merge plan call 18). A module asks
  `motionOf("ambient loop")!=="play"` instead of deciding by itself; under Calm only `ambient loop`, `video` and `3D auto-spin` stop (the
  mascot's idle is its ambient loop: it stops, the mascot still talks and walks); under Reduced `entrance`, `transition`, `travel` and
  `feedback` take Under Reduce Motion's fade or cut. An unknown kind is an error.
- **Scrolling:** `scrollBehavior()` → `"auto"` / `"smooth"` (the 10 ternaries).
- **Values:** `motionMs(name)` (`"fast"`, `"base"`, `"slow"`, `"slower"`, `"fade"`: the duration tokens, as ms) and
  `motionEase(name)` (Unity's `EasingMode` names → a CSS curve: `out-cubic`, `in-out-cubic`, `out-back`, `linear`; `easeCss` goes,
  `overshoot` and `spring` both become `out-back`, guess: UI Toolkit has no spring).
- **The class:** the phone and every Editor preview carry `ts-motion-<resolved>` (`reduced`, `calm` or `follow`) from the resolved
  value, as `ts-mode-dark` is; the 76 `.reduce` selectors become `.ts-motion-reduced` (no alias); `.reduce` and the
  `prefers-reduced-motion` media rule go. The knob's 0 s duration tokens then reach the CSS that uses them.
- **Events:** none new: it follows `profileChanged` and `configChanged` as the theme does.

**The gaps it closes:** the five parts with no reduce rule (§2.2: the pin pulse, the found and haptic flashes, the typing dots, the
tile-in) get theirs; the media-rule bypass goes. **Not in P2.3:** moving the 239 duration literals and 68 curves onto the tokens is
P3's ratchet (the components); P2.3 adds them to `tools/theme_ratchet.py`'s count so that it can only go down (decision 9).

### 3.3 · The Unity names
Checked against the declarations under `TileStories/Assets` (class, struct, enum, interface): every "new" name below is free.

| Lab part | Unity home | Exists? |
|---|---|---|
| `langResolve` | `CardLanguageRule.Shown`, given the phone's language and `opens_in` (proposed parameters) | **exists** (`Runtime/Blocks/CardLanguageRule.cs`); extend it, no second rule |
| `setProfile("lang")`, `langNow()` | `LanguageService` (plain C#: the language now, `LanguageChanged`), over `CardLocalState.Language()` | `LanguageService`: free; `CardLocalState`: exists, **per wall** (decision 1) |
| `wordFor` | `CardStrings.Find` with `CardStringSources` | exists |
| `D.wall.langs.list[].locale`, `opensIn`, `near` | `CardSettings.languages` (codes only today) + proposed `language_locales`, `opens_in`, `near_region` | proposed (guess on the field names) |
| the phone's language | `Application.systemLanguage` (no region: `SystemLanguage.Portuguese`) | Unity API; pt-PT vs pt-BR needs the platform's locale (guess: `CultureInfo.CurrentUICulture` on device, or a small native read) |
| `langPack` | a per-language rules table where `CardStrings.Format` fills the name slots (`core/words.js`'s comment) | not yet (guess: `LanguagePack`, free) |
| `fmtNum` | `CultureInfo.GetCultureInfo(locale)` in place of `InvariantCulture` for what the visitor reads | the API exists; `AudioSpeedRule.Label` uses Invariant today |
| `reduceMotionFor` | `ReduceMotionRule.Reduced(string visitorChoice, string level, bool phoneReduce)`, in `ThemeModeRule.Shown`'s shape (static, pure) | free (`ElementMotionRule`, `HeroMotionRule`, `OpenRowMotionRule` exist: different names) |
| `reduceMotion()` | `BlockBindContext.ReduceMotion`, set by `CardContextBuilder` | exists (today from the wall's bool only) |
| `motionNow()`, the class | `MotionService` (plain C#: resolves once per change, sets the context and the root's class) | free |
| `D.wall.theme.motion` | the ThemeAsset knob `motion` (follow / calm / reduced) | **planned** (`ThemeAsset.cs:28`'s tooltip); the bool `CardContainerSettings.reduce_motion` = Calm today (decision 6) |
| `P.profile.motion` | the visitor's profile (PlayerPrefs, through `DeviceStateStore.App`, guess) | not yet |
| the phone's Reduce Motion | a platform read (iOS `UIAccessibility.isReduceMotionEnabled`, Android's animator scale; guess: a small native plugin, none in Unity's API) | not yet |
| `motionOf(family)` | the family rules: `ElementMotionRule` (`Reduced.Still`), `HeroMotionRule.Moves`, `NavScrollRule.IsInstant`, `LocateFabRule.Floats`, `OpenRowMotionRule.Effective` | exist, one per family; the Lab's table names which rule each family is |
| `motionMs`, `motionEase` | `ThemeTokenSet.durations`, `.easings` (`EasingMode`) | exist (one token each in `Theme.default.uss`; the PROPOSED ones on the ThemeAsset list) |
| `D.app.motion.reduced` | (guess) a field of the motion knob's option, or `ThemeAsset`'s | proposed |

**Names to avoid:** `VoiceSettings` (the search's), `UIAccessibility` (the contrast rules: an accessibility service would be a second
home for text size and contrast, which THEME_MAP gave the profile and the tokens), `MotionRule` (too broad beside the three family
rules).

## 4 · The Editor and Settings rows
In the kit's widgets (`editor/kit.js`). **Done** = exists at `86fae77`.

**Languages & Terms › Languages** (`editor/words-tab.js`, `card/languages.js`):
| Row | Widget | Root | Default | Demo ▸ | State |
|---|---|---|---|---|---|
| The languages (code, name, ↑ ↓, delete, + Add) | the table `.tbl` (the reorderable list with W's tabs, P4) | `D.wall.langs.list` | en, pt | -- | done |
| Its locale (per language) | `psel` of the code's locales (`LANGPICK`) | `.list[].locale` | from `LANGPICK` (en-GB, pt-PT) | the guide speaking, its speed chip the language's way | done |
| Ready for visitors (per language) | a row + `badge` (Ready / Not ready): words N of M, each offered set's lines in it (`voiceCoverageIn`), grammar pack yes / the rules missing | read only | -- | -- | done |
| Fallback language | `seg` (≤ 4) / `sel` | `D.wall.langs.fallback` | en | the language the phone opens in when the visitor's is not the wall's (an empty word shows nothing, never the fallback's) | done |
| Opens in | `seg`: The phone's language / The fallback | `D.wall.langs.opensIn` | phone | ▸ a first open with the preview bar's phone language | done (read by `langResolve`) |
| Same language, another region | `seg`: Use it / The fallback | `D.wall.langs.near` | use | ▸ a pt-BR phone opens in pt | done |

**App tab › Settings** (starts in P2.3, W's shape, VOICE_MAP decision 2):
| Row | Widget | Root | Default | State |
|---|---|---|---|---|
| The visitor may change the language | `pseg` On / Off | `D.app.settings.language` | On | done |
| (Reduce Motion is not offered as an option: the visitor's Settings always shows it; accessibility is never hidden) | -- | -- | -- | -- |

**App tab › Depth and motion** (`editor/app-tab.js:85-86`):
| Row | Widget | Root | Default | Demo ▸ | State |
|---|---|---|---|---|---|
| Motion level | `seg`: Follow the phone / Calm / Reduced | `D.wall.theme.motion` | Follow the phone | the card's stories section (exists) | done (Calm included) |
| Under Reduce Motion, a transition | `seg`: Fades / Cuts | `D.app.motion.reduced` | Fades | ▸ a page opening under Reduced | done (with "Now on the phone": the level and its why) |
| Motion style per audience | `seg` standard / expressive in App › Profiles | `D.app.audiences.<a>.motionStyle` | as THEME_MAP §3 | -- | P3 |

**The visitor's Settings** (`phone/settings.js`): Language (`:18`, shown with 2 or more languages and when the App tab offers it)
and Motion (`:25`: The phone's / Reduced) write `P.profile` through `setProfile`; Forget clears both (the language today survives
it). Both have `data-visitor`.

**The scope bar** (`editor/kit.js`, merge P3.5b2a): Language (a tab: the wall's languages, the phone's follow tagged "· Phone") and Reduce motion (preview only: Phone · On) (done); Language is `P.profile.lang`, the visitor's default App › 1.1 › The visitor's defaults › Language (Opens in's one home: Phone or the fallback); Settings offers Phone (`P.profile.lang` "phone": the phone's language, whatever Opens in says) and each language; Reduce motion's title is "Reduce motion" / "Reduzir movimento", its values Phone / On (Telemóvel / Ligado). Its Motion group shows the level now
and its why (`motionNow()`: "Still · the phone"), in its tip too (done).

**The preview bar (LAB):** two new stand-ins for the phone, so the "phone" options can be previewed on any computer:
- **Phone language (done):** This computer's / en-GB / pt-PT / pt-BR / fr-FR (`LAB.phone.lang`, a button a tap the next);
- **Phone Reduce Motion (done):** This computer's / moving / Reduce Motion (`LAB.phone.reduce`: null / false / true).
`profileEnv()` reads them before `matchMedia` and `navigator.language`. They are developer-only and say so.

**Rows that go (done: removed):** the Card tab's Preview language (`editor/card-tab.js:17`, `:86`): it writes the visitor's language, the same as
the scope bar (decision 8).

## 5 · The order of work inside P2.3
After P2.1 + P2.2 (the voice service), and beside VOICE_MAP §5.3 (the voice's Editor and Settings, about 8 files). Sizes are guesses.

1. **The language service. Done (P2.3a):** `services/language.js` (one new file; `card/languages.js` gone, its Editor parts in
   `editor/words-tab.js`), about 45 files touched; the structure check counts `P.lang` and a language compared to a literal (0 each); the
   bypasses closed: 20 words into the table with owners (the Done button, Guess the year's eyebrow, the Choice Point's demo, the Status levels,
   Quick Facts' level, the block kinds named while asking during a game), the block kinds' names on Contents and the page's chips
   (`kindName`, the framework's `kind_*` words), the locales, 24 grammar and style parts on packs, the AI's language (`aiLanguage`), the speed on
   `fmtNum`, the tour's list on `fmtList`; tests test10o, test10p.
   - `services/language.js`: `langResolve`, `wordFor`, `langLocale`, `fmtNum`, `fmtList`, `langPack` and its registry, `withLang`.
   - `P.lang` → `P.profile.lang` (`core/state.js`, `core/profile.js`: `profileDefaults`, `setProfile`), every reader on `langNow()`
     (a mechanical pass over 108 uses; the structure check counts `P.lang`: 0).
   - The writers (§1.1) on `setProfile` / `withLang`; Forget clears it.
   - The bypasses (§1.2): 4 + ~20 UI words into the table with owners; 9 locale picks on `langLocale`; the grammar on packs; numbers
     and the list on `fmtNum` / `fmtList`; the phone's `lang` attribute.
   - `opensIn` and `near` read; the preview bar's phone language.
   - STATE_MAP (`P.lang` row), PROTOTYPE_STRUCTURE (the language rule: no `lang==="pt"`, plan §2), README.
2. **The motion service. Done (P2.3b):** `services/motion.js` (one new file), 33 modules on `motionOf` / `scrollBehavior`, 24 CSS files renamed
   (73 selectors), the structure check counts `.reduce` and the media rule (0), the theme's ratchet counts 274 duration literals and
   74 curves (only down); tests test10r, test10s.
   - `services/motion.js`: `reduceMotionFor` (out of `profileResolve`), Calm, `motionOf`, `scrollBehavior`, `motionMs`,
     `motionEase` (`easeCss` goes).
   - One class `ts-motion-<resolved>` on every marked root (`core/theme.js`'s `themeClasses`, `phone/shell.js:19`); `.reduce` →
     `.ts-motion-reduced` in 24 CSS files (mechanical); the media rule at `core/base.css:297` goes.
   - The five gaps get their rules; the 10 scroll ternaries on `scrollBehavior()`.
   - The preview bar's phone Reduce Motion; `tools/theme_ratchet.py` counts duration literals and `cubic-bezier` (a count that only
     goes down; P3 brings it to 0).
3. **The Editor and Settings rows** (§4): about 6 files (`card/languages.js`, `editor/words-tab.js`, `editor/app-tab.js`,
   `phone/settings.js`, `phone/preview-bar.js`, `editor/card-tab.js`), each row with its ▸ demo and Undo.

**Tests** (real input, each with `MUTATE=1`):
- **Node** (no browser): `langResolve` over every rule (the pick offered or not, the phone's exact locale, its code, another
  region with `near` use / fallback, `opensIn` fallback, an empty list); `wordFor`'s chain in Unity's order; `reduceMotionFor` over
  the level (follow, calm, reduced) × the visitor (phone, reduced) × the phone (on, off); `motionOf`'s table names every family a
  module asks for (a family asked for and missing fails).
- **The language, by real clicks:** Settings › Português changes every speaker and every label (a step's caption, a tip, the card's
  words, the tour's end, the speed chip's "1,5×", the phone's `lang` attribute, the recognition's and the AI's locale read through
  the probe); Forget brings the opening language back; with the preview bar's phone at pt-BR and Opens in = The phone's, a first
  open is in Portuguese, and with Same language, another region = The fallback it is English.
- **The Portuguese sweep:** every screen and panel drawn in Portuguese, and no visible text node left whose words are all on an
  English list (catches the next bypass, the way the self-test catches a field that does not reach the phone).
- **A language with no pack** (French added in the Editor): the automatic tour and a point's name in a sentence use the plain form,
  never an English article; Ready for visitors lists the missing pack.
- **The motion, by real clicks:** with Reduced (the visitor's, the phone's through the preview bar, and the wall's level), the
  phone's `document.getAnimations()` over the card, a tour step, a tip, a game, the tour's end and the mascot holds only finite
  opacity animations of at most 0.2 s (none with Cuts); Calm stops every loop and keeps the transitions; Follow with the phone off
  moves again. This is the motion's reach test, P3's reach test's first part.
- Rerun alone: `test10i` (the profile model), `test10k` (the kit), the self-test of the Languages & Terms and App tabs.

**Size in all (guess):** the language about 22 files, the motion about 32 (24 of them a rename), the rows about 6, plus 4-5 new test
files and the docs: **about 50-55 files**. With VOICE_MAP's P2.3 part (about 8), more than one round (decision 9).

**What it needs first:** P2.1 + P2.2 (the voice service: `voicesFor` and the voice's locale move into `services/voice.js` there, so
the language service hands it `langLocale()`); P1b.2's profile model and kit (done).

## 6 · Open decisions
Each is "which default for this Editor option", with the recommendation.

1. **The visitor's language: for the app or for each wall?** Today the Lab keeps one (`P.lang`) and Unity keeps one per wall
   (`CardLocalState`). Recommended: **for the app**, in `P.profile.lang`, so the bar, Settings and Forget treat it like every other
   choice; a wall that lacks it opens in its own fallback (`CardLanguageRule.Shown` already does that). In Unity the key moves to
   `DeviceStateStore.App` (a proposed change). Not an Editor option: one rule.
2. **Opens in › a phone in the same language but another region** (a Brazilian phone, a wall in European Portuguese). Recommended
   default: **Use it** (Portuguese reads better than English for that visitor), with "The fallback" as the option. Opens in itself
   keeps its default, **The phone's language**.
3. **A language with no grammar pack** (French added by the author). Recommended: **the plain form, never English's rules**: names as
   written, lists with commas, no date reading in the automatic tour; Ready for visitors says "no grammar pack: the automatic tour
   speaks in plain sentences". The other way (English's patterns on French) writes English articles into French.
4. **Numbers** (1.5× or 1,5×). Recommended: **always the language's own form, no row.** There is no good reason to show Portuguese
   with a decimal point; one option less.
5. **Right-to-left languages** (Arabic, Hebrew in the Add list). Recommended: **left out of the Add list until the app supports
   right-to-left** (layout, the card's direction, the read-along), rather than offered and broken.
6. **The motion level: two options or three?** Today Follow the phone / Reduced. Recommended: **add Calm** (no loops the visitor did
   not start: a picture's slow zoom, the pulses, the mascot's idle, a video's loop; the transitions stay), default **Follow the
   phone**. Calm is exactly what Unity's `CardContainerSettings.reduce_motion` does today ("a header's video loop shows its poster
   only"), so the ThemeAsset's planned `motion` knob takes that bool's place with no meaning lost. Without Calm the bool has no Lab
   equivalent.
7. **Under Reduce Motion, a transition fades or cuts.** Recommended default: **Fades** (0.2 s dissolve: Apple's guidance for Reduce
   Motion replaces slides and zooms with dissolves; the Lab already does it in the page opening, the dock and the teleprompter);
   **Cuts** (0 s, what Unity's `About.uss` and `CardPagerView` do today) as the option.
8. **The Card tab's Preview language.** Recommended: **remove it**; the scope bar's Language is the preview, and it writes the
   same field. Unity's developer-only `CardSettings.preview_language` stays Unity's (it is the POI Editor's bar).
9. **P2.3's size, for the Architect.** Recommended: **two rounds** (accepted, call 13; P2.3a done). P2.3a: the voice's Editor and Settings (VOICE_MAP §5.3) with the
   App tab's Settings and the language service (they share Settings, the App tab and the profile's `lang`). P2.3b: the motion
   service, the `.reduce` rename and the motion's reach test. The duration literals and curves stay P3's (the ratchet only counts
   them in P2.3b).
