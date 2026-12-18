# U-MD6c · The item page, look pass: the panel's words and order on md-04, md-06, md-17 · S · skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Média lead after the U-MD12c review (32f25aa). It carries the item-page gaps that U-MD12c's sheets show and that MD-676 sends to «the item page's look round»: md-06 and md-17 panel words, plus md-04's panel order that MD-631 asked for and that is still not met. **Refreshed 14 Dec (MD-L6) after U-MD4b p1 (8833ed2):** the md-17 CTA now lands on a built gallery (the card's `PageSlot`, MD-677); order and gates updated. It is panel words, type and order only: never a piece in `Media/Runtime/Page/Pieces`, `Media/Runtime/Preview` or `Media/Runtime/Rules/Preview`.

Read it whole first. Then read:
- `U-MD6b_go.md` (the item page as built), `U-MD12_go.md` part 3 (what U-MD12c did on md-04/md-06/md-17);
- U-MD12c's sheets: `md-04.jpg`, `md-06.jpg`, `md-17.jpg` in the Architect's scratchpad `u_md12c_sheets/` (ask for the path if moved);
- `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-674..676.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Media --focus Runtime/Page Runtime/Words Runtime/Rules` · `python tools/ctx.py AppShell --focus Runtime` (only `AppMediaHost.cs` and the path).

**Order and gates:** after U-MD4b p1b (one Unity owner); never together with U-MD9b part 1 (both touch the item page's buttons), U-MD5b or U-AT2. Gate U-AT3 (MD-L7): runs after it; the credit's ⓘ, the invite card and the CTAs use the **App-tab default (U-AT3)**, never a local style. Soft gate U-MD9b part 1: «Turn with the phone» Checked (md-06) is its; until it runs, the diff list says «not yet → U-MD9b p1».

## Look reference (`tools/sheet.py --only <id>`; ×2; the mockup is the skin, never the Lab)
- **md-04** (`proj_guides/domains/media/screens/md-04-item-audio.jpg`): the panel at rest shows its first line «Audio · 1580s · 3:11» fully, then «TRANSCRIPT · CHAPTER 2», the chapter title, the transcript (the lit line in its band), the «MAKE IT YOURS» invite card (picture · overline · «Stickers, words, or you in the picture» · the Compose disc), the credit line «ⓘ Read by Ana Lima · TileStories · How we know ›».
- **md-06** (`…/md-06-item-360.jpg`): the panel = «360° · c. 1700» · «UPPER FLOOR · 1 OF 5» · the heading **«The tiled room»** (title face) · ① inline at the start of the caption's first line, the text wrapping under ① (not a hanging column) · «ⓘ Reconstruction · TileStories, 2026 · How we know ›». «Turn with the phone» Checked.
- **md-17** (`…/md-17-not-found.jpg`): head = the missing target's name «The palace in 3D» + the path it came from («…al procession › 2 · The Torreão»); panel = «✦ COMING SOON» · «The palace in 3D is still on its way» · «This model isn't on this wall yet. Meanwhile, the Ribeira Palace has 11 more things to see.» · «See the palace's 11» (main) · «‹ Back» (tonal) · «ⓘ The link came from The royal procession · 2».
- Looks: md-04 `ly_is_audio_pl/pd/yl/yd`, md-06 `ly_is_pano_pl/pd/yl/yd` (`proj_guides/_4.2_TileStories_Lab/design_review/md2_media/`); md-17 none (build from the lines, mark «no print»).

## What U-MD12c's sheets show (the gaps this round closes)
| Screen | Mockup | Unity (32f25aa) | Here |
|---|---|---|---|
| md-04 | first line «Audio · 1580s · 3:11» in view at rest (MD-631) | the panel opens scrolled: the first line is cut at the top | fix: the panel's rest scroll = 0, first line whole |
| md-04 | «MAKE IT YOURS» invite card after the transcript (MD-118) | absent | show it when `InviteBlocksRule` gives it (Compose = Coming soon state, MD-489); if the rule gives nothing for this record, name why |
| md-04 | credit «ⓘ Read by … · How we know ›» at the foot | not in the print (below the fold?) | print the panel scrolled to its foot; the credit there with ⓘ and «How we know ›» |
| md-06 | panel heading «The tiled room» | absent | the panel's title line (as md-04's chapter title) |
| md-06 | ① inline in the caption's first line | ① in its own column, text indented | inline chip, text wraps under it |
| md-06 | credit with ⓘ + «· How we know ›» | plain «Reconstruction · TileStories, 2026», no ⓘ, no link | the same credit line as md-04 (one piece) |
| md-06 | no «ON ITS TILES» invite | «ON ITS TILES · Lay it where it was painted» shown | question 2 |
| md-17 | head title = the target's name «The palace in 3D» | the record id «m_palace_3d» | never an id: the name the link gave (its label), else «<kind word> · not on this wall yet» words; MD-676 |
| md-17 | «<name> is still on its way» · «This model isn't on this wall yet…» | «m_palace_3d is still on its way» · «It isn't on this wall yet…» | the name as above; the kind word from the link's target kind («This model», «This video»…) |
| md-17 | «See the palace's 11» | «See all 10» | the CTA uses `short_name` when set (MD-605; the field and its row exist, MD-672: `places.a-poi.identity.short-name`); the LivingRoom painting place gets a draft `short_name` «the palace» / «o palácio» (it has none) so the print can match; count = the set's count (it grew with 8833ed2's `m_painting_*` records: data difference named). The tap lands on the gallery in the card (`MediaGalleryMount`, MD-677: ⌄ head, compact strip); the item page closes; walk item |
| md-17 | «ⓘ The link came from The royal procession · 2» | «The link came from The royal procession» (no ⓘ, no step) | ⓘ + the source's step number («· 2») when the link came from a story step or a numbered place (MD-676) |
| md-17 | the head's path line | none | the router's line for a page opened by a link (U-AP1, NB-73); if the router does not push one for this way in, name it «not yet → AppShell» and do not build a path here |

## Decisions (verbatim in `media.md`; tick each: applied / later block / [!])
- [ ] MD-118, MD-281, MD-485, MD-488, MD-489, MD-490, MD-554, MD-605, MD-631, MD-672, MD-676, MD-677 (copy each from `media.md` when you start).
- [ ] MD-607 (Checked form) · U-MD9b part 1's; here only the diff list.

## What exists
| Piece | State |
|---|---|
| `MediaItemPanel` (first line, transcript, About, credit), `TimeRows`, `MediaPageTokens.uss` | existe: Media/Runtime/Page (U-MD6b, U-MD7c, U-MD12 p2/p3) |
| `ComingSoonPiece`, `MediaMissing`, `md_soon_*` words, `md_soon_see_all` | existe: Media/Runtime/Page/Pieces (read only: the words and the panel are outside it), Media/Runtime/Words |
| `InviteBlocksRule` | existe: Media/Runtime/Rules |
| `POIData.short_name` + 3.3.1 row (MD-672) | existe (U-MD12 p2) |
| `MediaGalleryPage` in the card's `PageSlot` (`MediaGalleryMount`), the `SeeAll` landing | existe: Media/Runtime/Page, AppShell/Runtime/AppMediaHost.cs (8833ed2): read only here |
| The kind words for the md-17 sentence (`md_kind_*`), the cube glyph `model3d` | existe: Media.words.json, UiIcons.cs (8833ed2); the sentence uses the word, no glyph |

## Steps
1. md-04 panel rest position + invite + credit → sheet.
2. md-06 heading, inline ①, credit line → sheet.
3. md-17 name, kind word, `short_name` CTA (draft data on painting), «· 2», ⓘ → sheet; the CTA tap lands on the gallery in the card (print).
4. Walk; tests.

## Tests
- PlayMode, changed: `MediaItemPageSceneTests` (md-06 heading present; md-17 title never equals a record id; CTA with/without `short_name`), `MediaItemTimeSceneTests` (md-04 first line fully in view at rest).
- EditMode, kept: `RulePurityTests`, `LiteralGuardSpecTests`, `UiKitGuardTests`.
- **Planted break, seen red once:** the md-17 title falls back to the id → `MediaItemPageSceneTests` red.

## Stop condition
Stop and report when the three sheets have filled diff lists, every row of the table above is same / decided / named, and the filters are green. A fix that needs a file under `Pieces`, `Preview` or `Rules/Preview` → stop, report.

## Report
`round-close` + the three sheets + diff lists + the before/after of each table row.

## Open questions (recommendation taken; go on)
1. md-17's name when the target does not exist: the link's label (rec.; the story step that links it names it) vs the kind word only.
2. md-06 shows no «ON ITS TILES» invite; Unity shows it (MD-118 invites are automatic, the author can hide them). Rec.: keep it (a decided line; the print is an older capture), the diff list says «decided: MD-118»; the Architect may hide it on this record instead.
3. MD-676 says «short_name em vez do id» for md-17: read here as two fixes (the title = the target's name, never the id; the CTA = the place's `short_name`). Correct if you meant otherwise.
