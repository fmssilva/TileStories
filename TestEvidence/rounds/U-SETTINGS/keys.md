# U-SETTINGS · the key list v1 (acceptance 5)

One row = one registry entry (`SettingKey`, plan.md §2). After build round 1 this table is generated from the registry
(`tools/settings_catalog.py` → `proj_guides/domains/settings/keys.md`), never kept by hand; this is its seed.

Columns. **id** = the registry id the code uses (`look.mode`), never the store key. **store** = where the pick is saved: `P` =
`ts.profile.<field>` (profile slice, unchanged), `R` = `ts.prefs.<id>` (prefs slice), both cleared by New visitor. **type**: bool ·
choice(options) · int(min..max) · float(options). **default** = the framework's default; the author's default is edited in **Editor**.
**scope**: `visitor` = the visitor's pick over the author's default; `wall` = the author's default may differ per wall (else app-wide).
**reader** = who reads it (a domain only reads and writes through the registry). **now** = what exists (inventory row #).

## 1 Look and reading (Services; profile slice, study `profile change`)
| id | store | type | default | scope | Editor (author default) | reader | now |
|---|---|---|---|---|---|---|---|
| look.theme | P theme | choice(the theme's Themes) | the wall's theme | visitor, wall | 1.2 Styles (wall theme), shown in 1.3.3 | ProfileService → theme | #1 |
| look.mode | P mode | choice(light, dark, phone) | phone (wall «follow») | visitor, wall | 1.2 (wall mode) | ProfileRule | #2 |
| look.text | P text | choice(phone, s, m, l, xl) | phone | visitor | 1.3.3 Defaults | TextStepRule | #3 |
| look.lang | P lang | choice(wall languages, phone) | Opens in (8.1) | visitor, wall | 8.1 Opens in | LanguageRule | #4 |

## 2 The guide (Guide reads; profile slice for the two scope options)
| id | store | type | default | scope | Editor | reader | now |
|---|---|---|---|---|---|---|---|
| guide.audience | P audience | choice(App 1.1 audiences) | 1.1 default | visitor | 1.1 Profiles | ProfileRule, cells | #5 |
| guide.length | P length | choice(quick, normal, deep) | 1.1 default | visitor | 1.1 Profiles | ProfileRule | #6 |
| guide.interests | P interests | list(1.1 interests) | [] | visitor | — | Guide | #8 |
| guide.voice | R | choice(recorded, phone) | recorded | visitor | 1.3.3 Defaults | GuideVoiceResolver (`VisitorVoice`) | #22 |
| guide.speed | R | float(0.75, 1, 1.25, 1.5) | 1 | visitor | 1.3.3 Defaults | GuideVoiceResolver | #22 |
| guide.tips | R | choice(all, essentials, off) | all | visitor | 1.3.3 Defaults | Guide guidance (later round) | §3 |
| guide.music | R | bool + guide.music_volume float(0..1) | off · 0.5 | visitor | 1.3.3 Defaults | Guide (later) | §3 |
| guide.games | R | bool | on | visitor | 1.3.3 Defaults | Guide tour (later) | §3 |
| guide.quiz | R | bool | off | visitor | 1.3.3 Defaults | Guide tour (later) | §3 |
| guide.suggest | R | choice(visit, looks, off) | visit | visitor | 1.3.3 Defaults | Guide (later) | §3 |
| guide.mascot_on | R | bool | on | visitor, wall | 7.1 (may the visitor) | Guide | §3 |
| guide.mascot | R (old `ts.guide.mascot` read) | choice(catalogue) | the wall's | visitor, wall | 7.1 | MascotProfile | #12 |

## 3 The wall (Wall reads; all «later» readers)
| id | store | type | default | scope | Editor | reader | now |
|---|---|---|---|---|---|---|---|
| wall.labels | R | bool | on | visitor, wall | 1.3.3 Defaults | Wall labels (later) | §3 |
| wall.pointers | R | bool | on | visitor, wall | 1.3.3 Defaults | Wall EdgeGuide (later) | §3 |
| wall.life | R | bool | on | visitor, wall | 1.3.3 Defaults | Wall life (later) | §3 |
| wall.minimap | R | choice(auto, always, off) | auto | visitor, wall | 1.3.3 Defaults | Wall (later) | §3 |
| wall.photo | R | bool | off | visitor | 1.3.3 Defaults | Wall AR (later) | §3 |

## 4 Sound and motion (Services signals; Media and Guide read captions)
| id | store | type | default | scope | Editor | reader | now |
|---|---|---|---|---|---|---|---|
| sound.cues | R (old `visitor.sounds` read) | bool | on | visitor | 1.4 Sound and haptics | UiCueService | #10 |
| sound.place | R | bool | on | visitor, wall | 1.3.3 (`settings.ambience` = may change) | audio mix (later) | §3 |
| sound.vibration | R (old `visitor.vibration` read) | bool | on | visitor | 1.4 | UiCueService | #11 |
| sound.captions | R | bool | on | visitor | 1.2.9 › Item page › Captions at start | Media VideoPiece/AudioPiece, Guide | #16 |
| motion.reduce | P motion | choice(phone, reduced) | phone | visitor | — (the phone's) | ProfileRule → MotionRule only | #7 |

## 5 Media (remembered: changed on its screen, Settings only shows them)
| id | store | type | default | scope | Editor | reader | now |
|---|---|---|---|---|---|---|---|
| media.columns | R | int(1..6) or 0 = the author's | 0 | visitor | 1.2.9 › Gallery › Columns | MediaGalleryPage | #15 |
| media.speed | R | float(0.5, 1, 1.25, 1.5, 2) | 1 | visitor | 1.2.9 › Item page › Speeds | ItemPlayback | #17 |
| media.compare | R | choice(slide, fade) | slide | visitor | 1.2.9 | MediaItemPage then-now | #18 |
| media.gyro | R | bool | off | visitor | 1.2.9 | PanoramaPiece | #19 |
| media.plan360 | R | bool | on | visitor | 1.2.9 | PanoramaPiece (B2) | #20 |
| media.place | R | choice(wall, screen) | screen | visitor | 1.2.9 (row to add, B2) | MediaItemPage (B2) | #21 |
| media.resume_ask | — (author only) | choice(ask, go_on, from_start) | ask | wall | 1.2.9 › Item page › Ask to continue (row to add, B2) | Media resume (B2) | MD-662 |

## 6 Your visit (Services, Geo, Find)
| id | store | type | default | scope | Editor | reader | now |
|---|---|---|---|---|---|---|---|
| visit.maps | R | choice(ask, google, apple, phone) | ask | visitor | 1.3.3 Defaults | Geo way (later) | §3 |
| find.view | R (old `TileStories.last_result_view` read) | choice(list, map) | the author's start view | visitor | Find results (`remember_last_view` stays the author's switch) | ViewModeControl | #13 |

Not keys (memory, inventory §4): resume positions (`ts.media.resume.<id>`, Media's own `media` slice), My list, recent searches, card
state, tour place, guidance, consent, study, packs, `asked`. Not keys (author only, no visitor value): `container.reduce_motion` (retired by
F12, rec.), the cue table (1.4), Calm/Follow (1.2.7).

Count v1: 36 ids (8 profile slice, 27 prefs slice, 1 author only; `guide.music_volume` counted) — 12 with a Unity store today, 7 held only
in the session, 17 with no reader yet (B2 or a later domain round).
Options lists marked «(later)» are the ontology's and the Lab's; their final words come with each reader's round.
