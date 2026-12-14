using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Runs the REAL POIEditorToolWindow.OnGUI inside a small host window so a test can send real mouse and
    // key events to it: controls are found through the window's rect probes (TableCellRectProbe for table
    // cells and "+ Add" buttons, FieldRowRectProbe for slider rows), clicks and keystrokes go through
    // EditorWindow.SendEvent exactly like a person's would. Shared by the taxonomy identity and undo tests.
    // The window opens with the top in a known state (Edit as open, the top folds closed, One section open off) and its outline at
    // Open to level 1 (every node open, every part closed: what the outline drew before nodes folded); Close restores the developer's.
    public sealed class PoiEditorWindowHost
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;

        private sealed class Host : EditorWindow
        {
            public static POIEditorToolWindow Editor;
            public static Host Current;
            public static Vector2 RootScreen;
            public static int Repaints;
            // True only while THIS test's host paints: the rect probes are static, so any other POI Editor that paints (a host an
            // earlier test left open, a real window left open, the developer's own) would otherwise write its rects over this one's
            public static bool Painting;

            private void OnGUI()
            {
                // - a host an earlier test left open paints nothing: it shares Editor and would probe it at its own screen place
                if (Editor == null || this != Current) return;
                RootScreen = GUIUtility.GUIToScreenPoint(Vector2.zero);
                Painting = true;
                try { typeof(POIEditorToolWindow).GetMethod("OnGUI", Instance).Invoke(Editor, null); }
                finally { Painting = false; }
                if (Event.current.type == EventType.Repaint) Repaints++;
            }
        }

        private readonly Host _host;
        public readonly POIEditorToolWindow Editor;
        public readonly Dictionary<string, Rect> ScreenRects = new();

        // Undo replaces the window's config object, so always read the live one
        public WallConfigData Config => (WallConfigData)typeof(POIEditorToolWindow).GetField("_config", Instance).GetValue(Editor);
        // A record family's live record (Undo replaces the object: read it each time)
        public T Record<T>(WallDocumentFamily<T> family) where T : class, new() =>
            ((IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(Editor)).Record(family);
        public bool Unsaved => (bool)typeof(POIEditorToolWindow).GetField("_hasUnsavedChanges", Instance).GetValue(Editor);

        // Opens the window on this config with one Global Scene section unfolded (e.g. "_showGlobalBadge")
        private readonly (bool EditAs, bool OneOpen, bool[] Folds) _top;
        private readonly OutlineFoldsPinned _folds;

        public PoiEditorWindowHost(WallConfigData config, string sectionFoldoutField)
        {
            _top = (ScopeBarPrefs.EditAsOpen, OutlineFolds.OneOpen,
                System.Array.ConvertAll(EditorTopLine.Folds, f => EditorTopLine.IsOpen(f.Part)));
            _folds = new OutlineFoldsPinned();
            ScopeBarPrefs.EditAsOpen = true;
            OutlineFolds.OneOpen = false;
            foreach (var fold in EditorTopLine.Folds) EditorTopLine.SetOpen(fold.Part, false);
            // - read by reflection (EditingText): a Unity version that renames it must fail here, by name, not as a bare
            //   NullReferenceException in the middle of a typing test
            Assert.IsNotNull(ActiveTextEditor, "UnityEditor.EditorGUI has no private static field 'activeEditor' in this Unity version: "
                + "PoiEditorWindowHost reads the text being typed through it; find its new name and update ActiveTextEditor");
            Editor = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            var type = typeof(POIEditorToolWindow);
            type.GetField("_config", Instance).SetValue(Editor, config);
            type.GetMethod("InitializeConfigHistory", Instance).Invoke(Editor, null);
            // The framework library is already an asset: a section then never has to create a wall library file
            type.GetField("_wallIconLibrary", Instance).SetValue(Editor,
                AssetDatabase.LoadAssetAtPath<SpriteKeyLibrary>(FrameworkPaths.MarkerIconLibrary));
            type.GetField(sectionFoldoutField, Instance).SetValue(Editor, true);

            POIEditorToolWindow.TableCellRectProbe = (table, row, rect) => { if (Host.Painting) ScreenRects[table + "#" + row] = GUIUtility.GUIToScreenRect(rect); };
            POIEditorToolWindow.FieldRowRectProbe = (label, rect) => { if (Host.Painting) ScreenRects[label] = GUIUtility.GUIToScreenRect(rect); };

            // - a host an earlier test left open is closed first (the test that left it failed in its own Close, below)
            foreach (var left in Resources.FindObjectsOfTypeAll<Host>()) left.Close();
            Host.Editor = Editor;
            Host.Repaints = 0;
            _host = ScriptableObject.CreateInstance<Host>();
            Host.Current = _host;
            _host.ShowUtility();
            _host.position = new Rect(40f, 40f, 1800f, 900f);
            // - an IMGUI text field only takes keystrokes while its window has focus
            _host.Focus();
        }

        public void Close()
        {
            ScopeBarPrefs.EditAsOpen = _top.EditAs;
            OutlineFolds.OneOpen = _top.OneOpen;
            for (int i = 0; i < EditorTopLine.Folds.Length; i++) EditorTopLine.SetOpen(EditorTopLine.Folds[i].Part, _top.Folds[i]);
            _folds.Dispose();
            POIEditorToolWindow.TableCellRectProbe = null;
            POIEditorToolWindow.FieldRowRectProbe = null;
            Host.Editor = null;
            GUIUtility.keyboardControl = 0;
            GUIUtility.hotControl = 0;
            if (_host != null) _host.Close();
            if (Editor != null) Object.DestroyImmediate(Editor);
            Host.Current = null;
            // - Close runs in the test's TearDown: a host still open here is one this test opened and never closed (a second
            //   PoiEditorWindowHost over the first), and it would paint into the next test's probes
            var left = Resources.FindObjectsOfTypeAll<Host>();
            foreach (var host in left) host.Close();
            Assert.IsEmpty(left, "the test leaves no host window behind (40-testing 4.2.3): it opened a second PoiEditorWindowHost "
                + "without closing the first");
        }

        // Lay out and paint `window` NOW, inside this editor tick (EditorWindow.RepaintImmediately, internal): a gesture sent as
        // events + PaintNow between them is the event sequence a person's gesture makes, with no tick boundary inside it -- an
        // activation change, a focus change and a real mouse event are only handled BETWEEN ticks, so none can split it
        // (2026-10-24, harness H1: Unity switching to another application ends a text field's editing session)
        public static void PaintNow(EditorWindow window)
        {
            Assert.IsNotNull(RepaintImmediately, "UnityEditor.EditorWindow has no RepaintImmediately in this Unity version: find its new "
                + "name and update PoiEditorWindowHost.PaintNow");
            RepaintImmediately.Invoke(window, null);
        }

        private static readonly MethodInfo RepaintImmediately = typeof(EditorWindow).GetMethod("RepaintImmediately", Instance | BindingFlags.Public);

        // This host, painted now (see the static PaintNow)
        public void PaintNow() => PaintNow(_host);

        public void SavePrint(string path)
        {
            PaintNow();
            var parent = typeof(EditorWindow).GetField("m_Parent", Instance).GetValue(_host);
            var grab = parent.GetType().GetMethod("GrabPixels", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            float ppp = EditorGUIUtility.pixelsPerPoint;
            int w = Mathf.RoundToInt(_host.position.width * ppp), h = Mathf.RoundToInt(_host.position.height * ppp);
            var rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            grab.Invoke(parent, new object[] { rt, new Rect(0f, 0f, w, h) });
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
            RenderTexture.active = was;
            var px = tex.GetPixels32();
            var flipped = new Color32[px.Length];
            for (int y = 0; y < h; y++) System.Array.Copy(px, y * w, flipped, (h - 1 - y) * w, w);
            tex.SetPixels32(flipped);
            tex.Apply();
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        // Where Unity's focus is, for a precondition's message: a gesture that went wrong says what happened around it
        public static string FocusNow => "Unity " + (UnityEditorInternal.InternalEditorUtility.isApplicationActive ? "active" : "not active")
            + ", focused window " + (EditorWindow.focusedWindow != null ? EditorWindow.focusedWindow.GetType().Name : "none");

        // After an edit reaches the running app (Play Mode): its frames until `shown` holds, then one more for the layout, at most
        // `maxFrames` (the fixed wait it replaces). A throw while the app rebuilds counts as not shown; the caller's asserts name a miss.
        public static IEnumerator UntilPlayShows(System.Func<bool> shown, int maxFrames = 20)
        {
            for (int i = 0; i < maxFrames && !Holds(shown); i++) yield return null;
            yield return null;
        }

        private static bool Holds(System.Func<bool> condition)
        {
            try { return condition(); }
            catch (System.Exception) { return false; }
        }

        public IEnumerator WaitForRepaint()
        {
            int before = Host.Repaints;
            _host.Repaint();
            for (int i = 0; i < 120 && Host.Repaints == before; i++)
                yield return null;
            Assert.Greater(Host.Repaints, before, "the host window must have repainted");
        }

        public Rect RectOf(string probeKey)
        {
            Assert.IsTrue(ScreenRects.TryGetValue(probeKey, out Rect screenRect),
                "precondition: '" + probeKey + "' must have been drawn (probe saw no rect)");
            return screenRect;
        }

        // Screen point -> the host's own GUI coordinates
        public Vector2 Local(Vector2 screen) => screen - Host.RootScreen;

        // The host's real height in points: the OS clamps the 900 asked for to the screen (about 780 pt on a 1080 px screen at 125 %)
        public float VisibleHeight => _host.position.height;

        // The host's real width in points (what the window's rows lay out against: EditorGUIUtility.currentViewWidth)
        public float Width => _host.position.width;

        // Lay the window out at another width, like a developer narrowing it (a row's width depends on the window's), and repaint
        public IEnumerator Resize(float width)
        {
            _host.position = new Rect(40f, 40f, width, _host.position.height);
            yield return WaitForRepaint();
            Assert.AreEqual(width, _host.position.width, 1f, "precondition: the host really is " + width + " pt wide");
        }

        // The host's top-left corner on the screen: probe rects are screen rects
        public Vector2 RootScreen => Host.RootScreen;

        // Scroll the window so one drawn control is inside what the host really shows, the way a person scrolls to it (a control
        // below the visible edge is drawn and probed, but a click there never reaches it)
        public IEnumerator ScrollTo(string probeKey)
        {
            SetWindowField("_scrollPos", Vector2.zero);
            yield return WaitForRepaint();
            float contentY = Local(RectOf(probeKey).center).y;
            SetWindowField("_scrollPos", new Vector2(0f, Mathf.Max(0f, contentY - VisibleHeight * 0.4f)));
            yield return WaitForRepaint();
            Assert.That(Local(RectOf(probeKey).center).y, Is.InRange(20f, VisibleHeight - 40f),
                "precondition: '" + probeKey + "' is inside the window (" + VisibleHeight + " pt tall), where a click can reach it");
        }

        // Send one event to the host, as a person's input would arrive: a key goes to the focused window (an IMGUI text field
        // ignores keys otherwise) and a press focuses the window it lands in, so the host takes focus first when it lost it.
        // That brings the WINDOW back, never a text field's editing session: any focus change ends it, this one included
        // (ReplaceText says how typing survives that).
        public void Send(Event e)
        {
            if ((e.isKey || e.type == EventType.MouseDown) && !HasFocus) _host.Focus();
            _host.SendEvent(e);
        }

        // Whether the host is the window keys go to now
        private bool HasFocus => EditorWindow.focusedWindow == _host;

        // A real left click at the centre of a probed control (or 4 px inside its left edge, for a text cell), scrolled into the
        // window first as a person scrolls to it: a control below the visible edge is drawn and probed, but a click there never
        // reaches it, and how far down a row sits depends on what the tab's outline draws above it
        public void Click(string probeKey, bool leftEdge = false)
        {
            BringIntoView(probeKey);
            Rect r = RectOf(probeKey);
            ClickAt(leftEdge ? new Vector2(r.x + 4f, r.center.y) : r.center);
        }

        // Scroll the window (inside this editor tick) so a probed control is where a click can reach it; nothing when it already is.
        // Click does it itself; a test that clicks or drops at a point it computes from a probed rect calls it first
        public void BringIntoView(string probeKey)
        {
            float y = Local(RectOf(probeKey).center).y;
            if (y >= 20f && y <= VisibleHeight - 40f) return;
            var scroll = (Vector2)typeof(POIEditorToolWindow).GetField("_scrollPos", Instance).GetValue(Editor);
            SetWindowField("_scrollPos", new Vector2(scroll.x, Mathf.Max(0f, scroll.y + y - VisibleHeight * 0.4f)));
            PaintNow();
            PaintNow();
        }

        public void ClickAt(Vector2 screen)
        {
            Vector2 local = Local(screen);
            Send(new Event { type = EventType.MouseDown, button = 0, clickCount = 1, mousePosition = local });
            Send(new Event { type = EventType.MouseUp, button = 0, clickCount = 1, mousePosition = local });
        }

        // The text of the field being edited right now (IMGUI's own editor of it), or null when no field is editing
        private static readonly FieldInfo ActiveTextEditor = typeof(EditorGUI).GetField("activeEditor", BindingFlags.NonPublic | BindingFlags.Static);
        private static string EditingText => EditorGUIUtility.editingTextField ? (ActiveTextEditor.GetValue(null) as TextEditor)?.text : null;

        // How many times a click may have to enter a field: each failed entry is one focus loss in the single repaint after a click,
        // which a background run sees now and then, never five times in a row
        private const int MaxFieldEntries = 5;

        // Click into a text cell, select what it holds (Ctrl+A) and type the text, one real key event per character; an empty text
        // is a real Backspace on the selection (the cell cleared).
        // - SendEvent is synchronous: each key lands in the field the moment it is sent. Unity NOT being the active application
        //   can take focus from the host BETWEEN editor ticks, and that ENDS the field's editing session (what was typed so far
        //   is committed, every later key is dropped: "Live heading" arrived as "Live head", 40-testing 4.2.3). So the whole word
        //   goes out in one tick, once the field is editing AND the host holds focus (Send would otherwise take focus back on the
        //   first key, which ends the session too): nothing can split the word. A focus loss can only fall in the repaint after
        //   the click, where nothing was typed yet, so entering again commits no half word and leaves the undo history exactly as
        //   one person typing one word makes it (one step per editing session, ConfigHistory)
        public IEnumerator ReplaceText(string probeKey, string text)
        {
            for (int entry = 1; ; entry++)
            {
                Click(probeKey, leftEdge: true);
                yield return WaitForRepaint();
                if (EditorGUIUtility.editingTextField && HasFocus) break;
                Assert.Less(entry, MaxFieldEntries, "precondition: the click must start editing '" + probeKey + "' (focus was lost after "
                    + entry + " clicks in a row)");
            }
            Send(new Event { type = EventType.KeyDown, keyCode = KeyCode.A, control = true });
            if (text.Length == 0) Send(Event.KeyboardEvent("backspace"));
            foreach (char c in text)
                Send(new Event { type = EventType.KeyDown, character = c, keyCode = KeyCode.None });
            Assert.AreEqual(text, EditingText, "every typed key must be in '" + probeKey + "' (null = the field stopped editing)");
            yield return WaitForRepaint();
        }

        // A real click on empty window space: the text field loses focus, like a person clicking away
        public IEnumerator ClickAway()
        {
            ClickAt(Host.RootScreen + new Vector2(1790f, 890f));
            yield return WaitForRepaint();
            GUIUtility.keyboardControl = 0;
            EditorGUIUtility.editingTextField = false;
            yield return WaitForRepaint();
        }

        // A real Ctrl+Z / Ctrl+Y sent to the window (its own config history, not Unity's Undo)
        public IEnumerator PressUndo()
        {
            Send(new Event { type = EventType.KeyDown, keyCode = KeyCode.Z, control = true });
            yield return WaitForRepaint();
        }

        public IEnumerator PressRedo()
        {
            Send(new Event { type = EventType.KeyDown, keyCode = KeyCode.Y, control = true });
            yield return WaitForRepaint();
        }

        // Set one of the window's own UI-state fields (e.g. collapse a sub-foldout so the control under test is on screen)
        public void SetWindowField(string field, object value)
        {
            var f = typeof(POIEditorToolWindow).GetField(field, Instance);
            Assert.IsNotNull(f, "the window must have a field named " + field);
            f.SetValue(Editor, value);
        }

        // Every Ctrl+Z the window can still take (its history index), read without pressing anything
        public int UndoStepsLeft => Editor.UndoStepsLeft;
    }
}
