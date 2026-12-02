# I · Data, languages and the `Assets/` folder

- Read-only review, 2026-12-02, branch `unity/m2-services`. No code, data, git or Unity touched; no test run.
- **[V]** = verified in a file (path:line). **[S]** = suspected, not proven here.
- Paths: `A/` = `TileStories/Assets/`, `F/` = `TileStories/Assets/Framework/`, `LR/` = `TileStories/Assets/Apps/LivingRoom/`.
- Fits F0a (`F0_brief.md`): nothing below asks F0a to move a file or change LivingRoom's `Data/`. Two small asks for F0a are in §2 and §4, marked **F0a**.

---

## 1 · A wall's folder structure

### Today
- **Authored JSON:** `LR/Data/` = `wall.json`, `markers.json`, `card.json`, `terms.json`, `time.json`, `places/<id>.json` × 26 (307 KB). [V]
  - In the file map but not on disk (written only when they hold something): `card-library.json`, `words/card.json`, `guide.json`, `app/design.json` (`F/Wall/Runtime/WallData/WallDataFileMap.cs:51-69`). [V]
- **Media, three homes for one wall:** [V]
  - `LR/Resources/LivingRoom/CardMedia/{audio,images,video}/` (22 MB): what the card really loads, by `Resources.Load` under `wall.json`'s `media_resources_path` (`F/Services/Runtime/Media/ResourcesMediaSource.cs:6-10,58`). Folders by **kind**. Credits in `SOURCES.md` + `README.txt` beside the files.
  - `LR/MediaAssets/{Audio,Images,Models3D,Videos}/` (31 MB, LFS): **no reference** from any scene, prefab, asset or JSON (GUID search: 0 hits for the 4 files). The same empty four folders in `Apps/Chafariz`, `Mural`, `Panorama`.
  - `LR/Content/Voice/<set>/<lang>/<hash>.mp3 + manifest.json`: generated, git-ignored (`TileStories/.gitignore:125-128`), loaded through Addressables groups `voice-azure-ryan-duarte-{en,pt}` (`F/Guide/Runtime/Voice/VoicePackLoader.cs:10-13`).
- **Other wall assets:** the Immersal map at the wall's root (`LR/146267-LivingRoom2.bytes`, 4 MB); icon + font libraries in `LR/MarkerAssets/Resources/MarkerSymbols/` (named by a Resources path stored in `markers.json:149`); the app's card words in `LR/Resources/LivingRoom/LivingRoomCardStrings.asset`; a Python script inside Assets (`LR/generate_card_audio.py`). [V]
- **Framework stock:** `F/Services/Runtime/Resources/TileStories/{CardMedia,Cues,Themes,Ui}` + `CardMediaLibrary.asset` (0.8 MB); 3 materials in `F/Card/Runtime/Resources/`. [V]
- **Runtime copy:** `A/StreamingAssets/LivingRoom/{index.json,index.header.json,time.json}`, generated (§4). [V]
- **Addressables:** voice only. Media: none. [V]
- **Raw sources:** `TileStories/SourceMedia/` (559 MB, git-ignored `.gitignore:131`, outside Assets). [V]
- **The plan's tree** (`_6.0:42-48`, `_6.0_Unity_Plan_Inputs/data.md:365-427`) already says `Data/` + `Content/Media/<home>/` + `Content/Voice`. It is not applied to media yet, and it uses `pois/<place>` for media homes while `Data/` uses `places/`. [V]

### Findings
- Media by kind (today) vs by owner (plan): a new domain today has no answer for "where does a zone's video go". Must be fixed in words now, in files at M2.
- `Resources/` for wall media ships every file in every build, whatever the wall, tier or language. [V mechanism]
- `Content.meta` is git-ignored "while the voice packs are all it holds" (`.gitignore:127-128`): the first committed media under `Content/` needs that line removed. [V]
- Credits live in a Markdown file beside the media: no record, no validator, no Publish check. [V]

### Target
One rule: **a thing lives in the folder of the lowest owner that uses it; `Data/` holds text, `Content/` holds binaries, and the two trees have the same folder names.**

```
Assets/Apps/<App>/                         one app with one wall until M14 (§2). Example: Panorama
  Data/                                    AUTHORED JSON only. Git text, no LFS. Written by the POI Editor and import scripts.
    app/                                   APP scope (the App tab). Never a wall field here.
      design.json  profiles.json  screens.json  sound.json  policy.json  feedback.json  every-wall.json
    wall.json                              the wall: identity, languages, plane + faces, tracking ids, place_order, zone_order
    markers.json  time.json  geo.json  card.json  card-library.json  terms.json  questions.json
    wall-life.json  guide.json  guidance.json  find.json
    routes.json  stories.json  games.json  album.json      each domain's shared rules (replaces one experiences.json, §2)
    words/<domain>.json                    this wall's rewordings of interface words (§3)
    places/ribeira_palace.json             ONE place: identity, position, picks, texts (all languages), card, guide script
    zones/belem.json                       ONE zone or section
    routes/kings_walk.json                 ONE tour / route
    stories/the_kings_move.json            ONE story + beats
    games/lost_tiles.json                  ONE game
    moments/quake_1755.json                ONE moment (show or journey)
    media/<home>.json                      the media RECORDS of one home: id, file(s), kind, role, alt + caption (cells),
                                           source, licence, credit, how-we-know, review (draft | approved), pack tier
                                           homes: app · wall · guide · places/<id> · zones/<id> · routes/<id> · stories/<id> · games/<id> · moments/<id>
  Content/                                 BINARIES the data names. LFS. Never loaded by path: by media id -> Addressables address.
    Media/
      app/            start_hero.jpg  onboarding_01.mp4
      wall/           panel_full.jpg  ambience_river.ogg  theme_music.ogg     shared by several owners = "the library"
      guide/          azu_portrait.png
      places/ribeira_palace/   hero.jpg  gallery_01.jpg  then_1755.jpg  now.jpg  model.glb  pano_square.jpg
                               clip_55s.mp4  clip_55s.pt.vtt  clip_55s.en.vtt  audio_intro.pt.mp3  audio_intro.en.mp3
      zones/belem/    fill_night.png
      routes/<id>/  stories/<id>/  games/<id>/  moments/<id>/
    Voice/<set>/<lang>/<hash>.mp3 + manifest.json          GENERATED from the words (git-ignored; backup outside git)
    Maps/             plan_1650.png  layer_today.asset     Geo: map layers, GeoBake output (generated ones marked in the record)
    Scenes/           quake_1755.playable                  Timeline assets (Stories, Wall Life)
    Tracking/         146267-LivingRoom2.bytes  ref_photo_zone1.jpg
    Symbols/          <wall>_IconLibrary.asset  <wall>_FontLibrary.asset  icons/*.png  fonts/*.ttf
  Scripts/  Tests/  <App>Scene.unity

Assets/Framework/<Domain>/                 framework assets sit in their domain, beside the view that uses them
  Runtime/Words/<Domain>.words.json        the domain's interface words, every framework language (§3)
  Runtime/.../Fonts, Icons, Cues, Materials   as today (Services' Theme/Fonts, Wall's Markers/World/Icons)
  Runtime/Resources/TileStories/           ONLY what boot needs by name before Addressables (theme, cue clips, materials). A ratchet list.

Assets/StreamingAssets/                    GENERATED at build, git-ignored whole (§4)
Assets/AddressableAssetsData/              groups GENERATED from media records and voice manifests; never hand-edited

TileStories/SourceMedia/<App>/             OUTSIDE Assets, git-ignored, backed up outside git:
  raw/  drafts/  psd/  wall_photos/  prompts/   originals, AI candidates not picked, working files
```

**The rule for an author or a builder (six lines):**
1. **Owner first.** One place uses it → that place's folder. Two owners use it → the nearest common owner (`zones/<id>`, then `wall`, then `app`). Never a copy.
2. **Text or bytes.** Settings and words → `Data/` JSON. A file a phone plays or shows → `Content/` + one record in `Data/media/<home>.json`. No binary without a record; no record without credit fields (a missing credit = a warning until Publish).
3. **Ids, not names.** Item id = lowercase snake slug = its file name (`places/ribeira_palace.json`), never renamed, never reused. A media id is unique in the wall and survives a move to another home ("Move up" changes the folder, not the id). Display names are words (cells), never keys.
4. **File names:** `<role>[_<nn>][.<lang>].<ext>` (`gallery_02.jpg`, `clip_55s.pt.vtt`). Language only when the file differs by language. No spaces, no capitals, no wall name.
5. **Draft vs final = a field** (`review`), not a folder. Only the picked draft enters `Content/`; the other candidates stay in `SourceMedia/<App>/drafts/`.
6. **Generated things are never committed and never edited:** `StreamingAssets/**`, `Content/Voice/**`, Addressables groups, `Theme/Generated` (the one exception: Unity needs the `.uss` imported; a parity test holds it).

**LFS:** every binary under `TileStories/` by extension (root `.gitattributes`, already so). JSON, `.asset`, `.meta` stay text.

**The 14 domains against the tree** (none needs a new top-level folder):

| Domain | Data | Content |
|---|---|---|
| Services | `app/{design,profiles,sound,policy}.json`, `media/*.json` | `Media/app`, framework fonts + cues in `F/Services` |
| Wall | `wall.json`, `markers.json`, `wall-life.json`, `places/`, `zones/` | `Tracking/`, `Symbols/`, `Media/{wall,places,zones}` |
| WallTime | `time.json` | time sounds + day looks: `Media/wall` |
| Geo | `geo.json` | `Maps/` |
| Find | `find.json` (today inside `markers.json`, §2) | — |
| Card | `card.json`, `card-library.json`, `terms.json`, a place's `card` | `Media/places/<id>` |
| Guide | `guide.json`, `guidance.json`, a place's `tour` | `Voice/`, `Media/guide`; the mascot prefab in `F/Guide` |
| Stories | `stories.json`, `stories/`, `moments/` | `Scenes/`, `Media/{stories,moments}/<id>` |
| Routes | `routes.json`, `routes/` | `Media/routes/<id>` |
| Games | `games.json`, `games/`, `questions.json` | `Media/games/<id>` |
| Album | `album.json` (medals, stamps, keepsake templates) | `Media/app` or `Media/wall` |
| Feedback | `app/feedback.json` | — |
| SharedPlay | `app/screens.json` (its screen rows) | — |
| AppShell | `app/screens.json` | `Media/app` |

### Migration
| Step | When | Risk |
|---|---|---|
| Write the tree + the six-line rule into `_6.0` §1/§3 and `DOMAIN_TEMPLATE.md`; `places/` everywhere (not `pois/`) | now (Architect, docs) | none |
| Move `LR/MediaAssets/` to `SourceMedia/LivingRoom/` (unreferenced); delete the empty `MediaAssets` trees of the other walls | F0 window, git only | none (0 references) |
| Media records + `Content/Media/<home>/` + an Addressables `IMediaSource` beside `ResourcesMediaSource`; LivingRoom's 40 files moved with their `.meta`; `wall.json` 1 → 2 drops `media_resources_path` | M2 (already "media records", `_6.0:120`) | **authored data**: a migration + a test that every media field of every place resolves to the same file bytes before and after |
| `SOURCES.md` → the records' `source / licence / credit` | M2, same round | low |
| Map → `Content/Tracking/`; symbol libraries → `Content/Symbols/` off `Resources` (drops the two `*_resources_path` keys of `markers.json`) | M3 (its first step already moves marker config) | medium: GUID-safe move with `.meta`; `markers.json` migration |
| Remove `.gitignore:128` (`Content.meta`) when the first media lands in `Content/` | M2 | none |

---

## 2 · The JSON ontology

### Today
- **One model, many files.** `WallConfigData` (`F/Wall/Runtime/Data/WallConfigData.cs`, 898 lines) is split into node files by one table, `WallDataFileMap.NodeFiles` (`WallDataFileMap.cs:49-70`), + `places/<id>.json` (`:40-43`). The runtime still reads one assembled `WallConfigData` (`WallDataSource.cs:20-24`). [V]
- **`time.json`** is the first document outside that model: own record (`WallTimeDefinition`), own reader, skipped by name in the store (`WallDataSource.cs:59`). F0a turns it into the first `WallDocumentFamily`. [V]
- **Versions:** every file has `format` + `version`; one global constant today (`WallDataFileMap.cs:39`), per family after F0a. Migrations Editor-only; the bake refuses an old file (`F/PoiEditor/Editor/Documents/Bake/WallDataBaker.cs:19-20`). The baked copy has its own `wall-runtime` version (`WallDataSource.cs:70-71`). [V]
- **Design vs content:** design = `app/design.json` (`theme`, `bright_light`, `motion_reduced`, `cues`); content = inline in items. Cells exist in the kit (`ProfileValues`, `F/Services/Runtime/Rules/Scope/ProfileValues.cs`). [V]

### Every document (exists · planned)
| Document | Scope | Owner | Exists | Refers to |
|---|---|---|---|---|
| `wall.json` | wall | Wall | yes | `place_order` → places; later `zone_order` → zones |
| `markers.json` | wall | Wall (+ Find's keys) | yes | — (places pick its category, level, condition keys) |
| `card.json`, `card-library.json` | wall | Card | yes / when filled | block kinds, templates |
| `terms.json` | wall | Card (glossary) + Find (synonyms) | yes | — |
| `words/card.json` | wall | Services | when filled | interface word keys |
| `guide.json` | wall | Guide | when filled | voice set |
| `time.json` | wall | WallTime | yes | scenes, pictures |
| `places/<id>.json` | wall | Wall; its `card` = Card; its `tour` = Guide | yes | markers' keys, `media:`, `term:`, `stop:<axis>/<stop>` |
| `app/design.json` | app | Services | when filled | theme asset |
| `app/{profiles,screens,sound,policy,feedback,every-wall}.json` | app | Services / AppShell / Feedback | M2, M13, M14 | actions (`ItemRef`) |
| `media/<home>.json` | wall (+ `app` home) | Services | M2 | files in `Content/Media/<home>/` |
| `zones/<id>.json`, `wall-life.json` | wall | Wall | M3 | places (derived), media |
| `geo.json` | wall | Geo | M3 v1, M9 v2 | `Content/Maps` |
| `guidance.json` | wall | Guide | M5 | places, actions |
| `stories/`, `moments/` | wall | Stories | M6 | places, stops, media, scenes |
| `games/`, `questions.json` | wall | Games | M7 | places, terms |
| `routes/` | wall | Routes | M10 | places, zones |
| `experiences.json` | wall | **four owners** | planned | — |
| Visitor state | device | each domain's save slice | M2 | ids only |

### Findings (overlaps, two homes, wrong owner)
1. **App scope inside the wall model.** [V] `WallConfigData.app_design` (`WallConfigData.cs:155`); `app/design.json` under the wall's `Data/` (`WallDataFileMap.cs:46,69`); `AppDesignHost` reads `session.Config.app_design` (`F/AppShell/Runtime/AppDesignHost.cs:30`). Fine while one app = one wall (`_6.0` §9), but **M2 adds six more app files**: if they copy this pattern (a field on the wall's model), M14 has to pull seven documents out of every wall.
2. **Two walls already exist** (LivingRoom, Panorama): every app setting will be authored twice from M2. Nobody has said whether that is wanted. → Decision 1.
3. **`experiences.json` has four owners** (Routes, Stories, Games, Album's medals; `data.md:383`). F0a's family has one owner, one validator, one migration home: this file cannot have them. Not born yet → free to fix. [V plan text]
4. **UI cues have two planned homes:** `app/design.json` `cues` (`WallDataFileMap.cs:69`) and `app/sound.json` (`data.md:416`). Already noted for L2d (`F0_brief.md`, F0b "Out"). [V]
5. **Find's settings sit in Wall's file:** `select_filter_search`, `search_fields` in `markers.json` (`WallDataFileMap.cs:62`); `synonym_groups` in `terms.json` (`:66`). [V] Harmless today; wrong owner when Find gets its block.
6. **Storage mechanics in authored data:** `media_resources_path`, `default_media_library_resources_path` (`:54-55`), `marker_icon_library_resources_path`, `label_font_library_resources_path` (`:59-60`). A `Resources` path is a build detail, not a wall's content. [V]
7. **`languages`:** right file (`wall.json`), wrong model owner (`card_settings.languages`, `:53`). Fixed by M3's split of `WallConfigData`. [V]
8. **Visitor text has four shapes** (§3): a schema overlap, not only a language matter. [V]
9. **`time.json` keeps audience as a field name** (`name` + `fun`, both language lists) where the cell model says one word with `lang|audience` cells. [V `LR/Data/time.json`]
10. **A place's media has two homes until M2:** the path typed in the block field (`asset_by_language`, 10 lists in LivingRoom) and, later, the media record. M2's migration must leave only the id. [V today's half]

### Is "one app = one wall" hard-wired?
Yes, in six places [V]: the three of finding 1; `WallSession.wallFolder` serialized in the wall's scene (`F/Wall/Runtime/Session/WallSession.cs:18,62`); the bake picks walls by the build's scenes (`WallDataBakeStep.cs:22-23`); the app's own words registered from the wall's code and `Resources` (`LR/Scripts/LivingRoomBlocks.cs:39`). The Framework's Editor also names the default wall's table (`F/PoiEditor/Editor/EditorPaths.cs:32-35`).
- None blocks today. The cheap protection is **never to add a seventh**: app documents are their own families, read through their own call.

### Target
- **Scope is a field of the family.** `WallDocumentFamily` gets `Scope` (`App` | `Wall`); the store resolves a family's folder through one function per scope (`Data/app/` and `Data/` today). M14's split = move `app/` + change one function. **F0a:** one enum on the descriptor it already builds; F0b needs the same word for the node's `scope` chip. No file moves.
- **App documents never join `WallConfigData`** and are never read through `session.Config`. A host reads its app record by family, as F0a's `WallTimeHost` will read `time`. `app_design` moves off the wall model with M3's split (it is a "legacy family" until then).
- **One owner per file.** A node file belongs to one domain and is named after it: `routes.json`, `stories.json`, `games.json`, `album.json` replace `experiences.json`; `find.json` takes Find's keys; `sound.json` owns cues.
- **Item folders:** `places/ zones/ routes/ stories/ games/ moments/ media/`. An item file holds everything its owner says about the item, texts in every language included.
- **References:** the target's id, typed prefix where a field takes several kinds (`media:`, `place:`, `zone:`, `stop:`, `term:`, `story:`), as `data.md:231-236`. Order lives at the list's owner (`wall.json`). Derived things (a place's section, "used by N", the index) are never stored.
- **Design vs content, never mixed:**
  - looks = Style × Mode cells → `app/design.json` (+ the wall's theme override in `wall.json`);
  - words = Language × Audience cells → inline in the owner;
  - how much = Depth → a cell or a declared trait in the owner's record;
  - behaviour never reads an option's name (`NoProfileLiteralsTests`, F0a2).
- **Versions:** per family (F0a). Add: the framework word files and each save slice carry `format` + `version` too.

### Migration
| Step | When | Risk |
|---|---|---|
| `Scope` on the family descriptor; folder through a resolver | **F0a** (inside step 2, no data change) | none |
| Plan text: one owner per file (`experiences.json` split, `find.json`, cues in `sound.json`); app documents off `session.Config` | now (Architect, `_6.0` §3 + `files.md`) | none: files not born |
| M2's app files born as record families, scope App | M2a | low |
| `wall.json` 1 → 2: media paths out (with §1's media migration) | M2 | authored data: fixture pair + LivingRoom re-saved |
| `WallConfigData` split; `app_design` and `languages` to their owners; symbol paths out of `markers.json` | M3 first step (planned) | medium; byte-identical bake test exists |
| `time.json`: `name` + `fun` → one word with cells | M4 (`time.json` migration, planned) | authored data: fixture pair |
| `markers.json` → `find.json` for Find's keys | M10 | low |
| `Apps/<App>/` holding several walls | M14 | folder move, one resolver |

---

## 3 · Languages

### Today in Unity
- **Wall languages:** `wall.json` `languages`, the first = the fallback (`F/Services/Runtime/Words/CardLanguageRule.cs:5-7`). The phone's language is never read (`LANG_MOTION_MAP.md:49-50`). [V]
- **Interface words:** a ScriptableObject table, `F/Services/Runtime/Words/CardStrings.asset` (179 rows `{key, where, text[{lang,value}]}`), keys as C# constants (`CardStrings.cs:16-52`); an app adds its table (`CardStringSources.cs:6-10`, LivingRoom: 5 rows); a wall rewords in `words/card.json`. Lookup: wall → app → framework, then the fallback language, then any language, then the key (`CardStrings.cs:9-10`). [V]
- **Content words:** inline in the owner, edited per field. But **four shapes** in LivingRoom's data [V, counted over `LR/Data/**`]:

| Shape | Where | Count |
|---|---|---|
| plain string, one language | `places/*/name` 26, `/summary` 22; `markers.json` category / badge / outline `label` 14; `terms.json` `term` 3; `wall_name` | 66 |
| `[{lang, value}]` | card block texts 512; `asset_by_language` 10; glossary `definition` 3; `label_by_language` 1 | 526 |
| `[{key:"en", value}]` | `time.json` names, `fun`, `bell`, `at`, `day` | 47 |
| `[{key:"en\|expert", value}]` | `places/*/tour/steps[]/text` | 1 |

- **No Localization package** (`TileStories/Packages/manifest.json`). No string table. [V]
- **Lab:** one word table `D.words.tx` exported as `lab_src/ui_words.csv` (2057 rows; Unity Localization's CSV columns; the owner element in "Shared Comments": `s5top`, `el:callout`). Content words = cells `lang|audience`; a word is edited in one box in place, in the scope bar's language; one list compares languages on purpose, the Texts check (8.3) (`LANG_MOTION_MAP.md:240-275`). An empty cell shows nothing: no other language stands in (call 37 b). [V]

### What the plan intends
- Content words inline as Language × Audience cells; interface words → the Unity Localization package, string tables, a re-runnable importer of the CSV, fallback chain off (`_6.0:117,145`; `_6.8_M2_Services_Kit/PORT_MAP.md:200`). `data.md:210` asks for one String Table Collection per owner domain. [V]

### Does it conflict with the preference?
- **Content: no conflict.** Plan, Lab and preference agree: a POI's texts, all languages, inside `places/<id>.json`.
- **Interface words: a conflict in practice, not in intent.**
  - Unity's String Tables are edited in the package's own Tables window: one grid per collection, every key of the domain, every language. That is the mixed panel the developer does not want, and it would be a second editing home beside the element's **Aa** box.
  - The importer's source is one CSV of 2057 rows: unless it splits by owner, the result is one mixed table.
  - The package cannot hold the wall → app → framework chain, the audience cells or "an empty cell shows nothing" without our own resolver on top; a wall's rewordings must stay JSON (undo, Save, bake, validator are per document).
  - It adds a second storage (per-locale `.asset` files), an Addressables build of the tables and an async start before the first word.
  - What it gives (plural forms, pseudo-locale, CSV/XLIFF) is small here: the Lab already has its own slots and grammar packs (`langPack`), and the content export has to be ours anyway (`redteam.md:221`: content words are most of the text).

### Target (recommended model)
1. **One shape for every visitor text: word cells.** `[{key, value}]`, key = `<lang>` for an interface word, `<lang>|<audience>` for a content word (the kit's `WordCellRule`, `_6.8` README:78). No plain visitor string, no `{lang,value}`, in any **new** record; the old ones migrate with their owner's block.
2. **Content words live in their owner's file.** A place: name, summary, card blocks, guide script, alt texts: all languages, all audiences, in `places/<id>.json`. Same for a zone, story, route, game, moment, time stop, term.
3. **Interface words live with their domain,** one file per domain: `F/<Domain>/Runtime/Words/<Domain>.words.json`, rows `{key, owner, where, cells}`. `owner` = the Editor part id of the UI element that shows the word (the CSV already carries it). The Editor shows a word **only** on its element's foldout (Aa); the file is never opened as a table. Families that belong together sit together in their domain (the audio guide's phrases in `Guide.words.json`, the guidance items' lines on their items).
   - A wall rewords in `Data/words/<domain>.json`; an app in `Data/app/words/<domain>.json`. Chain: wall → app → framework, **same language only**.
   - This is today's `CardStringTable` generalised (it is card-named in Services: `B_structure.md` A1), not a new mechanism. **Not the Localization package** → Decision 2.
   - If the package is kept anyway, five conditions: one collection per domain; the importer splits by owner; the Aa box writes the entry in place; the Tables window is never the home (a guard on who writes the table assets); wall and app rewordings stay JSON.
4. **Adding a language = one row in `wall.json` `languages`** (8.1). Nothing is copied. Every word box then shows its empty cell where it is; the scope bar counts "⚠ n empty".
   - **One place to see what is missing, read-only:** Publish › Missing translations (the Lab's Texts check, 8.3): a computed list `owner › field › language › audience`, grouped by owner (a POI, an element, a domain), each line a link that opens the owner's row with the scope bar on that language. No editing there.
   - A language's readiness line (Lab 8.1): words n of m, voice lines rendered per set, grammar pack present.
   - Framework words missing a language show as one line per domain ("Guide: 212 words lack fr"), with the export button.
5. **Voice follows the text.** A clip's key = a hash of language + text (`VoiceLineKey`; `data.md:245-249`), stored at `Content/Voice/<set>/<lang>/<hash>.mp3` + `manifest.json`. Each audience's cell is its own text, so its own clip; an edited word is at once "not rendered" in the same missing list. No clip → silent, the words still show (`VoicePackLoader.cs:12-13`); the device voice is the later rung.
6. **Fallbacks:** the language a visitor opens in = their pick → the phone's language when the wall has it → the wall's first language (`LANG_MOTION_MAP.md:232-238`). A word never falls back across languages: empty shows nothing and warns the author. Today's Unity chain does fall back (`CardStrings.cs:9-10`): the change needs its test in M2a.
7. **Translator round trip, never the editing home.** One export for content and interface words alike: CSV (or XLIFF 1.2) with `path` (document + JSON path + cell key), source text, target text, `source_hash`. Filter by owner (one POI, one domain, "only missing"). Import goes through the document set (one undo step, then Save), writes only target cells, and lists as conflicts the rows whose source changed since the export. The file is a derived artefact: never committed, never read by the app.

### Migration
| Step | When | Risk |
|---|---|---|
| Rule in `_6.0` §3 + `DOMAIN_TEMPLATE.md`: every new visitor text field is word cells; a reflection guard over `TileStories.Data` with a shrink-only list of today's fields | **before M2a's records** (guard in F0a2's guard form, or M2a's first step) | none on data |
| Decision 2 (own tables vs the package) | before kit part 3 is written (planned by 8 Dec, `A_plan.md:47`) | reverses `_6.0:117` if accepted |
| `CardStrings.asset` → per-domain word files; the Lab importer splits `ui_words.csv` by owner, re-runnable, never overwrites a changed cell | M2a | medium: 179 keys must resolve to the same text (a test over every `CardStrings.Keys` constant, every language) |
| Card block texts `{lang,value}` → cells; `place` 1 → 2 | M2a (with the profile cells) | **authored data** (512 lists): fixture pair, LivingRoom re-saved, baked text per language equal before and after |
| No cross-language fallback | M2a | visible change: a test + a list of words that go empty in LivingRoom |
| `name`, `summary`, marker labels → cells | M3 (`files.md`: "`name: T` later") | authored data: fixture pair |
| `time.json` `name` + `fun` → cells | M4 | authored data: fixture pair |
| Missing translations view + export / import | M2a ("Texts check, export/import", `_6.0:145`) | low |

---

## 4 · "Copy to StreamingAssets"

### Today
- **There is no copy any more: there is a bake, at build time only.** [V]
  - `WallDataBakeStep` (`F/PoiEditor/Editor/Documents/Bake/WallDataBakeStep.cs:15-24`, order 0): before every player build, each wall whose scene is in the build → `StreamingAssets/<Wall>/index.json` + `index.header.json` (`WallDataBaker.cs:36-53`). It validates first, resets developer switches and author-only fields, writes compact, skips unchanged files.
  - `WallTimeBakeStep` (`F/WallTime/Editor/WallTimeBakeStep.cs:17-45`, order 2): `time.json` compact, **for every wall with a `time.json`, whatever the build's scenes**.
  - `DevFeatureBuildCheck` (order 1) reads every `index.json` found under `StreamingAssets` (`F/AppShell/Editor/Build/DevFeatureBuildCheck.cs:26-28`).
  - Two menus: `TileStories/Data/Bake wall data` (bakes **every** wall, `WallDataBakeStep.cs:26-32`) and `Bake wall time` (`WallTimeBakeStep.cs:23`).
- **Play Mode in the Editor reads `Data/` directly, no bake** (`WallDataSource.cs:22-23`; `WallTimeHost.cs:57-59`). A device reads the baked copy through `UnityWebRequest` (`F/Wall/Runtime/Session/WallConfigLoader.cs:33-36`). [V]
- **Git:** the three file names are ignored one by one (`TileStories/.gitignore:94-100`); `StreamingAssets.meta` and `StreamingAssets/LivingRoom.meta` are committed. The kit asked for the whole folder (`_6.3_M1_Data_Kit/runtime_bake.md` §6). [V]
- **What is duplicated:** only text (LivingRoom: about 200 KB). No media is copied anywhere. [V]
- **F0a already** deletes `WallTimeBakeStep` and its menu and makes the shared bake write every family (`F0_brief.md`, F0a "Replaces").

### Findings
- **Stale copies ship.** Everything under `StreamingAssets` goes into the APK. The menu bakes every wall and nothing ever deletes a wall's folder: a wall baked once by hand stays in every later build, and the dev-switch check reads it too. [V mechanism; S that it has happened]
- **Every new family needs a new `.gitignore` line** with today's per-file patterns: the first packed folder file (M3) would be committed by accident. [V]
- The step the developer still sees is the menu and the folder left in `Assets/`. Neither is needed for daily work.

### Can it go?
- The folder in the repo: **yes, entirely.** The step: **no, but it is already automatic**; it can be one step with no menu.
- Why keep a bake at all: Android cannot list `StreamingAssets` (so the app needs an index and packed folder files); the validator gate; developer switches and author-only fields stripped; one parse on the phone.
- Why not Addressables for the JSON: the data must match the code version and open offline at once; an extra catalogue and async load for 200 KB-1 MB of text buys nothing. Addressables is for the bytes.

### Target (the simplest correct design)
1. **One build step, no menu, nothing in git.** The step (order 0): delete every `StreamingAssets/<folder>` except `aa`, then bake the walls of this build, every family through the registry (F0a). `.gitignore`: `/Assets/StreamingAssets/*/` + `.meta`, keeping `aa*`. A developer-only "Bake to a temp folder and open it" replaces both menus (diagnosis; it never writes under `Assets/`).
2. **Layout** (unchanged for one wall; ready for more):
   ```
   StreamingAssets/
     walls.json                      the walls in this build (written when > 1; Android cannot list)
     <Wall>/index.header.json        format, runtime version, data hash
     <Wall>/index.json               what the start needs
     <Wall>/<family>.json            one compact file per record family (time.json today)
     <Wall>/<folder>.pack.json       one packed file per item folder (zones, stories…): F0a decides the shape, M3 builds it
     <Wall>/app/<family>.json        the app-scope families
     aa/                             Addressables' own output
   ```
3. **Media and voice never touch StreamingAssets or `Resources`.** Addressables groups generated from the media records and the voice manifests: `<wall>-media-<section>-<tier>`, `<wall>-voice-<set>-<lang>`; address = the media id. Pilot: local groups, installed with the app. Later: remote host or Play Asset Delivery (M2's "where packs live" decision), no change to the data.
4. **Android notes:** text through `UnityWebRequest` (as today); base APK ≤ 150 MB (`_6.0` §8) means media by tier in separate groups; **video** [S]: Android plays a `VideoClip` from an asset bundle only when the bundle is not compressed in the way that hides the file. Spike it in M2 with LivingRoom's one mp4 before moving videos; plan B = the video group uncompressed.

### Migration
| Step | When | Risk |
|---|---|---|
| The one step follows the build's wall filter for **every** family (time included) and wipes stale wall folders first | **F0a** step 2 (it rewrites this code now); else F0a2 | low; F0a's SHA test of the three baked files still holds |
| `.gitignore`: whole `StreamingAssets/*/`; `git rm --cached` `StreamingAssets/LivingRoom.meta` | Architect, after F0a's merge | none |
| Menus → one "bake to temp" developer tool | F0a (the time menu goes anyway) or M2c | none |
| Media: `Resources` → generated Addressables groups | M2 (with §1) | medium; the video spike first |
| `walls.json` + app families' folder | M14 (several walls) | low |

---

## 5 · The whole `Assets/` folder

### Today (top two levels, size on disk)
| Path | MB | Purpose | Flag |
|---|---|---|---|
| `Framework/Services` | 117 | L0-L2 | ~100 MB = 27 font `.asset` files (static atlases as YAML text, 2-8 MB each, **not LFS**) + their `.ttf` |
| `Framework/Wall` | 31 | L3-L4 | `Dev/MarkerGallery/Backdrops/backdrop.png` 17 MB (dev only, not shipped) |
| `Framework/Card` | 7 | L8 | 3 materials in `Runtime/Resources` |
| `Framework/PoiEditor` | 4 | Editor shell | `Tests/EditMode/MarkerAssets/`: empty folder + untracked `.meta` (a test's leftover) |
| `Framework/{WallTime,Find,Guide,AppShell,DevTools,TestKit}` | < 1 each | domains, tools | — |
| `Apps/LivingRoom` | 73 | regression wall | §1: `MediaAssets` 31 unused; `Resources` 22; `Tests/Fixtures/Editor/…glb` 15 (Editor folder: not shipped); map 4; a `.py` |
| `Apps/Panorama`, `Chafariz`, `Mural` | 0 | — | only empty `MediaAssets/*` folders (`.meta` files in git) |
| `Apps/TestWall` | 0 | — | empty |
| `TextMesh Pro` | 7 | TMP essentials | `Documentation/` (a PDF, git-ignored), `Sprites/` empty |
| `Plugins/NiceVibrations` | 2 | haptics, third-party | right place; licences beside it |
| `Plugins/Android` | < 1 | `AndroidManifest.xml`, `SecureKeyStore.java` | right place (Unity requires it) |
| `Settings` | < 1 | URP assets | template leftovers: `SampleSceneProfile.asset`, `Project Configuration/{SampleScene.unity, SampleScene.scenetemplate, SceneTemplate_RotateCube.cs, TemplateImage.png}` |
| `XR` | < 1 | XR management (fixed location) | keep |
| `AddressableAssetsData` | < 1 | groups | voice groups committed, their clips and `.meta` ignored |
| `StreamingAssets` | < 1 | generated | §4 |
| `Resources` | 0 | — | empty, `.meta` in git |
| `UI Toolkit/UnityThemes` | < 1 | Unity's runtime theme | keep (Unity creates it) |
| `DefaultVolumeProfile.asset` | < 1 | URP | loose at the root |

### Findings
- **Verified**
  - `LR/MediaAssets` (31 MB) and the three empty copies: unreferenced.
  - `LR/MarkerAssets/Resources/MarkerSymbols/test_wall_IconLibrary.asset`, `Wall_IconLibrary.asset`: no GUID or name reference (the wall uses `living_room_IconLibrary`, `LR/Data/markers.json:149`).
  - `Resources/` in own code: Services (theme, cues, stock media), Card (materials), LivingRoom (all card media, the app's words, symbols). Only LivingRoom's is misuse by size and purpose.
  - Build scenes: only `LivingRoomScene` enabled; a disabled entry points at a missing `Assets/Scenes/SampleScene.unity` (`ProjectSettings/EditorBuildSettings.asset`). The six gallery scenes are not in the build.
  - `TileStories/TileStories.slnx` is tracked (generated by the IDE; `.gitignore:53` covers `*.sln` only) and shows as modified.
  - `TileStories/TileStories/TestEvidence/`: a stray nested folder (a run started from the wrong directory).
  - Local only, ignored: `TestEvidence` 1013 MB, `SourceMedia` 559 MB, `Builds` 261 MB.
  - No `.meta` without a file and no file without a `.meta` under `Assets/` (scanned).
  - Packages unpinned: Immersal `imdk-unity.git` (no tag), MCP `#main` (`Packages/manifest.json`).
  - Framework names a wall in the Editor: `EditorPaths.DefaultWall = "LivingRoom"` and its card strings path (`F/PoiEditor/Editor/EditorPaths.cs:32-35`), read by `F/Services/Editor/Fonts/ShippedTextCharacters.cs:21,36`.
- **Suspected**
  - Voice groups on a fresh clone: the committed group assets list GUIDs of files whose `.meta` is ignored → dangling entries until the importer runs again.
  - Stale root `.csproj` for XR Interaction Toolkit samples (the package is not in the manifest): generated, ignored, harmless.
  - Font assets: 27 static atlases in the build; size to read from the next build report against the 150 MB budget.
  - No Lab-only media found inside `Assets/` (not checked file by file against the Lab's media list).

### Target
```
Assets/
  Framework/<Domain>/…        as _6.0 §1; assets beside their view; Resources/ = a short ratchet list (boot assets only)
  Apps/<App>/                 §1's tree; only walls that exist (LivingRoom, Panorama); no Resources/ after M3
  Plugins/                    third-party + native bridges only (as today)
  Settings/                   URP + volume profile; no template leftovers
  TextMesh Pro/  XR/  UI Toolkit/  AddressableAssetsData/     Unity-owned locations, untouched
  StreamingAssets/            generated, ignored (§4)
```
- No `Assets/Resources`, no loose asset at the root, no script or document that is not Unity's inside `Assets/` (tools → `tools/` or the kit).

### Migration (ordered clean-up)
| # | What | Risk | When |
|---|---|---|---|
| 1 | `LR/MediaAssets` → `SourceMedia/LivingRoom/`; delete the empty `MediaAssets` trees + `Apps/TestWall`, `Chafariz`, `Mural` (or keep the last two as empty names for M14: `_6.0:157`) | none (0 references) | F0 window, Architect, git only, Unity idle |
| 2 | Untrack `TileStories.slnx`, ignore `*.slnx`; delete `TileStories/TileStories/`; `.gitignore` whole `StreamingAssets/*/` | none | same commit |
| 3 | Delete `Settings/Project Configuration/*`, `SampleSceneProfile.asset` (after a GUID search), the dead build-scene entry, `Assets/Resources`, the empty `PoiEditor/Tests/EditMode/MarkerAssets` | low | same window |
| 4 | Delete the two unused icon libraries; move `generate_card_audio.py` to `tools/` | low | same window |
| 5 | Pin Immersal and MCP to a commit in `manifest.json` | low; avoids a build changing by itself before the pilot | before the pilot build |
| 6 | A guard: no `Resources` folder under `Apps/**` or a new one under `Framework/**` (ratchet list of today's five) | none | F0a2 guard form, or M2a |
| 7 | LivingRoom media → `Content/Media` + records + Addressables | authored data: tested migration | M2 |
| 8 | Map → `Content/Tracking`; symbols → `Content/Symbols`; `DefaultVolumeProfile.asset` → `Settings/` | GUID-safe moves with `.meta` | M3 |
| 9 | `EditorPaths.DefaultWall`: the wall picker (M2c) replaces the constant | low | M2c |
| 10 | Voice groups: generated by the importer at build, or the clips committed through LFS (Decision 6) | low | M5 |
| 11 | Font atlases: LFS for `**/Fonts/**/*.asset`, or dynamic atlases for the display cuts | re-add of 27 files | M15 size pass |

---

## Ranked actions

**Before more domains land**
1. **F0a:** `Scope` (App | Wall) on the family descriptor + the folder through a resolver (§2). One enum, no data change.
2. **F0a:** the one bake step follows the build's walls for every family and wipes stale wall folders (§4).
3. **Plan text now** (`_6.0` §1, §3; `files.md`; `DOMAIN_TEMPLATE.md`): §1's tree and six-line rule; one owner per file (`experiences.json` split, `find.json`, cues in `sound.json`); app documents never on `WallConfigData` nor read through `session.Config`.
4. **Decide the interface-word storage** (Decision 2) before kit part 3.
5. **Word cells as the only shape for new visitor text**, with a guard, before M2a writes its records (§3).
6. **Clean-ups 1-4** (§5): zero-reference deletions and ignores, one git-only commit.

**With M2**
7. Media records + `Content/Media/<home>/` + generated Addressables groups; LivingRoom's media and `wall.json` migrated with tests; the video spike first.
8. Card texts → cells (`place` 1 → 2), per-domain word files, the importer split by owner, no cross-language fallback, Missing translations + export / import.

**Can wait**
9. M3: `WallConfigData` split, names → cells, tracking and symbols under `Content/`.
10. M4: `time.json` words → cells. M10: `find.json`. M14: several walls per app. M15: fonts.

## Decisions for the developer

1. **Is each folder under `Apps/` its own app?** Today the app's settings (looks, later profiles, screens, sounds) are saved inside each wall. With LivingRoom and Panorama that means two sets.
   - Recommended: **yes, one app per folder until M14.** LivingRoom keeps stable settings for the tests; Panorama holds the real app; "Start from a kit" copies them later. The code only has to keep app files separate from wall files (ranked action 1).
2. **Where do the app's own words (buttons, titles, hints) live?** The plan says Unity's Localization package. It stores them in big tables with their own editing window.
   - Recommended: **our own small file per domain** (the mechanism the card already uses), each word tagged with its UI element and edited only on that element's foldout. One export for a translator covers these and the content. Costs: we give up the package's plural helper (the Lab already has its own).
3. **What is the "missing translations" list allowed to do?** It shows, per owner, what a language lacks.
   - Recommended: **read-only, each line opens the owner's row.** Drafting with AI stays in the word's own box.
4. **Media folders by owner, not by type.** A place's pictures, video, 3D model and audio together in `Content/Media/places/<id>/`; things several places share in `Media/wall/`; unpicked drafts and originals outside Unity in `SourceMedia/`.
   - Recommended: **yes.** "Draft" or "approved" is a field on the media's record, not a folder.
5. **Old and empty folders.** `LivingRoom/MediaAssets` (31 MB, nothing uses it) and the empty `Chafariz`, `Mural`, `TestWall`.
   - Recommended: **move the 31 MB to `SourceMedia`, delete the empty ones** (M14 creates a second wall from a kit anyway).
6. **Rendered voice clips and git.** They are kept out of git (regenerated from the words), but the list Unity uses to pack them is in git and points at files another computer does not have.
   - Recommended: **keep the clips out of git; make that list generated too** (the importer rebuilds it at build time), with the backup copy as today. Alternative: commit the clips through LFS (about 270 MB per voice set at the Panorama's size, estimated).
