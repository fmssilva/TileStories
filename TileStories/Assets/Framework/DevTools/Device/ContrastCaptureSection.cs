using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;
using static TileStories.DevTools.DevPanelParts;

namespace TileStories.DevTools
{
    // The dev panel's Contrast capture section: each text against the real pixels behind it.
    // The dev panel's "Contrast capture" section (T4 tablet session; developer English; 30-ui-content 3.5 on the real camera).
    // A tap hides the dev panel, then reads the screen back twice (ScreenCapture into a RenderTexture, AsyncGPUReadback): once with every
    // visible text's ink and shadow hidden (the camera and every glass layer behind it), once drawn. The texts: each wall label (the
    // markers' TextMeshPro words) and every screen text (UI Toolkit, the dev panel excluded), named top / bar / screen by where they sit.
    // Per text, one `Contrast:` line (ContrastCaptureRule: the worst pixel behind, the 5th percentile, and per letter: >= 95 % of each
    // letter's stroke pixels at 4.5:1, none under 3:1), then a summary line with the analysis time and the two frames saved as PNG under
    // the app's files (adb pull). Light: Sun / Shade / Room is written on every line. "Worst + p5 only" skips the letters.
    public sealed class ContrastCaptureSection : VisualElement
    {
        private static readonly string[] Lights = { "sun", "shade", "room" };

        private readonly Func<VisualElement> _devRoot;
        private DevTicker _ticker;

        public string Light { get; private set; } = "room";
        public Button CaptureButton { get; }
        public Button FastButton { get; }
        public List<Button> LightButtons { get; } = new List<Button>();
        public Label Readout { get; }
        public bool Capturing { get; private set; }
        public List<ContrastResult> Results { get; } = new List<ContrastResult>();
        // Whether the frames' rows ran bottom-up (found from the texts: ContrastCaptureRule.RowsBottomUp)
        public bool RowsBottomUp { get; private set; }
        public string FramesFolder => Path.Combine(Application.persistentDataPath, "t4");
        // Save the two frames as PNG (tests switch it off)
        public bool SaveFrames { get; set; } = true;

        // devRoot: the dev document's root, hidden during the two frames
        public ContrastCaptureSection(Func<VisualElement> devRoot = null)
        {
            _devRoot = devRoot;
            name = "contrast-capture";
            Add(Text("Reads the camera behind each wall label and screen text, text hidden then shown. One `Contrast:` line per text "
                + "(adb logcat -s TileStories). Pass: every letter >= 95 % at 4.5:1, none under 3:1.", 12, Dim));
            var lights = new List<Button>();
            foreach (var l in Lights)
            {
                string light = l;
                var b = Action(char.ToUpperInvariant(l[0]) + l.Substring(1), "contrast-light-" + l, () => SetLight(light));
                lights.Add(b);
            }
            LightButtons.AddRange(lights);
            Add(Buttons(8, 80, lights.ToArray()));
            CaptureButton = Action("Capture contrast", "contrast-capture", () => Capture(true));
            FastButton = Action("Worst + p5 only", "contrast-capture-fast", () => Capture(false));
            Add(Buttons(2, 100, CaptureButton, FastButton));
            Readout = Text("No capture yet.", 13, Color.white, "contrast-readout");
            Readout.style.marginTop = 8;
            Add(Readout);
            SetLight(Light);
        }

        // The light the next capture is taken in (written on its lines)
        public void SetLight(string light)
        {
            Light = light;
            for (int i = 0; i < Lights.Length; i++) Mark(LightButtons[i], Lights[i] == light);
        }

        // Capture once: perLetter measures each letter too
        public void Capture(bool perLetter)
        {
            if (Capturing) return;
            if (_ticker == null) _ticker = DevTicker.Make("DevContrastCapture");
            _ticker.StartCoroutine(Run(perLetter));
        }

        // One text on screen: its box in top-down screen pixels, its ink, and how to hide and show it
        private sealed class Target
        {
            public string Name, Kind;
            public RectInt Box;
            public Color Ink;
            public Action Hide, Show;
        }

        private IEnumerator Run(bool perLetter)
        {
            Capturing = true;
            Results.Clear();
            var dev = _devRoot?.Invoke();
            if (dev != null) dev.style.visibility = Visibility.Hidden;
            yield return null;
            yield return null;
            var targets = Gather();
            var rt = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Color32[] behind = null, shown = null;
            try
            {
                foreach (var t in targets) t.Hide();
                yield return OneFrameDrawn();
                var a = Read(rt);
                foreach (var t in targets) t.Show();
                while (!a.done) yield return null;
                behind = Pixels(a);
                yield return OneFrameDrawn();
                var b = Read(rt);
                while (!b.done) yield return null;
                shown = Pixels(b);
            }
            finally
            {
                foreach (var t in targets) t.Show();
                if (dev != null) dev.style.visibility = StyleKeyword.Null;
            }
            int w = rt.width, h = rt.height;
            rt.Release();
            UnityEngine.Object.Destroy(rt);
            if (behind == null || shown == null) { Finish("the screen could not be read back"); yield break; }

            var clock = Stopwatch.StartNew();
            var boxes = new List<RectInt>();
            foreach (var t in targets) boxes.Add(t.Box);
            RowsBottomUp = ContrastCaptureRule.RowsBottomUp(behind, shown, w, h, boxes);
            int passing = 0, covered = 0;
            double worst = double.MaxValue;
            foreach (var t in targets)
            {
                var box = ContrastCaptureRule.Clamp(t.Box, w, h);
                if (box.width == 0 || box.height == 0) continue;
                var r = ContrastCaptureRule.Measure(t.Name, t.Kind, box.width, box.height,
                    ContrastCaptureRule.Crop(behind, w, h, box, RowsBottomUp), ContrastCaptureRule.Crop(shown, w, h, box, RowsBottomUp), t.Ink, perLetter);
                r.X = box.x; r.Y = box.y;
                Results.Add(r);
                if (r.Passes) passing++;
                if (r.Covered) covered++;
                // - the summary's worst: the letters' own worst pixel (a box also holds pixels no letter sits on), else the box's
                else
                {
                    double w0 = r.PerLetter && !double.IsNaN(r.WorstStroke) ? r.WorstStroke : r.WorstBehind;
                    if (!double.IsNaN(w0)) worst = Math.Min(worst, w0);
                }
                TsLog.Info(ContrastCaptureRule.LogLine(r, Light));
                yield return null;
            }
            clock.Stop();
            string saved = SaveFrames ? Save(behind, shown, w, h) : "not saved";
            string summary = "Contrast: summary light=" + Light + " texts=" + (Results.Count - covered) + " pass=" + passing + " covered=" + covered
                + " worst=" + SpikeStatsRule.Num(worst == double.MaxValue ? double.NaN : worst, "0.00")
                + " letters=" + (perLetter ? "on" : "off") + " rows=" + (RowsBottomUp ? "bottom-up" : "top-down")
                + " screen=" + w + "x" + h + " analysis=" + clock.ElapsedMilliseconds + "ms frames=" + saved;
            TsLog.Info(summary);
            int measured = Results.Count - covered;
            Finish(Light + ": " + measured + " texts, " + passing + " pass, " + (measured - passing) + " fail" + (covered > 0 ? ", " + covered + " covered" : "")
                + "\nworst pixel " + SpikeStatsRule.Num(worst == double.MaxValue ? double.NaN : worst, "0.00") + ":1 \u00b7 " + (perLetter ? "per letter" : "worst + p5 only")
                + " \u00b7 analysis " + clock.ElapsedMilliseconds + " ms\n" + Worst3() + "\nFrames: " + (SaveFrames ? Path.GetFileName(saved.Split(' ')[0]) : "not saved"));
        }

        private void Finish(string text)
        {
            Readout.text = text;
            Capturing = false;
            // - its object goes once the capture is done (destroyed at the frame's end, after this coroutine's last step)
            if (_ticker != null) { _ticker.Dispose(); _ticker = null; }
        }

        // The three lowest texts, for the read-out
        private string Worst3()
        {
            var sorted = Results.FindAll(r => !r.Covered);
            sorted.Sort((x, y) => Score(x).CompareTo(Score(y)));
            var lines = new List<string>();
            for (int i = 0; i < Math.Min(3, sorted.Count); i++)
                lines.Add(sorted[i].Kind + " " + sorted[i].Name + ": p5 " + SpikeStatsRule.Num(sorted[i].P5Behind, "0.0")
                    + (sorted[i].PerLetter ? ", letters " + sorted[i].LettersPassing + "/" + sorted[i].Letters : "") + (sorted[i].Passes ? "" : "  FAIL"));
            return string.Join("\n", lines);
        }

        private static double Score(ContrastResult r) => r.PerLetter && !double.IsNaN(r.WorstLetterShare) ? r.WorstLetterShare : r.P5Behind;

        // A whole frame drawn with the change, then the end of the next one (the capture's moment)
        private static IEnumerator OneFrameDrawn()
        {
            yield return new WaitForEndOfFrame();
            yield return null;
            yield return new WaitForEndOfFrame();
        }

        // Capture the screen into rt (at the end of the frame) and ask the GPU for its pixels
        private static AsyncGPUReadbackRequest Read(RenderTexture rt)
        {
            ScreenCapture.CaptureScreenshotIntoRenderTexture(rt);
            return AsyncGPUReadback.Request(rt, 0, TextureFormat.RGBA32);
        }

        private static Color32[] Pixels(AsyncGPUReadbackRequest request) =>
            request.hasError ? null : request.GetData<Color32>().ToArray();

        // ---- the texts on screen ----

        private List<Target> Gather()
        {
            var targets = new List<Target>();
            var dev = _devRoot?.Invoke();
            foreach (var doc in UnityEngine.Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var root = doc.rootVisualElement;
                if (root == null || root.panel == null || root == dev) continue;
                root.Query<TextElement>().ForEach(te => { var t = Of(te, dev); if (t != null) targets.Add(t); });
            }
            var session = UnityEngine.Object.FindAnyObjectByType<WallSession>();
            var cam = Camera.main;
            if (session != null && cam != null)
                foreach (var marker in session.SpawnedMarkers)
                {
                    if (marker == null || !marker.isActiveAndEnabled) continue;
                    foreach (var tmp in marker.GetComponentsInChildren<TMP_Text>())
                    {
                        var t = Of(tmp, cam, marker.PoiId);
                        if (t != null) targets.Add(t);
                    }
                }
            return targets;
        }

        private static bool IsInside(VisualElement dev, VisualElement e)
        {
            for (var p = e; p != null; p = p.parent) if (p == dev) return true;
            return false;
        }

        // A screen text worth measuring: shown, with words (or a field's placeholder) and ink, inside the screen
        private static Target Of(TextElement te, VisualElement dev)
        {
            string words = WordsOf(te);
            if (words.Length == 0 || te.resolvedStyle.color.a <= 0f || (dev != null && IsInside(dev, te))) return null;
            for (VisualElement p = te; p != null; p = p.parent)
                if (p.resolvedStyle.display == DisplayStyle.None || p.resolvedStyle.visibility == Visibility.Hidden || p.resolvedStyle.opacity <= 0f) return null;
            var panelRoot = te.panel.visualTree;
            if (panelRoot.layout.width <= 0f) return null;
            float scale = Screen.width / panelRoot.layout.width;
            var r = TextRect(te, words);
            var box = new RectInt(Mathf.FloorToInt(r.xMin * scale), Mathf.FloorToInt(r.yMin * scale), Mathf.CeilToInt(r.width * scale), Mathf.CeilToInt(r.height * scale));
            var clamped = ContrastCaptureRule.Clamp(box, Screen.width, Screen.height);
            if (clamped.width < 2 || clamped.height < 2) return null;
            float centre = r.center.y / panelRoot.layout.height;
            var ink = te.resolvedStyle.color;
            var savedColour = te.style.color;
            var savedShadow = te.style.textShadow;
            return new Target
            {
                Name = NameOf(te),
                Kind = centre < 0.25f ? "top" : centre > 0.75f ? "bar" : "screen",
                Box = box,
                Ink = ink,
                Hide = () => { te.style.color = Color.clear; te.style.textShadow = new TextShadow { color = Color.clear }; },
                Show = () => { te.style.color = savedColour; te.style.textShadow = savedShadow; },
            };
        }

        // The words a text draws: its own, or its empty field's placeholder
        private static string WordsOf(TextElement te)
        {
            if (!string.IsNullOrEmpty(te.text)) return te.text;
            for (var p = te.parent; p != null; p = p.parent)
                if (p is TextField field) return string.IsNullOrEmpty(field.value) ? field.textEdition.placeholder ?? "" : "";
            return "";
        }

        // Where the words are drawn (panel units): their measured size placed by the text's alignment inside its content box; words
        // wider than the box (a label overflowing a round button) keep their whole width, centred on the box when centred
        private static Rect TextRect(TextElement te, string words)
        {
            var content = te.contentRect;
            bool wraps = te.resolvedStyle.whiteSpace == WhiteSpace.Normal;
            var size = te.MeasureTextSize(words, content.width, wraps ? VisualElement.MeasureMode.AtMost : VisualElement.MeasureMode.Undefined,
                0, VisualElement.MeasureMode.Undefined);
            var align = te.resolvedStyle.unityTextAlign;
            int col = (int)align % 3, row = (int)align / 3;   // TextAnchor: Upper/Middle/Lower x Left/Center/Right
            float x = col == 0 ? content.xMin : col == 1 ? content.center.x - size.x / 2f : content.xMax - size.x;
            float y = row == 0 ? content.yMin : row == 1 ? content.center.y - size.y / 2f : content.yMax - size.y;
            return te.LocalToWorld(new Rect(x, y, size.x, size.y));
        }

        // A wall label: its words' bounds on screen
        private static Target Of(TMP_Text tmp, Camera cam, string poi)
        {
            if (!tmp.isActiveAndEnabled || string.IsNullOrEmpty(tmp.text) || tmp.color.a <= 0f) return null;
            var b = tmp.textBounds;
            if (b.size.x <= 0f || b.size.y <= 0f) return null;
            float xMin = float.MaxValue, yMin = float.MaxValue, xMax = float.MinValue, yMax = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                var local = new Vector3(i % 2 == 0 ? b.min.x : b.max.x, i < 2 ? b.min.y : b.max.y, 0f);
                var s = cam.WorldToScreenPoint(tmp.transform.TransformPoint(local));
                if (s.z <= 0f) return null;
                xMin = Mathf.Min(xMin, s.x); xMax = Mathf.Max(xMax, s.x);
                yMin = Mathf.Min(yMin, Screen.height - s.y); yMax = Mathf.Max(yMax, Screen.height - s.y);
            }
            var box = new RectInt(Mathf.FloorToInt(xMin), Mathf.FloorToInt(yMin), Mathf.CeilToInt(xMax - xMin), Mathf.CeilToInt(yMax - yMin));
            var clamped = ContrastCaptureRule.Clamp(box, Screen.width, Screen.height);
            if (clamped.width < 2 || clamped.height < 2) return null;
            float alpha = tmp.alpha;
            return new Target
            {
                Name = string.IsNullOrEmpty(poi) ? tmp.name : poi,
                Kind = "label",
                Box = box,
                Ink = tmp.color,
                Hide = () => tmp.alpha = 0f,
                Show = () => tmp.alpha = alpha,
            };
        }

        // A text's name for the log (never its words: visitor text is never logged): its own name, else its parent's and its type
        private static string NameOf(VisualElement e)
        {
            if (!string.IsNullOrEmpty(e.name)) return e.name;
            for (var p = e.parent; p != null; p = p.parent)
                if (!string.IsNullOrEmpty(p.name)) return p.name + "/" + e.GetType().Name;
            return e.GetType().Name;
        }

        // ---- the frames on disk ----

        private string Save(Color32[] behind, Color32[] shown, int w, int h)
        {
            try
            {
                Directory.CreateDirectory(FramesFolder);
                string stamp = DateTime.Now.ToString("HHmmss");
                string a = Path.Combine(FramesFolder, "contrast_" + stamp + "_" + Light + "_behind.png");
                string b = Path.Combine(FramesFolder, "contrast_" + stamp + "_" + Light + "_shown.png");
                File.WriteAllBytes(a, Png(behind, w, h));
                File.WriteAllBytes(b, Png(shown, w, h));
                return a + " (+ _shown.png)";
            }
            catch (Exception e)
            {
                return "not saved (" + e.Message + ")";
            }
        }

        // A PNG of a frame (a texture's rows run bottom-up)
        private byte[] Png(Color32[] frame, int w, int h)
        {
            var pixels = RowsBottomUp ? frame : ContrastCaptureRule.Crop(frame, w, h, new RectInt(0, 0, w, h), true);
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            try
            {
                tex.SetPixels32(pixels);
                tex.Apply(false);
                return tex.EncodeToPNG();
            }
            finally
            {
                UnityEngine.Object.Destroy(tex);
            }
        }
    }
}
