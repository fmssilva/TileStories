# The media record contract · what U-MD-RECORD-2 adds (30 Dez, U-WL-DOCS-2)
Owner: Media (`MediaRecord`, `Media/Runtime/Data/MediaRecords.cs`). Readers: the art rounds (`READY.json` carries the same names), the converter `tools/wall_content_build.py` (U-TL-CONVERT), the wall-life players (U-WL-ELEMENTS), Editor 5.1 and the 9.2 checks.
Rules: additive only, nothing renamed; an empty field is never written (as today); **no look field** (colour, size, intensity: those live only in tokens); the place on the wall is only `world.match` (exists).

## 1. New fields
| Field | Type | What | Written by | Read by | Empty means |
|---|---|---|---|---|---|
| `still` | string (media path) | the one frame that stands for the item: Compose, thumbnail, Calm, the Editor | converter | Editor, Compose, Calm/Reduced | the first frame |
| `fallback` | string (recipe id) | the twin recipe that plays when the file is missing or over budget | art round | players | no twin: the use is skipped, with a 9.2 warning if it moves |
| `make` | `{route, tool, prompt_id, takes, picked}` | how it was made: route 1 code / 2 made outside / 3 film; the take picked | art round | Editor 5.1 «How it was made» | made by hand |
| `evidence` | `{kind, sure, how}` | what it rests on: `kind` engraving · map · study · photo · reconstruction; `sure` high · mid · low; `how` one line | art round | the «How we know» chip, Guide | not a reconstruction |
| `review` | `{by, on, note}` | the historical review of an AI or reconstructed item | the developer | 9.2, credits | not reviewed (AI items warn) |
| `tier` | string | `essential` · `full` · `showcase` (Addressables group after the PUB; all installed in January) | converter | publish (DH-19) | `full` |
| `licence` | string | SPDX-like id (`CC0`, `CC-BY-4.0`, `CC-BY-SA-4.0`, `PD`, `own`, `academic`) | art round | credits, 9.2 | unknown → warning |
| `inputRights` | `{scope, clean}` | `scope: academic` marks an input usable only until the thesis; `clean` names the path that replaces it | art round | the 9.2 report (never blocks) | no restriction |
| `kind` (+ values) | string | adds `flipbook`, `clip3d`, `layers`, `sprite`, `sound` to the 6 kinds (`model` exists) | art round | players, Editor | as today |
| `role` | string | the part it plays in a component: `plate`, `mask`, `fire`, `smoke`, `dust`, `crowd`, `light`, `bed`… | art round | components | none |
| `format` | `{frames, fps, cols, rows, alpha}` · `{nodes, clips[]}` · `{layers[{file, depth_cm}]}` | what the player needs to read the file (per kind) | converter | players | from the file |
| `timing` | `{in_s, peak_s, out_s, loop}` | enters, peaks, settles (the 5 rules) | art round | moments, Compose best frame | whole length, no loop |
| `world.blend` | `{feather_cm, grout, palette, frame0}` | how an AS item meets the tiles: soft edge, joints kept on top, cobalt LUT, first frame = the copy | converter | the Surface drawer | kit default |
| `then_now.now` on `panorama` and `video` | string | the «now» of a then-and-now pair (today only on picture) | Editor | the 360 / item compare | none |
- `when` (exists, `TimeTag` list) is the **only** field with years. A record with no `when` warns; `always` = the explicit empty list.

## 2. On every use (wall life, `EffectUse`)
- `when` (exists): years, or `{axis, era}` with a key of the wall's `eras.json`. The day's acts (c.1700 · 1 Nov 1755 9h40 · 1756-1775 · today) are stops on that list, never a third list.
- A period picks the record by `TimeTagRule`; the span rule `Overlaps` is born in Time's U-TIME-PERIOD, until then `WallLifePlayer.WhenFits`.
- `moments[]` = ordered `{show, at_s, for_s}`; `show` is a use, an item (`m:`) or a stop (`t:`). Read by the director; Timeline never.
- No look field on a use (`EffectUse.intensity` goes in U-WL-EDITOR).

## 3. The 9.2 checks (warn, never block)
1. no credit · 2. moves with no `fallback` · 3. flipbook > 2048 px · 4. clip > 8 s · 5. 2 videos in one use · 6. a reconstruction with no `evidence` · 7. a portal with no `window` region · 8. no `when` · 9. `inputRights.scope: academic` → listed in the academic report.
