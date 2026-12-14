using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Tests;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // 8.2 Terms > Eras print walk, run by name only (visual-check: the window's own pixels via GUIView.GrabPixels)
    [Category("WallTime")]
    public class EraEditorPrints
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string PrintFolder = System.IO.Path.GetFullPath(Application.dataPath + "/../TestEvidence/U-FX3");
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            foreach (string key in new string[] { null, "er_manueline", "er_pombaline" }) EditorPartContext.SetOpen(EraTermRows.PartId, key, false);
            EditorNotice.Clear();
            _window?.Close();
            _window = null;
        }

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_Eras()
        {
            string skin = UnityEditor.EditorGUIUtility.isProSkin ? "dark" : "light";
            EditorPartContext.SetOpen(EraTermRows.PartId, null, false);
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "words");
            yield return _window.WaitForRepaint();
            yield return _window.Resize(900f);
            Print("eras_heading_closed_" + skin + "_900");
            _window.Close();
            EditorPartContext.SetOpen(EraTermRows.PartId, null, true);
            EditorPartContext.SetOpen(EraTermRows.PartId, "er_manueline", true);
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "words");
            yield return _window.WaitForRepaint();
            yield return _window.Resize(900f);
            yield return _window.ScrollTo("terms:eras|5|add#0");
            Print("eras_open_" + skin + "_900");
            yield return _window.Resize(620f);
            yield return _window.ScrollTo("terms:eras|5|add#0");
            Print("eras_open_" + skin + "_620");
            _window.Click("terms:eras|5|add#0");
            yield return _window.WaitForRepaint();
            _window.Record(WallTimeRegistrations.Eras).terms[1].to = "1400";
            yield return _window.WaitForRepaint();
            yield return _window.ScrollTo("terms:eras|6|add#0");
            Print("eras_added_and_warning_" + skin + "_620");
        }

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
