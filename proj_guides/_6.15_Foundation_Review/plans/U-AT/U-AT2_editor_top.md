# U-AT2 addition · The Editor's top: neutral tabs + one compact top row (ED-18/19)
Added 14 Dec by the App-tab lead after the AT2 study. It rides U-AT2 as its part 2, the same Unity job, after the engine guards and nodes by id. The Architect accepted the recommendations provisionally.

**Look reference:** `design_review/at1_app_tab.html#at2` §4. Prints: `design_review/at2/at2_editor_top.jpg` (A recommended, 620 and 900 pt) and `at2_editor_tabs.jpg` (A recommended). Today's state is `TileStories/TestEvidence/Editor/umd6a_1212_item_620.png`. The look follows the prints; the Lab is not the reference.
**Decisions:** ED-18 (neutral tabs, the chosen one clearly apart) and ED-19 (one compact top row: DEV left, open by default · Editor mode/profile in the middle · preview / game mode right · the app tabs below; compact is the main criterion). Plus the AT2 lines added as ED-20/21.

## 1 · What changes
- **Tabs (ED-18, option A).** No colour per tab. The other tabs are grey text on the window ground. The chosen tab has the content panel's face, white bold text and a 2 pt blue top line (the Unity selection blue), and joins the panel below (no line between them). The panel frame (`DrawTabContentContainer` colour) becomes neutral grey for every tab.
- **Top row (ED-19, option A).** Row 1 holds:
  - left: ▾ DEV, open by default (EditorPrefs remembers it);
  - middle: the «Edit as» summary pill «Edit as · Premium · Light · EN · Expert · Normal ▾». One click opens today's scope bar under the row (Theme, Mode, Language, Audience, Depth); it closes on a pick or on a second click;
  - right: ↶ ↷ Save (icons; Save keeps its unsaved tint), then ▶ Preview (enters Play mode with the phone preview), ▾ (the phone options: today's Phone preview fold plus «Preview only» Text size and Reduce motion), and ⚙ (Editor preferences).
- **DEV row** (only when DEV is open): «Wall [wall ▾] · Load & Populate Rig · Clear Rig · ⋯». The ⋯ folds out the wall data folder, the marker prefab and the wall mesh.
- **Line count:** at 620 pt, 3 lines before the tabs are drawn (2 with DEV closed); today there are 8. The no-wall state shows row 1 + the DEV row + the existing help box.

## 2 · Owners (IMGUI) and node ids touched
| Piece | Owner (file · method) | Node id (number) |
|---|---|---|
| Window order | `PoiEditor/Editor/POIEditorToolWindow.cs` · `OnGUI` | — |
| Undo/Redo/Save → icons in row 1 | `POIEditorToolWindow.cs` · `DrawEditingPart` (`tools:editing`) | `tools.editing` (0.1) |
| «Edit as» summary + fold | `PoiEditor/Editor/Scope/ScopeBar.cs` (`tools:scope`) | `tools.the-scope-bar` (0.2) |
| ▶ Preview + ▾ phone options | `PoiEditor/Editor/Top/PhonePreview.cs` (`tools:preview`) | `tools.the-preview-bar` (0.4) |
| Tab bar | `PoiEditor/Editor/Shell/POIEditorToolWindow.Outline.cs` · `DrawTabBar`, `TabButtonStyle`, `TabColorOf`, `DrawSelectedTab` (`tools:nav`) | `tools.editor-navigation` (0.6) |
| Tab colours (removed) | `POIEditorToolWindow.Constants.cs` · `GlobalSceneTabColor`, `SpecificMarkerTabColor`, `DetailCardTabColor`, `PlannedTabColor`, `TabTextColor` | — |
| DEV left, open by default | `PoiEditor/Editor/Top/EditorTopLine.cs` · `Draw`, `IsOpen` (default true for `tools:chrome`); `POIEditorToolWindow.cs` · `DrawDeveloperChromePart` (`tools:chrome`) | `tools.unity-s-developer-chrome` (0.7) |
| ⚙ preferences | `PoiEditor/Editor/Top/EditorPreferencesPart.cs` (`tools:prefs`) | `tools.editor-preferences` (0.10) |
- The parts keep their part ids; only where they are drawn changes. Call nodes by id (U-AT2 part 1). The index text of 0.1, 0.2, 0.4, 0.6, 0.7 and 0.10 changes to say where each piece now is (`EditorIndex.json` + `EDITOR_INDEX.md` via `render_index.py`).
- Probes: `EditorTopLine.ProbePrefix` and `ReportTool` keep their keys, so the real-click tests find the controls in their new place.

## 3 · Steps
1. STEP 1: read the `editor-rows` and `unity-playmode-fixture` skills; capture today at 620 and 900 pt (dark skin).
2. Tabs A; panel frame neutral.
3. Row 1 + DEV row; the «Edit as» fold; Preview ▾; ⚙.
4. Sheets: `tools/sheet.py` mockup | Unity at 620 and 900 pt, DEV open and closed, «Edit as» open, the no-wall state. Write a diff list.
5. Tests.

## 4 · Tests
- PlayMode / real-click (IMGUI ticks, `unity-playmode-fixture`): each top control reached by its probe and working: Undo, Redo, Save, the Edit-as fold opening and a pick landing, ▶ Preview entering Play mode, DEV toggle remembered, a tab switch.
- EditMode: `POIEditorVisualHierarchyTests` updated (no colour per tab; the chosen tab differs from the others by face and weight).
- A line-count check: with DEV open, the tab bar's top y at 620 pt is ≤ 3 rows (measured, not typed).

## 5 · Out of scope
- What the tabs contain, and their order (ED-12..14, the Architect's index swap).
- The Lab Editor.

## 6 · Open questions (recommendation taken)
1. **↶ ↷ Save in row 1.** ED-19 does not name them. Rec.: yes, as icons at the right before ▶ Preview, so no extra line is needed.
2. **What ▶ Preview means.** Rec.: enter Play mode with the current phone preview settings. ▾ holds those settings. While playing, the button reads ■ Stop.
3. **DEV default.** Rec.: open the first time; then remember the choice per computer (EditorPrefs).
