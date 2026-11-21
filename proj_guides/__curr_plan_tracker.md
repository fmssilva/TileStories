# Plan tracker: Lab round P3.5b7c (Talkativeness: the pace and the ratio, by Audience and Visit length; the presets go)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P3.5b7c" + the developer's correction (the coordinator, mid-round):
**the defaults are chosen by design** for each Audience x Visit length (not to stay close to today's timelines); TIMELINES.md opens with
the 6 cells' values and one line of why each; the before/after per kind (count in 15 min by kind, most in a minute) is information only.
Scratch: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b7c\`.
Ports: 8642 (pid 15400) is NOT mine: leave it. My HEAD copy (git archive c75408c, `p35b7c/head/`, built there, mascot models copied
from proj_guides/mascote/3d) on 8644, **pid 9696 (mine)**: stop it at the end. No git writes. HEAD c75408c.

## STEP 1 (plan) -- done
The model:
- `D.guidance.pace` (s: a tip at most every N s, start to start; x2 / x4 after ignored tips, the learning; an Essential skips it) and
  `D.guidance.ratio.<app|content|fun>.<start|end>` (a weight; the kind's weight along the visit a straight line start -> end; Steady its
  value halfway) are declared fields `["audience","length"]` (`scopeDeclare` in guidance/catalog.js), read with `pv` (gdPace, gdRatio).
- Gone: `talk`, `preset`, `breathing`, `perMinute`, `perVisit`, `mix`, `kinds.*.cap`/`gap`, GD_TALK*, GD_PRESET*, gdPreset*, gdInForce,
  gdRoomNow, gdLimitNow, gdForceWords, gdMix, gdTalk; `D.app.audiences.*.guidancePreset`, 1.1's Guidance level row, gdDemoAudPreset.
- Group caps / gaps stay (a group's gap its own; 0 none).
- Migration (scope.js scopeTagsMigrate, the guidance part, first step of scopeExpandAll): per audience the old set in force (its
  guidancePreset's package or D.guidance's own) -> pace = max(room in force, 60 / per-minute in force), ratio = the Mix at s 0 and s 1;
  every visit length the same; then the old keys deleted.
- Defaults by design (pace s; ratio App/Content/Fun start -> end):
  Expert Quick 40, 60/35/5 -> 10/85/5; Expert Classic 50, 55/40/5 -> 10/80/10; Expert Deep 60, 50/45/5 -> 5/85/10;
  Fun Quick 30, 60/25/15 -> 15/50/35; Fun Classic 35, 55/25/20 -> 10/45/45; Fun Deep 45, 50/30/20 -> 10/50/40.
  (Fun Quick 25 first: 3 tips in a minute in a 10-min visit, crowding: 30.)
- Editor 7.4 Overall: Guidance, **Talkativeness** (a group: the pace slider, the ratio 3 x 2 table + its lines), Cue room, Freshness,
  the learning rows, Show less, Remember across visits. Kinds lose At most a visit and Gap. 7.6 Simulate a visit's "what moved" in pace/ratio words.

## Steps
(Code: catalog, scheduler, service, scenes, audiences, profile, app-tab, scope migration, editor + kit.js kVaries / rowCls mark, editor.css; build 0. Sims: p35b7c/sim.js -> sim_old.json (8644) / sim_new.json (8642); summ.py.)
- [x] 1.1 HEAD copy on 8644 (pid 9696), built.
- [x] 1.2 `p35b7c/base_old.json` (RECORD=1 of test11t on the HEAD copy) + before captures (cap.js before).
- [x] 2.1 catalog.js: the fields, defaults, declarations, readers; presets / talk / mix gone.
- [x] 2.2 scheduler.js (the pace, no kind cap / gap), service.js (gdCtxBase, gdLearn, audience.set), scenes.js.
- [x] 2.3 audiences.js, core/profile.js, editor/app-tab.js (1.1's row), core/scope.js (migration).
- [x] 2.4 guidance/editor.js: Overall's Talkativeness, the help, kinds' rows, demos, simulator words.
- [x] 2.5 build.py 0; look (captures after); grep [none].
- [x] 2.6 TIMELINES.md (the 6 cells + why; before / after by kind); record the new test11t base.
- [x] 3.1 test11t: [same] new base + migration, [pace], [ratio], [none]; MUTATE.
- [x] 3.2 test9i rewritten; set-ups of 9e 9f 9g 9h 9l 9x 10m 11p moved; reruns alone (+9p 9q 9t 9ja 9jb 9se 9da 11s); HEAD on 8644 for any red.
- [x] 3.3 self-tests guide, app (bad=0).
- [x] 4 Docs: EDITOR_INDEX v2.3.18, STATE_MAP, PROTOTYPE_STRUCTURE, README, merge plan "P3.5b7c done", tracker; stop 8644; report.

## Results so far
- Captures: `p35b7c/shots/` (before_* on 8644, after_* on 8642; cap.js); mosaics mosaic_ov_expert_classic.png, mosaic_ov_fun_quick.png,
  mosaic_prof_aud.png, mosaic_phone_tip2.png; zoom_top_fun1.png. Phone pixel diff: the opening (tip 1) 0 px for Expert and Fun, light and
  dark; tip 2 (Tap a marker) differs only in the simulator chip's time (0:24 -> 0:50 Expert, 0:21 -> 0:35 Fun: the pace), 1369 / 1821 px
  in (55,14)-(335,45).
- TIMELINES.md written (p35b7c/, gen_timelines.py from sim_old.json / sim_new.json; both checked equal to base_old.json / the new base).
- test11t: 44 PASS 0 FAIL (398 s); MUTATE: 13 FAILED, the new [pace] and [ratio] among them (414 s).
- Tests moved: test9i rewritten; 9e, 9f, 9g, 9h, 9k, 9l, 9x, 10m, 11o, 11p set-ups / texts. Reruns: p35b7c/reruns.sh -> reruns.txt.
- Docs: EDITOR_INDEX v2.3.18, STATE_MAP, PROTOTYPE_STRUCTURE, README, merge plan "P3.5b7c done" written.
- Reruns alone (reruns1/2/3.txt, reruns.txt): test9i 33/0 (MUTATE 22 FAILED, [ratio] and [pace] among them), 9l 41/0, 10m 14/0,
  11p 28/0, 9p 61/0, 9t 50/0, 9ja 50/0, 9jb ALL PASS, 9da 67/0, 11s 25/0; red the same on HEAD c75408c (h_*.txt, head_runs.txt, the same
  FAIL lines): 9e 1, 9f 2 (+ its crash), 9g 2, 9h 4, 9x 1, 9q 4, 9se 2. Self-tests: guide bad=0, app bad=0.
- test9l's Tap a marker wait lengthened (Fun's pace); gd5_sim's Fun bound 2 -> 3 (Expert · Classic's first visit: Fun 3, TIMELINES section 3).
- Server 8644 (pid 9696) stopped. 8642 (pid 15400) left running. Round closed.
