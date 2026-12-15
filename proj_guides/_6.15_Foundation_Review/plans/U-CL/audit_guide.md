# U-CL audit: GUIDE (read-only)

Scope: `TileStories/Assets/Framework/Guide/Runtime/**` (no Tests/Editor). Root: `TileStories/Assets/Framework/`. Paths below are relative to `Guide/Runtime/` unless they start with `Services/` or `AppShell/`.
Coverage note: the UI files (9 `.cs` + 4 `.uss` + the 2 mascot `.uss`) were read in full. The other `.cs` files (rules, voice, records, data, tour runner, presence, show director) hold no UI look; I checked them with a grep for `VisualElement|style.|Label|AddToClassList|new Ts|Painter|#hex|Color` and read the hits in context (`Tour/GuideTourHost.cs:340-406`). They are listed in F as "grepped". There are no `.uxml` files in scope.

Kit read first: `Services/Runtime/Ui/Components/{Surfaces/TsPanel.cs, Surfaces/Surfaces.uss, Surfaces/TsSheet.cs, Surfaces/TsPanelBar.cs, Chips/TsChipRow.cs, Messages/TsProgress.cs, Talk, Mini, Type/TsText.cs}`.

## A. Pages and skeletons

### A1. Guide panel (`Ask/Screen/GuidePanelView.cs`, `GuidePanel.uss`). Three places: Card, Floating, Mini
| Node | Uses now (evidence) | Should be |
|---|---|---|
| frame | `GuidePanelView : TsPanel`, `base("solid")` cs:57,91; Kind lit/ink and `Cta`, `Live` via kit cs:204-205,219-220. OK | kit |
| frame shape | `.guide-panel` sets padding and 4 radii to `--ts-radius-xl` uss:3-9, over the kit's `.ts-panel` radius-l / padding-4 (Surfaces.uss:5-15). Tokens, but a domain sheet overrides a kit class | a TsPanel size/radius option |
| head | own `VisualElement name=guide-panel-head` + `__head` row cs:98-99, uss:11-12 | kit panel head (see GUIDE-1; kit has only `TsPanel.TopRow` of icon buttons, TsPanel.cs "TopRow", Surfaces.uss:25-31) |
| head > Avatar | `TsAvatarButton` L/M cs:100. OK | kit |
| head > words | own `__head-words` VisualElement cs:103-104, uss:12; `_showing` TsText eyebrow cs:75, `_line` TsText label cs:67, `_sub` TsText caption cs:68. TsText kinds OK; local margin/white-space uss:13-14,52 (layout) | kit panel head slots |
| head > link look | `<u color=#hex>` rich text built in C# from a token times `LinkShare=0.45f` cs:231-232,277-286 | TsText "link" kind: missing in kit |
| head > Close/Up | `TsIconButton("down"/"up","glass","s")` cs:117,121 + `__close` class. Component OK, but placement is a hand-built head, and `FitLow` reparents them to the ask row cs:395-403 | the kit head's end slot |
| context | own `VisualElement` holding 2 TsText (eyebrow + label) cs:69-70,126-131, uss:19-20 | missing in kit: eyebrow + words context line |
| thread | `VisualElement` of `TsBubble` cs:74,300-302. TsBubble OK; look overrides in uss:45-51 | TsBubble kind, no domain rules |
| "Try asking" + chips | `TsText eyebrow` cs:71; `_chips` own VisualElement row with own fit code cs:72,319-333, uss:23-26; chips are `TsChip("suggestion")` cs:254 OK | `TsChipRow` (Chips/TsChipRow.cs) |
| rows | `TsListRow` cs:266. OK | kit |
| ask row | own `guide-panel-ask-row` cs:76,148-150, uss:39-42; `TsField("search")` + `AddAskTools` cs:142-147 OK | kit |
| recorder | `TsVoiceRecorder` cs:153. OK | kit |

### A2. Card guide strip (`Tour/Screen/GuideCardStrip.cs`, `GuideStrip.uss`)
| Node | Uses now | Should be |
|---|---|---|
| frame | `GuideCardStrip : TsPanel`, `base("glass")` cs:15,28. OK. Shape override uss:3-9 (padding, radius-xl on kit class) | kit option |
| caption | raw `Label` cs:23; look in uss:10-18 (font-size, color, nowrap, ellipsis, padding) | `TsText "caption"` (kit kind, Type.uss:15) |
| row | own `VisualElement` cs:24,37 (layout) | layout, OK |
| Back | `TsIconButton back10 glass s` cs:105. OK | kit |
| Capsule | `GuideCapsule : TsAvatarButton` cs:107; Mascot/Screen/GuideCapsule.cs:12. OK | kit |
| Wave | `TsVoiceWave` cs:39; colour and height set in domain uss:21 | kit, no override |
| Pause, Stop, Up | `TsIconButton` cs:115,121,41. OK | kit |

### A3. Guide options sheet (`Tour/Screen/GuideOptionsSheet.cs`, `GuideStrip.uss:26-38`)
| Node | Uses now | Should be |
|---|---|---|
| frame | `GuideOptionsSheet : TsSheet`, `Stacked`, `GrabberOff` cs:18,33,39-40. OK. `.guide-options .ts-sheet.ts-sheet--half { height:auto; padding-top }` uss:27 overrides a kit class | TsSheet "auto height" option |
| head | `HeadOff = true` cs:43 hides the kit sheet head (Surfaces.uss:90); own `Down` TsIconButton, absolute top-right, cs:44-46, uss:28 | kit sheet head with a minimise end action (GUIDE-2) |
| words | `TsText heading` cs:48. OK | kit |
| time row | own row cs:52-61, uss:30. Elapsed/length are raw `Label`s cs:28-29 with local font-size/colour uss:31. Bar is `TsProgress("bar")` cs:56. OK | TsProgress with start/end clocks: missing in kit (TsProgress has a count only, TsProgress.cs:63) |
| controls | own row cs:63,72, uss:33. `TsChip filter` Speed cs:65; `TsIconButton` x6 cs:66-71 OK | kit transport row (GUIDE-14) |
| questions | raw `ScrollView(Horizontal)` cs:30,75-77 + uss:34-36 overrides Unity's scroll content container; chips `TsChip suggestion` cs:199 | `TsChipRow` |
| ask row | own row cs:79-91; `TsField("text")` cs:81 + a separate `TsIconButton mic` that sends the text cs:88 | `TsField.AddAskTools` as in the panel (Fields/TsField.cs:247) |

### A4. Mini face (`Tour/Screen/GuideMiniFace.cs`)
It builds no look of its own: it fills `TsMini` slots through `mini.Name/Caption/End/Pop/Controls` cs:94-106. Controls `TsIconButton back10/stop` cs:125,133 and `GuideCapsule` cs:128 are kit. No local USS. OK, with the controls-row duplicate (D3).

### A5. Classic tour caption (`Tour/Screen/TourCaption.cs`, `TourCaption.uss`)
| Node | Uses now | Should be |
|---|---|---|
| root layer | `ts-guide-root` absolute full stretch uss:3-9, GuideTourHost.cs:364-369 (layout, OK) | layout |
| plate | own `VisualElement ts-guide-cap` with its own `background-color: var(--ts-chrome-glass-hero)`, radius-m, padding uss:11-20 | `TsPanel "ink"`, same token and same job (Surfaces.uss:18) |
| position | `bottom: 180px` literal uss:16 | token or layout rule from the host |
| text | `TsText caption` cs:16 OK; colour and size re-set `var(--ts-on-scrim)` uss:22-25 (kit already does it in an ink panel, Surfaces.uss:19-20) | kit |

### A6. Mascot views (`Mascot/Screen/*`)
- `MascotFigureView`: picture VisualElement `mascot-figure__still`, absolute with `2.5%` insets and `background-size` Mascot.uss:4-7. Asset picture, not an icon. Layout-only, OK.
- `Mascots.uss:4-7`: only `background-image` per pose. Asset mapping, OK.
- `AzuOnCardView`, `MascotJumpView`: overlay layers with Painter2D marks (see GUIDE-12, GUIDE-13).

## B. Findings table

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| GUIDE-1 | bar | Ask/Screen/GuidePanelView.cs:98-123; GuidePanel.uss:11-15 | The panel head is hand-built: own `VisualElement` head row, own words column, own Close/Up buttons. `FitLow` moves Avatar and Close between head and ask row (cs:395-403). The doc comment (cs:116) says "top row's inset (the App tab's Panel top row)", but the code does not use `TsPanel.TopRow` | missing in kit: a Panel head (avatar start, title+sub, end action). Add it to the kit first | L |
| GUIDE-2 | bar | Tour/Screen/GuideOptionsSheet.cs:43-47; GuideStrip.uss:28 | `HeadOff = true` hides the kit sheet head, then adds an own absolute `Down` (chevron) in the corner. The sheet's real head (title, line, close X, TsSheet.cs Build) is not used | missing in kit: sheet head with a chevron-down minimise action (and no title option) | M |
| GUIDE-3 | component | GuideStrip.uss:27 | `.guide-options .ts-sheet.ts-sheet--half { height:auto; padding-top }` overrides the kit sheet's height and padding | TsSheet option "fit content" | S |
| GUIDE-4 | component | GuidePanel.uss:3-9; GuideStrip.uss:3-9 | Two domain sheets set padding and radius-xl on `TsPanel` (kit: radius-l, padding-4, Surfaces.uss:5-15) | TsPanel size/radius option | S |
| GUIDE-5 | component | GuidePanel.uss:17 | Domain rule changes the ask field's text size (`.ts-field__input ... font-size: var(--ts-size-chip)`) | TsField (ask form) owns its size | S |
| GUIDE-6 | component | GuidePanel.uss:26 | Domain rule on a kit chip part (`.ts-chip__words` flex-shrink, overflow, ellipsis) to shorten the first chip | TsChip "shrinkable" option | S |
| GUIDE-7 | surface | GuidePanel.uss:45-51 | `.ts-style-*` look rules in a domain sheet on `ts-bubble`: background colours, `border-width:0`, hides `__rough`, padding. Also `.guide-panel__bubble--azu` background/border | TsBubble flat kind (one kit kind: "lies flat in both styles") | M |
| GUIDE-8 | component | GuidePanel.uss:61-63 | Rules for `.ts-bubble.ask-offer` (gold star colour, name ink, button column) live in the Guide sheet, but the element is built by AppShell (`AppShell/Runtime/Main/CardAskOfferView.cs:18`, `BubbleClass="ask-offer"`). Wrong owner, and overrides kit bubble parts | TsBubble signed/offer form in kit; AppShell owns the rest | M |
| GUIDE-9 | element | Tour/Screen/GuideCardStrip.cs:23; GuideStrip.uss:10-18 | Caption is a raw `Label` with its own font-size, colour, ellipsis, padding | `TsText "caption"` | S |
| GUIDE-10 | element | Tour/Screen/GuideOptionsSheet.cs:28-29,54-55; GuideStrip.uss:31 | Elapsed and length clocks are raw `Label`s with local font-size/colour | `TsText "caption"`, or missing in kit: TsProgress with start/end clocks (kit has `CountWords` only, TsProgress.cs:63; slider has `ts-slider__end`, Controls.uss:206) | S |
| GUIDE-11 | component | Tour/Screen/GuideStrip.uss:21; GuideCardStrip.cs:39 | Colour and height set on a kit `TsVoiceWave` from the domain sheet | TsVoiceWave sets its own colour and height | S |
| GUIDE-12 | dup | Tour/Screen/GuideOptionsSheet.cs:30,75-77,199; GuideStrip.uss:34-36 | Suggested questions in a raw `ScrollView` with Unity's content container overridden. The panel has a second version (own row + own fit code, GuidePanelView.cs:72,319-333). Kit has `TsChipRow` (scrolling line with edge fade, or wrapped) | `TsChipRow` for both | M |
| GUIDE-13 | dup | Tour/Screen/GuideOptionsSheet.cs:79-91 vs Ask/Screen/GuidePanelView.cs:142-147 | Two ask bars: the sheet's `TsField("text")` + a loose mic `TsIconButton` that sends text (cs:88); the panel's `TsField("search")` + `AddAskTools` (mic <-> Send, recorder) | one `TsField` ask form with `AddAskTools` | M |
| GUIDE-14 | dup | GuideMiniFace.cs:125-135; GuideCardStrip.cs:105-123; GuideOptionsSheet.cs:66-72 | The guide's transport controls (back 10, capsule, pause, stop, and the pause/Stop toggle code) are composed three times, with three copies of `TogglePause` (MiniFace.cs:139, CardStrip.cs:127, OptionsSheet.cs:173) | missing in kit: a guide transport row (one owner), parts all exist | M |
| GUIDE-15 | surface | Tour/Screen/TourCaption.uss:11-20 | The classic caption plate is a local copy of the ink surface: own `background-color var(--ts-chrome-glass-hero)`, `radius-m`, padding, and text colour `--ts-on-scrim` | `TsPanel "ink"` (Surfaces.uss:18-20 gives the same plate and text colour) | M |
| GUIDE-16 | token | Tour/Screen/TourCaption.uss:16 | `bottom: 180px` literal (comment says it clears the time chip at 132px and the zoom bar) | token / layout rule given by the host | S |
| GUIDE-17 | element | Ask/Screen/GuidePanelView.cs:231-232,277-286 | The invitation link look is built in C#: `<u color=#RRGGBBAA>` hex from `--ts-gold-ink` times `LinkShare = 0.45f` (cs:279), re-read at every redraw (part of `sig`, cs:216) | missing in kit: TsText "link" kind (underline + gold-ink share) | M |
| GUIDE-18 | C# | Mascot/Screen/AzuOnCardView.cs:436-474 | Own `Painter2D`: shadow ellipse (0.25 alpha floor, 0.36 / 5 / 8 / 24 literals) and the drop-zone circle (alpha 0.22 / 0.1 / 1 / 0.35, line 3 / 1.5). Colour tokens are named (`--ts-wall-mark`, `--ts-glass-shadow`, cs:46) but every size and alpha is a literal | kit: TsHalo / TsDemoRing / a "drop zone" part; missing in kit | M |
| GUIDE-19 | C# | Mascot/Screen/MascotJumpView.cs:162-196 | Own `Painter2D` motion lines and dust: `lineWidth 2f`, alpha 0.55 / 0.25, `LineLen 12 / LineGap 6 / DustR 4 / DustSpread 14` (cs:20), `bottom + 2f/4f`; colour via `"--ts-ink"` string | missing in kit: Playful "motion marks" part (token for length, alpha, widths) | M |
| GUIDE-20 | token | Mascot/Screen/AzuOnCardView.cs:42-44,243,251; MascotJumpView.cs:142-144; Mascot/MascotPresence.cs:37-40 | Motion values are C# constants, not theme tokens: carried scale 1.08, slop 8, hint seconds 0.5 / 0.9 / 2.2, fade band 8, jump 0.576 s, arc lift 60, mid scale 0.75, trail 60 / 0.25 s, dust 0.2 s; the in-out cubic is written inline (cs:142). Layout geometry may stay; durations and easing should be tokens | theme duration / easing tokens | M |
| GUIDE-21 | C# | Mascot/Screen/AzuOnCardView.cs:213,252-253; MascotJumpView.cs:150-152 | `style.scale`, `style.opacity` set each frame. These are animation values computed at runtime (allowed as layout/motion), but the numbers come from the literals in GUIDE-20 | stay, once their sources are tokens | S |
| GUIDE-22 | skeleton | Ask/Screen/GuidePanelView.cs:69-70,126-131 | The "You're reading" context line is an own composite (VisualElement + eyebrow + label) | missing in kit: eyebrow + words context line (or a TsText pair slot) | S |
| GUIDE-23 | dup | Ask/Screen/GuidePanelView.cs:117,121; Tour/Screen/GuideOptionsSheet.cs:44 | The same "down / minimise" glass button is created in two owners with two classes (`guide-panel__close`, `guide-options__down`), same tooltip `dock_small` | the minimise action in the kit heads (GUIDE-1, GUIDE-2) | S |
| GUIDE-24 | C# | Tour/Screen/GuideOptionsSheet.cs:152 | `Surface.style.bottom = Lift` (keyboard lift) | layout only, may stay | none |
| GUIDE-25 | C# | Ask/Screen/GuidePanelView.cs:332,346,405,422 | `style.visibility`, `display`, `maxHeight`, `marginBottom` for the low steps | layout only, may stay | none |

Not findings (checked): `Mascot/Screen/Mascot.uss:4-7` (percent insets, layout), `Mascots.uss` (asset urls), `GuideCapsule.cs:12` (subclass of the kit `TsAvatarButton`, no look), `GuideCardStrip.cs:28` (`TsPanel glass`), `GuidePanel.uss:58` (`--ts-fmt-search` is a theme token from the Lab theme, Services/Editor/Theme/LabExport/theme.json:22278).

## C. Duplicates

1. **Panel head, three versions**: `GuidePanelView` own head (cs:98-123) / `TsPanel.TopRow` (kit) / `TsSheet` head + the options sheet's own corner chevron (OptionsSheet.cs:43-47). Also `TsPanelBar` and `PageTopBar` exist in the kit as page bars.
2. **Minimise (down) button**: GuidePanelView.cs:117 / GuideOptionsSheet.cs:44.
3. **Transport control rows**: GuideMiniFace.cs:125-135 / GuideCardStrip.cs:105-123 / GuideOptionsSheet.cs:66-72 (+ 3 `TogglePause`).
4. **Suggested-question row**: GuidePanelView (own row, cs:72) / GuideOptionsSheet (raw ScrollView, cs:30) / kit `TsChipRow`.
5. **Ask bar**: GuidePanelView.cs:142-147 / GuideOptionsSheet.cs:79-91 / kit `TsField.AddAskTools`.
6. **Caption styles (four)**: `GuideCardStrip` raw Label (cs:23, uss:10-18) / `TourCaption` plate + TsText (uss:11-25) / `TsMini` caption row (Mini.uss:49-55, used by GuideMiniFace.cs:95) / `TsText caption` (kit kind). The caption plate also duplicates `TsPanel ink`.
7. **Ink surface**: `.ts-guide-cap` (TourCaption.uss:19) / `TsPanel ink` (Surfaces.uss:18), same token `--ts-chrome-glass-hero`.
8. **Progress / clocks**: `TsProgress` + two own clock labels (OptionsSheet.cs:28-29) / kit `ts-progress__count`, `ts-slider__end`.
9. **Painter2D marks**: AzuOnCardView.cs:436-474 / MascotJumpView.cs:162-196 (own shadow, ring, lines, dust) vs kit `TsHalo`, `TsDemoRing`, `TsComet`.

## D. Missing kit parts this scope needs

1. Panel head (avatar + title/sub + end action, with the low-screen reparenting rule) (GUIDE-1).
2. Sheet head with a minimise-chevron action, or a "head-less with corner action" form (GUIDE-2).
3. Guide transport row (back, capsule, pause, stop, up) (GUIDE-14).
4. TsText "link" kind (GUIDE-17).
5. TsProgress with start/end clocks (GUIDE-10).
6. TsBubble flat kind and an offer form (GUIDE-7, GUIDE-8).
7. TsPanel size/radius option; TsSheet "fit content" option (GUIDE-3, GUIDE-4).
8. TsChip "shrinkable" option (GUIDE-6).
9. Drop-zone ring, carried shadow and Playful motion marks parts, with token values (GUIDE-18, GUIDE-19).
10. Motion duration / easing tokens for the guide's jump, carry and hint (GUIDE-20).
11. Context line (eyebrow + words) (GUIDE-22).

## E. Counts

- Files read in full: 15 (9 screen `.cs`, 4 domain `.uss`, 2 mascot `.uss`: GuidePanelView, GuideOptionsSheet, GuideMiniFace, GuideCardStrip, TourCaption, AzuOnCardView, MascotJumpView, GuideCapsule, MascotFigureView; GuidePanel.uss, GuideStrip.uss, TourCaption.uss, Mascot.uss, Mascots.uss), plus `GuideTourHost.cs:340-406`. 38 other `.cs` files grepped, no look code found in them.
- Findings by level: GUIDE-3,4,5,6,8,11 component (6); GUIDE-7,15 surface (2); GUIDE-9,10,17 element (3); GUIDE-16,20 token (2); GUIDE-12,13,14,23 dup (4); GUIDE-18,19,21,24,25 C# (5, of which GUIDE-24 and 25 are allowed layout); GUIDE-22 skeleton (1). Total 25 rows, 23 real defects.
- Kit-correct share: of 37 skeleton nodes in A1-A5, 21 use the kit correctly as built (TsPanel x2, TsSheet, TsAvatarButton, GuideCapsule, TsText x9, TsIconButton x11, TsChip, TsListRow, TsField x2, TsBubble, TsProgress, TsVoiceRecorder, TsVoiceWave counted as component) and 16 are local copies or overridden kit parts. Roughly 57 %. Counted by kit-class instances, not by look correctness: the instances are kit, but 6 of them carry a domain override (GUIDE-3, 4, 5, 6, 7, 11).

## F. Files read

Read in full: `Ask/Screen/GuidePanelView.cs`, `Ask/Screen/GuidePanel.uss`, `Tour/Screen/GuideOptionsSheet.cs`, `Tour/Screen/GuideMiniFace.cs`, `Tour/Screen/GuideCardStrip.cs`, `Tour/Screen/TourCaption.cs`, `Tour/Screen/GuideStrip.uss`, `Tour/Screen/TourCaption.uss`, `Mascot/Screen/AzuOnCardView.cs`, `Mascot/Screen/MascotJumpView.cs`, `Mascot/Screen/GuideCapsule.cs`, `Mascot/Screen/MascotFigureView.cs`, `Mascot/Screen/Mascot.uss`, `Mascot/Screen/Mascots.uss`, `Tour/GuideTourHost.cs` (lines 340-406).
Grepped for UI/look code, no hits that need a finding: `Data/VoiceSetManifest.cs`, `Data/GuideScript.cs`, `Data/GuideDocument.cs`, `Voice/*.cs` (VoicePackLoader, LiveSpeechTransport, GuideVoiceService, GuideVoiceTicker, LiveVoice, SpokenLineRegistry, VoiceReadAlong, GuideVoicePlayer), `Rules/**` (Voice, Tour, Ask, Show), `Records/VoiceRecords.cs`, `Records/TourRecords.cs`, `Ask/GuideThread.cs`, `Tour/TourRunner.cs`, `Tour/GuideActions.cs`, `Show/GuideShowDirector.cs` (VisualElement use only for the demo-hand mount, cs:267-320), `Mascot/{DropHomeRule, MascotSources, MascotProfile, MascotAnimator, MascotContract, AzuPlacement, MascotPresenceHost, MascotPresence}.cs`, `GuideRegistrations.cs`.
Kit read for comparison: `Services/Runtime/Ui/Components/Surfaces/{TsPanel.cs, TsPanelBar.cs, TsSheet.cs, Surfaces.uss}`, `Chips/TsChipRow.cs`, `Mini/Mini.uss`, `Messages/TsProgress.cs`, `Type/{TsText.cs, Type.uss}`, `Talk/Talk.uss`, `Theme/Generated/Theme.default.uss` (token greps).
