# U-AR-BLUR · App · the live AR camera behind every glass face
Size: M
Stage: plan
Base: (set at go)
Paths: TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Glass/*; TileStories/Assets/Settings/* (the URP renderer: one renderer feature); TileStories/Assets/Framework/AppShell/Tests/PlayMode/*; TileStories/Assets/Framework/DevTools/Device/*
Model: opus, medium

Goal: in AR, every n1 glass face blurs the live camera view behind it, as it already does over the flat wall (U-CL-PROP-MEDIA: `AppGlassHost` feeds the app's one hidden `TsGlassSource` the flat wall's photo). Text on glass reads at ≥ 5:1 by blur and ink, not by opacity.
Replaces: the AR case of `AppGlassHost.Feed` (today: no world → glass is face alpha only, no blur).
Out: new looks or tokens (blur sigma, saturation, faces stay as the App tab sets them); other domains' pages.
Look: the kit demo pages' glass (App tab level 1, `TsGlassSource` over a picture); the decided mockups (glass over the wall in all 4 looks).

## Pack
- Developer (21 Dec): «tudo mais glassmorphism», glass and depth everywhere in AR; the page panel stays n1 glass (`--ts-cmp-page-panel = raised n1`); contrast floor 5:1 text, 3:1 buttons/icons.
- Today (U-CL-PROP-MEDIA G2): `TsGlassSource.App` + `AppGlassHost` in AppShell; flat wall works, Editor cost 1.6–1.8 ms CPU per re-blur (re-blurs only when the wall moves); GPU not measured.
- Developer (21 Dec, later): blur rejected, it breaks the «camera behind» feeling. Working glass = D: `--ts-surf-glass-a` .70, `--ts-surf-glass-blur` 0. At blur 0 `TsGlassSource` keeps no blurred copy and the glass faces paint their plain rgba over the camera, so this round is **not needed** while the blur stays 0. It wakes only if a blur > 0 comes back.
- Plan to weigh (recommendation: A):
  - A. A URP renderer feature copies the camera colour after opaques/transparents, before the UI, into a ¼-res RT; `AppGlassHost` gives it to the source each frame (`Show` with an identity place) and blurs at ¼ res. Estimate on a mid phone: 1 copy + 2 halvings + 2 blur passes at ¼ res ≈ 0.5–1.5 ms GPU per frame; throttle to every 2nd frame if over 1 ms.
  - B. Read the AR background texture (ARCameraFrameEventArgs; YCbCr on Android) and convert in the copy pass: no second copy of the scene, but no 3D markers in the blur and a per-platform shader path.
  - C. Blur only when a glass face is over the camera (most screens): skip when no n1 face is shown.
- Device: measure on the evening device build (FrameTimeReadout: ms/frame with and without the source), both walls; device builds run alone.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | in AR the app source holds the camera view, blurred per blur token | test: AppGlassHostTests | source has a world in AR and on the flat wall; none when no wall | open |
| 2 | design | glass over the live camera, 4 looks | img: TestEvidence/rounds/U-AR-BLUR/ar_glass.jpg | the wall blurred behind the item panel; text reads | open |
| 3 | perf | the cost on the device | file: TestEvidence/rounds/U-AR-BLUR/cost.md | ≤ 1.5 ms/frame GPU on the reference phone, measured with and without | open |
