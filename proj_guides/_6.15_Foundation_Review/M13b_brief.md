## `And now: Unity block M13b -- Feedback · O modo estudo ligado`
GATE: Unity, branch `unity/m2-services`. ENGINE ONLY (`__AI_Architect.md` §5). Part 2 of the M13 plan, approved by the Architect 2026-12-05. No plan gate; questions go in the report, each with its recommendation taken.

Part 1 is M13a (b578965):
- the `TileStories.Feedback` assembly;
- records `Questionnaire` / `QuestionnaireItem` / `SurveyPlan`;
- `StandardInstruments` (SUS / UEQ-S / opinion words, PT draft flagged);
- rules `SurveyAnswerRule`, `QuestionnaireScoreRule`, `SurveyPlanRule`, `SurveyResumeRule`, `StudySheetRule`;
- `QuestionnaireRun` + `SurveyFlow` (resume reads the session file);
- `AppFeedback.Surveys` composed in `AppStudy.ComposeSurveys`;
- the event's local-only `text` field (`ForRemote` always strips it);
- `ExperimentRule`; `AppConsent.AdaptationAuto`.

Heavy lock `%TEMP%/ts_heavy.lock`: guarded take/release with a token, ≥ 1.5 GB available, 10 s before re-taking. A Lab builder shares it. Use `EditorAutomation.Preflight()`. Index writes go under the lock, re-reading the file first, through `render_index.py` then `--check`. Commit nothing.

DeviceBuild: Sunday 6 Dec evening. Keep the tree green and buildable at every step. If this round isn't green by Sunday afternoon, the build takes the HEAD before it.

**Decided (do not reopen):**
- Typed answers stay local in the `text` field.
- A study visit ends only by the researcher's "End the visit" (now) or the visitor's Finish (skin, later). A tour's end makes only the opinion due, and only outside study mode.
- Order after the visit: knowledge → opinion → SUS → UEQ-S → exit. Exit item 1 is dropped.
- SUS says "app".
- Adaptation: the researcher assigns it by default; "auto" stays an option.
- PT draft texts are flagged and never invented.
- The study sheet is made off-device by an Editor tool.

**Steps:**
1. **Families.**
   - `app.feedback` → `app/feedback.json` (App scope): metrics, study, ages, ask, sus, ueqs, plan, assign, and the exit + context questionnaires.
   - A wall-scope `feedback.json`: the wall's knowledge set (LivingRoom ships it empty, with a validator warning "no knowledge items").
   - Both register in `FeedbackRegistrations`. Follow the pattern of `AppShellRegistrations` `app.screens`.
   - `AppConsent` is fed from the record when the wall loads, replacing its static defaults (the class stays the port).
   - Seed the exit and context EN wording from `_7.1` §4/§8 if it is there; leave PT empty with the draft warning.
2. **Resume at boot.** Right after the wall's feedback settings set `AppConsent.StudyOn`, call `AppFeedback.Surveys.Resume()`, so a survey cut short by an app kill reopens at its next question.
3. **Triggers.**
   - A study Yes → the `before` runs are pending.
   - "End the visit" → the `after` runs are pending. It is a new dev panel button in a "Study" section, with a status line: the pending run, item n of m, done.
   - A tour's end (`TourRunner.Ended` via `GuideTourHost`) → opinion due only when study mode is off (`OpinionAskRule`, ported from the Lab's `fbOpDue`). Register the Lab's `unprompted "opinion"` record (ask, priority 10, once).
4. **Study sheet tool.** A 1.7 Editor row button: pick a folder of pulled session files → write `tilestories-study-sheet.csv` through `StudySheetRule`. Test it on a temp folder.
5. **Editor rows (index change approved):**
   - Bind the existing 1.7 rows (ask, study mode, automatic metrics, ages).
   - New in 1.7:
     - "The surveys": an accordion, each questionnaire with its moment, order and On/Off. SUS and UEQ-S are read-only, with a "PT is a draft" warning. Exit and context items are edited in place, using word cells through the scope bar.
     - "Adaptation: who decides" (Researcher · Automatic).
     - "The study sheet" (the button).
   - New on 3.1.6 Questions: "Knowledge check" (owner Feedback, block M13). Items edited in place: question, options, the right one, Not sure; the before/after wording.
   - `builtBlocks` gains M13 once its rows draw.

**Tests:**
- Family round trip.
- `AppConsent` fed from data.
- Resume at boot (PlayMode: compose, kill, compose again, the survey resumes).
- Triggers, with "End the visit" really pressed (StudySceneTests pattern).
- `OpinionAskRule`.
- The sheet tool.
- `EditorRowBindingTests`, plus one real click per new control family.
- One planted break per new test family.
- Feature tier. Run CORE only if you touch shared code beyond what M13a did; name it if so.

**Prints:** POI Editor 1.7 and 3.1.6 (dark skin, 880 + 620); the dev panel's Study section.

**Report:** round-close, with the exact path list and the missing texts (SUS-PT Martins 2015, the official UEQ-S PT, the final exit/context wording, 5-6 knowledge items for the printed wall).
