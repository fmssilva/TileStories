---
name: device-session
description: TileStories device work - build the .apk only the evening before a device session, DeviceBuild, size and time report, adb install and logcat, the human-in-the-loop protocol. Must-read for rounds with a device build or session.
---

# Device session (worker builds; Architect schedules)

## 1. When
- **Build only the evening before a device session** (`_6.7`; the Architect names the day). No extra rebuilds, no notes that go stale. Invest in what lasts: build script, size fixes, checklist template.
- Cheapest tier that answers:
  - Editor + mock tracker (most work);
  - XR Simulation: AR session plumbing only, never localisation;
  - device build: density, permissions, audio, storage, performance (mock tracker on if the wall isn't the question);
  - real wall + Immersal: localisation, tracking stability; developer present.
- Sessions: grouped, short; build + checklist ready the day before.

## 2. Build
- Device build: alone (no tests, no captures); ≥ 4 GB available.
- `DeviceBuild` (`AppShell/Editor/Build/`) → `.apk` in `TileStories/Builds/Android/`, build log, size report. `DevFeatureBuildGuard` warns on dev switches. A dev switch ON: attended = the Build anyway question; unattended (MCP session, batch) = the build fails naming it; `-allowDevSwitches` on Unity's command line builds anyway with a warning (batch only). `EditorAutomation.Preflight()` first.
- Report size + time; give `adb install -r <apk>`.
- No large shipped `Resources/` file (`10` §1.6); no key in the build.

## 3. Session protocol
1. Add one-line traces (tag `TileStories`); remove stale ones.
2. The developer's exact physical action, in one message, via the Architect.
3. After he confirms: `adb logcat -s TileStories > <scratchpad file>`; read the file (never pipe to the terminal).
4. Wrong → big picture first (tracking config / data / code), ≤ 3 fixes, best one, loop.
- Wireless adb, the zone's Immersal map, checklist: `_6.7`.
