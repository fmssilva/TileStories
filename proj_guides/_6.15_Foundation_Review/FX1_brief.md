## `And now: Unity block FX1 -- Services · Kit de efeitos de UI, parte 1 (regras + motor, sem ligar ecrãs)`

**GATE:** Unity, branch `unity/m2-services`. ENGINE ONLY (`__AI_Architect.md` §5).
- The plan is approved by the Architect (2026-12-05), so there is no plan gate. Questions go in the report, each with its recommendation taken.
- Plan = the planner's report: steps E1 + E2, plus the small UiMotion fix. The rest (E3-E9) comes after the Monday 7 Dec tablet session.
- **The DeviceBuild is Sunday 6 Dec in the evening.** Keep the tree green and buildable at every step; if this round isn't green by Sunday 15:00, stop and report (the build takes the HEAD before it).

**Unity restart:** Unity has been open since 02:09 (> 12 h), so restart it before any run (packet §6).

**Heavy lock** (`%TEMP%/ts_heavy.lock`):
- guarded take and release with a token;
- ≥ 1.5 GB available;
- take it the moment it is free; only the releaser waits 10 s;
- a Lab lane shares it.

Every run goes through `EditorAutomation.Preflight()`. Commit nothing.

**Decided (do not reopen):**
1. Own `UiEffectDriver` (native, injectable clock); no DOTween, no `experimental.animation`.
2. Templates are a C# `PageTemplateView` with zone constants (not UXML). Templates themselves come later (E7).
3. The cues collect / wrong / page become domain cues later (CueRegistry), not roles.
4. OpenFromOrigin is validated first on the card preview → page and the Settings button → menu (E5, after Monday). The AR panel follows M2b.
5. Wall labels: the shared pure curves + a Wall player, with M3, after Monday.
6. Open-from-origin clip: one absolute clip box (height animated, rounded overflow). Fallback: scale + fade.
7. Unity follows the Lab export; any visible change is gated by prints.
8. Press sound/haptic fire on click (as today).

**Steps** (search before creating; existing owners are in the plan):

1. **E1 · the pure layer** (`Services/Runtime/Rules/Effects/`, `Records/`). Nothing calls it yet.
   - `EffectRoles` (the 14 roles).
   - `EffectLibraryRecords`: MotionPreset (keyframes, tokens, Reduced form, loop), SoundPreset, HapticPreset, EffectLibrary.
   - `EffectRoleRule.Resolve`, `EffectCurveRule.Sample` (out-back, bounce, multi-keyframe), `OriginZoomRule` (the Lab's numbers from `card/page-open.js`), `ParallaxRule`, `CarouselTurnRule`.
   - Library seeded from today's 9 `EnterExitPresetRule` presets + the V7e names as provisional values, each marked provisional until the Lab export lands.
   - `EnterExitPresetRule.Plan` reads the library. Its behaviour is identical; prove it with its existing tests.
2. **E2 · the player** (`Services/Runtime/Ui/Effects/`): additive; no screen is wired to it.
   - `UiEffectDriver` (pooled, injectable clock; writes only opacity/translate/scale/rotate + one clip box).
   - `EffectHandle`: one slot per element and channel; a new play cancels the old at its current pose and drops the old callbacks.
   - `UiEffects`: Play / Enter / Exit / OpenFromOrigin / CloseToOrigin / Turn / Parallax / Attention / Feedback (Feedback → UiCueService).
   - The ComponentGallery gets an Effects page + `FrameStripCapture` (t = 0, 0.25, 0.5, 0.75, 1; each role × 2 styles).
3. **The UiMotion interrupt bug** (found by reading). `UiMotion.Play` never cancels an earlier play on the same element: a quick close-then-reopen removes the element.
   - Fix it in place, the smallest way: a per-element play token, so a newer play drops the old timer and callbacks. A test proves it: Exit then Enter on one element, and the element stays.
   - Only this; the fold into UiEffects is E4, after Monday.

**Tests** (Feature tier, target ≤ 5 min):
- EditMode: `EffectRoleRuleTests`, `EffectCurveRuleTests`, `ReduceFormsTests`, `OriginZoomRuleTests`, `ParallaxRuleTests`, plus the existing EnterExitPresetRule tests unchanged.
- PlayMode, on the gallery scene: `UiEffectsGalleryTests`.
  - Each role × 2 styles ends at rest.
  - OpenFromOrigin rects at 0 / 0.25 / 0.5 / 1 within ±1 px, on the injected clock.
  - Interrupt mid-way returns cleanly, with done fired once.
  - Reduce Motion gives a crossfade with zero travel.
  - Exit then Enter.
- Plus the UiMotion fix test, and the existing AppScreens / EntryPage / Start fixtures that use UiMotion (name them).
- One planted break per new family; each must go red.
- No CORE or whole-EditMode runs (a whole EditMode run counts as CORE). A reason to widen goes in the report.

**Prints:** the frame strips (Effects page, both styles), for the developer.

**Report:** round-close with the exact path list, and the time per phase (build, walk, tests, lock waits). Include a short plain-language orientation (what exists now, how a screen will call it), for the developer.
