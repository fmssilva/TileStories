# U-CTX-LEVELS · today: what a worker reads per round kind (measured 21 Dec, base 25e6d6b)
Bytes = `wc -c` on disk (UTF-8). Mockup prints are images: not counted here (U-MD-B1 opens 6).

## 1. Sources and their size
| Source | Bytes | Read by | Notes |
|---|---|---|---|
| `CLAUDE.md` | 1,713 | every agent (auto) | |
| `proj_guides/__AI_worker.md` | 7,029 | every worker | |
| round file (`rounds/U-MD-B1.md`) | 3,229 | every worker | |
| `.clinerules/` 00 · 10 · 20 · 30 · 40 · 50 · 60 | 9,625 · 7,631 · 3,528 · 8,688 · 8,013 · 1,236 · 1,036 = 39,757 | §1 table: 10 + 20 (code), 30 §3 (visible); `ctx.py --budget` counts all 7 | the packet and `--budget` disagree on what the worker reads (47,904 vs 20,247) |
| `ctx.py <Domain>` | ≈ 70,000 for **every** domain (Media 69,930 · Card 69,935 · Wall 69,875 · Find 68,980 · Services 83,945, over the cap) | any code round | always at the cap: the size is set by the budget, not by the round |
| `ctx.py Media --focus Runtime/Page` | 69,936 | | `--focus` changes nothing: compression is already at step 18 of 18 |
| `ctx.py --domains` | 10,889 | Architect | |
| `kit.md` | 23,213 (L5 542 · L4 9,673 · L3 4,345 · L2 2,319 · L1 3,394 · rest 2,916) | visible work | |
| `_app-tab.md` | 14,123 (of it «Regras de todos os ecrãs» 1,260) | visible work («kit rules») | the packet does not say which part |
| domain doc `_media.md` | 58,128 (§6 6,235 · B1 plan 1,766) | the lines the round file gives | line ranges in the pack work well |
| skills: visual-check · unity-test-run · unity-playmode-fixture · editor-rows · round-close | 5,766 · 7,079 · 3,622 · 4,015 · 1,348 | by kind | |
| `EditorIndex.json` | 829,633 | nobody directly (ctx reads it) | holds `owner`, `data`, `unity` per node/row: already a cross-dimension link source |
| settings | `settings_ontology.md` 9,847 | nobody in the worker table | no registry yet (U-SETTINGS) |

## 2. `ctx.py Media` by section (69,930 bytes)
| § | Section | Bytes | Used by a Media page round (U-MD-B1)? |
|---|---|---|---|
| 1 | Big picture (project L1-2 + Editor tabs/nodes) | 4,165 | partly: Framework domain list yes; Editor nodes of 9 tabs mostly no |
| 2 | The domain's subtree | 17,648 | partly: `Page/` 1,690 + 6 of 53 rules; **unused**: `Tests/EditMode` listing 6,312, the other 47 rules ≈ 4,200, Playback/Preview/Sets ≈ 2,000 |
| 3 | Shared ground | 99 | cut to nothing by the budget (it was meant to show `Services/Ui`, the kit) |
| 4 | Lower domains | 116 | cut to nothing |
| 5 | Assembly levels (all 25 assemblies) | 4,967 | 1 line used (Media L7 → refs); repeats `.clinerules/10` §2 (1,091) |
| 6 | Editor: rules 1-7 + cell model | 8,281 | only when the round adds an Editor row; the `editor-rows` skill points here, so its home is ctx output, not a file |
| 6 | Editor: the domain's nodes | 7,237 | partly: the round touches 1.2.9 › Item page + 1.2.6 › Item bar; at this compression **the rows lost their data key, help and Unity type** (the useful part) and kept only names |
| 7 | Tokens (every `--ts-*`) | 25,722 | **unused**: a page carries zero look values (worker §4.1, kit_lint §8); only a kit round needs tokens |
| 8-9 | Domain material + footer | 1,271 | 1 line |
| | **Unused or duplicate** | ≈ 52,000 of 69,930 (74%) | |

## 3. Per round kind (worker, bytes before the first edit)
Fixed = `CLAUDE.md` + packet + round file = 11,971.

| Round kind | Fixed | Pack | Structure (ctx + kit.md + 10) | Rules (20, 30 §3, app-tab rules) | Skills | Total | Of it unused (est.) |
|---|---|---|---|---|---|---|---|
| code, no UI (e.g. a rule) | 11,971 | ≈ 5,000 | 77,561 (ctx + 10) | 3,528 | 1,348 | ≈ 99,400 | ≈ 56,000 (ctx 52 k, 10 §0/§2 2 k, …) |
| visible page (U-MD-B1: §6,7,9,11,13 + Editor row + Unity) | 11,971 | 22,108 | 100,774 | 11,863 | 21,830 | **≈ 168,500** | ≈ 66,000 (ctx 52 k; kit.md L1/L2 5.7 k for a page; app-tab whole file if read in full 12.9 k) |
| kit part (App tab) | 11,971 | ≈ 6,000 | 100,774 (tokens used here) | 11,863 | 14,193 | ≈ 144,800 | ≈ 26,000 |
| Editor rows only | 11,971 | ≈ 5,000 | 77,561 | 3,528 | 5,363 | ≈ 103,400 | ≈ 45,000 |

## 4. What goes wrong today (findings)
1. **One size for every round.** `ctx.py <Domain>` is ≈ 70 k for every domain and `--focus` does not shrink it; the cap, not the round, sets the size. Services is 84 k, over the cap.
2. **The compression cuts the wrong things.** To fit tokens (25.7 k, unused by pages) and all 25 assemblies, it drops shared ground (the kit's home), lower domains, and the Editor rows' data keys, help and Unity types: the cross-dimension links a planner needs.
3. **No dimension card for data or settings.** Data families exist in code (`*Registrations.cs`, `WallDataFileMap`, 23 families) but no reader lists them; settings has only the Portuguese ontology, not in the worker table.
4. **Hand lines go stale.** `notes.tsv` folder lines list their children: `Media/Editor` says «MediaKitRows (1.2.12, 3.1.8)» while the node is 1.2.9 (AT-270 renumbered); `Media/Runtime/Rules` lists 5 rule names of 53. `Media/Runtime/Page` (the item page's folder) and `Runtime/Words` have **no** folder line. `ctx.py --check`: 91 files and 42 folders without a description, 1,772 descriptions over 15 words.
5. **Two homes for the Editor rules.** Rules 1-7 + cell model live in `EDITOR_INDEX.md` (Lab path), printed by ctx (8.3 k) to every code round, and the `editor-rows` skill sends there.
6. **`--find` guides noise.** `--find "item page"` ranks `_6.15_Foundation_Review/plans/U-CL-KIT-AUDIT/ontology*.md` (closed plans) above the domain doc.
7. **The links already exist, unchecked.** Each `_media.md` section ends with «Peças / Código / Editor / Dados / Settings» lines, and each EditorIndex node carries `data` and `unity`; nothing checks one against the other (`feature_check.py` is named in U-MD-B1 but does not exist).
8. **Data key notation differs:** EditorIndex 1.2.9 rows use `D.app.media.item.leaving`; 1.2.6 uses `design.json › templates.item_page.item_bar`. A link check needs one notation.
