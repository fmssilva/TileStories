# U-DATA-LFS · S · data homes · LFS rules, one source root, the source hash index (v8.1 round 4; DH-18, DH-23 step 0)
Size: S
Stage: build (S builds at once; no Unity)
Base: da7c44bb9
Paths: .gitattributes; tools/wall_sources.py; tools/wall_content/sources.json; tools/tests/test_wall_sources.py; TileStories/Assets/Apps/LivingRoom/Content/Tracking/146267-LivingRoom2.bytes (renormalised to LFS, bytes unchanged); TileStories/Assets/Apps/LivingRoom/Tests/Fixtures/Editor/Resources/LivingRoom/CardMedia/models/146267-LivingRoom2-tex.glb (same); TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/CardMedia/models/azulejo_arch.glb (same); proj_guides/domains/media/_media.md (the record-home lines only); proj_guides/rounds/U-DATA-LFS*

What:
- LFS rules before the first new `.glb` (DH-18): `TileStories/**/*.glb|gltf|ktx2|webm|m4a` and `TileStories/Assets/Apps/*/Content/Tracking/*.bytes`. The 3 files already tracked that the rules now match are renormalised in the index only (`git add --renormalize`; the working copy and Unity are untouched, no checkout).
- One source root: `TileStories/SourceMedia/` (git-ignored, `TileStories/.gitignore` l.134). The empty stray `SourceMedia/` at the repo root goes.
- `tools/wall_sources.py`: `hash` writes `tools/wall_content/sources.json` (path, bytes, sha256 per source file; git, text); `check` exits 1 if a source is missing or changed, an LFS rule is missing, or a second root exists. `backup` waits for P6.
- `_media.md` l.416 and l.644: the record home is DH-16 (`Apps/<Wall>/Data/media/<owner>/…`), one sentence; the move of the files is U-PANO-READY (DH-23 step 1, Unity), not this round.
Why: `_wall-life.md` v8.1 round 4; DH-16/18/23, Q-DH16 taken by the lead (green).

| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | no change of this kind | n/a: no screen | - | done |
| 2 | code | the hash, diff and root rules of the tool | test: tools/tests/test_wall_sources.py | all pass | done |
| 3 | code | LFS rules active, one root, every source hashed and unchanged | run: python tools/wall_sources.py check | exit 0 | done |
| 4 | editor | no change of this kind | n/a: no Editor row (the «Place folders» row is U-PANO-READY's) | - | done |
| 5 | data | the source index in git | file: tools/wall_content/sources.json | one row per file under TileStories/SourceMedia | done |
| 6 | settings | no change of this kind | n/a: no visitor choice | - | done |
| 7 | navigation | no change of this kind | n/a: no page, path or Back changes | - | done |
| 8 | time | no change of this kind | n/a: the year lives in a record's `when`, never in a folder (DH-16) | - | done |

Waits for P6 (the developer's cloud drive): `wall_sources.py backup` (`rclone sync`). Not in this round: moving records (U-PANO-READY), Addressables tiers (PUB).
