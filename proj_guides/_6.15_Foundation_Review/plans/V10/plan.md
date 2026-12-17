# V10 · Guide + panels: 3 colours, Playful navy + gold, the Guide chat · plan sheet
Worker, 17 Dec · round §9 «V10» (122f8e6) · study only (no Unity, no Lab src, nothing committed) · plan gate: waits for the go.

## 1. Base (what exists)
- **Decided glass = V8** (AT-240/241, in Unity b659079): per look rim, drop, faces, glints. Face alphas today: Premium light .72 (nested .90, bar .62, disc .80) · Premium dark .74 (.80/.70/.72) · Playful light = Premium light + hand line · Playful dark .78 (.82/.76/.80).
  ![V8 decided](img/v8_final_DECIDED.jpg)
- **Decided Guide AI + CTA = V9 A** (AT-242): Guide panel = the V8 panel of its look, frosted face over the moving gold lights, comet on the rim (Playful: on the hand line); CTA = the V8 rim turned gold + short warm glow. Colours AT-221/228.
  ![V9 A decided](img/v9_rec_DECIDED.jpg)
  ![V9 A motion, Playful dark](img/v9_motion_yd.jpg)
- **Mockup base to reuse:** `design_review/at1/v9/v9_mock.html` (wall, phone, V8 CSS ×4 looks, Live panel, comet, hand painter, `notext` capture for contrast). On the go it is copied to `at1/v10/v10_mock.html`; V9 stays untouched. Lab is not the base (rule 7).
- **Decided Guide chat** (newest first): `gu1b_10_chat.jpg` (14 Dec, DC-362/365: the reference over the wall; head DC-313, «You're looking at», scroll fade, pills, ask bar) + strip `gu1b_10s` (grab/snap to Mini, DC-362/363); 4 looks `dc-04-chat.jpg` (10 Dec, LY2 s04, canonical screen; card chat). Unity print `TestEvidence/U-DC27/dc-04-chat.png` (before V8).
  ![chat over the wall, decided](img/gu1b_10_chat.jpg)
  ![chat 4 looks, canonical](img/dc-04-chat.jpg)
  ![grab / snap strip](img/gu1b_10s_chat_snap_strip.jpg)
- **The 2 new references** (stock, private): navy ribbon with gold edges + one warm flare; navy layered waves with thin gold lines + sparkles where they cross.
  ![ref wave](img/gold_light_wave_over_navy.png) ![ref lines](img/gold_lines_on_navy_waves.png)

## 2. Feature search
**Queries:** all `decisions/*.md` for chat|bubble|bolha|mensag|message|answer|resposta|conversa|thread|ask bar|pergunt (live and struck lines); `app-tab.md` AT-01..242 read for gold|glass|alpha|transpar|navy|Playful dark; `styles.md` ST-07/30/32; `layouts.md` LY2-17..41; `detail-card.md` DC-41..367; `git log --all -i --grep` chat|bubble|conversa (15 commits by subject: 89854f1 U-DC9 TsBubble Mine/Note/Picture, 0edb178/aabb203 U-DC13 flat messages, 392eeb5 U-DC14 read-along on the bubble, 210b6ba GU1b, 8957832 U-GU go-plans, 1964679 K3b Bubble wears TsSurface); Refresh §10; `__mixed_TODOs.md`, `___todo.md` (no open chat item); `EDITOR_INDEX.md` 1.2.4 bubble, 1.2.7, 1.2.10 Aurora; code `TsBubble`, `Talk.uss`, `GuideThread`, `GuidePanelView`, `TsLight`, `CometRule`, `TsVolume`, `TsGlint`, glass tokens (`Surfaces.uss`, `GlassRows.cs`).

**Timeline (oldest → newest; newest wins, older details kept unless dropped):**
| Date | ID / print | Kept detail |
|---|---|---|
| 05 Dec | ST-07/30/32 | Aurora/Nuvem on guide panels; ST-32 (dark opaque, no Aurora) lost to AT-231 (V9 q1) |
| 09 Dec | DC-41, DC-58, DC-68, DC-77, DC-81/90, DC-93 | chat lives in the Guide panel; ask bar = the kit search box «…or ask me anything and we'll chat», mic inside, ↑ paper-plane send, 1-3 lines |
| 09 Dec | DC-100/102/163 | ask bar raised, near white, lifted (Premium) |
| 10 Dec | LY2-18/23/25 | Playful chat «Leve»: only the panel has the line; messages full faces, no stroke, no hard shadow; 14 pt between messages; suggestions never look like messages |
| 10 Dec | LY2-28/33 | guide panel ground the same lights in both styles; only the contour changes |
| 10 Dec | LY2-29/34/36 | **dev: «mensagens lisas sem linhas OK»**; suggested asks + ask bar MORE marked (raised: lighter face, light on top, elevation-2 shadow), same plane, no clipped shadow |
| 10 Dec | DC-132, DC-135 | last 6 lines shown, 40 kept; TsBubble Mine / Note / Picture |
| 10 Dec | DC-150..155 | Live state on every Guide panel (chat too): comet, lights, states (think = 2 comets 2.4 s, speak = glow follows voice), Reduce motion, live veil |
| 10 Dec | **DC-288** | messages flat in both styles: full face, no outline, no lip, no hand line; visitor = accent, Azu = `--ts-surface-2`, note = `--ts-field-raised` |
| 10 Dec | DC-199/236/264 | read-along lights only the Azu bubble while the chat is open (gold head/tail) |
| 11 Dec | DC-291, DC-313 | head «Answering you…» + «Azu, your guide» + ❚❚; «You're reading» once; «TRY ASKING» only on the card at rest; caps for TRY ASKING / SHOWING YOU; an asked question never comes back |
| 14 Dec | AT-67 | no hand line on chat bubbles |
| 14 Dec | DC-337/342/348 | AR first: chat in the same panel, top ≥ 40 % of the screen (338 pt on 844); «Show me on the wall» pill |
| 14 Dec | DC-356/362/363/365 | messages scroll under the head with a fade; TsSheet grab; snap to the Mini; ⌄ → Mini; Live comet on every Guide panel; reference = gu1b |
| 16 Dec | AT-213, AT-222 | glass over page content firm ~92 %; one glass ladder, plate = panel |
| 17 Dec | AT-217 | gold = CTA + AI Guide only (Guide pieces list) |
| 17 Dec | AT-218 → AT-221 | Playful dark = navy everywhere, gold only on CTA/Guide; Guide panel navy → warm gold |
| 17 Dec | AT-227 | dark accents: Premium ivory `#E2D8C6`, Playful sky `#93B5EE` (→ the visitor bubble in the dark looks; dc-04's gold visitor bubble is superseded) |
| 17 Dec | AT-231, AT-233..241 | moving cloud in every look; flat faces, relief from the edges; V8 decided + in Unity |
| 17 Dec | **AT-242** | V9 A decided; next: minimal see-through (3 colours), Playful navy + gold versions, the chat |

**Found, brief missed:** LY2-23/29/34/36 and DC-288 (the developer already chose flat messages + raised actions: that is the recommended bubble, not a new question), DC-313/291 (the decided texts), DC-342/348/362/363 (ceiling, pill, scroll fade, grab), DC-236 (read-along on the bubble), AT-67, AT-227 (visitor bubble ink in the dark looks), AT-213/222 (a firm face already exists over content).

**Prints opened:** `v8_final_DECIDED.jpg`, `v9_rec.jpg`, `v9_motion_yd.jpg`, `gu1b_10_chat.jpg`, `gu1b_10s_chat_snap_strip.jpg`, `dc-04-chat.jpg`, the 2 new refs (+ the 4 V9 refs via the V9 plan).

## 3. Duplication audit (one home each; the mockup copies none into a page)
| Element | Unity owner | Note |
|---|---|---|
| Panel face alpha (the «3 colours» knob) | Theme tokens `--ts-glass-panel/-nested/-bar/-disc` (ThemeAsset, `Surfaces.uss`; Editor `GlassRows.cs`) | one home confirmed; V10 changes values only |
| Moving lights, comet | `Surfaces/Light/TsLight.cs` + `Effects/Comet/CometRule.cs` | one home (DC-217) |
| Chat bubbles | `Components/Talk/TsBubble.cs` + `Talk.uss` (Mine/Note/Picture) | one home confirmed |
| Chat thread + head | `Guide/Runtime/Ask/GuideThread.cs`, `Ask/Screen/GuidePanelView.cs` | one home |
| Raised asks + ask bar | TsChip suggestion + TsField raised (`--ts-field-raised`, DC-286) | one home |
| Navy + gold Playful-dark Guide ground | TsLight colours per look (AT-228) | a wave/lines ground = a new TsLight shape option (only if picked) |

## 4. Components: decided image + 4 dimensions
| Component | Decided print(s) | design | code | Editor | data |
|---|---|---|---|---|---|
| Panels, 3 colours | `v8_final_DECIDED`, `v9_rec_DECIDED` | the V8 panel with a near-solid face: base colour + gold (Guide/CTA only) + a little see-through; rim, drop, glints unchanged | Theme face tokens per look | 1.2.10 Materials › Glass (existing alpha rows) | `--ts-glass-*` values per Theme × Mode |
| Guide panel (Live) | `v9_rec_DECIDED`, `v9_motion_yd` | V9 A as decided; its frost firms with the panels (lights still read) | TsLight, CometRule | 1.2.7 Live, 1.2.10 Aurora/Live light | `--ts-live-*` |
| Playful navy + gold | `v9_rec_DECIDED` (yl/yd), refs | navy panels; gold only in the Guide panel (ribbon edge / wave lines + one flare) and the CTA | TsLight shape option (new, if picked) | 1.2.10 Live light (an option value, if picked) | Playful tokens |
| Guide chat | `gu1b_10_chat`, `dc-04-chat`, `gu1b_10s` | DC-288 flat messages + LY2-34 raised asks/bar, inside the V9 A Live panel; head DC-313; fade under head; pill DC-348 | GuideThread, GuidePanelView, TsBubble | 1.2.4 Components › bubble (read) | none new |

## 5. What the page shows (one page `design_review/at1/v10/v10_mock.html`, sheets `at1/v10/v10_*.jpg`, PT-PT captions)
Built from the V9 mock; phone 390 × 844 for the chat (ceiling DC-342 measurable), 390 × 720 for the panel frame as V9. Playwright, 2×, 1 browser.
1. **Ask 1 · 3 colours.** `v10_3c_light.jpg` / `v10_3c_dark.jpg`: per look, V9 A (today) | **V10 A RECOMENDADO** (faces ≈ .92 light / .94 dark, nested and bar one step under, the frost of the Live panel firmer; rim/drop/glints as V8). Options strip in Premium light + Playful dark: .86 · .92 (rec) · .96 · solid. One line each: what you see of the wall.
2. **Ask 2 · Playful navy + gold.** `v10_yd.jpg`, `v10_yl.jpg`: A rec = V10 A Playful with deeper navy panels and the Guide panel ground = navy ribbon with gold edges + one warm flare drifting along it (ref wave); B = navy layered waves with thin gold lines and sparkles at the crossings (ref lines); C = V9 A colours (control). Playful light: the page stays light, the Guide panel = a navy island with the same gold (A/B), or a cream panel with pale navy waves + gold lines (C). Gold nowhere else (AT-217). Motion strip for A (flare travels, comet on the hand line) + Reduce motion still.
3. **Ask 3 · the Guide chat.** `v10_chat_rec.jpg` ×4 looks: the chat over the wall (gu1b_10 frame) in the V10 A panel: head «Answering you…» + «Azu, your guide» ❚❚ ⌄, «You're looking at · The wall · 3 places in view», messages fading under the head, a visitor question, Azu's answer with the read-along lit, pill «Show me on the wall», a suggestion, the ask bar «…or ask me anything and we'll chat». Bubbles **A RECOMENDADO = DC-288 flat soft faces** (visitor = accent: navy light / ivory Premium dark / sky Playful dark; Azu = the panel's base tone one step lighter, no rim) with the actions raised V8 (LY2-34). Options in Premium light + Playful dark: B = the kit's V8 glass on the bubbles (nested rim); C = Azu's answer without a bubble (text on the panel, ✦ Azu label); D = soft tinted faces with a hairline. Motion strip: question sent → think (2 comets 2.4 s) → answer rises (Effects «Rise») → read-along glides; Reduce motion = no comet, still lights.
4. **Contrast table** on final pixels (V9 `notext` method: worst pixel under each text across the light cycle frames): titles/messages ≥ 7:1 on Guide panels (1.2.10 Aurora row), secondary ≥ 4.5:1, per look and option.
5. Short Editor / code / data lines per pick (§4), the Unity path = token values + TsLight option; no new Editor row unless the navy wave ground is picked.

## 6. ID checklist (planned; the report repeats it with the print)
| ID | What it says | Where · image |
|---|---|---|
| AT-242 | V9 A decided; 3 colours; Playful navy + gold; chat | §5.1-5.3 · `v9_rec_DECIDED` |
| AT-240/241, AT-233..239 | V8 glass decided; flat faces; sizes stay | §5.1 rim/drop/sizes unchanged · `v8_final_DECIDED` |
| AT-217 | gold = CTA + Guide only | every sheet; navy pages without gold lines off the Guide panel |
| AT-218 | navy + that gold ugly | [x] superseded by AT-221 + the dev's AT-242 ask; gold kept on the Guide panel only |
| AT-221, AT-228, AT-231 | Guide colours per look; navy → warm gold; moving cloud, no grain | §5.1-5.2 · `v9_motion_yd` |
| AT-213, AT-222 | firm face ~92 % over content; one ladder, plate = panel | §5.1 (the rec values sit on that ladder; plate = panel) |
| AT-227 | dark accents ivory / sky | §5.3 visitor bubble · `dc-04-chat` (gold visitor bubble superseded) |
| AT-229, AT-223, AT-230 | CTA hand line, control relief | kept as is (V9 A) |
| AT-67 | no hand line on chat bubbles | §5.3 A |
| DC-41, DC-58, DC-68, DC-90, DC-93 | chat in the Guide panel; ask bar text, mic, send | §5.3 · `gu1b_10_chat` |
| DC-100/102/163, DC-286 | ask bar raised | §5.3 |
| DC-132, DC-135 | 6 lines shown; TsBubble Mine/Note/Picture | §5.3 (Mine + Azu shown; Note/Picture N/A in this frame) |
| DC-150..155, DC-161 | Live on the chat panel, states, Reduce motion, veil | §5.3 motion strip (veil N/A: listening not shown) |
| DC-236, DC-264 | read-along lights the Azu bubble | §5.3 |
| DC-288 | flat messages; visitor accent, Azu surface-2 | §5.3 A RECOMENDADO |
| DC-290 | «Tap and I'll show you» underline in gold ink 45 % | §5.1 (V9 frame) |
| DC-291, DC-313 | head words, «You're reading/looking at» once | §5.3 · `gu1b_10_chat` |
| DC-337, DC-342, DC-348 | AR first, 40 % ceiling, «Show me on the wall» | §5.3 (top measured) |
| DC-356, DC-362, DC-363, DC-365 | scroll fade under head, grab, ⌄ → Mini, Live on every Guide panel | §5.3 (grab + fade shown; snap = decided, `gu1b_10s`, not reprinted) |
| LY2-18, LY2-23, LY2-25, LY2-28, LY2-29, LY2-33, LY2-34, LY2-36 | Playful chat «Leve»; flat messages; actions raised, same plane; one light both styles | §5.3 A |
| ST-07, ST-30 | Aurora/Nuvem moving, Reduce motion stops | §5.2-5.3 strips |
| ST-32 | dark opaque, no Aurora | [x] lost to AT-231 (V9 q1) |
| NB-13/18/55/58 | lit ✦ in the bar | kept (V9 frame) |

## 7. Five answers
1. **Replaces / beside:** nothing until the pick; V9 page and V8 tokens untouched. A pick would change only face-alpha tokens (and maybe a TsLight shape option).
2. **Ambiguous:** «3 colours» (q1); whether navy + gold is for the Guide panel only or the whole Playful page (q2); which chat frame (q3).
3. **First seen:** the V10 A sheet beside V9 A per look (the near-solid panels), then the chat.
4. **Not testable:** «better»; real wall/sun legibility (contrast measured instead).
5. **Missing:** no post-V8 Unity print of the chat (U-DC27 is before V8); the mockup stands in.

## 8. Questions (recommendation taken)
- **q1** «3 colours: base, gold, a bit transparent»: the panels read as their base colour, gold only on Guide/CTA, the wall faintly through → **all panels' faces at ≈ .92 (light) / .94 (dark), nested and bar a step under; rim/drop unchanged**; .86/.96/solid as options.
- **q2** Navy + gold in Playful: gold decorating ordinary panels would break AT-217 → **gold only inside the Guide panel ground and the CTA; the rest navy (dark) or light with navy ink (light)**.
- **q3** Chat frame: **the chat over the wall (gu1b_10, AR first DC-337/348)**; the card chat (dc-04) only if the Architect wants it.
- **q4** Visitor bubble in the dark looks: dc-04 shows gold → **accent ivory / sky (AT-217/227)**.
- **q5** Bubbles: the developer asks «flat soft without volume or how?» → **A = flat (DC-288, LY2-29 already his choice)**, glass and no-bubble as options.
