# M0b, moves only: the move map

This is block M0b of `_6.0_Unity_Implementation_Plan.md` (§4, §9). It is red team §4's safe path: folders move with their `.meta`
files, and GUIDs, namespaces, test names and assembly names stay the same. The only new assemblies are `TileStories.Services` and
`TileStories.DevTools`. The target is `verdict_structure.md` §5, the tree, and §8 step 3.

Prepared 2026-11-30 against master `71fb5fb`. The Unity tree is unchanged since M0 (`e4145f4`).

| File | What it is |
|---|---|
| `move_map.csv` | One row per first-party file: 1,026 rows, of which 1,006 move and 20 stay. Columns: `from`, `to`, `domain`, `kind` (runtime / editor / test / dev / asset), `action` (move / stay), `reason`. `.meta` files follow their file. |
| `folders.txt` | The 155 folders to create, parents first. |
| `checks.md` | Resources, path tables (with the callers to edit), USS urls, scenes and prefabs, asmdef / `.asmref`, and the allow-listed edges. |
| `move.py` | The mechanical part. It refuses to run with Unity open or with a dirty `git status`. Use `--dry-run` first. |

## The steps for the M0b builder

0. **Before.** Start from a green FULL baseline on master, with the per-assembly counts and the full test-name list (M0). Stop other
   work in `TileStories/` for the block, and work on a branch.
1. **Close Unity.** Make sure no `Unity.exe` is running and `TileStories/Temp/UnityLockfile` is gone.
2. **Dry run.** Run `python proj_guides/_6.2_M0b_Move_Map/move.py --dry-run` and read the summary lines.
   - It should show 1,006 moves in 134 `git mv` groups, 155 folders, 28 `.asmref` files, 6 USS path rewrites and 114 old folders retired.
   - It must show no `WOULD REFUSE` lines.
3. **Run phase 1:** `python move.py`. It does `git mv` (file + `.meta`), the folders with stable-GUID `.meta` files, the `.asmref` files,
   the USS paths, `git add`, and retires the emptied old folders. It writes `move_log_moves_<time>.txt` and does not commit.
4. **Open Unity.** Let it reimport, then compile.
   - Expect `0 error CS`. The assemblies are the same six as today, so nothing should fail to compile.
   - Check the assemblies are fresh (`00-process.md`, Evidence Discipline).
5. **Edit the path tables and their callers** (`checks.md` §2: three tables, 16 test files). These are paths only, no rule changes.
   Compile again.
6. **Gates for phase 1.**
   - Load each scene once: `LivingRoomScene` and the five galleries under `*/Dev/`. Expect 0 missing-script warnings.
   - EditMode full: the same count and the same names as the baseline.
   - CORE green.
   - Commit: "Move the Framework into domain folders (M0b, moves only)".
7. **Run phase 2:** close Unity, then `python move.py --dry-run --phase asmdefs`, then `python move.py --phase asmdefs`. This writes the
   two asmdefs, `DevTools/AssemblyInfo.cs`, retargets three `.asmref` files and adds references to seven asmdefs (`checks.md` §5.2).
8. **Open Unity and compile.**
   - On an error the scan missed, use the allow-list rule in `checks.md` §5.4, not a code fix.
   - Then EditMode, then CORE.
   - Commit: "Add the TileStories.Services and TileStories.DevTools assemblies (M0b)".
9. **Close the block.**
   - Run FULL unattended (at night), with test names identical to the baseline (a diff of two lists).
   - Launch one Android **development** build on the phone. Also make one **release** build and check the log for no
     missing-script warning in `LivingRoomScene`.
   - Rewrite `10-structure.md` §5 in place (the tree), along with the §1.2, §1.4, §1.5, §1.6 and §4 lines that name old folders. Update
     the `_Test_Suite_*.md` paths.
   - Merge only at the FULL gate.

**Rollback.** Before a commit: `git reset --hard HEAD`, then `git clean -fd TileStories/Assets/Framework`. Close Unity first. After a
commit, revert that commit. Read the log first either way.

## Counts per domain

| Domain | Moved | runtime | editor | test | dev | asset (incl. scenes, uss, art) |
|---|---|---|---|---|---|---|
| Services (+ LookKit, Ui, Words) | 118 | 47 | 8 | 25 | 0 | 38 |
| Wall | 177 | 55 | 1 | 60 | 21 | 40 |
| Find | 36 | 22 | 0 | 9 | 4 | 1 |
| Card | 445 | 248 | 2 | 147 | 24 | 24 |
| AppShell | 6 | 1 | 4 | 1 | 0 | 0 |
| PoiEditor | 182 | 0 | 117 | 65 | 0 | 0 |
| DevTools (shared doubles) | 5 | 0 | 0 | 0 | 5 | 0 |
| TestKit (fixtures, guards, test asmdefs) | 37 | 0 | 0 | 37 | 0 | 0 |
| **Total moved** | **1,006** | | | | | |
| LivingRoom (Scripts, Tests, scene, assets) | stay: 20 | 7 | 0 | 6 | 0 | 7 |

- **By type:** 891 `.cs`, 9 `.asmdef`, 20 `.uss`, 1 `.uxml`, 26 `.asset`, 6 `.unity`, 2 `.prefab`, 2 `.shadergraph`, plus 69 images,
  fonts, materials, media and readmes. Asmdef rows count under the kind of the folder they sit in.
- **After phase 2, files per assembly:** `TileStories` 358, `TileStories.Services` 24, `TileStories.DevTools` 28, `TileStories.LookKit` 8,
  `TileStories.Editor` 124, `TileStories.Editor.Tests` 220, `TileStories.Editor.Tests.Live` 5, `TileStories.Tests.Runtime` 114.
- **Held back:** 19 dev files stay in `TileStories` through `<Domain>/Dev/NamedByRuntime/`, because the runtime or the build scene
  names them (`checks.md` §6).

## Choices made where the inputs disagree or are silent (recommendation in each)

1. **The `.asmref` files.** The brief says "asmdef and .asmref additions for Services and DevTools only". But moving out of today's four
   asmdef trees needs 28 `.asmref` files that keep each file **in its assembly of today**. Without them the moves do not compile. They add
   no assembly. **Recommended: accept** (`checks.md` §5.1).
2. **`Assets/Dev`.** The red team's table says keep it in block 0. The verdict's tree (§5) and §8 step 3 retire it into each domain's
   `Dev/`. **Followed: the verdict.** The scenes are found by GUID and through `FrameworkPaths`, and none is in the build list.
3. **The DevTools asmdef versus the runtime that names dev code.** `WallSession` names 9 demo types, `PoiCardHost` names the demo card,
   `TranscriberFactory` and `StaticState` name `DebugTranscriber`, and `LivingRoomScene` holds `MockLocalizationProvider`. A
   define-constrained assembly cannot be referenced by the runtime. **Followed: the red team's "allow-list, not a fix".**
   - The 19 files sit in their domain's `Dev/NamedByRuntime/`, with an `.asmref` back to `TileStories`.
   - M0c's dev hook cuts the edges, deletes those `.asmref` files and flattens the folders.
4. **The words stay in `TileStories` for now.** `CardStrings`, `CardStringSources` and `CardStringTable` name records declared inside
   `CardConfigData.cs`. Their folder `Services/Runtime/Words` therefore joins `TileStories` by `.asmref`.
   - `CardGlossary` stays in `Card/Runtime/Blocks`, because it reads block fields.
   - `MediaPathRule` (with `MediaKind`) moves to `Services/Runtime/Media`, so the media library can enter the Services assembly with
     no cut.
5. **The Live test asmdef stays with its five fixtures** in `Card/Tests/Live`, not in `TestKit/Live`. This spares an edit to
   `PlayModeEntryRuleTests`. It moves to TestKit when a second domain has Live tests.
6. **Tests are spread by subject** (the verdict). Each test was placed by the type its file name names, or else by the domain of the types
   it names most, with the POI Editor window's tests and the TestKit files placed by list, and 19 more set by hand: ties, theme renders and shared
   fixtures.
   - Shared fixtures used by two or more domains go to TestKit.
   - The POI Editor window's tests go to `PoiEditor/Tests` while the window is one partial class (until M1).
   - The alternative is to keep all tests in TestKit (fewer moves). It is not recommended, because the verdict puts tests with their
     domain.
7. **`ComposedBlockView` moves to `Card/Runtime/Elements`** (with the element views), not to `Blocks/`. `Blocks/` then holds only the
   families and the kinds' infrastructure, and `CardViewSourceRulesTests` can scan the family folders without picking up
   `BlockFieldReader`'s `ColorUtility`.
8. **The Minimap goes to `Find/Runtime/Screen/Minimap`**: it is driven by the result set. The verdict's Wall "strip" may take it over
   when the strip is built (structure B marked that mapping "inferred").
9. **Rules by suffix** (`*Rule`, `*Rules`, `*Resolver`) go to `<Domain>/Runtime/Rules/`.
   - Card has one sub-folder per old feature folder, plus `Rules/Sheet` for the sheet, hero and gesture rules.
   - Wall and Find are flat.
   - Services keeps its rules in its feature folders (verdict §5).
10. **The emptied old folders are retired in phase 1** (114, including the empty scaffolds the verdict retires). `10-structure.md` §2
    says a scaffold must not be deleted, but its parent folder no longer exists. `--keep-empty` skips this. **Recommended: retire.**
11. **Code edits inside a "moves only" block.** Three path tables and 16 test files change paths (`checks.md` §2.4). Moving a folder
    already changes `FrameworkPaths` (`10-structure.md` §1.6). Among those 16 files are 44 path literals M0 missed: 41 backslash
    `ReadSource` paths in three POI Editor tests, `EditorDecisionTests`' `"Shared/Popups/..."`, and `ShippedTextGlyphTests`' font urls.
    None changes a rule.

## Risks

- **Reimport time.** About 1,000 assets reimport and every script recompiles once; allow for a long first open. Unity must stay closed
  while `move.py` runs: a running Editor would see half-moved folders and write new `.meta` files.
- **The scan is not the compiler.** References through `var` or extension methods with no type named can be missed. Phase 1 changes no
  assembly, so it cannot be broken that way. Phase 2 can, and its rule (`checks.md` §5.4) keeps the fix a move.
- **Stale assemblies.** A failed assembly keeps its last good build loaded. After each phase, check the compile is fresh before trusting a
  green run.
- **Release builds.** DevTools is gone from a release build. The only build scene (`LivingRoomScene`) holds no DevTools script after
  the holds (checked by GUID); verify with the one release build in step 9.
- **Guards that scan folders.** Each one was moved to roots that read the same files (or more, still clean). Three were emulated:
  the render-target guard, the card-view source rules, and the static-state / theme / scene-wiring file sets. The others
  (`EditorDecisionTests`, `LivingRoomBlocksTests`, `CardStringsTests`) widen to the same file sets as today through `EditorRoots` /
  `RuntimeRoots`.
- **Two scripts in one domain lead elsewhere.**
  - `FrameworkPaths` lives in `Services/Runtime/Paths`, read by every assembly.
  - `StaticState` lives in `AppShell/Runtime`, the composition root, because it names every owner.
  - Neither changes behaviour.
- **Docs left stale until step 9:** `10-structure.md` and the `_Test_Suite_*.md` paths, plus comments in a few sources that quote
  `Assets/Dev/...` or `Runtime/UI/...`.
- **The scan scripts** that built this map (`scan.py`, `classify.py`, `validate.py`, `emulate.py`, `gen.py`) live in the session
  scratchpad and are not kept here. The CSV is the source of truth for `move.py`.
