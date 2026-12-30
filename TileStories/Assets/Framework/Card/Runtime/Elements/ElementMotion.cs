// The motion driver of a composed row's elements.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ElementMotion
    {
        public const string MovesPictureClass = "ts-el--moves-picture";

        private sealed class Moving
        {
            public VisualElement Root;
            public IReadOnlyList<VisualElement> Pictures;
            public string Effect;
            public string Strength;
            public bool Entered;
            public float Start;
            public float Played;
        }

        public Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;
        public int Count => _moving.Count;
        public VisualElement Mover { get; private set; }

        public string EffectOf(VisualElement root)
        {
            foreach (var m in _moving)
                if (ReferenceEquals(m.Root, root)) return m.Effect ?? "";
            return "";
        }

        private readonly VisualElement _owner;
        private readonly List<Moving> _moving = new();
        private readonly IVisualElementScheduledItem _tick;
        private ScrollView _scroll;
        private float _last = float.NaN;

        public ElementMotion(VisualElement owner)
        {
            _owner = owner;
            _tick = owner.schedule.Execute(Tick).Every(UiMotion.FrameMs);
            _tick.Pause();
            owner.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                _scroll = owner.GetFirstAncestorOfType<ScrollView>();
                Run();
            });
            owner.RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                _tick.Pause();
                _scroll = null;
            });
        }

        public void Bind() => Unbind();

        public void Add(VisualElement root, IReadOnlyList<VisualElement> pictures, string effect, string strength)
        {
            if (root == null || effect == null || effect == ElementOptions.MotionNone) return;
            string kind = ElementMotionRule.KindOf(effect);
            if (kind == "" || !UiMotion.Plays(_owner, kind)) return;
            bool movesPicture = ElementMotionRule.MovesPicture(effect) && pictures != null && pictures.Count > 0;
            if (!ElementMotionRule.Enters(effect) && !movesPicture) return;
            root.EnableInClassList(MovesPictureClass, movesPicture);
            _moving.Add(new Moving { Root = root, Pictures = movesPicture ? pictures : Array.Empty<VisualElement>(), Effect = effect, Strength = strength });
        }

        public void Start()
        {
            _last = float.NaN;
            if (_owner.panel != null)
            {
                _scroll = _owner.GetFirstAncestorOfType<ScrollView>();
                Tick();
            }
            Run();
        }

        public void Unbind()
        {
            foreach (var m in _moving) Rest(m);
            _moving.Clear();
            Mover = null;
            _last = float.NaN;
            _tick.Pause();
        }

        public void Finish()
        {
            float now = Clock();
            foreach (var m in _moving)
            {
                m.Entered = true;
                m.Start = now - ElementMotionRule.RevealDuration - ElementMotionRule.StaggerDelay(ElementMotionRule.MaxStaggerSteps);
            }
            Tick();
        }

        public void Tick()
        {
            if (_moving.Count == 0) return;
            var view = _scroll != null ? _scroll.contentViewport : _owner.panel?.visualTree;
            float height = view?.layout.height ?? float.NaN;
            float now = Clock();
            float step = float.IsNaN(_last) ? 0f : Mathf.Clamp(now - _last, 0f, 0.1f);
            _last = now;

            int entering = 0;
            var movers = new List<(bool, float, float)>(_moving.Count);
            var boxes = new List<Rect>(_moving.Count);
            foreach (var m in _moving)
            {
                var box = view != null && m.Root.parent != null ? m.Root.parent.ChangeCoordinatesTo(view, m.Root.layout) : new Rect(float.NaN, float.NaN, 0f, 0f);
                boxes.Add(box);
                float visible = float.IsNaN(box.height) || box.height <= 0f || float.IsNaN(height) ? 0f
                    : Mathf.Clamp01((Mathf.Min(box.yMax, height) - Mathf.Max(box.yMin, 0f)) / box.height);
                movers.Add((ElementMotionRule.MovesByItself(m.Effect), visible, box.center.y - height * 0.5f));
                if (!ElementMotionRule.Enters(m.Effect)) continue;
                if (!m.Entered && ElementMotionRule.Entered(box.yMin, box.yMax, height))
                {
                    m.Entered = true;
                    m.Start = now + ElementMotionRule.StaggerDelay(entering++);
                }
                float progress = m.Entered ? ElementMotionRule.RevealProgress(now - m.Start) : 0f;
                var (opacity, offset) = ElementMotionRule.EnterPose(m.Effect, m.Strength, progress);
                m.Root.style.opacity = opacity;
                m.Root.style.translate = offset == Vector2.zero ? new StyleTranslate(StyleKeyword.Null) : new Translate(offset.x, offset.y);
            }

            int mover = ElementMotionRule.Mover(movers);
            Mover = mover >= 0 ? _moving[mover].Root : null;
            for (int i = 0; i < _moving.Count; i++)
            {
                var m = _moving[i];
                if (m.Pictures.Count == 0) continue;
                if (m.Effect == ElementOptions.MotionParallax)
                {
                    foreach (var picture in m.Pictures)
                    {
                        float room = RoomOf(picture).y;
                        float offset = ElementMotionRule.ParallaxOffset(boxes[i].center.y, height * 0.5f, m.Strength, room);
                        picture.style.translate = new Translate(0f, offset);
                    }
                    continue;
                }
                if (i != mover) continue;
                m.Played += step;
                foreach (var picture in m.Pictures)
                {
                    if (m.Effect == ElementOptions.MotionSlowZoom)
                    {
                        float scale = ElementMotionRule.ZoomScale(m.Played, m.Strength);
                        picture.style.scale = new Scale(new Vector2(scale, scale));
                    }
                    else picture.style.translate = new Translate(ElementMotionRule.PanOffset(m.Played, m.Strength, RoomOf(picture).x), 0f);
                }
            }
        }

        private void Run()
        {
            if (_owner.panel != null && _moving.Count > 0) _tick.Resume();
            else _tick.Pause();
        }

        private static Vector2 RoomOf(VisualElement picture)
        {
            var frame = picture.parent;
            if (frame == null || float.IsNaN(picture.layout.width) || float.IsNaN(frame.layout.width)) return Vector2.zero;
            return new Vector2(Mathf.Max(0f, (picture.layout.width - frame.layout.width) * 0.5f), Mathf.Max(0f, (picture.layout.height - frame.layout.height) * 0.5f));
        }

        private static void Rest(Moving m)
        {
            m.Root.style.opacity = StyleKeyword.Null;
            m.Root.style.translate = StyleKeyword.Null;
            m.Root.RemoveFromClassList(MovesPictureClass);
            foreach (var picture in m.Pictures)
            {
                picture.style.translate = StyleKeyword.Null;
                picture.style.scale = StyleKeyword.Null;
            }
        }
    }
}
