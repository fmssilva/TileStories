/* The theme (merge P1b.1, THEME_MAP.md): Unity's ThemeAsset as data, written onto the phone as class rules. The Lab specifies Unity,
   so the table has the asset's shape and names: D.theme = Theme.default.asset (TileStories/Assets/Framework/Runtime/Resources/
   TileStories/Themes; ThemeAsset.cs): key, defaultMode, shared (the values every mode shares), modes (one token set per mode), knobs
   (a wall's closed choices: ThemeKnobOption, the values one option lays over the theme's) and type (the font keys). A token is
   {name, value[, proposed, note]}; a colour is "#RRGGBB" or "#RRGGBB@alpha" (Unity's rgb() / rgba()). Unity's values win
   (_4.2_Lab_Merge_Plan.md §5 call 6): tests/test10g checks every token against Theme.default.uss and the asset's knobs. A token,
   knob or option Unity does not have yet is flagged proposed: true (the additions for the ThemeAsset, THEME_MAP.md §1.2); the test
   fails when Unity adds one, so the flag comes off. A token whose flag is a string ("developer 2026-11-17, call 10") is a value the
   developer approved (_4.2_Lab_Merge_Plan.md §5: call 10, the dark mode is W's App dark, Premium's warm layered near-black, Playful's
   azulejo navy; calls 15 and 17, the theme and component gates): it keeps Unity's name (or a proposed one) and the test pins its value.
   D.theme.card holds CardTokens.uss's card-level metrics the Lab's parts read (the test pins them to that .uss). A proposed token the
   developer has not approved yet carries awaiting: true (App › Design system › Additions for the ThemeAsset lists every one).
   The theme's picks are the app's default D.app.theme with the wall's override D.wall.theme over it, slot by slot (wallTheme(), D23) (WallConfigData, guess): its Default Mode and one option per knob. Each knob is a design
   field, one cell per style and mode (core/scope.js); a style declares its own option of every knob (own: Playful's Cobalt, Round,
   Solid), which a new cell starts with and an empty cell shows (call 37 b), and never wins over a cell (call 33 h).
   applyTokens() writes the table into one style element as class rules (ThemeUssGenerator's shape: .ts-app.ts-theme-default.
   ts-mode-<mode>, the font rule, then one rule per knob option: .ts-<knob>-<option>), again on every configChanged. Every root
   that draws the app carries ts-app + its classes (themeMark): a mode or knob change swaps one class on each (themeSwap =
   ThemeController.SetMode). The Lab blends see-through colours in sRGB (CSS cannot do otherwise); Unity renders in linear
   colour, so the contrast helpers below compose in linear light, as ThemeContrastTests does. */
D.theme={key:"default",defaultMode:"light",
 shared:{
  lengths:[
    {name:"--ts-line-width",value:"1px"},{name:"--ts-size-body",value:"16px"},{name:"--ts-size-body-open",value:"17px"},
    {name:"--ts-size-title",value:"24px"},{name:"--ts-size-caption",value:"14px"},{name:"--ts-size-lede",value:"19px"},
    {name:"--ts-size-heading",value:"20px"},{name:"--ts-size-hero",value:"40px"},{name:"--ts-size-hero-narrow",value:"34px"},
    {name:"--ts-size-dropcap",value:"48px"},{name:"--ts-size-quote",value:"22px"},{name:"--ts-radius-s",value:"6px"},{name:"--ts-radius-m",value:"12px"},
    {name:"--ts-radius-l",value:"20px"},{name:"--ts-radius-xl",value:"30px"},{name:"--ts-radius-round",value:"50%"},{name:"--ts-space-1",value:"4px"},
    {name:"--ts-space-2",value:"8px"},{name:"--ts-space-3",value:"12px"},{name:"--ts-space-4",value:"16px"},{name:"--ts-space-5",value:"24px"},
    {name:"--ts-space-6",value:"32px"},{name:"--ts-touch-target",value:"48px",proposed:true,note:"call 15 B1: Unity's CardTokens.uss value, moved up into the theme"},
    {name:"--ts-block-gap",value:"16px",proposed:true,note:"P6.1 (BLOCKS_MAP §4): the one rhythm between a card's blocks (each block's item holds half above and half below); no block keeps a margin of its own",unity:"CardTokens.uss length; BlockFrame's spacing"},
    {name:"--ts-tap-slop",value:"10px",proposed:true,note:"call 16 (BLOCKS_MAP decision 2): a tap is a move under 10 px, a fixed rule; every gesture host (3D, 360) reads it, so a drag never opens or taps",unity:"ThemeAsset length; TapSlopRule"},
    {name:"--ts-size-display",value:"28px",proposed:true},{name:"--ts-size-panel-title",value:"26px",proposed:true,awaiting:true,note:"round L1c (R1 §2.2 Title, check 6): the On-tap panel's title, 1.6 x body (Playful 27.5 on its 17)",unity:"ThemeAsset length; .ts-type--panel-title"},
    {name:"--ts-tap-picture",value:"120px",proposed:true,awaiting:true,note:"round L1c (R1 check 5): the immersive card's clear picture above its words; the picture bleeds under the whole card (>= 45 % of it clear)",unity:"OnTapView picture height; TsMaskedImage"},
    {name:"--ts-icon-button-main",value:"--ts-icon-button-m",proposed:true,awaiting:true,note:"round L1c (R2 check 14): the main action's disc (Premium the medium disc; Playful 56 inside its target)",unity:"IconButtonView main size"},{name:"--ts-size-chip",value:"15px",proposed:true},
    {name:"--ts-size-eyebrow",value:"13px",proposed:true,note:"the 13 pt floor"},{name:"--ts-size-title-large",value:"32px",proposed:true},
    {name:"--ts-outline-width",value:"0px",proposed:true},
    /* round L1b: the editorial display (R1 §2.2), the Playful lip (R2 §2.1), the content motif (R1 §2.1) and the world depth (R1 §3) */
    {name:"--ts-size-display-xl",value:"64px",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"round L1b (R1/R2, 2026-12-01): Display XL, the entry pages' poster line (Start, Hello); 13 pt floor applies",unity:"ThemeAsset length; .ts-type--display-xl (Fraunces 144 Light static cut proposed; the Lab draws the SemiBold cut)"},
    {name:"--ts-display-size",value:"--ts-size-display-xl",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a role: Type voice resolves it (Editorial = Display XL, Quiet = --ts-size-hero)",unity:"ThemeAsset length written var(); the Type voice option rule"},
    {name:"--ts-display-tracking",value:"-0.02em",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"letter-spacing of the display lines (Editorial -2 %, Quiet 0)",unity:"USS letter-spacing"},
    {name:"--ts-title-tracking",value:"-0.005em",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"letter-spacing of a title (-0.5 %)",unity:"USS letter-spacing"},
    {name:"--ts-eyebrow-tracking",value:"0.08em",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"an eyebrow's caps (+8 %)",unity:"USS letter-spacing"},
    {name:"--ts-lip-s",value:"0px",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the lip under a small button (Premium none; Playful 3)",unity:"ButtonView's lip child height"},
    {name:"--ts-lip-m",value:"0px",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the lip under a medium button (Playful 4)",unity:"ButtonView's lip child height"},
    {name:"--ts-lip-l",value:"0px",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the lip under a large button (Playful 6)",unity:"ButtonView's lip child height"},
    {name:"--ts-tab-rise",value:"8px",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the arch tab over a wall label (R1 §2.9)",unity:"WallLabelView's tab sprite height"},
    {name:"--ts-label-min",value:"13px",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a world label never draws under 13 pt on the screen (constant angular size clamp)",unity:"WorldLabelScaleRule's floor"},
    /* call 15 D2-D9: the component sizes the registry reads (src/components/; COMPONENT_MAP §2.3); D1 is the card's --ts-chrome-disc */
    {name:"--ts-icon-button-m",value:"44px",proposed:true,note:"call 15 D2: the medium round icon button (the dock's controls)"},
    {name:"--ts-balloon-bead",value:"48px",proposed:true,awaiting:true,note:"call 106 (P9.0, study _4.3 A3): the tour balloon's Bead, a disc with the progress ring, its size on the screen whatever the distance",unity:"TourBalloon's Bead size (pt)"},
    {name:"--ts-balloon-caption",value:"260px",proposed:true,awaiting:true,note:"call 106 (P9.0): the tour balloon's Caption and Panel width (two lines of words and a thumbnail)",unity:"TourBalloon's Caption width (pt)"},
    {name:"--ts-balloon-panel",value:"60%",proposed:true,awaiting:true,note:"call 106 (P9.0): the tour balloon's Panel at most this share of the screen's height",unity:"TourBalloon's Panel max height"},
    {name:"--ts-balloon-string",value:"2px",proposed:true,awaiting:true,note:"call 106 (P9.0): the balloon's string at rest; stretched it thins to under half (world/balloon-leash.js)",unity:"the string LineRenderer's width"},
    {name:"--ts-icon-button-l",value:"52px",proposed:true,note:"call 15 D3: the large one (the one Play in view, the talk button)"},
    {name:"--ts-switch-width",value:"52px",proposed:true,note:"call 15 D4"},{name:"--ts-switch-height",value:"32px",proposed:true,note:"call 15 D5"},
    {name:"--ts-switch-thumb",value:"24px",proposed:true,note:"call 15 D6"},{name:"--ts-slider-thumb",value:"28px",proposed:true,note:"call 15 D7: the audio block keeps its own --ts-audio-knob"},
    {name:"--ts-bubble-tail",value:"12px",proposed:true,note:"call 15 D8: one tail for every bubble"},
    {name:"--ts-ontap-panel",value:"290px",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"R3 §1: On tap's panel width (plaque, bubble, card, lectern, signpost, note)",unity:"OnTapView worldSpaceSize width (pt)"},
    {name:"--ts-ontap-piece",value:"128px",proposed:"round L3b (the developer's review 2026-12-02: the picture in every recipe)",note:"the picture piece beside a body: a plate this wide (4:3), a balloon this wide",unity:"OnTapView piece worldSpaceSize"},
    {name:"--ts-ontap-balloon-w",value:"232px",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the balloon body's width (its words in its widest band)"},
    {name:"--ts-ontap-recess",value:"16px",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"R3 §2.9: the plaque's picture recessed behind its window (1.6 cm): its parallax shift per radian of turn",unity:"the picture quad z behind the panel"},
    {name:"--ts-ontap-mini",value:"46px",proposed:"round L3b (the developer's review 2026-12-02: smaller, close round the body)",note:"a mini balloon (Button look), its seeded share per slot (TAP_DECL.bunch.sizes); the tap target stays 44 pt through its hit area"},
    {name:"--ts-ontap-arc",value:"104px",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"Arc round the marker: the buttons' centres from the marker",unity:"OnTapArcRule radius (pt)"},
    /* sizes the registry found missing (P3.2): W's App sizes with no Unity token, awaiting the developer (design_review/p32_approvals.html) */
    {name:"--ts-button-height-s",value:"40px",proposed:true,note:"W's small button (the M button is the 48 pt target)"},
    {name:"--ts-button-height-l",value:"56px",proposed:true,note:"W's large button (Start, the first-launch pages)"},
    {name:"--ts-row-height",value:"56px",proposed:true,note:"W's list row, one line"},
    {name:"--ts-row-height-2",value:"72px",proposed:true,note:"W's list row, two lines (or a picture)"},
    /* call 24 (the Global Styles approvals): the type sizes the blocks need and the table lacked (G3), the block cards' corner (G5) */
    {name:"--ts-size-stat",value:"34px",proposed:true,note:"call 24 G3: a big number (Quick Facts, the quiz's score). Unity: a ThemeAsset length and .ts-type--stat",unity:"ThemeAsset length; USS .ts-type--stat"},
    {name:"--ts-size-ornament",value:"64px",proposed:true,note:"call 24 G3: a picture's placeholder initial, the quote mark. Unity: a ThemeAsset length and .ts-type--ornament",unity:"ThemeAsset length; USS .ts-type--ornament"},
    {name:"--ts-radius-card",value:"--ts-radius-m",proposed:true,note:"call 24 G5: a role, not a value: the medium radius (V7a folded the old card-corner option into the style's Roundness), so the Roundness knob reaches it",unity:"ThemeAsset length written var(--ts-radius-m) in Theme.default.uss; the cards knob's option rule"},
    {name:"--ts-fullballoon-w",value:"44px",proposed:true,note:"TOK-L: the Full balloon button pear, width",unity:"Balloon.uss .ts-full-balloon__balloon > disc width"},
    {name:"--ts-fullballoon-h",value:"54px",proposed:true,note:"TOK-L: the Full balloon button pear, height",unity:"Balloon.uss disc height"},
    {name:"--ts-fullballoon-foot",value:"8px",proposed:true,note:"TOK-L: room under the icon in the pear (its knot)",unity:"Balloon.uss disc padding-bottom"},
    {name:"--ts-fullballoon-icon",value:"24px",proposed:true,note:"TOK-L: the icon inside the pear",unity:"Balloon.uss icon width and height"},
    {name:"--ts-subrow-close",value:"28px",proposed:true,note:"TOK-L: the Sub-row corner close button disc (OT-66)",unity:"Nav.uss .ts-subrow__close disc"},
    {name:"--ts-subrow-close-icon",value:"16px",proposed:true,note:"TOK-L: the close icon",unity:"Nav.uss .ts-subrow__close icon"},
    {name:"--ts-subrow-kind-pad-top",value:"5px",proposed:true,note:"TOK-L: a compact kind button: room above (the sides are --ts-space-2, below --ts-space-1)",unity:"Nav.uss .ts-subrow__kind padding-top"},
    {name:"--ts-subrow-kind-radius",value:"16px",proposed:true,note:"TOK-L: a compact kind button corner",unity:"Nav.uss .ts-subrow__kind radius"},
    {name:"--ts-subrow-kind-disc-w",value:"24px",proposed:true,note:"TOK-L: a compact kind button icon disc, width",unity:"Nav.uss disc width"},
    {name:"--ts-subrow-kind-disc-h",value:"22px",proposed:true,note:"TOK-L: a compact kind button icon disc, height",unity:"Nav.uss disc height"},
    {name:"--ts-subrow-kind-icon",value:"20px",proposed:true,note:"TOK-L: a compact kind button icon",unity:"Nav.uss icon width and height"},
    {name:"--ts-subrow-kind-label",value:"13px",proposed:true,note:"TOK-L: a compact kind button word",unity:"Nav.uss label font-size"},
    {name:"--ts-subrow-row-radius",value:"18px",proposed:true,note:"TOK-L: the raised second row corner (OT-71/77)",unity:"Nav.uss layout-row radius"},
    {name:"--ts-subrow-row-edge",value:"3px",proposed:true,note:"TOK-L: the raised second row accent line on top",unity:"Nav.uss layout-row border-top-width"},
    {name:"--ts-scroll-width",value:"120px",proposed:true,note:"TOK-L: the parchment Scroll layout width (OT-76)",unity:"Nav.uss layout-scroll width"},
    {name:"--ts-scroll-pad-top",value:"21px",proposed:true,note:"TOK-L: the Scroll: room under the top roller",unity:"Nav.uss layout-scroll row padding-top"},
    {name:"--ts-scroll-pad-bottom",value:"25px",proposed:true,note:"TOK-L: the Scroll: room over the bottom roller",unity:"Nav.uss layout-scroll row padding-bottom"},
    {name:"--ts-scroll-kind-pad-top",value:"2px",proposed:true,note:"TOK-L: the Scroll: a kind room above (below: --ts-scroll-kind-pad-bottom)",unity:"Nav.uss layout-scroll kind padding-top"},
    {name:"--ts-scroll-kind-pad-bottom",value:"6px",proposed:true,note:"TOK-L: the Scroll: a kind room below",unity:"Nav.uss layout-scroll kind padding-bottom"},
    {name:"--ts-scroll-kind-height",value:"54px",proposed:true,note:"TOK-L: the Scroll: a kind least height",unity:"Nav.uss layout-scroll kind min-height"},
    {name:"--ts-scroll-kind-disc-w",value:"34px",proposed:true,note:"TOK-L: the Scroll: a kind disc width",unity:"Nav.uss disc width"},
    {name:"--ts-scroll-kind-disc-h",value:"28px",proposed:true,note:"TOK-L: the Scroll: a kind disc height",unity:"Nav.uss disc height"},
    {name:"--ts-scroll-kind-disc-radius",value:"11px",proposed:true,note:"TOK-L: the Scroll: a kind disc corner",unity:"Nav.uss disc radius"},
    {name:"--ts-scroll-kind-disc-edge",value:"1.5px",proposed:true,note:"TOK-L: the Scroll: a kind disc edge",unity:"Nav.uss disc border-width"},
    {name:"--ts-scroll-kind-label",value:"13px",proposed:true,note:"TOK-L: the Scroll: a kind word",unity:"Nav.uss label font-size"},
    {name:"--ts-scroll-close-top",value:"-2px",proposed:true,note:"TOK-L: the Scroll: the close button, above the top roller edge",unity:"Nav.uss layout-scroll close top"},
    {name:"--ts-edge-chevron",value:"26px",proposed:true,note:"TOK-L: the Edge indicator chevron (AT-41), the plate round it 0.7 of it",unity:"EdgeIndicatorView.ChevronPt"},
    {name:"--ts-edge-small-w",value:"210px",proposed:true,note:"TOK-L: the Edge indicator small panel, width (AT-42)",unity:"EdgeIndicatorView.SmallW"},
    {name:"--ts-edge-small-h",value:"64px",proposed:true,note:"TOK-L: the Edge indicator small panel, least height",unity:"EdgeIndicatorView.SmallH"},
    {name:"--ts-edge-small-photo",value:"52px",proposed:true,note:"TOK-L: the Edge indicator small panel photo",unity:"EdgeIndicatorView.SmallPhoto"},
    {name:"--ts-edge-small-pad",value:"6px",proposed:true,note:"TOK-L: the Edge indicator small panel, room above and below its photo",unity:"EdgeIndicatorView _small padding"},
    {name:"--ts-edge-small-gap",value:"8px",proposed:true,note:"TOK-L: the Edge indicator small panel, photo to name",unity:"EdgeIndicatorView _name margin-left"}],
  /* call 24 G2: the edge of a control whose edge is its only outline (an answer, an option, a choice, the segmented, the chip). A role
     resolved by the Editor option Control edges: Clear = --ts-line (3:1 and more on every ground), Quiet = --ts-hair (the old look) */
  colours:[
    {name:"--ts-progress-track",value:"--ts-hair",proposed:true,note:"P6.1 (the audio bar): a role, not a value: the track under a progress fill and the condition scale's empty steps, its own tone so a bar at 0 never reads full (3:1 against the fill in every look)",unity:"ThemeAsset colour role; ProgressView's track, the ConditionScale's empty segments"},
    {name:"--ts-control-edge",value:"--ts-line",proposed:true,note:"call 24 G2: a role, not a value: Control edges resolves it (Clear = --ts-line, Quiet = --ts-hair); --ts-hair stays for dividers and panel rims",unity:"ThemeAsset colour written var(--ts-line) in Theme.default.uss; ChoiceView, ChipView and the segmented take it as border-color"},
    {name:"--ts-scroll-wood-light",value:"#D9A868",proposed:true,note:"TOK-L: the Scroll roller: lit top, a drawn object keeps its own colours in every look and mode",unity:"ScrollPaper WoodLight"},
    {name:"--ts-scroll-wood-mid",value:"#B07A3C",proposed:true,note:"TOK-L: the Scroll roller: middle",unity:"ScrollPaper WoodMid"},
    {name:"--ts-scroll-wood-deep",value:"#7A4A1E",proposed:true,note:"TOK-L: the Scroll roller: foot",unity:"ScrollPaper WoodDeep"},
    {name:"--ts-scroll-wood-edge",value:"#4A2B10",proposed:true,note:"TOK-L: the Scroll roller: outline",unity:"ScrollPaper WoodEdge"},
    {name:"--ts-scroll-wood-knob",value:"#8A5828",proposed:true,note:"TOK-L: the Scroll roller: knob",unity:"ScrollPaper Knob"},
    {name:"--ts-scroll-wood-handle",value:"#5A3414",proposed:true,note:"TOK-L: the Scroll roller: handle (also the roller shadow base)",unity:"ScrollPaper Handle"},
    {name:"--ts-scroll-paper-rim",value:"#C99A5C",proposed:true,note:"TOK-L: the Scroll parchment: rim",unity:"ScrollPaper PaperRim"},
    {name:"--ts-scroll-paper-mid",value:"#EFD8A8",proposed:true,note:"TOK-L: the Scroll parchment: middle",unity:"ScrollPaper PaperMid"},
    {name:"--ts-scroll-paper-side",value:"#E3C48F",proposed:true,note:"TOK-L: the Scroll parchment: side",unity:"ScrollPaper PaperSide"},
    {name:"--ts-scroll-paper-edge",value:"#9A6A2E",proposed:true,note:"TOK-L: the Scroll parchment: torn edge line",unity:"ScrollPaper PaperEdge"},
    {name:"--ts-scroll-shadow-top",value:"#5A3414@0.22",proposed:true,note:"TOK-L: the top roller shadow on the parchment",unity:"ScrollPaper Rect shadow"},
    {name:"--ts-scroll-shadow-bottom",value:"#5A3414@0.18",proposed:true,note:"TOK-L: the bottom roller shadow on the parchment",unity:"ScrollPaper Rect shadow"},
    {name:"--ts-scroll-sheen",value:"#FFECC8@0.55",proposed:true,note:"TOK-L: the roller shine line",unity:"ScrollPaper Rect sheen"},
    {name:"--ts-scroll-ink",value:"#3E250C",proposed:true,note:"TOK-L: the Scroll kinds icon and word",unity:"Nav.uss layout-scroll kind color"},
    {name:"--ts-scroll-ink-edge",value:"#3E250C@0.55",proposed:true,note:"TOK-L: the Scroll kind disc edge",unity:"Nav.uss disc border-color"},
    {name:"--ts-scroll-close-ink",value:"#FFECC8@0.9",proposed:true,note:"TOK-L: the Scroll close icon on the roller",unity:"Nav.uss close icon color"}],
  /* call 24 G8: the three tint steps of a section colour (--fam) or the accent, in percent (the Lab mixes with color-mix; Unity has none) */
  tints:[
    {name:"--ts-tint-faint",value:7,proposed:true,note:"call 24 G8: a block's ground",unity:"C# FamilyTint(family, TintStep.Faint) in ThemeController"},
    {name:"--ts-tint-wash",value:14,proposed:true,note:"call 24 G8: selected, a result, the dialogue's own bubble",unity:"C# FamilyTint(family, TintStep.Wash)"},
    {name:"--ts-tint-ring",value:30,proposed:true,note:"call 24 G8: a halo, a timeline's line",unity:"C# FamilyTint(family, TintStep.Ring)"},
    {name:"--ts-tint-cue",value:60,proposed:true,note:"call 25 G16: a cue that has to catch the eye (the bar's ring, a term's glow, the guide's focus ring)",unity:"C# FamilyTint(family, TintStep.Cue)"},
    /* the focus ring: the outline round a phone control under the keyboard or switch control is the accent at this tint (100 in both
       Focus ring options: 3:1 and more on every ground); the Halo option adds a soft halo outside the ring at --ts-tint-focus-halo */
    {name:"--ts-tint-focus",value:100,proposed:true,note:"the focus ring: the accent at this tint (100: the accent itself, in both Focus ring options)",unity:"C# FamilyTint(accent, step) for the focus outline element (a 2 pt border, the keyboard and switch control's focus)"},
    {name:"--ts-tint-focus-halo",value:0,proposed:true,note:"call 29: the soft halo outside the focus ring, the accent at this tint (0: none, Focus ring Accent; Halo = --ts-tint-cue)",unity:"C# FamilyTint(accent, step) for a second outline element (or a sprite) outside the focus outline"}],
  /* call 25 G15: a fade over the card ends on the card's own ground (--ts-top-fade ends on the app's, darker than the card in dark). A
     gradient role: its two stops, clear then the card's ground; a use writes the direction (linear-gradient(to top, var(--ts-fade-card))) */
  gradients:[
    {name:"--ts-fade-card",value:"var(--ts-clear), var(--ts-sheet-open)",proposed:true,note:"call 25 G15: clear to the card's ground: the card's top band, a chip row's edge, the guide's fades over the card",unity:"a gradient sprite tinted with the sheet colour (FadePainter, like the top fade's top_shade.png)"}],
  /* call 24 G6: the shadow recipes on the elevation colours (dark panels keep none: those colours are clear in dark). Their geometry is
     Lab-only data: Unity has no box-shadow, so each recipe is a tinted 9-slice sprite; no offset goes into the ThemeAsset. The Shadows
     option (Off / Standard / Strong) picks the set; the halo ring and the text halo are not shadows of depth and stay in every set */
  shadows:[
    {name:"--ts-chosen-volume",value:"0 0 0 0 transparent",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",lab:true,note:"the chosen segment's own volume (none by default; Glass dark lights it)",unity:"none"},
    {name:"--ts-shadow-floating",value:"0 2px 8px var(--ts-elevation-1)",proposed:true,lab:true,note:"elevation 1: a pin, a step over a picture",unity:"sprite card_shadow_1 (9-slice), tinted --ts-elevation-1"},
    {name:"--ts-shadow-raised",value:"0 4px 16px var(--ts-elevation-2)",proposed:true,lab:true,note:"elevation 2: a card over the page (the deck, the postcard)",unity:"sprite card_shadow_2 (9-slice), tinted --ts-elevation-2"},
    {name:"--ts-shadow-overlay",value:"0 8px 32px var(--ts-elevation-3)",proposed:true,lab:true,note:"elevation 3: an overlay (a popup, a sheet over the card)",unity:"sprite card_shadow_3 (9-slice), tinted --ts-elevation-3"},
    {name:"--ts-shadow-ring",value:"0 0 0 var(--ts-chosen-border) color-mix(in srgb,var(--ts-accent) calc(var(--ts-tint-ring) * 1%),transparent)",proposed:true,lab:true,note:"the halo ring: the chosen border's width in the accent's ring tint",unity:"a 2 pt outline element (border) in FamilyTint(accent, Ring)"},
    {name:"--ts-shadow-ring-on-scrim",value:"0 0 0 var(--ts-chosen-border) var(--ts-on-scrim)",proposed:true,lab:true,note:"the halo ring over a picture",unity:"a 2 pt outline element in --ts-on-scrim"},
    {name:"--ts-shadow-text",value:"0 1px 6px var(--ts-text-halo)",proposed:true,lab:true,note:"the text halo: words on a picture (one shadow, as UI Toolkit draws one)",unity:"USS text-shadow 0 1 6 --ts-text-halo, or the -halo font atlas"}],
  /* call 15 D9: the draw order of the layers, Lab only (UI Toolkit draws by child order, COMPONENT_MAP §3.2): never in the ThemeAsset */
  numbers:[
    {name:"--ts-layer-sheet",value:10,proposed:true,lab:true},{name:"--ts-layer-guide",value:14,proposed:true,lab:true},
    {name:"--ts-layer-cue",value:16,proposed:true,lab:true},{name:"--ts-layer-toast",value:18,proposed:true,lab:true},
    {name:"--ts-layer-dialog",value:20,proposed:true,lab:true},
    {name:"--ts-arch-rise",value:0.32,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"round L1b (R1/R2, 2026-12-01): the content motif's rise as a share of the width (0 = Soft corners)",unity:"TsMaskedImage _ArchRise"},
    {name:"--ts-scrim-start",value:40,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §2.1: the bleed scrim starts at this % of the height",unity:"TsMaskedImage _ScrimStart; the ramp sprite's offset"},
    {name:"--ts-scrim-alpha",value:0.78,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §2.1: the scrim at the bottom (words 4.5:1 at the worst pixel)",unity:"TsMaskedImage _ScrimAlpha"},
    {name:"--ts-depth-label",value:1,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §3: a wall label's lift off the wall, cm (Depth: Flat 0, Layered 1, Deep 2)",unity:"WorldLayerRule z (cm)"},
    {name:"--ts-lean",value:0.5,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §2.9: a world panel turns this share of the way toward the phone",unity:"LeanToCameraRule k"},
    {name:"--ts-lean-max",value:25,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"degrees: the lean never past this",unity:"LeanToCameraRule max"},
    {name:"--ts-contact-shadow",value:0.28,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the soft shadow a lifted panel casts on the wall (alpha; Flat 0)",unity:"ContactShadow quad tint alpha"},
    {name:"--ts-wobble",value:0,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R2 §2.2: a drawn frame's wobble, px on a 200 pt edge (Neat 0.5, Sketchy 2.5, Doodle 4.5; Premium 0)",unity:"RoughFrame amplitude (Painter2D)"},
    {name:"--ts-hills",value:0,proposed:"V7d3",note:"a picture page's ground rising in two hills (components/shapes.css .ts-hill): 0 off (Premium), 1 on (Playful); a host makes room with it",unity:"the hills' sprites shown"},
    {name:"--ts-tilt",value:0,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R2 check 5 (L1c decision 1): the resting tilt of a card with words, degrees, at most 1 (x the place's factor, at most 1.24; never over AR)",unity:"style.rotate on the card"},
    {name:"--ts-tilt-picture",value:0,proposed:true,awaiting:true,note:"L1c decision 1: a picture's or pictogram's resting tilt, degrees (Playful 1.6-2.1)",unity:"style.rotate on the picture"},
    {name:"--ts-tilt-badge",value:0,proposed:true,awaiting:true,note:"L1c decision 1: a badge's or sticker's resting tilt, degrees (Playful 2.1-2.6)",unity:"style.rotate on the badge"},
    {name:"--ts-spring-snappy",value:700,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §4: stiffness of the snappy spring (positions, scale)",unity:"UiSpring stiffness"},
    {name:"--ts-spring-gentle",value:300,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §4: stiffness of the gentle spring (the morph, the sheet)",unity:"UiSpring stiffness"},
    {name:"--ts-spring-damping",value:0.9,proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §4: damping of both springs (1 under Calm)",unity:"UiSpring damping"},
    {name:"--ts-alpha-faint",value:0.55,proposed:true,note:"P6.3 (call 75 b): a faint line, Lost's outline (Faint and broken): the marker's ring and the card's sample of it at this opacity",unity:"ThemeAsset number; the ring sprite's tint alpha"}],
  durations:[
    {name:"--ts-duration",value:"0.22s"},{name:"--ts-duration-fast",value:"0.12s",proposed:true},{name:"--ts-duration-slow",value:"0.36s",proposed:true},{name:"--ts-duration-page-open",value:"0.42s",proposed:"V7e",note:"a page opening out of its preview (Android's container transform is about 0.3 s; 0.42 s keeps the zoom readable)",unity:"OriginZoomRule open length"},{name:"--ts-duration-page-close",value:"0.3s",proposed:"V7e",note:"a page folding back into its preview",unity:"OriginZoomRule close length"},
    {name:"--ts-duration-slower",value:"0.5s",proposed:true},{name:"--ts-duration-fade",value:"0.2s",proposed:true},
    /* call 24 G7: the loops (a pulse, a picture's slow drift): they keep obeying Calm and Reduced, which stop every loop the visitor did
       not start (services/motion.js, motionOf("ambient loop")); Reduced lists them at the fade's 0.2 s only so no duration escapes it */
    {name:"--ts-duration-pulse",value:"1.8s",proposed:true,note:"call 24 G7: a pulse, a shine, a draw (a loop: still under Calm and Reduced)",unity:"MotionService tween length"},
    {name:"--ts-duration-drift",value:"26s",proposed:true,note:"call 24 G7: a picture's slow pan or zoom (a loop: still under Calm and Reduced)",unity:"MotionService tween length"},
    {name:"--ts-duration-long",value:"1.1s",proposed:true,note:"call 26: a one-shot that leads the eye to a place (the guide's glint, the mascot's walk to it, the demo finger)",unity:"MotionService constant (a tween length)"},
    {name:"--ts-duration-press",value:"0.07s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"round L1b (R1/R2, 2026-12-01): a button sinks into its lip",unity:"USS transition on :active"},
    {name:"--ts-duration-release",value:"0.22s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"and comes back up",unity:"USS transition"},
    {name:"--ts-duration-pop",value:"0.28s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"Pop, the bubble from its tail",unity:"UiMotion preset length"},
    {name:"--ts-duration-draw",value:"0.2s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a line drawn from its marker",unity:"LineRenderer reveal"},
    {name:"--ts-duration-reveal",value:"0.48s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a picture revealed through its arch",unity:"TsMaskedImage _Reveal tween"},
    {name:"--ts-duration-morph",value:"0.42s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the panel morphing into the card sheet",unity:"UiSpring gentle; ghost element"},
    {name:"--ts-duration-exit",value:"0.17s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"an exit (about 60 % of its entrance)",unity:"UiMotion.Exit length"},
    {name:"--ts-duration-celebrate",value:"1.2s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a celebration, never over 1.5 s",unity:"UiMotion constant"},
    {name:"--ts-stagger",value:"0.04s",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the delay between a list's items (at most 6)",unity:"style.transitionDelay per child"},
    {name:"--ts-duration-blink",value:"1.2s",proposed:"AT-41 (decided OT5)",note:"the Edge indicator's blink: the chevron (and Playful's squeezed glow) fades 1 -> 0.25 -> 1 once per period",unity:"EdgeGuideRule.BlinkS"},{name:"--ts-duration-spring",value:"0.35s",proposed:true,awaiting:true,note:"call 106 (P9.0): the tour balloon's spring settles in this time, critically damped (Fun one soft overshoot); under Reduce Motion it fades instead",unity:"BalloonLeashRule's settle time"}],
  easings:[
    {name:"--ts-ease",value:"ease-out-cubic"},{name:"--ts-ease-emphasis",value:"ease-out-back",proposed:true},
    {name:"--ts-ease-emphasis-out",value:"ease-out-circ",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"round L1b (R1/R2, 2026-12-01): the emphasized decelerate (M3), USS ease-out-circ",unity:"USS keyword ease-out-circ"},
    {name:"--ts-ease-exit",value:"ease-in-cubic",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"an exit",unity:"USS keyword ease-in-cubic"},
    {name:"--ts-ease-wobble",value:"ease-out-elastic",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"Playful only: Wobble-in (Premium and Calm: ease-out-circ)",unity:"USS keyword ease-out-elastic"},
    {name:"--ts-ease-land",value:"ease-out-bounce",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"Playful only: Drop-in (Premium and Calm: ease-out-circ)",unity:"USS keyword ease-out-bounce"},
    {name:"--ts-ease-in-out",value:"ease-in-out-cubic",proposed:true,note:"call 24 G7: a turn that starts and ends at rest (the flip card), a loop's swing",unity:"USS keyword ease-in-out-cubic"}]},
 /* CardTokens.uss's card-level metrics the Lab's parts read (Unity: Screen/Cards/CardTokens.uss on the card's roots, .ts-card; merge
    plan §5 call 9: Unity's value wins where no fixed rule asks for W's; tests/test10g pins each to the .uss). Call 15: B6 the pill and
    the chip radii (no 999 px pill: a radius over half the height turns a pill into an egg), B8 the icon line (a length; Playful lays
    3px over it), D1 the small icon button (close, back) */
 card:{
  lengths:[
    {name:"--ts-pill-radius",value:"24px"},{name:"--ts-system-edge",value:"4px",proposed:true,awaiting:true,note:"round M2 system notices (2026-12-01): the tinted edge of an app-state notice (its status colour)",unity:"ThemeAsset length; SystemNoticeView (PROPOSED)"},{name:"--ts-chip-radius",value:"16px"},{name:"--ts-icon-stroke",value:"2px"},
    {name:"--ts-chrome-disc",value:"36px"},
    /* the registry's parts (src/components/, merge P3.2) read these card-level metrics as Unity has them */
    {name:"--ts-chip-height",value:"32px"},{name:"--ts-pill-min-width",value:"96px"},{name:"--ts-chosen-border",value:"2px"},{name:"--ts-focus-width",value:"--ts-chosen-border",proposed:true,awaiting:true,note:"round L1c: the focus ring's width on every focusable kit part (2 pt)",unity:"the focus outline element's border width"},
    {name:"--ts-focus-gap",value:"--ts-chosen-border",proposed:true,awaiting:true,note:"round L1c: the gap between a part and its focus ring",unity:"the focus outline element's offset"},
    {name:"--ts-choice-border",value:"2px"},{name:"--ts-choice-picture",value:"96px"},{name:"--ts-icon-size",value:"18px"},
    {name:"--ts-audio-glyph",value:"24px"},{name:"--ts-progress-height",value:"6px"},{name:"--ts-segment-height",value:"4px"},
    {name:"--ts-dot-size",value:"8px"},{name:"--ts-status-dot",value:"16px",proposed:true,awaiting:true,note:"round V1e: the AR button's status dot, wide enough for its mark (! or ×) and its half"},{name:"--ts-bubble-max-width",value:"85%"},{name:"--ts-thumb-size",value:"64px"},
    {name:"--ts-bar-height",value:"44px"},{name:"--ts-tab-underline",value:"3px"},{name:"--ts-handle-height",value:"20px"},
    {name:"--ts-drawer-max-width",value:"360px"},{name:"--ts-card-gutter",value:"20px",proposed:true,note:"call 24 G4: the card's side gutter (blocks, the page, a bleed's pull); Compact 16 (the density knob); a card metric, not a space step (call 15 B1)",unity:"CardTokens.uss length, overridden in the density class"},{name:"--ts-open-eyebrow-tracking",value:"1.9px"},{name:"--ts-media-height",value:"220px"},
    /* COMPONENT_MAP decision 1, settled by call 9 (and approved at the theme gate, call 15 E1-E6): W's size wins where a fixed rule asks
       for it (the 13 pt floor, the 48 pt target, _4.1.7 §6); each goes to Unity as a CardTokens.uss change and the token test pins it */
    {name:"--ts-grabber-width",value:"36px",proposed:"developer 2026-11-17, call 15",note:"E4: W's handle, shorter and thicker (Unity 40 x 4)"},
    {name:"--ts-grabber-height",value:"5px",proposed:"developer 2026-11-17, call 15",note:"E4"},
    {name:"--ts-navbar-label",value:"13px",proposed:"developer 2026-11-17, call 15",note:"E3: the 13 pt floor (Unity 11px)"},
    {name:"--ts-navbar-gap",value:"8px",proposed:true,note:"calls 91 a and 93 a (approved as built): the least room between two of the nav bar's items, so no profile lets two labels touch (Playful, PT, text L drew HistóriasMultimédia)",unity:"CardTokens.uss length; NavBarView: a margin-left on each item but the first (USS has no gap)"},
    {name:"--ts-hero-eyebrow-size",value:"13px",proposed:"developer 2026-11-17, call 15",note:"E5: the 13 pt floor (Unity 12px)"},
    {name:"--ts-open-eyebrow",value:"13px",proposed:"developer 2026-11-17, call 15",note:"E6: the 13 pt floor (Unity 12px)"}],
  /* the nav bar's numbers are unitless in CardTokens.uss (NavBarView reads them in C#) */
  numbers:[
    {name:"--ts-navbar-height",value:64,proposed:"developer 2026-11-17, call 15",note:"E1: W's 64 pt bar (Unity 62)"},
    {name:"--ts-navbar-disc-raised",value:48,proposed:"developer 2026-11-17, call 15",note:"E2: the 48 pt target (Unity 40)"}]},
 modes:[{key:"light",tokens:{
    colours:[
      {name:"--ts-bg",value:"--ts-pal-glass-stone-50-c"},{name:"--ts-surface",value:"--ts-pal-glass-grey-50"},{name:"--ts-chosen-face",value:"--ts-surface",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",note:"the chosen segment's face (a style may light it in dark)"},{name:"--ts-surface-2",value:"--ts-pal-glass-stone-50-c"},{name:"--ts-scrim",value:"#000000@0.7"},
      {name:"--ts-scrim-hero",value:"#0A0806@0.94"},{name:"--ts-on-scrim",value:"--ts-pal-glass-grey-50"},{name:"--ts-on-scrim-2",value:"--ts-pal-glass-stone-100"},{name:"--ts-on-scrim-3",value:"--ts-pal-glass-stone-300",proposed:true,note:"call 24 G9: the muted words on the always-dark viewer and player (a credit, a counter): 9.8:1 on the player's black, the same in both modes",unity:"ThemeAsset colour, the same in both modes"},
      {name:"--ts-hero-glow",value:"#0A0806@0.72"},{name:"--ts-text-halo",value:"#000000@0.85"},{name:"--ts-bar",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-top-shade",value:"#000000@0.5"},{name:"--ts-chrome-glass",value:"#FAF8F4@0.72"},
      {name:"--ts-chrome-band",value:"#FAF8F4@0.94"},{name:"--ts-top-fade",value:"--ts-pal-glass-stone-50-c"},{name:"--ts-navbar-glass",value:"#FAF8F4@0.72"},
      {name:"--ts-chrome-glass-hero",value:"#0A0806@0.92"},{name:"--ts-chrome-line-hero",value:"#FFFFFF@0.32"},{name:"--ts-on-scrim-ground",value:"#FFFFFF@0.06",proposed:"round V7c (light overlays in linear light)",note:"a light ground under words on the hero scrim (the tour buttons): 6 % in linear light keeps --ts-on-scrim at 4.5:1 over a sunlit picture; the hero line (32 %) under them read 2.2:1 once composed linearly. The Lab composes in sRGB, so it shows fainter than Unity",unity:"ThemeAsset colour role"},
      {name:"--ts-glass-ground",value:"#F4F0E8@0.62"},{name:"--ts-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-ink-2",value:"--ts-pal-glass-stone-800"},
      {name:"--ts-ink-3",value:"#4F473C"},{name:"--ts-on-accent",value:"--ts-pal-glass-grey-50"},{name:"--ts-accent",value:"--ts-pal-glass-blue-650"},
      {name:"--ts-accent-text",value:"--ts-pal-glass-blue-650"},{name:"--ts-accent-shine",value:"#2246AA"},{name:"--ts-accent-2",value:"#C9A227"},{name:"--ts-accent-ring",value:"--ts-accent",proposed:"V7d",note:"the ring of a chosen or focused piece (3:1): the accent, or a deeper shade where the accent is a light fill (Marigold)",unity:"ThemeAsset colour role"},
      {name:"--ts-line",value:"#6F665A"},{name:"--ts-hair",value:"#D9D2C6"},{name:"--ts-elevation-1",value:"#14110D@0.2"},
      {name:"--ts-elevation-2",value:"#14110D@0.32"},{name:"--ts-status-0",value:"--ts-pal-glass-green-650"},{name:"--ts-status-1",value:"#7A6200"},
      {name:"--ts-status-2",value:"--ts-pal-glass-orange-700"},{name:"--ts-status-3",value:"#A62B1F"},{name:"--ts-status-4",value:"#6B6B6B"},
      /* P6.3 (call 75 a): the condition scale reads green to deep red on Unity's status roles (0-3, 4 the grey); the deep red its end */
      {name:"--ts-status-5",value:"#6B1D24",proposed:true,note:"P6.3 (call 75 a): the condition scale's last colour, deep red (Lost's badge by default), after Unity's status-3 red",unity:"ThemeAsset colour role; the badge sprite's tint"},
      {name:"--ts-on-status",value:"--ts-pal-glass-grey-50",proposed:true,note:"P6.3: a step's symbol on its status disc (the badge): 4.5:1 and more on each status role",unity:"ThemeAsset colour role; the badge symbol's tint"},
      {name:"--ts-time-highlight",value:"#D2570F",proposed:true,awaiting:true,note:"round B2 (call 184 c): the time control's highlight, an event on the uniform ruler (the earthquake) and its zoom ruler's lens, orange in both modes; 3:1 against the glass",unity:"ThemeAsset colour role; TimeControlView's highlight band and the zoom lens"},
      {name:"--ts-time-highlight-text",value:"#B33A07",proposed:true,awaiting:true,note:"round B2: a highlight's words (its chip, its tick) on the glass, 4.5:1",unity:"ThemeAsset colour role"},
      {name:"--ts-map-ink",value:"--ts-pal-glass-stone-50",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): today's streets and the spots, a warm white",unity:"MapLayerView's line colour"},
      {name:"--ts-map-glow",value:"--ts-pal-glass-orange-350",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): the lines' soft glow, amber",unity:"MapLayerView's glow (an emissive URP ribbon)"},
      {name:"--ts-map-water",value:"--ts-pal-glass-teal-200",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): today's shoreline, a river blue",unity:"MapLayerView's shore line"},
      {name:"--ts-map-casing",value:"#140C04@0.78",proposed:true,awaiting:true,note:"round B3 (call 187 b): the dark casing under each map line and spot ring (the line stands out on light and dark tiles alike; the art keeps its colours in light and dark, so the same value in both)",unity:"MapLayerView's casing ribbon under the glow"},
      {name:"--ts-map-water-band",value:"#3FB8E8@0.34",proposed:true,awaiting:true,note:"round B3 (call 187 b): today's shore as a wide water band under its line (the river's edge read at a glance; the same value in both modes)",unity:"MapLayerView's shore band"},
      {name:"--ts-map-dim",value:"--ts-pal-glass-grey-950",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): the dim over the painting under the layers (at most 30 %, Calm 15 %: the one look rule)",unity:"MapLayerView's dim quad"},
      {name:"--ts-family-meta",value:"#5E574C"},{name:"--ts-family-about",value:"#7E4206"},{name:"--ts-family-media",value:"#1E4E8C"},
      {name:"--ts-family-guides",value:"#245733"},{name:"--ts-family-stories",value:"#7A2E5C"},{name:"--ts-family-ar",value:"#0F5E5A"},
      {name:"--ts-family-play",value:"#9A2F1F"},{name:"--ts-family-visit",value:"#5A4A8A"},{name:"--ts-family-community",value:"#7A4B00"},
      {name:"--ts-family-navigation",value:"#4A5A12"},{name:"--ts-family-meta-ink",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-about-ink",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-media-ink",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-guides-ink",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-stories-ink",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-ar-ink",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-play-ink",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-visit-ink",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-community-ink",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-navigation-ink",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-meta-text",value:"#38332C"},
      {name:"--ts-family-about-text",value:"#532902"},{name:"--ts-family-media-text",value:"#123461"},{name:"--ts-family-guides-text",value:"#163B21"},
      {name:"--ts-family-stories-text",value:"#581F41"},{name:"--ts-family-ar-text",value:"#063A37"},{name:"--ts-family-play-text",value:"#621B10"},
      {name:"--ts-family-visit-text",value:"#382D59"},{name:"--ts-family-community-text",value:"#4C2D00"},
      {name:"--ts-family-navigation-text",value:"#2D3808"},{name:"--ts-sheet-open",value:"--ts-pal-glass-grey-50-b"},{name:"--ts-glass-bar",value:"--ts-app-glass",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: bars, Mini, Sub-row, discs",unity:"ThemeAsset colour role"},{name:"--ts-glass-panel",value:"--ts-app-glass",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: panels over the camera (the guide panel, the AR panel, dialogs, notices, the wall panels)",unity:"ThemeAsset colour role"},{name:"--ts-glass-sheet",value:"--ts-sheet-open",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: sheets (the card at Half and Full, search)",unity:"ThemeAsset colour role"},{name:"--ts-glass-stack",value:"--ts-sheet-open",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: a sheet over another (the guide options over the card, the stop sheet)",unity:"ThemeAsset colour role"},{name:"--ts-navbar-cta-ink",value:"--ts-ink",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"the navbar CTA glyph",unity:"ThemeAsset colour role; TsNavBar"},{name:"--ts-mat-balloon-lip",value:"--ts-wall-mark",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"the Balloon material's lip (OT-110)",unity:"ThemeAsset colour role; Balloon.uss"},{name:"--ts-locate-teal-hi",value:"--ts-pal-glass-green-300"},
      {name:"--ts-locate-teal-lo",value:"--ts-pal-glass-teal-650"},{name:"--ts-locate-teal-rim",value:"#086C56"},{name:"--ts-locate-green-hi",value:"--ts-pal-glass-olive-300"},
      {name:"--ts-locate-green-lo",value:"--ts-pal-glass-green-600"},{name:"--ts-locate-green-rim",value:"#286E1C"},{name:"--ts-locate-cyan-hi",value:"--ts-pal-glass-teal-250"},
      {name:"--ts-locate-cyan-lo",value:"--ts-pal-glass-teal-600"},{name:"--ts-locate-cyan-rim",value:"#076A94"},{name:"--ts-locate-disc",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-locate-disc-edge",value:"--ts-pal-glass-grey-100"},{name:"--ts-locate-shadow",value:"#000000@0.28"},{name:"--ts-locate-halo",value:"#000000@0.8"},
      {name:"--ts-locate-chip",value:"#FFFFFF@0.96"},{name:"--ts-locate-chip-ink",value:"--ts-pal-glass-teal-850"},{name:"--ts-locate-glass",value:"#FFFFFF@0.78"},
      {name:"--ts-locate-glass-line",value:"#FFFFFF@0.95"},{name:"--ts-section-neutral",value:"#6B6359"},
      {name:"--ts-glass-edge",value:"#FFFFFF@0.75"},{name:"--ts-glass-hi",value:"#FFFFFF@0.9"},{name:"--ts-glass-shadow",value:"#14110D@0.16"},
      {name:"--ts-correct",value:"#17541B"},{name:"--ts-wrong",value:"#8E1B12"},{name:"--ts-result-fill",value:"#1E3A8A@0.14"},
      {name:"--ts-video-letterbox",value:"#000000"},{name:"--ts-clear",value:"#000000@0"},{name:"--ts-family-about-light",value:"#E28C32@0.549019635"},
      {name:"--ts-family-about-light-2",value:"#F0C86E@0.4509804"},{name:"--ts-family-about-sweep",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-stories-light",value:"#AA5ABE@0.549019635"},{name:"--ts-family-stories-light-2",value:"#EB8CAA@0.4509804"},
      {name:"--ts-family-stories-sweep",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-media-light",value:"#467DDC@0.549019635"},
      {name:"--ts-family-media-light-2",value:"#6EC8E6@0.4509804"},{name:"--ts-family-media-sweep",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-guides-light",value:"#46A564@0.549019635"},{name:"--ts-family-guides-light-2",value:"#BED26E@0.4509804"},
      {name:"--ts-family-guides-sweep",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-play-light",value:"#DE5F46@0.549019635"},
      {name:"--ts-family-play-light-2",value:"#F0AA5A@0.4509804"},{name:"--ts-family-play-sweep",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-visit-light",value:"#7D69D2@0.549019635"},{name:"--ts-family-visit-light-2",value:"#B496EB@0.4509804"},
      {name:"--ts-family-visit-sweep",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-community-light",value:"#D7A03C@0.549019635"},
      {name:"--ts-family-community-light-2",value:"#F0CD78@0.4509804"},{name:"--ts-family-community-sweep",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-ar-light",value:"#32AAA0@0.549019635"},{name:"--ts-family-ar-light-2",value:"#78D7C8@0.4509804"},
      {name:"--ts-family-ar-sweep",value:"--ts-pal-glass-grey-50"},{name:"--ts-family-meta-light",value:"#A09178@0.549019635"},
      {name:"--ts-family-meta-light-2",value:"#CDC3AA@0.4509804"},{name:"--ts-family-meta-sweep",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-family-navigation-light",value:"#96AF3C@0.549019635"},{name:"--ts-family-navigation-light-2",value:"#C8D778@0.4509804"},
      {name:"--ts-family-navigation-sweep",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-app-glass",value:"#FBFAF7@0.78",proposed:true,note:"the app glass over the camera (W)"},
      {name:"--ts-app-glass-edge",value:"#14110D@0.12",proposed:true,note:"its rim"},
      {name:"--ts-dot-ok",value:"#1E8E3E",proposed:true,awaiting:true,note:"round V1c: the AR button's status dot, 3:1 on its solid ring (--ts-dot-ring) over any picture; both modes (the light glass): found (4.0:1)"},{name:"--ts-dot-look",value:"#D86A00",proposed:true,awaiting:true,note:"looking or limited, orange (3.4:1)"},{name:"--ts-dot-lost",value:"#D93025",proposed:true,awaiting:true,note:"lost, red (4.6:1)"},{name:"--ts-dot-error",value:"#7A1C1C",proposed:true,awaiting:true,note:"the camera refused or an error, dark red (10:1)"},{name:"--ts-dot-off",value:"#757575",proposed:true,awaiting:true,note:"off, grey (4.4:1)"},{name:"--ts-dot-ring",value:"#FBFAF7",proposed:true,awaiting:true,note:"the dot's solid ring (the glass's colour, opaque)"},{name:"--ts-glass-over",value:"#FBFAF7@0.55",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"the light glass over pictures and the camera in light mode (30 §3.5, A); Unity (linear) #FBFAF7@0.30 = 5.4:1 under the ink on the worst pixel; every piece on it blurs what lies behind as the bar does (one density, components/surfaces.css)"},{name:"--ts-glass-over-ink",value:"--ts-pal-glass-stone-950",proposed:true,awaiting:true,note:"its words and icons (one ink: a second, lighter one fails 4.5:1 on black)"},{name:"--ts-glass-over-edge",value:"#FFFFFF@0.6",proposed:true,awaiting:true,note:"its thin light rim"},{name:"--ts-glass-read",value:"#FBFAF7@0.88",proposed:true,awaiting:true,note:"round V1b: the light glass under words to read over the wall (the card on the wall): denser than --ts-glass-over so a busy picture never fights the paragraph; Unity (linear) 0.62"},{name:"--ts-glass-over-shadow",value:"#14110D@0.22",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"its soft shadow, fitted to the piece"},{name:"--ts-glass-over-on",value:"--ts-pal-glass-grey-50",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"round V1d: the words on a piece filled with --ts-glass-over-ink (the chosen Screen ‖ Wall, the main button over a picture)"},
      {name:"--ts-panel",value:"--ts-pal-glass-grey-50-b",proposed:true,note:"panels and sheets of the app"},
      {name:"--ts-tonal",value:"#E9E3D8",proposed:true,note:"a tonal button"},{name:"--ts-notify",value:"#A1201A",proposed:true,note:"a notification dot"},
      {name:"--ts-on-notify",value:"--ts-pal-glass-grey-50",proposed:true},
      {name:"--ts-action-button",value:"#FFFFFF@0.94",proposed:true,note:"icon buttons over the camera; ink --ts-ink"},
      {name:"--ts-tag",value:"#FFFFFF@0.94",proposed:true},{name:"--ts-wall-label",value:"#FAF8F4@0.94",proposed:true,note:"a label on the wall"},
      {name:"--ts-wall-label-ink",value:"--ts-pal-glass-stone-950",proposed:true},
      {name:"--ts-elevation-3",value:"#14110D@0.4",proposed:true,note:"an overlay; no shadow on dark panels"},
      {name:"--ts-outline",value:"--ts-pal-glass-stone-950",proposed:true,note:"the outline (width 0 in Premium)"},
      {name:"--ts-shadow-hard",value:"#000000@0",proposed:true,note:"a hard shadow (none in Premium)"},
      {name:"--ts-highlight",value:"#FFD98A@0.62",proposed:true,note:"the read-along wash; its line is --ts-accent"},
      {name:"--ts-aurora-light",value:"#000000@0",proposed:true,note:"Aurora, the dark panels living light (none in light)"},
      {name:"--ts-aurora-light-2",value:"#000000@0",proposed:true},
      {name:"--ts-picture-dim",value:"#000000@0",proposed:true,note:"call 17 F27: none in light; black at 8 % over block pictures in dark"},
      {name:"--ts-wall-mark",value:"--ts-pal-glass-orange-400",proposed:true,note:"the guide's marks on the wall (the found and near rings, the glint, the pointer): the camera is their ground, so one gold in both modes, with a --ts-chrome-glass-hero halo"},
      {name:"--ts-wall-string",value:"--ts-on-scrim",proposed:"V7d3",note:"a line drawn on the wall: the tour balloon's string, On tap's line (Premium the picture's light ink; Playful the accent)"},{name:"--ts-wall-route",value:"--ts-wall-mark",proposed:"V7d3",note:"a route's marks on the wall: the route line, the wall strip's beads, the welcome's glow (Premium the wall gold; Playful the accent)"},{name:"--ts-wall-route-ink",value:"--ts-ink",proposed:"V7d3",note:"the words on a route mark"},
      {name:"--ts-correct-fill",value:"#17541B@0.1",proposed:true,note:"a right answer's wash (--ts-correct at 10 %): its words stay --ts-ink, 7:1"},
      {name:"--ts-wrong-fill",value:"#8E1B12@0.08",proposed:true,note:"a wrong answer's wash (--ts-wrong at 8 %)"},
      {name:"--ts-on-media-fill",value:"--ts-pal-glass-grey-50",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §2.3: the one filled pill on a picture is white",unity:"ThemeAsset colour role"},
      {name:"--ts-on-media-fill-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ThemeAsset colour role"},
      {name:"--ts-outline-on-media",value:"#FFFFFF@0.7",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a ghost outline on a picture",unity:"ThemeAsset colour role"},
      {name:"--ts-rim-on-media",value:"#FFFFFF@0.24",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the 1 px light rim of a bleed card",unity:"ThemeAsset colour role"},
      {name:"--ts-scrim-tint",value:"#0A0806",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the scrim's colour when the picture's record names none (a record's scrimTint wins)",unity:"TsMaskedImage _ScrimTint; MediaRecord.scrimTint"},
      {name:"--ts-label-shadow",value:"#14110D@0.28",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the soft contact shadow of a world label or panel on the wall",unity:"ContactShadow sprite tint"},
      {name:"--ts-role-story",value:"#FFFFFF@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the story action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-story-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-story-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-guide",value:"#FFFFFF@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the guide action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-guide-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-guide-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-save",value:"#FFFFFF@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the save action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-save-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-save-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-media",value:"#FFFFFF@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the media action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-media-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-media-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-play",value:"#FFFFFF@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the play action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-play-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-play-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-system-bg",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"round M2 system notices (2026-12-01): an app-state notice's solid ground (offline, back online, the flat wall, the wall out of view, the pack offer): never glass, so it never reads as a place label",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-ink",value:"--ts-pal-glass-stone-50-b",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"its words",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-ink-2",value:"#D9D1C3",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"its second line",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-info",value:"#9DB4F5",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the tone of a notice that informs (the flat wall, the wall out of view, the pack offer): its edge and icon, 3:1 on its ground",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-warn",value:"#F0A04B",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the tone of a notice that warns (offline, slow network)",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-ok",value:"#7FCB83",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the tone of a notice that confirms (back online)",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-positive",value:"#2F7A4B",proposed:"round L3g (the consent's Yes: the developer 2026-12-03, green and on the right)",note:"a yes that agrees (the consent's Yes): its fill; never the view's one accent action, and never bigger than its No",unity:"ThemeAsset colour role; ButtonView ts-btn--positive"},
      {name:"--ts-on-positive",value:"--ts-pal-glass-grey-50",proposed:"round L3g (the consent's Yes: the developer 2026-12-03, green and on the right)",note:"its words, 4.5:1 on --ts-positive",unity:"ButtonView ts-btn--positive label"},{name:"--ts-warning",value:"#A84F00",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Warning kind's fill (a button, a chip, a dialog's main button): a step that needs care; its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--warning"},{name:"--ts-on-warning",value:"#FFFFFF",proposed:"round V7b (the kinds Warning and Destructive)"},{name:"--ts-danger",value:"#B3261E",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Destructive kind's fill (delete, stop for good) and the error tone (a field's error, an error notice): its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--destructive, FieldView ts-field--error"},{name:"--ts-on-danger",value:"#FFFFFF",proposed:"round V7b (the kinds Warning and Destructive)"},{name:"--ts-press-shade",value:"#05070B@0.1",proposed:"round V7b (the pressed state, seen in a still print)",note:"the shade a pressed control takes over its ground, with its sink: never colour alone",unity:"a tint child over the control's ground on :active (Native)"},
      {name:"--ts-ontap-face",value:"#FBF8F2",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"On tap's body ground (plaque, bubble, card, lectern): opaque, the words' ground",unity:"OnTapView body tint"},
      {name:"--ts-ontap-ink",value:"--ts-pal-glass-stone-950",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the body's title"},
      {name:"--ts-ontap-ink-2",value:"--ts-pal-glass-stone-800",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the body's line and button labels"},
      {name:"--ts-ontap-eye",value:"#6B4D17",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the eyebrow (R3 §3: 13 px, 4.5:1 on the body)"},
      {name:"--ts-mat-brass-gold",value:"#96702E@0.55",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the plaque's passe-partout hairline and window edge"},
      {name:"--ts-ontap-line",value:"--ts-pal-glass-stone-950",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the line's core (R3 §2.1)",unity:"OnTapLine LineRenderer core band"},
      {name:"--ts-ontap-halo",value:"--ts-pal-glass-grey-50",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the line's halo: one of the two tones always contrasts with the wall",unity:"OnTapLine halo bands"},
      {name:"--ts-mat-balloon",value:"--ts-pal-glass-grey-50",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the balloon's light side",unity:"balloon sprite tint"},
      {name:"--ts-mat-balloon-2",value:"#EDE4D3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the balloon's shaded side (the words' worst ground)"},
      {name:"--ts-mat-balloon-lip",value:"--ts-wall-mark",proposed:"L-DC4 (Unity U-OT8: OT-108, OT-110)",note:"the main On tap balloon's gold lip under it (as the balloon buttons')",unity:"Balloon.uss --hand-lip-col"},
      {name:"--ts-mat-wood",value:"#EED3A6",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the signpost's plank",unity:"plank sprite"},
      {name:"--ts-mat-wood-2",value:"#DDB680",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the plank's grain (its worst ground)"},
      {name:"--ts-mat-wood-edge",value:"#5A3519",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the plank's edge and the post"},
      {name:"--ts-mat-wood-ink",value:"#3B230F",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the plank's title"},
      {name:"--ts-mat-wood-ink-2",value:"#4E3118",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the plank's line"},
      {name:"--ts-mat-wood-eye",value:"#6E330D",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the plank's eyebrow"},
      {name:"--ts-mat-paper",value:"#FFFDF3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the pinned note (light: paper; dark: a chalk slate)",unity:"note sprite"},
      {name:"--ts-mat-paper-ink",value:"#1B2A6B",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the note's title"},
      {name:"--ts-mat-paper-ink-2",value:"#2E3B78",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the note's line"},
      {name:"--ts-mat-paper-eye",value:"#A8431A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the note's eyebrow"},
      {name:"--ts-mat-paper-frame",value:"#FFFDF3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the slate's wooden frame (dark)"},
      {name:"--ts-mat-paper-tape",value:"#F6DC8C@0.78",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the note's tape"},
      {name:"--ts-mat-brass",value:"#F1DC9C",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the lectern's rod, its light side",unity:"rod LineRenderer ramp"},
      {name:"--ts-mat-brass-2",value:"#8A6420",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"the rod's dark side"},
      {name:"--ts-ontap-disc-rim",value:"--ts-pal-glass-stone-950",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)",note:"R3 §3: a Premium-light disc on the sunlit wall keeps its edge with a 1.5 pt ink rim",unity:"ButtonView rim"}],
    lengths:[
      {name:"--ts-rim-band",value:"3px"}],
    numbers:[
      {name:"--ts-rim-sweep-arc",value:62},{name:"--ts-app-glass-blur",value:28,proposed:true,note:"px; Unity: the camera-blur radius"}]}},
  {key:"dark",tokens:{
    colours:[
      {name:"--ts-bg",value:"#100F0D"},{name:"--ts-surface",value:"#26231F",proposed:"developer 2026-11-17, call 10"},{name:"--ts-chosen-face",value:"--ts-surface",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",note:"the chosen segment's face (a style may light it in dark)"},{name:"--ts-surface-2",value:"#26231F",proposed:"developer 2026-11-17, call 10",note:"round L2b: Unity's #26231F (its measured audit, M2.0); the Lab aligned, ink-2 on it re-checked in linear light"},{name:"--ts-scrim",value:"#000000@0.7"},
      {name:"--ts-scrim-hero",value:"#0A0806@0.94"},{name:"--ts-on-scrim",value:"--ts-pal-glass-grey-50"},{name:"--ts-on-scrim-2",value:"--ts-pal-glass-stone-100"},{name:"--ts-on-scrim-3",value:"--ts-pal-glass-stone-300",proposed:true,note:"call 24 G9: the muted words on the always-dark viewer and player (a credit, a counter): 9.8:1 on the player's black, the same in both modes",unity:"ThemeAsset colour, the same in both modes"},
      {name:"--ts-hero-glow",value:"#0A0806@0.72"},{name:"--ts-text-halo",value:"#000000@0.85"},{name:"--ts-bar",value:"--ts-pal-glass-grey-900"},
      {name:"--ts-top-shade",value:"#000000@0.5"},{name:"--ts-chrome-glass",value:"#1A1B1E@0.72"},
      {name:"--ts-chrome-band",value:"#1A1B1E@0.99"},{name:"--ts-top-fade",value:"#100F0D"},{name:"--ts-navbar-glass",value:"#1A1B1E@0.98"},
      {name:"--ts-chrome-glass-hero",value:"#0A0806@0.92"},{name:"--ts-chrome-line-hero",value:"#FFFFFF@0.32"},{name:"--ts-on-scrim-ground",value:"#FFFFFF@0.06",proposed:"round V7c (light overlays in linear light)",note:"a light ground under words on the hero scrim (the tour buttons): 6 % in linear light keeps --ts-on-scrim at 4.5:1 over a sunlit picture; the hero line (32 %) under them read 2.2:1 once composed linearly. The Lab composes in sRGB, so it shows fainter than Unity",unity:"ThemeAsset colour role"},
      {name:"--ts-glass-ground",value:"#100F0D@0.8"},{name:"--ts-ink",value:"--ts-pal-glass-stone-50-b"},{name:"--ts-ink-2",value:"#D9D1C3"},
      {name:"--ts-ink-3",value:"#C2B9A8"},{name:"--ts-on-accent",value:"#1A1206"},{name:"--ts-accent",value:"--ts-pal-glass-orange-400"},
      {name:"--ts-accent-text",value:"--ts-pal-glass-orange-400"},{name:"--ts-accent-shine",value:"#FFF1C8"},{name:"--ts-accent-2",value:"#B47828"},{name:"--ts-accent-ring",value:"--ts-accent",proposed:"V7d"},
      {name:"--ts-line",value:"#9A9181"},{name:"--ts-hair",value:"#3C3A37",proposed:"developer 2026-11-17, call 10"},{name:"--ts-elevation-1",value:"#000000@0"},
      {name:"--ts-elevation-2",value:"#000000@0"},{name:"--ts-status-0",value:"#6FBF73"},{name:"--ts-status-1",value:"#C9B458"},
      {name:"--ts-status-2",value:"#E0913A"},{name:"--ts-status-3",value:"#E2735C"},{name:"--ts-status-4",value:"#8E8E8E"},
      {name:"--ts-status-5",value:"#E07A92",proposed:true,note:"P6.3 (call 75 a): the deep red in dark: a rose, light as Unity's dark status roles are (the symbol dark on it), apart from status-3's coral",unity:"ThemeAsset colour role"},
      {name:"--ts-on-status",value:"--ts-pal-glass-stone-950",proposed:true,note:"P6.3: the symbol on a status disc in dark (the dark status roles are light)",unity:"ThemeAsset colour role"},
      {name:"--ts-time-highlight",value:"#F28C28",proposed:true,awaiting:true,note:"round B2 (call 184 c): the time control's highlight, an event on the uniform ruler (the earthquake) and its zoom ruler's lens, orange in both modes; 3:1 against the glass",unity:"ThemeAsset colour role; TimeControlView's highlight band and the zoom lens"},
      {name:"--ts-time-highlight-text",value:"#F59A3D",proposed:true,awaiting:true,note:"round B2: a highlight's words (its chip, its tick) on the glass, 4.5:1",unity:"ThemeAsset colour role"},
      {name:"--ts-map-ink",value:"--ts-pal-glass-stone-50",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): today's streets and the spots, a warm white",unity:"MapLayerView's line colour"},
      {name:"--ts-map-glow",value:"--ts-pal-glass-orange-350",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): the lines' soft glow, amber",unity:"MapLayerView's glow (an emissive URP ribbon)"},
      {name:"--ts-map-water",value:"--ts-pal-glass-teal-200",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): today's shoreline, a river blue",unity:"MapLayerView's shore line"},
      {name:"--ts-map-casing",value:"#140C04@0.78",proposed:true,awaiting:true,note:"round B3 (call 187 b): the dark casing under each map line and spot ring (the line stands out on light and dark tiles alike; the art keeps its colours in light and dark, so the same value in both)",unity:"MapLayerView's casing ribbon under the glow"},
      {name:"--ts-map-water-band",value:"#3FB8E8@0.34",proposed:true,awaiting:true,note:"round B3 (call 187 b): today's shore as a wide water band under its line (the river's edge read at a glance; the same value in both modes)",unity:"MapLayerView's shore band"},
      {name:"--ts-map-dim",value:"--ts-pal-glass-grey-950",proposed:true,awaiting:true,note:"round B2 (_4.10 §5.2): the map layers over the painting (the art keeps its colours in light and dark, so the same value in both): the dim over the painting under the layers (at most 30 %, Calm 15 %: the one look rule)",unity:"MapLayerView's dim quad"},
      {name:"--ts-family-meta",value:"#C4BAA8"},{name:"--ts-family-about",value:"#E8A85A"},{name:"--ts-family-media",value:"#8DB8EA"},
      {name:"--ts-family-guides",value:"#8FD19E"},{name:"--ts-family-stories",value:"#E3A3C8"},{name:"--ts-family-ar",value:"#7FD1C9"},
      {name:"--ts-family-play",value:"#F2A38F"},{name:"--ts-family-visit",value:"#C3B5F0"},{name:"--ts-family-community",value:"#E8C27C"},
      {name:"--ts-family-navigation",value:"#C4D678"},{name:"--ts-family-meta-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-family-about-ink",value:"--ts-pal-glass-stone-950"},
      {name:"--ts-family-media-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-family-guides-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-family-stories-ink",value:"--ts-pal-glass-stone-950"},
      {name:"--ts-family-ar-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-family-play-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-family-visit-ink",value:"--ts-pal-glass-stone-950"},
      {name:"--ts-family-community-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-family-navigation-ink",value:"--ts-pal-glass-stone-950"},{name:"--ts-family-meta-text",value:"#DBD6CC"},
      {name:"--ts-family-about-text",value:"#F1D0B3"},{name:"--ts-family-media-text",value:"#C5D8F3"},{name:"--ts-family-guides-text",value:"#B9E0C1"},
      {name:"--ts-family-stories-text",value:"#EECDDF"},{name:"--ts-family-ar-text",value:"#B0DFDA"},{name:"--ts-family-play-text",value:"#F7CDC4"},
      {name:"--ts-family-visit-text",value:"#DAD2F5"},{name:"--ts-family-community-text",value:"#EED2A7"},
      {name:"--ts-family-navigation-text",value:"#CEDD96"},{name:"--ts-sheet-open",value:"--ts-pal-glass-grey-900",proposed:"developer 2026-11-17, call 10"},{name:"--ts-glass-bar",value:"--ts-app-glass",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: bars, Mini, Sub-row, discs",unity:"ThemeAsset colour role"},{name:"--ts-glass-panel",value:"--ts-app-glass",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: panels over the camera (the guide panel, the AR panel, dialogs, notices, the wall panels)",unity:"ThemeAsset colour role"},{name:"--ts-glass-sheet",value:"--ts-sheet-open",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: sheets (the card at Half and Full, search)",unity:"ThemeAsset colour role"},{name:"--ts-glass-stack",value:"--ts-sheet-open",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"glass role: a sheet over another (the guide options over the card, the stop sheet)",unity:"ThemeAsset colour role"},{name:"--ts-navbar-cta-ink",value:"--ts-ink",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"the navbar CTA glyph",unity:"ThemeAsset colour role; TsNavBar"},{name:"--ts-mat-balloon-lip",value:"--ts-wall-mark",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"the Balloon material's lip (OT-110)",unity:"ThemeAsset colour role; Balloon.uss"},{name:"--ts-locate-teal-hi",value:"--ts-pal-glass-green-300"},
      {name:"--ts-locate-teal-lo",value:"--ts-pal-glass-teal-650"},{name:"--ts-locate-teal-rim",value:"--ts-pal-glass-green-300"},{name:"--ts-locate-green-hi",value:"--ts-pal-glass-olive-300"},
      {name:"--ts-locate-green-lo",value:"--ts-pal-glass-green-600"},{name:"--ts-locate-green-rim",value:"--ts-pal-glass-olive-300"},{name:"--ts-locate-cyan-hi",value:"--ts-pal-glass-teal-250"},
      {name:"--ts-locate-cyan-lo",value:"--ts-pal-glass-teal-600"},{name:"--ts-locate-cyan-rim",value:"--ts-pal-glass-teal-250"},{name:"--ts-locate-disc",value:"--ts-pal-glass-grey-50"},
      {name:"--ts-locate-disc-edge",value:"--ts-pal-glass-grey-100"},{name:"--ts-locate-shadow",value:"#000000@0.5"},{name:"--ts-locate-halo",value:"#000000@0.8"},
      {name:"--ts-locate-chip",value:"#FFFFFF@0.96"},{name:"--ts-locate-chip-ink",value:"--ts-pal-glass-teal-850"},{name:"--ts-locate-glass",value:"#FFFFFF@0.78"},
      {name:"--ts-locate-glass-line",value:"#FFFFFF@0.95"},{name:"--ts-section-neutral",value:"#CFC8BC"},{name:"--ts-glass-edge",value:"#FFFFFF@0.14"},{name:"--ts-glass-hi",value:"#FFFFFF@0.18"},
      {name:"--ts-glass-shadow",value:"#000000@0.35"},{name:"--ts-correct",value:"#8FD19E"},{name:"--ts-wrong",value:"#F2A38F"},
      {name:"--ts-result-fill",value:"#F2B544@0.1"},{name:"--ts-video-letterbox",value:"#000000"},{name:"--ts-clear",value:"#000000@0"},
      {name:"--ts-family-about-light",value:"#E28C32@0.419607848"},{name:"--ts-family-about-light-2",value:"#F0C86E@0.298039228"},
      {name:"--ts-family-about-sweep",value:"#F0C86E@0.4509804"},{name:"--ts-family-stories-light",value:"#AA5ABE@0.419607848"},
      {name:"--ts-family-stories-light-2",value:"#EB8CAA@0.298039228"},{name:"--ts-family-stories-sweep",value:"#EB8CAA@0.4509804"},
      {name:"--ts-family-media-light",value:"#467DDC@0.419607848"},{name:"--ts-family-media-light-2",value:"#6EC8E6@0.298039228"},
      {name:"--ts-family-media-sweep",value:"#6EC8E6@0.4509804"},{name:"--ts-family-guides-light",value:"#46A564@0.419607848"},
      {name:"--ts-family-guides-light-2",value:"#BED26E@0.298039228"},{name:"--ts-family-guides-sweep",value:"#BED26E@0.4509804"},
      {name:"--ts-family-play-light",value:"#DE5F46@0.419607848"},{name:"--ts-family-play-light-2",value:"#F0AA5A@0.298039228"},
      {name:"--ts-family-play-sweep",value:"#F0AA5A@0.4509804"},{name:"--ts-family-visit-light",value:"#7D69D2@0.419607848"},
      {name:"--ts-family-visit-light-2",value:"#B496EB@0.298039228"},{name:"--ts-family-visit-sweep",value:"#B496EB@0.4509804"},
      {name:"--ts-family-community-light",value:"#D7A03C@0.419607848"},{name:"--ts-family-community-light-2",value:"#F0CD78@0.298039228"},
      {name:"--ts-family-community-sweep",value:"#F0CD78@0.4509804"},{name:"--ts-family-ar-light",value:"#32AAA0@0.419607848"},
      {name:"--ts-family-ar-light-2",value:"#78D7C8@0.298039228"},{name:"--ts-family-ar-sweep",value:"#78D7C8@0.4509804"},
      {name:"--ts-family-meta-light",value:"#A09178@0.419607848"},{name:"--ts-family-meta-light-2",value:"#CDC3AA@0.298039228"},
      {name:"--ts-family-meta-sweep",value:"#CDC3AA@0.4509804"},{name:"--ts-family-navigation-light",value:"#96AF3C@0.419607848"},
      {name:"--ts-family-navigation-light-2",value:"#C8D778@0.298039228"},{name:"--ts-family-navigation-sweep",value:"#C8D778@0.4509804"},
      {name:"--ts-app-glass",value:"#1A1B1E@0.92",proposed:true,note:"W had 0.80: over a white pixel of the camera it composes, in linear light, to 3.6:1 under the ink; 0.92 keeps ink-2 at 4.9:1"},{name:"--ts-app-glass-edge",value:"#FFFFFF@0.14",proposed:true},
      {name:"--ts-dot-ok",value:"#1E8E3E",proposed:true,awaiting:true,note:"round V1c: the AR button's status dot, 3:1 on its solid ring (--ts-dot-ring) over any picture; both modes (the light glass): found (4.0:1)"},{name:"--ts-dot-look",value:"#D86A00",proposed:true,awaiting:true,note:"looking or limited, orange (3.4:1)"},{name:"--ts-dot-lost",value:"#D93025",proposed:true,awaiting:true,note:"lost, red (4.6:1)"},{name:"--ts-dot-error",value:"#7A1C1C",proposed:true,awaiting:true,note:"the camera refused or an error, dark red (10:1)"},{name:"--ts-dot-off",value:"#757575",proposed:true,awaiting:true,note:"off, grey (4.4:1)"},{name:"--ts-dot-ring",value:"#FBFAF7",proposed:true,awaiting:true,note:"the dot's solid ring (the glass's colour, opaque)"},{name:"--ts-glass-over",value:"#1A1B1E@0.646",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"the dark glass over pictures and the camera in dark mode (30 §3.5, B): Unity (linear) #1A1B1E@0.86, light ink 4.97:1 on every picture, shaded or sunlit"},{name:"--ts-glass-over-ink",value:"--ts-pal-glass-stone-50-b",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"its words and icons (one light ink)"},{name:"--ts-glass-over-edge",value:"#FFFFFF@0.16",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"its thin light rim"},{name:"--ts-glass-read",value:"#1A1B1E@0.79",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"the dark glass under words to read over the wall (the card on the wall); Unity (linear) 0.94"},{name:"--ts-glass-over-shadow",value:"#000000@0.45",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"its soft shadow"},{name:"--ts-glass-over-on",value:"--ts-pal-glass-stone-950",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"round V1d: the words on a piece filled with --ts-glass-over-ink (the chosen Screen ‖ Wall, the main button over a picture)"},
      {name:"--ts-panel",value:"--ts-pal-glass-grey-900",proposed:true},{name:"--ts-tonal",value:"#3A3631",proposed:"developer 2026-11-17, call 15",note:"call 15 B16: one step over the grouped box (#302D28), so a tonal button in one keeps its edge"},{name:"--ts-notify",value:"#F2B8B5",proposed:true},
      {name:"--ts-on-notify",value:"#3A0A08",proposed:true},{name:"--ts-action-button",value:"#1C1A17@0.94",proposed:true},
      {name:"--ts-tag",value:"#1C1A17@0.96",proposed:true},{name:"--ts-wall-label",value:"#0A0806@0.92",proposed:true},
      {name:"--ts-wall-label-ink",value:"--ts-pal-glass-grey-50",proposed:true},{name:"--ts-elevation-3",value:"#000000@0",proposed:true},
      {name:"--ts-outline",value:"--ts-pal-glass-stone-50-b",proposed:true},{name:"--ts-shadow-hard",value:"#000000@0",proposed:true},
      {name:"--ts-highlight",value:"#F2B544@0.1",proposed:"developer 2026-11-17, call 15",note:"call 15 B26: 10 %, so the words read on it keep 7:1 on the sheet, a card and Playful's navy cards"},
      {name:"--ts-aurora-light",value:"#8B5CF6@0.2",proposed:"developer 2026-11-17, call 15",note:"call 15 B27: capped at 20 % (the secondary words 7:1 where it peaks)"},
      {name:"--ts-aurora-light-2",value:"#38BDF8@0.09",proposed:"developer 2026-11-17, call 15",note:"call 15 B28: capped at 9 %"},
      {name:"--ts-picture-dim",value:"#000000@0.08",proposed:true,note:"call 17 F27"},
      {name:"--ts-wall-mark",value:"--ts-pal-glass-orange-400",proposed:true},
      {name:"--ts-wall-string",value:"--ts-on-scrim",proposed:"V7d3"},{name:"--ts-wall-route",value:"--ts-wall-mark",proposed:"V7d3"},{name:"--ts-wall-route-ink",value:"--ts-ink",proposed:"V7d3"},
      {name:"--ts-correct-fill",value:"#8FD19E@0.1",proposed:true,note:"dark at 10 %: at 14 % the ink over a card fell to 6.6:1 (Premium) and 6.3:1 (Playful)"},{name:"--ts-wrong-fill",value:"#F2A38F@0.12",proposed:true},
      {name:"--ts-on-media-fill",value:"--ts-pal-glass-grey-50",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §2.3: the one filled pill on a picture is white",unity:"ThemeAsset colour role"},
      {name:"--ts-on-media-fill-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ThemeAsset colour role"},
      {name:"--ts-outline-on-media",value:"#FFFFFF@0.7",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a ghost outline on a picture",unity:"ThemeAsset colour role"},
      {name:"--ts-rim-on-media",value:"#FFFFFF@0.24",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the 1 px light rim of a bleed card",unity:"ThemeAsset colour role"},
      {name:"--ts-scrim-tint",value:"#0A0806",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the scrim's colour when the picture's record names none (a record's scrimTint wins)",unity:"TsMaskedImage _ScrimTint; MediaRecord.scrimTint"},
      {name:"--ts-label-shadow",value:"#14110D@0.28",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the soft contact shadow of a world label or panel on the wall",unity:"ContactShadow sprite tint"},
      {name:"--ts-role-story",value:"#1C1A17@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the story action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-story-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-story-ink",value:"--ts-pal-glass-stone-50-b",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-guide",value:"#1C1A17@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the guide action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-guide-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-guide-ink",value:"--ts-pal-glass-stone-50-b",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-save",value:"#1C1A17@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the save action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-save-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-save-ink",value:"--ts-pal-glass-stone-50-b",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-media",value:"#1C1A17@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the media action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-media-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-media-ink",value:"--ts-pal-glass-stone-50-b",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-role-play",value:"#1C1A17@0.94",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the play action's face (Button colours: Accent = the action button's ground)",unity:"ThemeAsset colour role; ButtonView role class"},
      {name:"--ts-role-play-lip",value:"#000000@0",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView lip tint"},
      {name:"--ts-role-play-ink",value:"--ts-pal-glass-stone-50-b",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",unity:"ButtonView glyph tint"},
      {name:"--ts-system-bg",value:"--ts-pal-glass-stone-50-b",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"an app-state notice's solid ground (offline, back online, the flat wall, the wall out of view, the pack offer)",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-ink",value:"--ts-pal-glass-stone-950",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"its words",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-ink-2",value:"--ts-pal-glass-stone-800",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"its second line",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-info",value:"--ts-pal-glass-blue-650",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the tone of a notice that informs (the flat wall, the wall out of view, the pack offer): its edge and icon, 3:1 on its ground",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-warn",value:"--ts-pal-glass-orange-700",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the tone of a notice that warns (offline, slow network)",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-system-ok",value:"--ts-pal-glass-green-650",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the tone of a notice that confirms (back online)",unity:"ThemeAsset colour role; SystemNoticeView (PROPOSED)"},
      {name:"--ts-positive",value:"#7FCB93",proposed:"round L3g (the consent's Yes: the developer 2026-12-03, green and on the right)",note:"a yes that agrees (the consent's Yes): its fill; never the view's one accent action, and never bigger than its No",unity:"ThemeAsset colour role; ButtonView ts-btn--positive"},
      {name:"--ts-on-positive",value:"#0E1A12",proposed:"round L3g (the consent's Yes: the developer 2026-12-03, green and on the right)",note:"its words, 4.5:1 on --ts-positive",unity:"ButtonView ts-btn--positive label"},{name:"--ts-warning",value:"#F5B451",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Warning kind's fill (a button, a chip, a dialog's main button): a step that needs care; its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--warning"},{name:"--ts-on-warning",value:"#2A1800",proposed:"round V7b (the kinds Warning and Destructive)"},{name:"--ts-danger",value:"#F2867E",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Destructive kind's fill (delete, stop for good) and the error tone (a field's error, an error notice): its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--destructive, FieldView ts-field--error"},{name:"--ts-on-danger",value:"#2B0A07",proposed:"round V7b (the kinds Warning and Destructive)"},{name:"--ts-press-shade",value:"#000000@0.22",proposed:"round V7b (the pressed state, seen in a still print)",note:"the shade a pressed control takes over its ground, with its sink: never colour alone",unity:"a tint child over the control's ground on :active (Native)"},
      {name:"--ts-ontap-face",value:"#15130F",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-ontap-ink",value:"--ts-pal-glass-grey-50",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-ontap-ink-2",value:"#DDD5C7",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-ontap-eye",value:"#E2C27A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-brass-gold",value:"#E2C27A@0.45",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-ontap-line",value:"--ts-pal-glass-grey-50",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-ontap-halo",value:"#14110D@0.8",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-balloon",value:"#2E2A24",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-balloon-2",value:"#15130F",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-balloon-lip",value:"--ts-wall-mark",proposed:"L-DC4 (Unity U-OT8: OT-108, OT-110)"},
      {name:"--ts-mat-wood",value:"#6A3F1F",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-wood-2",value:"#53301A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-wood-edge",value:"#2A170A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-wood-ink",value:"#FFF0D6",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-wood-ink-2",value:"#F1DFC3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-wood-eye",value:"#F6C552",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-paper",value:"#26332D",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-paper-ink",value:"#F6F2E6",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-paper-ink-2",value:"#E3E0D3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-paper-eye",value:"#F6C552",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-paper-frame",value:"#6B4A2A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-paper-tape",value:"#F6DC8C@0.7",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-brass",value:"#E7CF8A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-mat-brass-2",value:"#A07A2C",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
      {name:"--ts-ontap-disc-rim",value:"#FFFFFF@0.3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"}],
    lengths:[
      {name:"--ts-rim-band",value:"1px"}],
    numbers:[
      {name:"--ts-rim-sweep-arc",value:40},{name:"--ts-app-glass-blur",value:24,proposed:true}]}}],
 styles:[
  /* a style's own option of each knob (own): what an empty cell of a Theme using the style shows, never over a cell (call 37 b) */
  {key:"glass",name:"Glass",
   /* its reference palette (V7a): the named colours its roles point to (D.theme.modes for Glass, the base); a role with an alpha or a
      one-off colour keeps its value. Unity: ThemeAsset palette tokens, the roles through ThemeToken.role */
   palette:[
    {name:"--ts-pal-glass-blue-650",value:"#1E3A8A"},
    {name:"--ts-pal-glass-stone-50",value:"#FFFBF0"},
    {name:"--ts-pal-glass-green-300",value:"#7FE3C4"},
    {name:"--ts-pal-glass-green-600",value:"#3F9E2C"},
    {name:"--ts-pal-glass-green-650",value:"#2E7D32"},
    {name:"--ts-pal-glass-grey-100",value:"#E7ECE9"},
    {name:"--ts-pal-glass-grey-50",value:"#FFFFFF"},
    {name:"--ts-pal-glass-grey-950",value:"#05070B"},
    {name:"--ts-pal-glass-olive-300",value:"#B8EF7A"},
    {name:"--ts-pal-glass-stone-100",value:"#F1E9DA"},
    {name:"--ts-pal-glass-orange-400",value:"#F2B544"},
    {name:"--ts-pal-glass-orange-350",value:"#FFB547"},
    {name:"--ts-pal-glass-orange-700",value:"#A35400"},
    {name:"--ts-pal-glass-stone-800",value:"#3D362D"},
    {name:"--ts-pal-glass-stone-50-b",value:"#F6F1E8"},{name:"--ts-pal-glass-stone-25",value:"#FCFAF5"},
    {name:"--ts-pal-glass-stone-50-c",value:"#F4F0E8"},
    {name:"--ts-pal-glass-stone-300",value:"#BDB6AA"},
    {name:"--ts-pal-glass-grey-50-b",value:"#F8F6F2"},
    {name:"--ts-pal-glass-stone-950",value:"#14110D"},
    {name:"--ts-pal-glass-grey-900",value:"#1C1A17"},
    {name:"--ts-pal-glass-teal-250",value:"#8BE4FF"},
    {name:"--ts-pal-glass-teal-200",value:"#9BEBFF"},
    {name:"--ts-pal-glass-teal-600",value:"#0A84B8"},
    {name:"--ts-pal-glass-teal-650",value:"#0E9A7C"},
    {name:"--ts-pal-glass-teal-850",value:"#123B32"}],proposed:true,note:"the Premium default: the base, the theme as Unity has it (Unity today: the style knob's premium option)",
   own:{accent:"heritage",roundness:"soft",density:"comfortable",motion:"follow",edges:"clear",shadows:"standard",focus:"accent",depth:"layered",voice:"editorial",motif:"arch",buttons:"accent",wobble:"neat"},
   /* round L1b (R1 §4): Premium never overshoots: its emphasis, wobble and landing curves are the emphasized decelerate */
   shared:{
     easings:[
       {name:"--ts-ease-emphasis",value:"ease-out-circ"},{name:"--ts-ease-wobble",value:"ease-out-circ"},{name:"--ts-ease-land",value:"ease-out-circ"}],
     /* round V7c: the cloud's tile and its drift (one tile in 26 s: about 10 px a second) */
     lengths:[{name:"--ts-glass-cloud-size",value:"256px",proposed:"V7c",note:"the cloud's noise tile on the screen",unity:"the cloud material's _NoiseScale"}],
     numbers:[{name:"--ts-app-glass-blur",value:0,proposed:"V7d2 (V6 §1 A, V8 #9: no blur behind the glass; Unity draws none)",note:"px; 0: nothing blurs behind a glass piece"},{name:"--ts-glass-drift-k",value:72,proposed:"V7c",note:"the drift's period in slow durations: one tile in about 26 s (72 x --ts-duration-slow 0.36 s; about 10 px a second, V6 c); still under Reduce Motion (no animation)",unity:"the cloud material's _Drift speed"}]},
   /* round V7c (the developer): the glass over the camera, one density per mode. Its tint and its opacity in linear light (Unity's alpha
      as is; the Lab's --ts-glass-over is derived from them, themeGlassAt); the opacity a design cell (D.app.theme.glassOpacity, 1.2.1 Tokens ›
      Glass), this its own value; its volume: a line with shine on top, a shade at the foot, an edge shadow (Unity: border colours and sprites, Import) */
   material:"glass",onTap:"fan",
   modes:[{key:"light",tokens:{colours:[{name:"--ts-glass-panel",value:"#FBFAF7@0.72",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"Premium panels over the camera",unity:"ThemeAsset colour role"},{name:"--ts-glass-sheet",value:"#FBFAF7@0.84",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",unity:"ThemeAsset colour role"},{name:"--ts-glass-stack",value:"#FBFAF7@0.96",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",unity:"ThemeAsset colour role"},{name:"--ts-navbar-cta-ink",value:"#B27C16",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",unity:"ThemeAsset colour role"},{name:"--ts-glass-tint",value:"#FBFAF7",proposed:"developer 2026-12-05 (V7c)",note:"the light glass's colour, opaque (its alpha: --ts-glass-opacity)",unity:"ThemeAsset colour role; the glass's background-color"},{name:"--ts-app-glass",value:"--ts-glass-over",proposed:"V7d2: one density",note:"every piece over the camera (the app glass, the chrome, the bar, the tags, the names on the wall) reads the style's one glass",unity:"ThemeAsset role -> the glass role"},{name:"--ts-chrome-glass",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-navbar-glass",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-tag",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-wall-label",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-positive",value:"#1F6038",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1) option A, recommended",note:"the Yes's fill in Premium: 7.5:1 under its white words (5.2:1 at #2F7A4B)",unity:"ThemeAsset colour role (Glass light)"}],
       lengths:[{name:"--ts-glow-ring-w",value:"2px",proposed:"AT-43 (decided OT5, developer 2026-12-07)"}],numbers:[{name:"--ts-glow-ring-a",value:1,proposed:"AT-43 (decided OT5, developer 2026-12-07)",note:"the gold ring's alpha (the small panel, a lit CTA); the colour is the wall's gold (--ts-wall-mark)",unity:"GlowRule"},{name:"--ts-glow-halo-a",value:0.42,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-blur",value:12,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-spread",value:2,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-edge-peak",value:0.72,proposed:"AT-43 (decided OT5, developer 2026-12-07)",note:"the edge glow at its point (where the line leaves the screen) and along the whole edge (mid)",unity:"GlowRule"},{name:"--ts-glow-edge-mid",value:0.24,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-burst",value:1,proposed:"AT-43 (decided OT5, developer 2026-12-07)",note:"the burst's light (the small panel arriving)",unity:"GlowRule"},{name:"--ts-glass-opacity",value:0.5,proposed:"ST-85 (Unity Theme.default.asset at L-AT1: Premium light bars 50 %, U-GL3 in progress; was 82 %, the measured per-letter floor 21 % on the shaded wall)",note:"linear light, Unity's alpha as is; the Lab's CSS alpha is derived (themeGlassCss)",unity:"ThemeAsset number; the glass's background alpha"}],
       shadows:[{name:"--ts-glass-volume",value:"inset 0 1px 0 rgba(255,255,255,.9), inset 0 0 0 1px rgba(255,255,255,.45), inset 0 18px 20px -14px rgba(255,255,255,.26), inset 0 -16px 20px -10px rgba(20,17,13,.2)",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",lab:true,note:"the light volume: the bright line on top and a white rim inside the dark hairline (the line with shine), a gloss under the top, the body shading to the foot",unity:"top line = border-top colour (1 px); glow + foot shade = one gradient layer (a 9-slice sprite)"},
         {name:"--ts-glass-drop",value:"0 0 0 1px rgba(20,17,13,.36), 0 3px 6px rgba(20,17,13,.22), 0 22px 40px -12px rgba(20,17,13,.52)",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)",lab:true,note:"the edge shadow: a faint dark hairline round the piece (the edge reads on pale tiles), the contact shadow and the soft ambient one",unity:"hairline = border-left/right/bottom colour (1 px); contact + ambient = one blurred 9-slice sprite behind (glass_drop_light)"},{name:"--ts-solid-volume",value:"inset 0 2px 0 #FFFFFF, inset 0 0 0 1.5px #FFFFFF, inset 0 -26px 28px -16px rgba(20,17,13,.14), inset 0 -1px 0 rgba(20,17,13,.14)",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",lab:true,note:"a solid piece over the picture (panel, sheet, dialog, camera panel): the bright line and rim, the body shading to the foot",unity:"border-top + inner rim = a child element's border colours; the foot shade = one gradient sprite"},{name:"--ts-solid-drop",value:"0 0 0 1px rgba(20,17,13,.26), 0 3px 6px rgba(20,17,13,.18), 0 22px 40px -12px rgba(20,17,13,.40)",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)",lab:true,note:"its edge shadow: the hairline, the contact and the ambient shadow fitted to the piece",unity:"hairline = border colour; contact + ambient = one blurred 9-slice sprite (solid_drop_light)"}]}},
     {key:"dark",tokens:{colours:[{name:"--ts-glass-panel",value:"#1A1B1E@0.78",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",note:"Premium panels over the camera",unity:"ThemeAsset colour role"},{name:"--ts-glass-sheet",value:"#1A1B1E@0.9",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",unity:"ThemeAsset colour role"},{name:"--ts-glass-stack",value:"#1A1B1E@0.96",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",unity:"ThemeAsset colour role"},{name:"--ts-navbar-cta-ink",value:"--ts-wall-mark",proposed:"L-AT1 (Unity U-AT1: ST-84/ST-88, NB-58, OT-110)",unity:"ThemeAsset colour role"},{name:"--ts-glass-tint",value:"#1A1B1E",proposed:"developer 2026-12-05 (V7c: d2)",note:"the dark glass's colour, opaque",unity:"ThemeAsset colour role"},{name:"--ts-chosen-face",value:"#48484E",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",note:"the chosen segment's face in dark: a lit grey (its words 8.7:1)",unity:"ThemeAsset colour role"},{name:"--ts-app-glass",value:"--ts-glass-over",proposed:"V7d2: one density",note:"every piece over the camera (the app glass, the chrome, the bar, the tags, the names on the wall) reads the style's one glass",unity:"ThemeAsset role -> the glass role"},{name:"--ts-chrome-glass",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-navbar-glass",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-tag",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-wall-label",value:"--ts-glass-over",proposed:"V7d2: one density"},{name:"--ts-glass-over-ink",value:"--ts-pal-glass-stone-25",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)",note:"the dark glass's words and icons: 7:1 on its worst pixel",unity:"ThemeAsset colour role (Glass dark)"},{name:"--ts-elevation-1",value:"#000000@0.45",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)",note:"Premium dark keeps its depth (the base's dark elevation is clear: call 24 G6)"},{name:"--ts-elevation-2",value:"#000000@0.55",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)"},{name:"--ts-elevation-3",value:"#000000@0.6",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)"}],
       lengths:[{name:"--ts-glow-ring-w",value:"1.5px",proposed:"AT-43 (decided OT5, developer 2026-12-07)"}],numbers:[{name:"--ts-glow-ring-a",value:0.78,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-a",value:0.22,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-blur",value:10,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-spread",value:0,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-edge-peak",value:0.4,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-edge-mid",value:0.12,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-burst",value:0.55,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glass-opacity",value:0.92,proposed:"developer 2026-12-05 (V7c: d2, dense uniform dark glass)",note:"linear light, Unity's alpha as is",unity:"ThemeAsset number"}],
       shadows:[{name:"--ts-glass-volume",value:"inset 0 1px 0 rgba(255,255,255,1), inset 0 0 0 1px rgba(255,255,255,.34), inset 0 18px 20px -14px rgba(255,255,255,.26), inset 0 -16px 20px -10px rgba(0,0,0,.62)",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",lab:true,note:"the dark volume: the line with shine on top, a faint light ring, the soft glow under it, the inner shadow at the foot",unity:"top line = border-top colour; ring = border-left/right/bottom colour; glow + foot = one gradient layer (a 9-slice sprite)"},
         {name:"--ts-glass-drop",value:"0 0 0 1px rgba(0,0,0,.5), 0 2px 4px rgba(0,0,0,.4), 0 14px 30px -8px rgba(0,0,0,.6)",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)",lab:true,note:"the dark edge shadow: a dark hairline round the piece, the contact and the ambient shadow",unity:"hairline = border colour; contact + ambient = one blurred 9-slice sprite behind (glass_drop_dark)"},{name:"--ts-solid-volume",value:"inset 0 1px 0 rgba(255,255,255,.5), inset 0 0 0 1px rgba(255,255,255,.13), inset 0 18px 20px -14px rgba(255,255,255,.08)",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",lab:true,note:"a solid piece in dark: the line with shine on top, a light rim all round (it parts from a dark ground), a faint glow under the top",unity:"border colours (top line, rim) + one gradient sprite (glow)"},{name:"--ts-chosen-volume",value:"inset 0 1px 0 rgba(255,255,255,.5), inset 0 0 0 1px rgba(255,255,255,.2), 0 2px 6px rgba(0,0,0,.5)",proposed:"V7l (developer 2026-12-07: Premium light too flat, a line with shine; dark selected and panels must show)",lab:true,note:"the chosen segment in dark: its line with shine, a light rim, a lift",unity:"border colours + the floating shadow sprite"},{name:"--ts-solid-drop",value:"0 0 0 1px rgba(0,0,0,.45), 0 2px 4px rgba(0,0,0,.40), 0 14px 30px -10px rgba(0,0,0,.60)",proposed:"V7j (developer 2026-12-07: volume with an edge shadow and a line with shine, contrast 5-7:1)",lab:true,note:"its edge shadow in dark: the dark hairline, the contact and the ambient shadow",unity:"hairline = border colour; contact + ambient = one blurred 9-slice sprite (solid_drop_dark)"}]}}]},
  {key:"balloons",name:"Balloons",
   /* round V7d: it wears the Balloon material (components/surfaces.js MATERIALS: its frames and its fun touches) */
   material:"balloon",onTap:"balloon",
   palette:[
    {name:"--ts-pal-balloons-blue-700",value:"#263070"},
    {name:"--ts-pal-balloons-blue-750",value:"#1B2A6B"},
    {name:"--ts-pal-balloons-blue-700-b",value:"#3B3272"},
    {name:"--ts-pal-balloons-blue-650",value:"#2E3B78"},
    {name:"--ts-pal-balloons-blue-750-b",value:"#1D2766"},
    {name:"--ts-pal-balloons-blue-800",value:"#1B1446"},
    {name:"--ts-pal-balloons-blue-800-b",value:"#182050"},
    {name:"--ts-pal-balloons-blue-750-c",value:"#0E2466"},
    {name:"--ts-pal-balloons-slate-900",value:"#060A22"},
    {name:"--ts-pal-balloons-stone-50",value:"#F7F2E7"},
    {name:"--ts-pal-balloons-stone-50-b",value:"#FFF8E1"},
    {name:"--ts-pal-balloons-gold-200",value:"#FBE1A0"},
    {name:"--ts-pal-balloons-gold-350",value:"#F6C552"},
    {name:"--ts-pal-balloons-stone-50-c",value:"#FFFDF3"},
    {name:"--ts-pal-balloons-stone-50-d",value:"#FFFDF8"},
    {name:"--ts-pal-balloons-grey-50",value:"#FFFFFF"},
    {name:"--ts-pal-balloons-slate-100",value:"#DCD6F5"},
    {name:"--ts-pal-balloons-orange-200",value:"#EED3A6"},
    {name:"--ts-pal-balloons-orange-300",value:"#DDB680"},
    {name:"--ts-pal-balloons-stone-50-e",value:"#FFF8EC"},
    {name:"--ts-pal-balloons-stone-50-f",value:"#FFF9EE"},
    {name:"--ts-pal-balloons-orange-600",value:"#A8431A"},
    {name:"--ts-pal-balloons-orange-750",value:"#5A3519"},
    {name:"--ts-pal-balloons-orange-800",value:"#4E3118"},
    {name:"--ts-pal-balloons-orange-850",value:"#3B230F"},
    {name:"--ts-pal-balloons-orange-400",value:"#FFB14A",proposed:"V7d (V8: the Balloons main)"},
    {name:"--ts-pal-balloons-orange-700",value:"#C25E00",proposed:"V7d: the main's ring, 3:1 on the cream grounds"},
    {name:"--ts-pal-balloons-orange-750-b",value:"#9C4A00",proposed:"V7d: the main as text, 4.5:1 on the cream grounds"},
    {name:"--ts-pal-balloons-blue-700-c",value:"#262E6B",proposed:"V7d2: Balloons dark's opaque face over the camera (cream ink 11.8:1)"}],proposed:true,note:"the Playful default (Unity today: the style knob's playful option); V7d restyles it. W's Playful: text x1.0625 (precomputed), a 2 pt outline, hard shadows, rounded titles",
   shared:{
     numbers:[{name:"--ts-app-glass-blur",value:0,note:"V7a: the Glass knob's Solid, this style's own pick, folded in"},{name:"--ts-hills",value:1,proposed:"V7d3"}],
     lengths:[
       {name:"--ts-size-body",value:"17px"},{name:"--ts-size-body-open",value:"18px"},{name:"--ts-size-title",value:"25.5px"},
       {name:"--ts-size-caption",value:"15px"},{name:"--ts-size-lede",value:"20px"},{name:"--ts-size-heading",value:"21px"},
       {name:"--ts-size-hero",value:"42.5px"},{name:"--ts-size-hero-narrow",value:"36px"},{name:"--ts-size-dropcap",value:"51px"},
       {name:"--ts-size-quote",value:"23.5px"},{name:"--ts-size-display",value:"30px"},{name:"--ts-size-chip",value:"16px"},
       {name:"--ts-size-eyebrow",value:"14px"},{name:"--ts-size-title-large",value:"34px"},{name:"--ts-size-stat",value:"36px"},{name:"--ts-size-ornament",value:"68px"},{name:"--ts-outline-width",value:"2.8px",proposed:"V7d (V8: the drawn line 2.8 px)"},
       {name:"--ts-icon-stroke",value:"3px",proposed:"developer 2026-11-17, call 15",note:"call 15 B8: Playful's heavier line over Unity's 2px"},
       {name:"--ts-size-display-xl",value:"56px"},{name:"--ts-size-panel-title",value:"27.5px"},{name:"--ts-icon-button-main",value:"56px"},{name:"--ts-lip-s",value:"3px"},{name:"--ts-lip-m",value:"4px"},{name:"--ts-lip-l",value:"6px"}]},
   modes:[{key:"light",tokens:{lengths:[{name:"--ts-glow-ring-w",value:"2px",proposed:"AT-43 (decided OT5, developer 2026-12-07)"}],numbers:[{name:"--ts-glow-ring-a",value:1,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-a",value:0.4,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-blur",value:11,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-spread",value:1,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-edge-peak",value:0.66,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-edge-mid",value:0.22,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-burst",value:1,proposed:"AT-43 (decided OT5, developer 2026-12-07)"}],
     colours:[
       {name:"--ts-shine",value:"#FFFFFF@0.95",proposed:"V7d2 (the developer: the glossy bubble that gives volume)",note:"the shine's colour: a soft oval inside a piece's top-left corner",unity:"baked in the sprite"},
       /* V7d (the developer: solid and opaque): the grounds Balloons used to take from the base's glass, opaque here */
       {name:"--ts-action-button",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: opaque"},{name:"--ts-chrome-glass",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: opaque"},{name:"--ts-chrome-band",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: opaque"},{name:"--ts-navbar-glass",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: opaque"},{name:"--ts-glass-ground",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: opaque"},{name:"--ts-tag",value:"--ts-pal-balloons-grey-50",proposed:"V7d: opaque"},{name:"--ts-locate-chip",value:"--ts-pal-balloons-grey-50",proposed:"V7d: opaque"},{name:"--ts-locate-glass",value:"--ts-pal-balloons-grey-50",proposed:"V7d: opaque"},{name:"--ts-chrome-glass-hero",value:"--ts-pal-balloons-blue-800",proposed:"V7d: opaque (the Ink panel and the hero's chrome: navy, solid)"},
       {name:"--ts-bg",value:"--ts-pal-balloons-stone-50"},{name:"--ts-sheet-open",value:"--ts-pal-balloons-stone-50-e"},{name:"--ts-panel",value:"--ts-pal-balloons-stone-50-e"},{name:"--ts-ink",value:"--ts-pal-balloons-blue-800"},
       {name:"--ts-ink-2",value:"--ts-pal-balloons-blue-700-b"},{name:"--ts-app-glass",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: Balloons is solid and opaque"},{name:"--ts-app-glass-edge",value:"--ts-pal-balloons-blue-800"},
       {name:"--ts-dot-ring",value:"--ts-pal-balloons-stone-50-e",proposed:true,awaiting:true,note:"round V1c: Playful's dot ring (its sticker's cream)"},{name:"--ts-glass-over",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: opaque (Balloons is solid); round V1b: Playful's sticker over pictures (cream, its outline)"},{name:"--ts-glass-over-ink",value:"--ts-pal-balloons-blue-800",proposed:true,awaiting:true},{name:"--ts-glass-read",value:"--ts-pal-balloons-stone-50-e",proposed:"V7d: opaque"},{name:"--ts-glass-over-edge",value:"--ts-pal-balloons-blue-800",proposed:true,awaiting:true},{name:"--ts-glass-over-shadow",value:"--ts-pal-balloons-blue-800",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"the hard shadow"},{name:"--ts-glass-over-on",value:"--ts-pal-balloons-grey-50",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"round V1d: the words on a piece filled with --ts-glass-over-ink (the chosen Screen ‖ Wall, the main button over a picture)"},
       {name:"--ts-tonal",value:"--ts-pal-balloons-stone-50-d"},{name:"--ts-outline",value:"--ts-pal-balloons-blue-800"},{name:"--ts-shadow-hard",value:"--ts-pal-balloons-blue-750-c"},
       {name:"--ts-wall-label",value:"--ts-pal-balloons-grey-50",proposed:"V7d: opaque"},{name:"--ts-wall-string",value:"--ts-accent",proposed:"V7d3"},{name:"--ts-wall-route",value:"--ts-accent",proposed:"V7d3"},{name:"--ts-wall-route-ink",value:"--ts-on-accent",proposed:"V7d3"},{name:"--ts-wall-label-ink",value:"--ts-pal-balloons-blue-800"},
       {name:"--ts-ontap-face",value:"--ts-pal-balloons-stone-50-f",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-ink",value:"--ts-pal-balloons-blue-750",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-ink-2",value:"--ts-pal-balloons-blue-650",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-eye",value:"--ts-pal-balloons-orange-600",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-brass-gold",value:"#1B2A6B@0.35",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-line",value:"--ts-pal-balloons-blue-750",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-halo",value:"--ts-pal-balloons-stone-50-f",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-balloon",value:"--ts-pal-balloons-stone-50-b",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-balloon-2",value:"--ts-pal-balloons-gold-200",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood",value:"--ts-pal-balloons-orange-200",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-2",value:"--ts-pal-balloons-orange-300",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-edge",value:"--ts-pal-balloons-orange-750",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-ink",value:"--ts-pal-balloons-orange-850",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-ink-2",value:"--ts-pal-balloons-orange-800",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-eye",value:"#6E330D",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper",value:"--ts-pal-balloons-stone-50-c",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-ink",value:"--ts-pal-balloons-blue-750",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-ink-2",value:"--ts-pal-balloons-blue-650",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-eye",value:"--ts-pal-balloons-orange-600",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-frame",value:"--ts-pal-balloons-stone-50-c",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-tape",value:"#F6DC8C@0.78",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-brass",value:"#F1DC9C",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-brass-2",value:"#8A6420",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-disc-rim",value:"#000000@0",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-system-bg",value:"--ts-pal-balloons-blue-800"},{name:"--ts-system-ink",value:"--ts-pal-balloons-stone-50-e"},{name:"--ts-system-ink-2",value:"--ts-pal-balloons-slate-100"},{name:"--ts-system-info",value:"#AFC0FF"},{name:"--ts-system-warn",value:"#FFB45C"},{name:"--ts-system-ok",value:"#8FD99A"},{name:"--ts-positive",value:"#1E7D45"},{name:"--ts-on-positive",value:"--ts-pal-balloons-grey-50"},{name:"--ts-warning",value:"#A84F00",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Warning kind's fill (a button, a chip, a dialog's main button): a step that needs care; its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--warning"},{name:"--ts-on-warning",value:"#FFFFFF",proposed:"round V7b (the kinds Warning and Destructive)"},{name:"--ts-danger",value:"#B3261E",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Destructive kind's fill (delete, stop for good) and the error tone (a field's error, an error notice): its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--destructive, FieldView ts-field--error"},{name:"--ts-on-danger",value:"#FFFFFF",proposed:"round V7b (the kinds Warning and Destructive)"}]}},{key:"dark",tokens:{lengths:[{name:"--ts-glow-ring-w",value:"1.5px",proposed:"AT-43 (decided OT5, developer 2026-12-07)"}],numbers:[{name:"--ts-glow-ring-a",value:0.75,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-a",value:0.2,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-blur",value:9,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-halo-spread",value:0,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-edge-peak",value:0.38,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-edge-mid",value:0.1,proposed:"AT-43 (decided OT5, developer 2026-12-07)"},{name:"--ts-glow-burst",value:0.65,proposed:"AT-43 (decided OT5, developer 2026-12-07)"}],
     colours:[
       {name:"--ts-bg",value:"#10173A"},{name:"--ts-surface",value:"--ts-pal-balloons-blue-700",proposed:"developer 2026-11-17, call 10"},{name:"--ts-surface-2",value:"--ts-pal-balloons-blue-700",proposed:"developer 2026-11-17, call 10"},{name:"--ts-bar",value:"--ts-pal-balloons-blue-700",proposed:"developer 2026-11-17, call 10"},
       {name:"--ts-sheet-open",value:"--ts-pal-balloons-blue-800-b",proposed:"developer 2026-11-17, call 10"},{name:"--ts-panel",value:"--ts-pal-balloons-blue-800-b",proposed:"developer 2026-11-17, call 10"},{name:"--ts-ink",value:"--ts-pal-balloons-stone-50-e"},{name:"--ts-ink-2",value:"--ts-pal-balloons-slate-100"},
       {name:"--ts-app-glass",value:"--ts-pal-balloons-blue-700-c",proposed:"V7d2: Balloons dark is opaque (deep balloons on navy, cream ink)"},{name:"--ts-chrome-glass",value:"--ts-pal-balloons-blue-700-c",proposed:"V7d2: opaque"},{name:"--ts-chrome-band",value:"--ts-pal-balloons-blue-700-c",proposed:"V7d2: opaque"},{name:"--ts-navbar-glass",value:"--ts-pal-balloons-blue-700-c",proposed:"V7d2: opaque"},{name:"--ts-glass-ground",value:"--ts-pal-balloons-blue-700-c",proposed:"V7d2: opaque"},{name:"--ts-shine",value:"#FFFFFF@0.55",proposed:"V7d2: the shine in dark too",note:"the inner highlight's colour on the deep faces",unity:"baked in the sprite"},{name:"--ts-app-glass-edge",value:"--ts-pal-balloons-slate-900",proposed:"developer 2026-11-17, call 10"},
       {name:"--ts-dot-ring",value:"--ts-pal-balloons-stone-50-e",proposed:true,awaiting:true,note:"round V1c: Playful's dot ring (its sticker's cream)"},{name:"--ts-glass-over",value:"--ts-pal-balloons-blue-700-c",proposed:"V7d2: opaque (the V1 D navy glass at 66 % read as Premium's glass)",note:"Playful's pieces over pictures and the camera in dark mode: a deep opaque balloon, cream ink, the drawn line"},{name:"--ts-glass-over-ink",value:"--ts-pal-balloons-stone-50-e",proposed:"developer 2026-12-04 (V1 D = A + B)"},{name:"--ts-glass-read",value:"--ts-pal-balloons-blue-700-c",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"Unity (linear) 0.94"},{name:"--ts-glass-over-edge",value:"--ts-pal-balloons-slate-900",proposed:"developer 2026-12-04 (V1 D = A + B)"},{name:"--ts-glass-over-shadow",value:"--ts-pal-balloons-slate-900",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"the hard shadow"},{name:"--ts-glass-over-on",value:"--ts-pal-balloons-blue-800",proposed:"developer 2026-12-04 (V1 D = A + B)",note:"round V1d: the words on a piece filled with --ts-glass-over-ink (the chosen Screen ‖ Wall, the main button over a picture)"},{name:"--ts-tonal",value:"--ts-pal-balloons-blue-700"},
       {name:"--ts-outline",value:"--ts-pal-balloons-stone-50-e",proposed:"V7i: the dark line in cream (#060A22 vanished on navy)"},{name:"--ts-shadow-hard",value:"--ts-pal-balloons-slate-900"},{name:"--ts-action-button",value:"--ts-pal-balloons-blue-700",proposed:"developer 2026-11-17, call 10"},
       {name:"--ts-tag",value:"--ts-pal-balloons-blue-700",proposed:"developer 2026-11-17, call 10"},{name:"--ts-wall-label",value:"--ts-pal-balloons-blue-700-c",proposed:"V7d2: opaque"},{name:"--ts-wall-string",value:"--ts-accent",proposed:"V7d3"},{name:"--ts-wall-route",value:"--ts-accent",proposed:"V7d3"},{name:"--ts-wall-route-ink",value:"--ts-on-accent",proposed:"V7d3"},{name:"--ts-wall-label-ink",value:"--ts-pal-balloons-grey-50"},
       {name:"--ts-ontap-face",value:"--ts-pal-balloons-blue-750-b",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-ink",value:"#FFF4DC",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-ink-2",value:"#E4DEF5",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-eye",value:"--ts-pal-balloons-gold-350",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-brass-gold",value:"#F6C552@0.45",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-line",value:"#FFE3A3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-halo",value:"#070B2B",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-balloon",value:"#34449F",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-balloon-2",value:"--ts-pal-balloons-blue-750-b",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood",value:"#6A3F1F",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-2",value:"#53301A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-edge",value:"#2A170A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-ink",value:"#FFF0D6",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-ink-2",value:"#F1DFC3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-wood-eye",value:"--ts-pal-balloons-gold-350",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper",value:"#26332D",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-ink",value:"#F6F2E6",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-ink-2",value:"#E3E0D3",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-eye",value:"--ts-pal-balloons-gold-350",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-frame",value:"#6B4A2A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-paper-tape",value:"#F6DC8C@0.7",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-brass",value:"#E7CF8A",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-mat-brass-2",value:"#A07A2C",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-ontap-disc-rim",value:"#000000@0",proposed:"round L2b (R3 On tap, developer 2026-12-01: R3 defaults)"},
       {name:"--ts-system-bg",value:"--ts-pal-balloons-stone-50-e"},{name:"--ts-system-ink",value:"--ts-pal-balloons-blue-800"},{name:"--ts-system-ink-2",value:"--ts-pal-balloons-blue-700-b"},{name:"--ts-system-info",value:"#2546C8"},{name:"--ts-system-warn",value:"#A35400"},{name:"--ts-system-ok",value:"#2E7D32"},{name:"--ts-positive",value:"#6FDB98"},{name:"--ts-on-positive",value:"#0F2418"},{name:"--ts-warning",value:"#F5B451",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Warning kind's fill (a button, a chip, a dialog's main button): a step that needs care; its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--warning"},{name:"--ts-on-warning",value:"#2A1800",proposed:"round V7b (the kinds Warning and Destructive)"},{name:"--ts-danger",value:"#F2867E",proposed:"round V7b (the kinds Warning and Destructive)",note:"the Destructive kind's fill (delete, stop for good) and the error tone (a field's error, an error notice): its ink 4.5:1 on it",unity:"ThemeAsset colour role; ButtonView ts-btn--destructive, FieldView ts-field--error"},{name:"--ts-on-danger",value:"#2B0A07",proposed:"round V7b (the kinds Warning and Destructive)"}]}}],type:{"displayFont": "fredoka_semibold"},
   own:{accent:"marigold",roundness:"round",density:"comfortable",motion:"follow",edges:"clear",shadows:"standard",focus:"accent",depth:"flat",voice:"quiet",motif:"soft",buttons:"soft",wobble:"sketchy"},
   /* (the component options' Playful values are the options' own Playful cells: src/components/, an option's def by style) */
   }],
 knobs:[
  {knob:"accent",option:"heritage",
   shared:{},
   modes:[{key:"light",tokens:{
     colours:[
       {name:"--ts-accent",value:"#1E3A8A"},{name:"--ts-accent-text",value:"#1E3A8A"},{name:"--ts-on-accent",value:"#FFFFFF"}]}},{key:"dark",tokens:{
     colours:[
       {name:"--ts-accent",value:"#F2B544"},{name:"--ts-accent-text",value:"#F2B544"},{name:"--ts-on-accent",value:"#1A1206"}]}}]},
  {knob:"accent",option:"azulejo",
   shared:{},
   modes:[{key:"light",tokens:{
     colours:[
       {name:"--ts-accent",value:"#17457F"},{name:"--ts-accent-text",value:"#17457F"},{name:"--ts-on-accent",value:"#FFFFFF"}]}},{key:"dark",tokens:{
     colours:[
       {name:"--ts-accent",value:"#8DB8EA"},{name:"--ts-accent-text",value:"#8DB8EA"},{name:"--ts-on-accent",value:"#0B1626"}]}}]},
  {knob:"accent",option:"terracotta",
   shared:{},
   modes:[{key:"light",tokens:{
     colours:[
       {name:"--ts-accent",value:"#8E2F14"},{name:"--ts-accent-text",value:"#8E2F14"},{name:"--ts-on-accent",value:"#FFFFFF"}]}},{key:"dark",tokens:{
     colours:[
       {name:"--ts-accent",value:"#F0A487"},{name:"--ts-accent-text",value:"#F0A487"},{name:"--ts-on-accent",value:"#2A0E05"}]}}]},
  {knob:"accent",option:"garden",
   shared:{},
   modes:[{key:"light",tokens:{
     colours:[
       {name:"--ts-accent",value:"#174F33"},{name:"--ts-accent-text",value:"#174F33"},{name:"--ts-on-accent",value:"#FFFFFF"}]}},{key:"dark",tokens:{
     colours:[
       {name:"--ts-accent",value:"#8FD19E"},{name:"--ts-accent-text",value:"#8FD19E"},{name:"--ts-on-accent",value:"#0B2412"}]}}]},
  {knob:"accent",option:"cobalt",proposed:true,note:"Playful's accent, measured like the four",
   shared:{},
   modes:[{key:"light",tokens:{
     colours:[
       {name:"--ts-accent",value:"#2638B8"},{name:"--ts-accent-text",value:"#2638B8"},{name:"--ts-on-accent",value:"#FFFFFF"}]}},{key:"dark",tokens:{
     colours:[
       {name:"--ts-accent",value:"#FFC83D"},{name:"--ts-accent-text",value:"#FFC83D"},{name:"--ts-on-accent",value:"#1B1446"}]}}]},
  {knob:"accent",option:"marigold",proposed:"V7d (V8: the Balloons main, orange with navy ink)",note:"the main fill orange with navy words (9.4:1); as text and as a ring a deeper orange (5.9:1 and 4.1:1 on the cream grounds)",
   shared:{},
   modes:[{key:"light",tokens:{
     colours:[
       {name:"--ts-accent",value:"--ts-pal-balloons-orange-400"},{name:"--ts-accent-text",value:"--ts-pal-balloons-orange-750-b"},{name:"--ts-on-accent",value:"--ts-pal-balloons-blue-800"},{name:"--ts-accent-ring",value:"--ts-pal-balloons-orange-700"}]}},{key:"dark",tokens:{
     colours:[
       {name:"--ts-accent",value:"--ts-pal-balloons-orange-400"},{name:"--ts-accent-text",value:"#FFC46B"},{name:"--ts-on-accent",value:"--ts-pal-balloons-blue-800"}]}}]},
  {knob:"roundness",option:"sharp",proposed:true,
   shared:{
     lengths:[
       {name:"--ts-radius-s",value:"4px"},{name:"--ts-radius-m",value:"8px"},{name:"--ts-radius-l",value:"12px"},{name:"--ts-radius-xl",value:"16px"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"roundness",option:"soft",proposed:true,note:"the theme's own radii",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"roundness",option:"round",proposed:true,
   shared:{
     lengths:[
       {name:"--ts-radius-s",value:"8px"},{name:"--ts-radius-m",value:"16px"},{name:"--ts-radius-l",value:"30px",proposed:"V7d (V8: Balloons' big radii 30-34)"},{name:"--ts-radius-xl",value:"34px",proposed:"V7d"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"density",option:"comfortable",proposed:true,note:"the theme's own spaces",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"density",option:"compact",proposed:true,note:"inner paddings one step down; the touch target (--ts-touch-target) stays",
   shared:{
     lengths:[
       {name:"--ts-space-2",value:"4px",note:"call 24 G4: on the 4 pt grid (was 6)"},{name:"--ts-space-3",value:"8px"},{name:"--ts-space-4",value:"12px"},{name:"--ts-space-5",value:"16px"},
       {name:"--ts-space-6",value:"24px"},{name:"--ts-card-gutter",value:"16px",note:"call 24 G4"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  /* call 24 G2: Control edges, the role --ts-control-edge (Clear, the default: --ts-line, an edge 3:1 and more on its ground; Quiet: the hairline, the old look) */
  {knob:"edges",option:"clear",proposed:true,note:"call 24 G2: a control's only outline at 3:1 or more (--ts-line); Unity: the option's rule in Theme.default.uss",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"edges",option:"quiet",proposed:true,note:"the hairline (--ts-hair) with the tonal fill: the quieter look",
   shared:{
     colours:[
       {name:"--ts-control-edge",value:"--ts-hair"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  /* call 24 G6: Shadows picks the recipe set (_4.1.7 §3.4); the halo ring and the text halo stay in every set */
  {knob:"shadows",option:"off",proposed:true,note:"call 24 G6: no shadow of depth (a block, a pin, a popup sit flat)",
   shared:{
     shadows:[
       {name:"--ts-shadow-floating",value:"none"},{name:"--ts-shadow-raised",value:"none"},{name:"--ts-shadow-overlay",value:"none"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"shadows",option:"standard",proposed:true,note:"the three recipes (Unity: three tinted 9-slice sprites)",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"shadows",option:"strong",proposed:true,note:"the same recipes, deeper (Unity: the strong sprite set)",
   shared:{
     shadows:[
       {name:"--ts-shadow-floating",value:"0 3px 12px var(--ts-elevation-1)"},{name:"--ts-shadow-raised",value:"0 6px 24px var(--ts-elevation-2)"},
       {name:"--ts-shadow-overlay",value:"0 12px 40px var(--ts-elevation-3)"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  /* Focus ring (call 29): the outline round a phone control under the keyboard or switch control is the accent ring in both (Accent,
     the default: the ring alone; Halo: the same ring with a soft halo outside it at the cue's tint, --ts-tint-focus-halo); core/base.css
     draws the ring, phone/shell.js's focus ring halo places the halo */
  {knob:"focus",option:"accent",proposed:true,note:"the focus ring in the look's accent (3:1 and more on every ground)",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"focus",option:"halo",proposed:true,note:"the accent ring (as Accent) with a soft halo outside it at the cue's tint (60 %)",
   shared:{
     tints:[
       {name:"--ts-tint-focus-halo",value:"--ts-tint-cue"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"motion",option:"follow",proposed:true,note:"the phone's Reduce Motion decides",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"motion",option:"calm",proposed:true,note:"no loop the visitor did not start (a picture's slow zoom, the pulses, the mascot's idle, a video's loop); the transitions stay, with no overshoot",
   shared:{
     easings:[
       {name:"--ts-ease-emphasis",value:"ease-out-cubic"},{name:"--ts-ease-wobble",value:"ease-out-cubic"},{name:"--ts-ease-land",value:"ease-out-cubic"}],
     numbers:[
       {name:"--ts-spring-damping",value:1}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  /* Reduced: nothing travels; a transition becomes a 0.2 s dissolve (every duration the fade's, merge plan call 15 C13); its cut set is
     Under Reduce Motion = Cuts (D.app.motion.reduced, services/motion.js writes it over this option's rule) */
  {knob:"motion",option:"reduced",proposed:true,note:"still for every visitor: transitions fade (or cut)",
   shared:{
     durations:[
       {name:"--ts-duration",value:"0.2s"},{name:"--ts-duration-fast",value:"0.2s"},{name:"--ts-duration-slow",value:"0.2s"},{name:"--ts-duration-page-open",value:"0.2s"},{name:"--ts-duration-page-close",value:"0.2s"},
       {name:"--ts-duration-slower",value:"0.2s"},{name:"--ts-duration-fade",value:"0.2s"},{name:"--ts-duration-pulse",value:"0.2s"},{name:"--ts-duration-drift",value:"0.2s"},{name:"--ts-duration-long",value:"0.2s"},{name:"--ts-duration-spring",value:"0.2s"},{name:"--ts-duration-press",value:"0.2s"},{name:"--ts-duration-release",value:"0.2s"},{name:"--ts-duration-pop",value:"0.2s"},{name:"--ts-duration-draw",value:"0.2s"},{name:"--ts-duration-reveal",value:"0.2s"},{name:"--ts-duration-morph",value:"0.2s"},{name:"--ts-duration-exit",value:"0.2s"},{name:"--ts-duration-celebrate",value:"0.2s"},{name:"--ts-stagger",value:"0s"}]},
   cut:{
     durations:[
       {name:"--ts-duration",value:"0s"},{name:"--ts-duration-fast",value:"0s"},{name:"--ts-duration-slow",value:"0s"},{name:"--ts-duration-page-open",value:"0s"},{name:"--ts-duration-page-close",value:"0s"},
       {name:"--ts-duration-slower",value:"0s"},{name:"--ts-duration-fade",value:"0s"},{name:"--ts-duration-pulse",value:"0s"},{name:"--ts-duration-drift",value:"0s"},{name:"--ts-duration-long",value:"0s"},{name:"--ts-duration-spring",value:"0s"},{name:"--ts-duration-press",value:"0s"},{name:"--ts-duration-release",value:"0s"},{name:"--ts-duration-pop",value:"0s"},{name:"--ts-duration-draw",value:"0s"},{name:"--ts-duration-reveal",value:"0s"},{name:"--ts-duration-morph",value:"0s"},{name:"--ts-duration-exit",value:"0s"},{name:"--ts-duration-celebrate",value:"0s"},{name:"--ts-stagger",value:"0s"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  /* round L1b (R1 §5, R2 §6): Depth, Type voice, Shape motif, Button colours and Wobble, each a design cell of 1.2.1 Tokens */
  {knob:"depth",option:"flat",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §3: everything on the wall plane, no lean, no contact shadow",
   shared:{numbers:[{name:"--ts-depth-label",value:0},{name:"--ts-lean",value:0},{name:"--ts-contact-shadow",value:0}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"depth",option:"layered",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §3 (Premium): label +1 cm, a 50 % lean to the phone (at most 25 degrees), a soft contact shadow (On tap's panel: its own Lift part, Marker Config › 2.7)",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"depth",option:"deep",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §3: label +2 cm, the same lean, a deeper shadow",
   shared:{numbers:[{name:"--ts-depth-label",value:2},{name:"--ts-contact-shadow",value:0.36}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"voice",option:"editorial",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §2.2 (Premium): Display XL on the entry pages, tight leading and tracking",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"voice",option:"quiet",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the display at the hero size (40), no negative tracking",
   shared:{lengths:[{name:"--ts-display-size",value:"--ts-size-hero"},{name:"--ts-display-tracking",value:"0em"},{name:"--ts-title-tracking",value:"0em"}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"motif",option:"arch",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R1 §2.1 (Premium): wall content and entry pictures rise in an arch (the azulejo panels' baroque frames)",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"motif",option:"scallop",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"the arch with a scalloped (cusped) rim",
   shared:{numbers:[{name:"--ts-arch-rise",value:0.26}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"motif",option:"cartouche",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a cartouche: a plate with its corners cut in quarter circles",
   shared:{numbers:[{name:"--ts-arch-rise",value:0}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"motif",option:"soft",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"no motif: the soft corners of the Roundness set",
   shared:{numbers:[{name:"--ts-arch-rise",value:0}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"buttons",option:"accent",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"Ink + accent: the action buttons on the action ground, the main one the accent (Premium)",
   shared:{},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"buttons",option:"soft",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R2 §2.1 (Playful): each action its soft role colour (Story sky, Guide sun, Save mint, Media pink, Play grape; Destructive red with white ink), navy ink 12.7-13.9:1 on each; dark (V7d2): the deep tones with cream ink 5.1-6.9:1",
   shared:{},
   modes:[{key:"light",tokens:{colours:[{name:"--ts-role-story",value:"#CFE9FF"},{name:"--ts-role-story-lip",value:"#7CC6FF"},{name:"--ts-role-story-ink",value:"#1B1446"},{name:"--ts-role-guide",value:"#FFE7A3"},{name:"--ts-role-guide-lip",value:"#FFC83D"},{name:"--ts-role-guide-ink",value:"#1B1446"},{name:"--ts-role-save",value:"#C6F0D3"},{name:"--ts-role-save-lip",value:"#5CCB8A"},{name:"--ts-role-save-ink",value:"#1B1446"},{name:"--ts-role-media",value:"#FFD3E4"},{name:"--ts-role-media-lip",value:"#FF8FB8"},{name:"--ts-role-media-ink",value:"#1B1446"},{name:"--ts-role-play",value:"#E3D9FF"},{name:"--ts-role-play-lip",value:"#B9A2FF"},{name:"--ts-role-play-ink",value:"#1B1446"},{name:"--ts-role-destructive",value:"#C8321F"},{name:"--ts-role-destructive-lip",value:"#7A1C10"},{name:"--ts-role-destructive-ink",value:"#FFFFFF"}]}},{key:"dark",tokens:{colours:[{name:"--ts-role-story",value:"#2C5C9C"},{name:"--ts-role-story-lip",value:"#173766"},{name:"--ts-role-story-ink",value:"#FFF8EC"},{name:"--ts-role-guide",value:"#8A5F00"},{name:"--ts-role-guide-lip",value:"#4F3600"},{name:"--ts-role-guide-ink",value:"#FFF8EC"},{name:"--ts-role-save",value:"#1F7550"},{name:"--ts-role-save-lip",value:"#0F3F2B"},{name:"--ts-role-save-ink",value:"#FFF8EC"},{name:"--ts-role-media",value:"#A33A6A"},{name:"--ts-role-media-lip",value:"#5E1E3C"},{name:"--ts-role-media-ink",value:"#FFF8EC"},{name:"--ts-role-play",value:"#5A47A6"},{name:"--ts-role-play-lip",value:"#31246A"},{name:"--ts-role-play-ink",value:"#FFF8EC"},{name:"--ts-role-destructive",value:"#C8321F"},{name:"--ts-role-destructive-lip",value:"#6E1A0F"},{name:"--ts-role-destructive-ink",value:"#FFFFFF"}]}}]},
  {knob:"buttons",option:"bold",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"each action its role's mid tone, ink 7:1 on each",
   shared:{},
   modes:[{key:"light",tokens:{colours:[{name:"--ts-role-story",value:"#7CC6FF"},{name:"--ts-role-story-lip",value:"#3D8FD0"},{name:"--ts-role-story-ink",value:"#1B1446"},{name:"--ts-role-guide",value:"#FFC83D"},{name:"--ts-role-guide-lip",value:"#D69A00"},{name:"--ts-role-guide-ink",value:"#1B1446"},{name:"--ts-role-save",value:"#FF8A66"},{name:"--ts-role-save-lip",value:"#D9573A"},{name:"--ts-role-save-ink",value:"#1B1446"},{name:"--ts-role-media",value:"#4FD8A8"},{name:"--ts-role-media-lip",value:"#22A879"},{name:"--ts-role-media-ink",value:"#1B1446"},{name:"--ts-role-play",value:"#B9A2FF"},{name:"--ts-role-play-lip",value:"#7F63D9"},{name:"--ts-role-play-ink",value:"#1B1446"}]}},{key:"dark",tokens:{colours:[{name:"--ts-role-story",value:"#7CC6FF"},{name:"--ts-role-story-lip",value:"#3D8FD0"},{name:"--ts-role-story-ink",value:"#1B1446"},{name:"--ts-role-guide",value:"#FFC83D"},{name:"--ts-role-guide-lip",value:"#D69A00"},{name:"--ts-role-guide-ink",value:"#1B1446"},{name:"--ts-role-save",value:"#FF8A66"},{name:"--ts-role-save-lip",value:"#D9573A"},{name:"--ts-role-save-ink",value:"#1B1446"},{name:"--ts-role-media",value:"#4FD8A8"},{name:"--ts-role-media-lip",value:"#22A879"},{name:"--ts-role-media-ink",value:"#1B1446"},{name:"--ts-role-play",value:"#B9A2FF"},{name:"--ts-role-play-lip",value:"#7F63D9"},{name:"--ts-role-play-ink",value:"#1B1446"}]}}]},
  {knob:"wobble",option:"neat",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"a drawn frame barely wobbles (0.5 px); no resting tilt",
   shared:{numbers:[{name:"--ts-wobble",value:0.5}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"wobble",option:"sketchy",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"R2 §2.2 (Playful): 2.5 px along the whole edge, drawn in code; cards with words rest tilted at most 1 degree, pictures 1.6, badges 2.1",
   shared:{numbers:[{name:"--ts-wobble",value:2.5},{name:"--ts-tilt",value:1.4},{name:"--ts-tilt-picture",value:1.6},{name:"--ts-tilt-badge",value:2.1}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"wobble",option:"doodle",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page",note:"4.5 px, for entry pages",
   shared:{numbers:[{name:"--ts-wobble",value:4.5},{name:"--ts-tilt",value:1.4},{name:"--ts-tilt-picture",value:2.1},{name:"--ts-tilt-badge",value:2.6}]},
   modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  /* round L1c (the developer: the wall may be outdoors): the light state, not a knob (world/bright-light.js sunNow: the camera's brightness
     past 1.2.1's threshold): Bright light makes the glass and the chips near solid and the labels' shadow stronger; a style's own option
     (style) keeps its colours. Unity: .ts-sun-bright, set by ThemeController from BrightLightRule */
  {knob:"sun",option:"normal",proposed:true,awaiting:true,note:"the camera's light as usual: the look's own glass",shared:{},modes:[{key:"light",tokens:{}},{key:"dark",tokens:{}}]},
  {knob:"sun",option:"bright",proposed:true,awaiting:true,note:"Bright light (Premium): the glass near solid, the chips on a picture denser, the labels' contact shadow stronger",
   shared:{numbers:[{name:"--ts-contact-shadow",value:0.5}]},
   modes:[{key:"light",tokens:{colours:[{name:"--ts-glass-over",value:"#FBFAF7@0.8"},{name:"--ts-app-glass",value:"#FBFAF7@0.96"},{name:"--ts-chrome-glass",value:"#FAF8F4@0.95"},{name:"--ts-glass-ground",value:"#F4F0E8@0.95"},{name:"--ts-label-shadow",value:"#14110D@0.5"}]}},
     {key:"dark",tokens:{colours:[{name:"--ts-glass-over",value:"#1A1B1E@0.87"},{name:"--ts-app-glass",value:"#1A1B1E@0.97"},{name:"--ts-chrome-glass",value:"#1A1B1E@0.95"},{name:"--ts-glass-ground",value:"#100F0D@0.95"},{name:"--ts-label-shadow",value:"#14110D@0.5"}]}}]},
  {knob:"sun",option:"bright",style:"balloons",proposed:true,awaiting:true,note:"Bright light (Playful): its own glass, solid",
   shared:{numbers:[{name:"--ts-contact-shadow",value:0.5}]},
   modes:[{key:"light",tokens:{colours:[{name:"--ts-glass-over",value:"--ts-pal-balloons-stone-50-e"},{name:"--ts-app-glass",value:"--ts-pal-balloons-stone-50-e"},{name:"--ts-chrome-glass",value:"--ts-pal-balloons-stone-50-e"}]}},
     {key:"dark",tokens:{colours:[{name:"--ts-glass-over",value:"--ts-pal-balloons-blue-700-c"},{name:"--ts-app-glass",value:"--ts-pal-balloons-blue-700-c"},{name:"--ts-chrome-glass",value:"--ts-pal-balloons-blue-700-c"}]}}]}],
 type:{"displayFont": "fraunces_semibold", "displayWeight": 600, "bodyFont": "atkinson_next_regular", "bodyMediumFont": "atkinson_next_medium", "bodyBoldFont": "atkinson_next_bold"}};
/* the theme's picks (EDITOR_INDEX D23): the app's default (D.app.theme, App › 1.2 Styles: what every wall shows and a new wall
   starts with; the Default Mode Phone, "follow": the phone's own light or dark appearance, call 36 a) and the wall's declared override
   (D.wall.theme, Places › 3.1 The wall › Theme: empty until the wall sets one), resolved slot by slot (P3.5b adds the profile slots).
   Unity: the app's config and WallConfigData (guess) */
var THEME_PICKS=["mode","theme","accent","roundness","density","motion","edges","shadows","focus","depth","voice","motif","buttons","wobble"];
/* the Themes (V7a; App › 1.1 Profiles › Themes): the visitor's choice (Premium, Playful), the key of every design cell; each picks one style
   of D.theme.styles. Unity: the app's config (PROPOSED: AppThemePicks.themes) over ThemeAsset.styles */
D.app.themes={premium:"glass",playful:"balloons"};
/* the Theme a visitor starts on and the Default Mode are plain (no cell); each knob is born in its cells, every Theme's cells holding its
   style's own option */
D.app.theme={mode:"follow",theme:"premium"};SCOPE_KNOB_SLOTS.forEach(function(k){D.app.theme[k]=scopeFull("D.app.theme."+k,function(c){return themeOwn(c.theme,k)})});
/* round V7c: the glass's opacity (1.2.1 Tokens › Glass), a design cell per Theme and Mode; empty = its style's own (--ts-glass-opacity) */
scopeDeclare("D.app.theme.glassOpacity","design",function(c){return themeGlassOwn(themeStyleOf(c.theme),c.mode)});
D.app.theme.glassOpacity=scopeFull("D.app.theme.glassOpacity",function(c){return themeGlassOwn(themeStyleOf(c.theme),c.mode)});
/* round L-AT1 (ST-89): Panel glass, Sheet glass, Stacked sheet glass: the same cell per Theme and Mode (the role's alpha, CSS) */
var THEME_GLASS_ROLES=["panel","sheet","stack"];
THEME_GLASS_ROLES.forEach(function(r){var k="D.app.theme.glass"+r.charAt(0).toUpperCase()+r.slice(1);scopeDeclare(k,"design",function(c){return themeGlassRoleOwn(themeStyleOf(c.theme),c.mode,r)});D.app.theme[k.slice(12)]=scopeFull(k,function(c){return themeGlassRoleOwn(themeStyleOf(c.theme),c.mode,r)})});
// Every style's palette, one list (the names carry the style: --ts-pal-<style>-<colour>)
function themePalettes(){return[].concat.apply([],D.theme.styles.map(function(s){return s.palette||[]}))}
// The styles (D.theme.styles, the catalogue) and one by its key, or undefined
function themeStyles(){return D.theme.styles}
function themeStyle(key){return D.theme.styles.filter(function(s){return s.key===key})[0]}
// The style a Theme uses (App › 1.1 › Themes), "" when it names none
function themeStyleOf(theme){return D.app.themes[theme]||""}
function themeOnTapOf(theme){var s=themeStyle(themeStyleOf(theme)),n=0;while(s&&n++<8){if(s.onTap)return s.onTap;s=s.base&&themeStyle(s.base)}return"plaque"}
/* a style copied by + New style (V7b) keeps its base, the style it was copied from: the phone carries the base's class too and the
   code that branches on a style reads the root, until V7d moves the style selectors into tokens (TODO V7d: retire base) */
function themeStyleRoot(key){var s=themeStyle(key),n=0;while(s&&s.base&&n++<8)s=themeStyle(s.base);return s?s.key:key}
// A style's own option of one knob, "" when it declares none
function themeStyleOwn(style,k){var o=themeStyle(style);return o&&o.own&&o.own[k]||""}
// A Theme's own option of one knob: its style's (what an empty design cell of that Theme shows)
function themeOwn(theme,k){return themeStyleOwn(themeStyleOf(theme),k)}
D.wall.theme={};
// The picks a wall shows for some options ({theme, mode}): the app's default with the wall's own over it, one slot at a time; a knob
// is a declared field (core/scope.js: design, Style · Mode), read as the cell of those options. opts null: only the wall's own
// defaults (its look and its Default Mode, the slots that are no cell), which the profile needs before it knows the options
function wallThemeAt(opts){var r={};THEME_PICKS.forEach(function(k){var cell=SCOPE_KNOB_SLOTS.indexOf(k)>=0;if(cell&&!opts)return;
    var src=D.wall.theme[k]!==undefined?"D.wall.theme.":"D.app.theme.";r[k]=cell?pv(src+k,opts):getPath(src+k)});return r}
// The one reader of the theme's picks for the phone's options now: every module asks it, none reads D.app.theme or D.wall.theme for a value
function wallTheme(){return wallThemeAt(scopeNow())}
// A token's value as the phone resolves it now (the look, the mode, the knobs, Reduced): what a script reads in place of a literal
/* a token's value as the phone has it now. Read from the computed style once per state of what decides it (the phone's classes and
   inline style, its frame's and the page's classes, the theme's rules: THEME_CSS_V, bumped by applyTokens), then kept: a read of the
   computed style after any change to the page forces the browser to restyle all of it (the Editor's thousands of rows too), so the
   signature's views (the self-test) and the gestures paid that restyle at every read */
var THEME_CSS_V=0,THEME_VARS={k:"",v:{}};
function themeVar(name){var fit=ph.parentElement,k=THEME_CSS_V+"|"+ph.className+"|"+ph.style.cssText+"|"+(fit?fit.className:"")+"|"+document.body.className;
  if(THEME_VARS.k!==k)THEME_VARS={k:k,v:{}};var c=THEME_VARS.v;if(!c.hasOwnProperty(name))c[name]=getComputedStyle(ph).getPropertyValue(name).trim();return c[name]}
// A tap or a drag: a pointer that moved less than the tap slop (--ts-tap-slop, a fixed rule) is a tap; every gesture host asks this.
// Unity: TapSlopRule.IsDrag(delta) over the ThemeAsset's length
function tapMoved(dx,dy){return Math.hypot(dx,dy)>=(parseFloat(themeVar("--ts-tap-slop"))||0)}
// A duration token in ms (a script's animate() or its frame loop reads its length here: Reduced and Cuts reach it)
function themeMs(name){var v=themeVar(name),n=parseFloat(v)||0;return/ms$/.test(v)?n:n*1000}
/* the font library (Unity: FontKeyLibrary): a key -> the face the Lab draws it with and Unity's file */
var THEME_FONTS={fraunces_semibold:{css:'"Fraunces", Georgia, serif',file:"Fraunces-SemiBold"},
  atkinson_next_regular:{css:'"Atkinson Hyperlegible Next", "Segoe UI", system-ui, sans-serif',file:"AtkinsonHyperlegibleNext-Regular"},
  atkinson_next_medium:{css:'"Atkinson Hyperlegible Next", "Segoe UI", system-ui, sans-serif',file:"AtkinsonHyperlegibleNext-Medium"},
  atkinson_next_bold:{css:'"Atkinson Hyperlegible Next", "Segoe UI", system-ui, sans-serif',file:"AtkinsonHyperlegibleNext-Bold"},
  fredoka_semibold:{css:'"Fredoka", "Fraunces", sans-serif',file:"Fredoka-SemiBold",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page"},
  /* round L1b (R1 §2.2): the editorial display's static opsz cuts for Unity (TextCore has no variable axes; OFL). The Lab embeds only the
     SemiBold cut, so it draws these with it: their look is judged on the device */
  fraunces_144_light:{css:'"Fraunces", Georgia, serif',file:"Fraunces_144pt-Light",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page"},
  fraunces_144_semibold:{css:'"Fraunces", Georgia, serif',file:"Fraunces_144pt-SemiBold",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page"},
  fraunces_72_semibold:{css:'"Fraunces", Georgia, serif',file:"Fraunces_72pt-SemiBold",proposed:"Architect 2026-12-01 (design delegated), L1c sheet, on the M2.0 page"},
  fraunces_italic:{css:'"Fraunces", Georgia, serif',file:"Fraunces_72pt-SemiBoldItalic",proposed:true,awaiting:true}};
/* the knobs, in the order their options are laid (base -> look -> the others), and each knob's options in the Editor */
var THEME_KNOBS=["style","accent","roundness","density","motion","edges","shadows","focus","depth","voice","motif","buttons","wobble"];
/* the states the app draws in besides the knobs (not the author's picks: computed, world/bright-light.js) */
var THEME_STATES=["sun"];
/* the formats (round L2e; Unity: ThemeAsset.formats, FormatRule (pure: the screen's size -> a format) and the root's ts-fmt-* classes,
   set on GeometryChangedEvent): the device's size picks one, never the visitor or the author. One layout rule set: each format's tokens
   lay the shell out for it (screen/formats.css reads them), no per-screen hack. The rule: shortest side >= tabletMinShort is a tablet,
   else a phone; wider than tall is landscape. land / wide are the two classes a rule shared by two formats keys on. */
/* round L3e, the type scale per format: --ts-fmt-title multiplies every title size (display, hero, title, heading, panel title, stat,
   quote, the drop cap and ornament), --ts-fmt-body every other size (body, lede, caption, chip, eyebrow), app-wide, after the visitor's
   text step (themeTextRules); --ts-fmt-type is the entry's own extra (its pages multiply by it: 1.4 on a tablet over the body's factor).
   A tablet's On tap panel and balloon grow with its words (--ts-ontap-panel, --ts-ontap-balloon-w: V2, the eyebrow never wraps). Unity: ScreenFormatRule reads the same table */
var THEME_FMT_TITLES=/^--ts-size-(display|display-xl|hero|hero-narrow|title|title-large|heading|panel-title|stat|quote|dropcap|ornament)$/;
D.theme.formatRule={tabletMinShort:600};
D.theme.formats=[
  {format:"phone-p",name:"Phone, portrait",land:false,wide:false,tokens:{lengths:[{name:"--ts-fmt-column",value:"100%"},{name:"--ts-fmt-side-sheet",value:"100%"},{name:"--ts-fmt-bar-max",value:"100%"},{name:"--ts-fmt-col",value:"100%"},{name:"--ts-fmt-search",value:"100%"}],numbers:[{name:"--ts-fmt-type",value:1},{name:"--ts-fmt-title",value:1},{name:"--ts-fmt-body",value:1}]}},
  {format:"phone-l",name:"Phone, landscape",land:true,wide:false,tokens:{lengths:[{name:"--ts-fmt-toast",value:"520px"},{name:"--ts-fmt-column",value:"560px"},{name:"--ts-fmt-side-sheet",value:"360px"},{name:"--ts-fmt-bar-max",value:"620px",proposed:true,awaiting:true,note:"round V1e: the top row and the bar's one max width in landscape (the developer: ~10 cm); prints at 560 / 620 / 680"},{name:"--ts-fmt-col",value:"50%"},{name:"--ts-fmt-search",value:"360px"}],numbers:[{name:"--ts-fmt-type",value:1},{name:"--ts-fmt-title",value:1},{name:"--ts-fmt-body",value:1}]}},
  {format:"tablet-p",name:"Tablet, portrait",land:false,wide:true,tokens:{lengths:[{name:"--ts-ontap-balloon-w",value:"280px"},{name:"--ts-ontap-panel",value:"348px"},{name:"--ts-fmt-column",value:"640px"},{name:"--ts-fmt-side-sheet",value:"100%"},{name:"--ts-fmt-bar-max",value:"620px",proposed:true,awaiting:true,note:"round V1e: was 560 px; the top row and the bar share it"},{name:"--ts-fmt-col",value:"50%"},{name:"--ts-fmt-search",value:"480px"}],numbers:[{name:"--ts-fmt-type",value:1.17},{name:"--ts-fmt-title",value:1.25},{name:"--ts-fmt-body",value:1.2}]}},
  {format:"tablet-l",name:"Tablet, landscape",land:true,wide:true,tokens:{lengths:[{name:"--ts-ontap-balloon-w",value:"280px"},{name:"--ts-fmt-toast",value:"540px"},{name:"--ts-ontap-panel",value:"348px"},{name:"--ts-fmt-column",value:"880px"},{name:"--ts-fmt-side-sheet",value:"440px"},{name:"--ts-fmt-bar-max",value:"620px",proposed:true,awaiting:true,note:"round V1e: was 560 px; the top row and the bar share it"},{name:"--ts-fmt-col",value:"33.333%"},{name:"--ts-fmt-search",value:"480px"}],numbers:[{name:"--ts-fmt-type",value:1.17},{name:"--ts-fmt-title",value:1.25},{name:"--ts-fmt-body",value:1.2}]}}];
D.theme.formats.forEach(function(f){["lengths","numbers"].forEach(function(k){(f.tokens[k]||[]).forEach(function(t){t.proposed=true;t.awaiting=true;t.note="L2e formats: "+f.name})})});
// The format of a screen w x h (pure; Unity: FormatRule.Of(width, height))
function formatOf(w,h){var R=D.theme.formatRule,id=(Math.min(w,h)>=R.tabletMinShort?"tablet":"phone")+"-"+(w>h?"l":"p");return D.theme.formats.filter(function(f){return f.format===id})[0]}
// The format the phone shows now (the device's size: screen/device.js)
function formatNow(){return typeof devW==="function"?formatOf(devW(),devH()):D.theme.formats[0]}
var THEME_KINDS=["colours","lengths","numbers","durations","easings","tints","shadows","gradients"];
/* UI Toolkit's easing keywords as CSS curves (USS has a closed list; the Lab draws the same curve) */
var THEME_EASE={"ease-out-cubic":"cubic-bezier(.33,1,.68,1)","ease-in-out-cubic":"cubic-bezier(.65,0,.35,1)","ease-out-back":"cubic-bezier(.34,1.56,.64,1)","ease-out-circ":"cubic-bezier(0,.55,.45,1)","ease-in-cubic":"cubic-bezier(.32,0,.67,0)","ease-out-elastic":"linear(0,.22 6%,.73 13%,1.12 21%,1.18 25%,1.1 31%,.97 39%,.95 44%,1 55%,1.01 65%,1)","ease-out-bounce":"linear(0,.06 4%,.25 9%,.56 14%,1 20%,.81 26%,.75 29%,.81 32%,1 38%,.94 43%,.92 45%,.94 48%,1 53%,.98 60%,1)",linear:"linear",ease:"ease","ease-in":"ease-in","ease-out":"ease-out","ease-in-out":"ease-in-out"};

// The options of one knob, in the table's order
function themeOptions(knob){return knob==="style"?D.theme.styles:D.theme.knobs.filter(function(o){return o.knob===knob})}
// One option, or undefined
function themeOption(knob,option){return knob==="style"?themeStyle(option):themeOptions(knob).filter(function(o){return o.option===option})[0]}
// The option of each knob the phone shows (core/profile.js: the cell of the visitor's style and mode, the wall's over the app's)
function themePicks(){return profileNow().picks}
// The mode the phone shows (Unity's ThemeModeRule.Shown; core/profile.js): the visitor's pick, the wall's Default Mode, the theme's own
function themeMode(){return profileNow().mode}
// The classes of a root that draws the app (ThemeController.Apply): ts-app, the theme, the mode, one per knob, the text step. The
// motion's class is the resolved level (services/motion.js: the knob's pick, the visitor's Reduced, the phone's), never the pick alone
function themeClasses(){var r=profileNow();return "ts-app ts-theme-"+D.theme.key+" ts-mode-"+r.mode+THEME_KNOBS.map(function(k){return " ts-"+k+"-"+(k==="motion"?motionLevelOf(r.motion):r.picks[k])}).join("")+(r.style!==r.picks.style?" ts-style-"+r.style:"")+" ts-sun-"+(typeof sunNow==="function"?sunNow():"normal")+" ts-text-"+r.text+formatClasses()+themeGlassClasses(r)+themeTouchClasses(r)}
/* round V7d: the fun touches of the material the style wears (components/surfaces.js, Balloon's options): ts-touch-tape (the card's tape),
   ts-touch-post (the chosen place's sign post), ts-touch-catdot (round V7h1: the category dot on names and pointers); a style wearing
   another material has none */
function themeTouchClasses(r){var o=typeof materialOpts==="function"&&materialOpts(themeStyleMaterial(r.style));if(!o)return"";return(o.tape==="on"?" ts-touch-tape":"")+(o.post==="selected"?" ts-touch-post":"")+(o.catdot==="on"?" ts-touch-catdot":"")}
/* round V7c: the glass material's options on the app root (components/surfaces.js materialOpts): ts-glass-vol, ts-glass-cloud, ts-glass-drift */
function themeGlassClasses(r){var s=themeStyle(r.style),m=s&&themeGlassOwn(r.style,r.mode)!=null&&typeof materialOpts==="function"?materialOpts(themeStyleMaterial(r.style)):null;if(!m)return"";
  return(m.volume==="on"?" ts-glass-vol":"")+(m.cloud==="on"?" ts-glass-cloud":"")+(m.cloud==="on"&&m.drift==="on"?" ts-glass-drift":"")}
// The glass material a style wears (its own pick, else its base's; "glass" by default)
function themeStyleMaterial(style){var s=themeStyle(style),n=0;while(s&&n++<8){if(s.material)return s.material;s=s.base&&themeStyle(s.base)}return"glass"}
// The format's classes (ts-fmt-<id>, and ts-fmt-land / ts-fmt-wide for a rule two formats share)
function formatClasses(){var f=formatNow();return" ts-fmt-"+f.format+(f.land?" ts-fmt-land":"")+(f.wide?" ts-fmt-wide":"")}
var THEME_CLASS=/^ts-(app|theme|mode|fmt|style|accent|roundness|density|motion|edges|shadows|focus|depth|voice|motif|buttons|wobble|sun|text|glass|touch|frames)(-|$)/;
// Mark one root with the theme's classes (its old ones swapped)
function themeMark(el){[].slice.call(el.classList).forEach(function(c){if(THEME_CLASS.test(c))el.classList.remove(c)});themeClasses().split(" ").forEach(function(c){el.classList.add(c)})}
// Swap the classes on every marked root (ThemeController.SetMode): nothing is rebuilt
function themeSwap(){document.querySelectorAll(".ts-app").forEach(themeMark)}

/* ----- writing the table ----- */
// A value as CSS: "#RRGGBB@a" -> rgba(), an easing keyword -> its curve
function themeCss(v,kind){if(themeRef(v))return"var("+v+")";if(kind==="colours"){var c=themeRgba(v);return c[3]>=1?"rgb("+c[0]+", "+c[1]+", "+c[2]+")":"rgba("+c[0]+", "+c[1]+", "+c[2]+", "+c[3]+")"}
  if(kind==="easings")return THEME_EASE[v]||v;return String(v)}
// A role's value: the token it names ("--ts-line"), or null for a value
function themeRef(v){return typeof v==="string"&&/^--ts-[a-z0-9-]+$/.test(v)?v:null}
// One rule of a token set ("" when the set is empty)
function themeRule(sel,set){var out=[];THEME_KINDS.forEach(function(k){(set&&set[k]||[]).forEach(function(t){out.push(t.name+":"+themeCss(t.value,k))})});return out.length?sel+"{"+out.join(";")+"}\n":""}
// The font rule: the four font tokens from the type's keys (the halo twins are Unity's outlined atlases; the Lab draws the same face)
function themeFontRule(sel,type){var d=THEME_FONTS[type.displayFont],b=THEME_FONTS[type.bodyFont],out=[];
  if(b)out.push("--ts-font-body:"+b.css,"--ts-font-body-halo:"+b.css);if(d)out.push("--ts-font-display:"+d.css,"--ts-font-display-halo:"+d.css,"--ts-font-numerals:"+d.css);return out.length?sel+"{"+out.join(";")+"}\n":""}
// The whole table as class rules in one style element (ThemeUssGenerator's shape, the card-level metrics, then the knob options)
function applyTokens(){var root=".ts-app.ts-theme-"+D.theme.key,css="";
  /* every style's palette on the root, whatever the style shown: a role points at its own style's names only (V7a) */
  css+=themeRule(root,{colours:themePalettes()});
  D.theme.modes.forEach(function(m){css+=themeRule(root+".ts-mode-"+m.key,D.theme.shared)+themeRule(root+".ts-mode-"+m.key,m.tokens)});
  css+=themeRule(root,D.theme.card)+themeFontRule(root,D.theme.type);
  D.theme.formats.forEach(function(f){css+=themeRule(root+".ts-fmt-"+f.format,f.tokens)});
  THEME_KNOBS.concat(THEME_STATES).forEach(function(k){themeOptions(k).forEach(function(o){var s=root+".ts-"+k+"-"+(k==="style"?o.key:o.option)+(o.style?".ts-style-"+o.style:"");css+=themeRule(s,o.shared);
    (o.modes||[]).forEach(function(m){css+=themeRule(s+".ts-mode-"+m.key,m.tokens)});if(o.type)css+=themeFontRule(s,o.type)})});
  /* round V7c: each glass style's derived glass per mode (one density: the reading glass is the same), Bright light's floor over it */
  themeStyles().forEach(function(s){D.theme.modes.forEach(function(m){var g=themeGlassAt(s.key,m.key);if(!g)return;var sel=root+".ts-style-"+s.key+".ts-mode-"+m.key,c=themeCss(g.css,"colours");
    css+=sel+"{--ts-glass-over:"+c+";--ts-glass-read:"+c+"}\n"+sel+".ts-sun-bright{--ts-glass-over:"+themeCss(g.bright,"colours")+";--ts-glass-read:"+themeCss(g.bright,"colours")+"}\n";
    /* round L-AT1: the panel, sheet and stack roles (the tint at the role's alpha); Bright light: the app glass (near solid) */
    var rr=[],rb=[];THEME_GLASS_ROLES.forEach(function(r){var a=themeGlassRoleAt(s.key,m.key,r);if(a==null)return;rr.push("--ts-glass-"+r+":"+themeCss(String(g.tint).slice(0,7)+"@"+a,"colours"));rb.push("--ts-glass-"+r+":var(--ts-app-glass)")});
    if(rr.length)css+=sel+"{"+rr.join(";")+"}\n"+sel+".ts-sun-bright{"+rb.join(";")+"}\n"})});
  /* the services' rules over the knobs' (services/motion.js: Under Reduce Motion = Cuts) */
  css=pipe("theme.rules",css,root);
  css+=themeTextRules(root);
  var st=document.getElementById("ts-theme");if(!st){st=document.createElement("style");st.id="ts-theme";document.head.appendChild(st)}
  if(st.textContent!==css){st.textContent=css;THEME_CSS_V++}}
// The text steps (core/profile.js, TEXT_STEPS), precomputed as Unity's USS needs them (no calc()): per step, and per look x step,
// every --ts-size-* token times the step, and --ts-text-step itself (the sizes not on a token yet multiply by it: the ratchet's P3)
function themeTextRules(root){var css="";Object.keys(TEXT_STEPS).forEach(function(t){var f=TEXT_STEPS[t],sel=root+".ts-text-"+t;
    css+=sel+"{--ts-text-step:"+f+"}\n";if(f!==1){
    css+=themeRule(sel,{lengths:themeSizes(D.theme.shared,f)});
    themeStyles().forEach(function(o){css+=themeRule(root+".ts-style-"+o.key+".ts-text-"+t,{lengths:themeSizes(o.shared,f)})})}
    /* round L3e: each format's title and body factors over the step (a phone's are 1: no rule) */
    D.theme.formats.forEach(function(F){var k=themeFmtK(F);if(k.title===1&&k.body===1)return;var fs=root+".ts-fmt-"+F.format+".ts-text-"+t;
      css+=themeRule(fs,{lengths:themeSizes(D.theme.shared,f,k)});
      themeStyles().forEach(function(o){css+=themeRule(root+".ts-style-"+o.key+".ts-fmt-"+F.format+".ts-text-"+t,{lengths:themeSizes(o.shared,f,k)})})})});
  return css}
// A format's title and body factors (its numbers --ts-fmt-title / --ts-fmt-body; 1 when absent)
function themeFmtK(F){var n=(F.tokens.numbers||[]),g=function(nm){var x=n.filter(function(t){return t.name===nm})[0];return x?+x.value||1:1};return{title:g("--ts-fmt-title"),body:g("--ts-fmt-body")}}
// The type sizes of a token set times a step, rounded to a tenth of a pixel
function themeSizes(set,f,k){return(set&&set.lengths||[]).filter(function(t){return/^--ts-size-/.test(t.name)}).map(function(t){return{name:t.name,value:themeStepped(t.value,f*(k?THEME_FMT_TITLES.test(t.name)?k.title:k.body:1))}})}
/* the 13 pt floor (_4.1.7 §2, a fixed rule): a size times a step under 1 (Text S) never goes under it. Unity: ThemeController applies it */
var THEME_TEXT_FLOOR=13;
// One size times the text step, rounded to a tenth of a pixel, never under the floor
function themeStepped(v,f){return Math.max(THEME_TEXT_FLOOR,Math.round(parseFloat(v)*f*10)/10)+"px"}
on("configChanged",function(){applyTokens();themeSwap()});
on("profileChanged",function(){themeSwap()});

/* ----- the additions for the ThemeAsset: every token, knob option and font key Unity does not hold yet, or holds with another value ----- */
// [{kind: "token" | "recipe" | "option" | "font", name, light, dark, state: "approved" | "awaiting" | "deviation", note, unity}], in the table's order
function themeAdditions(){var out=[],seen={},tok=function(set,name){return set&&THEME_KINDS.reduce(function(a,k){return a||(set[k]||[]).filter(function(x){return x.name===name})[0]},null)};
  var row=function(name,l,d,extra){var st=(l&&l.awaiting)||(d&&d.awaiting)?"awaiting":(l&&l.proposed===true)||(d&&d.proposed===true)?"approved":"deviation";
    var notes=[l&&l.note,d&&typeof d.proposed==="string"?d.proposed+(d.note&&d.note!==(l&&l.note)?": "+d.note:""):d&&d!==l&&d.note].filter(Boolean);
    out.push({kind:"token",name:name+(extra||""),light:l?String(l.value):"",dark:d?String(d.value):"",state:st,note:notes.join("; "),unity:(l&&l.unity)||(d&&d.unity)||""})};
  THEME_KINDS.forEach(function(k){(D.theme.shared[k]||[]).forEach(function(t){if(t.proposed&&!t.lab){seen[t.name]=1;row(t.name,t,t)}})});
  D.theme.formats.forEach(function(f){THEME_KINDS.forEach(function(k){(f.tokens[k]||[]).forEach(function(t){row(t.name,t,t," ("+f.name+")")})})});
  /* the Lab-only recipes (call 24 G6: the shadows' geometry): never a ThemeAsset value, but Unity builds each one, so its path is listed */
  (D.theme.shared.shadows||[]).forEach(function(t){if(t.lab&&t.unity)out.push({kind:"recipe",name:t.name+" (Lab geometry)",light:String(t.value),dark:"",state:"approved",note:t.note||"",unity:t.unity})});
  /* the card-level metrics a call changed over CardTokens.uss (decision 1, call 15 E1-E6): CardTokens changes */
  THEME_KINDS.forEach(function(k){(D.theme.card[k]||[]).forEach(function(t){if(t.proposed){seen[t.name]=1;row(t.name,t,t," (CardTokens)")}})});
  D.theme.modes.forEach(function(m){THEME_KINDS.forEach(function(k){(m.tokens[k]||[]).forEach(function(t){if(!t.proposed||seen[t.name])return;seen[t.name]=1;
    row(t.name,tok(themeModeSet(D.theme,"light"),t.name),tok(themeModeSet(D.theme,"dark"),t.name))})})});
  themePalettes().forEach(function(t){out.push({kind:"token",name:t.name+" (palette)",light:t.value,dark:"",state:"approved",note:"V7a: the style's reference palette, the roles that hold its colour point to it",unity:"ThemeAsset palette token; the roles through ThemeToken.role"})});
  D.theme.styles.forEach(function(o){out.push({kind:"option",name:"style: "+o.key,light:"",dark:"",state:"approved",note:o.note||"",unity:"ThemeAsset.styles (PROPOSED; today the style knob's option, its rule .ts-style-"+o.key+")"});
    THEME_KINDS.forEach(function(k){(o.shared&&o.shared[k]||[]).forEach(function(t){if(typeof t.proposed==="string")row(t.name,t,t," ("+o.key+")")})})});
  D.theme.knobs.forEach(function(o){if(!o.proposed)return;out.push({kind:"option",name:o.knob+": "+o.option,light:"",dark:"",state:"approved",note:o.note||"",unity:"a ThemeKnobOption (its rule .ts-"+o.knob+"-"+o.option+" in Theme.default.uss)"});
    THEME_KINDS.forEach(function(k){(o.shared&&o.shared[k]||[]).forEach(function(t){if(typeof t.proposed==="string")row(t.name,t,t," ("+o.option+")")})})});
  Object.keys(THEME_FONTS).forEach(function(k){if(THEME_FONTS[k].proposed)out.push({kind:"font",name:k,light:THEME_FONTS[k].file,dark:"",state:"approved",note:"a font key the Playful look swaps the display face to"})});
  /* the UI icons (components/registry.js's UI_ICONS, EDITOR_INDEX 1.2's look assets): the glyphs Unity draws, the ones it lacks named */
  if(typeof UI_ICONS!=="undefined"){var newIcons=UI_ICON_NEW.filter(function(k){return UI_ICONS[k]});
    out.push({kind:"icons",name:"UI icons ("+Object.keys(UI_ICONS).length+", the 24 grid)",light:newIcons.join(", "),dark:"",state:"awaiting",note:"glyphs the card's states and panels draw that CardIcons has not yet: "+newIcons.join(", "),unity:"CardIcons.VectorGlyph (a Painter2D path per glyph, stroke --ts-icon-stroke); sprites where a glyph has no vector"})}
  return out}

/* ----- the resolved table and contrast (the token test, the Editor's badge) ----- */
// Every token's value for a mode and the knobs' picks ({look, accent, ...}; missing = the wall's), laid in Unity's order
function themeResolve(mode,picks){var out={},lay=function(set){THEME_KINDS.forEach(function(k){(set&&set[k]||[]).forEach(function(t){out[t.name]=t.value})})};
  lay({colours:themePalettes()});lay(D.theme.shared);lay(D.theme.card);lay(themeModeSet(D.theme,mode));
  var wd=wallThemeAt(null),look=themeStyle(picks&&picks.style||themeStyleOf(wd.theme)),th=Object.keys(D.app.themes).filter(function(x){return look&&D.app.themes[x]===look.key})[0],wt=th?wallThemeAt({theme:th,mode:mode}):{};
  THEME_KNOBS.forEach(function(k){var name=k==="style"?(look&&look.key):(picks&&picks[k])||wt[k],o=themeOption(k,name);if(!o)return;
    lay(o.shared);lay(themeModeSet(o,mode))});
  /* round V7c: the style's derived glass (themeGlassAt) */
  var gl=look&&themeGlassAt(look.key,mode);if(gl){out["--ts-glass-over"]=gl.css;out["--ts-glass-read"]=gl.css}
  /* the text step last: every size times it */
  var f=picks&&TEXT_STEPS[picks.text];if(f&&f!==1)Object.keys(out).forEach(function(n){if(/^--ts-size-/.test(n))out[n]=themeStepped(out[n],f)});
  /* a role last: the value of the token it names, as the browser resolves var() */
  Object.keys(out).forEach(function(n){var v=out[n],k=0;while(themeRef(v)&&out[v]!==undefined&&k++<4)v=out[v];out[n]=v});
  return out}
/* ----- round V7c: the glass over the camera (one density, 30 §3.5). A style draws it when its mode sets carry --ts-glass-tint and
   --ts-glass-opacity (Glass and its copies; Balloons keeps its own sticker). The opacity is linear (Unity blends in linear light, so its
   alpha is the opacity as is); the Lab composes in sRGB, so its CSS alpha is the one that gives the same pixel over the ink's worst
   ground: white under the dark glass's light ink, black under the light glass's dark ink (V1d: linear 0.86 -> 0.646). Bright light
   raises it to THEME_GLASS_BRIGHT at least (a floor, never lower). Unity: ThemeAsset glass (tint, opacity) on .ts-mat-glass ----- */
var THEME_GLASS_BRIGHT=0.96;
// A style's own glass opacity in a mode (its base's when it has none), null when it draws no glass
function themeGlassOwn(style,mode){var s=themeStyle(style),n=0;while(s&&n++<8){var t=themeModeSet(s,mode),x=t&&(t.numbers||[]).filter(function(q){return q.name==="--ts-glass-opacity"})[0];if(x)return+x.value;s=s.base&&themeStyle(s.base)}return null}
function themeGlassTint(style,mode){var s=themeStyle(style),n=0;while(s&&n++<8){var t=themeModeSet(s,mode),x=t&&(t.colours||[]).filter(function(q){return q.name==="--ts-glass-tint"})[0];if(x)return x.value;s=s.base&&themeStyle(s.base)}return null}
// The Lab's CSS colour for a tint at a linear opacity (see above): "#RRGGBB@a"
function themeGlassCss(tint,op){var c=themeRgba(tint)||[0,0,0,1],lt=themeLum(c),dark=lt<0.18,lu=dark?1:0,lc=op*lt+(1-op)*lu,st=themeGamma(lt),sc=themeGamma(lc),su=dark?255:0,
    a=su===st?1:(su-sc)/(su-st);return String(tint).slice(0,7)+"@"+(Math.round(Math.max(0,Math.min(1,a))*1000)/1000)}
// The glass a style draws in a mode now: its tint, its opacity (the cell of the Theme using it, else its own), the CSS colour, Bright light's
/* round L-AT1 (ST-84/88): a glass role's own alpha (panel, sheet, stack: the tint's "#RRGGBB@a" in the style's mode set), null when it has none (Balloons) */
function themeGlassRoleOwn(style,mode,role){var s=themeStyle(style),n=0;while(s&&n++<8){var t=themeModeSet(s,mode),x=t&&(t.colours||[]).filter(function(q){return q.name==="--ts-glass-"+role})[0],m=x&&/@([0-9.]+)$/.exec(String(x.value));if(m)return+m[1];s=s.base&&themeStyle(s.base)}return null}
// A role's alpha now: the cell of the Theme using the style (D.app.theme.glass<Role>), else the style's own
function themeGlassRoleAt(style,mode,role){var own=themeGlassRoleOwn(style,mode,role);if(own==null)return null;var th=Object.keys(D.app.themes).filter(function(k){return D.app.themes[k]===style})[0],v=th&&typeof pv==="function"?pv("D.app.theme.glass"+role.charAt(0).toUpperCase()+role.slice(1),{theme:th,mode:mode}):"";return v!==""&&v!=null&&!isNaN(+v)?+v:own}
function themeGlassAt(style,mode){var own=themeGlassOwn(style,mode),tint=themeGlassTint(style,mode);if(own==null||!tint)return null;
  var th=Object.keys(D.app.themes).filter(function(k){return D.app.themes[k]===style})[0],op=own;
  if(th&&typeof pv==="function"){var v=pv("D.app.theme.glassOpacity",{theme:th,mode:mode});if(v!==""&&v!=null&&!isNaN(+v))op=+v}
  return{tint:tint,op:op,own:own,css:themeGlassCss(tint,op),bright:themeGlassCss(tint,Math.max(op,THEME_GLASS_BRIGHT))}}
// The token set of `mode` in the theme or in a knob option
function themeModeSet(o,mode){var m=(o.modes||[]).filter(function(x){return x.key===mode})[0];return m&&m.tokens}
// "#RRGGBB" / "#RRGGBB@a" -> [r, g, b, a]
function themeRgba(v){var m=/^#([0-9A-Fa-f]{6})(?:@([0-9.]+))?$/.exec(String(v).trim());if(!m)return null;var n=parseInt(m[1],16);return[n>>16&255,n>>8&255,n&255,m[2]===undefined?1:+m[2]]}
// A channel 0-255 to linear light, and back
function themeLin(c){c/=255;return c<=0.04045?c/12.92:Math.pow((c+0.055)/1.055,2.4)}
function themeGamma(l){var c=l<=0.0031308?l*12.92:1.055*Math.pow(l,1/2.4)-0.055;return Math.round(Math.max(0,Math.min(1,c))*255)}
// WCAG relative luminance of an opaque colour
function themeLum(c){return 0.2126*themeLin(c[0])+0.7152*themeLin(c[1])+0.0722*themeLin(c[2])}
// `top` (with its alpha) over an opaque `under`, blended in LINEAR light as the project renders (ThemeContrastTests.LinearOver)
function themeOver(top,under){var a=top[3];return[0,1,2].map(function(i){return themeGamma(themeLin(under[i])*(1-a)+themeLin(top[i])*a)}).concat(1)}
// The contrast ratio of a text colour on its ground, both composed in linear light over `base` (white when absent) first
function themeContrast(fg,bg,base){var b=bg[3]<1?themeOver(bg,base||[255,255,255,1]):bg,f=fg[3]<1?themeOver(fg,b):fg,l1=themeLum(f),l2=themeLum(b);
  return(Math.max(l1,l2)+0.05)/(Math.min(l1,l2)+0.05)}
