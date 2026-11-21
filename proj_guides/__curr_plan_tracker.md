# Plan tracker: Lab round P3.5b9 (the FULL repair that closes the scope bar)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P3.5b9". HEAD b5a6301 (the tree is b8b, 7b24892). No git writes.
Scratch: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b9\`
(`alone/` the reruns on HEAD; `fix1/`, `fix2/` the reruns after the fixes; `mut/` the last reruns, mutations and the self-test;
`run_alone.ps1` checks mains and CPU before each file; `probe.js` a page probe; `b6/` a git archive of e059a53, served on 8644 for
test11l's comparison, pid 24812, mine, stopped). Port 8642 (pid 15400) not mine: untouched.

## The 30 files (class after the alone rerun; fix; green alone on the final tree)
| file | class | fix | green |
|---|---|---|---|
| test10t | Stale (P3.5b6, call 42 b) | --u-warn joins the Editor's own colours | yes |
| test10n | Stale data (P3.5b7-b7c) | script.json re-exported (569) | yes |
| test10k | Bug (P3.5b6: data-tag shared by kTags and Lenses) | lenses.js `data-topic`; test selector | yes |
| test8m | Bug (same) + Stale (P3.5b4 one box) | the same; 3 name boxes | yes |
| test10x | Stale (P3.5b6: a row part) | [once] finds a row part by its own mark | yes |
| test11j | Stale (P3.5b5: publish.py imports voicebench/pack.py) | the temp copy holds pack.py | yes |
| test11l | Stale (P3.5b7: Expert's promise words) | base re-recorded (diffed tag by tag vs e059a53) | yes |
| test9q | Stale (13.0: Fun's promise) + Decision D1 | 13.0 as Fun; the score waits for its callback | no (D1) |
| test9qs | Decision D1 | - | no |
| test9e | Stale (P3.5b7b, P3.5b7) | words' button; wordFor | yes |
| test9r | Stale (P3.5b7, P3.5b7c) | GONE rows named; A returning visit; PT · Expert cell | yes |
| test8l | Stale (P3.5b3b) | 7 words | yes |
| test8h | Stale (P2, e7a94bf) | 12 words | yes |
| test8j | Stale (P3.1 / P3.4 dim on tokens) | the dim's alpha and reach | yes |
| test9m | Stale (P3.4 slot, Message; P3.5b7) + Bug (the scene's toast line) | scenes.js .ts-message__sub; selectors | yes |
| test9n | Stale (P3.5b7, call 43 a) | sample On the bar | yes |
| test9f | Stale (P3.5b7) + Decision D2 | wordFor | no (D2) |
| test11e | Stale (P3.4 f4aae3c: the Play's disc) | read the disc | yes |
| test9k | Stale (P3.5b7c, P3.5b7) | no cap / gap; hunt tags; preset call gone; 15-min summary | yes |
| test9l | Stale (P3.5b7) + Timing (FULL's real clicks) | wordFor | yes |
| test10z | Bug (P3.4: inline 18 px on the bar's icons) | sections.js sicon without a size there | yes |
| test9se | Decision D2 | - | no |
| test9sc | Decision D2 | - | no |
| test9g | Stale (P3.5b7) | 80 rows (aud rows are tags); wordFor | yes |
| test10a | Timing ([focus] FULL only; [opening] 12 frames) | - | no (timing) |
| test9h | Stale (P3.5b7) + Decision D2 + Timing ([room]) | wordFor | no |
| test9x | Stale (P3.5b7b) + Timing ([promise]) | words' button | no (timing) |
| test9z | open (hop bubble, 21 px first frames) | - | no |
| test9w | open (Poll, scroll; red in earlier FULLs) | - | no |
| test9ea | Stale (P3.4 rows) | BEFORE rows | yes |

## Steps
- [x] 1 Reruns alone on HEAD (all 30), the table
- [x] 2 Stale fixes in tests, each rerun alone
- [x] 3 Bug fixes in src/ (lenses.js, sections.js, scenes.js), build 0, nav bar captures before / after identical
- [x] 4 Data: script.json re-export
- [x] 5 Mutations (10x MUTATE2, 11j, 9r, 11l, 9m, 10k, 11e, 10t: red), self-tests every tab bad=0 (10.9 min), build 0 (mut/)
- [x] 6 Docs: README notes (9r, 10x, 11j), PROTOTYPE_STRUCTURE (sections.js, lenses.js), merge plan "P3.5b9 done", this tracker
