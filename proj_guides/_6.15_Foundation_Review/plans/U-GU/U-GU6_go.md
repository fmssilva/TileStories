# U-GU6 · The Minis: one order (DC-367 A), ‹ folds into the Guide button, ↺10 s with the guide's voice · M · skin + small engine (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Guide lead from GU1b §5 and GU1c. Three Mini faces, one order; the folded Guide panel gets MD-531's exits; the card Mini gets ↺10 s. No new Mini: `TsMini` + its faces and the folded `GuidePanelView` as built.

Read it whole first. Then read: `_ledger.md` (look table: **the Minis follow A, never the B prints**), `../U-DC/_README.md`; `decisions/detail-card.md` DC-76, DC-83, DC-85, DC-310, DC-357, DC-364, DC-367 (with its GU1c sub-line; option **A** chosen: «o ↺10 s faz parte do botão do Guia; o Azu antes do par ‹ ⌃»); `media.md` MD-483 (Chevron Primary · Secondary), MD-501, MD-508, MD-531, MD-532, MD-533, MD-566, MD-569; `wall-panel.md` WP-17, WP-18, WP-20, WP-22, WP-108, WP-123; `dc3_visitar_lugar.html` › `#gu1b` §5.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Guide --focus Runtime/Tour/Screen Runtime/Ask Runtime/Rules/Tour Runtime/Rules/Ask Runtime/Mascot/Screen` · `python tools/ctx.py Services --focus Runtime/Ui/Components/Mini Runtime/Ui/Components/Buttons Runtime/Ui/Components/Page` · `python tools/ctx.py Card --focus Runtime/Audio/Screen` · `python tools/ctx.py AppShell --focus Runtime/Main`

**Order and gates:** after U-MD9b part 2 (the item bar's commands settle; this block touches the item bar's Guide button for the fold). Before U-GU5 (the chat snaps into this Mini). One Unity owner. **Cross-domain: Média** (`CardMiniFace` is the face md-24 uses on Média pages; the Média lead is told; md-24 itself must not change: «unchanged» means md-24 **as after U-MD9b p1**, whose media ❚❚ on `CardMiniFace` wears the Checked form, MD-607: accent ring + ✓ badge, replacing the Strong stand-in at `CardMiniFace.cs:191`).

## Look reference (`screens_gu.json`; ×2)
- **gu-11** `dc3/gu1c_11b_minis_optA.jpg` (binding; the captions say «Option A»: it is the chosen one):
  - Guide Mini (the folded panel): eyebrow «SHOWING YOU» / «ANSWERING YOU» + the sentence (2 lines) · ↺10 · **Azu S + ❚❚** · ‹ (Secondary) · ⌃ (Primary, 44 pt, raised). No ✕ (MD-531). Was: Azu M at the left (gu1_10b, dc-06).
  - Visit Mini (`GuideMiniFace`): ✕ (asks «Stop the visit?», WP-20/24) · «The Ribeira Palace» + «Step 3 of 10» · ↺10 · Azu S + ❚❚ (ring = progress) · ‹ · ⌃.
  - Card Mini while the guide talks (`CardMiniFace`): ✕ · photo + name + line · **↺10 (new, DC-364)** · Azu S + ❚❚ · ⌃.
  - md-24 (Média Mini, guide quiet): ✕ · cover + title + «2 of 3 · 1:28» · media ❚❚ · Azu S + ▶ · ⌃ — **unchanged as after U-MD9b p1** (the media ❚❚ in the Checked form, MD-607; no ↺10: the guide is quiet).
- **gu-10b** `dc3/gu1c_10b_mini_show_optA.jpg`: the Guide Mini in place of the bar on the AR screen (WP-17), corners on the wall (`dc3/gu1_10b_shown_on_wall.jpg`).
- **md20-fold** `md2_media/md20_mini_fold.jpg`: after ‹ the Mini is gone and the Guide button (item bar's first place, MD-499) wears the voice: progress ring + ❚❚ badge; on the AR screen the bar's ✦ does the same (MD-531: «o Azu continua a falar no botão: ondas + aro», DC-57).
- Also read: `domains/detail-card/screens/dc-06-mini.jpg` (the Mini as built; the order changes), `md2_media/md20_mini_a.jpg`, `md20_mini_b.jpg`, `md20_mini_c.jpg` (MD-531 exits studied).
- Not binding for the order: `gu1b_10b_mini_show.jpg`, `gu1b_11_three_minis.jpg` (B, rejected).

## Goal
1. **One order** (DC-367 A) in every face: `[✕] [thumbnail] words · ↺10 · Azu S · [‹] · ⌃`; ✕ and the thumbnail stay left; ↺10 sits beside the Azu (A: «faz parte do botão do Guia»); ‹ ⌃ are the pair at the right end (MD-531). Media playing with the guide quiet keeps md-24 (media ❚❚ in ↺10's place).
2. **Guide Mini** = `GuidePanelView` place Mini, `Collapsed` (existe: head alone, the sentence, `Up`): the head's Avatar moves from the left to the right group as Avatar **S** (DC-357), ↺10 joins (`TsIconButton("back10")`, the same as `GuideMiniFace`'s `mini-back10`: seek −10 s of the guide's voice), ‹ new (Chevron Secondary), `Up` becomes the Chevron **Primary** ⌃ (MD-531, MD-483).
3. **‹ folds** (MD-531, MD-533): new moment `GuideShowRule.Fold` (Mini → closed with the voice going on); the button that opened the panel (the bar's ✦ on the AR screen; the card/item bar's Guide item) shows the voice (ring + waves, ❚❚ badge = a tap pauses, DC-76/83); a tap on it = the panel grows again (DC-43); a new show opens the Mini again (`GuideShowRule.Show`); the guide ending → the button back to CTA. The gold corners stay until the show ends.
4. **Visit Mini** (`GuideMiniFace`, existe: name, Step n of m, `mini-back10`, `GuideCapsule` = Avatar S with the progress ring, Stop): reorder to A; add ‹ (fold into the Guide button with the visit going on: the button's ring = the visit's progress, MD-532/WP-23) and ⌃ (opens the Guide panel, MD-532). Check `TsMini`'s slots (`Controls`, `End`, `OpenButton`) carry the order without a second layout; if `TsMini` needs a trailing slot pair, add it once in Services.Ui.
5. **Card Mini** (`CardMiniFace`, Card/Audio/Screen, existe): ↺10 shown only while the guide's voice plays (DC-364: the guide speaking over the card's media/audio, `GuideMiniRule` or the guide's voice state — find the one reader, `GuideVoiceService`); never when the media plays alone (md-24). Card never references Guide: the host (AppShell) hands the face a `Func<bool> GuideTalking` and the seek action.
6. One Mini at a time (MD-508, WP-18) and its place (WP-17 the bar's place on the AR screen; DC-310/MD-569 above the bar on pages): unchanged; check in the prints.

## What exists
| Piece | State |
|---|---|
| `TsMini` (`Controls`, `CloseButton`, `OpenButton`, `End`, `Pop`, `Up` above) + `IMiniFace` | existe: Services/Runtime/Ui/Components/Mini |
| `GuideMiniFace` (back10 `mini-back10`, `GuideCapsule`, Stop) | existe: Guide/Runtime/Tour/Screen |
| `GuideCapsule : TsAvatarButton` (S in the Mini, M in the strip) | existe: Guide/Runtime/Mascot/Screen |
| `CardMiniFace` | existe: Card/Runtime/Audio/Screen; back10 nada encontrado |
| `GuidePanelView` Mini place, `Collapsed`, `Up` | existe; ‹ nada encontrado |
| `GuideShowRule` (Show, Stay) | existe: Guide/Runtime/Rules/Ask; `Fold` nada encontrado |
| Chevron Primary · Secondary (MD-483) | check AT1 / U-AT2 (owner: App tab); use it, never draw a chevron locally |
| `TsItemBar.Guide` (Avatar button, item bar's first place) | existe: Services/Runtime/Ui/Components/Page |

## Decisions (tick)
- [ ] DC-367 A (the order), DC-357 (Avatar S, one Mini), DC-364 (↺10 rule), DC-76/83 (badge), DC-85 (folded panel), DC-310, MD-483, MD-508, MD-531, MD-532, MD-533, MD-569, WP-17, WP-18, WP-20, WP-22, WP-108, WP-123.
- [ ] DC-349's strip merge (`GuideCardStrip` → `GuideMiniFace`): **not here** (U-GU9, the developer's OK).

## Steps
0. Inventory + IDs + duplication audit (chevrons, back10 buttons: one `TsIconButton("back10")` pattern) → plan gate.
1. `GuideShowRule.Fold` + its EditMode tests.
2. Guide Mini (folded panel) order, ↺10, ‹, ⌃ Primary; the fold into the button (AR ✦, card bar, item bar).
3. Visit Mini order + ‹ ⌃.
4. Card Mini ↺10 with the guide's voice.
5. Visual walk: sheet gu-11 (crop the four Minis from your prints into the same sheet order), gu-10b, md20-fold, md-24 (unchanged, before/after); diff lists.
6. Tests.

## Tests
- EditMode: `GuideShowRuleTests` (Fold: Mini → closed, voice on; a new show reopens), `MiniRuleTests` (kept), `GuideMiniRuleTests` (kept).
- PlayMode: `MiniSceneTests` (order of the four faces by `worldBound.x`: Azu left of ‹ left of ⌃; card Mini ↺10 only with the guide talking; md-24 face unchanged), `GuideShowSceneTests` (‹ folds into the button, the button's ring shows, a tap reopens), `GuideTourSceneTests` (visit Mini ‹ keeps the visit playing), `CardFlowSceneTests` (kept; note its old red `TheGuideOnTheCard_StripAndOptions` is the test review's, not this block's).
- **Planted break, seen red once:** the card Mini shows ↺10 with the guide quiet → `MiniSceneTests` red.

## Stop condition
The four Minis match gu-11 A element by element (diff lists), md-24 as U-MD9b p1 left it (Checked ❚❚, MD-607), filters green. A change to md-24's look → stop, report.

## Open questions (rec. taken)
1. The Guide Mini's Avatar: S (rec., DC-357 «Botão avatar S no lugar da cápsula», the same in all Minis) vs M as built.
2. ↺10 on the Guide Mini when the guide shows without speaking (a silent show): hidden (rec., DC-364 «sempre que a voz do Guia toca»).
