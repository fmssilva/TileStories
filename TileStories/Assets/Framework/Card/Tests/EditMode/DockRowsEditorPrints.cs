using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // U-MD3b print walk (dark skin, the window's own pixels; run by name only): 3.3.6's Dock height and On the wall rows.
    // A block of the lamp with a dock (its rows under Emphasis: empty, then its own height and Off) and a Visit block (Screen only),
    // at the window's default width and at 620 pt.
    [Category("Card")]
    public class DockRowsEditorPrints
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string PrintFolder = System.IO.Path.GetFullPath(Application.dataPath + "/../TestEvidence/U-MD3b");
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            EditorNotice.Clear();
            _window?.Close();
            _window = null;
        }

        private T Field<T>(string name) => (T)typeof(POIEditorToolWindow).GetField(name, Instance).GetValue(_window.Editor);

        private static string FamilyOf(BlockInstanceData b) => BlockRegistry.Shared.TryGet(b.kind, out var k) ? k.Family : "";

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_BlockDockRows_DarkSkin()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            var config = ShippedWall.WithFrameworkNavigation();
            var poi = config.pois.First(p => p.card.blocks.Any(b => FamilyOf(b) == BuiltInFamilies.Visit) && p.card.blocks.Any(b => b.kind == "rich_text"));
            var docked = poi.card.blocks.First(b => b.kind == "rich_text");
            var visit = poi.card.blocks.First(b => FamilyOf(b) == BuiltInFamilies.Visit);
            foreach (float width in new[] { 900f, 620f })
            {
                docked.dock_cm = -1f;
                docked.on_wall = "";
                yield return Open(config, poi.id, docked.key, width);
                Print("ed_block_dock_rows_inherit_" + width);
                docked.dock_cm = 6.5f;
                docked.on_wall = CardDockRule.Off;
                _window.Close();
                yield return Open(config, poi.id, docked.key, width);
                Print("ed_block_dock_rows_own_" + width);
                _window.Close();
                yield return Open(config, poi.id, visit.key, width);
                Print("ed_block_dock_rows_visit_" + width);
                _window.Close();
                _window = null;
            }
        }

        private IEnumerator Open(WallConfigData config, string poiId, string blockKey, float width)
        {
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            _window.SetWindowField("_selectedTab", "places");
            Field<Dictionary<string, bool>>("_poiFoldouts")[poiId] = true;
            Field<Dictionary<string, bool>>("_cardBlockFoldouts")[poiId + "/" + blockKey] = true;
            yield return _window.WaitForRepaint();
            yield return _window.Resize(width);
            yield return _window.ScrollTo("Card block open#1");
        }

        // The host window's own pixels (GUIView.GrabPixels), never the desktop
        private void Print(string name)
        {
            _window.PaintNow();
            var host = (UnityEditor.EditorWindow)typeof(PoiEditorWindowHost).GetField("_host", Instance).GetValue(_window);
            var parent = typeof(UnityEditor.EditorWindow).GetField("m_Parent", Instance).GetValue(host);
            var grab = parent.GetType().GetMethod("GrabPixels", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            float ppp = UnityEditor.EditorGUIUtility.pixelsPerPoint;
            int w = Mathf.RoundToInt(host.position.width * ppp), h = Mathf.RoundToInt(host.position.height * ppp);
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
            System.IO.Directory.CreateDirectory(PrintFolder);
            System.IO.File.WriteAllBytes(PrintFolder + "/" + name + ".png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }
    }
}
