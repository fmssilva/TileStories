# The printed dev wall: faces and the first POI set

**Start at `HANDOFF.md`** (paths, frames, the draft data, what to ask). This file is the detail: the selection, the checks and the 1755 sources.

Built 2026-12-12 in a planning chat. This is a hand-off: the Architect decides the round that uses it.
Kit context: `../README.md` (the `_6.5` kit) and `../full_wall_images.md`.

## 1 · What was printed, and why the kit's sections do not match it
The developer printed **v1 zone C** and **v2 zones A and B**. The kit's three sections (`zones/*.json`, `wall.json › faces`) were made for **v3**, which was not printed.

- **Where the prints are.** They were located in the panel frame by template matching against the full rectified wall (`SourceMedia/Panorama/wall_full/`).
- **v1 was not rectified.** It is a uniform scale of the raw photo, so its own face-local cm are exact for the print. Its panel x is approximate (±1 cm).

| Face id | Print (PDF) | Panel x (cm) | Size (cm) | Match score | Sheets |
|---|---|---|---|---|---|
| `print_v1_c` | `TileStories_ZonaC_A3_12folhas.pdf` (v1) | 1919.9 → 2040.2 | 120 × 114 | 0.83 (not rectified) | 3 × 4 |
| `print_v2_a` | `TileStories_v2_ZonaA_A3_24folhas.pdf` | 303.9 → 543.9 | 240 × 114 | 0.988, scale 1.000 | 6 × 4 |
| `print_v2_b` | `TileStories_v2_ZonaB_A3_24folhas.pdf` | 894.2 → 1134.2 | 240 × 114 | 0.977, scale 1.000 | 6 × 4 |

**Assumption.** "v2 centre and left" was read as A (Belém, west) and B (Santos). C was the v1 print. Confirm with the developer.

**Consequence.** `wall.json › faces` and `zones/*.json` need these three faces instead of the v3 ones.
- **Which kit places sit on a print.** 12 of the kit's 21 have their centre on one:
  - v2-A: Torre de Belém, Quinta do Duque de Cadaval, Bom Sucesso, Jerónimos, Ponte do Ribeiro de Algés.
  - v2-B: the Duques de Aveiro palace, São Bento, Noviciado da Cotovia.
  - v1-C: Castelo, Sé, Terreiro do Trigo, Alfândega das Sete Casas (its box is cut by the print's right edge).
- **The frames agree.** For the 9 places in both sets, this set's panel centres match the kit's `places.csv` within ±0.3 cm, the v1 print included.

## 2 · Files
| File | What |
|---|---|
| `printed_dev_wall_pois.json` | `faces[]` (above) and `places[]`: id, site id, PT and EN names, category, level, 1755 badge with its evidence, partial flag, the box and centre in **face cm** and **panel cm**, the sheet (L row - C column), history, why chosen |
| `printed_dev_wall_pois.csv` | The same, `;` with decimal commas, UTF-8 BOM (like the kit's CSVs) |
| `print_v1_c_pois.jpg`, `print_v2_a_pois.jpg`, `print_v2_b_pois.jpg` | Each print at 11 px/cm with the 40 × 28 cm sheet grid, each POI's box in its category colour and a numbered dot sized by level |

**The frames.** Face cm: x right from the print's left edge, y down from the panel's top (the print's top). Panel cm: the `_6.5` panel frame, so `panel_x = face.x0_cm + face_x` (v1: × 1.003).

## 3 · The selection (26 POIs)
Every box was checked against the image (contact sheets of each candidate) and lands on the right building.

| Face | Level 1 | Level 2 | Level 3 | Level 4 | Level 5 |
|---|---|---|---|---|---|
| v1-C (8) | Castelo (military), Sé (religious) | São Vicente de Fora (partial), Conceição Velha | Limoeiro (royal_government), Terreiro do Trigo (squares_landscape) | Casa das Carnes (economic), Santa Mónica | - |
| v2-A (9) | Torre de Belém (military), Jerónimos | Quinta do Duque de Cadaval (residential) | Bom Sucesso, House of the Tower's Governor (royal_government), Quinta dos Condes de Santa Cruz | Quinta da Praia, Ponte do Ribeiro de Algés (infrastructure) | Ermida de Santo Cristo (3 × 4 cm) |
| v2-B (9) | São Bento da Saúde | Noviciado da Cotovia, Palácio de Santos (residential), Santos-o-Velho | Bernardas, Esperança, Tercenas de Santos (economic) | Palácio Almada Carvalhais | Cruz de Buenos Aires (squares_landscape) |

**What the set covers on purpose:**
- **Every category on a print.** The seven categories (the six plus `squares_landscape`) all appear. v1-C alone has five.
- **Every level.** Six level-1 hubs, at least two per face, plus one or two level-5 tiny targets.
- **Clusters for displacement.**
  - Torre and the Governor's house.
  - Jerónimos and Quinta da Praia.
  - Santos-o-Velho and Palácio de Santos (overlapping boxes).
  - Esperança with four unselected neighbours: Inglesinhas, Francesinhas, Machadinho, Duques de Aveiro.
  - Limoeiro and Santa Mónica.
- **Odd shapes.** Long and thin (Tercenas 55 × 4 cm, the Algés bridge 21 × 3 cm), tiny (Santo Cristo, Cruz de Buenos Aires), and a POI cut by the print edge (São Vicente).
- **All four badges.** destroyed (Conceição Velha), partial (the heroes), unknown (the rest).
- **Then-and-now stories.** São Bento became the parliament, the Noviciado became the Colégio dos Nobres and then the Politécnica, the Palácio de Santos became the French Embassy.

**Mapping from the site's categories.** The site encodes them as the polygon `FILLCOLOR`:

| Site colour | Site category | Wall category |
|---|---|---|
| orange | Civil | `royal_government` or `residential` |
| purple | Religiosa | `religious` |
| green | Militar | `military` |
| brown | Equipamentos | `economic` or `infrastructure` |
| black | Outros | `squares_landscape` |

## 4 · The 1755 badges: evidence
`sourced` = checked on 2026-12-12. `TO RESEARCH` = set to `unknown_damage` because nothing was looked up, not because history says unknown. Research these before the content round.

| Place | Badge | Source (summary) |
|---|---|---|
| Torre de Belém | partial_damage | Survived; the barracks over the inner cloister were destroyed (Google Arts & Culture, Tower of Belém "500 years of history") |
| Jerónimos | partial_damage | "without much damage: only the balustrade and part of the high choir were ruined" (Wikipedia; also WMF) |
| Castelo / Alcáçova | partial_damage | Walls "gravemente danificadas desde o terramoto" (Infopédia); the Alcáçova "severely damaged" (castelodesaojorge.pt). The palace alone could read as destroyed; decide |
| Sé | partial_damage | Listed among the damaged churches (Wikipedia, 1755 Lisbon earthquake) |
| São Vicente de Fora | partial_damage | Same list |
| Conceição Velha | destroyed | "quase completamente destruída"; the Manueline portal reused (VisitPortugal) |
| São Bento da Saúde | partial_damage | "extensive damage" in 1755; parliament since 1834 (Wikipedia, Palácio de São Bento; ancient-history-sites) |

**History lines** (in the JSON, not yet card text): the Noviciado became the Colégio dos Nobres in 1761 and the Escola Politécnica in 1838 (Infopédia). The Palácio de Santos has been French government property since 1909 (Time Out, DN).

## 5 · Findings for the Architect
1. **Marker sizes do not fit the Panorama.** LivingRoom's levels are 30 / 20 / 15 / 10 / 7 cm, but the Castelo's box is 12 cm tall, the Sé's 20, and an azulejo 14.3 cm. A level-1 marker would hide its own building and its neighbours.
   - Suggested Panorama levels (ASSUNÇÃO, to try on the print at 1 to 2 m): 9 / 7 / 6 / 5 / 4 cm.
   - The Panorama gets its own `markers.json`, so LivingRoom is untouched.
2. **PT category labels are English** in `Apps/LivingRoom/Data/markers.json`: Religious, Military, Residential, Economic and Infrastructure have `pt` = the EN word. Suggested: Religioso, Militar, Residencial, Económico, Infraestrutura.
3. **`squares_landscape` also holds landmarks.** The site's "Outros" are 3 squares and quays plus 4 crosses and arches (Cruz de Buenos Aires, Cruz da Pedra, Cruz de Pau, Arco do Chafariz de Dentro). A label like "Squares & landmarks" / "Praças e marcos" fits better than "landscape". The key need not change.
4. **The Sé's site box is too wide** (x 13.6 to 60.7: the towers plus the houses to the right). The set uses 13.6 to 35.5 (INTERPOLADO, checked on the preview).
5. **Wide boxes.** The Jerónimos (47 cm) and the Quinta do Duque de Cadaval (57 cm) are wide. Use the centre as the marker and the box as the region.
