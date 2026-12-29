// NavTint: paints a part in a family's colour token, again on a mode change.
// The token is read from the theme the part sits under; icons take it as their ink.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class NavTint
    {
        private enum Paint { Icon, Fill, Ink }

        private readonly VisualElement _root;
        private readonly List<(VisualElement Target, string Token, Paint How)> _parts = new();

        public NavTint(VisualElement root)
        {
            _root = root;
            root.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Apply; ThemeController.ModeChanged += Apply; Apply(); });
            root.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Apply);
            if (root.panel != null) ThemeController.ModeChanged += Apply;
            root.RegisterCallback<GeometryChangedEvent>(_ => Apply());
        }

        public void Clear() => _parts.Clear();

        public void Icon(VisualElement icon, string token)
        {
            _parts.RemoveAll(part => part.Target == icon);
            _parts.Add((icon, token, Paint.Icon));
            Apply();
        }

        public void Fill(VisualElement element, string token)
        {
            _parts.Add((element, token, Paint.Fill));
            Apply();
        }

        public void Ink(VisualElement text, string token)
        {
            _parts.Add((text, token, Paint.Ink));
            Apply();
        }

        public void Apply()
        {
            foreach (var (target, token, how) in _parts)
            {
                bool resolved = CardTokenColours.TryResolve(_root, token, out Color colour);
                var paint = resolved ? new StyleColor(colour) : new StyleColor(StyleKeyword.Null);
                if (how == Paint.Icon) { if (CardIconKeys.GlyphOf(target) is { } glyph) glyph.Ink = token; }
                else if (how == Paint.Ink) target.style.color = paint;
                else target.style.backgroundColor = paint;
            }
        }
    }
}
