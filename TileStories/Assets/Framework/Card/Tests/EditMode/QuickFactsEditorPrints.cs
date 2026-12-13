using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // U-DC24 print walk (visual-check: dark skin, the window's own pixels; run by name only): the painting's Quick Facts block in Card
    // Content (Look Rows, Its Life Line) and Detail Card > Block Library's Quick Facts row
    [Category("Card")]
    public class QuickFactsEditorPrints
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string PrintFolder = System.IO.Path.GetFullPath(Application.dataPath + "/../TestEvidence/U-DC24");
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            EditorNotice.Clear();
            _window?.Close();
            _window = null;
        }

        private T Field<T>(string name) => (T)typeof(POIEditorToolWindow).GetField(name, Instance).GetValue(_window.Editor);

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_QuickFactsRows_DarkSkin()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            var config = ShippedWall.WithFrameworkNavigation();
            string block = config.pois.Single(p => p.id == "painting").card.blocks.First(b => b.kind == BuiltInBlocks.QuickFacts.Key).key;
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            _window.SetWindowField("_selectedTab", "places");
            Field<Dictionary<string, bool>>("_poiFoldouts")["painting"] = true;
            Field<Dictionary<string, bool>>("_cardBlockFoldouts")["painting/" + block] = true;
            yield return _window.WaitForRepaint();
            yield return _window.Resize(900f);
            yield return _window.ScrollTo("Card block open#1");
            Print("ed_card_content_quick_facts_head");
            yield return _window.ScrollTo("Block field life_line#1");
            Print("ed_card_content_quick_facts_life");

            _window.Close();
            _window = new PoiEditorWindowHost(config, "_showCardBlockLibrary");
            _window.SetWindowField("_selectedTab", "card");
            yield return _window.WaitForRepaint();
            yield return _window.Resize(900f);
            string row = _window.ScreenRects.Keys.FirstOrDefault(k => k.Contains("life_line")) ?? _window.ScreenRects.Keys.FirstOrDefault(k => k.Contains("quick_facts")) ?? _window.ScreenRects.Keys.First(k => k.Contains("Quick"));
            yield return _window.ScrollTo(row);
            Print("ed_block_library_quick_facts");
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
