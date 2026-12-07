using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide capsule: the guide's face in a ring that is the tour's progress; a tap pauses or resumes.
    // The guide capsule (the Lab's guide/capsule.js; App > 1.3.4 The guide capsule): Azu's face (the still), the progress ring around it
    // (steps reached over steps, painted with Painter2D in the accent), and a play glyph over the face while the guide is paused. Passive:
    // it holds no tour state; the Mini's guide face sets Progress and Paused each tick and hears the tap.
    public sealed class GuideCapsule : Button
    {
        public const string Block = "guide-capsule";

        private readonly VisualElement _face = new() { name = "face", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _ring = new() { name = "ring", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _glyph = new() { name = "paused", pickingMode = PickingMode.Ignore, Key = "play" };
        private float _progress;

        public GuideCapsule()
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            _face.AddToClassList(Block + "__face");
            _ring.AddToClassList(Block + "__ring");
            _ring.generateVisualContent += Draw;
            _glyph.AddToClassList(Block + "__paused");
            Add(_face);
            Add(_ring);
            Add(_glyph);
            Paused = false;
        }

        public float Progress
        {
            get => _progress;
            set
            {
                float v = Mathf.Clamp01(value);
                if (Mathf.Approximately(v, _progress)) return;
                _progress = v;
                _ring.MarkDirtyRepaint();
            }
        }

        public bool Paused
        {
            get => ClassListContains(Block + "--paused");
            set
            {
                EnableInClassList(Block + "--paused", value);
                _glyph.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = _ring.contentRect;
            if (r.width <= 0f) return;
            float width = 3f, radius = Mathf.Min(r.width, r.height) / 2f - width / 2f;
            var c = r.center;
            var p = mgc.painter2D;
            var color = _ring.resolvedStyle.color;
            p.lineWidth = width;
            p.lineCap = LineCap.Round;
            var track = color;
            track.a *= 0.28f;
            p.strokeColor = track;
            p.BeginPath();
            p.Arc(c, radius, 0f, 360f);
            p.Stroke();
            if (_progress <= 0f) return;
            p.strokeColor = color;
            p.BeginPath();
            p.Arc(c, radius, -90f, -90f + 360f * _progress);
            p.Stroke();
        }
    }
}
