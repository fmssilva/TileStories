# U-CL-KIT-U1 · surface parts: Unity today vs the mockup, and the call

One row per surface part in `valores.md` §1 (level 1). **Unity today** = before this round (print: `proj_guides/_6.15_Foundation_Review/plans/U-CL-KIT-U1/today_unity_v12item.jpg`). **Crop** = mockup | Unity after this round (Premium light and Playful dark, normal wall), in `parts/`. Every call was approved in the plan (go 98708a1).

| ID | Part | valores tokens | Unity today | Call | Why | Crop |
|---|---|---|---|---|---|---|
| S1 | raised n1 (panel, search bar, nav bar) | `--ts-surf-raised-n1-face`, `-blur`, `-saturate` | `--ts-glass-panel` = `--ts-glass-bar`, alpha .895/.985, no blur | **mockup** | the glass is the wow (AT-263); real 22 px backdrop blur + saturation from TsGlassSource, the face mixed in gamma | ![](parts/S1.jpg) |
| S2 | raised light (light disc) | `--ts-surf-raised-light-face` | `--ts-chevron-light-face/-alpha` | **merge** | Unity's part, the mockup's values | ![](parts/S2.jpg) |
| S3 | raised n2 (filters panel) | `--ts-surf-raised-n2-face` | `--ts-glass-nested` .96 | **mockup** | the mockup's values; no blur of its own (sits on n1) | ![](parts/S3.jpg) |
| S4 | sunk (segmented, timeline well) | `--ts-surf-sunk-face`, `-shadow-y/-blur/-spread`, `-shadow`, `-edge`, `-ring`, `-lip`, `-lip-out` (+ widths) | `--ts-well-face` .085, flat, no relief | **mockup** | Unity had none of the inner shadow, edge, ring and lips; TsVolume draws them as inset layers | ![](parts/S4.jpg) |
| S5 | raised n3 (in the sunk well) | `--ts-surf-raised-n3-face` | `--ts-period-key-face` | **mockup** | the step rule (n3 inside a sunk well) picks it, not the caller | ![](parts/S5.jpg) |
| S6 | tone inverse (notice) | `--ts-surf-tone-inverse` | `--ts-panel` / `--ts-solid-*` plate | **merge** | Unity's plate, the mockup's colours; compensated against the wall so .94 reads near-solid | ![](parts/S6.jpg) |
| S7 | tone CTA (Guide's live bar) | `--ts-surf-tone-cta-frost` (+ the V11 lights) | V11 Live frost over TsLiveGround lights | **merge** | Unity's lights (TsLiveGround), the mockup's frost on top of them, over the blurred wall | ![](parts/S7.jpg) |
| S8 | flat | `--ts-surf-flat-face` | none (`card` = opaque `--ts-surface`) | **mockup** | in the rule and the Editor; the demo screen has no flat part (the mockup's nav bar is n1 glass, see the report) | ![](parts/S8.jpg) |
| R1 | relief + shadows | `--ts-surf-raised-relief`, `-raised-n1/n2/n3-shadow` | `--ts-glass-volume`, `--vol` kinds | **merge** | Unity's VolumeRule engine, the mockup's lists; per-ring gamma compensation so the shadows match the mockup's darkness | ![](parts/R1.jpg) |
| R2 | top gradient (white 0 to 70 %) | `--ts-surf-gradient`, `-gradient-reach` | none | **mockup** | a graded layer in TsVolume on raised normal faces | ![](parts/R2.jpg) |
| R3 | top band (full width, page-top gradient + 14 px blur) | `--ts-surf-top-blur`, `-top-fade`, `-top-fade-height`, `-top-blur-mask` | none | **mockup** | full screen width, not a capsule (AT-273); the band's colour is Unity's `--ts-top-fade` (merge) | ![](parts/R3.jpg) |
| C1 | chosen tone (added at the Architect's review) | `--ts-accent` (AT-253) | accent only on level-3 parts | **mockup** | the chosen point, time dot, Playful segment and nav disc are a level-1 tone; Premium's chosen segment stays n3 (the kit's segmented rule) | ![](parts/C1.jpg) |
