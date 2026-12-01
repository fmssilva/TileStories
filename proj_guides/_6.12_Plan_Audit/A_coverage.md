# A · Coverage audit of the Unity plan (2026-12-01)

- Question: do `_6.0` (§4 table + all sections) and the kits (`_6.3`, `_6.6`, `_6.8`, `_6.9`, `_6.10`) give every Lab feature a milestone, in a sound order?
- Read: `_6.0`, `DOMAINS.md`, `EditorIndex.json` (74 nodes, 515 rows, `block` fields), `_4.12`, `_4.11` §4/§8.13/§10, `_4.1.7`, `plan.md` §3/§7, Lab `src/`, `_7.0` M2 briefings, `__Architect_Todo.md`, `_0_work_plan.md` §13.
- **covered** = a §4 row or a kit · **implied** = a §1 folder word, a §8/§9 line, a briefing or the to-do · **MISSING** = nowhere.
- Key finding: plan.md §7 had 14 granular milestones (M0-M13); final §4 compressed them to `M4-M7` + `M9+` and dropped items on the way (tokens, mascot, markers' new rules, perf gates). The design-system step 0 exists only in `M2_design_system.md` §5 + `__Architect_Todo.md`, not in §4.

## 1 · Coverage matrix

### 1.1 Design system and UI (cross-cutting)
| # | Feature / group | Source | Milestone | Status |
|---|---|---|---|---|
| 1 | Tokens G1-G43: 290 names, 4 cells, 10 knobs / 26 options, tints, shadows, layers, sizes | `_4.1.7` §3; `theme.js`; 1.2 | §1 "Ui/ (theme…)"; §9; briefing step 0 | implied |
| 2 | Playful light + dark cells (0 in Unity), 98 proposed + 13 approved values, 20 awaiting | `M2_design_system.md` §1 | briefing step 0.1 | implied |
| 3 | Text steps S/M/L/XL as tokens; Reduced/Cut duration sets | theme.js; kit `TextStepRule` | M2 (rule); tokens: step 0 | implied |
| 4 | Component kit: 23 app components + 7 card parts | `components/`; 1.2 › Components | §1 "shared components"; briefing 0.4 | implied |
| 5 | Playful shape: 34 hand-drawn 9-slice frames, shadow sprites, aurora | `components/frames.css` | briefing step 0.3 | implied |
| 6 | Fonts: Fraunces, Fredoka (UITK + Halo atlases) | 1.2 › Fonts | briefing step 0.3 | implied |
| 7 | UI icon set, stroke 2/3 px by style; Playful doodles (later, M2) | 1.2 › UI icons; `core/assets.js` | none (step 0.3 omits icons) | MISSING |
| 8 | Motion tokens (8 durations, 3 eases, spring) + shared enter/exit presets (`UiMotion` Rise/Pop/Fade + exit Fade) | `core/effects.js`, `services/motion.js`; 4.4 | M2 "effects"; presets only briefing 0.5 | implied |
| 9 | MotionRule (follow/calm/reduced, 14 kinds), Calm, Reduce Motion | kit `_6.8` | M2 | covered |
| 10 | Effect rules: gate, resolver, budget 25, kinds, costs | kit `_6.8` part 2 | M2 | covered |
| 11 | Theme per wall, slot by slot (D23) | 3.1.1 › Theme | M3 (node); generator must allow it | implied |
| 12 | Component gallery (4 roots) = Phase A owner of every look | §6; briefing 0.6 | §6 rule only | implied |
| 13 | `UiKitGuardTests` (no literal colour/px; ratchet ~166 px lines, ~148 `Color(...)`) | briefing 0.8 | none in §4 | implied |
| 14 | Glass: dense tint now, camera blur spike | briefing Q3 | none | MISSING |
| 15 | Four formats (phone/tablet × portrait/landscape); pilot tablet = centred phone layout | `screen/device.js`; §9 | §9 test rule; no row | implied |

### 1.2 Services
| # | Feature / group | Source | Milestone | Status |
|---|---|---|---|---|
| 16 | Profile, scope cells, scope bar (0.2), defaults (1.1), Expert/Fun, Depth Quick/Normal/Deep | 4.12 §1; kit | M2 | covered |
| 17 | Interface words → Localization; content words as cells; grammar packs; locale | 8.1; kit | M2 | covered |
| 18 | Terms (eras, interests, short names) 8.2; Texts check + export/import 8.3 (translators' round trip) | EditorIndex 8.2-8.3 (block M2) | M2 "words" | implied |
| 19 | Alt text + captions, Ready for visitors | 8.1; briefing 2.17 | briefing only | implied |
| 20 | Text size (device font scale → step) | kit Q5 | M2 | covered |
| 21 | Screen reader (TalkBack; 0 Unity files) | §8; work plan Stage 1 exit | §8 checklist only | MISSING |
| 22 | Explore without camera; flat wall on a phone without AR | §8; briefing 2.14; 1.3 › Main AR screen | none | implied |
| 23 | Media records, library, review queue, credits page, Ready rule | 5.1; kit part 2 | M2 | covered |
| 24 | Media looks 5.2 (by kind, time-of-day, map layer, chalk, carousel order, video options); 5.3 stock | EditorIndex 5.2-5.3 | M2 node; views later | implied |
| 25 | Packs: Essential/Full/Showcase, Downloads, Wi-Fi rule, offer before the visit | 1.5, 5.5; briefing 2.16 | M0 spike 3; M1 voice pack; M2 row silent | implied |
| 26 | Offline + slow network, system notices, outbox queue | briefing 2.13; `services/network.js` | M2 "offline rules" | covered |
| 27 | UI sounds, cues, mix (AudioMixer "UI" group) | 1.4; briefing 2.15 | §1 "audio"; M2 row silent | implied |
| 28 | Haptics (0 Unity files) | 1.4 | §1 "haptics" | implied |
| 29 | Audio interruption: phone call, Bluetooth, audio focus | work plan Stage 2 exit | none | MISSING |
| 30 | Voice service, Addressables voice packs, live voice, device fallback | M1; kit `_6.10` | M1 + M4-M7 | covered |
| 31 | Speech input (search mic, spoken Ask) | `phone/lab-mic`; SpeechInput | §1 "speech" | implied |
| 32 | Policy 1.5: what plays at once, Comfort, device tier / battery saver | 1.5 | M2 node; tier = spike | implied |
| 33 | Consent, metrics, one event schema | kit | M2 | covered |
| 34 | Each domain's metric events (card opened, route, scene, keepsake, error) | 4.12 §12 flow | recipe silent | implied |
| 35 | Crash reports + log discipline (`DevLog`, one tag, ratchet) | §4 | M1 + M2 | covered |
| 36 | Visitor saves (profile, My list, StoryMemory, album, saved place, route stack) | §1 "saves"; `_4.11` §4 | none named | implied |
| 37 | Offer pace, secret store (dev-build Ask key) | kit `_6.10` | M4-M7 | covered |

### 1.3 App shell and screens (1.3)
| # | Feature / group | Source | Milestone | Status |
|---|---|---|---|---|
| 38 | Start, Hello › Choose ("Who's exploring?"), consent, Settings, You, Help and about | 1.3; `screen/*` | M2 "the screens" | covered |
| 39 | Router, AppBoot, rig prefab (one Host per domain) | §1 | none named | implied |
| 40 | Main AR screen: action bar look (1.2/1.3), mini player place | 1.3 | M2 node | implied |
| 41 | Edge pointers (off-screen places), ✦ guide button + Azu beside it | `world/pointing.js`, `guide-button.js` (current Lab round) | none | MISSING |
| 42 | Explore menu (tours, games, stories, moments; order by audience) | 1.3; briefing 2.19 | M2 screens; content M4-M9 | implied |
| 43 | On tap (≤ 5 buttons in the world, words in Aa) | 1.3; kit `_6.9` OnTapRule | M3 | covered |

### 1.4 Wall, time, map, find, card
| # | Feature / group | Source | Milestone | Status |
|---|---|---|---|---|
| 44 | Faces (U), sections, zones, tiled wall copy, AR states, look-away | kit `_6.9` | M3 | covered |
| 45 | Tracking: Immersal per zone, ref photo, QR, fine-lock | 3.1.2; spike 1 | M0 + M3 | covered |
| 46 | Markers base (2.1-2.5: categories, levels, labels, LOD, displacement) | Unity built | built | covered |
| 47 | Markers new: numbers, topic rank, condition scale + default badge, Through time, caption anchors, under the river | 2.3, 2.4, 2.6, 3.1.5; `_4.11` §8.13 | kit `_6.9` §10 "left to builder"; §4 M3 silent | implied |
| 48 | Wall Life: uses, director, Calm still, budget | kit `_6.9` | M3 | covered |
| 49 | The strip; route line host | §1 Wall | none named | implied |
| 50 | Standing spots (safe spots still a Lab gap) | 3.1.3 | M3 node | implied |
| 51 | Panorama dev wall (3 zones 1:1), 22 m fixture | `_6.5` | M3 | covered |
| 52 | TimeState, control, card time chip | kit `_6.6` | M1 | covered |
| 53 | Time views: presence, day looks, night floor, loupe, What changed, 1755 zoom, sounds | 3.1.4 | M4-M7 "Time" | covered |
| 54 | Georeference + Editor picker, snap, Wikidata/point proposers | 3.1.2 | M4-M7 "fillers: the map" | implied |
| 55 | Today's city (layers, pins on condition scale, 3D rise), You are here, direction, Go see it, Street View, Save for later | 4.12 §4; MVP P2 | M4-M7 filler | implied |
| 56 | Map component (static textures), Where today question, Tinoco plan | 1.2 › Map; 3.1.6 | M4-M7 / M9+ | implied |
| 57 | Contrast on the real tiles (spike 4) | `_4.11` §10 | none | MISSING |
| 58 | Search, filters, voice, wall loupe, mini-map, era filter | 2.6 | M4-M7 "routes with search" | covered |
| 59 | Card base + viewers (gallery, compare, 3D, 360, video, audio, AR place) | Unity built | built | covered |
| 60 | Card's today: condition line, When-first, Today Map from `place.today`, gallery by date | 4.12 §5 | M4-M7 filler | covered |
| 61 | Card new: Learn more block (28th, 0 Unity files), lenses / See it as (0 files), Stories here, importance 1-10 by Depth, card Sound cue | 4.12 §5, §12; 4.1, 4.3, 4.7 | §9 "card stays as it is" | implied |
| 62 | Card restyled on global tokens + Playful (7 card parts gain style/knob rules) | briefing step 0.4; §9 quarantine | none in §4 | MISSING |

### 1.5 Guide, stories, routes, play, album, feedback, phones
| # | Feature / group | Source | Milestone | Status |
|---|---|---|---|---|
| 63 | Tour, stage, balloon, dock, panel, read-along, Tell me more, saved place, leash, ✦ menu | 7.2; `_6.10` | M4-M7 | covered |
| 64 | Mascot runtime: prefab, bone sockets, props, gestures, face/mouth, idle, walk, peek, cameos | `mascot/`; 7.1.1-7.1.6 | §1 "mascot + props" | implied |
| 65 | Mascot asset pipeline (model, rig, animation set) | `_3.7` | P row silent | MISSING |
| 66 | Guidance, speaks up, coach mark | 7.4; kit | M4-M7 | covered |
| 67 | Ask: tools, offline reading, dev-build key; proxy in February | 7.5; kit | M4-M7 (row says "with the Ask proxy", §9 says after the pilot) | covered |
| 68 | Games on the tour, quiz steps | 7.3 | M4-M7 | covered |
| 69 | Stories: beats, runner, shelf, weave, endings, reels, Story block | 6.4; 4.12 §8 | M4-M7 (no kit) | covered |
| 70 | Moments: shows, acts on Timeline, journeys, grid-reveal + wipe shaders | 6.3 | M4-M7 | covered |
| 71 | Sound walk, Close your eyes | `world/sound-walk` | §1 "sound walk" | implied |
| 72 | Story Editor gaps: add/move/remove a beat, a journey's stops | 4.12 §8 lacunas | none | MISSING |
| 73 | Routes: planner, runner, stack, line, welcome, My list, ambient offer, crowd, visit time | 6.0-6.1 | M4-M7 (no kit) | covered |
| 74 | Suggestions (For you, graph) | 6.0; `world/suggest*` | §1 "suggestions" | implied |
| 75 | Games: 7 kinds, family, question bank, month's challenge | 6.2; 3.1.6 | M9+ (pilot needs 3 in M8) | covered |
| 76 | Album: What next?, postcard + story, selfie, visit card, medals, stamps, clip, share | 1.3 | M9+ (pilot needs postcard + share) | covered |
| 77 | Feedback content: correction, Add something, Learn more links, opinion stars, outbox (Web3Forms, Analytics, Apps Script) | 1.7 | M4-M7 filler | covered |
| 78 | Study mode SUS / UEQ-S | 1.7 | M8 | covered |
| 79 | Experiments (A/B, one option per visitor) | 1.7 › Compared | none in §4 | implied |
| 80 | Service accounts (Web3Forms, Analytics, crash service) | 4.12 §12 backlog | none | MISSING |
| 81 | Shared play: Pass the phone, Nearby, roles, big-screen kiosk | 1.8 | M9+ | covered |

### 1.6 Editor, build, release, content, tests
| # | Feature / group | Source | Milestone | Status |
|---|---|---|---|---|
| 82 | Shell, part registry, tree as data, test per node; index clean-up | §7 | M1 | covered |
| 83 | Undo per document, Save, live push, validator, migrations | §3; kit `_6.3` | M1 | covered |
| 84 | Each node's rows | recipe step 4 | per block | covered |
| 85 | Outline speed: visible rows only, Find, open to level (33-46 ms at 300 places) | 0.6; to-do "M2 adds from M1" | none in §4 | implied |
| 86 | 0.4 preview bar → DevTools dev panel + scenario runner (Today is, network, AR/No AR, add a phone) | 0.4 (block none); `agent/scenes` | §1 DevTools | implied |
| 87 | 0.5 Scene view, 0.7 developer chrome | EditorIndex | M1 | covered |
| 88 | After-the-pilot nodes 0.3, 0.8, 1.6, 5.4, 5.6, 5.7 Authoring/Make media, 7.0 + 23 rows | EditorIndex `block: after the pilot` | no §4 row | MISSING |
| 89 | Readiness report; Before publishing review (rights warnings) | §6; `_6.8` dev answer | none | implied |
| 90 | Repo, LFS, baseline, restructure | M0-M0c | M0-M0c | covered |
| 91 | Signed dev build, keystore, bundle id `pt.tilestories.app` | §8, §9 | R + M1 | covered |
| 92 | Batch build + size report; 150 MB base limit | §8 | none | implied |
| 93 | Performance gates: frame time, memory, 20-min thermal; spike 2 (overlays + video) | §8; `_4.11` §10 | §9 Thursday only | MISSING |
| 94 | Permission texts (mic text empty) | §8 | none | MISSING |
| 95 | Children: guardian consent + child assent; bystanders in Ask frames | §8; work plan §13 | R "privacy" | implied |
| 96 | iOS, store tracks (Play internal, TestFlight) | §9; work plan | no row | implied |
| 97 | Ethics approval, museum agreement | R | R | covered |
| 98 | Content: print, historian, freeze, voices, media | P | P | covered |
| 99 | Content not in P: night layers (~10 × 2), city mesh (LiDAR), translations, alt text, map backups | 4.12 §3-4; §8 | none | implied |
| 100 | Time-to-new-wall: wall kits, Start from a kit (thesis claim) | work plan Stage 6; 5.4 | none | implied |
| 101 | Test tiers, scene-once, guards, four-format prints | §6, §9 | M0 + rule | covered |
| 102 | Device checks: font scale, IL2CPP `pt-PT` culture | kit `_6.8` §5 | Thursday (not in §4) | implied |

## 2 · MISSING and implied-only: where each joins

| # (§1) | Join | Because |
|---|---|---|
| 1-8, 11-13, 15 | **new M2.0** | every screen, card part, On tap, balloon, toast reads them; galleries own looks; generator must emit wall overrides |
| 14, 32, 57, 93, 102 | M0 spikes (Thursdays) + perf gate on M3, M4-M7, M8 | blur, tier, contrast, thermal, font scale, `pt-PT` only measurable on device |
| 18-19, 21, 24-25, 27-29, 36, 39-40, 42, 85, 94 | M2 (row text) | words, media, packs, audio, saves, router, screens, permissions land with Services; a11y labels need the kit |
| 22, 41, 47, 49-50 | M3 (row text) | need the tiled wall copy and the wall pose; kit `_6.9` §10 left them to the builder |
| 54-56 | **M6** (a block, not a filler) | Today's city (P2), Ask `show_today`, route ends, card Today read Geo |
| 61-62 | M2.0 (card parts) + M6 card | tokens, Terms (interests), Feedback links, Stories |
| 64-65 | P (assets) + M5 | Priority-1 voiced tour |
| 31, 71, 74 | M7 | speech for search; sound walk; suggestions |
| 72 | Lab round before the Stories brief | Panorama stories cannot be authored |
| 34 | recipe step, every block | thesis metrics; schema from M2 |
| 79, 80, 95 | M8; R | study mode, accounts, children's consent |
| 86, 92 | M1-M2 DevTools / build | Thursday sessions; size report |
| 88-89, 96, 100 | **M9 After the pilot** | 23 rows + 7 nodes, store, iOS, wall kits have no row |
| 99 | P row | content before the freeze |

## 3 · Order check

| M | Needs from earlier | Used before built |
|---|---|---|
| M0-M0c | nothing | — |
| M1 | M0c asmdefs; `ScopeCell` from M2 kit (decision 1) | **O1** time control, card chip, tour-step view built before tokens/components (M2.0) · **O2** tour step needs voice service (Services, M2) and Guide runner (M4-M7) |
| M2 | M1 data split, Editor shell | **O3** screens (Start, Settings, consent) before the component kit (§4 has no M2.0) · **O4** offline banner / system notice before Messages components · **O5** flat wall (No AR) needs the tiled wall copy (M3) · text size needs `--ts-size-*` per step (M2.0) |
| M3 | M2 effects, MotionRule, ScopeCell, media records | **O6** On tap, labels, condition badge need icon buttons, panel, Playful frames (M2.0) · **O7** wall theme override needs generator support (M2.0) · topic rank reads routes' topic (M4-M7; input only, ok) |
| M4-M7 | M1 TimeState, M2 voice/offers, M3 LookAway/OnTap | **O8** inner order unstated; `_4.12` §0 says Time → Map → Card → Stories → Routes, §4 makes Map a filler · **O9** tour end, route end → What next? (Album, M9+) · **O10** 7.3 Games on the tour + quiz steps → question bank (3.1.6, M9+) · **O11** Ask `list_add` → My list (Routes); `show_today` → Geo filler · **O12** mascot prefab/assets (unscheduled) · **O13** card Learn more → Feedback filler; Stories here → Stories |
| M8 | everything P1 + P2 | **O14** P2 games (find it, Guess the year, quiz rally) in M9+ · **O15** postcard + share in M9+ · **O16** perf gates, permission texts, screen reader not scheduled |
| M9+ | routes, time, guide | Games earn medals (Album rank 11 > Games rank 10): needs a registry · SharedPlay reads every domain: last, ok |

- Upward needs O9-O11, medals: §2 says "registry owned by the lower domain"; none named for What next?, tour games, Ask tools' targets. Name them in each kit.
- Decision sheet §0 put Feedback with Services block 1; §4 splits consent (M2) / rest (filler) / study (M8): consistent only if events exist from M2.

## 4 · Proposed fixes to §4 (exact row text)

- **Add before M2:**
  `| **M2.0** Design system (before the rest of M2) | Theme data: 4 cells (Premium/Playful × light/dark), 10 knobs, text steps, Reduced/Cut sets, tints, shadows, gradient, layers; one generated sheet with root classes, per-wall slot override; Fredoka + Halo, UI icons by style, 34 Playful frames, shadow and aurora sprites; 23 component views + the 7 card parts restyled; UiMotion Rise/Pop/Fade + exit Fade; ComponentGallery (4 looks); UiKitGuardTests | Prints vs the Lab kit page in 4 looks × 4 formats; parity test Lab → Unity; developer OK |`
- **M1, append:** `<br>- its views (time control, chip, tour step) use today's CardTokens only, restyled in M2.0`
- **M2, replace "What":** `Profile cells and the scope bar; media records and looks; effects; words (Localization, Terms, Texts check, export/import, alt text); consent, metrics, crash service, log discipline; the screens from the kit (Start, Hello, consent, Settings, You, Help and about, Explore, main AR screen and action bar); router and AppBoot; visitor saves; offline, slow network, system notices; packs, Downloads, Wi-Fi rule; UI sounds, cues, mix, haptics, audio interruption; accessibility (text size, reduce motion, Calm, locale, screen-reader labels); permission texts; Editor outline speed (visible rows, Find, open to level)`
- **M3, append:** `markers' new rules (numbers, topic rank, condition badge, Through time, caption anchors, under the river), the strip, standing spots, edge pointers, the flat wall without AR, the wall's theme override | Gate adds: frame time and memory with Wall Life on the tablet`
- **M0, append:** `Spikes 2 (tablet performance, 3 Dec), 4 (contrast on the real tiles), glass blur, the font scale, pt-PT culture under IL2CPP`
- **Replace M4-M7 with ordered rows:**
  - `| **M4** Time views | presence, day looks, night floor, loupe, What changed, sounds | Phase A → B → device |`
  - `| **M5** The guide | tour, dock, balloon, ✦ menu, guidance, mascot prefab + props + gestures, Ask (dev-build key; the proxy after the pilot) | … |`
  - `| **M6** The map and the card | Geo (georeference, Editor picker), Today's city, Go see it; the card's today, Learn more block, lenses, Stories here | … |`
  - `| **M7** Stories, routes, search | stories, moments, acts, reels, sound walk; routes, My list, welcome, suggestions, search + speech | … |`
  - `| **M7b** The pilot's slice | find it on the wall, Guess the year, quiz rally (+ question bank, 7.3); What next?, postcard + share; Feedback content + opinion; every block's events checked | Matrix rows for these, device |`
- **M8, append:** `perf gates (20-min thermal), permission texts, screen-reader smoke, children's consent wording`
- **M9+, rename** `M9 After the pilot` **and list:** `the remaining games and challenge, the album's rest (selfie, visit card, clip, stamps), several phones, the Ask proxy, experiments' rest, Editor after-the-pilot nodes (0.3, 0.8, 1.6, 5.4, 5.6, 5.7, 7.0), iOS, store tracks + Before publishing review, wall kits (time-to-new-wall)`
- **P, append:** `mascot model + animation set, painted night layers, Today's city mesh inputs, translations, alt text and captions, Immersal map backups`
- **R, append:** `Web3Forms, Analytics and crash-service accounts; guardian consent and child assent`
- **Recipe, add steps:** `0. built from the kit's views only` · `4b. its metric events behind consent` · `4c. its words in Localization / cells, its saves`

## 5 · Top 10 risks (ranked)

1. **Pilot items scheduled after the pilot:** 3 games, postcard + share, What next? sit in M9+; M8 cannot meet §9 Priority 2.
2. **Design system not a milestone:** Playful has 0 Unity cells, 0 of 23 components exist; M1-M2 views built first get rebuilt.
3. **M4-M7 unordered and kit-less:** Stories, Routes/Find, Geo, Card, Feedback, Games, Album have no kit; January freeze.
4. **Mascot unscheduled:** no asset pipeline row, no runtime row; the voiced tour is Priority 1.
5. **No performance gates:** Wall Life, day looks, acts, video on the Samsung tablet; thermal never tested.
6. **Accessibility and privacy gaps:** screen reader, permission texts, children's consent; ethics and store risk.
7. **Geo as a filler:** Today's city (P2), Ask `show_today`, route ends and the card all read it; contrast spike 4 unscheduled.
8. **Upward needs without named registries:** What next?, tour games, Ask tools, medals break the assembly order once asmdefs bite.
9. **After-the-pilot backlog homeless:** 23 rows + 7 nodes, ~120 "To 100 %" items, 328 media NO EFFECT rows; silent loss.
10. **Authoring gaps:** Story Editor (beats), safe standing spots, written routes still open in the Lab; Panorama content entry stalls before the freeze.
