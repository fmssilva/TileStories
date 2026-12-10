# U-DC12 · Spike: what the living guide costs · S · engine only (no skin, no LY2 gate)
Shared rules + names: `_README.md`. Never blocks a later block (DC-227): U-DC13 ships with the Calm/saving switch whatever this finds.

## Goal
Measure, before U-DC13 picks a technique, the frame cost of: the comet on a panel rim (RimSweep material vs `Painter2D` stroke), the breathing lights (SectionGlass), the veil's `filter: blur()` over a panel, 4 Live panels at once, and the 3D mascot through one camera + RenderTexture.
**Done =** a table (ms CPU / ms GPU per technique, median + p95 of 120 frames, Editor Profiler, 390×844 Game view) + one recommendation per row (technique, saving threshold) in the report; the spike code is deletable (one folder) and nothing under `Runtime/` changed.

## Decisions (verbatim)
- [x] DC-160 · Unity: reusar os materiais UI Shader Graph `RimSweep` e `SectionGlass` (hoje do `CardLight`, Card); o dono passa à tab App (`TsLight`) — limpeza entre domínios, precisa do OK dele; véu com `filter: blur`; primeiro um spike de custo no tablet · rec. · DC4 · OK dele 10 dez (spike de custo no tablet primeiro)
- [x] DC-154 · Reduzir movimento = o painel CTA de hoje, luzes paradas; poupança/Calmo = cometa só em estados ativos · rec. · DC4 · aceite 10 dez
- [x] DC-227 · O spike U-DC12 nunca trava: os blocos saem com o interruptor Calmo/poupança; os números do tablet (só na DeviceBuild da véspera) só mudam omissões · rec. · DC7 · aceite 10 dez

## See first
- DC3 doc › DC4 «Efeitos no Unity 6.3 (verificado, sem compilar)» table: the costs assumed (1 quad per comet at 30 fps; 3 overlay quads; 1 texture per frame for the blur; «se pesar, desfocar uma vez ao abrir»).
- DC3 doc › DC7 §5 «Riscos e spikes» (rows 1-3).
- `dc3/g4_live_panel.jpg` (the panel to imitate: comet + lights), `dc3/g4_veil_b.jpg` (the frosted veil over a blurred panel), `dc3/g4_states.jpg` (the think state: 2 comets).

## Lab source to port
- None to port (the Lab never had these effects; the DC4 mockups were in a clean copy). Numbers come from the decisions: 1 turn / 9 s rest, 2 comets 1 turn / 2.4 s thinking, lights cycle 24 s, blur 6 px (DC4 table «blur(6px)»).

## Unity today
- Exists (read, do not change): `Card/Runtime/Sheet/Screen/Light/CardLight.cs` (materials loaded from `Resources/TileStories/Card/{RimSweep,SectionGlass}`, `_Clock` pushed every 33 ms, `_Animate`, `_Period`, `_Arc`, `_Seed`), `RimLightView.cs`, `RimSweep.shadergraph`, `SectionGlass.shadergraph`, `Services/Runtime/Ui/Components/Surfaces/TsPanel.cs`, `TsHalo.cs` (Painter2D bands), `Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs` (veil `_veil`), `Guide/Runtime/Mascot/Screen/MascotFigureView.cs` (still picture only: no 3D model in Unity yet).
- New (deletable, DevTools assembly): `DevTools/Spikes/LiveCostSpike.cs` (MonoBehaviour: builds N `TsPanel`s in a `UIDocument`, toggles one technique at a time, records `FrameTimingManager` / `ProfilerRecorder` "Main Thread", "Render Thread", "GPU Frame Time"), `DevTools/Spikes/LiveCostSpike.unity` (camera + light + UIDocument, no AR). Painter2D comet in the spike only (a closed rounded-rect path, `strokeGradient`, head 1.0 → tail 0 over 25 % of the perimeter).
- 3D row: only if a rigged mascot model can be imported in ≤ 30 min (the `azu.glb` is outside Unity); else a stand-in (Unity capsule + `Animator`, 256² RenderTexture, 1 extra camera on its own layer) and say so.

## Data
None.

## Editor
None.

## Steps
1. Read `CardLight.cs` + both shader graphs; list each property and what drives it (report table).
2. Spike scene + script; techniques as an enum the inspector picks; N panels (1, 2, 4).
3. Rows to measure (each 120 frames after a 60-frame warm-up, Reduce Motion off): (a) idle panel (baseline), (b) RimSweep on 1/4 panels, (c) Painter2D comet repainted per frame on 1/4 panels, (d) SectionGlass lights 1/4, (e) `style.filter` blur 6 px on the panel body under a veil, every frame vs blurred once then frozen (`RenderTexture` snapshot), (f) 3D figure 256² RT, (g) everything at once on 4 panels.
4. Repeat (b)-(e) with `_Clock` at 30 fps (33 ms) vs every frame.
5. Table + recommendation: rim technique; whether the blur runs live or frozen; the saving threshold (which `DeviceTier` or Calm turns the rest-state comet and the lights off, DC-154).

## Visual walk
1. One print per row (b)-(f) in the spike scene, Premium light: does the stand-in look like `g4_live_panel.jpg` enough that the cost is the real cost? [yes/no + what differs]
2. Blur row: panel text unreadable under the veil but its shapes visible (like `g4_veil_b.jpg`)? [yes/no]

## Tests
- None (a spike). Do not add a test to a run list. `NoNewResourcesFolderTests` and `AssemblyLevelTests` must stay green if you add no Resources folder (do not).

## Risks / traps
- UITK `filter` blurs the element itself and its children, never what is behind (DC-180): blur the panel body element, put the veil on top as a sibling.
- Editor numbers are not the tablet's: the tablet is measured only in the DeviceBuild of the evening before a device session (skill `device-session`); never a build for this.
- `ProfilerRecorder` GPU time can read 0 in the Editor on some drivers → report it and use `FrameTimingManager.GetLatestTimings` (enable "Frame Timing Stats" in Player settings only in the spike's session, revert).
- Leave the spike unreferenced by any runtime scene or build list.

## Out of scope
- Any change under `Runtime/` (U-DC13). The tablet measure (device session). The 3D mascot import (U-DC19/20, mascot date 6 Jan).

## Report
round-close + the table (technique × panels × ms CPU/GPU median/p95) + recommendations + spike paths + prints `TestEvidence/U-DC12/`.
