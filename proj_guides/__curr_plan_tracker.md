# Plan tracker: Lab round P8.6 (call 105: azu_tile out, test11l's new base, P8.5's open reds)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.6". HEAD b3a1ba6 briefs it. Calls 100-105.
Scratch: `...scratchpad\p86\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes. Server 8642 stays up.
Out: voice renders, new sounds, new gestures, Unity, the FULL tier.

## Steps
- [x] 0. Build at 0.
- [x] A. azu_tile out: `azu_tile.glb`, `azu_tile.blend`, `tile_face.png`, `thumbs/tile.png` deleted (nothing else reads them);
      `rig_meshy.py` thumbs() default without the tile; `_3.7` §10 / §11 say it was removed in call 105.
- [x] B1. A copy of the base's commit (07f8d84) on 8644 signs 48 of 48 as `test11l_base.json` (with its voicebench); its signature
      compared piece by piece with the tree: only the kit's psst group (97 c, 98) and try -> show (100 d, 101 a) differ.
- [x] B2. Pixel pairs (main, demo, story, gallery, the kit, the card at Full past the hero; four combinations): the chips' 500 (90 c),
      the nav labels' 500 (91 a), the model's still (93 b), the psst (97 c); a bug found: the tight bar not applied when the hero
      shows the bar (`card/hero.js` barAfterHero fits it now; test10z [labels], MUTATE red). Sheet `p86/cap/t11l_diffs.png`.
- [x] B3. RECORD=1 on the tree (48 of 48 equal to the classified dump); test11l's header names the record.
- [x] C0. The seven C files rerun alone on the tree (`p86/rerun_head`): red 9z, 9sc, 11w (tap, draw), 9ea (Try row), 9ja (spotlight, B/A); green 9f, 9db.
- [x] C1. test9z [bubble]: the bubble grows from its tail (transform-origin); the head followed by its bone; [seek] rerun.
- [x] C2. test9sc: the edge lean's hit square steps clear of the tip's bubble (`mascot/placement.js` azHitPlace).
- [x] C3. test11w [tap]: the live 3D canvas took taps past its host (`canvas.az3d{pointer-events:none}`); [draw] both modes at one frame time.
- [x] C4. test9ea: the ladder's row is Try (P8.5); The start's foldout opened from closed; 394 s (440 s of 488 in the Guidance row presses).
- [x] C5. test9f long press: wait for the tip's landing (tipPlaced) as the swipe does (green alone in C0).
- [x] C6. test9ja: Spotlight measured after landing; B/A cue shows (cuePlace re-checks); the finger in the file's sequence OPEN.
- [x] C7. test9db green alone; test11w [draw] at one frame time.
- [x] D. Tests each alone: test11l, test8w, the C files (one background script), test12k-test12n, the full self-test once.
- [x] E. Maps, the merge plan's "P8.6 done", the report.

## State
- Paused by the Architect mid after1 (test9f / test9ea killed); after1 so far: 9sc 110/0, 11w 28/0, 9z 22/0, 9ja 49/1 (B/A).
- Build at 0 after A/B. test10z 14/0 ([labels] new), MUTATE 6 red.
- Final: all files green alone but test9ja's B/A finger; self-test bad=0 (ok=3051) 14.8 min, peaks 572/445/666/1011 MB. Merge plan call 107.
