# Time layer: Lisbon through time, framed on the wall (study, DRAFT 2026-12-14)

Status: **draft for the Architect and the developer to decide on**. It is not content and not a plan.
It extends `_4.8_Timeline_Study.md` (axes, stops, "watch the city grow") and `_4.10_Map_Overlay_Study.md` (geo registration).
Data in this folder: `time_layer.json` (213 places), `time_layer_places.csv`, `state_counts.csv`, the previews and `tools/`.

---

## 1. The idea in one paragraph

A year slider on the wall. The panel shows Lisbon **c. 1700**. The slider lets the visitor move the city's state from the
Roman town to today. Every marker on the wall takes the state of its place in the chosen year: not yet built, being
built, standing, damaged, ruin, lost. Places the painting cannot show (Amoreiras, Estádio da Luz, Ponte 25 de Abril,
Parque das Nações) appear **around** the panel: in a sky band above it, a river band below it, and pins past its ends.
The painting stays the anchor. The slider adds the city before it and after it.

**Verdict: worth doing, with three conditions.**
1. **Honest about gaps.** "Unknown" must be a visible state, never a silent "standing". Today 103 of the 150 wall
   places have no known fate after 1755. See §6.
2. **Few markers at a time.** Show the places that change around the chosen year. Do not show all 213 at once (§5.2).
3. **City places outside the panel are positioned approximately.** The painting is not a map (`_4.10`). The fit in §4
   is good enough for "roughly here, beyond the horizon", not for a pin on a street.

---

## 2. What others do (prior art) and what we take from it

| Project | What it does | What we take |
|---|---|---|
| [Venice Time Machine / Time Machine Europe](https://www.timemachine.eu/) | A 4D model of Venice, 900-2000, built from archives; shown at the 2018 Architecture Biennale | Places as **entities with a lifecycle** and documents behind every state |
| [NYC Space/Time Directory](https://spacetime.nypl.org/) | "Google Maps with a time slider" over historical maps | The **slider as the main control**, and data open for reuse |
| [OldMapsOnline TimeMap](https://www.oldmapsonline.org/) / [Chronas](https://chronas.org/) | Year slider with rulers, battles and people on a map | **People and events** as layers on the same timeline |
| [Histropedia](https://www.histropedia.com/) | Timelines built from Wikidata | **Wikidata as the backbone** for dates and links |
| City & Spectacle (Univ. Évora / CHAIA) | A virtual model of Lisbon before 1755, including the Royal Opera House | **Lost places** shown as they were; the Ópera do Tejo (open only 7 months) is our strongest "lost" story |
| Lisboa Story Centre (Terreiro do Paço, 2012) | The city's history from its founding to today, with 1755 as the centre | The **1755 sequence** as the dramatic peak |
| Re.City and similar | Time slider 1800-2000 on city views | Before/after **wipe** on the same view |
| AR "five epochs" studies; STQRY-style guides | AR on site with a few fixed periods; a historical figure as the guide | **Fixed stops** beat a free slider for first use; a **person as narrator** holds attention |

Lesson across all of them: the wow comes from **change you can see on a place you recognise**. A list of dates does not do it.

---

## 3. Dimensions (what a place carries)

| Dimension | Values (draft) | Where in the JSON |
|---|---|---|
| Time | lifecycle events: `built_start, built, built_end, opened, founded, extended, altered, restored, rebuilt, function_change, damaged, ruin, destroyed, demolished, replaced, closed, moved, renamed, listed, event, attested` | `places[].lifecycle[]` |
| State (derived) | `not_yet, unknown_before, under_construction, standing, damaged, ruin, gone, fate_unknown` | computed; `places[].state_at` for 8 sample years |
| Kind | building, square, street, district, bridge, landscape, viewpoint, monument, transport, venue | `place_kind` (city places) |
| Domain / category | the 6 LivingRoom categories plus `public_space, culture, commercial, leisure, landscape, transport, monument` for the city | `category` |
| Style | 13 styles, Roman to contemporary | `styles[]`, `place.style` |
| Era | 14 eras, prehistory to today | `eras[]` |
| People | 36 people, each anchored to places and to one "moment" year | `people[]` |
| Events | 36 dated city events (military, political, commercial, cultural, disaster, social) | `events[]` |
| Evidence | `panel, kit, wd, curated` on every dated fact | each event's `evidence` |

**The rule that matters:** a place's state in a year is **derived** from its events. It is never stored per year.
This extends `_4.8`'s `Built` / lost-year pair into a full lifecycle. The kit schema's `built` (strings), `lost_in` and
`today {state}` become lifecycle events. The mapping is listed in §8.

**State rules (implemented in `tools/build_time_layer.py`):**
- `built_start` gives `under_construction`. `built`, `built_end`, `opened`, `rebuilt` and the like give `standing`.
- `damaged` shows for 25 years, then falls back to `standing`. ASSUNÇÃO: a stand-in until each repair has a date.
- `destroyed`, `demolished`, `replaced`, `closed` give `gone`. `ruin` stays a ruin even after a museum moves in
  (the Carmo case).
- A wall place whose first fact is the panel is `unknown_before` before 1700. It stood by 1700, but we do not know
  since when.
- A wall place with no fact after 1755 becomes `fate_unknown` 25 years later. It is drawn as a ghost with "por
  investigar". It is never drawn as standing.

---

## 4. Positions: the wall, the sky band, the river band, the edges

City places have only coordinates. To put them "behind" the painting:
1. **Match** wall places to Wikidata. 1209 items near the riverfront were matched by name, with an along-river order
   check and a manual review: 47 accepted, 5 rejected as a different place, 3 used as "successor on the same site". The
   list is in `tools/wall_wd_match.json` and `match_rule` says how each was decided.
2. **Fit** geo to panel on 42 pairs:
   - x is a monotone PCHIP of the distance along today's riverfront, from Algés.
   - y = -11.74 ln(m inland) + 116.3.
3. **Leave-one-out error:** x median 18 cm (0.8 % of the panel), p90 83 cm, max 184 cm; y median 10 cm.
   - Good enough to say "in this stretch of the city", and the panel itself bends the riverfront that much.
   - Not good enough to pin a street.
4. **Bands for what the painting cannot show:**
   - **sky** (more than 1.5 km inland): above the panel top, on the **same meridian** ("straight north of this part of
     the wall"). Examples: Luz, Colombo, Alvalade, Gulbenkian, Marquês, Túnel do Marquês, airport.
   - **river** (on the water or the south bank): below the panel. Ponte 25 de Abril lands at x 762, just west of the
     painted Ponte de Alcântara at 807. Cristo Rei lands opposite Alcântara.
   - **edge_east** (east of Xabregas): a pin drawer at the east end, with the distance. Parque das Nações 4.1 km, Torre
     Vasco da Gama 4.9 km.

The preview `preview_wall_by_year.jpg` shows 1300, 1750, 1756 and 2026 with these bands.

**Known limits:**
- The shoreline is today's. The 1700 riverfront was further inland (landfill in the 19th and 20th centuries).
- A place that **moved** (the University; the National Library) needs one position per period. The draft starts those
  places where they are today and keeps the older history in the event text.

---

## 5. Making it "wow" on the wall (UX ideas, ranked)

### 5.1 Fixed stops first, slider second
Start with **8 stops**, each a scene with one sentence and an animation:
- 1147 Conquista
- 1500 Lisboa do mundo
- c.1700 O painel (home)
- 1755 manhã de 1 de Novembro
- 1758 Baixa nova
- 1910 República
- 1974 Abril
- 2026 Hoje

The free slider comes after them, for the curious. This matches `_4.8`'s stops and the AR-epochs finding. A free
slider alone is a toy. Stops tell a story.

### 5.2 Show change, not everything
For year Y, emphasise the places with an event within ±10 years: pulse, glow, a short label. Dim the others to small
dots. 213 labels at once breaks the LOD rules of `_2.3`. A per-year "what changed" list doubles as the screen-reader
view.

### 5.3 The 1755 sequence (the peak)
Scrub through 1 Nov 1755: the earthquake (09:40), the tsunami, then the fire over 5 days. `time.json` v2 already has
zoom stops for this.
- Markers crack (`damaged`), then turn to outlines (`destroyed`).
- The Ópera do Tejo is the punchline: opened 31 Mar 1755, gone 7 months later.

### 5.4 Ghosts and successors
A lost place keeps a **dashed outline** on the panel and points to its successor: Paço da Ribeira to Praça do Comércio,
Paço dos Estaus to Teatro D. Maria II, Hospital de Todos-os-Santos to Praça da Figueira. "Here stood…" is the strongest
hook in heritage apps.

### 5.5 The city beyond the frame
After 1850 the **sky band fills up**: avenues, stadiums, towers. After 1966 the bridge appears in the river band. In
1998 the east pins light up with the Expo. The visitor *sees* the city outgrow the painting. That is the answer to the
"representação real e global da cidade" idea: the panel is the frame, and time pushes the city past it.

### 5.6 Lenses (one dimension at a time)
Filter chips:
- Religioso, Militar, Poder, Comércio, Cultura, Transporte.
- **Estilos** colours the markers by style, so Manueline Belém and Pombaline Baixa stand out.
- **Pessoas** shows portraits on their places at their "moment" year.

Keep one lens at a time.

### 5.7 People as narrators
One guide per era, speaking on their own place:
- Afonso Henriques at the castle (1147)
- D. Manuel at the Paço (1500)
- Pombal at the Baixa (1755-58)
- Pessoa in the Chiado (1914)
- Salgueiro Maia at the Carmo (1974)

People are anchored to places in `people[].places`. Write their lines as narration, not as invented quotes from real
people.

### 5.8 Counters and the curve
A small counter: "1756: 13 lugares perdidos". `chart_states_over_time.png` is the curve behind it. It also shows the
research gap (the grey line). Do not ship the grey line as content.

### 5.9 Before/after wipe on the printed faces
On a printed face, a vertical wipe between "c. 1700" and "hoje" for the same stretch. Needs a modern photo or render
of the same view. Open: the source and the rights.

---

## 6. Data quality: what is solid and what is not

| Evidence | Facts | Meaning |
|---|---|---|
| `panel` | 150 | Seen on the panel c. 1700 (one per wall place) |
| `kit` | 8 | 1755 badges with sources from the kit / drafts |
| `wd` | 78 | Year from Wikidata. Includes "exists today" for matched items with no end date. **Check before shipping**: known Wikidata slips include São Bento inception 1938 (a refurbishment) and civil-parish items standing in for churches (excluded) |
| `curated` | 145 | Written in this session from general knowledge. **TO VERIFY**, year and wording |

**Gaps, in priority order:**
1. **103 wall places with no fate after 1755.** Source per place: SIPA / monumentos.gov.pt, DGPC, Lisboa Aberta
   (CML), and the kit's `today {state, wikidata}`. Each answer becomes one lifecycle event.
2. **131 wall places with no start date.** Same sources. Founding dates of convents and palaces are usually known.
3. **1834 (end of the religious orders)** changed most convents. Add a `function_change` per convent **only with a
   source**. The draft does not assume it.
4. The 20 curated hero lifecycles (`WALL_LIFE` in `tools/time_curated.py`) need a source line each before they become
   content.

---

## 7. Open questions for the developer

1. **Scope of "beyond the wall":** the draft has 63 city places. Is the target about 60 curated places, or a much
   larger Wikidata pull (331 items with sitelinks ≥ 5 are in `tools/wd_lisbon.json`)?
   - Recommendation: curated about 60-100.
   - Reason: quality and LOD. The large pull is noise without curation.
2. **Deep time before 1147:** there is almost nothing on the panel. Show Olisipo as a **map overlay** (`_4.10`) or as
   a few sky/hill ghosts (theatre, cryptoportico, Cerca Moura)?
   - Recommendation: ghosts plus one era card.
3. **Sky band in AR:** above a real wall there is a real ceiling or more wall. Is 30-40 cm of virtual band above the
   print acceptable at home (LivingRoom)?
   - Alternative: city places float **in front of** the wall at reduced size.
4. **People:** portraits need images with clear rights. Use initials and silhouettes until then?
5. **The slider's range:** 1147-2026 (as in `_4.8`), or from -138 (Roman)?
   - Recommendation: 1147 as the start, with "antes" as one card that opens the deep-time eras.

---

## 8. Mapping to the current data (for the implementer)

| Today (kit / `_4.8`) | Time layer |
|---|---|
| `place.built` (strings) | lifecycle `built` / `built_start` / `built_end` (int year + `approx`) |
| `place.lost_in` | lifecycle `destroyed` / `demolished` / `replaced` |
| `place.today.state` (standing/altered/gone/ruin) | last lifecycle event + derived state at the current year |
| `place.has_status` + 1755 badge | lifecycle `damaged` / `destroyed` at 1755 (evidence `kit`) |
| `time.json` stops | `eras[]` + the 8 stops in §5.1 |
| (new) | `people[]`, `events[]`, `styles[]`, `position.band` (wall / sky / river / edge_east) |

City places reuse the place schema with `position.band` and `geo`. Lifecycle stays one list, so Editor rows can edit
it as a table (one row per event).

---

## 9. Files

| File | What |
|---|---|
| `time_layer.json` | All of it: meta, eras, events, people, styles, `state_counts`, 213 places with lifecycle, position and `state_at` |
| `time_layer_places.csv` | One row per place, with its lifecycle in one cell, for review in Excel |
| `state_counts.csv` | Number of places per state, per year |
| `preview_wall_by_year.jpg` | The panel at 1300, 1750, 1756 and 2026 |
| `chart_states_over_time.png` | The curve from §5.8 |
| `tools/time_curated.py` | Curated eras, events, people, styles, hero lifecycles and city places (edit here) |
| `tools/build_time_layer.py` | Builds the JSON and CSV and runs the checks (unique ids, people and events point to real places) |
| `tools/geo_to_wall.py`, `tools/match_wall_wikidata.py` | The geo fit and the Wikidata matching |
| `tools/render_time_previews.py` | The previews |
| `tools/wall_wd_match.json`, `tools/wd_*.json` | Wikidata snapshots (2026-12-14) used by the tools |

Rebuild: run `match_wall_wikidata.py`, then `build_time_layer.py`, then `render_time_previews.py`, all with Python 3,
numpy, scipy, Pillow and matplotlib. The tools' paths point to the cloud workspace. Edit the constants at the top of
each tool to rerun locally.
