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
    // Runs the real POI Editor OnGUI in a host window, driven by real events.
    // Probed rects locate controls; each gesture runs in one editor tick (harness H1); the host opens without the OS foreground.
    public sealed class PoiEditorWindowHost
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;

        private sealed class Host : EditorWindow
        {
            public static POIEditorToolWindow Editor;
            public static Host Current;
            public static Vector2 RootScreen;
            public static int Repaints;
            public static bool Painting;

            private void OnGUI()
            {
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

        public WallConfigData Config => (WallConfigData)typeof(POIEditorToolWindow).GetField("_config", Instance).GetValue(Editor);
        public T Record<T>(WallDocumentFamily<T> family) where T : class, new() =>
            ((IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(Editor)).Record(family);
        public bool Unsaved => (bool)typeof(POIEditorToolWindow).GetField("_hasUnsavedChanges", Instance).GetValue(Editor);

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
            Assert.IsNotNull(ActiveTextEditor, "UnityEditor.EditorGUI has no private static field 'activeEditor' in this Unity version: "
                + "PoiEditorWindowHost reads the text being typed through it; find its new name and update ActiveTextEditor");
            Editor = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            var type = typeof(POIEditorToolWindow);
            type.GetField("_config", Instance).SetValue(Editor, config);
            type.GetMethod("InitializeConfigHistory", Instance).Invoke(Editor, null);
            type.GetField("_wallIconLibrary", Instance).SetValue(Editor,
                AssetDatabase.LoadAssetAtPath<SpriteKeyLibrary>(FrameworkPaths.MarkerIconLibrary));
            type.GetField(sectionFoldoutField, Instance).SetValue(Editor, true);

            POIEditorToolWindow.TableCellRectProbe = (table, row, rect) => { if (Host.Painting) ScreenRects[table + "#" + row] = GUIUtility.GUIToScreenRect(rect); };
            POIEditorToolWindow.FieldRowRectProbe = (label, rect) => { if (Host.Painting) ScreenRects[label] = GUIUtility.GUIToScreenRect(rect); };

            foreach (var left in Resources.FindObjectsOfTypeAll<Host>()) left.Close();
            Host.Editor = Editor;
            Host.Repaints = 0;
            _host = ScriptableObject.CreateInstance<Host>();
            Host.Current = _host;
            UnityBehind.ShowUtility(_host);
            _host.position = new Rect(40f, 40f, 1800f, 900f);
            UnityBehind.Focus(_host);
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
            var left = Resources.FindObjectsOfTypeAll<Host>();
            foreach (var host in left) host.Close();
            Assert.IsEmpty(left, "the test leaves no host window behind (40-testing 4.2.3): it opened a second PoiEditorWindowHost "
                + "without closing the first");
        }

        public static void PaintNow(EditorWindow window)
        {
            Assert.IsNotNull(RepaintImmediately, "UnityEditor.EditorWindow has no RepaintImmediately in this Unity version: find its new "
                + "name and update PoiEditorWindowHost.PaintNow");
            RepaintImmediately.Invoke(window, null);
        }

        private static readonly MethodInfo RepaintImmediately = typeof(EditorWindow).GetMethod("RepaintImmediately", Instance | BindingFlags.Public);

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

        public static string FocusNow => "Unity " + (UnityEditorInternal.InternalEditorUtility.isApplicationActive ? "active" : "not active")
            + ", focused window " + (EditorWindow.focusedWindow != null ? EditorWindow.focusedWindow.GetType().Name : "none");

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

        public Vector2 Local(Vector2 screen) => screen - Host.RootScreen;

        public float VisibleHeight => _host.position.height;

        public float Width => _host.position.width;

        public IEnumerator Resize(float width)
        {
            _host.position = new Rect(40f, 40f, width, _host.position.height);
            yield return WaitForRepaint();
            Assert.AreEqual(width, _host.position.width, 1f, "precondition: the host really is " + width + " pt wide");
        }

        public Vector2 RootScreen => Host.RootScreen;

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

        public void Send(Event e)
        {
            if ((e.isKey || e.type == EventType.MouseDown) && !HasFocus) UnityBehind.Focus(_host);
            _host.SendEvent(e);
        }

        private bool HasFocus => EditorWindow.focusedWindow == _host;

        public void Click(string probeKey, bool leftEdge = false)
        {
            BringIntoView(probeKey);
            Rect r = RectOf(probeKey);
            ClickAt(leftEdge ? new Vector2(r.x + 4f, r.center.y) : r.center);
        }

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

        private static readonly FieldInfo ActiveTextEditor = typeof(EditorGUI).GetField("activeEditor", BindingFlags.NonPublic | BindingFlags.Static);
        private static string EditingText => EditorGUIUtility.editingTextField ? (ActiveTextEditor.GetValue(null) as TextEditor)?.text : null;

        private const int MaxFieldEntries = 5;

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

        public IEnumerator ClickAway()
        {
            ClickAt(Host.RootScreen + new Vector2(1790f, 890f));
            yield return WaitForRepaint();
            GUIUtility.keyboardControl = 0;
            EditorGUIUtility.editingTextField = false;
            yield return WaitForRepaint();
        }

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

        public void SetWindowField(string field, object value)
        {
            var f = typeof(POIEditorToolWindow).GetField(field, Instance);
            Assert.IsNotNull(f, "the window must have a field named " + field);
            f.SetValue(Editor, value);
        }

        public int UndoStepsLeft => Editor.UndoStepsLeft;
    }
}
