using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The one renderer of the POI Editor's tabs (EDITOR_INDEX 5.8 "How Unity draws the index"; `_6.1_Editor_Index/README.md` step 4):
    // the tab bar is the index's eight tabs (0 Editor tools is the chrome above it), and a tab is drawn as its outline -- Open to level, its first line,
    // then each node as one fold line (number, name, count, scope chip, sub; closed by default: OutlineFolds), opening on its parts in the index's
    // order. A node's lone part, an `inline` part or a part named as its node is the node's own body (no foldout repeating the title). A part with a drawer ([EditorPart(id)])
    // is drawn by it (a domain's static drawer through its EditorPartContext, a legacy window method directly), collapsed as it always
    // was; a LAB part is skipped; a part drawn inside another drawer says where; a part nobody
    // has built yet is one dimmed line with its status and block, and a node with nothing built is one dimmed line in all. A part with
    // no drawer and a live row is drawn from its rows in the index (EditorRowDispatch), in a framed foldout named by the index.
    // The window holds the ONE scope every cell row edits (the visitor's defaults until the scope bar sets it). A list node's items drawer draws the whole list (its sub-nodes are each
    // item's sections). Only the open foldouts draw their rows, so a closed tab costs its lines.
    public partial class POIEditorToolWindow
    {
        internal const string DefaultTab = "global";
        private const string PlacesTab = "places";
        private const float TabBarButtonHeight = 26f;
        private const float OutlinePartGap = 4f;
        // The tab bar wraps before the window's right edge
        private const float TabBarRightMargin = 16f;

        // The selected tab's index id (SessionState-like: kept with the window, never with the wall)
        [SerializeField] private string _selectedTab = DefaultTab;

        // Each part's draw call and, for a list drawer, its item count (built once from EditorPartRegistry)
        private Dictionary<string, (Action Draw, Func<int> Count)> _partActions;
        // The contexts of the parts drawn from their rows, by part id
        private readonly Dictionary<string, EditorPartContext> _indexContexts = new Dictionary<string, EditorPartContext>();
        private PartHost _partHost;
        // The window's scope once the scope bar set it (null: the visitor's defaults); Editor state, never saved
        [NonSerialized] private ScopeOptions _scope;

        private PartHost HostOfParts => _partHost ??= new PartHost(this);

        // Where a card text box reads and writes: its own language, at the bar's audience (For everyone fills the other audiences'
        // empty cells of that language)
        // (read per text box per repaint: from App > 1.1's record alone, never the theme the bar's other dimensions load)
        internal string BarAudience => _scope != null ? _scope.Audience : ProfileRule.One(BarAudiences, Profiles.default_audience, "");
        internal IReadOnlyList<string> BarAudiences => Profiles.audiences?.Where(a => !string.IsNullOrEmpty(a.id)).Select(a => a.id).ToList()
            ?? new List<string>();
        private ProfilesDefinition Profiles => Documents.Record(TileStories.AppShell.AppShellRegistrations.Profiles);

        private static ThemeTable ScopeTheme => ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));

        // The scope a fresh window edits: the options a new visitor starts on (the scope bar opens on them)
        private ScopeOptions StartScope() => ScopeBarRule.Defaults(HostOfParts.Dimensions, Documents.Record(TileStories.AppShell.AppShellRegistrations.Design),
            Documents.Record(TileStories.AppShell.AppShellRegistrations.Profiles), AppProfile.Device?.Mode);

        // Draw a part from its rows in the index, in its framed foldout (an inline part: its rows alone)
        private void DrawIndexPart(EditorIndex.Node node, EditorIndex.Part part)
        {
            if (!_indexContexts.TryGetValue(part.Id, out var context)) _indexContexts[part.Id] = context = new EditorPartContext(part.Id, HostOfParts);
            context.FramedFoldout(part.Name, () =>
            {
                // - the label column as wide as the part's longest row name (at most 45 % of the window): a name is never cut
                float labelWidth = EditorGUIUtility.labelWidth;
                float longest = EditorIndex.AllRows(node.RowsOf(part.Id)).Select(r => EditorStyles.label.CalcSize(new GUIContent(r.Name)).x).DefaultIfEmpty(0f).Max();
                EditorGUIUtility.labelWidth = Mathf.Clamp(longest + LabelIndentPad, labelWidth, Mathf.Max(labelWidth, EditorGUIUtility.currentViewWidth * MaxLabelShare));
                try { EditorRowDispatch.DrawRows(context, EditorIndex.Shared, node, part); }
                finally { EditorGUIUtility.labelWidth = labelWidth; }
            });
        }

        private const float LabelIndentPad = 34f, MaxLabelShare = 0.45f;

        // A test's probe: every node title the outline draws ("3.3  A POI  (26 POIs)", a dimmed node's line too) with its scope chip's words
        internal static Action<string, string> OutlineTitleProbe;

        private static GUIStyle _outlineLineStyle, _outlineNodeStyle, _outlineSubStyle, _outlinePlannedStyle, _scopeChipStyle;
        private static GUIStyle OutlineLineStyle => _outlineLineStyle ??= new GUIStyle(EditorStyles.miniLabel) { wordWrap = true };
        private static GUIStyle OutlineNodeStyle => _outlineNodeStyle ??= new GUIStyle(EditorStyles.boldLabel);
        private static GUIStyle OutlineSubStyle => _outlineSubStyle ??= new GUIStyle(EditorStyles.miniLabel) { wordWrap = true };
        private static GUIStyle OutlinePlannedStyle => _outlinePlannedStyle ??= new GUIStyle(EditorStyles.miniLabel) { fontStyle = FontStyle.Italic };
        private static GUIStyle ScopeChipStyle => _scopeChipStyle ??= new GUIStyle(EditorStyles.helpBox)
        {
            fontSize = EditorStyles.miniLabel.fontSize, alignment = TextAnchor.MiddleCenter, padding = new RectOffset(6, 6, 1, 1),
        };

        private const float ScopeChipGap = 6f;

        // The node's scope as a chip right after the title on `line` (the last rect, indented, when none): App, Wall or Editor; its
        // tooltip is the legend's sentence. Returns where the chip ends
        private static float DrawScopeChip(EditorIndex.Node node, GUIStyle titleStyle, string title, Rect? on = null)
        {
            Rect line = on ?? EditorGUI.IndentedRect(GUILayoutUtility.GetLastRect());
            float x = line.x + titleStyle.CalcSize(new GUIContent(title)).x + ScopeChipGap;
            string words = EditorIndex.ScopeName(node.Scope);
            if (words == "") return x;
            EditorIndex.Shared.ScopeHelp.TryGetValue(node.Scope, out string help);
            var content = new GUIContent(words, help ?? "");
            Vector2 size = ScopeChipStyle.CalcSize(content);
            GUI.Label(new Rect(x, line.y + (line.height - size.y) / 2f, size.x, size.y), content, ScopeChipStyle);
            return x + size.x;
        }

        // A node nobody has built yet: one dimmed line, then its chip
        private static void DrawPlannedNodeLine(string text, EditorIndex.Node node)
        {
            var previous = GUI.color;
            GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * PlannedLineAlpha);
            EditorGUILayout.LabelField(text, OutlinePlannedStyle);
            DrawScopeChip(node, OutlinePlannedStyle, text);
            GUI.color = previous;
        }

        // A list node's item count, from its drawer's own count method (null: no drawer, or one that does not count)
        private int? ItemCountOf(string listItems) =>
            !string.IsNullOrEmpty(listItems) && PartActions.TryGetValue(listItems, out var part) && part.Count != null ? part.Count() : (int?)null;

        // Draw one part by its id, when it has a drawer; false when it has none
        private bool DrawPart(string partId)
        {
            if (!PartActions.TryGetValue(partId, out var part)) return false;
            part.Draw();
            return true;
        }

        // Every drawer as delegates, never MethodInfo.Invoke (Invoke wraps IMGUI's ExitGUIException and every popup would log an error);
        // a static drawer and its count share the part's one context
        private Dictionary<string, (Action Draw, Func<int> Count)> PartActions
        {
            get
            {
                if (_partActions != null) return _partActions;
                _partActions = new Dictionary<string, (Action, Func<int>)>();
                var host = HostOfParts;
                foreach (var drawer in EditorPartRegistry.Drawers)
                {
                    EditorPartRegistry.Counters.TryGetValue(drawer.Key, out var counter);
                    if (EditorPartRegistry.IsStaticDrawer(drawer.Value))
                    {
                        var drawStatic = (Action<EditorPartContext>)Delegate.CreateDelegate(typeof(Action<EditorPartContext>), drawer.Value);
                        var countStatic = counter == null ? null
                            : (Func<EditorPartContext, int>)Delegate.CreateDelegate(typeof(Func<EditorPartContext, int>), counter);
                        var context = new EditorPartContext(drawer.Key, host);
                        _partActions[drawer.Key] = (() => drawStatic(context), countStatic == null ? null : () => countStatic(context));
                    }
                    else
                        _partActions[drawer.Key] = ((Action)Delegate.CreateDelegate(typeof(Action), this, drawer.Value),
                            counter == null ? null : (Func<int>)Delegate.CreateDelegate(typeof(Func<int>), this, counter));
                }
                return _partActions;
            }
        }

        // What a static part drawer reaches of this window, behind its EditorPartContext
        private sealed class PartHost : IEditorPartHost
        {
            private readonly POIEditorToolWindow _window;

            public PartHost(POIEditorToolWindow window) => _window = window;

            public T Record<T>(WallDocumentFamily<T> family) where T : class, new() => _window.Documents.Record(family);
            public WallDocumentSet Documents => _window.Documents;
            public object Document(string familyId) => WallDocumentAccess.Document(_window.Documents, _window.Families, familyId, out _);
            public EditorField Field(string field) => WallDocumentAccess.Field(_window.Documents, _window.Families, field, out _);
            // Each dimension's options from its owner: the theme, the wall's languages, App > 1.1's audiences and depths
            public ScopeDimensions Dimensions
            {
                get
                {
                    var profiles = _window.Documents.Record(TileStories.AppShell.AppShellRegistrations.Profiles);
                    return new ScopeDimensions(ScopeTheme?.Themes, ScopeTheme?.ModeKeys, _window.Documents.Languages,
                        profiles.audiences?.Where(a => !string.IsNullOrEmpty(a.id)).Select(a => a.id),
                        profiles.depths?.Where(d => !string.IsNullOrEmpty(d.id)).Select(d => d.id));
                }
            }

            public ScopeOptions Scope
            {
                get => _window._scope ?? _window.StartScope();
                set => _window._scope = value;
            }

            public void SelectNode(string idOrNumber)
            {
                var (tab, _) = EditorIndex.Shared.Find(idOrNumber);
                if (tab != null && tab.Id != EditorIndex.ToolsTab) _window._selectedTab = tab.Id;
                _window.Repaint();
            }
            public IReadOnlyList<string> Languages => _window.Documents.Languages;
            public string DataFolder => _window._wallDataFolder;
            public void Edit(Action edit) => _window.ApplyPopupEdit(edit);
            public void Repaint() => _window.Repaint();

            public bool FramedFoldout(bool expanded, string title, Action content) =>
                DrawFramedFoldout(ref expanded, content, title, FoldoutDefaultColor);
        }

        // The index's tabs as one row of buttons (wrapped when the window is narrow); the selected one at full colour
        [EditorPart("tools:nav")]
        private void DrawTabBar()
        {
            var originalBgColor = GUI.backgroundColor;
            float rowLeft = EditorGUIUtility.currentViewWidth - TabBarRightMargin, used = 0f;
            EditorGUILayout.BeginHorizontal();
            foreach (var tab in EditorIndex.Shared.Tabs)
            {
                if (tab.Id == EditorIndex.ToolsTab) continue;
                var style = TabButtonStyle(tab.Id == _selectedTab);
                float width = style.CalcSize(new GUIContent(tab.Name)).x + 4f;
                if (used > 0f && used + width > rowLeft)
                {
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                    used = 0f;
                }
                used += width;
                GUI.backgroundColor = tab.Id == _selectedTab ? TabColorOf(tab.Id) : Color.Lerp(TabColorOf(tab.Id), Color.gray, 0.55f);
                if (GUILayout.Button(tab.Name, style, GUILayout.Height(TabBarButtonHeight), GUILayout.ExpandWidth(false)))
                    _selectedTab = tab.Id;
            }
            EditorGUILayout.EndHorizontal();
            GUI.backgroundColor = originalBgColor;
        }

        private static GUIStyle TabButtonStyle(bool selected)
        {
            var style = new GUIStyle(GUI.skin.button) { fontStyle = selected ? FontStyle.Bold : FontStyle.Normal };
            style.normal.textColor = TabTextColor;
            style.onNormal.textColor = TabTextColor;
            return style;
        }

        // Today's three tabs keep their colours; the tabs Unity draws only as planned lines share a neutral one
        private static Color TabColorOf(string tabId) => tabId switch
        {
            "global" => GlobalSceneTabColor,
            PlacesTab => SpecificMarkerTabColor,
            "card" => DetailCardTabColor,
            _ => PlannedTabColor,
        };

        // The selected tab inside its coloured container; the tabs that move markers refresh the rig after an edit
        private void DrawSelectedTab()
        {
            var tab = EditorIndex.Shared.TabOf(_selectedTab) ?? EditorIndex.Shared.TabOf(DefaultTab);
            bool movesMarkers = tab.Id == DefaultTab || tab.Id == PlacesTab;
            DrawConfigMutationScope(() => DrawTabContentContainer(() => DrawTabOutline(tab), TabColorOf(tab.Id)), refreshRigOnChange: movesMarkers);
        }

        // A tab's outline: Open to level, its first line, then its nodes
        private void DrawTabOutline(EditorIndex.Tab tab)
        {
            DrawOpenToLevel(tab);
            if (!string.IsNullOrEmpty(tab.Line)) EditorGUILayout.LabelField(tab.Line, OutlineLineStyle);
            foreach (var node in tab.Nodes) DrawNodeOutline(node, tab.Nodes, true);
        }

        private const string LevelRowId = "tools.editor-navigation.open-to-level-find.level";

        private void DrawOpenToLevel(EditorIndex.Tab tab)
        {
            var row = EditorIndex.AllRows(EditorIndex.Shared.Find("tools.editor-navigation").Node?.Rows ?? new List<EditorIndex.Row>())
                .FirstOrDefault(r => r.Id == LevelRowId);
            if (row == null || row.Options.Count == 0) return;
            string now = OutlineFolds.Level.ToString();
            var flow = new ScopeBar.Flow();
            flow.Begin();
            string picked = flow.Group(row.Name, row.Help, row.Options.Select(o => new ScopeBar.Seg("level|" + o.Key, o.Name, o.Key == now, false)).ToList());
            flow.End();
            if (picked == null || !int.TryParse(picked.Substring(6), out int level)) return;
            OutlineFolds.OpenToLevel(tab, level);
            Repaint();
        }

        private static GUIStyle _nodeFoldStyle;
        private static GUIStyle NodeFoldStyle => _nodeFoldStyle ??= new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold };

        private void DrawNodeOutline(EditorIndex.Node node, IList<EditorIndex.Node> siblings, bool top)
        {
            // - a node nobody has built yet is one dimmed line: the outline stays short and the built parts stand out
            if (!IsBuilt(node))
            {
                string line = node.Number + "  " + node.Name + "  --  " + (node.Status == EditorIndex.StatusUnityOnly ? "in Unity" : "planned")
                    + (string.IsNullOrEmpty(node.Block) ? "" : ", " + node.Block);
                OutlineTitleProbe?.Invoke(line, EditorIndex.ScopeName(node.Scope));
                DrawPlannedNodeLine(line, node);
                return;
            }
            int? count = ItemCountOf(node.ListItems);
            string title = node.Number + "  " + node.Name + (count.HasValue ? "  (" + count + " " + (count == 1 ? node.CountOne : node.CountMany) + ")" : "");
            EditorGUILayout.Space(OutlinePartGap);
            OutlineTitleProbe?.Invoke(title, EditorIndex.ScopeName(node.Scope));
            bool open = OutlineFolds.IsNodeOpen(node.Id);
            bool now = DrawNodeFold(node, title, open);
            if (now != open)
            {
                OutlineFolds.SetNodeOpen(node.Id, now);
                if (now && top && OutlineFolds.OneOpen)
                    foreach (var other in siblings)
                        if (other != node) OutlineFolds.SetNodeOpen(other.Id, false);
            }
            if (!now) return;
            DrawNodeBody(node);
        }

        private bool DrawNodeFold(EditorIndex.Node node, string title, bool open)
        {
            Rect line = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight + 2f);
            Rect indented = EditorGUI.IndentedRect(line);
            float titleWidth = NodeFoldStyle.CalcSize(new GUIContent(title)).x;
            Rect foldRect = new Rect(line.x, line.y, indented.x - line.x + titleWidth, line.height);
            bool now = EditorGUI.Foldout(foldRect, open, title, true, NodeFoldStyle);
            if (Event.current.type == EventType.Repaint) TableCellRectProbe?.Invoke(OutlineFolds.ProbePrefix + node.Number, 0, foldRect);
            float x = DrawScopeChip(node, NodeFoldStyle, title, indented);
            if (!string.IsNullOrEmpty(node.Sub) && x < line.xMax)
                GUI.Label(new Rect(x + ScopeChipGap, line.y, line.xMax - x - ScopeChipGap, line.height), new GUIContent(node.Sub, node.Sub), NodeSubStyle);
            return now;
        }

        private static GUIStyle _nodeSubStyle;
        private static GUIStyle NodeSubStyle => _nodeSubStyle ??= new GUIStyle(EditorStyles.miniLabel) { clipping = TextClipping.Clip, alignment = TextAnchor.MiddleLeft };

        private void DrawNodeBody(EditorIndex.Node node)
        {
            int depth = EditorPartContext.DrawDepth;
            string inline = EditorPartContext.InlinePart;
            EditorPartContext.DrawDepth = OutlineFolds.PartDepth;
            try { DrawNodeParts(node); }
            finally
            {
                EditorPartContext.DrawDepth = depth;
                EditorPartContext.InlinePart = inline;
            }
            using (new EditorGUI.IndentLevelScope())
                foreach (var sub in node.Nodes) DrawNodeOutline(sub, node.Nodes, false);
        }

        private void DrawNodeParts(EditorIndex.Node node)
        {
            // - a list Unity draws today: its drawer draws every item with its sections (the sub-nodes)
            if (!string.IsNullOrEmpty(node.ListItems) && DrawPart(node.ListItems)) return;

            var parts = node.Parts.Where(p => p.Flag != EditorIndex.FlagLab).ToList();
            foreach (var part in parts)
            {
                EditorPartContext.InlinePart = part.Inline || parts.Count == 1 || part.Name == node.Name ? part.Id : null;
                if (DrawPart(part.Id))
                {
                    EditorGUILayout.Space(OutlinePartGap);
                    continue;
                }
                if (EditorPartRegistry.CoveredBy.TryGetValue(part.Id, out string host))
                    DrawPlannedLine(part.Name + "  --  inside " + NameOfPart(host));
                else if (EditorRowDispatch.HasLiveRow(EditorIndex.Shared, node, part.Id))
                {
                    DrawIndexPart(node, part);
                    EditorGUILayout.Space(OutlinePartGap);
                }
                else
                    DrawPlannedLine(part.Name + "  --  " + (part.Status == EditorIndex.StatusUnityOnly ? "in Unity" : "planned")
                        + (string.IsNullOrEmpty(node.BlockOf(part)) ? "" : ", " + node.BlockOf(part)));
            }
        }

        // Whether a node or one of its sub-nodes has something Unity draws (EditorShownRule: at least one unit drawn)
        private static bool IsBuilt(EditorIndex.Node node) => EditorShownRule.Of(EditorIndex.Shared, node, EditorShownRule.Live).Done > 0;

        internal static void DrawPlannedLine(string text)
        {
            var previous = GUI.color;
            GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * PlannedLineAlpha);
            EditorGUILayout.LabelField(text, OutlinePlannedStyle);
            GUI.color = previous;
        }

        // A part's name in the index (its id when the index lacks it)
        private static string NameOfPart(string partId)
        {
            foreach (var node in EditorIndex.Shared.AllNodes())
                foreach (var part in node.Parts)
                    if (part.Id == partId) return part.Name;
            return partId;
        }
    }
}
