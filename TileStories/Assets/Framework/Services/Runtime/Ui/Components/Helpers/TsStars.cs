// The Stars (Level 3): 0-3 stars, the middle one larger.
// Count lit in the CTA gold with a darker gold edge (Playful: the ink line), the rest ghosts in the ink. Pop(i, scale) sets a star's pop (CelebrateRule.StarPop), CelebrateEffect asks it.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsStars : VisualElement
    {
        public const string Block = "ts-stars";
        public const string GoldToken = "--ts-cta-gold", EdgeToken = "--ts-cta-star", InkToken = "--ts-line-ink", GhostToken = "--ts-surf-disabled-alpha", StrokeToken = "--ts-icon-stroke";

        private readonly List<Star> _stars = new();
        private int _count = CelebrateRule.MaxStars;

        public TsStars()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            for (int i = 0; i < CelebrateRule.MaxStars; i++)
            {
                var star = new Star { name = "star-" + i };
                star.AddToClassList(Block + "__star");
                star.EnableInClassList(Block + "__star--big", i == 1);
                _stars.Add(star);
                Add(star);
            }
            RegisterCallback<CustomStyleResolvedEvent>(_ => Read());
            RegisterCallback<AttachToPanelEvent>(_ => Read());
            Count = CelebrateRule.MaxStars;
        }

        [UxmlAttribute]
        public int Count
        {
            get => _count;
            set
            {
                _count = CelebrateRule.StarsOf(value);
                for (int i = 0; i < _stars.Count; i++) _stars[i].Lit = i < _count;
            }
        }

        public int Lit
        {
            get
            {
                int n = 0;
                foreach (var s in _stars) if (s.Lit && s.Scale > 0f) n++;
                return n;
            }
        }

        public VisualElement StarAt(int i) => _stars[i];

        public float ScaleOf(int i) => _stars[i].Scale;

        public void Pop(int i, float scale)
        {
            var s = _stars[i];
            s.Scale = Mathf.Max(0f, scale);
            s.style.scale = CelebrateEffect.Layer.Sized(s.Scale, s.Scale);
        }

        private void Read()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            theme.TryColour(GoldToken, out var gold);
            theme.TryColour(EdgeToken, out var edge);
            theme.TryColour(InkToken, out var ink);
            theme.TryNumber(GhostToken, out float ghost);
            theme.TryPixels(StrokeToken, out float stroke);
            bool playful = UiEffects.StyleOf(this) == EffectLibraryDefaults.Balloons;
            foreach (var s in _stars) s.Wear(gold, edge, ink, ghost, stroke, playful);
        }

        internal static void StarPath(Painter2D p, Vector2 c, float outer)
        {
            float inner = outer * 0.48f;
            p.BeginPath();
            for (int k = 0; k < 10; k++)
            {
                float a = (-90f + k * 36f) * Mathf.Deg2Rad, rad = k % 2 == 0 ? outer : inner;
                var v = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rad;
                if (k == 0) p.MoveTo(v);
                else p.LineTo(v);
            }
            p.ClosePath();
        }

        private sealed class Star : VisualElement
        {
            private Color _gold, _edge, _ink;
            private float _ghost, _line;
            private bool _lit, _playful;

            public float Scale = 1f;

            public bool Lit { get => _lit; set { _lit = value; MarkDirtyRepaint(); } }

            public Star()
            {
                pickingMode = PickingMode.Ignore;
                generateVisualContent += Draw;
            }

            public void Wear(Color gold, Color edge, Color ink, float ghost, float line, bool playful)
            {
                (_gold, _edge, _ink, _ghost, _line, _playful) = (gold, edge, ink, ghost, line, playful);
                MarkDirtyRepaint();
            }

            private void Draw(MeshGenerationContext mgc)
            {
                var r = contentRect;
                if (r.width <= 0f || r.height <= 0f) return;
                var p = mgc.painter2D;
                float outer = Mathf.Min(r.width, r.height) * 0.5f;
                var fill = _lit ? _gold : _ink;
                if (!_lit) fill.a *= _ghost;
                StarPath(p, r.center, outer);
                p.fillColor = fill;
                p.Fill();
                if (_line <= 0f) return;
                StarPath(p, r.center, outer);
                var line = _playful || !_lit ? _ink : _edge;
                if (!_lit) line.a *= _ghost;
                p.strokeColor = line;
                p.lineWidth = _line;
                p.lineJoin = LineJoin.Round;
                p.Stroke();
            }
        }
    }
}
