# U-CL · Full kit-use audit (read-only) — brief for each area agent

## Why
The developer (15 Dec 21:40): every page must have a good structure and component hierarchy, and **every component must come straight from the App tab (the kit in `Framework/Services/Runtime/Ui` + the global theme tokens)**. There must be no second version of the same thing. The top bar is one example that proves this does not hold today: pages use different head bars. He is tired of reviewing the same defects again and again. This audit finds **every** place where a page does not use the kit. The fix rounds come after.

## Rules for you
- Read only. Do not edit code, assets or git. Do not open or run Unity. Write only your output file.
- **No shortcuts.** Read every runtime `.cs`, `.uss` and `.uxml` file in your scope in full. Skip `Tests/` and `Editor/` folders. List every file you read at the end; that list proves your coverage.
- **Every claim carries evidence `path:line`.** «OK» counts only with the line that shows the kit use (for example `new TsButton(...)` or `var(--ts-…)`). Never write «looks fine» or «probably».
- Earlier audit `proj_guides/_6.15_Foundation_Review/plans/U-CH/U-CH_audit_15dez.md`: use it as a hint, never as proof. Verify each row yourself.
- The kit catalogue is `TileStories/Assets/Framework/Services/Runtime/Ui/Components/*` (TsButton, TsIconButton, TsChip, TsField, TsSwitch, TsSlider, TsSegmented, TsListRow, TsProgress, TsSheet, TsPanel…, TsTopBar if present, the nav bar, TsText kinds in `Type/`, TsIcon in `Icons/`, Surfaces…). The tokens are `Services/Runtime/Ui/Theme/Generated/Theme.default.uss` (`--ts-*`). Read those first so you know what exists.

## What to check, at every level
1. **Tokens.** Every colour, size, spacing, radius, border, shadow, alpha, font, duration or easing value must be a `var(--ts-…)` theme token (in USS) or read from the theme (in C#). Flag every literal (`#hex`, `rgba(`, `px`, numbers in `style.*`) and every value taken from another domain's private token.
2. **Elements.** Text must use TsText kinds (no local font-size/weight/caps). Icons must use TsIcon / UiIcons (no own Painter2D glyphs, no images used as icons where the kit has one).
3. **Components.** Buttons, icon buttons, chips, fields, switches, sliders, segmented controls, list rows, progress, chevrons, badges, dots, empty states and captions must be the kit class. Flag:
   - a VisualElement or Label styled to look like one;
   - a kit class whose look is overridden by a domain sheet (any domain selector that touches a `.ts-…` kit class or its parts);
   - `.ts-style-*` / `.ts-mode-*` look rules in domain sheets.
4. **Bars.** Top bar or page head, nav bar, panel bar, sub-row, tab or filter bars: which kit part each is, or which local copy it is.
5. **Surfaces.** Panels, sheets, glass, stage, veil, cards, plates, wells: kit surface + kind, or a local copy (own background/border/shadow/radius).
6. **Page skeleton.** For each page or screen in your scope, write its tree: frame → head → content sections → panels → rows → controls. For each node, say what it is built from (kit class, or own element + USS class, with `path:line`). Then say what it **should** be from the kit. If the kit lacks it, write «missing in kit → add to kit first».
7. **Duplicates.** Name every case where the same thing exists in two or more versions, inside your scope or against the kit. Examples: two head bars, two progress lines, two caption styles, a kit chip and a local chip.
8. **C# look code.** Flag every `style.<look property> =` assignment in C# (colour, size, border, opacity…). Layout-only values computed at runtime may stay; say which.

## Output
Write `proj_guides/_6.15_Foundation_Review/plans/U-CL/audit_<area>.md` with these sections:
- **A. Pages and skeletons:** the tree per page, every node with what it uses now → what it should use, plus evidence.
- **B. Findings table:** `id | level (token/element/component/bar/surface/skeleton/dup/C#) | path:line | what is wrong | the kit part it should use (or «missing in kit») | size S/M/L`. Use ids `<AREA>-1…`.
- **C. Duplicates:** each duplicate with every version listed.
- **D. Missing kit parts** your scope needs.
- **E. Counts:** files read, findings per level, the share of nodes that use the kit correctly.
- **F. Files read:** the full list.

End your reply with only the output path, the counts (section E) and your 5 worst findings.
