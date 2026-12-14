using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Marker / Badge symbol tables and the Outline Types table: a text cell must take the click
    // where the developer sees it. Label-less EditorGUI cells run their rect through
    // EditorGUI.IndentedRect, so inside a section (indentLevel 1) they used to be drawn 15 px right
    // of the space the table reserved for them: the left part of every cell was dead. The REAL
    // window draws inside a host (real OnGUI, real DrawFramedFoldout indent scope) and receives a
    // real MouseDown/MouseUp 4 px inside the reserved cell (same pattern as HierarchyTableClickTests).
    [Category("PoiEditor")]
    public class TaxonomyTableClickTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;

        private sealed class Host : EditorWindow
        {
            public static POIEditorToolWindow Editor;
            public static Vector2 RootScreen;
            public static int Repaints;

            private void OnGUI()
            {
                if (Editor == null) return;
                RootScreen = GUIUtility.GUIToScreenPoint(Vector2.zero);
                typeof(POIEditorToolWindow).GetMethod("OnGUI", Instance).Invoke(Editor, null);
                if (Event.current.type == EventType.Repaint) Repaints++;
            }
        }

        private Host _host;
        private OutlineFoldsPinned _folds;
        private POIEditorToolWindow _editor;
        private WallConfigData _config;
        private readonly Dictionary<string, Rect> _screenRects = new();

        private void Open(string sectionFoldoutField)
        {
            _config = new WallConfigData
            {
                pois = new List<POIData>(),
                marker_shape = "circle",
                marker_use_badge = true,
                marker_outline_mode = "uniform",
                effect_defaults = new EffectDefaults(),
                hierarchy_levels = new List<HierarchyLevelEntry>(),
                category_styles = new List<CategoryStyleEntry> { new CategoryStyleEntry { key = "cat_a", icon_key = "unknown", color_hex = "#336699", search_keywords = new List<string>() } },
                badge_categories = new List<BadgeCategoryEntry> { new BadgeCategoryEntry { key = "badge_a", icon_key = "unknown", color_hex = "#999999", search_keywords = new List<string>() } },
                outline_levels = new List<OutlineLevelEntry> { new OutlineLevelEntry { key = "level_1", label = PlaceText.Words("Intact"), pct = 0f, line_style = "solid", search_keywords = new List<string>() } }
            };

            _editor = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            var type = typeof(POIEditorToolWindow);
            type.GetField("_config", Instance).SetValue(_editor, _config);
            // The framework library is already an asset: the Marker section then never has to create a wall library file
            type.GetField("_wallIconLibrary", Instance).SetValue(_editor,
                AssetDatabase.LoadAssetAtPath<SpriteKeyLibrary>(FrameworkPaths.MarkerIconLibrary));
            type.GetField(sectionFoldoutField, Instance).SetValue(_editor, true);

            _screenRects.Clear();
            POIEditorToolWindow.TableCellRectProbe = (table, row, rect) =>
                _screenRects[table + "#" + row] = GUIUtility.GUIToScreenRect(rect);

            Host.Editor = _editor;
            Host.Repaints = 0;
            _folds = new OutlineFoldsPinned();  // the session's outline folds never decide what is drawn
            _host = ScriptableObject.CreateInstance<Host>();
            _host.ShowUtility();
            _host.position = new Rect(40f, 40f, 1800f, 900f);
        }

        [TearDown]
        public void TearDown()
        {
            _folds?.Dispose();
            POIEditorToolWindow.TableCellRectProbe = null;
            Host.Editor = null;
            GUIUtility.keyboardControl = 0;
            if (_host != null) _host.Close();
            if (_editor != null) Object.DestroyImmediate(_editor);
        }

        private IEnumerator WaitForRepaint()
        {
            int before = Host.Repaints;
            _host.Repaint();
            for (int i = 0; i < 120 && Host.Repaints == before; i++)
                yield return null;
            Assert.Greater(Host.Repaints, before, "the host window must have repainted");
        }

        // A real left click 4 px inside the cell's reserved left edge, vertically centred
        private IEnumerator ClickLeftEdge(string table)
        {
            Assert.IsTrue(_screenRects.TryGetValue(table + "#0", out Rect screenRect),
                "precondition: the '" + table + "' cell must have been drawn (probe saw no rect)");
            float y = screenRect.center.y - Host.RootScreen.y;
            if (y < 20f || y > _host.position.height - 40f)
            {
                var field = typeof(POIEditorToolWindow).GetField("_scrollPos", Instance);
                var scroll = (Vector2)field.GetValue(_editor);
                field.SetValue(_editor, new Vector2(scroll.x, Mathf.Max(0f, scroll.y + y - _host.position.height * 0.4f)));
                yield return WaitForRepaint();
                screenRect = _screenRects[table + "#0"];
            }
            Vector2 local = new Vector2(screenRect.x + 4f, screenRect.center.y) - Host.RootScreen;
            Assert.That(local.y, Is.InRange(20f, _host.position.height - 40f), "the cell is inside the host as the screen sized it: " + _host.position);
            GUIUtility.keyboardControl = 0;
            EditorGUIUtility.editingTextField = false;
            _host.SendEvent(new Event { type = EventType.MouseDown, button = 0, clickCount = 1, mousePosition = local });
            _host.SendEvent(new Event { type = EventType.MouseUp, button = 0, clickCount = 1, mousePosition = local });
        }

        [UnityTest]
        public IEnumerator CategoryLabelCell_TakesAClickAtItsLeftEdge()
        {
            Open("_showGlobalMarker");
            yield return WaitForRepaint();
            yield return ClickLeftEdge("Category label");
            Assert.IsTrue(EditorGUIUtility.editingTextField, "clicking the left edge of the Category label cell must start editing it");
        }

        // U-DC25 (DC-311): the categories table has the «Line symbol» column (the hero line's symbol), the badge table has not; a pick of the
        // list writes the category's symbol key, None clears it
        [UnityTest]
        public IEnumerator CategoriesTable_HasALineSymbolColumn_BadgesHaveNot_APickWritesTheKey()
        {
            Open("_showGlobalMarker");
            yield return WaitForRepaint();
            Assert.IsTrue(_screenRects.ContainsKey("Line symbol#0"), "the categories table draws a Line symbol cell on its row");
            int crown = System.Array.IndexOf(POIEditorToolWindow.LineSymbolNames, "bookOpen");
            Assert.Greater(crown, 0, "precondition: the app's line icons are the list");
            Assert.AreEqual("bookOpen", POIEditorToolWindow.LineSymbolOf(crown), "a pick writes the icon's key");
            Assert.AreEqual("", POIEditorToolWindow.LineSymbolOf(0), "None clears it");
            _screenRects.Clear();
            _config.marker_use_badge = true;
            _editor.GetType().GetField("_showGlobalMarker", Instance).SetValue(_editor, false);
            _editor.GetType().GetField("_showGlobalBadge", Instance).SetValue(_editor, true);
            yield return WaitForRepaint();
            Assert.IsTrue(_screenRects.ContainsKey("Badge label#0"), "precondition: the badge table is drawn");
            Assert.IsFalse(_screenRects.ContainsKey("Line symbol#0"), "badges have no line symbol");
        }

        // U-DC25 print (visual-check: the window's own pixels, GUIView.GrabPixels): the categories table with the Line symbol column; by name only
        [UnityTest, Explicit("prints")]
        public IEnumerator Print_CategoriesTable_WithTheLineSymbolColumn()
        {
            Open("_showGlobalMarker");
            _config.category_styles[0].symbol = "bookOpen";
            _config.category_styles[0].label = PlaceText.Words("Religious");
            yield return WaitForRepaint();
            yield return WaitForRepaint();
            var parent = typeof(EditorWindow).GetField("m_Parent", Instance).GetValue(_host);
            var grab = parent.GetType().GetMethod("GrabPixels", BindingFlags.NonPublic | BindingFlags.Public | Instance);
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
            string folder = System.IO.Path.GetFullPath(Application.dataPath + "/../TestEvidence/U-DC25");
            System.IO.Directory.CreateDirectory(folder);
            System.IO.File.WriteAllBytes(folder + "/editor_categories_line_symbol.png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        [UnityTest]
        public IEnumerator BadgeLabelCell_TakesAClickAtItsLeftEdge()
        {
            Open("_showGlobalBadge");
            yield return WaitForRepaint();
            yield return ClickLeftEdge("Badge label");
            Assert.IsTrue(EditorGUIUtility.editingTextField, "clicking the left edge of the Badge label cell must start editing it");
        }

        [UnityTest]
        public IEnumerator OutlineLabelCell_TakesAClickAtItsLeftEdge()
        {
            Open("_showGlobalOutline");
            yield return WaitForRepaint();
            yield return ClickLeftEdge("Outline label");
            Assert.IsTrue(EditorGUIUtility.editingTextField, "clicking the left edge of the Outline label cell must start editing it");
        }
    }
}
