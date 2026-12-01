# Learning notes (the workers' learning summaries, newest last)

## M1 part 3 · Addressables, the part registry
- **Addressables:** found by address string, not path. Play Mode reads the AssetDatabase; a player needs built bundles (5.0.0 builds them with the player only when "Build with player" is on). Check a key with `LoadResourceLocationsAsync` first. Keep the handle until `Release`, or the clip unloads mid-play.
- **Pinned GUIDs:** write a minimal `.meta` (`fileFormatVersion: 2`, `guid:`) before import → you choose the GUID; git-ignored generated files stay referenceable.
- **Read-along:** clip time → `WordAt` → word index; `Passed` lights every word between frames, so a slow frame drops none. `ManualAudioOutput` makes it testable without real time.
- **Part registry:** `TypeCache.GetMethodsWithAttribute<T>()` finds drawers; `Delegate.CreateDelegate` → `Action` (`MethodInfo.Invoke` wraps `ExitGUIException`, breaks IMGUI popups). Partial window class → each domain's drawer in its own Editor folder.
- **Real-click tests scroll first** (set `_scrollPos`, `RepaintImmediately`, same tick): no window-height dependence.
- **Frozen MCP + idle Unity = a modal dialog.** List the process's `#32770` windows; `BM_CLICK` a button.
