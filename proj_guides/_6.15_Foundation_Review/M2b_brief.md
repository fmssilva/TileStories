# M2b · Ecrãs e router: Start, consentimento, Olá, quem explora, as perguntas, a câmara, a parede; You, Settings, Explore; os quatro formatos (the round briefs)

- Source: `_6.0` §4.2 row M2b (:225), §2 (levels, registries, :115 upward reads), the guards list (:76, :78, :86), §9 Privacy (:552); kit `_6.8_M2_Services_Kit` README §8, §9 + PORT_MAP §22.3, §23 (K4, committed 8dc7b48); the Lab at 4b2562d (round L2f): `lab_src/src/screen/*`, `feedback/feedback.js`, `phone/settings.js`, `guidance/present.js` (the first pages' painting), `mascot/azu3d.js`; prints `_4.2_TileStories_Lab/design_review/l2f/` (35) and `l2e/` (12); `design_review/l2f_ok.html` (what the developer was shown).
- Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/`, `TileStories/` or `lab_src/` (= `proj_guides/_4.2_TileStories_Lab/lab_src/`).
- Line numbers read on 2026-12-03 at 8dc7b48. *(unverified)* = not read in code or not provable without a run.
- The Lab's look is the approved look. Unity matches the prints; it never invents one. A screen with no Lab print is not built: it goes back to the Architect as a Lab item.

## The split: eight parts, one CORE each (+ two outlined)

Why eight: the row holds the shell's five owners (formats, router + launch, the first pages, the wall's chrome, the three app screens) + the guards + the researcher's tools; one part is 5-6 steps and ≤ ~450 k tokens. A part is drawn from rows only when its block id is built (`PoiEditor/Editor/Shell/EditorRowRegistry.cs:115-131`): each part is its own block id.

| # | Name (PT) | What the developer sees at its end | Migrates (Lab) | Kit placed / first used | Editor (index) | Model | Size |
|---|---|---|---|---|---|---|---|
| **M2b1** | Formatos, router e Start | The app opens on Start in the four looks and the four formats; a later launch is the loading screen; then the wall | `core/theme.js` formats, `screen/device.js`, `screen/router.js`, `screen/start.js` + `start.css`, the launch of `guidance/service.js` | **all of K4** (7 runtime, 6 test files) | 1.3.2 › Start (3 rows + Picture), 1.2.1 Formats (passive) | Fable + high | ~450 k |
| **M2b2** | Consentimento e Olá | Start → the consent's page (adult, More, guardian, child) → Hello with the live 3D Azu → the wall | `feedback/feedback.js` (the page, the privacy sheet), `guidance/present.js` `gdPagePaint` (Hello), `mascot/azu3d.js` | uses `AppFlowRule`, K3's `ConsentFlowRule` | none of its own (1.7 = M2a6; First pages = M5c) | Opus + high | ~400 k |
| **M2b3** | As perguntas e a câmara | Hello → Choose (the look; who, how long, interests where asked) → the camera's page, the phone's request, the refused path → the wall | `screen/choose.js`, `audiences` `onbShow`, `guidance/present.js` (camera), `service.js` `gdCam*` | uses `ChooseRule`, `OnboardingQuestions`, `AppFlowRule.Cam*` | 1.3.2 › Onboarding (5 rows) | Opus + high | ~430 k |
| **M2b4** | A parede: barra de ações e o cartão nos formatos | The wall with its action bar (a rail on a landscape phone); the card a side sheet in landscape, a centred column on the tablet; Back works | `screen/main.js`, `components/nav.js`, `screen/formats.css` | uses `RouterRule.ChromeShows`, `ActionBarRule`, `FootControlSlot`, `WallShareWithCard` | 1.3.4 (action bar: 1 list + 3 cells); 1.3.2's two item lists | Fable + high | ~450 k |
| **M2b5** | Definições e Ajuda e sobre | Settings from the card's gear: Your visit, Look and reading, Sound and motion, Help and about (privacy, the welcome again, New visitor) | `phone/settings.js` | uses `SectionRule`, `RouterRule.SettingsHost` | 1.3.3 (Settings rows) | Sonnet + high | ~380 k |
| **M2b6** | Explorar e Tu | Explore (the places, the home without the camera) and You, from the bar | `screen/explore.js`, `screen/you.js` + `you.css` | uses `ExploreSections`, `RouterRule.SheetTo` / `CardStop` | 1.3.6 (Explore), 1.3.3 (You) | Sonnet + high | ~350 k |
| **M2b7** | Guardas e acessibilidade | Nothing new on screen; three guards hold every screen; text L and TalkBack labels checked | — | — | none | Opus + high | ~350 k |
| **M2b8** | Ferramentas do investigador e cenas | The dev panel behind a gesture: Mark, Lock, the condition; named scenes; the Editor's Preview strip | `phone/preview-bar.js`, `services/study.js` (tools), `screen/shell-scenes.js` | `StudyEventRule` `study mark` | 0.4 Preview | Opus + high | ~400 k |
| M2b9 | Som: a mistura e os sinais *(outline, end of file)* | | | | 1.4 (13) | Opus | |
| M2b10 | O cartão nos tokens globais *(outline, end of file)* | | | | — | Opus | |

- **Order:** 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8. The entry flow (Start → consent → Hello → Choose → camera → the wall) is on screen after part 3; each part ends green alone.
- **Pace:** eight parts at ~1 day each. If M2b1 starts on 5-6 Dec, the Thursday of 17 Dec shows parts 1-4 at best (the plan's M2b gate: "entry screens → the AR screen → a card on the tablet in portrait + landscape"). Parts 5-8 and the two outlines fall after it. Say so on that Thursday's list.
- **Interleave:** M2a6 between M2b1 and M2b2 (below, "What M2b needs first").

## What M2b needs first

**From M2a3 (before M2b1):**
1. The word service: one read by key, language and audience, chain wall → app → framework, no fallback across languages. Every word of every M2b view goes through it (keys = the Lab's: `start_*`, `gd_pg_*`, `onb_*`, `fb_consent_*`, `fb_guardian_*`, `fb_assent_*`, `settings_*`, `you_*`, `main_*`, `explore_*`).
2. The importer re-run on the Lab's CSV at 4b2562d or later (L2f's words: `lab_src/ui_words.csv`, 2102 lines today): `AppShell.words.json`, `Guide.words.json` (the first pages' `gd_pg_*`), `Feedback.words.json` (the consent), `Services.words.json`.
3. `LanguageRule.Resolve` wired + `WallLanguages` (Hello's language chip, Settings' Language, the quick icon).
4. `WordsRow` (each label edited on its element: M2b's Editor parts place their words rows with it).
5. M2a2's carried steps 6-7 (`[Scoped]`, `ShownRule`'s readers): M2b6's Explore order per audience is a `[Scoped]` field.

**From M2a6 (before M2b2):**
6. `FeedbackSettings` + the `app/feedback.json` family (the metrics switch; the ages 18 / 13 the consent's first line says).
7. The slot host of the unprompted manager (the consent tells it `shown` / `taken` / `notnow`), and the notices' dock (M2b4 places it per format).
8. If M2a6 has not run: M2b2 still builds the page (decision 6 of M2b2): the ages come through a two-field port with the kit's defaults, and M2a6 later feeds the port and deletes its own overlay step (`M2a_brief.md:78` item 15 is then done by M2b2).

**From M2a4 / M2a5 (not blocking):** Settings' Downloads area (its owner registers it: absent until M2a4); About's credits (M2a5's data: the row is absent until then); Start's picture loads through today's `ResourcesMediaSource` and moves with M2a5.

**From the Lab (a short round, "L3d · A casca: o que ficou por resolver", before M2b4; items a-c before M2b1):**
- a. **PT "tu".** The entry's words still use the formal form: `ui_words.csv:558` "Sou o seu guia", `:560` "Mostre-me", `:562` "Deixe-me", `:1598` "Faça a visita à sua medida". Settled: PT = "tu". One pass over `start_*`, `gd_pg_*`, `onb_*`, `settings_*`, `you_*`, `main_*`, then the importer re-run.
- b. **Words that name the city in the framework's files:** `start_eyebrow` ("Lisbon · before 1755"), `start_line`, `gd_pg_hello` ("Lisbon's tiles"), `onb_title_fun` ("explore Lisbon") (`ui_words.csv:1592-1594, :558, :1599`). Framework never names a wall. They become the wall's own words (the wall's word file); the framework's defaults say no city (decision D5).
- c. **Words picked by the style:** `choose.js:63` (`onb_title_fun` when the style is Playful), `you.js` (`you_title_fun`, `you_saved_fun`, `you_hearts`, `you_stickers`). Style is design, audience is content: these become the Fun audience's cells of one key each. Unity cannot name a style in code (`NoProfileLiteralsTests`).
- d. The guide's ✦ button and Azu over rows on Explore and on the half card (`l2f_ok.html` "Por resolver"): decided and printed before M2b4.
- e. A landscape phone: the place labels under the bar's rail: the rule is M3's (keep-out), the print is needed for M2b4's rail.
- f. The offer's surface ("Leva a visita contigo?" a dark box in light mode): M2a6 / M5c's; printed before M2b4 only for the wall's whole picture.
- g. **Tablet type scale app-wide:** `--ts-fmt-type` 1.4 grows the entry pages only. Explore, You, Settings and the card on a tablet keep phone sizes. Decide (prints) before M2b5.
- h. The camera page's demo (a viewfinder with markers appearing: `l2f_ok.html` §7's proposal): M2b3 builds the page as printed (`l2f/camera.jpg`); the demo joins when its print is approved.
- i. Kit finding F15: the camera refused, then a later launch: nothing offers the camera again. A "Turn on the camera" row at Explore's head (decision D4): print it.
- j. **Motion frames the Lab has not printed:** L2f printed the loaders and Start → consent → Hello (`f_loading.jpg`, `f_entry.jpg`). Missing: Hello → Choose → camera → the wall; Explore in / out; Settings' sheet in / out; the card's side sheet in a landscape. Printed before the part that builds each (3, 4, 5, 6).
- k. New index rows the screens need (with their Lab rows): Start › Picture (the wall's entry picture); 1.3.4 "A phone without AR" (`D.app.main.noAR`: the index's `keysWithoutRow` lists it, round L3).
- l. The developer's OKs on `l2f_ok.html` (seven boxes): M2b1 needs boxes 1 and 5; M2b2 boxes 2 and 3; M2b3 boxes 3 and 4; M2b4-6 box 6. *(unverified: which are ticked)*

## Architect, before launch

**Index (one writer; before M2b1 unless a part is named)**
1. `proj_guides/_6.1_Editor_Index/render_index.py:62` `STRICT_BLOCKS` and `:64` `FIELD_BLOCKS`: add `M2b1` … `M2b8`.
2. Retag (the index today: 1 row `M2b` in 0.4, 1 in 1.2.1, 2 in 1.3.3; the rest of M2b's rows are still `M2`, `M2a` or untagged). A part's block joins `builtBlocks` only when every value row of its parts has a binding (`EditorRowRegistry.cs:128-131`), so a later block's row inside a part gets its own block:
   - **M2b1:** 1.3.2 part `ap:start` and its three rows (`app.screens.start.show-start`, `.a-later-launch-holds`, `.loading-lines`); 1.2.1's Formats passive row (the one `M2b` row there).
   - **M2b3:** 1.3.2 part `ap:onb` rows `quick-icons-layout`, `ask-the-style`, `how-long-where-to-ask`, `interests-where-to-ask`; part `s8onb` row `who-s-exploring-where-to-ask`.
   - **M2b4:** 1.3.2's item lists `app.screens.onboarding.questions`, `.quick-icons`; 1.3.4 `action-bar` and part `ap:bar` (Fill, Labels, Shape).
   - **M2b5:** 1.3.3 `settings-shows`, `the-settings-panel` (+ its two rows), `areas` (the list), `sounds-and-vibration` (+ two), `app.screens.onboarding.help-and-about`, `new-visitor`.
   - **M2b6:** 1.3.6 `app.screens.explore-menu` group, `.where-it-sits` (the list), `.places-tours-search.places`; 1.3.3 `you` group.
   - **M2b8:** 0.4's eight `M2` rows + `researcher`.
   - **Out of M2b, to their owners' blocks:** 1.3.2 `first-pages` (Guide's catalog: M5c), `exploring-together-where-to-ask` (SharedPlay's block); 1.3.3 `your-visit-exploring-together` (SharedPlay), `the-guide-suggestions` + `show-me-tips-and-questions-again` (M5c), `the-guide-quiz-along-the-tour` (Games), `downloads` (M2a4), `sound-of-the-place` (M4), the four `on-the-wall-*` (M3), `you.list` (M10), `you.stats` (M11); 1.3.4 `the-mini-player-s-place` (M5a); 1.3.6 `.tours` (M5a), `.search` (M10); 0.4 `saver-call` (M2a6); 1.4's 13 rows, 4.1's cues, 1.5 `s1c` (M2b9).
   Then `render_index.py`, `--check` 0.
3. Add the rows of item k (Start › Picture; A phone without AR) once the Lab has them.
4. Each part binds its own rows (`field`) and writes `builtBlocks` + `indexParts` at its close, under the lock. No row is added, renamed or moved by a builder.

**Kit (K5, read-only work beside M2b1)**
5. `Runtime/Data/AppShellSettings.cs`: `StartScreenSettings` lacks `picture` (the Lab hard-codes `WALLS.lisbon.img()`, `start.js:19`); no record for `D.app.you` (`stats`, `saved`); nowhere for the action bar's three look cells (`main.js` `MAIN_BAR_LOOK`). M2b1, M2b4, M2b6 add them in Unity and report them for the kit to mirror.
6. Its header says "app/app.json's screens part": the family is `app/screens.json` (M2b1 step 4).
7. README §9.3 puts `RouterRule` and `AppFlowRule` in `AppShell/Runtime/Router/` and `Onboarding/`. They are pure rules: Unity places them under `AppShell/Runtime/Rules/` so `RulePurityTests` (a scan of `Runtime/Rules/`) holds them. Fix the table.
8. README §9.3 last line: "`UI/Screen/Onboarding/` (an empty scaffold) gives way". No such folder exists in the tree (no `Onboarding` folder under `Assets/`). Drop the line.
9. `SaveSlices.V1`'s `guidance` slice is block `M5c` (`Runtime/Rules/Saves/SaveSliceRegistry.cs:152`). M2b1 registers its launch keys: the reference's block for those keys becomes `M2b1`, or the composed-list check takes the built set.
10. Re-run `_compile_check/export_lab_appshell.js` on L3c's and L3d's commits; hand the builder any changed answer.
11. The frozen event list has no screen event (kit `MetricEventList.cs:59-70`: only `study mark` is M2b's). The router logs nothing. Confirm, or add `screen` before the 17 Dec freeze.

**Architecture calls (yours, engineering; taken in the briefs, veto here)**
12. **Panel units become dp.** The shared `PanelSettings.asset` is Scale With Screen Size 390 × 844, match 0.5 (`Services/Runtime/Ui/Shared/PanelSettings.asset:21-29`): a tablet is a stretched phone and the Lab's formats cannot be laid out. M2b1 moves it to Constant Pixel Size with `scale = dpi / 160`. The pinned test frame (390 × 844) lays out exactly as today.
13. **One boot-made host, no scene edit:** the app's screens live in one UIDocument made at the first scene's load on the scene's own PanelSettings (the idiom of `DevTools/Device/FrameTimeReadout.cs:44-52`), sort order 10 over the wall's documents (0-2). Views are C# + USS (the kit's idiom), no UXML. The plan's "lazy `Of(session)` or the rig prefab" is decided: lazy.
14. **The views' sheets are imported by `Services/Runtime/Ui/Theme/TileStoriesTheme.tss`** (an asset path, no assembly reference), as the kit's family sheets are (`:7-16`).
15. **The 3D mascot is an Addressable** (a boot-made host holds no asset reference; no new `Resources` folder: `NoNewResourcesFolderTests`).
16. **Tests start on the wall:** a launch preset the two assembly `SetUpFixture`s set; 44 test files load `LivingRoomScene` and must not meet Start.
17. Separate brief critic for M2b1 and M2b4 (new shared patterns, `__AI_Architect.md` §6).
18. Device builds: Wed 9 Dec (for Thu 10 Dec) carries what M2b has then; Wed 16 Dec (for Thu 17 Dec) the entry flow. The camera's request, the rotation and the tablet's real dp size are device-only checks.

## Decisions that are really the developer's (plain words; the recommendation is taken)

- **D1 · Start in Premium light: dark words on paper.**
  - What it is: Start shows the wall's picture large, and the app's name sits on a soft band at the foot. In light mode the band is paper and the words are dark (your paper-map reference); in dark mode the band is dark and the words light.
  - The question L2f left open: keep that, or make Premium light dark as before?
  - **Taken: as printed** (`l2f/start.jpg`, row 1). It is the calm, light scrim the design rule asks for.
- **D2 · The phone rotates.**
  - Today the app is locked upright (`TileStories/ProjectSettings/ProjectSettings.asset:11`). The four formats need landscape.
  - **Taken: the app rotates freely on a phone and a tablet,** in AR too. Checked on the tablet on a Thursday; if the AR view stutters when turning, the wall's screen alone is held until the turn ends.
- **D3 · The camera page now, its demo later.**
  - L2f proposed a small viewfinder with markers appearing on the camera page. It has no print yet.
  - **Taken: M2b3 builds the page as printed** (the camera pictogram, the title, Allow); the demo joins after its Lab print.
- **D4 · The camera refused, on a later day.**
  - A visitor who refused the camera lands on Explore. Nothing offers the camera again.
  - **Taken: one row at the top of Explore, "Turn on the camera"** (it asks again; if the phone no longer asks, it opens the phone's Settings). Printed in the Lab first.
- **D5 · The entry's words belong to the wall.**
  - "Lisbon · before 1755" and "The city before the earthquake…" are this wall's. A second wall (Chafariz) must not inherit them.
  - **Taken:** they are the wall's own words; a wall that writes none shows the app's name and no line.
- **D6 · You, before the album and routes exist.**
  - You's numbers (places found, in My list, stamps) come from the album and the routes, built later.
  - **Taken: You shows who is exploring, the three chips and Settings; each number and My list appear when their feature is built.** No invented numbers.
- **D7 · Settings shows only switches that do something.**
  - "On the wall" (mini-map, names, arrows, life) has no effect until the wall block (M3).
  - **Taken: that area is hidden until M3;** Your visit, Look and reading, Sound and motion, Help and about show now.
- **D8 · M2b in the order above.** The screens first (parts 1-6), then the guards and the researcher's tools; the sound mix and the card's restyle after 17 Dec. On 17 Dec you see the entry, the wall and the card in the four formats.

## Plan or kit vs code (cite; fix in the docs)
- **C1** `_6.0` M2b row: "M2.0's entry screens wired". They are five hand-built gallery pages with literal English (`Services/Dev/ComponentGallery/ComponentGalleryPages.cs:291-386`, `ComponentGalleryHarness.cs:19`), in the old look (a shade over the picture, a disc for Azu). Each is replaced by the real view (M2b1: Start; M2b2: Hello, Consent; M2b3: Choose; M2b5: Settings).
- **C2** `_6.0` M2b row: "the card quarantine: 27". The tree holds 35 `[Ignore("redesign` (17 files; the list: `TestKit/EditMode/RedesignQuarantine.cs`). M2b10's gate uses the list's own count.
- **C3** `_6.0` M2b row: "'Follow the phone' mode (+ its plugin)": built in M2a2 (`Services/Runtime/Profile/IDeviceAppearance.cs:28-33`). Strike.
- **C4** `ComponentGalleryHarness.cs:24-25` prints the tablet at 800 × 1280; the Lab's devices are 820 × 1180 (`screen/device.js` `DEVICES`). Prints match at the Lab's sizes; 800 × 1280 is one extra capture (M2b1) and the Thursday check.
- **C5** Kit README §9.4: "a UIDocument per screen". One document with layers (Architect 13): fewer panels, one root to mark.
- **C6** `M2a_brief.md:78`: "M2b … registers it as an overlay (no rewrite)". L2f made the consent a page of its own: it is a view on the entry layer, not a router overlay (the kit's `AppFlowState.ConsentShowing`).

---

## Shared by every part (read once; each part's "Read first" starts here)

**GATE (every part):** Unity. Branch: the Architect's line (Unity open: never switch branches). Heavy lock `%TEMP%/ts_heavy.lock` (mkdir; `owner.txt` = lane | tier | what | time; removed after; waiters give up after 8 min and retry; never held idle) for every Unity run, capture session and index write; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`; `execute_code` with `compiler: codedom` (C# 6: split long scripts). Commit nothing. No plan gate: the part's brief is the approved plan; every question is decided. Tracker: your section at the top of `proj_guides/__curr_plan_tracker.md`. Evidence: `TileStories/TestEvidence/AppShell/<part>_*.png`.

**Read first, every part (in this order):**
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check` (§1 the walk, §3 four formats), `editor-rows` (parts with rows).
2. `proj_guides/design_examples/ex_imgs/` (open `premium_light_dark_text_on_paper_map_card.png`, `back_shadow_smooth_and_adjusted_to_text_light.png`, the `Before_After_immersive_premium_*`), `kids_styles/`, `motion/MOTION_PATTERNS.md`.
3. The Lab prints the part names (each is one sheet: columns phone portrait, phone landscape, tablet portrait, tablet landscape; rows Premium light, Premium dark, Playful light, Playful dark).
4. The kit: README §9.1, §9.4, §9.5; PORT_MAP §23's table of the part's subject.
- `ctx.py Services` is over its cap: use `ctx.py AppShell`, `ctx.py Services --focus Runtime/Ui`, `--find`.

**The view idiom (M2b1 sets it; later parts copy it):**
- A screen = a plain C# class building `Ts*` components, in `AppShell/Runtime/<Feature>/Screen/`, + one USS beside it, keyed on the root's classes (`ts-style-*`, `ts-mode-*`, `ts-fmt-*`, `ts-text-*`). No UXML. No `style.*` literal, no literal colour or px (`UiKitGuardTests`: a new file has no allowance).
- Words: the word service only. No visitor word in code (M2b7's guard scans every part's files).
- Every interactive element: a label and a role (`Services/Runtime/Ui/Shared/UIAccessibility.cs:68` `SetRoleAndLabel`), a target ≥ `--ts-touch-target`.
- A view the gallery can show with fabricated data (Phase A), then the real flow (Phase B).
- Motion: `UiMotion.Enter` / `Exit` (`Services/Runtime/Ui/Motion/UiMotion.cs:34, :38`) with a preset of `EnterExitPresetRule.Presets` (`:24`); a new surface joins `Surfaces` (`:38`). Reduce and Calm come from `UiMotion.MotionNow()` (`:47`), never a view's own switch.
- The profile: read `AppProfileHost.Service.Resolved`, write `Service.Set(field, value, ProfileService.SettingsSource)` (`Services/Runtime/Profile/ProfileService.cs:91`); never the store.

**UI Toolkit substitutes (the Lab's CSS → Unity; named per effect, none invented):**

| Lab effect | Where | Unity |
|---|---|---|
| `linear-gradient` + `color-mix` band (Start's foot) | `start.css` `.st-in` | one 9-sliced vertical ramp sprite (clear → solid in the Lab's four eased steps), tinted `--ts-bg` by `-unity-background-image-tint-color` |
| the entry's veil | `start.css` `.ent-veil` | the same ramp sprite turned, tinted `--ts-sheet-open`; its two numbers (`--ent-band`, `--ent-a0`) are classes per page kind and format |
| Playful's hills (`border-radius` ellipse, outlined, rotated) | `.st-hill`, `.ent-hill` | one `EntryHill` element drawn with `Painter2D` (an ellipse's top, fill + outline from the theme's tokens read by `customStyle`); USS `rotate` and `translate` are native |
| the picture's slow drift (`@keyframes` scale 1 → 1.08, alternate) | `.st-pic`, `.ent-pic` | a USS `transition` on `scale`, its class flipped each `--ts-duration-drift` by a scheduler; still under Calm and Reduce |
| `calc(size * var(--ts-fmt-type))` | `.st-t`, `.st-line`, `.chs-head` | the generated sheet writes each entry size per format and text step (`ScreenFormatRule.TypeSize`); USS has no `calc()` |
| `--ts-safe-*` in `calc()` | `formats.css` | a padded inner container (`Services/Runtime/Ui/Shared/SafeAreaHelper.cs:63` `ApplyAsOffsets`); full-bleed layers sit outside it |
| glass (`backdrop-filter`) | bar, chips | the kit's glass classes: a tinted translucent fill, no blur |
| `box-shadow` (the side sheet's edge) | `formats.css` `.scr` | a 9-sliced shadow sprite |
| `:nth-child(4n+k)` tilt | `start.css` Choose's cards | a class by index (`ts-tilt-a` … `-d`) set by the view |
| `justify-content: safe center` + a pinned foot | `.chs` | a ScrollView whose content grows to the viewport and centres; the foot outside it |
| the live 3D Azu (a three.js canvas) | Hello | a camera on the model's own layer → a RenderTexture → an element's background; no 3D CSS |
| a media query | everywhere | the root's `ts-fmt-*` classes |

**Prints and frames:**
- Looks: Premium / Playful × light / dark, by the profile (`ProfileService.Set` with the source `study`: no `profile change` line).
- Formats, Game view in px = dp: 390 × 844, 844 × 390, 820 × 1180, 1180 × 820 (`new CardTestInput.FixedGameViewSize(w, h)` inside the fixture; the run's pinned frame stays 390 × 844).
- Motion as frames: a strip at 0, 200, 400, 600, 800 ms per transition, as `l2f/f_entry.jpg`. Step the Editor under a fixed capture delta; if UI Toolkit transitions do not advance when stepped *(unverified)*, capture on a timer in real time and say so.
- The walk table (action or row | variant | format | print | verdict | fixed or open) is in the report; no test of a step before its walk is good. One capture per labelled grid.

**Traps every part meets:**
- **44 test files load `LivingRoomScene`.** They start on the wall through the launch preset (M2b1 step 4). An entry fixture sets the preset to the real launch on its own `IsolatedVisitorState`.
- **Read `DeviceStateStore.Current` at each call,** never cached (`TestKit/PlayMode/IsolatedVisitorState.cs` swaps it per test).
- **Never `StaticState.ResetAll` under a running wall** (`AppShell/Runtime/StaticState.cs:65`). Every new mutable static joins `Entries` (`:34`) with its reset (`StaticStateGuardTests`).
- **`RenderTargetGuardTests`:** no `UnityEngine.UI` or `TMPro` in a `Screen/` folder; `Blocks/` and `Elements/` never name `Screen.width`, `PanelSettings` or a sheet type.
- **AppShell (L15) may name any domain; no domain may name AppShell.** A lower domain reaches the router through the port in Services.Ui (`IScreenRouter`).
- **The binding guard:** a row has a `field` or an `[EditorRow]`, never both; `options` and `source` never both; a bound row's help never says "Lab" (`EditorRowRegistry.cs:83-89`).
- **`EditorPartRegistryTests.cs:41` pins `builtBlocks`** (M1, M2.0, M2a1, M2a2 today; M2a3… by then): add yours.
- **The canonical writer drops a field equal to its initializer** and a record equal to a fresh one writes no file: LivingRoom gets `Data/app/screens.json` only when a value differs.
- **Config families share one version;** no bump in M2b (a new record family is version 1).
- **The Lab worker may be live** on `lab_src/tools/review/*` and the tracker: import, never edit.
- **The lock is long-held at night:** do pixel-free work meanwhile; never capture or write the index without it.

---

## `And now: Unity block M2b1 -- AppShell · Formatos, router e Start`
Starts after M2a3 and after the Architect's items 1-3, a-c, l (boxes 1, 5). GATE owed, your first act under the lock: one Game-view capture at each of the four frames (the wall as it is: "before"), one POI Editor capture of 1.3.2 (dark skin, 880 + 620 pt), `l2f/start.jpg`, `start_later.jpg`, `loading.jpg`, `f_loading.jpg` opened.

Goal: the app opens on Start, drawn as the Lab's print in the four looks and the four formats. A first run shows the Start button; a later launch is the loading screen, which hands over by itself. Under it: panel units are dp, the root carries the screen's format, every screen change goes through one router, and the launch is one pure rule's answer.

Replaces (none survives beside the new one):
- `Services/Runtime/Ui/Shared/PanelSettings.asset:21-29` (Scale With Screen Size, 390 × 844, match 0.5): **migrated** to Constant Pixel Size, scale from the format host. `Services/Tests/EditMode/PanelSettingsTests.cs:23-24` rewritten. `Services/Editor/Theme/HeroTitleMeasure.cs:13-45` reads the 390 pt reference from the asset: it takes it from a constant.
- `TileStories/ProjectSettings/ProjectSettings.asset:11` `defaultScreenOrientation: 0` (portrait): **migrated** to auto-rotation (the four allowed, `:62-66`, already on).
- `ComponentGalleryPages.cs:291-307` (the gallery's hand-built Start, literal English, a shade over the picture): **deleted**; the page shows `StartView`.
- `ComponentGalleryHarness.cs:24-25` `Formats` (tablet 800 × 1280): **migrated** to the Lab's four sizes + the pilot tablet's as a fifth.
- `AppShell/Runtime/AppBoot.cs:13-23`: **grows** (the screens' registries, the router, the hosts); nothing leaves.
- **Stay:** the wall's five UIDocuments (sort 0-2) and their hosts; the dev panel's consent buttons; `AppDesignHost`'s scene hook (`AppShell/Runtime/AppDesignHost.cs:20-33`): the launch host hooks the same event after it.

First open:
- **Tablet or phone, dev build, a fresh install:** the wall's picture large and drifting slowly; at the foot, on a soft band of the page's ground, the eyebrow, the app's name, its line, the five-tile loader with its line, and Start. Premium: a ramp; Playful: two hills, the title tilted, the button with its lip. Landscape: words left, loader and Start right. Tablet: the type 1.4 ×. Start → the wall as today.
- **The next launch:** the same screen with no button; after 2 s (and once the wall's data is read) the wall.
- **Not yet:** the consent, Hello, Choose, the camera page (the phone's own camera request still comes at launch, as today, until M2b3). On a tablet the wall's search and the card are still phone-shaped, now at real size, until M2b4.
- **POI Editor**, App › 1.3.2 Start and first run › **Start**: Show Start (On); A later launch holds (2 s, 1-4); Loading lines (On); Picture. The Onboarding group below it dimmed "planned, M2b3".
- **1.2.1 Looks:** the Formats passive row names the four formats and their tokens.

What the builder must read first (after "Shared"):
1. Kit, whole: `Runtime/Ui/Format/ScreenFormatRule.cs` (217), `Runtime/Ui/Screens/ScreenRegistries.cs` (213), `FootControlSlot.cs` (73), `Runtime/AppShell/Router/RouterRule.cs` (148), `Runtime/Data/AppShellSettings.cs` (89), `Runtime/Records/SectionItem.cs`; `Runtime/AppShell/Onboarding/AppFlowRule.cs:86-262` (the records, `Launch`, `StartGo`, `Hold`, `PagesRun`) and `:275-300`, `:378-394` (`PagesStart`, `PagesEnd`); `Tests/EditMode/LabShell.cs`.
2. The theme's pipe: `Services/Runtime/Ui/Theme/ThemeController.cs:60-130, :156-170`; `Theme/Rules/GeneratedSheetSpec.cs:76-140` (the rules, `RootClasses`, how a text step writes its sizes: the model for a format); `Theme/ThemeAsset.cs:16-60`; `Services/Editor/Theme/ThemeUssGenerator.cs:19-60`; `Services/Tests/EditMode/ThemeUssStaleTests.cs`, `ThemeParityTests.cs` (what a sheet change must re-run).
3. Boot and composition: `AppShell/Runtime/AppBoot.cs`, `AppActions.cs` (the registry idiom to copy), `AppShellRegistrations.cs`, `AppDocumentFamilies.cs:13-20`, `AppSaveSlices.cs`, `AppProfileHost.cs`, `AppDesignHost.cs:16-48`, `StaticState.cs`; `TestKit/EditMode/Guards/CompositionRootGuardTests.cs`.
4. The host idiom: `DevTools/Device/FrameTimeReadout.cs:40-60` (a boot-made UIDocument on the scene's PanelSettings); `Services/Runtime/Ui/Shared/SafeAreaHelper.cs`, `ScreenUIHit.cs`.
5. The kit components Start uses: `Services/Runtime/Ui/Components/Type/TsTiles.cs` (the tiles loader), `TsText.cs`, `Buttons/TsButton.cs`, `Messages/TsProgress.cs` (the ring); `Services/Runtime/Ui/Theme/TileStoriesTheme.tss`.
6. The Lab: `lab_src/src/screen/start.js` (34 lines, whole), `start.css` (the first 40 rules: Start, the hills, the entry's backdrop), `screen/device.js:1-20`, `screen/formats.css:1-16`, `core/theme.js` (`formatOf`, `formatClasses`, `D.theme.formats`).
7. Tests' frame: `TestKit/PlayMode/FixedFrameForTheRun.cs`, `Apps/LivingRoom/Tests/PlayMode/LivingRoomFixedFrameForTheRun.cs`, `TestKit/PlayMode/CardTestInput.cs:584-600`, `SearchSceneFixture.cs:180-200`.
8. The row model for three plain rows: `PoiEditor/Editor/Shell/EditorRowRegistry.cs:79-135`, `Services/Editor/Profile/ProfileRows.cs` (M2a2's record-family rows), `PoiEditor/Editor/LivePlayModeConfig/LivePlayModeProfilesApplier.cs` (a record family's live push), `ILivePlayModeApplier.cs`.

Traps I saw:
- **`ScreenFormatRule` is in dp.** In the Editor's Game view `Screen.dpi` is the monitor's: a 390 px view would read as 650 dp, a tablet. The host takes Game-view px as dp (dpi 160) in the Editor unless the Device Simulator runs; on a device `Screen.dpi` (0 → 160).
- **`PanelSettings` is an asset.** A `scale` written at run time stays in the Editor's memory after Play *(unverified: whether it dirties the file)*. In the Editor the scale is always 1 (nothing written); on a device it is written once per change. A test asserts the asset's serialized values after a PlayMode fixture.
- **A custom USS variable cannot be set from C#.** Format tokens are rules of the generated sheet on the format's class; the safe area is padding.
- **The generated sheet is checked stale** (`ThemeUssStaleTests`): regenerate `Services/Runtime/Ui/Theme/Generated/Theme.default.uss` through `ThemeUssGenerator.Write` (`:150`), never by hand. The Lab parity fixture (`LabThemeFixture`, `LabThemeExpected`) may not hold the formats *(unverified)*: the formats' source of truth is then `ScreenFormats.Defaults()` and `LabAppShellFixture`'s tokens.
- **`AppFlowRule.Launch` decides "first" by the pages' memory** (`:190` `s.Visitor.Pages == null`). With the pages off (this part), the run is empty unless the camera is not allowed (`PagesRun` adds `pg_camera:direct`, `:260`): pass `phone: Allowed` until M2b3, and check that an empty run ends and writes the memory (`PagesStart` `:275`, `PagesEnd` `:378`); else the Start button shows at every launch.
- **Start Off** goes straight home and still starts the pages on a first run (`:210-212`).
- **The loading screen is real:** the hand-over waits for the hold and for the wall's data (`WallSession.Config != null`, as `AppDesignHost.cs:30-31`).
- **A boot-made object holds no asset reference:** USS through the TSS; sprites by `url("/Assets/…")` in USS; the picture through the wall's media source.
- **Two SetUpFixtures pin the run** (`FixedFrameForTheRun.cs`, `LivingRoomFixedFrameForTheRun.cs`); a third PlayMode assembly would need its own.
- **`DomainShapeTests`** holds each domain's folders and asmrefs: the new `AppShell/Runtime/Data/` needs its `.asmref` to `TileStories.Data` (the form of `Services/Runtime/Data/Services.Runtime.Data.asmref`).

Index edits (yours, under the lock, the file re-read first): bind the three Start rows to `app.screens:start.on`, `start.hold` (range 1-4, default 2), `start.lines`; Picture to `app.screens:start.picture` if the Architect added the row; at close `builtBlocks` += `M2b1`, `indexParts` += `ap:start`. Each write: `render_index.py`, then `--check` 0.

Build (in order):
1. **Place K4** (namespaces only).
   - `ScreenFormatRule.cs` → `Services/Runtime/Ui/Theme/Rules/`; `ScreenRegistries.cs`, `FootControlSlot.cs` → `Services/Runtime/Ui/Screens/` (new); `SectionItem.cs` → `Services/Runtime/Records/`; `RouterRule.cs` → `AppShell/Runtime/Rules/Router/`; `AppFlowRule.cs` → `AppShell/Runtime/Rules/Onboarding/`; `AppShellSettings.cs` → `AppShell/Runtime/Data/` + `AppShell.Runtime.Data.asmref`.
   - Tests → `AppShell/Tests/EditMode/`: `AppShellFormatTests` (4), `AppShellRegistryTests` (6), `AppShellRouterTests` (2), `AppShellFlowTests` (2), `LabShell`, `LabAppShellFixture`.
   - Acceptance: compiles; the 14 green in Unity; `RulePurityTests`, `DataInertTests`, `AssemblyLevelTests`, `DomainShapeTests` green; the grep that no placed type name existed before, listed.
2. **Panel in dp; the format on the root.**
   - `ThemeAsset` gains `formats` (`List<ScreenFormat>`, reset = `ScreenFormats.Defaults()`) and `formatRule`; `ThemeTable` carries them.
   - `GeneratedSheetSpec.Rules`: one rule per format on `.ts-app.ts-theme-<key>.ts-fmt-<id>` with its five lengths and `--ts-fmt-type`; and the entry's sizes (`--ts-entry-title`, `-display`, `-lede`, `-caption`) per format and text step through `ScreenFormatRule.TypeSize` (half step for the caption), as the text step writes its sizes today (`:106-118`). `RootClasses` (`:124`) gains the format's classes.
   - `ThemeController.SetFormat(ScreenFormatNow)`: swaps `AllClasses` for `Classes` on every marked root; a `FormatChanged` event; a StaticState member.
   - `AppShell/Runtime/Format/AppFormatHost.cs` (on the app's object): when the screen's size, dpi or safe area changes, `ScreenFormatRule.Now(…)` → `SetFormat`, the panel's `scale`, the safe padding of the app's root.
   - `PanelSettings.asset` → Constant Pixel Size, scale 1; Player Settings → auto-rotation.
   - Acceptance: EditMode: the sheet holds the four formats' rules, a token resolves (`--ts-fmt-column` 640 px on tablet portrait); regenerated sheet not stale. PlayMode: at each of the four frames the root carries exactly the Lab's classes and a panel unit is one px; at 390 × 844 `ThemePixelSetTests`, `ThemeFrameSceneTests`, `ThemeTypeTests`, `ComponentKitViewTests` and the card's scene fixtures stay green (the layout did not move); the asset's values unchanged after the fixture.
3. **Registries, router, the screens' host.**
   - `AppShell/Runtime/AppScreens.cs` (the form of `AppActions.cs:14-28`): `Build()` makes the four registries from each owner's `Register(…)`; `Boot`, `Current`, `ResetStaticState`; AppShell's own registration: screens `start`, `main`, `explore`, `you`; overlay `settings` (hides the chrome). The Lab's other screens and overlays register with their owners' blocks.
   - `AppShell/Runtime/Router/AppRouter.cs : IScreenRouter`: one `RouterState`, every change through `RouterRule`, one `Changed(RouterChange)` per change; set as the port lower domains read (a static holder in Services.Ui beside `IScreenRouter`, a StaticState entry).
   - `AppShell/Runtime/Router/AppScreensHost.cs` (made at the first scene's load, `DontDestroyOnLoad`): one UIDocument on the scene's PanelSettings, sort order 10; root marked by `ThemeController.Apply` (`:66`); three layers: screens, overlays, entry. A screen's view is made lazily from a factory by key, entered and left with `UiMotion`. While the view is not `main`, an opaque ground covers the wall and the wall's documents take no input (the app's root picks first: `ScreenUIHit`).
   - The card tells the router its stop (`Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:97` `StopChanged` → `SheetTo`); one way in this part.
   - Android's back (the Input System's escape key) → `Back()`; nothing to go back to → the app goes to the background.
   - Acceptance: EditMode: each registry's `Problems()` empty; a planted unreached `Register` fails `CompositionRootGuardTests`; a script of `Go` / `Open` / `Back` through `AppRouter` gives the kit fixture's change lines. PlayMode: `Go("explore")` covers the wall with an empty screen and a tap does not reach a marker; `Back` returns; the card opened and closed moves the router's stop.
4. **`app/screens.json`; the launch.**
   - `AppShellRegistrations` (`:11-15`) gains `Screens = new WallDocumentFamily<AppScreensSettings>("app.screens", "app/screens.json", 1, "AppShell", WallDocumentScope.App)`; `AppScreensSettings` = the kit's five records as fields (`start`, `onboarding`, `settings`, `explore`, `main`) + `start.picture` (a media path; "" = the framework's stock tile picture).
   - `AppShell/Runtime/Onboarding/AppLaunchHost.cs`: after the first scene's load, `AppFlowRule.Launch(state, config, later, phone)`; applies `state.Changes` to the router; shows Start; the hold on a scheduler → `Hold`; Start's button → `StartGo`. This part: `PagesOn = false`, `MetricsOn = false`, `phone = Allowed`.
   - The launch's memory (`Visits`; the pages' `Visit`, `How`, `Skipped`) under `ts.guidance.*`, the `guidance` slice registered by Guide (a `GuideRegistrations.Register(slices)` line in `AppSaveSlices.Build`, `AppShell/Runtime/AppSaveSlices.cs:13-20`); New visitor clears it (a first run again).
   - `AppLaunch.Preset` (Real | Wall; a StaticState entry): Wall = straight home, no Start, no page, nothing asked. The two SetUpFixtures set Wall. In the Editor's own Play Mode: Real, unless the menu `TileStories > Dev > Play starts on the wall` is ticked (an EditorPref).
   - Acceptance (EditMode, a memory store): a fresh store → Start with its button; `StartGo` → home, the memory written; the next `Launch` → no button, `Hold` hands over; Start Off → home at once; New visitor → a first run again; the composed slices equal the reference for the built set. LivingRoom: no new file after open + Save.
5. **Start, the entry's backdrop, the loaders.**
   - `AppShell/Runtime/Onboarding/Screen/EntryBackdrop.cs` (the picture, the ramp, the two hills; kinds `start`, `figure`, `words`; the drift), `EntryHill.cs`, `StartView.cs`, `Entry.uss` (imported by the TSS), the ramp sprite beside them.
   - Start as `start.js:24-28`: eyebrow, title (Display XL), line, the loader's row (`TsTiles` + the loading line, when Loading lines is On), the Start button (a first run). Premium's words left-aligned (the Editorial voice class), Playful centred; the landscape split; the phone-landscape title at 0.85; the tablet's type.
   - The loader per style as `l2f/loading.jpg` and `f_loading.jpg`: Premium breathes; Playful hops, outlined, slightly tilted. The ring and the skeleton in the look's colours: built only if the kit lacks them and the budget holds (last in the stop order).
   - LivingRoom's picture: the Lab's draft `lab_src/assets/wall/lisbon_1755.jpg`, copied into the wall's media folder and set by the Picture row (a draft; the wall then has `Data/app/screens.json`).
   - The gallery's Start page shows `StartView` with fabricated words.
   - Acceptance: the walk (LOOK); words in PT and EN from the word service; the title and the line ≥ 4.5 : 1 on the real pixels behind them in the four looks (`ThemePixelSet` idiom); the picture still under Reduce motion; nothing clipped at text XL in the four formats.
6. **1.3.2 › Start from rows; the live push.**
   - The rows by `field`; a live applier for `app/screens.json` (the idiom of `LivePlayModeProfilesApplier.cs`); the row's demo: in Play Mode a change of Show Start, the hold or Loading lines shows on Start at once (the Editor asks the launch host to show Start again).
   - Acceptance (real window): each row's name and (i) = the index's; each edit one Undo, saved, reloaded; the dimmed Onboarding rows carry `M2b3`; `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests` green.
7. **Close.** Index edits; docs; LivingRoom scene open, no test scene left.

LOOK:
- Match `l2f/start.jpg` (16 cells) and `l2f/start_later.jpg` (16), `l2f/loading.jpg`, `l2f/f_loading.jpg` (frames 0-800 ms).
- Unity prints: Start first run × 4 looks × 4 formats (one grid per format); the later launch the same; the loader's strip per style; Start → the wall as frames; the pilot tablet's 800 × 1280 once; text XL once per format; the 1.3.2 part (dark skin, 880 + 620 pt), each row changed.
- Good means: the picture large and alive; one band, a smooth ramp, never a dark blob in light mode; the name the one focal point; loader and line one quiet row; Playful's hills layered and outlined, the button with its lip; equal gaps; nothing under the safe area.
- The walk table in the report.

TEST PLAN:
- Baseline: none (8dc7b48 + M2a3's report = green).
- Feature, per step:
  - 1: the four kit fixtures, `RulePurityTests`, `DataInertTests`, `AssemblyLevelTests`, `DomainShapeTests`;
  - 2: `GeneratedSheetSpecTests`, `ThemeUssStaleTests`, `ThemeParityTests`, `ThemeTokenGuardTests`, `PanelSettingsTests`, a new `AppFormatSceneTests` (PlayMode, the four frames), `ThemePixelSetTests`, `ThemeFrameSceneTests`, `ComponentKitViewTests`, `PoiCardSceneTests`;
  - 3: `AppRouterTests` (EditMode), `CompositionRootGuardTests`, `StaticStateGuardTests`, `StaticStateResetTests`, a new `AppScreensSceneTests` (PlayMode, LivingRoom);
  - 4: `AppLaunchTests` (EditMode), `AppSaveSlicesTests`, `WallDocumentFamilyTests`, `WallDataStoreTests`, `VisitorStateIsolationTests`;
  - 5: `StartViewTests` (PlayMode: the gallery page, then the real launch on LivingRoom with the preset Real, real input on Start), `UiKitGuardTests`;
  - 6: the 1.3.2 fixture (real window), `EditorRowBindingTests`, `EditorPartRegistryTests`, `render_index.py --check`.
- PlayMode fixtures per skill `unity-playmode-fixture`: real input ignoring focus, the run's frame untouched, a per-test `IsolatedVisitorState`, relative measures, the four frames through `FixedGameViewSize`.
- End: **one CORE** (`Core` PlayMode, then full EditMode). Shared ground: the panel's scale, the root's classes, boot's composition, the store's keys, the generated sheet.
- Gates: zero failures; new tests present by name, each seen red once; `persistentDataPath` untouched; captures opened and judged; times per run. FULL = the Architect's night run.

Stop when: 1-7 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 → 4 → 5 (Start, the tiles loader) → 7 → 6 → the ring and skeleton loaders. Past ~450 k tokens hand off the rest in that order (step 6 becomes M2b2's step 0). Step 2 is finished or reverted, never half (a half-moved panel breaks every print).

Docs: `proj_guides/DOMAIN_TEMPLATE.md` (a screen registers in its owner's `Register`; a view's shape; the format classes); file headers; `tools/structure/notes.tsv` for `Services/Runtime/Ui/Screens`, `AppShell/Runtime/{Router,Onboarding,Format,Rules,Data}`; `ctx.py --check`. Proposed lines in the report (the Architect edits): `_6.0` §2 (the router port's holder), §3 (`app/screens.json`; the `guidance` slice's launch keys); kit README §9.3 (the rules' folders), `AppShellSettings` (`picture`).

Out:
- **M2b2:** the consent, Hello, the pages' frame. **M2b3:** Choose, the camera. **M2b4:** the chrome, the card and the search per format, the full Back.
- **M3:** the AR session's states; pausing the wall under a covering screen.
- Paid calls: none. Git: none.

Decisions (taken; do not reopen):
- Panel units are dp; the Editor's Game view px are dp.
- One boot-made document with three layers; views in C# + USS; sheets through the TSS.
- The rules live under `AppShell/Runtime/Rules/`.
- The file is `app/screens.json`, one record.
- Tests start on the wall by a preset, not by wall data.
- Start waits for the hold and the wall's data.
- The router logs no metric (the v1 list has no screen event).
- Back with nothing open sends the app to the background.
- LivingRoom carries the Lab's draft picture.

Device-only (say "pending", never done; the next evening build): the tablet's real dp size and format (portrait and landscape); the rotation with the AR view; the safe area's padding on the real cut-out; the panel's scale against a ruler (a 48 dp button ≈ 7.6 mm); Android's back at the home.

Kit files placed: all of K4 (step 1).

WORKER MODEL: Fable + high. Shared patterns later parts copy: the format on the root, the screens' host and the view idiom, the entry's backdrop, the launch host, the launch preset. SUBAGENTS: Unity single owner; at most one read-only (which tests and tools read the PanelSettings' reference resolution or assume the stretched phone), Sonnet + medium.
Report: the round-close template + the walk table; the composed registries; the format classes at the four frames; the before / after of one card print at 390 × 844; each guard's planted case; the records added beyond the kit; exact paths; a one-line commit message. System notes: no.

---

## `And now: Unity block M2b2 -- AppShell · Consentimento e Olá`
Starts after M2b1 and (recommended) M2a6. GATE owed: `l2f/consent.jpg`, `consent_more.jpg`, `consent_guardian.jpg`, `consent_assent.jpg`, `hello.jpg`, `f_entry.jpg` opened; one Game-view capture of M2b1's Start per format.

Goal: after Start a visitor meets the consent as its own calm page (an adult alone; or a guardian, then the child), then Hello, where the 3D guide greets, then the wall. A No leaves no session file. The first pages have one frame every later page uses.

Replaces:
- `ComponentGalleryPages.cs:309-318` (Hello: a disc for Azu) and `:346-365` (the consent as a panel over the backdrop): **deleted**; the gallery shows the real views.
- M2a6's consent overlay at launch, if built (`M2a_brief.md:78`): **merged** into this page (one consent view; its launch call removed).
- `DevTools/Device/DevSettingsPanel.cs` (the consent's Yes / No buttons): **stay**, as the researcher's.

First open:
- **A fresh install:** Start → Start's button → the consent's page: an eyebrow, a title, "who may say yes alone" with the age, four short lines each with its symbol, Yes and No the same size side by side, and under them "More" and "A child, with an adult". Landscape: words left, buttons right.
  - More: the privacy sheet with its switch. A child: the guardian's page, then the child's own three lines.
  - Yes or No → Hello: the wall's picture as a clear band above, the 3D guide waving once then idling, "Olá!", its line, Let's go, Show me how it works, Skip; the dots and EN · PT at the top.
  - Let's go → the wall.
- **A later launch:** the loading Start, then the wall; the consent is asked again only if it was never answered.
- **POI Editor:** nothing new (the consent's words and ages: 1.7, M2a6; the First pages: Guide, M5c).

What the builder must read first (after "Shared"):
1. M2b1's report and its files: `AppLaunchHost.cs`, `EntryBackdrop.cs`, `StartView.cs`, `Entry.uss`, `AppScreensHost.cs`.
2. Kit: `Runtime/Rules/Consent/ConsentRule.cs:90-185` (`ConsentStep`, `ConsentTap`, `ConsentFlowRule.Tap`, `Lines`, `Words`) = Unity's `Services/Runtime/Rules/Consent/ConsentRule.cs`; `AppFlowRule.cs:216-300` (`StartGo`, `ConsentAnswered`, `PagesRun`, `PageNow`, `PagesStart`, `Next`), `:308-328` (`Skip`); README §8.5 F5, §9.5 F9, F10.
3. The study's side: `Services/Runtime/Study/StudySession.cs:59-112` (`Consent`, `Who`, `Answer`), `Services/Tests/EditMode/ServicesConsentTests.cs`, `AppShell/Tests/EditMode/AppStudyTests.cs` (No = no file).
4. The Lab: `lab_src/src/feedback/feedback.js:43-95` (the gate, the page, the child's steps, the privacy sheet), `feedback.css` (the last block, `.fb-page` on); `guidance/present.js:445-477` (`gdPgAzu`, `gdPagePaint`'s top, mid, foot), `present.css` (`.gdpg-*`), `screen/formats.css` (the block "the first pages and Who's exploring"), `mascot/azu3d.js:1-20` and `models.js` (the stand-in: `explorer`, clips `idle`, `wave`).
5. Components: `Services/Runtime/Ui/Components/Messages/TsDots.cs`, `Controls/TsSegmented.cs`, `TsSwitch.cs`, `Surfaces/TsSheet.cs`, `Buttons/TsButton.cs` (kinds main, outline, text), `Icons/UiIcons.cs` (the lines' symbols: list, close, sparkle, check, people).
6. Addressables as M1 used them: `Guide/Editor/VoicePackImporter.cs`, `Guide/Runtime/Data/VoiceSetManifest.cs`.

Traps I saw:
- **The consent shows after the router went home** (`StartGo`, `:216-230`): the page's ground must be there in the same frame Start leaves, or the wall flashes. The ground is at once; only the words rise.
- **The privacy sheet's On after a child's yes** re-runs the child's steps (finding F5), never an adult's yes.
- **`session start` is written at the Yes** (`StudySession.Answer`): the consent's page never logs before it.
- **The run is fixed at `PagesStart`:** turn the pages on with Choose's entry Off and the camera's page skipped by `phone = Allowed` (this part); M2b3 turns both on.
- **A kill mid-pages:** the memory is written only at the end (F10): the pages run again. Nothing of the screen resumes.
- **glTFast's clips** may import as legacy clips, not an Animator's *(unverified)*: read the imported asset before choosing how to play `wave` then `idle`.
- **One more camera** only while Hello shows: disable it with the page; its layer is rendered by no other camera.
- **`NoProfileLiteralsTests`:** Playful's hills on Hello are a class of the style in USS, never a style's name in C#.
- **Feedback has no runtime assembly** (M13): the consent's view lives in AppShell and reads Feedback's words by key.

Build (in order):
0. Any step handed over by M2b1.
1. **The first pages' frame.** `AppShell/Runtime/Onboarding/Screen/EntryPageView.cs` + rules in `Entry.uss`: the backdrop (kind `figure`: a clear band, 24 % of the height, 30 % on a landscape phone; kind `words`: faint behind the words, fainter still on a landscape phone); the top (`TsDots` with "Page n of m" for a screen reader; the language chip when the wall offers two or more languages); the body (the middle: a figure, a title, a line; the foot: buttons, Skip); per format: the reading column on a tablet portrait, split in two in a landscape (the figure and words, then the foot beside them at the thumb).
   - Acceptance: an empty page with fabricated words in the gallery, 4 looks × 4 formats, matches the frame of `l2f/hello.jpg` (positions, gaps); TalkBack order top → title → line → buttons (the reading order asserted).
2. **The consent's page.** `AppShell/Runtime/Onboarding/Screen/ConsentView.cs` over `ConsentFlowRule`: the adult's step (the age line, four lines with symbols; the study's line first in study mode), Yes (main) and No (outline) equal and side by side, the two links; the guardian's step; the child's step (three lines, its own words); More → the privacy sheet (three paragraphs, the switch).
   - The answer: `AppMetrics.Session.Answer(yes, who)`, then `AppFlowRule.ConsentAnswered`; the unprompted manager told `shown`, then `taken` or `notnow` (when its host exists).
   - The ages and the metrics switch through a small port (M2a6's record; the kit's defaults 18 / 13 and On without it).
   - Acceptance (EditMode + PlayMode, a temp root): No → no session file, nothing logged, Hello next; Yes → `app consent` then `session start`, `who` adult; child → guardian Yes → child Yes writes `who` "guardian + assent", and nothing before the child's Yes; the guardian's No or the child's No = No; More and back keeps the step; the switch Off after a Yes stops the file; each button one real-input test; PT and EN.
3. **Hello with the live guide.**
   - `Guide/Runtime/Mascot/Screen/MascotFigureView.cs`: the stand-in model (`lab_src/assets/mascot/explorer.glb`, copied to `Guide/Runtime/Mascot/Models/`, an Addressable) on its own layer, one camera → a RenderTexture sized to the figure's box → an element. It waves once on entering, then idles; still (its first frame) under Reduce and Calm; while it loads or if it fails, the still picture (`lab_src/assets/mascot/thumbs/explorer.png`).
   - Hello: the figure, `gd_pg_hello_t`, `gd_pg_hello`, Let's go (`Next`), Show me how it works (`Next(how: true)`: the memory keeps it; the walk is Guide's, M5b), Skip.
   - Acceptance: the figure is not blank (pixels differ from the ground inside its box) and moves (two frames differ) at Follow motion, and does not at Reduce; the camera is off after Hello leaves; the language chip changes every word on the page at once.
4. **The flow, wired.** The launch host: `MetricsOn` from the port, `PagesOn = true`; the entry layer shows the consent, then the page `PageNow` names; the pages' end writes the memory and leaves the wall.
   - Motion as `l2f/f_entry.jpg`: Start → consent (the words rise, the ground at once), Yes → Hello (fades), Hello entering (the figure, then the words, then the buttons, staggered).
   - Acceptance (PlayMode, LivingRoom, preset Real, real input): Start → Yes → Hello → Let's go → the wall, the router's lines equal the kit script's; Skip on Hello → the wall; killed on Hello and relaunched → the pages again; a later launch → no consent, no pages; New visitor → all again.
5. **The gallery's pages** (Hello, Consent) show the real views. **Close.**

LOOK:
- Match `l2f/consent.jpg`, `consent_more.jpg`, `consent_guardian.jpg`, `consent_assent.jpg`, `hello.jpg` (16 cells each), `f_entry.jpg`.
- Unity prints: each of the five × 4 looks × 4 formats; the strip Start → consent → Hello; Hello at text XL per format; the consent in PT (the longest words).
- Good means: the consent one calm page, four lines one idea each, nothing peeking from under it, Yes and No equal, the links always in view, nothing cut on a landscape phone; Hello: the guide the focal point on the clear band, the title never under it, the buttons at the thumb.
- The walk table in the report.

TEST PLAN:
- Feature, per step: 1 `EntryPageViewTests`; 2 `ConsentViewTests`, `ServicesConsentTests`, `AppStudyTests`, `StudySceneTests`; 3 `MascotFigureTests` (PlayMode), `UiMotionTests`; 4 `EntryFlowSceneTests` (PlayMode), `AppShellFlowTests`, `AppLaunchTests`; all: `UiKitGuardTests`, `StaticStateGuardTests`, `RenderTargetGuardTests`.
- End: **one CORE**. Shared ground: the session file's gate, the launch, the entry layer.
- Gates as M2b1.

Stop when: 1-5 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 4 → 3 (Hello with the still picture first, then the live model) → 5. Past ~400 k tokens: Hello ships with the still picture, and the live model is M2b3's step 0. Step 2 is finished or reverted, never half (a consent that records without asking is not shippable).

Docs: file headers; `notes.tsv` for `Guide/Runtime/Mascot`; proposed lines: `_6.0` §9 (the consent's place: after Start, its own page), kit README §8.4 (what M2a6 no longer builds).

Out: **M2b3:** Choose, the camera. **M5a / M5b:** the mascot's rig, voice, the walk after Show me how it works. **M13:** study mode's variant. **6 Jan:** the final model replaces the stand-in (one Addressable swapped). Paid calls: none. Git: none.

Decisions (taken): the consent is a view on the entry layer, not a router overlay; it lives in AppShell; the stand-in model is `explorer.glb`, an Addressable; Hello's fallback is the still picture; Show me how it works is recorded and does nothing more yet; the privacy switch after a child's yes re-runs the child's steps; without M2a6 the ages come from the kit's defaults through the port.

Device-only (pending): the model's frame cost on the tablet (the read-out stays under the frame budget on Hello); the Addressable's load in a build; TalkBack reading the consent's lines in order.

Kit files placed: none (uses K4's `AppFlowRule`, K3's `ConsentFlowRule`).

WORKER MODEL: Opus + high (hard wiring on M2b1's patterns). SUBAGENTS: at most one read-only (how M1 loads an Addressable, and what glTFast imports from `explorer.glb`), Sonnet + medium.
Report: round-close + the walk table; the consent's event lines per path; the frames' strip; exact paths; a one-line commit message.

---

## `And now: Unity block M2b3 -- AppShell · As perguntas e a câmara`
Starts after M2b2 and the Lab's items c, h, j (Hello → Choose → camera frames), l (boxes 3, 4). GATE owed: `l2f/who.jpg`, `choose_all.jpg`, `camera.jpg`, `camera_ask.jpg`, `camera_refused.jpg`, `first_wall.jpg` opened; `l2e/pages_camera.jpg`.

Goal: the first run is whole. After Hello the visitor picks the look (and, where the author asks them at the start, who is exploring, how long, interests), then meets the camera's page, the phone's own request, and either the wall or, refused, a way on without it. The phone's request never comes before its page.

Replaces:
- `ComponentGalleryPages.cs:319-345` (the gallery's Choose): **deleted**; the page shows `ChooseView`.
- The camera request at launch (ARFoundation's session asks as soon as it starts; no code asks today: no `Permission` call in the tree): **migrated** to the camera's page.
- **Stay:** `CardVisitorSettingsView` (M2b5 merges it); the dev panel.

First open:
- **A fresh install:** Start → consent → Hello → **Choose:** the quick icons (Light or dark, the language, the text size: one tap each), "Make the visit yours", the question Pick a look (Premium · Playful: the page restyles as it is picked), Let's go always in view, Skip. On LivingRoom's defaults only the look is asked.
  - → **the camera's page:** the camera pictogram, "Let me see the tiles", why and that nothing is recorded, Allow the camera → the phone's request → the wall.
  - Refused: "The camera is off": Open Settings, Try again, Explore without the camera (→ Explore, a title and the row "Turn on the camera"; its list is M2b6's).
- **The author sets Who's exploring to At the app's start:** it is asked on Choose; alone on its page when it is the only question.
- **POI Editor**, 1.3.2 › Onboarding: Layout (One page · One question per page); Ask the style; How long · Where to ask; Interests · Where to ask; Who's exploring · Where to ask. The two item lists dimmed "planned, M2b4".

What the builder must read first (after "Shared"):
1. M2b1's and M2b2's reports; `EntryPageView.cs`, `AppLaunchHost.cs`.
2. Kit: `AppFlowRule.cs:12-75` (`OnboardingFacts`, `OnboardingQuestions`, `ChooseRule`), `:287-376` (`Next`, `Pick`, `Skip`, the seven `Cam*`, `Again`); `AppShellSettings.cs:20-42` (`OnboardingSettings`); `Tests/EditMode/AppShellFlowTests.cs` (the 22 scripts' names); README §9.5 F15-F17.
3. The profile: `Services/Runtime/Profile/ProfileService.cs:91-110` (`Set`, `SetAsked`), `Services/Runtime/Data/ProfilesDefinition.cs` (the audiences, the depths), `Services/Runtime/Rules/Scope/ScopeDimension.cs`.
4. Actions: `Services/Runtime/Ui/Actions/ActionRecords.cs`, `ActionRegistry.cs`, `ItemListRule.cs`; `Card/Runtime/Sheet/CardActions.cs` (a domain's `Register`); `AppShell/Runtime/AppActions.cs:20-25`.
5. A device port's form: `Services/Runtime/Profile/IDeviceAppearance.cs` (the interface, the stand-in, Android's).
6. The Lab: `lab_src/src/screen/choose.js` (77 lines, whole), `start.css` (the Choose rules), `guidance/present.js:446-491` (the camera's page, the stand-in alert and Settings: Lab-only), `guidance/service.js` (`gdCam*`).
7. Components: `Services/Runtime/Ui/Components/Talk/TsChoice.cs` (list, grid), `Chips/TsChip.cs`, `TsChipRow.cs`.
8. The scene: `Apps/LivingRoom/LivingRoomScene.unity` (the `AR Session` object), `Apps/LivingRoom/Tests` (`LivingRoomSceneWiringTests`: what it pins).

Traps I saw:
- **ARFoundation asks for the camera when its session starts.** The session must not start before the page's Allow. Recommended: the wall scene's `ARSession` component saved disabled, enabled by the camera's gate once the permission is Allowed (a returning visitor: at once). If the request still comes early on the device *(unverified in the Editor)*: fall back to starting the XR loader by hand after the Allow, and say which held.
- **The Editor has no permission:** the port's stand-in answers what a test or the dev panel sets (default Allowed in the Editor's own Play Mode).
- **Android may stop asking** ("don't ask again"): the request returns refused at once; Try again then behaves as Open Settings.
- **Back from the phone's Settings** arrives as the app's focus: re-read the permission, then `CamBack`.
- **A style's name never appears in C#:** Choose's title is one word key; the Fun audience's cell carries the playful wording (Lab item c). The tilt of Playful's cards is USS on the style's class.
- **`Pick` and the profile are two writes:** the rule's state (`asked`, the audience) and `ProfileService.Set`; keep them in one method of the host.
- **Interests need the wall's topics:** no such data in Unity yet *(unverified)*: `WallHasInterests` false, the question never offered, its row bound.
- **How long's minutes** come from Routes' visit time (M10): the line under each option is absent until then.
- **Skip still asks the camera** (the kit's `gd8_skip`), and a refused camera never lands on the wall.

Index edits (yours): bind the five rows to `app.screens:onboarding.layout` (`one` | `each`), `.askStyle`, `.askLength`, `.askInterests` (`start` | `tour` | `never`), `.askAudience` (`start` | `card` | `never`); at close `builtBlocks` += `M2b3`, `indexParts` += `ap:onb`, `s8onb`.

Build (in order):
0. Any step handed over by M2b2.
1. **Choose.** `AppShell/Runtime/Onboarding/Screen/ChooseView.cs`: the head (the quick icons, the eyebrow, the title), the questions as sections in the author's order (`ChooseRule.Questions`), each in its own small view: Pick a look (`TsChoice` grid, the styles from the theme), Who's exploring (`TsChoice` list, the audiences from `app/profiles.json`, its note), How long (grid, the depths), Interests (chips, optional); the note "you can change this later"; the foot pinned (Let's go, Skip). One page, or one question a page (`ChooseRule.Run`); Who's exploring alone = its own page (`l2f/who.jpg`).
   - `OnboardingQuestions.Register(sections, facts)` at boot; a pick → the host's one method (`AppFlowRule.Pick` + `ProfileService.Set(…, SettingsSource)`; Who's exploring also `SetAsked(true)`).
   - Acceptance: the look's pick restyles the page in the same frame and logs one `profile change`; Let's go on a page that asked Who's exploring with no pick keeps the default and marks it asked; the 1296 where-to-ask cases stay green (the kit's test); `l2f/choose_all.jpg` with the four questions on (a test-owned copy of the record).
2. **The quick icons.** `AppShell/Runtime/AppShellActions.cs`: `mode`, `language`, `text_size` registered in `AppActions.Build`; each one tap, its words the state now; the language offered only with two or more. The chips through `ItemListRule` over `onboarding.quickIcons`.
   - Acceptance: one real-input test per icon; the language chip absent on a one-language wall; `ActionRegistryTests` green (icon + word each).
3. **The camera.** `Services/Runtime/Device/ICameraPermission.cs` (the phone's state; ask; open the app's settings; a stand-in; Android's through `UnityEngine.Android.Permission` and an intent, the form of `IDeviceAppearance.cs:28-33`); `AppShell/Runtime/Onboarding/Screen/CameraPageView.cs` (the figure page: the pictogram, title, line, Allow; refused: the off pictogram, its words, Open Settings, Try again, Explore without the camera); the host wires `CamAsk` → the request → `CamAnswer`; `CamSettings` / `CamBack`; `CamRetry`; `CamExplore`. `Launch` now gets the phone's real state; the camera's gate starts the AR session.
   - The Explore screen gets its head: the title and, while the camera is refused, the row "Turn on the camera" (asks again, else opens the settings).
   - Acceptance (PlayMode, the stand-in): the kit's 22 scripts' paths through real input: allowed → the wall; refused → the off page; Try again allowed → the wall; Explore without the camera → Explore, `Home` is Explore; Skip on Hello → the camera's page still comes; the camera already allowed → no camera page; the pages Off → the request alone. The AR session is not enabled before Allowed (asserted on the component).
4. **The end and the welcome again.** The pages' end → the memory; `Again` exposed for Settings (M2b5).
   - Acceptance: after the run a relaunch is a later launch; `Again` runs the pages without asking an allowed camera.
5. **1.3.2 › Onboarding from rows.** The five rows by `field`; the live push; each row's demo shows Choose in Play Mode with the row's effect.
   - Acceptance (real window): names and (i) = the index's; each edit one Undo; Layout `each` gives one page per asked question on the phone; the two lists dimmed `M2b4`.
6. **The gallery's Choose page** shows `ChooseView`. **Close.**

LOOK:
- Match `l2f/who.jpg`, `choose_all.jpg`, `camera.jpg`, `camera_refused.jpg`, `first_wall.jpg` (the wall after Allow; its bar is M2b4's); `camera_ask.jpg` is the Lab's stand-in for the phone's own dialog (not built).
- Unity prints: each × 4 looks × 4 formats; Choose scrolled with the foot pinned; Choose at text XL in a landscape phone; the frames Hello → Choose → camera → the wall (the Lab's item j).
- Good means: Let's go never scrolls away; on a landscape phone the title is not under anything and the questions scroll in their own column; Playful's cards tilted a little, alternately; the camera's page one calm figure page, its three ways on in the refused state equal in weight but ordered.
- The walk table in the report.

TEST PLAN:
- Feature, per step: 1 `ChooseViewTests`, `AppShellRegistryTests`, `ProfileServiceTests`; 2 `ActionRegistryTests`, `ItemListRuleTests`; 3 `CameraFlowSceneTests` (PlayMode), `AppShellFlowTests`; 4 `AppLaunchTests`; 5 the 1.3.2 fixture, `EditorRowBindingTests`; all: `UiKitGuardTests`, `NoProfileLiteralsTests`, `StaticStateGuardTests`.
- End: **one CORE**. Shared ground: the profile's picks, the action registry, the AR session's start, the launch.
- Gates as M2b1; `LivingRoomSceneWiringTests` green after the scene's one change.

Stop when: 1-6 built, every acceptance shown, CORE green. **Budget stop order:** 3 → 4 → 1 (the look first, then who, how long, interests) → 2 → 5 → 6. The camera first: it is the part no visitor can skip. Past ~430 k tokens: the unbuilt questions stay never offered (their rows bound), the quick icons go to M2b4. Step 3 is finished or reverted, never half.

Docs: file headers; `notes.tsv` for `Services/Runtime/Device`; proposed lines: `_6.0` §8 (the camera's permission text and its denied path, built), §9 (the camera line's wording).

Out: **M2b4:** the two item lists' Editor rows; the wall's first message is Guide's (M5c). **M2b6:** Explore's list. **M5a:** the picked depth's line said aloud. **M10:** the minutes. Paid calls: none. Git: none.

Decisions (taken): the camera's page is built as printed, the demo later (D3); the AR session waits for the Allow; refused lands on Explore with one row to ask again (D4); the Editor's permission is a stand-in; interests and the minutes wait for their data; a word never follows the style.

Device-only (pending; the Wed 16 Dec build for Thu 17 Dec): the phone's request appears only after the page's Allow; Deny, then Open Settings, the switch, back → the wall; "don't ask again"; the AR view starts within the loader's time after Allow; a later launch with the camera allowed shows no page.

Kit files placed: none (uses `ChooseRule`, `OnboardingQuestions`, `AppFlowRule.Cam*`).

WORKER MODEL: Opus + high. SUBAGENTS: at most one read-only (what pins the `AR Session` object's state in tests and tools), Sonnet + medium.
Report: round-close + the walk table; the camera's paths with the router's lines; which AR-start route held; exact paths; a one-line commit message.

---

## `And now: Unity block M2b4 -- AppShell · A parede: barra de ações e o cartão nos formatos`
**Look to match since V1 (2026-12-03):** the prints in `_4.2_TileStories_Lab/design_review/v1_validacao.html` win over `l2f/card_half.jpg` / `card_full.jpg` (those show a bug: "Stories here" above the hero, no title at Half). V1's Lab fixes to port: the hero first (`card/sections.js` `cardAfterHero`), the landscape side sheet closes sideways (`phone/sheet.js` `stopTop`), Peek opens the side sheet in landscape (`screen/router.js` `stopFor`), the search ellipsis, the offer lifted only by what is under it (`guide/controls.js` `placeStopUi`), Shape · Full width on the rail and tablet, the Mini player "Under the search" at the search's width. Starts only after the developer validates V1.

Starts after M2b3 and the Lab's round L3d (items d, e, f, j: the card's side sheet frames). GATE owed: `l2f/wall.jpg`, `first_wall.jpg`, `search.jpg`, `card_half.jpg`, `card_full.jpg`, `notice.jpg`, `mini.jpg` opened; "before" captures of the wall and the card at the four frames.

Goal: the wall's screen is laid out for the four formats: the action bar (an item list of the app's actions; a rail on a landscape phone), the search at the leading edge, the card a side sheet in both landscapes and a centred column on a tablet's portrait. The live wall keeps ≥ 75 % of the screen, ≥ 55 % beside a card. The router and the card move together, and Back does what a visitor expects.

Replaces:
- The card's full-width sheet on every screen (`Card/Runtime/Sheet/Screen/PoiCardSheetView.cs`, `PoiCard.uss`): **migrated** to the format's sheet (rules keyed on `ts-fmt-*`; the stops' rule unchanged in a portrait).
- `Card/Runtime/Sheet/Screen/PoiCardHost.cs:153` (the card tells the search to step aside): **merged** into the one chrome rule (`RouterRule.ChromeShows`).
- **Stay:** the card's own nav bar (`Card/Runtime/Navigation/Screen/NavBarView.cs`: the card's sections; a different thing from the action bar); `SearchUIHost`'s behaviour; the 35 quarantined card tests (their count must not rise: `TestKit/EditMode/RedesignQuarantine.cs`).

First open:
- **The wall:** the search at the top (portrait) or the leading edge at the format's width (landscape, tablet); at the foot the action bar: Explore · You (the guide's ✦ joins its raised middle slot when Guide registers it), floating; glass in Premium, solid in Playful; centred at 560 on a tablet; a rail at the trailing edge on a landscape phone.
- **A marker tapped:** the card: portrait phone as today; landscape: a side sheet at the trailing edge (360 on a phone, 440 on a tablet) with the wall live beside it; tablet portrait: a centred column of 640. The bar hides while a card, an overlay or a tour covers the wall.
- **Back:** closes the top overlay, then the card, then returns to the screen before; at the home, the app goes to the background.
- **POI Editor**, 1.3.4 Main AR screen › Action bar › Buttons: the list is its rows (Explore, The guide's ✦, You: reorder, On / Off, icon, words on the item; + Add from the app's actions; a warning over five); Fill · Labels · Shape as design cells under the scope bar. 1.3.2 › Onboarding › Questions and Quick icons: the same list row.

What the builder must read first (after "Shared"):
1. M2b1's report; `AppScreensHost.cs`, `AppRouter.cs`, `AppFormatHost.cs`.
2. Kit: `RouterRule.cs:43-148` (`SheetTo`, `Back`, `CardStop`, `ChromeShows`, `ActionBarRule`); `FootControlSlot.cs`; `ScreenFormatRule.cs:184-200` (`SideSheet`, `WallShareWithCard`); `AppShellSettings.cs:76-89`; README §9.5 F11, F13, F14; PORT_MAP §23.2, §23.5.
3. The card's sheet: `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:85-105, :259-300, :436-470, :546-565`, `SheetDrag.cs`, `PoiCard.uss`, `CardTokens.uss`; `Card/Runtime/Rules/` `SheetStopRule`; `PoiCardHost.cs:140-160`; `TestKit/EditMode/RedesignQuarantine.cs`.
4. The wall's chrome today: `Find/Runtime/Screen/Search/SearchUIHost.cs:41-60, :193-201`, `SearchUI.uss`; `Wall/Runtime/Zoom/Screen/ZoomControlView.cs`; `WallTime/Runtime/Control/Screen/TimeControlView.cs`; `Find/Runtime/Screen/Minimap/MinimapView.cs`.
5. Item lists: `Services/Runtime/Ui/Actions/ItemListRule.cs`, `ActionRecords.cs`; `PoiEditor/Editor/Kit/POIEditorToolWindow.ItemListField.cs` (`DrawItemListField`, `:22`); `PoiEditor/Editor/Kit/EditorRowDrawers.cs` (M2a2's `List` drawer: the accordion to follow); `Services/Editor/Design/DesignRows.cs` (design cells under the scope bar).
6. The Lab: `lab_src/src/screen/main.js:1-40` (the parts, `MAIN_BAR_LOOK`, `mainOn`, `mainBarItems`), `main.css`, `components/nav.js` + `nav.css` (67), `screen/formats.css` (the card's and the main screen's blocks), `editor/kit.js` (`itemList`).
7. The theme's knobs: `Services/Runtime/Ui/Theme/ThemeTable.cs` (`KnobOrder`), `Theme/Rules/ThemeCellRule.cs`.

Traps I saw:
- **Two bars, two names.** "Action bar" = the app's (`TsNavBar`, new, kit); "nav bar" = the card's sections (`NavBarView`, stays). Never merge them.
- **The card's stops are code,** not only USS (`SheetDrag`, `SheetStopRule`): in a landscape the sheet has no vertical stops; it is open or closed, full height. Read before changing; a portrait's behaviour and its tests must not move.
- **35 tests are quarantined against the card's redesign:** this part re-lays the sheet, it does not restyle the card. A quarantined test that now passes is listed, not silently re-enabled.
- **The row model has no item-list row** (the index's `itemList` kind is drawn by no row drawer; `DrawItemListField` is called by hand). This part gives the kind its drawer, for `ItemRef` lists over the action registry and for `SectionItem` lists over the section registry.
- **The ✦ is Guide's action** (`menu`): unregistered today, so `ItemListRule` skips it and the bar shows two buttons (the least it shows with: `ActionBarRule.Least`). No stand-in button.
- **The bar ignores nothing:** an action's `offers` is respected (finding F13), unlike the Lab's bar.
- **The bar's three look cells** need knobs the theme table may not have *(unverified: `ThemeTable.KnobOrder`)*: if absent, the bar takes each style's own values in USS and the three rows stay dimmed with their block; say so.
- **One control at the foot:** the time control opens through the slot; the loupe and the city bar join with their blocks.
- **The 75 % / 55 % gate is measured,** not argued: the union of the chrome's boxes over the screen's area, at the four frames.

Index edits (yours): bind `action-bar` to `app.screens:main.buttons`; the two onboarding lists to `app.screens:onboarding.questions` and `.quickIcons`; the bar's three cells (if the knobs exist); at close `builtBlocks` += `M2b4`, `indexParts` += `ap:main`, `ap:bar`.

Build (in order):
0. Any step handed over by M2b3.
1. **`TsNavBar`** (`Services/Runtime/Ui/Components/Nav/TsNavBar.cs` + `Nav.uss`, imported by the TSS; from `components/nav.js`): items (icon + words), the raised middle slot, Fill (glass · solid), Labels, Shape (floating), a column form for the rail; pressed and focus states; targets ≥ the token. A page of it in the gallery's kit.
   - Acceptance: `ComponentKitViewTests` grows its case (4 looks); the rail's items stack; words too long wrap or hide by Labels, never clip.
2. **The wall's chrome.** `AppShell/Runtime/Main/Screen/MainChromeView.cs` on the app's document: the bar from `ItemListRule` over `main.buttons` + `ActionBarRule` (cap 5, least 2, the ✦'s slot only when it shows); AppShell's actions `explore`, `you`, `settings` registered; one `ChromeShows` answer hides the bar and tells the search to step aside. Per format (`formats.css`): the bar centred at `--ts-fmt-bar-max` on a tablet; a rail on a landscape phone with the zoom buttons and the minimap stepping away; the search and the notices' dock at the leading edge at `--ts-fmt-search` in a landscape and on a tablet.
   - Acceptance (PlayMode, LivingRoom): the bar shows on the wall, hides with a card open, an overlay open, off the wall; Explore's button goes to Explore; six on shows five and the Editor warns; the kit's 448 chrome cases stay green.
3. **The card in the formats, with the router.** Landscape: the side sheet at the trailing safe edge, `--ts-fmt-side-sheet` wide, full height, rounded at its leading corners, its edge shadow a sprite; tablet portrait: `--ts-fmt-column` centred; the card's nav bar follows the sheet. The router's stop and the card's are one (the card's change → `SheetTo`; the router's → `SetStop`, `:546`); `CardStop` picks the opening stop.
   - Acceptance: `WallShareWithCard` = 57 % (landscape phone) and 63 % (landscape tablet); measured uncovered wall ≥ 75 % with no card and ≥ 55 % with one, at the four frames; at 390 × 844 every card scene fixture green unchanged; the quarantine's count not higher; a drag in a landscape closes sideways or by the X (as the Lab's print), never to a "peek".
4. **Back, whole.** Top overlay → the card → the screen before → the background; one test per level.
5. **The foot's one control.** `FootControlRegistry` composed in `AppScreens`; WallTime registers `time`; the time control opens and leaves through `FootControlSlot` (`Open`, `Close`, `ScreenChanged` on every router change).
   - Acceptance: leaving the wall's home closes it unless a scene holds it; a second control (a test's) takes the slot and the first leaves.
6. **The item-list row.** The row model draws the `itemList` kind: the list is its accordion (collapsed rows = the table), each item with its On, icon, words (M2a3's words row) and, for a section, its own rows inside it; add from the registry by scope; reorder; one Undo each; over the cap = a warning, never a lock. Rows: 1.3.4 Action bar › Buttons; 1.3.2 Questions, Quick icons; the bar's Fill · Labels · Shape.
   - Acceptance (real window): add, remove, move, switch: one Undo each, saved, reloaded, the phone follows in Play Mode; a question's Where to ask sits inside its item; one real test per control.
7. **Close.**

LOOK:
- Match `l2f/wall.jpg`, `first_wall.jpg`, `search.jpg`, `card_half.jpg`, `card_full.jpg`, `notice.jpg` (the dock's place), `mini.jpg` (the place only; the Mini player is M5a's).
- Unity prints: the wall × 4 looks × 4 formats; the card half and full the same; the bar pressed; the rail; the card's side sheet entering and leaving as frames (the Lab's item j); the wall with the search open on a tablet.
- Good means: one calm bar, floating, the wall the picture; nothing under the rail or the safe area; in a landscape the wall and the card read as two panes of one design, never a phone card stretched; the selected marker still in view beside the sheet.
- The walk table in the report.

TEST PLAN:
- Feature, per step: 1 `ComponentKitViewTests`, `UiKitGuardTests`; 2 `MainChromeSceneTests` (PlayMode), `AppShellRegistryTests`, `AppShellRouterTests`, `ActionRegistryTests`, Find's search scene fixture; 3 `CardFormatSceneTests` (PlayMode, four frames), `PoiCardSceneTests`, `PoiCardLayoutSceneTests`, `SectionSheetSceneTests`, `RedesignQuarantine`'s own test; 4 `AppRouterTests`; 5 WallTime's control scene fixture; 6 the item-list fixture (real window), `EditorRowDrawersTests`, `EditorRowBindingTests`.
- End: **one CORE**. Shared ground: the card's sheet, the search's top, the row model.
- Gates as M2b1 + the quarantine count and the two wall shares in the report.

Stop when: 1-7 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 → 4 → 6 (the action bar's list first, then the onboarding's two) → 5 → the bar's three cells. Step 3 is finished or reverted, never half.

Docs: `proj_guides/DOMAIN_TEMPLATE.md` (an action for the bar; a foot control); `notes.tsv` for `Services/Runtime/Ui/Components/Nav`, `AppShell/Runtime/Main`; proposed lines: `_6.0` M2b gate (the two measured shares), kit (`MAIN_BAR_LOOK`'s home).

Out: **M3:** labels yielding to the rail and to an open control; the hint when the wall is out of view; the minimap's rule. **M5a:** the ✦, the Mini player. **M10:** the search's map and filters per format. **M2b10:** the card's restyle and its quarantine. Paid calls: none. Git: none.

Decisions (taken): the action bar is a new kit component, the card's nav bar stays; in a landscape the card is open or closed; the ✦ has no stand-in; the gate is measured; the item-list row serves both registries.

Device-only (pending): the rail and the side sheet on the tablet turned by hand mid-card (the card stays open, the place the same); one-hand reach of the bar on the tablet; the frame time with the card beside the live wall.

Kit files placed: none (uses `RouterRule`, `ActionBarRule`, `FootControlSlot`, `ScreenFormatRule.WallShareWithCard`).

WORKER MODEL: Fable + high. Shared patterns later parts copy: the action bar, a sheet per format, the item-list row. SUBAGENTS: at most one read-only (every caller of the card sheet's stop and of `SetTopCoveredByCard`), Sonnet + medium.
Report: round-close + the walk table; the two shares measured per frame; the quarantine's count before / after; exact paths; a one-line commit message.

---

## `And now: Unity block M2b5 -- AppShell · Definições e Ajuda e sobre`
Starts after M2b4 and the Lab's items g, j (Settings' sheet frames). GATE owed: `l2f/settings.jpg`, `help.jpg`, `consent_more.jpg` opened; a capture of the card's gear panel today.

Goal: one Settings for the whole app, opened from the card's gear (and from You in M2b6): the visitor's own choices in areas the author orders, each control writing the one profile; Help and about with the privacy sheet, the welcome again, the session's id and version, and New visitor.

Replaces:
- `Card/Runtime/Sheet/Screen/CardVisitorSettingsView.cs:14` (the card's small panel: Language, Light / Dark) and its opening in the card's overlay layer: **merged** into Settings; the file and its styles in `Card/Runtime/Navigation/Screen/Navigation.uss` deleted, its tests rewritten on the overlay.
- `ComponentGalleryPages.cs:366-386` (the gallery's Settings): **deleted**; the page shows the real view.
- **Stay:** the dev panel's New visitor (the researcher's); `UiCueService.SoundsOn` / `VibrationOn` (`Services/Runtime/Ui/Cues/UiCueService.cs:39, :46`): Settings' switches write them.

First open:
- **The card's gear → Settings:** a sheet (full on a phone; a centred column of 560 in a landscape, 560 on a tablet), its head with a close; areas in the author's order:
  - **Your visit:** Who's exploring (the audiences), How long (the depths);
  - **Look and reading:** Style, Light or dark (Light · Dark · Phone), Text size (Phone · S · M · L · XL), Language (two or more, when the author allows);
  - **Sound and motion:** Sounds, Vibration (each only while the app uses its channel), Reduce motion;
  - **Help and about:** See the welcome again, Privacy, the session's id and the version stamp, New visitor (one confirm: Start again · Cancel).
  - Absent until their owners build them: On the wall (M3), The guide (M5), Downloads (M2a4), About's credits (M2a5).
- **Adaptive Off** (the researcher's): the profile's controls are drawn disabled with one line why.
- **POI Editor**, 1.3.3: Settings › Areas (the list: order, On / Off; Look and reading and Sound and motion fixed, with the reason); Visitor may change the language; Settings button on the card's top bar; Help and about; New visitor.

What the builder must read first (after "Shared"):
1. M2b4's report (the item-list row, `TsNavBar`); `AppScreensHost.cs` (the overlays' layer).
2. Kit: `ScreenRegistries.cs:94-200` (`SectionDef`, `SectionRegistry`, `SectionRule.Shown`, `Problems`); `AppShellSettings.cs:44-58`; `RouterRule.cs:127` (`SettingsHost`); `LabShell.cs` (the areas' owners); README §9.5 F12.
3. The profile and the study: `ProfileService.cs`, `AppShell/Runtime/AppProfileHost.cs`, `AppShell/Runtime/AppStudy.cs:25` (`NewVisitor`), `Services/Runtime/Study/StudySession.cs:65-84` (`SessionId`, `Stamp`, `Adaptation`), `Services/Runtime/Saves/VisitorReset.cs`.
4. The card's panel being merged: `CardVisitorSettingsView.cs`, its caller in `PoiCardSheetView.cs` (`LanguageRequested` `:88`, `ModeRequested` `:91`), `PoiCardHost.cs:140-160, :240-290`.
5. The Lab: `lab_src/src/phone/settings.js` (99 lines, whole), `screen/formats.css` (the Settings block), `feedback/feedback.js:80-92` (the privacy sheet).
6. Components: `Surfaces/TsSheet.cs`, `TsDialog.cs`, `Controls/TsSegmented.cs`, `TsSwitch.cs`, `Lists/TsListRow.cs`.

Traps I saw:
- **A fixed area is never dropped** (F12): Look and reading and Sound and motion show even when the list lacks them; the Editor warns.
- **Never a switch that does nothing:** an area or a control shows only when its feature reads it (D7).
- **Language shows the wall's languages by their own names;** "Phone" is a pick, not a language.
- **New visitor ends the session, clears the slices, then the launch runs as a first run** (Start, the consent, the pages): call `AppStudy.NewVisitor()`, then the launch host; never clear by hand.
- **The card's language and mode picks already live in the profile** (M2a2): the merge deletes a view, not state.
- **A segmented control too wide for its words becomes a list** (the kit's rule: `TsSegmented`): PT's words are the longest; print PT.
- **Settings draws over `main` and `you` only** (`SettingsHost`).

Index edits (yours): bind `areas` to `app.screens:settings.areas`; `the-settings-panel.language` to `app.screens:settings.language`; `help-and-about` to `app.screens:settings.help`; the card's `button` row keeps its card field; at close `builtBlocks` += `M2b5`, `indexParts` += `ap:set`, `s5settings` (`set:help` is built).

Build (in order):
0. Any step handed over by M2b4.
1. **The overlay.** `AppShell/Runtime/Settings/Screen/SettingsView.cs` + `Settings.uss`: `TsSheet` at full, its body a ScrollView of the areas `SectionRule.Shown(settings.areas, sections, "settings")` gives; an area = a heading (icon + words) over its groups (a label in the caps role over its control). Opened by the action `settings` and by the card's gear through the router's port; closed by its X, Back, a tap outside on a tablet.
   - Acceptance: opens over the wall and over the card; the chrome hides; Back closes it first; the areas follow the list's order; a fixed area absent from the list still shows.
2. **Your visit; Look and reading; Sound and motion.** Registered by AppShell (`visit`, `look` fixed, `sound` fixed). Each control reads `Resolved` and writes `Set(…, SettingsSource)`; Sounds and Vibration write the visitor's two keys; Reduce motion the profile's motion.
   - Acceptance (PlayMode): each control one real-input test: the style restyles the whole app in the frame; the mode, the text step and the language likewise; one `profile change` each; Adaptive Off → disabled, the line shown, no write; Sounds Off silences the next cue (`UiCueService.Last`).
3. **Help and about.** Registered by AppShell (`help`, its switch the author's): See the welcome again (`AppFlowRule.Again` through the launch host), Privacy (M2b2's sheet), the id and the stamp as two quiet lines, New visitor (`TsDialog`: Start again · Cancel).
   - Acceptance: New visitor → the consent, the profile, the card's and the search's state cleared, the packs and the study's switches kept, a new session id, Start again as a first run; Cancel changes nothing; one test per button.
4. **The card's gear.** Opens Settings; `CardVisitorSettingsView` and its styles deleted; its tests moved to the overlay.
   - Acceptance: no reference to the deleted type; the card's language and mode still follow a pick made in Settings (the card's theme and language scene fixtures green).
5. **1.3.3 from rows** (the list by M2b4's row; three plain rows; New visitor's action row = the Editor's Forget, one contract). **The gallery's page.** **Close.**

LOOK:
- Match `l2f/settings.jpg`, `help.jpg` (16 cells each), `l2e/settings.jpg` for the areas' rhythm.
- Unity prints: Settings top and scrolled × 4 looks × 4 formats; PT; text XL; the confirm; Adaptive Off; the sheet entering and leaving as frames (item j).
- Good means: one column of areas at the controls' width, a segmented control never stretched across a tablet; headings quiet, controls aligned; nothing piled; the sheet a calm surface over a dimmed wall.
- The walk table in the report.

TEST PLAN:
- Feature: 1 `SettingsViewTests`; 2 `SettingsSceneTests` (PlayMode), `ProfileServiceTests`, `AppProfileHostTests`, `UiCueTests`; 3 `AppStudyTests`, `EntryFlowSceneTests`; 4 `PoiCardThemeSceneTests`, `PoiCardSceneTests`, `DetailCardEditorTabTests` (the Forget cases); 5 the 1.3.3 fixture, `EditorRowBindingTests`.
- End: **one CORE**. Gates as M2b1.

Stop when: 1-5 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 → 4 → 5. Step 4 is finished or reverted, never half.

Docs: `DOMAIN_TEMPLATE.md` (a Settings area: its owner registers it, with its own switch); `notes.tsv` for `AppShell/Runtime/Settings`.

Out: the areas of M3, M5, M2a4; About's credits (M2a5); Interests and the minutes (M10). Paid calls: none. Git: none.

Decisions (taken): one Settings, the card's panel merged; areas absent until their owner registers (D7); New visitor restarts the launch; the id and the stamp are plain lines.

Device-only (pending): TalkBack through the areas; the phone's font scale under Text size = Phone.

Kit files placed: none (uses `SectionRule`).

WORKER MODEL: Sonnet + high (rows and controls on M2b1's and M2b4's patterns). SUBAGENTS: one read-only (the callers and tests of `CardVisitorSettingsView`), Sonnet + medium.
Report: round-close + the walk table; the areas registered and by whom; exact paths; a one-line commit message.

---

## `And now: Unity block M2b6 -- AppShell · Explorar e Tu`
Starts after M2b5 and the Lab's items d, g, i. GATE owed: `l2f/explore.jpg`, `you.jpg` opened.

Goal: Explore lists what the wall holds and is the app's home without the camera: a place opens its card at Full and closing returns to Explore. You shows who is exploring and leads to Settings. Both lay out in columns on a landscape and a tablet.

Replaces: M2b3's bare Explore head: **grows** into the screen. Nothing else exists to replace (no Explore or You in Unity today).

First open:
- **The bar's Explore:** the title; Places, grouped by the wall's sections, each the place's row (picture, name, a line); a tap opens its card. Tours, Stories, Games, My list join when their owners register. Without the camera: the same screen is home, with "Turn on the camera" at its head.
- **The bar's You:** a panel with the avatar, the title, a line, three chips (the audience, the depth, the style) and Change; a tap opens Settings. Numbers and My list join with the album and the routes (D6).
- **Landscape and tablet:** sections in columns (two on a landscape phone and a tablet portrait, three on a tablet landscape).
- **POI Editor**, 1.3.6 Explore › Sections (the list, one order per audience under the scope bar's Audience; Places' own switch inside its item); 1.3.3 › You (its rows dimmed with their blocks).

What the builder must read first (after "Shared"):
1. M2b4's and M2b5's reports (the item-list row, the overlays).
2. Kit: `AppFlowRule.cs:64-74` (`ExploreSections`), `AppShellSettings.cs:60-76`, `RouterRule.cs:62-70, :121-125` (`SheetTo` without the camera, `CardStop`, `Home`); `AppShellRouterTests.cs`.
3. The places' data and rows: `Find/Runtime/Screen/Results/ResultsListView.cs` (a place's row today), Find's search index (`ctx.py Find`), `Card/Runtime/Sheet/CardActions.cs` (Open the card), the selection bus (`SelectionEventBus`).
4. The Lab: `lab_src/src/screen/explore.js` (91, whole), `screen/you.js` (63) + `you.css`, `screen/formats.css` (the "Explore and You" block).
5. Components: `Lists/TsListRow.cs`, `TsTile.cs`, `Surfaces/TsPanel.cs`, `Chips/TsChip.cs`, `Messages/TsProgress.cs`.

Traps I saw:
- **Without the camera the card has no closed stop:** closing it returns where it came from (Explore when nowhere). The wall is never drawn there.
- **A place's row exists in Find:** reuse it or move it to the kit (search before creating); two rows for one place = a defect.
- **The order per audience is a `[Scoped]` field** (M2a3's): if `[Scoped]` has not landed, one order for all and the row says so.
- **Explore's search is Find's field** (M10): its switch stays dimmed; the wall's search is unchanged.
- **You's playful wording follows the audience,** never the style (item c).
- **A section with no registered owner is simply absent** (the rule), never an empty heading.

Index edits (yours): bind `where-it-sits` to `app.screens:explore.sections`, `places` to `app.screens:explore.places`; at close `builtBlocks` += `M2b6`, `indexParts` += `ap:explore`, `ap:you`.

Build (in order):
0. Any step handed over by M2b5.
1. **Explore.** `AppShell/Runtime/Explore/Screen/ExploreView.cs` + `Explore.uss`: the head; the sections `SectionRule.Shown(ExploreSections.For(explore, audience), sections, "explore")` gives, each a heading over its rows; AppShell registers `place` (every place shown to this visitor, by the wall's sections; a place not ready carries its badge). Columns at `--ts-fmt-col` on a landscape and a tablet.
   - Acceptance: LivingRoom's places listed under their sections; a place hidden from this audience absent; Fun's order differs from Expert's when the record says so; the Places switch Off removes the section.
2. **A place opens its card.** A row → the card's action at `CardStop` (Full without the camera); closing → `SheetTo` returns to Explore; with the camera the card opens on the wall at the wall's stop.
   - Acceptance (PlayMode, the camera's stand-in refused): home is Explore; a row opens the card at Full; the X returns to Explore, the list's scroll kept; Back likewise; "Turn on the camera" → allowed → the wall is home.
3. **You.** `AppShell/Runtime/You/Screen/YouView.cs` + `You.uss`: the head panel, the chips from the resolved profile, Change → Settings; a `YouScreenSettings` (`stats`, `saved`) in `AppScreensSettings`; the sections for stats, My list and the collection are slots their owners fill.
   - Acceptance: the chips show the visitor's audience, depth and style and follow a change made in Settings at once; close goes back.
4. **1.3.6 and You from rows. Close.**

LOOK:
- Match `l2f/explore.jpg`, `you.jpg` (16 cells each).
- Unity prints: each × 4 looks × 4 formats; Explore without the camera; Explore scrolled; text XL; the screens entering from the bar as frames (item j).
- Good means: pictures large and even, one rhythm of rows, columns of equal width, nothing under the bar or the guide's button (item d's decision); You one calm panel, not a form.
- The walk table in the report.

TEST PLAN:
- Feature: 1 `ExploreViewTests`, `AppShellRegistryTests`; 2 `ExploreSceneTests` (PlayMode), `AppShellRouterTests`, `PoiCardSceneTests`; 3 `YouViewTests`; 4 the 1.3.6 fixture, `EditorRowBindingTests`.
- End: **one CORE**. Gates as M2b1.

Stop when: 1-4 built, CORE green. **Budget stop order:** 1 → 2 → 3 → 4.

Docs: `DOMAIN_TEMPLATE.md` (an Explore section: its owner registers it); `notes.tsv` for `AppShell/Runtime/{Explore,You}`; the records added beyond the kit, for it to mirror.

Out: Tours (M5a), Stories and Moments (M6), Games (M7), My list (M10), the album and the numbers (M11), Explore's search (M10), Today's city (M9). Paid calls: none. Git: none.

Decisions (taken): the place's row is one, shared with Find; absent sections are absent; You without numbers until their features (D6); the search stays on the wall.

Device-only (pending): the whole path without the camera on the tablet (deny, Explore, a card, back).

Kit files placed: none (uses `ExploreSections`, `RouterRule.SheetTo`).

WORKER MODEL: Sonnet + high. SUBAGENTS: one read-only (where a place's row and its data are built in Find), Sonnet + medium.
Report: round-close + the walk table; the sections registered and by whom; exact paths; a one-line commit message.

---

## `And now: Unity block M2b7 -- TestKit · Guardas e acessibilidade`
Starts after M2b6 (it scans what parts 1-6 built). No Lab print: nothing new on screen.

Goal: three guards hold every screen from now on: no visitor word in code, every control labelled and reachable, no silent USS mistake. Text L and XL and a screen reader's order are checked on every M2b screen.

Replaces: nothing. Adds beside `TestKit/EditMode/Guards/UiKitGuardTests.cs` (the ratchet's model) and `LiteralGuardSpec.cs`.

First open: nothing changes for a visitor. In the test list: `NoUiTextLiteralsTests`, `A11yGuardTests`, `UssLintTests`, each with its planted case.

What the builder must read first (after "Shared"): `TestKit/EditMode/Guards/UiKitGuardTests.cs`, `LiteralGuardSpec.cs`, `LiteralGuardSpecTests.cs`, `NoProfileLiteralsTests.cs`, `SourceRoots.cs`, `WordCellsGuardTests.cs` (a shrink-only list); `Services/Runtime/Ui/Shared/UIAccessibility.cs`; `Services/Tests/EditMode/UssVariableChainTests.cs` (how a sheet is read in a test); `_6.0` §1 guards (:76, :78, :86), §8 Accessibility (:507); every view parts 1-6 added.

Traps I saw:
- **Legacy is a ratchet, never a clean-up:** the card's, the search's and the dev tools' literals get an allowance each, only ever lowered; a new file has none.
- **Dev words are not visitor words:** `DevTools/`, `Dev/` galleries and Editor code are out of the scan, each exclusion with its reason.
- **A guard that scans nothing passes:** each asserts its scanned count > 0 and holds a planted case handed in.
- **USS fails silently:** an unknown property, an `@import` of a missing file, a `var()` of an undeclared token, a selector on a class no view sets. The lint reads the sheets the TSS imports.
- **A reading order is the tree's order** in UI Toolkit: a view that orders by absolute position can read wrongly; assert the order per screen from a declared list.

Build (in order):
1. **`NoUiTextLiteralsTests`:** no string literal that reaches a `Label`, `TsText`, a button's words or a `tooltip` in a `Screen/` folder or a `Ts*` component's caller, outside the word service; allowance per legacy file. Acceptance: parts 1-6's files at zero; a planted literal fails naming the file and the line.
2. **`A11yGuardTests`:** every input component (`TsButton`, `TsIconButton`, `TsChip`, `TsSegmented`, `TsSwitch`, `TsSlider`, `TsChoice`, `TsTile`, `TsNavBar`) built by a screen has a label key and a role; every registered screen declares its reading order; targets ≥ the token at the four frames. Acceptance: each M2b screen passes; a planted unlabelled icon button fails.
3. **`UssLintTests`:** the four silent mistakes, over every sheet the TSS imports. Acceptance: green on today's sheets or each finding fixed; a planted bad sheet fails on each rule.
4. **Text L and XL as a declared variant per view:** each M2b screen at text L and XL in the four formats: nothing clipped, no overlap, the primary action in view. Acceptance: one PlayMode test per screen, owned by the screen's fixture; prints of the worst case each.
5. **The permission's and the camera line's words** checked against `_6.0` §9 (:552): what a photo, a clip and a question about the view do. **Close.**

LOOK: prints of each screen at text XL, PT, in the tightest format (a landscape phone): judged as a designer; a defect found is fixed in the view, not excused in the test.

TEST PLAN: feature per step (the guard and its planted case; the screens' fixtures); end: **one CORE** (full EditMode matters most here). Gates as M2b1 + each guard's scanned count and allowance table in the report.

Stop when: 1-5 built, CORE green. **Budget stop order:** 1 → 2 → 3 → 4 → 5.

Out: the full TalkBack pass (M15); the wall's labels' minimum size (M3). Decisions (taken): ratchets with allowances; dev words out of scope; the reading order declared per screen. Device-only (pending): TalkBack on the tablet through Start → the wall (Thu 17 Dec or the next). Kit files placed: none.

WORKER MODEL: Opus + high. SUBAGENTS: one read-only (count today's literals per file for the allowance table), Sonnet + medium. Report: round-close; the three allowance tables; each planted case; the XL prints.

---

## `And now: Unity block M2b8 -- DevTools · Ferramentas do investigador e cenas`
Starts after M2b7. Lab reference: `lab_src/src/phone/preview-bar.js`, `preview-tools.js`, `services/study.js` (Mark, Lock, the condition, `studyHeld`), `screen/shell-scenes.js`; `l2f/ed_rows.jpg` for the Editor.

Goal: the researcher runs a session without a cable and without the visitor seeing tools: the dev panel behind a gesture; Mark writes a numbered line; Lock holds the profile; the condition is recorded at the session's start. A named scene (wall + profile + time + screen + a save preset) opens the app in a known state, by hand or in a test. The Editor's Preview strip drives a running app.

Replaces:
- The dev panel's opening by a tap on the frame-time read-out (`DevTools/Device/DeviceDevBoot.cs:10-17`, `FrameTimeReadout.cs`): **migrated** to a gesture (the read-out stays a development build's).
- `AppLaunch.Preset` (M2b1) and the menu "Play starts on the wall": **merged** into the scenes (Wall = the scene "the wall").
- `StudySession.Condition` (`Services/Runtime/Study/StudySession.cs:84`, read, "" today): **filled**.

First open:
- **Tablet, dev build:** a four-finger press of two seconds opens the panel (never in a release build). Study: the session id and the stamp, the consent, Adaptive On / Off, **Mark** (a number, written and shown), **Lock** (the profile's controls held), **Condition** (a short code, written at the next session's start), New visitor, Export sessions. Scenes: a list; a tap opens the app in that state.
- **POI Editor**, 0.4 Preview: Follow my edits; Start the app · A later launch; Device · Camera; the phone and network stand-ins; the phone's language and Reduce Motion (passives); Researcher tools.

What the builder must read first (after "Shared"): `DevTools/Device/DevSettingsPanel.cs` (whole), `DeviceDevBoot.cs`, `FrameTimeReadout.cs`, `AppShell/Editor/DevSettingsMenu.cs`; `Services/Runtime/Study/StudySession.cs`, kit `Runtime/Rules/Study/MetricEventList.cs:59-90` (`study mark`, the v1 freeze); `ProfileService.cs:22` (the source `study`); M2b1's `AppLaunchHost.cs`; `TestKit/PlayMode/TestWall.cs` and `LivingRoomDevSwitches.json` (pinned developer state: the idiom); `_6.0` §4.6, :440 (the Lab's 148 console scenes = scenes as data); `PoiEditor/Editor/Scope/ScopeBar.cs` (a hand part drawer on index rows: the model for the strip).

Traps I saw: a dev tool never ships (`DevFeatureBuildGuard`); the panel speaks developer English (outside the word guard, by its folder); Lock and Adaptive Off are two things (Lock holds one visitor's picks, Off gives everyone the defaults); a scene applies through the same calls a visitor's taps make (the profile service, the router, the launch), never by writing state behind them; the event list is frozen: `study mark` is the only new event.

Build (in order):
1. **The gesture.** Acceptance: opens on the device's gesture and by a key in the Editor; absent in a release build (the build check).
2. **Mark, Lock, the condition.** `study mark` registered and logged with its number; Lock = the profile service refuses `Set` from the source `settings` and the views draw disabled; the condition stored in the `study` slice, written on `session start`. Acceptance (EditMode): one line per Mark, numbered from 1 per session; Lock on → a Settings pick writes nothing; the start line carries the condition; the composed events equal the frozen list.
3. **Scenes as data.** A scene record (wall, profile picks, date, screen, a save preset) and a registry each block adds to; the runner applies one; the panel lists them; tests name one instead of composing state. M2b's own: first run; a later launch; the wall; the consent's child path; the camera refused; Explore without the camera; Settings; each × the four looks by a parameter. Acceptance: each scene opens to its screen from a cold start in a PlayMode test; the two SetUpFixtures use the scene "the wall".
4. **0.4 Preview** as a hand part drawer on its index rows: in Play Mode each control drives the running app (Start the app again; a later launch; the camera's stand-in; the phone's language, dark mode and Reduce Motion stand-ins); Follow my edits. Acceptance (real window): one real test per control.
5. **Close.**

LOOK: the panel is a tool: legible, dark, never over the visitor's primary action; the strip one calm line that wraps whole groups at 620 pt (as the scope bar). Prints: the panel; the strip at 880 + 620 pt, dark skin.

TEST PLAN: feature per step (`AppStudyTests`, `ServicesStudyTests`, `StudySceneTests`, a scenes fixture, the strip's fixture, `DevFeatureBuildGuardTests`); end: **one CORE**. Gates as M2b1.

Stop when: 1-5 built, CORE green. **Budget stop order:** 2 → 1 → 3 → 4. Out: the Lab's other scenes (each block registers its own); the experiment's variant (M13). Decisions (taken): a four-finger two-second press; scenes replace the launch preset; Lock is the profile service's. Device-only (pending): the gesture on the tablet, never by accident in a visit (Thu). Kit files placed: none.

WORKER MODEL: Opus + high. Report: round-close; the scenes' table; the event lines; exact paths.

---

## `And now: Unity block M2bE -- AppShell · A entrada nova (do Lab L3g/L3h)`

GATE state: M2b1-M2b3 committed (the old entry runs: Start button → consent → Hello → Choose → camera page → wall / Explore); kit K5 committed (7d347b3, `_6.8` PORT_MAP §23.8, 164 tests); Lab L3g (baa97f6) + L3h committed (the developer approved the flow on 2026-12-03). **Owed first, under the lock:** "before" prints of today's Unity entry (Start, consent, Hello, Choose, camera page) at phone portrait, Premium light.

Goal: Unity's first run is the Lab's new entry, screen for screen, in the four looks × four formats, with the kit's rules: Start (no button) → consent (two lists) → O teu estilo → A tua visita → Azu's welcome (Guia-me / Por minha conta, spoken) → the wall's photo with the camera panel → Allow → finding → found → tour or look line.

Replaces (this part): `StartView`'s button and `StartGo` on tap; `ConsentView`'s flat lines and its unequal buttons; Choose's one-page default; `HelloView`'s "Show me how" / Skip-all; `CameraPageView` as a full page (→ a panel over the main screen's flat wall); `CamExplore` / `CamRetry` on the page; the old page order.

Read first:
1. Shared list (above).
2. Kit `_6.8_M2_Services_Kit/README.md` §10, `PORT_MAP.md` §23.2-§23.4 and §23.8 (every Unity file it names), `Runtime/AppShell/Onboarding/AppFlowRule.cs`, `Runtime/Rules/Consent/ConsentRule.cs`, `Runtime/Ui/Screens/ScreenRegistries.cs`, `Runtime/Data/AppShellSettings.cs`, `Runtime/Ui/Format/ScreenFormatRule.cs` (L3e type scale: `TitleScale`, `BodyScale`), `Tests/EditMode/LabAppShellFixture.cs`.
3. The Lab: `_4.2_TileStories_Lab/design_review/l3g_ok.html` (+ L3h's additions: the child's pages, the child path's Playful + Fun presets, flow fixes F18-F21), prints `design_review/l3g/*.jpg` and L3h's; code `lab_src/src/guidance/{catalog,service,present}.js` + `present.css`, `screen/{start,choose}.js` + `.css`, `feedback/feedback.js` + `.css`, `world/{ar-states,wall-welcome}.js`, `core/theme.js` (`--ts-positive`, `--ts-on-positive`), `components/buttons.*` (kind `positive`).
4. Unity today: `AppShell/Runtime/Onboarding/` (all), `AppShell/Runtime/Rules/Onboarding/AppFlowRule.cs`, `Router/AppRouter.cs`, `AppScreens.cs`, `Guide/Runtime/Voice/VoicePackLoader.cs` (Azu's lines are rendered: `voicebench/out/azure-ryan-duarte`, keys `gd_pg_hello` framework + Lisbon wall, `gd_pg_ask`).

Editor rows: the index already holds them (L3g): 1.3.2 Start › "Holds at least" (id `app.screens.start.a-later-launch-holds`, 0.6-3 s, default 1.2), Layout "Two pages", "Ask light or dark", "Ask the text size", "Ask the language", who's exploring where-to-ask default "start"; 1.3.4 "Without the camera" (flat wall | Explore). Bind each (field or `[EditorRow]`); the three named reds (`EditorRowBindingTests.TheRealTree_…`, `StartEditorTests` ×2) go green. Index edit at the close: `builtBlocks` += `M2bE` (the Architect commits `EditorIndex.json`).

Build:
0. **GATE.** Before prints; `--check` 0.
1. **Rules from the kit** (namespaces as the PORT_MAP says): `AppFlowRule` (Hold + Ready hand over; pages wait under the consent; order Choose @look, @visit → Hello → camera; Skip on Choose pages only, never past Hello; `Entry(guided|own)` in `PagesMemory`, `TakeEntry` once; `CamLater`, `CamOffGo`, `CamAgain`; `CameraOn`, `ArOn`; `ar.start` at Allow), `AppShellSettings` (hold 1.2, `noCam`), `ScreenRegistries` (`SectionDef.Page`; Mode, Text, Lang; Lang only with ≥ 2 languages), `ConsentFlowRule.Page` (lead, Collect, Never, promise, AI line), `PositiveRole`, `ScreenFormatRule` scales; `LabAppShellFixture` + the kit's AppShell tests ported. Acceptance: the kit's fixtures green in Unity (counts = the kit's); the L3h flow fixes ported from the Lab where the kit predates them (name each).
2. **Theme + button:** `--ts-positive` / `--ts-on-positive` in the four looks through the generated sheet (`GeneratedSheetSpec`, `ThemeUssGenerator.Write`, `ThemeUssStaleTests`); `ButtonView` kind `positive`. Contrast on real pixels ≥ 4.5:1 (Unity blends in linear colour).
3. **Start:** no button; the wall's picture, its name, the loader row; hands over at max(hold, ready); its picture carries into the next screen (fade over).
4. **Consent:** the question, Collect (3, ✓ marks) and Never collect (3, ✕ marks) in two columns where they fit (one column on a phone portrait), the promise, the AI line; No (outlined) left and Yes (positive) right, the same size; More and "A child, with a grown-up" as links; the language chip at the top of every page from here on. The guardian's and the child's pages in the same form (L3h); the child path presets Playful + Fun on the next pages.
5. **O teu estilo / A tua visita:** two pages, the live preview card on the look page (the whole page restyles at each tap); Skip keeps the defaults and goes to Azu.
6. **Azu's welcome:** the figure (still picture first; `MascotFigureView`) forms and waves; his line and question play from the rendered pack (word times drive the caption); two cards from opposite sides: "Guia-me · cerca de N min" (the route's length) and "Por minha conta"; no Skip.
7. **The camera panel over the wall's photo:** appears by itself after Azu; the viewfinder demo (as the Lab's: built from what Unity has); "Ligar a câmara" → the OS request (`ICameraPermission`) → Allow: the AR session starts (`ar.start`), finding (corners) → found → the wall wakes; refused → "Sem câmara, por agora" with "Continuar com a foto" / "Abrir Definições"; "Continuar sem câmara" → the flat wall + the quiet mark "A parede numa foto · Ligar a câmara" (reopens the panel); noCam = Explore → Explore. Guia-me → the tour starts, no doors; Por minha conta → Azu's look line.
8. **Motion:** each screen fades over the next; the panel rises first, then its parts, buttons last; the ways cards from opposite sides; all cut under Reduce Motion (`MotionRule`); stagger by `--ts-stagger`.

LOOK (before tests): Start, consent, guardian, assent, More, look, visit, Azu, panel, refused, no-camera mark, finding / found × Premium light / dark, Playful light / dark × phone portrait, phone landscape, tablet portrait, tablet landscape; each button pressed; entrance frames at ≤ 60 ms; text XL on consent and look; side by side with the Lab's prints; the walk table in the report.

TEST PLAN:
- Feature per step: 1 the ported kit fixtures, `AppShellFlowTests`, `AppShellRegistryTests`, `AppShellRouterTests`, `EditorRowBindingTests`, `StartEditorTests`; 2 `ThemeUssStaleTests`, the contrast check; 3-8 the entry's PlayMode scene tests rewritten on the new order (one real-tap run Start → tour, one → no camera, one refused, one child path); `ConsentViewTests`, `ChooseViewTests`.
- End: **one CORE**. Gates: zero failures; new tests seen red once; times per run.

Stop when: 0-8 built, CORE green. **Stop order:** 0 → 1 → 2 → 4 → 3 → 7 → 5 → 6 → 8 (the live 3D Azu is out: still picture). Budget ~400 k; past it hand off 6-8.
Out: the live 3D guide, Explore / You / Settings, the wall's chrome (M2b4), paid media. Device-only: AR after Allow on the tablet (the device session's list).
WORKER MODEL: Opus + high. SUBAGENTS: Sonnet + medium for the kit-to-Unity test port (mechanical) and a read-only map of today's entry callers.
Report: round-close + walk table; the ported rules and tests with counts; exact paths; one-line commit message.

---

## M2b9 · Som: a mistura e os sinais (outline; its brief after M2b4's report)
- **Goal:** one mix table (voice › scene › music bed › place beds › UI) with one ducking rule; UI sounds and cues from 1.4's rows; a call or another app's audio pauses and resumes cleanly.
- **Replaces:** the two ducking rules and the sounds outside the cue list (`_6.15` README row 29); `Services/Runtime/Ui/Cues/UiCueService.cs` stays the cues' player.
- **Editor:** 1.4 (13 rows: haptics, strength, sounds, volume, the cues' list, UI sounds, the audio mix passive), 4.1's cues, 1.5 `s1c` (audio interruption, with M2a6's `AudioInterruptionRule`).
- **Waits on:** M2a6 (the interruption's rule), M5a (the voice is the mix's first client: until then the table is exercised by the tour's one step and the card's audio).
- **Device-only:** a real call during the tour's step; the tablet's speaker levels.

## M2b10 · O cartão nos tokens globais (outline; its brief after M2b4's report)
- **Goal:** the card draws on the global tokens and on Services' motion level; its quarantined tests are closed or re-dated.
- **Replaces:** `Card/Runtime/Sheet/Screen/CardTokens.uss` (its 103 literal px, `UiKitGuardTests`' allowance) → the theme's tokens; `card_settings.container.reduce_motion` (`Card/Runtime/Data/CardConfigData.cs:349`, read at `Card/Runtime/Blocks/CardContextBuilder.cs:42`) → the profile's motion (migrated by the file map; the 3D block's Auto Spin obeys it); the card's media frame → the kit's `TsMediaFrame` / `TsMaskedImage`.
- **Gate:** the quarantine's count (35 today, `TestKit/EditMode/RedesignQuarantine.cs`) closed or re-dated, entry by entry; `l2f/card_half.jpg`, `card_full.jpg` matched in the four looks and formats.
- **Waits on:** M2b4 (the card per format), the Lab's card prints approved.
- **Size:** likely two parts (tokens + motion; media frame + quarantine).
