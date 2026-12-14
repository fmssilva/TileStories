# U-ST5 · Setting preview (App tab), «Most used», choose the guide · M · skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Settings lead. It adds the live previews (a new App-tab part, SE-42), the «Most used» band (SE-40, **pending dev (b)**) and the mascot picker (SE-43). The page (U-ST4) only gains them in their slots.

Read it whole first. Then read:
- `_ledger.md`, `U-ST4_go.md` (as built);
- the study `#st1c`, points 3 and 4 and «Peças da tab App»;
- `decisions/settings-explore-you.md`: SE-40, 42, 43, 45;
- `decisions/detail-card.md`: DC-64, DC-73, DC-110.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Services --focus Runtime/Ui/Components Runtime/Settings` · `python tools/ctx.py Guide --focus Runtime/Mascot Runtime/Data` · `python tools/ctx.py AppShell --focus Runtime/Settings`.

**Order and gates:** after U-ST4. If the dev refuses (b), skip step 3, the band and its test; nothing else changes. **Cross-domain:** Guide (reads the 7.1 row «Visitor may choose the guide», built by **U-GU7b**, plans/U-GU/; gate: U-GU7b before step 4; the catalogue).

## Look reference (sheets: `screens.json` st-03 top band, st-04 wall preview, st-05, st-06 mascot cards + heard sample, st-09 the kept preview in a result)
- **Most used (st-03; pending dev (b)):** a 2×2 grid of 18 pt-radius cards on surface-2:
  - **Text size** «M»: the sample sentence at the chosen size + a 4-dot stepper with A / A at the ends.
  - **Captions** «On»: a 62 pt video still with the caption on it.
  - **Voice** «Recorded»: the guide's face 44 pt + a wave + ▶.
  - **Light or dark**: two swatches, the chosen one ringed.
  - A tap on a card changes it in place.
- **Wall preview (st-04):** a 112 pt crop of the wall's own photo with the place name pills and the off-screen arrow disc. It follows Names / Arrows live; the «LIVE» tag sits top left.
- **Look (st-05):** Style = two choice cards (Premium «Aa» serif on cream, Playful «Aa!» on the bright gradient; chosen = ring + ✓). Reading = the sample sentence on panel ground + stepper.
- **Guide (st-06):** YOUR GUIDE = a row of choice cards (face 52 pt + name; chosen ring + ✓) + «Shown because this wall lets you choose.» HOW I TALK = a bubble (face + a sentence in the chosen tone + ▶).
- **Reduce motion:** previews still; the wave flat. No print: named.

## Goal
1. **`TsSettingPreview`** (SE-42; `Services/Runtime/Ui/Components/Settings/TsSettingPreview.cs`). Four forms:
   - **sentence:** the text at the profile's size or in the chosen tone;
   - **picture:** a `TsMediaFrame` with an overlay line;
   - **wall:** a crop of the wall photo + name pills + arrow disc;
   - **swatches:** two or more `TsChoice` picture cards.
   It listens to `ProfileService.Changed` / `VisitorChoices.Changed` and redraws on the event, never per frame. It is still under Reduce motion. Every size and colour is a token.
   - Clients:
     - the Most used cards;
     - the Look rows (Style, Text size);
     - Captions (Sound);
     - Names · Arrows · Life (Wall);
     - How I talk + Voice (Guide);
     - search results (a row keeps its preview).
   - **Not** on switches whose effect is obvious (Sounds, Vibration): SE-42.
2. **Row registry hook:** `RowDecl.preview` (U-ST1) picks the form. The view asks the part, so a domain never draws its own preview.
3. **Most used (pending dev (b)):** `settings.most_used[]` (U-ST1 data, ≤ 4). The cards are the same rows' controls (not a copy). Editor 1.3.3 › Settings › Most used (pick ≤ 4, order).
4. **Choose the guide (SE-43):**
   - The cards come from `MascotProfile.Stock`. They are shown only when the stock has **more than one** mascot **and** the wall allows it.
   - Read the wall's switch from guide 7.1 «Visitor may choose the guide», default **Off** (SE-43). Today the code defaults `visitorMayChange` to true: see question 1.
   - The pick saves to the **existing** `ts.guide.mascot` (`MascotProfile.VisitorPickKey`). It does not go in a profile field, which corrects SE-46.
   - All faces come through `MascotProfile.Dress` (no mascot literal: `NoMascotLiteralsTests`).
5. Light or dark = Light · Dark · Auto (SE-45). The page itself repaints on change; no thumbnail in the row.

## What exists
| Piece | State |
|---|---|
| `TsMediaFrame`, `TsChoice`, `TsAvatarButton` | existe: Services/Runtime/Ui/Components (Media, Talk, Buttons) |
| `MascotProfile` (`Stock` = 1 «explorer», `Pick`, `Dress`, `VisitorPickKey` `ts.guide.mascot`, `visitorMayChange` true) | existe: Guide/Runtime/Mascot/MascotProfile.cs:35-57 |
| Block frame (card's block preview) | existe: Card (4.6), but it is the card's frame, not a setting preview |
| A setting preview part | nada encontrado (searched `preview\|sample\|setting` over the App-tab parts) |

## Index change (the Architect applies at the go)
- 1.2.4 + `setting-preview` «Setting preview» (4 forms; clients listed).
- 1.3.3 + «Most used» (pending dev (b)).
- 7.1 «Visitor may choose the guide»: **not here**, U-GU7b's (U-ST5 only reads it).

## Steps
1. `TsSettingPreview` four forms on a specimen host → prints.
2. Wire the clients in the page (st-04, 05, 06, 09).
3. Most used band (st-03), if (b) is accepted.
4. Mascot picker reading U-GU7b's 7.1 row (with a 2-mascot test stock; LivingRoom data only if the Guide lead adds a 2nd mascot). If U-GU7b is not in: the picker stays hidden, named «row → U-GU7b».
5. Walk; tests.

## Tests
- EditMode, new: `TsSettingPreviewTests` (redraws once per `Changed`; Reduce motion = no animation; tokens only).
- PlayMode, new: `SettingsPreviewSceneTests`:
  - Text size L → the sample sentence grows;
  - Names off → the wall preview pills hide;
  - mascot cards hidden with stock 1 or wall Off, shown with stock 2 + On, and the pick saved under `ts.guide.mascot`.
- Kept: `NoMascotLiteralsTests`, `ThemeTokenGuardTests`, `UiKitGuardTests`.
- **Planted break, seen red once:** the picker ignores the wall's switch → `SettingsPreviewSceneTests` red; revert.

## Stop condition
Stop when the sheets st-03..06 and st-09 have no «U-ST5» rows left (each same / not yet → named / pending dev), and the filters are green.

## Report
`round-close` + sheets + diff lists + the preview's client list.

## Open questions (recommendation taken; go on)
1. `visitorMayChange` defaults to true in code; SE-43 says Off. Rec.: Off, read from the wall's 7.1 row; LivingRoom keeps Off unless the Guide lead turns it on.
2. The stock has one mascot. Rec.: the picker stays hidden on every wall today (correct by the rule); the specimen uses a 2-mascot test stock. Adding mascots is the Guide domain's.
