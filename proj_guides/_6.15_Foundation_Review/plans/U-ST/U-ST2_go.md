# U-ST2 · App tab parts: Open Row (page · expand) and the Settings button + panel · M · skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Settings lead. It builds two App-tab parts. Settings is their first client, but neither is wired to a screen here: U-ST3 and U-ST4 do that. One existing client moves: the card's open row, which must keep identical prints.

Read it whole first. Then read:
- `_ledger.md`, `U-ST1_go.md` (as built: the row registry is not used here);
- `decisions/app-tab.md`: AT-45, AT-48, AT-54 and the AT1 checklist in `design_review/at1_app_tab.html` §C;
- `decisions/settings-explore-you.md`: SE-11, SE-28, SE-29, SE-37;
- `decisions/detail-card.md`: DC-342 (the ceiling).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Services --focus Runtime/Ui/Components Runtime/Rules/Effects Runtime/Ui/Theme` · `python tools/ctx.py Card --focus Runtime/Elements Runtime/Blocks/Navigation`.

**Order and gates:** after U-ST1 and U-AT2: the «chosen» guard, the token guard over every sheet, and the 44 pt floor must be in, because both parts must pass them. Never together with U-MD9b or U-MD6c (both touch the card and item buttons).

## Look reference (the mockup is the skin, never the Lab)
- `screens.json` (this folder): **st-02** (gear motion), **st-12** (an area opens), **st-01** (the panel, as the part's specimen: U-ST3 puts it on the AR screen).
- Run: `python tools/sheet.py proj_guides/_6.15_Foundation_Review/plans/U-ST/screens.json --unity-dir <prints> --out <scratch> --only st-01,st-02,st-12`.
- Details the newest print drops, kept from older ones:
  - st1b_03: the notch points at the gear, and the gear shows pressed (accent fill, panel ring) while open.
  - st1b_02: the panel grows from the gear (transform origin = the gear).
  - st1c_01: «⚙ All settings» = Secondary S with the gear icon in the accent, then a thin line 28 pt, then the ✕ icon button.
- The card's open rows (4.6): before/after prints of a card with an Open Row (painting place, Half and Full, four looks) must be identical.

## Goal
1. **`TsOpenRow`** (AT-48; `Services/Runtime/Ui/Components/Lists/TsOpenRow.cs`).
   - Kinds: **Page** (opens a page, › chevron) and **Expand** (opens its body in place, AT-45 chevron: ⌄ closed, ⌃ open).
   - Looks: plain · nudge · shine (moved from `OpenRowView`).
   - API: `Expanded` (bool) + `Toggled` event; `Body` (a VisualElement it grows).
   - Motion: the body grows under the header with the «grow» role (`EffectRoles.EnterPanel`). With Reduce motion it jumps open.
   - One open at a time is the **host's** rule, not the part's.
   - Clients: `Card/Runtime/Elements/OpenRowView.cs` becomes a thin client (or is removed, with `ComposedBlockView.OpenRow` and `NavContentsBlockView` moved over). The 4.6 rows show «Edit in 1.2.4 ›».
2. **Settings button + panel** (SE-28, SE-37; `Services/Runtime/Ui/Components/Settings/TsSettingsButton.cs` + `TsSettingsPanel.cs`). One part: the ⚙ icon button and its panel.
   - The panel opens **anchored under its button**, with a notch toward it. It enters with the «grow» role from the button; with Reduce motion it just appears.
   - The button shows pressed while the panel is open.
   - Title row: title (words key) · «⚙ All settings» (`TsButton` tonal S, icon gear) · thin line · ✕ (`TsIconButton`). «All settings» raises `AllSettings`. ✕ or a tap outside closes.
   - Body: a host-given `VisualElement`; rows come from the host.
   - Ceiling: the panel's bottom ≤ 60 % of the screen (SE-28). Past it the body scrolls; never grow over.
   - Every size and colour is a token (the token guard); no literals.

## What exists
| Piece | State |
|---|---|
| `OpenRowView` (card element, plain/nudge/shine, no expand) | existe: Card/Runtime/Elements/OpenRowView.cs:14 (clients `ComposedBlockView`, `NavContentsBlockView`) |
| `TsListRow`, `TsButton` (tonal, s, icon), `TsIconButton`, `TsPanel`, `TsPanelBar`, `TsSheet` | existe: Services/Runtime/Ui/Components |
| «grow» preset on `enter_panel` | existe: Services/Runtime/Rules/Effects/EffectLibraryDefaults.cs:66,153 |
| `TsOpenRow`, a settings button/panel, an anchored-to-a-button panel | nada encontrado (searched `TsOpenRow\|SettingsButton\|PageSettingsSheet\|Anchored`) |
| `UiEffects.OpenFromOrigin/CloseToOrigin` | existe (Services.Ui): use for the grow-from-the-gear |

## Index change (the Architect applies at the go)
- 1.2.4 + `open-row` «Open Row» (kinds Page · Expand; looks; chevron), built by this block.
- 1.2.4 + `settings-button` «Settings button + panel» (anchor, notch, title row with «⚙ All settings», ceiling 60 %).
- 4.6 Open Row → «Edit in 1.2.4 ›».

## Steps
1. `TsOpenRow` (both kinds) + move the card's clients → card before/after prints.
2. `TsSettingsButton` + `TsSettingsPanel` on a test host → specimen prints (st-01 form, st-02 three frames).
3. Editor rows (dark skin) for 1.2.4's two nodes, each with its demo.
4. Tests.

## Tests (feature tier)
- EditMode, new:
  - `TsOpenRowTests`: kind/look classes; toggle raises `Toggled`; Reduce motion = no animation.
  - `TsSettingsPanelTests`: bottom ≤ 60 % on 390×844 and on a short screen; `AllSettings` and close events.
- PlayMode, changed: the card scene tests that hold an Open Row (`PoiCardPaintingSceneTests`) stay green.
- PlayMode, new: `SettingsButtonSceneTests` (tap the gear → panel under it, pressed; tap outside → closed; anchor x within 8 pt of the gear's centre).
- Kept: `UiKitGuardTests`, `ThemeTokenGuardTests`, `GlassRoleGuardTests`, `MotionRoleGuardTests`, the «chosen» guard (U-AT2).
- **Planted break, seen red once:** the panel ignores the ceiling (grows to its content) → `TsSettingsPanelTests` red on the short screen; revert.

## Stop condition
Stop when the sheets for st-01 (specimen), st-02 and st-12 have filled diff lists, the card before/after prints are identical, and the filters are green. If a card client needs a look change to move → stop and report (never adapt the card's look here).

## Report
`round-close` + sheets + diff lists + card before/after pairs.

## Open questions (recommendation taken; go on)
1. `OpenRowView`: keep it as a thin client or remove it? Rec.: remove, if both card clients take `TsOpenRow` with no look change; else a thin client, named.
2. The panel on a tablet or landscape: no print. Rec.: the same anchor, with width = min(screen − 16, 420 pt), named «no print».
