# U-MD13 · The whole wall ★: the city zone with every media pin, «Media · N», «Where it was» · M · engine now · skin after LY-MD + the Geo zone view
Shared rules + names: `_README.md` §1-§5. Gate: engine open (after U-MD1); the zone's 3D city / map surface is Geo's and is **not built** (see Unity today): the skin waits for it. Media starts referring Geo here (MD-314).

## Goal
- **Whole wall × wall** (★, MD-39): the whole wall's subject shows **the city zone** with every media pin (each record's `spot` = where it was taken) and one button **«Media · N»** that opens the Media page with the wall's set (`WallMediaSource`, U-MD1; 3.1.8 The wall's media, MD-273).
- **Pins** (MD-15): a pin per record with a `spot` (lat, lon, heading cone); tap = the photo flies from the pin to its item page (OpenFromOrigin, MD-273); the old plan over the zone and the clock at the record's year when it has a date (WallTime `TimeState`).
- **«Where it was»** (MD-53 live part, refined by MD-80): in an item's panel, a link when the record has a `spot` → opens the zone centred on its pin (the place's zone when the wall has no zone surface: a 2D pin on the place's map card is the fallback).
- **Poor place** (MD-19, U-MD1): no georeference = no zone, no «Where it was».

**Done =**
- **Engine:** pins computed from records with `spot` (sorted, clustered), «Media · N» counts the wall's set, «Where it was» shown only with a `spot` + georeference. EditMode green.
- **Skin (when the Geo zone view exists):** prints of the zone with pins, a pin tapped (photo flies), «Where it was» from an item, «Media · N» → the page. Until then: the link and the button on a stub zone (flat list of pins) only, marked stub in the report.

## Decisions (verbatim, ticked)
- [x] MD-15 · Zona: afastar do 3D / See the area → prédios OSM, You are here, pinos de média onde foi tirada, planta antiga, relógio · rec. · Dev 09 dez
- [x] MD-39 · Parede inteira × parede (★) = a zona da cidade com todos os pinos de média e um botão «Media · N» · rec. · MD4
- [x] MD-53 · «in time» → os períodos da galeria; «Where it was» → recuar no 3D / pino na zona · rec. · MD5 · → em parte substituída por MD-80 («afastar para a cidade» = ligação no painel)
Cited (home U-MD1):
- [x] MD-273 · A MD4 junta-se (MD-70): ficam a média da parede inteira em 3.1.8 «The wall's media» (o conjunto + «This wall changes», vazio = tab App), o som da zona no Mini (3.2 › Its sound), as fontes por sujeito `Media/Runtime/Sets/` (Place · Route · Zone · Wall) e o movimento «abre a crescer da peça de origem e volta a ela» (OpenFromOrigin; Reduzir movimento = sem animar); o resto da MD4 está nas linhas MD-25..39 ou substituído (MD-34, 36, 37, 26) · rec. · MD-FINAL

### ID checklist
- **Applied here:** MD-15 (pins where taken; old plan; clock; the 3D city = Geo surface, waits); MD-39 (zone with all pins + «Media · N»); MD-53 live part («Where it was» → the pin in the zone; «in time» → the gallery periods = U-MD4).
- **Cited:** MD-273 (3.1.8 set, sources `Media/Runtime/Sets/`, OpenFromOrigin: U-MD1).
- **N/A: superseded parts:** MD-53 «recuar no 3D» (→ MD-80: «afastar para a cidade» = a link in the panel).

## Depends on (built)
- U-MD1: `MediaRecord.spot` (`MediaSpot {lat, lon, heading}`), `WallMediaSource`, `MediaService.Open(set, item, origin)`, 3.1.8 rows.
- U-MD6: the item panel (the link's place). U-MD12: `MediaOrigin.Kind` (`zone_pin`).
- Geo: `Geo/Runtime/Data/WallGeoreference.cs` (wall ↔ lat/lon), `Geo/Runtime/Site/GeoSiteHost.cs`.
- Wall: `Wall/Runtime/Data/ZoneData.cs`, `Wall/Runtime/Rules/Sections/WallZoneRule.cs` (zones of the wall: sections, not the city zone).
- WallTime: `TimeState` (the clock at a year).
- FX: `UiEffects.OpenFromOrigin` / `CloseToOrigin`.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** the table row «Parede inteira ★ (a zona com os pinos)» `11_wall_area` (MD-15, 39, 273); the Editor tree 3.1.8.
- **First study (scenes 01-16):** `13_area` (the city rises from the wall; You are here; media where taken), `14_area_pin` (pin tapped: the photo flies; the 1650 plan; the clock at 1650).
- **MD4 / MD5** (the whole-wall rounds: MD-25..39, MD-53): the whole-wall views, «Media · N».

## Lab source to port
- None saved for the zone (mockup scenes); the Lab's whole-wall media set = U-MD1's `WallMediaSource`.

## Unity today
- **Exists, reuse:** `WallGeoreference`, `GeoSiteHost`, `TimeState`, `UiEffects.OpenFromOrigin`.
- **Not found** (nada encontrado: `class \w*Zone\w*|\w*Area\w*|\w*Map\w*` under `Framework/**` = only `ZoneData`, `WallZoneRule`, `ZoneRows` (wall sections), `TodayMapBlockView`, `ProgressMapRule/NavView` (card maps); no city zone, no OSM buildings, no You are here). The zone surface = Geo domain, planned: this block only adds Media's layer on it.
- **New:**
  - `Media/Runtime/Rules/MediaPinsRule.cs` (pure): `(records, georeference) → pins {record id, lat, lon, heading, cluster}`; records without `spot` skipped; clusters by screen distance given by the caller.
  - `Media/Runtime/Rules/WhereItWasRule.cs` (pure): `(record, georeference?) → show link?`.
  - `Media/Runtime/Page/Zone/ZoneMediaLayer.cs`: draws the pins on the Geo zone view (interface `IZoneSurface` in Media: `Project(lat, lon) → screen`, `Center(lat, lon)`), the «Media · N» button (`TsButton` of the App tab), pin tap → `MediaService.Open(wallSet, item, zone_pin)` with OpenFromOrigin from the pin.
  - `Media/Runtime/Page/Zone/StubZoneSurface.cs` (until Geo): a flat list of pins, Editor/test only.
- **Assembly:** `TileStories.Media` gains the Geo reference (MD-314); `AssemblyLevelTests` updated.

## Data
- **F:** pins On; cluster radius 44 pt; «Media · N» shown when N ≥ 1.
- **A:** `app/media.json › zone {pins, cluster_pt}` (1.2.12 › Zone).
- **P (wall):** `media-kit.json` set (3.1.8, U-MD1); records' `spot`.
- **V:** none.

## Editor
- **1.2.12 Media kit › In the zone:** Media pins On · Cluster (44 pt) (`app.media:zone.*`).
- **5.1 Media records › each › Spot** (U-MD1 row) gains «Where it was» preview (read only).
- **Index change:** `app.design-system.media-kit.in-the-zone`; counts + EDITOR_INDEX.md.

## Steps
1. **Engine:** `MediaPinsRule`, `WhereItWasRule` + tests; Geo reference.
2. **Layer:** `ZoneMediaLayer` on `IZoneSurface`; `StubZoneSurface`; «Where it was» link in the panel (U-MD6's panel).
3. **Skin:** when Geo's zone view lands (its own plan): the pins, the flight, the clock.
4. Visual walk, then tests.

## Visual walk
1. Stub zone: one pin per record with a spot; clusters; «Media · 12» → Media page with the wall's set. [print]
2. Pin tap → the item opens from the pin (OpenFromOrigin); ✕ returns to the zone. [strip]
3. «Where it was» only on records with a spot + georeference; tap → the zone centred on the pin. [print + yes/no]
4. A place without georeference: no link, no zone. [print]

## Tests (feature tier)
- **EditMode, new:** `MediaPinsRuleTests`, `WhereItWasRuleTests`.
- **EditMode, kept green:** `AssemblyLevelTests`, `RulePurityTests`, `ZoneRecordsTests`, `MediaRulesTests`, `EditorRowBindingTests`.
- **PlayMode, new:** `ZoneMediaLayerSceneTests` (stub surface; real taps on a pin and «Media · N»).
- **Planted break, seen red once:** a record without `spot` gets a pin → `MediaPinsRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.MediaPinsRuleTests","TileStories.Editor.Tests.WhereItWasRuleTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.ZoneRecordsTests","TileStories.Editor.Tests.MediaRulesTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.ZoneMediaLayerSceneTests"]`

## Risks / traps
- The city zone (3D buildings, You are here, old plans) is Geo's: never built inside Media; Media gives only its layer and the interface.
- `ZoneData` is the wall's sections, not the city zone: different words in code and Editor.
- Location of the visitor never stored (privacy): You are here is live only.

## Out of scope
- The Geo zone view, OSM buildings, the old plan overlay (Geo / WallTime). Route and zone media sources (planned, MD-29/38).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-MD13/` + XML; say stub vs real zone.

## LY-MD notes
- Pins and «Media · N» are App tab elements (`TsButton`, a pin glyph = new App tab element if missing).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- MD-347 is not this block's (MD-359: Mini = U-MD7, Guide pieces = U-MD15). Pins «where it was» read `spot` = `MediaSpot` (lat/lon, or a model node, MD-354).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-30 (R1-era print; a new print first, MD-568). Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).
