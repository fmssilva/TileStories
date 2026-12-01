# 6.15 · Foundation review: merged list and decisions

- Three read-only reviews: `A_plan.md` (the plan), `B_structure.md` (the code's structure), `C_editor.md` (the Editor's rows).
- Applied to `_6.0_Unity_Implementation_Plan.md`; round briefs in `F0_brief.md` (F0a structure, F0b rows from the index).
- Lane order: T1's night FULL → F0a → T1b → F0b (after L2c) → M2a · M2b · M2c.

## 1. Ranked list (what · source · where it went)

| # | What | Src | Went to |
|---|---|---|---|
| 1 | A wall document has no end-to-end pattern (`time.json` is a second, half path) | B S1 | F0a step 2 |
| 2 | Every drawer is a method of one 14 000-line class | B S2 | F0a step 3 |
| 3 | Unity cannot draw a row from the index; names and help retyped | C M1 | F0b steps 1-3; M2's rows: L2d |
| 4 | The pilot build cannot feed the study (no sink, session id, reset) | A B1 | plan M2a + §4.3 pilot minimum |
| 5 | Visitor saves have no model, version or Forget | A B5 | plan §2-§3 `SaveSliceRegistry`, M2a, recipe 4e; L2d |
| 6 | Spike 1 (the real 22 m U): no date, gate, plan B | A B3 | plan §4.3 spikes table (proposed); developer decision 1 |
| 7 | No owner for pilot readiness | A B2 | plan row PR (dates proposed); decision 2 |
| 8 | M2's kit covers pure rules only | A B4 | plan §5: `_6.8` parts 3-5 before M2a |
| 9 | `BuiltBlocks` is one stale string; `shown` typed and wrong | B S3, C M2 | F0a step 1; F0b steps 1, 5 |
| 10 | Central lists nobody is reminded of (roots, appliers, actions, counts) | B S4 | F0a step 4 |
| 11 | Five registry idioms | B S5 | `10` §1.4 text in `F0_brief.md`; plan §2 |
| 12 | Guards missing (G1-G9, `NoProfileLiteralsTests`) | B §5 | F0a steps 1-5 |
| 13 | No new-domain checklist | B §6 | F0a step 6 (`DOMAIN_TEMPLATE.md`) |
| 14 | App vs wall scope unsaid | C M7 | F0b step 4; leaks fixed in L2d |
| 15 | Device tier at two levels | A S1, C §4 #12 | plan: Services (M2a), Wall reads it; kit move in §5 |
| 16 | Scene once per fixture twice (T1, M2 step T) | A S1 | plan row T1b; §6 |
| 17 | Order errors (`set_time`, the Sun's site, importance) | A S1 | plan M3, M4, M5, M12 |
| 18 | Statuses ahead of proof | A S2 | plan Status values; M1, M2.0, T1 rows |
| 19 | Numbers that disagree (knobs, presets, caps, weeks, versions) | A S3 | plan M2.0, §3, §4.3, §6, §9 |
| 20 | Cues and sound: one list, two nodes, a circular pointer | C M5 | L2d |
| 21 | Lab rounds leave M3 guessing (corners, session states, six modules) | A S4 | plan §5 L3 + `_6.9` update; `ROUND_L3.md` to extend |
| 22 | On tap: two models in four nodes | C M4 | L3 |
| 23 | Ten "decided" rows with NO EFFECT; wall names in framework rows; one block per row; nested item options | C M3, M8, §8 | L2d |
| 24 | No row creates a wall | C M6 | L2d (design), M2c (build) |
| 25 | Orphans: outbox, visit clock, scenario runner, dev panel, battery saver, speech, quiet hours | A S5 | plan M2a, M2b, M5, M3 |
| 26 | Guards for accessibility and UI text | A S5 | plan §1, M2b |
| 27 | Packages, build profiles, Play's children rules, SDK licences | A S5-S6 | plan §8, R, M14, M15 |
| 28 | Pack hosting; error / loading states; permissions per block | A S6 | plan §3, M2a, recipe 4f |
| 29 | Reserved fields for late rows; content before its drawer | A S5-S6 | plan §3, recipe 4d, row P |
| 30 | Quarantine has no exit | A S9 | plan §6; T1b |
| 31 | Consent wording needed now, planned for L13 | A S4 | L2d + row R |
| 32 | Preset + Compose as one family; list accordion; Words | C F1, §7 | M3 (after F0b) |
| 33 | God files (`WallConfigData`, `SpecificMarker`), statics in `Rules/`, `WallSession` | B W1-W2, §4 | plan M3 "First"; G3 in F0a |
| 34 | Card-named ports, per-domain paths, hosts' attach order | B W4-W7 | M2 (metrics port, router) |
| 35 | Tab re-cut, Publish tab, recipes per domain | C §2, §6 | developer decisions 5-7 |
| 36 | Pilot on a tablet with the phone layout; M5 meets the pilot late | A S7-S8 | developer decisions 3-4 |

- Not applied, small: `DOMAINS.md` globs (A N1), `_6.4` refresh from row R (A N3), the stale "M8 the pilot" line in `__Architect_Todo.md`.

## 2. Decisions for the developer

1. **The first test on the real wall (spike 1).** The app has only been tracked on three flat prints; the museum's wall is a 22 m U with corners. *Options:* (a) one museum visit by 18 Dec: map one face + one corner, measure the U, test the first download and the contrast on the tiles; (b) wait for the rehearsal (21-24 Jan). *Recommendation:* (a). A tracking problem found in January has no time to be fixed; the fallback (QR or a photo per section) is named.
2. **A "pilot readiness" week (18-24 Jan).** A week with no new features: real content, the real wall's maps, one full session, a 20-minute heat run, reset between participants, data export. *Options:* (a) reserve it: features stop about 15 Jan; at the realistic pace that means time travel is in and the voiced guide is still being built; (b) keep building until 20 Jan. *Recommendation:* (a), and decide now which block the pilot must contain (see 4).
3. **The pilot device.** The pilot runs on a tablet, but the tablet layout is the last block (M15); the usability score would measure a phone layout centred on a tablet. *Options:* (a) pilot on a phone; (b) tablet, with the three most used screens (AR, card, tour dock) given a tablet layout inside M5; (c) as planned. *Recommendation:* (b) if the museum lends tablets, else (a). Say which in the ethics text.
4. **The mascot and the guide before the pilot.** The voiced guide's device check is 21 Jan, a day after the pilot build; the mascot has no maker or delivery date. *Options:* (a) asset spec by 12 Dec, delivery 6 Jan, device check 14 Jan with stand-in voices, 2D mascot as fallback; (b) as planned. *Recommendation:* (a).
5. **Editor tabs.** The App tab holds a third of the Editor (197 rows). *Proposal:* On tap → Marker Config (2.7); Select, Filter & Search → App › Find; After the visit → Experiences (6.5); Georeference beside Tracking; Languages referenced from the wall's first node. *Options:* (a) all; (b) only On tap, before its Unity drawer exists (M3); (c) none. *Recommendation:* (b) now, the rest when each node's block arrives.
6. **A Publish tab.** Today "is it ready to publish?" is spread over six nodes. *Proposal:* a last tab with one line per check, each a link to its home. *Options:* (a) a tab from M2 (checks fill in as blocks land); (b) stays 0.9 until M14. *Recommendation:* (a): the pilot content needs the readiness view in January.
7. **Recipes for dense nodes.** On tap's pattern (pick a recipe, override parts) could also drive the mascot's manner, the tour look, the card style, marker sets and the pace of routes and games: fewer rows at rest. *Options:* (a) design each in its domain's Lab round; (b) keep rows. *Recommendation:* (a), one at a time; the shared drawer is built once in M3.
8. **Ask with children and bystanders.** The pilot tablet uses the developer's own AI key; visitors include children. *Options:* (a) camera Ask off at the pilot, Ask off for the Fun audience unless ethics agrees, provider terms checked; (b) Ask fully on. *Recommendation:* (a).
9. **Where the media packs live.** *Options:* (a) everything installed in the pilot build, hosting decided in M2 (own host or Play Asset Delivery); (b) a remote host now. *Recommendation:* (a).
