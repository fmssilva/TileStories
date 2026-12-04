# Unity follow-up from Lab V7a (aa0187d) · Unity lane only
**Now** (after M3c; EditMode is red until these land):
1. `Services/Editor/Design/DesignRows.cs`: delete `[EditorRow("app.design-system.looks.block-cards")]` (~:110) and `[EditorRow("app.design-system.looks.glass")]` (~:120), plus the `KnobOf` "cards" → "Block cards" mapping (~:53). Motion level keeps `app.design-system.looks.motion-level`.
2. EditorRowDrawersTests:
   - `:108` "Looks" → "Tokens".
   - `:138` and `:182`: Motion level is now `Node("1.2.9").RowsOf("ap:fxdef")`; glass and block-cards are gone.
   - `:200-202`: the start rows are now in 1.1's group `app.profiles.the-visitor-s-defaults`, part `ap:defaults`, with the same fields. Add `"ap:defaults"` and `"ap:fxdef"` to `OpenParts` (`:29`).
   - `:319-358`: `ap:surf` and the row `app.design-system.primitives.surfaces` moved from 1.2.3 to 1.2.10.
3. EditorShownRuleTests:49: drop "1.2.2" (the number is retired).
4. ProfilesEditorTests:147-148: `the-visitor-s-defaults.style-mode` is retired; assert the two start rows instead (Family "row").
5. ScopeBarTests:187/236/271/310: knob rows in `Node("1.2.1").RowsOf("ap:look")` (Motion level moved to 1.2.9 `ap:fxdef`; glass and cards are gone).
6. DesignSystemEditorTabTests:24 IndexParts: add "ap:fxdef".

**With the Unity design-system block (V7 port):**
7. ThemeAsset / Theme.default.uss:
   - drop the knobs glass and cards;
   - style options become `ThemeAsset.styles` glass/balloons;
   - add the palettes `--ts-pal-*`;
   - On tap material colours → `--ts-mat-balloon*` / `-paper*` / `-wood*` / `-brass*` (gold → `--ts-mat-brass-gold`);
   - remove `--ts-button-glass`, `--ts-chip-glass-media`, `--ts-metal-*`, `--ts-family-*-glass`;
   - regenerate the USS and re-export the ThemeParityTests fixtures.
8. `proj_guides/_6.13_Design_System_Kit/_compile_check/export_lab_theme.js`: read `D.theme.styles` (key, own, shared, modes, type, palette), `D.app.themes`, `themeOwn`, `P.profile.theme` and the `theme:` cell keys.
9. Theme rename: ProfileValues Style → Theme, ThemeController, the index cell value `style-mode` → `theme-mode`.
