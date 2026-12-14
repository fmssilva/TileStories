# U-GU1 · The Guide's data and pure rules (context panel, include, questions, history, covers) · M · engine (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Guide lead from GU1 → GU1b → GU1c (DC-333..367, all accepted). Engine only: a profile field, a slice's keys, guide.json groups, pure rules with EditMode tests. **No view, no print, no Editor row** (rows = U-GU2). Every later U-GU block draws what this one computes.

Read it whole first. Then read:
- `_ledger.md` (this folder: names, order, cross-domain, open questions) and `../U-DC/_README.md` §1-§2 (the standing rules);
- `decisions/detail-card.md` DC-333..367 (whole), `settings-explore-you.md` SE-16, SE-33, `data-homes.md` DH-07, DH-11;
- `design_review/dc3_visitar_lugar.html` › `#gu1b` «Na estrutura do código» and «Nos dados», `#gu1` the same sections (the GU1 rules).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Guide --focus Runtime/Rules Runtime/Data Runtime/Records`
- `python tools/ctx.py Services --focus Runtime/Records Runtime/Rules/Profile Runtime/Saves`
- `python tools/ctx.py Wall --focus Runtime/Data Runtime/Rules Runtime/WallData` (only `PlaceData.cs`, `ZoneData.cs`, `BlockMediaRule.cs`, `Sections/WallZoneRule.cs`, `WallDataFileMap.cs`, `LodStats.cs`)

**Order and gates:** after U-AT2 (engine guards + nodes by id: the new guide.json groups land once under its guards) and after **U-ST1** (the Settings engine: it builds `VisitorProfile.include`, DC-344/361; this block reads it). One Unity owner. U-GU1 owns `asked` (bool → list); U-ST1 owns `include`; neither edits the other's field.

## Goal
1. **Profile** (`Services/Runtime/Records/VisitorProfile.cs`, existe: `length`, `interests`, `audience`, `asked` bool):
   - `include` (`List<string>`: stories · media · games · questions; empty = all) is **built by U-ST1** — check it is there at step 0; if U-ST1 has not run, stop at the plan gate (the rules below read it).
   - `asked` bool → `List<string>` of the profile questions already asked (`length · interests · audience`); migration on read: `true` → all three, `false`/absent → empty (open question 2 of the ledger). One reader of the old form, logged once. The `ProfileService` round trip keeps both.
2. **History** (DC-347): the visitor slice «guide» (existe: `GuideRegistrations` "guide", prefix `ts.guide.`, precedent `ts.guide.tour_place.<id>` + `TourPlace` JSON) gains `ts.guide.told.<kind>.<id>` → `ToldRecord {depth, interest, at}` (kind `place · zone · block`), written when a place/zone/block was told to its end (the tour host's «place done» moment: find the one writer, `GuideTourHost`). «New visitor» already clears the slice (check); «Show me tips and questions again» clears `told` + `asked` (one method `GuideRegistrations.ClearAsked(store)`, called by the Settings button later, U-GU8).
3. **Cover** (DC-359, DC-366): `POIData.cover` and `ZoneData.cover` (media record id, optional, default ""); `BlockMediaRule.CoverOf(POIData)` = the record's picture when `cover` names one, else `PlacePhoto(place)` (existe); `CoverOf(ZoneData, places)` = its `cover`, else the cover of its most important place (highest `hierarchy_level_key` rank, ties by the zone's own order; open question 4). The media id → file goes through the one media reader (`MediaFile` / `CardMediaLibrary`, find which one `PlacePhoto`'s callers use), never a second path.
4. **guide.json** (wall file, DH-07; `Guide/Runtime/Data/GuideDocument.cs` + one line per group in `Wall/Runtime/WallData/WallDataFileMap.cs`, the README's rule):
   - `ask.context_panel {on = true, actions_shown = 3, rows_shown = 3, lists = "one"}` (DC-350, DC-360, DC-366; `lists`: `one · two`);
   - `guidance {page_question = true}` (DC-346) — new group `guidance`;
   - `ladder {profile_asks = [length, interests, audience]}` (DC-345) — new group `ladder`;
   - **no `panel.world_max`** (open question 1): the ceiling's one home is `AppShellSettings.main.guidePanel` (existe `{place, h = 46}`) + new `top_min = 40` (percent of the screen height the panel's top never rises above; DC-342). This block adds the field and its default only; U-GU3 reads it.
5. **Pure rules** (each one file, EditMode tests, `RulePurityTests` green):
   - `ContextActionsRule.Of(AskContext ctx, ContextFacts f)` (Guide/Rules/Ask) → the page's actions, ≤ `actions_shown`, each `{key, words key, minutes}` (DC-341): card reading = «From here: <section>» · «The whole place» · one other section; gallery = «Only the Media» · «From the start»; item = «This <kind>» · «Its n details» · «All the Media»; dock in the world = «Tell me as it plays» · «The whole place»; card at rest = none (dc-03 stays); main screen = none (the list is `VisitListRule`'s). Reads `AskContext.Here` (existe, DC-215) — never a second context.
   - `VisitListRule.Of(placesInView, zones, told, rowsShown)` (Guide/Rules/Ask) → one ordered list (DC-340, DC-360): the places with a marker in view (nearest first: the reader of «in view» is the markers' own, `LodStats`'s `inView` per marker is the candidate — find the one), then the zone that holds them (`WallZoneRule.ZoneAt`, existe) with «n places · n left · n min», then «How this app works»; seen rows (in `told`) go last with ✓; each row `{kind place|zone|app, id, words, minutes, cover, seen}`. `lists = two` gives the same rows split by kind (option B, an Editor choice).
   - `IncludeChoicesRule.Of(sectionKeys, profileInclude)` (Guide/Rules/Ask) → the chips `{key, on}` in the order Stories · Media · Games · Questions for you, only the keys given (DC-354, DC-361); `Union(sectionKeysPerPlace)` for the AR screen; Settings = all four. **Guide never references Card:** AppShell hands it the keys from `CardNavModel` (existe, Card/Navigation: the sections a card's bar shows) — this block adds the AppShell reader `CardSectionKeys.Of(poi)` (one method, beside `GuidePanelHost`) that maps the card's section families to the four keys (`questions` = «Questions for you», the guide's quiz questions on the tour: the place has at least one question the tour may ask it — `guide.json › game_ask` and the wall's questions, 3.1.6; find the one reader, open question 3).
   - `ProfileAskRule.Next(profile, ladder, momentKind)` (Services/Rules/Profile, beside `ProfileRule`) → the one question to ask now or none (DC-345: first visit → `length`; the next place → `interests`; later → `audience`; never two; Skip writes the key to `asked`).
   - `ToldRule.Choices(told, place, interests, neighbours)` (Guide/Rules/Tour) → none (not seen) or the 4 choices «Go deeper · Another angle: <interest> · Something new: <neighbour> · The same again» (DC-347).
   - `TourPlanRule` (existe) reads `profile.include` when it builds a visit: a section the visitor left out is skipped (DC-344); test with the LivingRoom painting place.
6. **Words** (Guide words, EN · PT): the actions' and rows' words of DC-341/360 (`ctx_from_here`, `ctx_whole_place`, `ctx_only_media`, `ctx_from_start`, `ctx_this_kind`, `ctx_its_details`, `ctx_all_media`, `ctx_as_it_plays`, `ask_where_start` («Where shall we start?»), `visit_with_me`, `in_view_line`, `zone_line`, `how_app_works`, `seen`), the include chips (`inc_stories`, `inc_media`, `inc_games`, `inc_questions`), the repeat step's four choices and «We saw <place> earlier». Copy the EN words from the prints (gu1b_01, gu1b_02, gu1_02..05, gu1_09); PT from the Lab's words where they exist, else drafted and named in the report.

## What exists (checked 14 Dec by the lead; confirm at step 0)
| Piece | State |
|---|---|
| `VisitorProfile {length, interests, audience, asked bool}` | existe: Services/Runtime/Records |
| `include` | built by U-ST1 (check) |
| `asked[]` | nada encontrado |
| guide slice «guide», `TourPlace` per place | existe: GuideRegistrations, Guide/Runtime/Records/TourRecords.cs |
| told / history | nada encontrado (`told`, `Told`: no hit in Guide, Services, AppShell) |
| `BlockMediaRule.PlacePhoto` | existe: Wall/Runtime/Rules (read by `CardPath`, `PoiCardHost` Mini) |
| place/zone cover | nada encontrado (place JSON keys, `ZoneData` fields, Lab «cover» = media role only) |
| `AskContextRule` + `AskContext.Here` | existe: Guide/Runtime/Rules/Ask |
| `ContextActionsRule`, `VisitListRule`, `IncludeChoicesRule`, `ToldRule` | nada encontrado |
| `ProfileRule` | existe: Services/Runtime/Rules/Profile; `ProfileAskRule` nada encontrado |
| `WallZoneRule.ZoneAt` | existe: Wall/Runtime/Rules/Sections |
| `CardNavModel` (sections) | existe: Card/Runtime/Navigation (read only here) |
| guide.json groups voice · speech · tour · focus · offers · ask · game_ask · mascot · azu · intro_sets | existe: GuideDocument + WallDataFileMap; `ladder`, `guidance`, `ask.context_panel` nada encontrado |
| `AppShellSettings.main.guidePanel {place, h = 46}` | existe: AppShell/Runtime/Data (read by `MainScreenHost.DrawPanel`) |

## Decisions (verbatim in `detail-card.md`; tick each: applied here / later block / [!])
- [ ] DC-336, DC-347 (history: data + `ToldRule`; the step's view → U-GU8)
- [ ] DC-340, DC-355 → DC-360, DC-366 (`VisitListRule`; the view → U-GU3)
- [ ] DC-341 (`ContextActionsRule`; the pills → U-GU3/U-GU4)
- [ ] DC-342 (the value's home: open question 1; the reading → U-GU3)
- [ ] DC-344 → DC-361, DC-354 (`include` = U-ST1's field; here `IncludeChoicesRule` and `TourPlanRule` reading it; the chips → U-GU7)
- [ ] DC-345 (`asked[]`, `ProfileAskRule`; the step → U-GU8)
- [ ] DC-349 (the rule owners as named)
- [ ] DC-350 (the data keys; the rows → U-GU2)
- [ ] DC-352 → DC-359 (cover data + `CoverOf`; the Editor row → U-GU2)
- [ ] SE-16, SE-33 (cross: one home for the profile fields; Settings reads)

## Data layers
- F: the defaults above in code (`actions_shown 3`, `rows_shown 3`, `lists one`, `page_question true`, `profile_asks [length, interests, audience]`, `top_min 40`).
- A app: `screens.json › main.guidePanel.top_min` (only when the app changes it).
- P wall: `guide.json › ask.context_panel`, `guidance`, `ladder`; `places/<id>.json › cover`, `zones/<id>.json › cover`.
- V visitor: profile `asked[]` (and `include[]`, U-ST1's); slice guide `ts.guide.told.<kind>.<id>`.

## Steps
0. Base inventory (the table above, each row re-checked) + IDs ticked + duplication audit (any second «in view» reader, any second cover/picture reader) → plan gate back to the Architect.
1. `asked` migration + tests (`include` read only).
2. Slice keys + `ToldRecord` + the writer at «told to its end» + tests.
3. Cover fields + `CoverOf` + tests.
4. guide.json groups + file map + `top_min` + data round-trip tests.
5. The five rules + `TourPlanRule` include + `CardSectionKeys` + tests.
6. Words; `LiteralGuardSpecTests` green.

## Tests
- EditMode, new: `ContextActionsRuleTests`, `VisitListRuleTests`, `IncludeChoicesRuleTests`, `ProfileAskRuleTests` (Services), `ToldRuleTests`.
- EditMode, changed: `BlockMediaRuleTests` (CoverOf: cover set, cover empty → PlacePhoto, zone → top place), `ZoneRecordsTests` (cover round trip), `ServicesProfileValuesTests` + `ProfileServiceTests` (asked migration true → all; include kept as U-ST1 left it), `ServicesSaveSliceTests` (told keys under the guide prefix), `TourPlaceRuleTests` or `GuideTourTests` (a left-out section is skipped), `AskContextRuleTests` (unchanged, run), `WallZoneRuleTests` (run).
- EditMode, kept: `RulePurityTests`, `LiteralGuardSpecTests`, `AssemblyLevelTests`, the AT2 guards (by id).
- **Planted break, seen red once:** `VisitListRule` puts a seen place first → `VisitListRuleTests` red; revert, green.

## Stop condition
Stop and report when every row of «What exists» is built or named, the filters above are green in the copied XML, and no view, USS or Editor file changed. A need to change a view → stop, name it for U-GU3.

## Report
`round-close` + the data diff (one JSON before/after per file family) + the rules' signatures + the words added.

## Open questions (recommendation taken; go on)
1. Ceiling home: `main.guidePanel.top_min` (rec.) vs DC-342's `guide.json › panel.world_max`. The lead writes the DC line correcting the key name after the Architect's nod.
2. `asked` migration: `true` → all three keys (rec.).
3. `questions` include key = «Questions for you» (the guide asks the visitor on the tour, DC-344): a place offers it when the tour has at least one question for it (the reader behind `game_ask` / 3.1.6 Questions; rec.); never the visitor's suggested asks (those are the chips, not a choice).
4. Zone cover default: the highest-level place, ties by the zone's order (rec.).
