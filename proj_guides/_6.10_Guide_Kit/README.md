# 6.10 · The Guide kit (the guide block of M4-M7)

The pure rules of the guide (_6.0 §4 M4-M7 "the guide (with the Ask proxy)"; _4.12 §6 "O guia"), ported from the Lab where it decided
them and written from the plan where it did not (Ask with the real Claude API for the pilot, _6.0 §9), with their records and their
EditMode tests, ready for the guide's builder to place in a new `Assets/Framework/Guide/` (and three Services files) and compile. Nothing
here has touched the Unity project.

- **What it holds:**
  - **the tour plan:** who hears a step (Quick · Normal · Deep and Fun · Expert through M2's `ShownRule.StepShown`), its words, the tour's minutes ("a short tour" under 2), where a step plays (the stage ladder, the balloon's size), when its moment plays (start, end, a word per version), its Go to a time (M1's `StepTimeOf`; home at the next step and always at the end), the lead-in a time step says, Previous (`TourPlanRule`, `TourStageRule`);
  - **the warm link lines:** Azu's intro lines picked by the place and the step, never twice in a tour, the name in at most two, under the cap, joined to the block's words as a guide would say them, never "Now + block name" (`TourIntroRule`, `IntroPicker`);
  - **pacing:** the one pace of every unprompted offer (`OFFER_PACE`: 4 minutes, the first 3, three asks, three Not nows, the Solemn quiet, the shows) in Services (`OfferPaceRule`, **now held by the M2 Services kit**: the end of `_6.8_M2_Services_Kit/Runtime/Rules/Unprompted/UnpromptedRule.cs`, under the one unprompted manager; this kit's copy retired, its tests stay here); the answer-open state, the free moments, the ambient offer (its owner the Guide) and the in-tour asks (`OfferMomentRule`); the tips' fixed gates (`GuidanceGateRule`);
  - **the voice-line keys:** the text hash that keys an Addressables clip (`VoiceLineKey`: FNV-1a of "lang|text", the same 8 hex digits voicebench writes), the clip's address, the recipe's stand-in, the one estimator of a line's seconds; the read-along timing (`ReadAlongRule`); who speaks a line and the fallback when a clip is missing (`GuideVoiceResolver`: recorded, live, the device or Silent; an answer live first);
  - **Ask:** the time and places a question asks for (`AskIntentRule`), who answers (`AskEngineRule`: the model only in a development build with the key in the device's secure storage, the visitor's consent, online and under the session's cap; else the offline reading), the request shaped with no key and no network (`AskRequestRule`: the context the guide sends, the photo off, the game's rule, the token floor), the answer's citations and the offline search (`AskAnswerRule`), the tools and their policies (`AskToolRule`), asking during a game (`GameAskRule`: a hint, never the answer).

  In all: 16 rule types and one picker (`OfferPaceRule` and its 5 records in `_6.8` since its K3), 43 records (5 files here + the pace's 5 in `_6.8`), 12 Data records (3 files) and **60 NUnit tests in 7
  fixtures**. They port 41 of the 49 Lab Node checks on these sources and the pure kernels of 9 browser checks, on the Lab's own data
  (`LabGuideFixture`: the palace's written tour, its Go to a time, Azu's intro lines, test10l's voice sets, four real rendered lines).
- **What it is not:**
  - the runners and views: the tour runner (`WorldTourController`), the voice service (`GuideVoiceService` over `IAudioOutput`), the balloon, the dock, the panel, the mascot, the toasts, the read-along's painter;
  - the network: no request is sent here; the host's transport adds the key (read from `Services.ISecretStore`, `SecretNames.AskApiKey`) and sends `AskRequest`;
  - the Editor rows and drawers (cited in §3 by their EditorIndex ids);
  - the tour from the card's builder, the guidance scheduler's scores, Tell me more, the saved place, the tour's end, the leash: PORT_MAP §8 (the 20 % left).
- **The map:** `PORT_MAP.md` lists every Lab function and check, where it went or why it stayed out, and what each kit type replaces or adapts in Unity (§9).
- **Reused, never duplicated:** M2's `ScopeCell`, `WordCellRule`, `ShownRule` / `ShownTags`, `MotionRule`, `ConsentRule`'s `ConsentAnswer`; M1's `TimeRule`, `StepTimeOf`, `TimeMover`; M3's `LookAwayRule`; Unity's own `Services.AudioSpeedRule`. M3's `OnTapRule` and the Wall Life director are the host's seams (§3). The compile check builds against the three kits' sources and that Unity file.
- **Compiled and run:** see §6.

## 1 · Where each file goes

| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Data/GuideDocument.cs`, `GuideScript.cs`, `VoiceSetManifest.cs` | `Guide/Runtime/Data/` + a new `Guide.Runtime.Data.asmref` | `TileStories.Data` (L3) |
| ~~`Runtime/Rules/Pacing/OfferPaceRule.cs`, `Runtime/Records/OfferPaceRecords.cs`~~ **retired here (2026-12-02):** the one pace is `_6.8_M2_Services_Kit/Runtime/Rules/Unprompted/UnpromptedRule.cs`'s end, unchanged; copy it from there (M2a6) | `Services/Runtime/Rules/Unprompted/` (_6.8 README §8.3) | `TileStories.Services` (L1) |
| `Runtime/Rules/Voice/VoiceLineKey.cs`, `ReadAlongRule.cs`, `Runtime/Records/VoiceLineRecords.cs` | `Services/Runtime/Rules/Voice/` (beside `Audio/`) | `TileStories.Services` (L1) |
| `Runtime/Rules/Words/TextFoldRule.cs` | `Services/Runtime/Rules/Words/` | `TileStories.Services` (L1) |
| `Runtime/Rules/<Feature>/*.cs` (Tour, Pacing's `OfferMomentRule` and `GuidanceGateRule`, Voice's `GuideVoiceResolver`, Ask) | `Guide/Runtime/Rules/<Feature>/` | `TileStories.Guide` (L9, new) |
| `Runtime/Records/VoiceRecords.cs`, `TourRecords.cs`, `OfferRecords.cs`, `AskRecords.cs` | `Guide/Runtime/Records/` | `TileStories.Guide` (L9) |
| `Tests/EditMode/*.cs` (7 fixtures + `LabGuideFixture.cs`) | `Guide/Tests/EditMode/` + a new `Guide.Tests.EditMode.asmref` → `TileStories.Editor.Tests` | `TileStories.Editor.Tests` |
| `_compile_check/` | **not copied**: the throwaway check outside Unity | — |
| `PORT_MAP.md`, `README.md` | stay in `proj_guides/_6.10_Guide_Kit/` | — |

Let Unity make every `.meta`. Namespaces: the Data records `TileStories.Data`; the Services files `TileStories.Services`; the Guide
records and rules `TileStories.Guide`; the tests `TileStories.Editor.Tests`.

A grep of `Assets/Framework` on 2026-12-01 found no Guide domain and none of the kit's type names. One name was kept apart:
`GuideVoiceSettings` (Find has `SelectFilterSearchSettings.VoiceSettings`).

**The one structural rule, kept.** Services (L1) never names Data (L3): the voice rules read `VoiceLineEntry`, a Services record that
`Data.VoiceSetManifest` holds (as M2's `ScopeCell` and `MediaRecord`); `VoiceLineKey.Index` takes the lines, not the manifest.

**The order:** M1's data split and WallTime kit, M2's Services kit and M3's Wall kit first (this kit compiles on all three).

## 2 · The asmdefs

- **`TileStories.Guide`** (new, `Guide/Runtime/TileStories.Guide.asmdef`, L9) references `TileStories.WallTime`, `TileStories.Wall`, `TileStories.Data` and `TileStories.Services` (the level table allows Card and Find too; the rules need neither). `AssemblyLevelTests` gets its row.
- **`TileStories.Data`** gets the `Guide.Runtime.Data.asmref`; it already references Services (`ScopeCell`, `ShownTags`, `VoiceLineEntry`).
- **`TileStories.Services`** needs nothing new: the three files use `System`, `System.Linq`, `System.Text`, `System.Globalization` and M2's `MotionRule`.
- **`TileStories.Editor.Tests`** references `TileStories.Guide` (new), plus the WallTime, Wall, Data and Services assemblies it already has.
- **`noEngineReferences`:** the rules and records compiled with no Unity reference at all (§6). `RulePurityTests` should list `VoiceLineKey`, `IntroPicker` and the records by name (they are not named `*Rule`).

## 3 · Using it in M4-M7

- **The tour** (`guide.the-tour` 7.2: `fixed-rules`, `in-the-world`, `guide-panel`; `places.a-poi.guide-script` 3.3.7: `the-steps`, `a-step-s-gesture`, `a-step-s-kind`, `a-step-s-where-and-on-the-wall`, `a-step-s-go-to-a-time`):
  - as a tour starts, `TourPlanRule.Told(script.steps, ref => block's ShownTags, profile's ScopeOptions, fits)`; each step's words `Says(step, lang, audience, blockWords)`;
  - its stage `TourStageRule.Resolve(step.where, the kind's StageDecl, has, motion.Reduce)`, the balloon `SizeFor(stage, asks, tour.balloon_*)`; a step waits at its sentence's end while `LookAwayRule.Waits(look.State, stage)` (M3);
  - its On the wall: `MomentOf(step.on_wall_at, step.on_wall_word, version)`; at that moment the host calls M3's `WallLifeDirector.Fire(state, uses, step.on_wall, now)`; while the tour plays, `LifeContext.Told` is the told place and `Spotlight` follows `guide.the-tour.during-a-tour-the-rest-of-the-wall`;
  - its time: `TimeOnStep(timeRule, step, blockTimes, StepK(steps, i), movedByStep)` → `TimeState.SetTime("years", ..., TimeMover.Step)` or `Home`; at the end or Stop, `HomeOnStop`; its lead-in `LeadOf(...)` (the `at_time_*` words) is said first;
  - the minutes on the hero's button and the ✦ menu: `Minutes(VoiceLineKey.LinesSecs(steps' words, speed, reference set))`, `IsShort`;
  - Previous: `Previous(speaking, word, words, now, lastTap)`; M3's On tap's Tour button (`OnTapRule.Buttons`) starts the tour through the same runner.
- **The intro lines** (`guide.the-tour.tour-from-the-card`): one `IntroPicker` per tour and language, with `Seed(place, places with a card)`, the sets' lines from `guide.json`'s `intro_sets` (their words in the words table, `MaxWords` over every language), the place's name and "this place" (`at_name_it`); each step's text `TourIntroRule.Join(pick.Text, body, lang)`; the end's line `Pick("end", free: true)`; Back to the game `Pick("gameback")`.
- **Pacing** (`guide.the-mascot-speaks-up` 7.4: `azu-s-offers`, `overall`; `guide.the-mascot.speech-on-screen-and-captions.ask-when-the-sound-is-off`):
  - the host keeps one `OfferPaceState` per visit (`Often` from `offers.often`, `T0` the visit's start); each tick it fills `MomentFacts` and sets `Busy = OfferMomentRule.Busy(facts)`, with `AnswerOpen = OfferMomentRule.AnswerOpen(askOpen, askAboutTheViewOpen)`;
  - an ask: `AskFree(facts)`, then `Due(asks, memory, may)`, then `OfferPaceRule.May(state, now, OfferKind.Ask)`; its answer `Answer(ask, pick)` and `OfferPaceRule.After(state, kind, outcome, now)`; it folds after `FoldAfterS(lineSecs)`;
  - the ambient offer: `AmbientFree(facts)`, the place in the middle through `Step(dwell, id, now, AmbientSeconds(offers.ambient_s))` among `AmbientCandidate`s, then the pace's `Ambient`;
  - WallTime's day offer, Stories' shows and Routes' look suggestions ask the same `OfferPaceRule` (Services);
  - the tips: `GuidanceGateRule.Gate(facts, now)` and `TourGate(item.duringTour, facts)` before the scheduler's limits.
- **The voice** (`guide.the-mascot.voice-and-guide` 7.1.2: `the-voice`, `speeds-speed`, `a-line-with-no-recording`, `spoken-answer-voice-of-the-answers`; `guide.the-mascot.speech-on-screen-and-captions.highlight-what-is-read`):
  - a pack per set and language (`VoiceSetManifest`), indexed once with `VoiceLineKey.Index(manifest.lines)`; a line's clip `Find(lines, lang, text, step.recipe)` and its address `AddressOf(set, lang, key)`;
  - who speaks: `GuideVoiceResolver.For(new VoiceRequest {Lang, Kind, Voice = guide.voice, Visitor, Env})`; a clip missing (or failing to load) is `NextAfter(plan, VoiceSourceKind.Recorded, whys)` and Speaking now shows the whys;
  - the read-along: `WordAt(entry.words, clipTime)` each frame, `Passed(prev, k)` lit in order, `Target` / `Head` with `Glides(tour's glide, profile.Motion, reduced)`; the device voice's events through `Pace`, `DeviceWordMs`, `FollowTheTime` / `EstimateWord`; a seek `SeekTime(words, from)`.
- **Ask** (`guide.ask-the-mascot` 7.5: `what-the-visitor-sees`, `knowledge`, `its-tools`, `the-engine`, `the-development-key-field`; `guide.games-on-the-tour.asking-during-a-game`):
  - `AskEngineRule.Choose(guide.ask, new AskDeviceFacts {HasKey = secrets.Has(SecretNames.AskApiKey), Online, DevelopmentBuild, Consent, AskedThisSession})`; offline: the note `NoteKey(FailureOf(choice))` and `AskAnswerRule.Search(question, library)`;
  - the model: `AskRequestRule.Shape(guide.ask, mascotName, placeName, library, show_how offered, context, GameAskRule.ModelRule(game, paused, hint), question, tools, step)`; the tools from `AskToolRule.Manifest(ask, onWall, hasHowItems)`, each call `CheckIds` then `Decide`; at the end `FailureOf(status, timedOut, cancelled, stop_reason)`, `FallsBack`;
  - the words shown and said: `AskAnswerRule.Live(streamed)` while it streams, then `Clean(text, targets, points, inView, ask.general)` and `GameAskRule.Guard(text, game)`;
  - during a game: `GameAskRule.About(question, game, game_ask.strict)`, the ladder `Steps(game, game_ask, whereFound)` and `Next(steps, taken)`, `WrongOf`, `Band`.
- **The development key field** (`guide.ask-the-mascot.the-development-key-field`, Unity-only) is DevTools' `DevSettingsPanel` writing `ISecretStore`; no kit type touches it.

## 4 · Decided while porting (the builder's, to confirm)

1. **Times in visit seconds** for the pace, the moments and the gates (the Lab counted ms).
2. **"The published Lab" is a build without a live voice** (`VoiceEnv.LiveAllowed`); the words say "this device" and "this build".
3. **The offer pace lives in Services** (L1), its lowest owner: WallTime (L5), the Guide (L9), Stories (L10) and Routes (L11) all ask it, and the plan's tree puts "offers" in Services.
4. **Ask's prompt is split**: a stable system text per place (who the guide is, the library, the rules) and the turn's user text (language, audience, lens, where the visitor is, a game's rule, the question last). The system text can be cached, and the visitor's words never sit among the rules.
5. **A refusal is a failure** like a timeout: the note and the offline answer. A cancel shows nothing.
6. **One fold** (`TextFoldRule`, Services) for Ask's time parser, the game detection and, later, the finder.
7. **The tools' places are capped at 5** in `ListPlaces` (the Lab capped them only in the tool's schema).
8. **`offerFirst`** ignores a kind outside its order (the Lab sorted such a kind first).
9. **The Lab's model id stays the Editor's value** (`claude-haiku-5-5`, 7.5 › The engine), data, never code.
10. **The game guard leaves out number words** ("seventeen fifty-five" is not caught; the year in figures is): PORT_MAP §8.

## 5 · Open questions, each with a recommendation

1. **Ask and the consent.** The developer's decision says the consent's words name the AI service. A question sent to the model is personal data going to a processor. The options are:
   - (a) the model answers only after the visitor's Yes; before it or after No, the offline reading answers, with its note; `ConsentRule` gains `SendKind.AskQuestion` (one gate in Services, M2's file), which `AskEngineRule` then calls;
   - (b) no consent: a question is the visitor's own act, like a correction, with a one-line notice at the first question.

   **Recommended: (a).** The pilot runs under ethics approval and one Yes covers metrics, crashes and Ask; the kit implements (a) with `ConsentAnswer` until the `SendKind` lands.
2. **Where the voice-line key lives.** M1's voiced tour step (built now) needs it before the Guide exists. The options are:
   - (a) `VoiceLineKey` and `ReadAlongRule` in Services (`Services/Runtime/Rules/Voice/`), as the plan's tree ("audio/voice/speech") says, and M1's step uses them; `GuideVoiceResolver` in Guide;
   - (b) all three in Guide, M1's step moving into the Guide later.

   **Recommended: (a).** If M1 wrote its own hash, it is replaced by `VoiceLineKey.Key` (the same FNV-1a: the tests prove it on four real voicebench lines).
3. **The ambient offer's owner.** The Lab made it a route rule (6.0 › Routes › The ambient offer) with the guide's pace (7.4). The options are:
   - (a) the Guide owns it (`OfferMomentRule`: the free moment, the dwell, once a place; Azu speaks it), its switch and seconds stay in `OfferSettings` with the Editor row where it is; Routes passes "a route is playing" and reads the dwell (`OfferMomentRule.Step`) for its stops' wake;
   - (b) Routes owns it (L11), calling the Guide's voice.

   **Recommended: (a).** Azu speaks it, 7.4 paces it, and the lowest owner of the dwell then serves Routes too.
4. **The request's tokens.** The Lab sent `max_tokens` 400 (7.5's "longest answer"). Claude Haiku 5.5 thinks by default, and its thinking counts against `max_tokens`, so 400 can cut an answer short. The options are:
   - (a) the request asks at least 1024 tokens at effort low, and "at most 3 short spoken sentences" in the prompt keeps the answer short; the Editor's longest answer still raises it;
   - (b) send exactly the Editor's value.

   **Recommended: (a)** (implemented). Check the answers' length and cost at Thursday's device session.
5. **Photo of the view.** Sending the camera's frame to the model can carry bystanders (GDPR, children). The options are:
   - (a) off by default for the pilot, the switch kept (7.5 › Knowledge), on only on the wall;
   - (b) on, with a blur of faces first.

   **Recommended: (a)** (implemented); (b) after the pilot if the answers need it.
6. **The live voice in Unity.** Ask's answers are said live (Azure, ElevenLabs) when a key exists. The options are:
   - (a) a live voice only in a development build with its key in the device's secure storage, as Ask's key (`LiveAllowed` = development build; `LiveKeys` from `ISecretStore`); a release build says answers with the device voice;
   - (b) no live voice in Unity: recorded lines and the device voice only.

   **Recommended: (a)** for the pilot (the developer's own tablet), the proxy taking both keys off the device in February.
7. **The offline reading's synonyms** are the Lab's demo list (earthquake → 1755, …). **Recommended:** a per-wall list in `guide.json` (7.5 › Knowledge), written with the historian; the kit's default stays the Lab's until then.
8. **The voice pack's word times.** voicesets.js writes `[[s, e], ...]`, which JsonUtility cannot read. The options are:
   - (a) one flat float list per line (`[s0, e0, s1, e1, ...]`), written by the importer;
   - (b) a `{s, e}` object per word.

   **Recommended: (a)** (implemented): smaller files for about 3,800 lines a set, one reader.
9. **The guide schema draft.** `_6.3_M1_Data_Kit/schemas/guide.schema.json` disagrees with the Lab (`voice.live` and `voice.device` booleans, `voice.speeds` a list, `voice.answers` a string). **Recommended:** regenerate it from `GuideDocument` and `GuideScript`, as M2's question 10 did for media.
10. **The guide's own Data folder holds the voice manifest.** **Recommended:** yes, `Guide/Runtime/Data/VoiceSetManifest.cs` (the guide's packs); Stories' cameo lines are rendered into the guide's own set (the Lab's rule), so no second manifest.
11. **A written tour's minutes.** The Lab showed a fixed 3 for a written tour; the kit computes every tour's minutes from its words (the palace's: about 2). **Recommended:** computed for every tour, so the hero's button, the ✦ menu and the routes' minutes agree.

## 6 · What was checked, and what only Unity can check

**Checked here, outside Unity**, as the M1, M2 and M3 kits (no .NET SDK on this PC):
- `_compile_check/build_and_run.sh`: Unity 6's bundled .NET 6 runtime runs its bundled Roslyn `csc.dll`, first on the M2, WallTime and M3 kits' `Runtime/` plus the project's `Services/Runtime/Audio/AudioSpeedRule.cs` (read only; one library cached in the scratch folder), then on this kit's `Runtime/` + `Tests/` + the 40-line reflection runner;
- C# 9, against the plain .NET 6 assemblies (no UnityEngine), and Unity's own `nunit.framework.dll` from the project's `Library/PackageCache` (read only);
- one compile at a time, only with 2 GB free (the script waits otherwise); output in the session's scratch folder, never in a kit or the project.

Results:
- **0 errors, 0 warnings** (`-warn:4`);
- **60 of 60 tests pass**;
- **207 mutations** (P the pace, K the keys, R the read-along, V the resolver, S the stage, T the tour plan, I the intro lines, M the moments, G the gates, A the intents, E the engine, Q the request, N the answer, O the tools, X the game), **each turning at least one test red, and every one of the 60 tests red under at least one** (`_compile_check/mutate.py` copies the kit to a scratch folder and applies them one at a time; nothing touches the kit). On the first run N7 did not compile (its removed `if` left a declaration as the loop's body); it now empties the body and turns `Offline_*` red. The full run was made just before `VoiceLineKey.Index` began taking the lines instead of the manifest (no mutation touches it); the final kit compiles clean with 60 of 60, and N7 and K9 were run again on it. Among them the Lab tests' `MUTATE` twins: answers ordered as lines (test10l, V1), the live voice not the set's (V4), the phone's voice not for answers (V10), the visitor's speed ignored (V11), the fallback ignored (test12o, S4), one word for every version (test12q, T8), the pace always lets a show speak (test13z, P5), and the offers over an open answer (item 219, P2 and M2).

Run the check again with `bash _compile_check/build_and_run.sh <scratch folder>` (Git Bash). Run the mutations with
`python _compile_check/mutate.py <kit folder> <scratch folder> [ids...]` (207 mutations, about 45 minutes; `--check` only checks that
each applies once). The P mutations change `_6.8`'s pace: the script copies the kits it compiles beside it and rebuilds their DLL for each.
The build also compiles the Design System kit's `Runtime/` (the Wall kit's On tap needs its actions) and passes its arguments through a
response file (the kits' sources pass Windows' command-line limit).

**Only Unity can check these:**
- **JsonUtility on the records:** `List<ScopeCell>` cells, the nested `ShownTags` in `GuideStep` (null when absent), `List<float>` word times, the initialisers kept for missing keys (`set` "azure-ryan-duarte", `often` "sometimes", `cap` 40); `@ref` serialised as `ref`.
- **Unity's API profile:** `string.Normalize(FormD)` and `CharUnicodeInfo` under IL2CPP on Android (the fold), `Regex` with lookbehinds; all in .NET Standard 2.1, but only Unity's compile and a device prove it.
- **The Test Runner** finding the fixtures through the new asmref.
- **The device:** a clip's time against `WordAt` (the AudioSource's time at a pitch-changed speed), the platform TTS's word events (Android's TTS sends ranges; iOS's sends words), the secure store's key reaching the transport, the answers' length at 1024 tokens and their latency in the museum's Wi-Fi.
- **The guards:** `RulePurityTests` and `DataInertTests`: by reading, every rule and record is plain C#; the Data records name only `System`, Services (`ScopeCell`, `ShownTags`, `VoiceLineEntry`) and the Data assembly.

## Decided by the Architect (2026-12-01, to confirm)
The kit's eleven questions are all taken as recommended:
- **Ask:**
  - The AI answers only after the visitor's consent. `ConsentRule` gains `SendKind.AskQuestion`.
  - A request asks for at least 1024 tokens, at effort low.
  - The photo of the view is off by default for the pilot.
  - A live voice works in development builds only, with its key in secure storage, the same as Ask.
- **Voice:**
  - The voice-line key lives in Services: M1's voiced step uses `VoiceLineKey.Key`.
  - A voice pack's word times are one flat list of floats per line.
  - `VoiceSetManifest` goes in the Guide's Data folder.
- **Guide data:**
  - The Guide owns the ambient offer, and Routes reuses its dwell timer.
  - The offline search's synonyms are one list per wall in `guide.json`, written with the historian.
  - `guide.schema.json` is regenerated from the kit's records.
  - A written tour's minutes are computed from its words.
