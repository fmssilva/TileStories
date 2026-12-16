using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's read-along (1.2.4 Read-along; DC-175, DC-176, LY2-07): lights the words being said in any text, the one look for
    // captions, panels, bubbles, blocks and pages. Clients only attach it to their text (On) and move the head (Follow, Finish).
    //   - The words' boxes come from the text's own glyph quads (TextElement.PostProcessTextVertices; DC-234: spaces bring a quad too,
    //     but a space a line break ate has none, so glyphs are grouped into words by walking the text's characters).
    //   - ReadAlongBandRule turns the boxes + the head into bands; this paints them with Painter2D on a sibling layer behind the text
    //     (same box, picking ignored), so the line is never laid out again: a continuous band per line (--ts-read-tail at its
    //     strongest), the head word (--ts-read-head) with the Gold ink underline at its foot (--ts-gold-ink, DC-95/101).
    //   - The head glides through the word (ReadAlongRule.Target/Head); Reduce Motion or Glide Off = word by word, the tail stays.
    //     The line said: no head, the tail fades out (FadeMs). It repaints only while the head moves or the tail fades.
    // The text is plain words (no rich-text tags): its words are its white-space runs, as the voice splits its line.
    public sealed class TsReadAlong
    {
        public const string LayerClass = "ts-read-along";
        public const string HeadToken = "--ts-read-head", TailToken = "--ts-read-tail", UnderlineToken = "--ts-gold-ink";
        public const string RadiusToken = "--ts-radius-s";
        // The Lab's quad padding (highlight.css: 1px 4px) and its underline (inset 0 -2px 0): geometry of the mark, not a design value
        public static float PadX => KitTheme.Number("--ts-readalong-pad-x");
        public static float PadY => KitTheme.Number("--ts-readalong-pad-y");
        public static float Underline => KitTheme.Number("--ts-readalong-underline");
        // After the line, the tail fades over this (the Lab's 700 ms)
        public static double FadeMs => KitTheme.Double("--ts-readalong-fade-ms");
        private const int TickMs = 16;

        public TextElement Text { get; }
        public VisualElement Layer { get; }
        public ReadAlongBandRule.Mode Mode { get => _mode; set { _mode = value; Repaint(); } }
        public int Trail { get => _trail; set { _trail = value; Repaint(); } }
        public bool Glide { get; set; } = true;
        // The clock the glide reads, in seconds (tests set it)
        public Func<double> Clock { get; set; } = () => Time.realtimeSinceStartupAsDouble;
        // Reduce Motion steps word by word whatever Glide says
        // (the root's motion: TsParts.MotionOf, C2-13); a test may pin it
        public Func<bool> Reduced { get; set; }

        // The head in words (k + the share of word k said; < 0 nothing lit; >= the word count: the line said)
        public double Head => _head;
        // The word followed now (-1 none)
        public int Word => _k;
        public IReadOnlyList<Rect> Words => _words;
        public IReadOnlyList<string> WordTexts => _wordTexts;
        // What was painted last (the tests read it)
        public ReadAlongBandRule.Paint LastPaint { get; private set; } = new ReadAlongBandRule.Paint();
        public Color HeadColour => _headColour;
        public Color TailColour => _tailColour;
        public bool Moving => _tick != null && _ticking;

        private readonly Action<TextElement.GlyphsEnumerable> _previous;
        private readonly List<Rect> _words = new();
        private readonly List<string> _wordTexts = new();
        private readonly List<Rect> _glyphs = new();
        private readonly IVisualElementScheduledItem _tick;
        private ReadAlongBandRule.Mode _mode = ReadAlongBandRule.Mode.Comet;
        private int _trail = ReadAlongBandRule.TrailDefault;
        private double _head = -1, _wordAt, _wordMs = 1, _lastTick, _fadeFrom = -1;
        private int _k = -1;
        private bool _ended, _ticking;
        private string _glyphText = "";
        // The glyph boxes the text handed at its last draw
        public int Glyphs => _glyphs.Count;
        private Color _headColour, _tailColour, _underColour;
        private float _radius = 6f;

        private TsReadAlong(TextElement text)
        {
            Text = text;
            Reduced = () => TsParts.MotionOf(Text).Reduce;
            // - the layer carries its read-along: the text finds it there (On, Of), no table of texts kept
            Layer = new VisualElement { name = "ts-read-along", pickingMode = PickingMode.Ignore, userData = this };
            Layer.AddToClassList(LayerClass);
            Layer.style.position = Position.Absolute;
            Layer.generateVisualContent += Paint;
            _previous = text.PostProcessTextVertices;
            text.PostProcessTextVertices = Capture;
            text.RegisterCallback<GeometryChangedEvent>(OnGeometry);
            text.RegisterCallback<AttachToPanelEvent>(OnAttach);
            text.RegisterCallback<DetachFromPanelEvent>(OnDetach);
            _tick = Layer.schedule.Execute(Tick).Every(TickMs);
            _tick.Pause();
            Seat();
            if (text.panel != null) OnAttach(null);
            // - a text already drawn hands its glyphs only when it draws again
            text.MarkDirtyRepaint();
        }

        // The read-along on `text` (the one already there, else a new one)
        public static TsReadAlong On(TextElement text) => text == null ? null : Of(text) ?? new TsReadAlong(text);

        // The read-along `text` carries (its layer, just behind it), null when none
        public static TsReadAlong Of(TextElement text)
        {
            var parent = text?.hierarchy.parent;
            if (parent == null) return null;
            int at = parent.hierarchy.IndexOf(text);
            return at > 0 && parent.hierarchy[at - 1].userData is TsReadAlong on && on.Text == text ? on : null;
        }

        // The highlight style's name (the guide's speech.highlight) as a mode; anything else: Comet
        public static ReadAlongBandRule.Mode ModeOf(string name) => name switch
        {
            "sentence" => ReadAlongBandRule.Mode.Sentence,
            "fill" => ReadAlongBandRule.Mode.Fill,
            "word" => ReadAlongBandRule.Mode.Word,
            _ => ReadAlongBandRule.Mode.Comet,
        };

        // The voice says word `word` (this text's own index), about `wordMs` long: the head glides through it (Reduce Motion or Glide Off:
        // on it at once). A word past the text's end: the line said
        public void Follow(int word, double wordMs)
        {
            _fadeFrom = -1;
            if (word < 0) { Clear(); return; }
            int n = _wordTexts.Count;
            if (n > 0 && word >= n) { Finish(); return; }
            _ended = false;
            if (word != _k)
            {
                _k = word;
                _wordAt = Clock();
                _wordMs = Math.Max(ReadAlongRule.MinWordMs, wordMs);
                // - never behind the word (a jump ahead lands on it); a seek back starts at it
                if (_head < word || _head >= word + 1) _head = word;
            }
            Run();
        }

        // Hold the head still at `head` (words; a print, a test): nothing glides or fades
        public void Pose(double head)
        {
            _fadeFrom = -1;
            _ticking = false;
            _tick.Pause();
            _head = head;
            _k = head < 0 ? -1 : (int)Math.Floor(head);
            _ended = head >= _wordTexts.Count && _wordTexts.Count > 0;
            Repaint();
        }

        // The line said: no head, the tail stays and fades out
        public void Finish()
        {
            int n = _wordTexts.Count;
            _k = n - 1;
            _ended = true;
            _head = n;
            _fadeFrom = Clock();
            Run();
        }

        // Nothing lit
        public void Clear()
        {
            _k = -1;
            _head = -1;
            _ended = false;
            _fadeFrom = -1;
            _ticking = false;
            _tick.Pause();
            Repaint();
        }

        // Take the read-along off the text: the layer leaves, the text's own glyph hook comes back
        public void Detach()
        {
            _tick.Pause();
            Text.PostProcessTextVertices = _previous;
            Text.UnregisterCallback<GeometryChangedEvent>(OnGeometry);
            Text.UnregisterCallback<AttachToPanelEvent>(OnAttach);
            Text.UnregisterCallback<DetachFromPanelEvent>(OnDetach);
            ThemeController.ModeChanged -= Colours;
            Layer.RemoveFromHierarchy();
        }

        private bool Glides => Glide && !Reduced();

        private void Run()
        {
            _lastTick = Clock();
            Step(0);
            _ticking = true;
            _tick.Resume();
        }

        private void Tick()
        {
            double now = Clock();
            double dt = Math.Min(100, (now - _lastTick) * 1000);
            _lastTick = now;
            Step(dt);
        }

        // One frame: the head toward its target, the fade after the line; the tick stops once nothing moves
        private void Step(double dtMs)
        {
            int n = _wordTexts.Count;
            bool moving = false;
            if (_fadeFrom >= 0)
            {
                moving = (Clock() - _fadeFrom) * 1000 < FadeMs;
                if (!moving) { _fadeFrom = -1; _head = -1; _k = -1; _ended = false; }
            }
            else if (_k >= 0 && !_ended)
            {
                bool glide = Glides;
                double since = (Clock() - _wordAt) * 1000;
                double target = ReadAlongRule.Target(_k, since, _wordMs, false, Math.Max(n, _k + 1));
                double was = _head;
                _head = ReadAlongRule.Head(_head, target, _k, false, Math.Max(n, _k + 1), glide, dtMs);
                // - still moving while the head nears its target or the head box still glides from the word before
                moving = glide && (Math.Abs(target - _head) > 1e-3 || Math.Abs(_head - was) > 1e-4 || _head - _k < ReadAlongBandRule.GlideShare);
            }
            Repaint();
            if (!moving && dtMs > 0)
            {
                _ticking = false;
                _tick.Pause();
            }
        }

        private void Repaint()
        {
            Place();
            Layer.MarkDirtyRepaint();
        }

        private void OnAttach(AttachToPanelEvent _)
        {
            Seat();
            ThemeController.ModeChanged -= Colours;
            ThemeController.ModeChanged += Colours;
            Colours();
        }

        private void OnDetach(DetachFromPanelEvent _)
        {
            ThemeController.ModeChanged -= Colours;
            _tick.Pause();
            _ticking = false;
        }

        private void OnGeometry(GeometryChangedEvent _)
        {
            Seat();
            Colours();
            Repaint();
        }

        // The layer sits just before the text in its parent: drawn behind it
        private void Seat()
        {
            var parent = Text.hierarchy.parent;
            if (parent == null) return;
            int at = parent.hierarchy.IndexOf(Text);
            if (Layer.hierarchy.parent == parent && parent.hierarchy.IndexOf(Layer) == at - 1) return;
            Layer.RemoveFromHierarchy();
            parent.hierarchy.Insert(parent.hierarchy.IndexOf(Text), Layer);
        }

        // The layer takes the text's box and its transform (an entrance moving the text moves its light)
        private void Place()
        {
            var r = Text.layout;
            if (float.IsNaN(r.width)) return;
            Layer.style.left = r.x;
            Layer.style.top = r.y;
            Layer.style.width = r.width;
            Layer.style.height = r.height;
            Layer.style.translate = Text.resolvedStyle.translate;
            Layer.style.scale = Text.resolvedStyle.scale;
            Layer.style.opacity = Text.resolvedStyle.opacity;
            Layer.style.display = Text.resolvedStyle.display;
        }

        private void Colours()
        {
            if (ThemeController.TryResolverFor(Text, out var theme))
            {
                if (theme.TryColour(HeadToken, out var head)) _headColour = head;
                if (theme.TryColour(TailToken, out var tail)) _tailColour = tail;
                if (theme.TryColour(UnderlineToken, out var under)) _underColour = under;
                if (theme.TryPixels(RadiusToken, out float radius)) _radius = radius;
            }
            Layer.MarkDirtyRepaint();
        }

        // The text's glyphs, as laid out now: each glyph's box, then grouped into words by the text's characters
        private void Capture(TextElement.GlyphsEnumerable glyphs)
        {
            _previous?.Invoke(glyphs);
            _glyphs.Clear();
            foreach (var glyph in glyphs)
            {
                var v = glyph.vertices;
                if (v.Length == 0) { _glyphs.Add(new Rect(float.NaN, float.NaN, 0, 0)); continue; }
                float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                for (int i = 0; i < v.Length; i++)
                {
                    var p = v[i].position;
                    x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x);
                    y0 = Mathf.Min(y0, p.y); y1 = Mathf.Max(y1, p.y);
                }
                _glyphs.Add(Rect.MinMaxRect(x0, y0, x1, y1));
            }
            _glyphText = Text.text ?? "";
            Group(Plain(Text), _glyphs, _words, _wordTexts);
            // - called while the text draws: the layer repaints on the next frame (never during the render)
            Layer.schedule.Execute(Repaint);
        }

        // The words a text draws: its text without the rich-text tags it does not draw (a block's <noparse> wrapper, a <b>)
        public static string Plain(TextElement text) => Plain(text?.text, text == null || text.enableRichText);

        public static string Plain(string text, bool richText) =>
            richText && !string.IsNullOrEmpty(text) ? System.Text.RegularExpressions.Regex.Replace(text, "</?[a-zA-Z][^<>]*>", "") : text ?? "";

        // Words from glyph boxes (DC-234): each non-space character takes the next glyph; a space takes one only while glyphs are left over
        // for spaces and the next glyph stays on the line (a space a line break ate has none); every box then spans its line's height
        public static void Group(string text, IReadOnlyList<Rect> glyphs, List<Rect> words, List<string> wordTexts)
        {
            words.Clear();
            wordTexts.Clear();
            int nonSpace = 0;
            foreach (char c in text) if (!char.IsWhiteSpace(c)) nonSpace++;
            int g = 0;
            Rect? word = null;
            int start = -1;
            Rect last = default;
            bool hasLast = false;
            for (int i = 0; i < text.Length && g <= glyphs.Count; i++)
            {
                char c = text[i];
                if (char.IsWhiteSpace(c))
                {
                    if (word.HasValue) { words.Add(word.Value); wordTexts.Add(text.Substring(start, i - start)); word = null; }
                    // - a space with a glyph: more glyphs left than characters still to draw, and the glyph on the same line
                    if (g < glyphs.Count && glyphs.Count - g > nonSpace && (!hasLast || glyphs[g].yMin <= last.yMax + 1f)) g++;
                    continue;
                }
                if (g >= glyphs.Count) break;
                var box = glyphs[g++];
                nonSpace--;
                if (float.IsNaN(box.x)) continue;
                if (!word.HasValue) { word = box; start = i; }
                else word = Rect.MinMaxRect(Mathf.Min(word.Value.xMin, box.xMin), Mathf.Min(word.Value.yMin, box.yMin),
                    Mathf.Max(word.Value.xMax, box.xMax), Mathf.Max(word.Value.yMax, box.yMax));
                last = box;
                hasLast = true;
            }
            if (word.HasValue) { words.Add(word.Value); wordTexts.Add(text.Substring(start)); }
            // - one height per line (a word of short letters lights as tall as its line)
            int[] line = ReadAlongBandRule.Lines(words);
            for (int a = 0; a < words.Count;)
            {
                int b = a;
                float y0 = words[a].yMin, y1 = words[a].yMax;
                while (b + 1 < words.Count && line[b + 1] == line[a]) { b++; y0 = Mathf.Min(y0, words[b].yMin); y1 = Mathf.Max(y1, words[b].yMax); }
                for (int w = a; w <= b; w++) words[w] = Rect.MinMaxRect(words[w].xMin, y0, words[w].xMax, y1);
                a = b + 1;
            }
        }

        private void Paint(MeshGenerationContext mgc)
        {
            LastPaint = new ReadAlongBandRule.Paint();
            if (_head < 0 || _words.Count == 0 || (Text.text ?? "") != _glyphText) return;
            var look = new ReadAlongBandRule.Look(_headColour.a, _tailColour.a);
            var ends = _mode == ReadAlongBandRule.Mode.Sentence ? ReadAlongBandRule.SentenceEnds(_wordTexts) : null;
            var paint = ReadAlongBandRule.Of(_words, _head, _mode, _trail, Glides, look, ends);
            LastPaint = paint;
            float fade = _fadeFrom >= 0 ? Mathf.Clamp01(1f - (float)((Clock() - _fadeFrom) * 1000 / FadeMs)) : 1f;
            var p = mgc.painter2D;
            foreach (var band in paint.Bands)
            {
                var gradient = new Gradient();
                var colours = new GradientColorKey[2] { new(Opaque(_tailColour), 0f), new(Opaque(_tailColour), 1f) };
                var alphas = new GradientAlphaKey[band.Stops.Count];
                float span = Mathf.Max(1e-3f, band.X1 - band.X0);
                for (int s = 0; s < alphas.Length; s++)
                    alphas[s] = new GradientAlphaKey(band.Stops[s].y * fade, Mathf.Clamp01((band.Stops[s].x - band.X0) / span));
                gradient.SetKeys(colours, alphas);
                p.fillGradient = FillGradient.MakeLinearGradient(gradient, new Vector2(band.X0, 0), new Vector2(band.X1, 0), AddressMode.Clamp);
                Rounded(p, Rect.MinMaxRect(band.X0 - PadX, band.Y - PadY, band.X1 + PadX, band.Y + band.H + PadY), _radius);
                p.Fill();
            }
            if (!paint.Head.HasValue) return;
            var h = paint.Head.Value;
            var box = Rect.MinMaxRect(h.xMin - PadX, h.yMin - PadY, h.xMax + PadX, h.yMax + PadY);
            p.fillGradient = FillGradient.MakeLinearGradient(Flat(_headColour), box.min, box.max, AddressMode.Clamp);
            Rounded(p, box, _radius);
            p.Fill();
            // - the underline: the Gold ink along the head box's foot, inside its round corners
            p.strokeColor = _underColour;
            p.lineWidth = Underline;
            p.lineCap = LineCap.Round;
            float inset = Mathf.Min(_radius * 0.5f, box.width * 0.25f);
            p.BeginPath();
            p.MoveTo(new Vector2(box.xMin + inset, box.yMax - Underline * 0.5f));
            p.LineTo(new Vector2(box.xMax - inset, box.yMax - Underline * 0.5f));
            p.Stroke();
        }

        // A one-colour fill keeping the colour's alpha (Painter2D's two-colour gradient drops it)
        private static Gradient Flat(Color c)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Opaque(c), 0f), new GradientColorKey(Opaque(c), 1f) },
                new[] { new GradientAlphaKey(c.a, 0f), new GradientAlphaKey(c.a, 1f) });
            return g;
        }

        private static Color Opaque(Color c)
        {
            c.a = 1f;
            return c;
        }

        private static void Rounded(Painter2D p, Rect r, float radius)
        {
            float rr = Mathf.Min(radius, Mathf.Min(r.width, r.height) * 0.5f);
            p.BeginPath();
            p.MoveTo(new Vector2(r.xMin + rr, r.yMin));
            p.ArcTo(new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), rr);
            p.ArcTo(new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax), rr);
            p.ArcTo(new Vector2(r.xMin, r.yMax), new Vector2(r.xMin, r.yMin), rr);
            p.ArcTo(new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), rr);
            p.ClosePath();
        }
    }
}
