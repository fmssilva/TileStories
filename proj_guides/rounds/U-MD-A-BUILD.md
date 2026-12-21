# U-MD-A-BUILD · media · block A (gallery §1–5): build the gaps, write the section clean
Size: M
Stage: build
Base: the U-KIT-CLEAN close commit (start only after it)
Paths: TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/Media*; proj_guides/domains/media/*
Model: Opus, medium

Goal: the gallery (§1–5) does everything decided, proven by tests and prints, and `_media.md` §1–5 is the one clean description of it; the merged lines are gone from the old docs.
Replaces: §1–5 lines in `arquivo/decisions.md`, `arquivo/media_plano_longo.md`, `arquivo/media_faseA.md`, `_todo.md` (deleted once merged)
Out: no other Media section changes; look values only from tokens (kit first).
Look: `domains/media/_media.md` §1–5; state: maqueta → pronto

## Pack
- Audit: TestEvidence/rounds/U-MD-A-AUDIT/{audit,merge_list,gaps}.md (read all three first).
- Developer (21 Dec) «sim» to the recommendations: Q1 filter panel open = the one glass (delete «solid»); Q2 «● N» only on the tape, not the high dock (fix §4 text); Q3 wall year = accent face as built; Q4 Playful compact segmented without hand stroke; Q5 chosen period dot size decided on the final 4-look print (one token); Q6 drop «Roomy»; Q7 second period line closed by default + a print of it open; Q8 panel grabber checked on the large print, if missing → TsSheet (kit).
- Must: M1 undated items → a last lane «Undated» shown only when some exist (+ test, replacing AnUndatedRecord_IsInNoLane); M2 period head rule line to the end in TsPeriodHead (kit); M3 prints with the tall video and the wide audio row (demo data).
- Section format (each §): short «Fica / Comporta-se» bullets · features table (feature · ✓ · proof: test name or print) · Editor rows · data keys · prints mockup | PL PD PlL PlD. Correct part names (merge_list C7–C8).
- Restrictions: compile + fast checks before Unity; status every 30 min; self-review the sheet before hand-back.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | M1 undated lane | test: TimelineLanesRuleTests | green | open |
| 2 | design | M2 rule line + M3 tall video / wide audio + Q5/Q7/Q8 | img: TestEvidence/rounds/U-MD-A-BUILD/blockA_sheet.jpg | mockup | 4 looks, §1–5 | open |
| 3 | code | gallery tests + guards green | test: MediaGallerySceneTests | green | open |
| 4 | data | `_media.md` §1–5 rewritten in the section format | file: proj_guides/domains/media/_media.md | every ✓ has a proof | open |
| 6 | code | `tools/feature_check.py <domain> [§]`: every ✓ row of a section's features table names a test that exists and passed in the last results XML, or a print that exists; round_check runs it for the round's sections | run: python tools/feature_check.py media 1-5 | green; red on a planted ✓ with a missing test | open |
| 5 | data | merged lines deleted from the old docs (merge_list) | file: TestEvidence/rounds/U-MD-A-BUILD/merged.md | each deletion listed | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
