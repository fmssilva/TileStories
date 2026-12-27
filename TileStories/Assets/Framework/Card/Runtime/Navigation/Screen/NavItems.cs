// The navigation elements' items: tab, chip, block count and token paint.
// A tab or chip is the kit's pressable (press, sound, vibration); the current one is marked twice (a mark AND bolder words).
// NavTint paints parts in a family's colour token, read from the theme the element sits under, again on a mode change.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class NavTab
    {
        public const string CurrentClass = "nav-tabs__tab--current";

        public readonly int Index;
        public readonly Button Button;
        public readonly VisualElement Icon;
        public readonly Label Label;
        public readonly Label Count;
        public readonly VisualElement Underline;

        private NavTab(int index, Button button, VisualElement icon, Label label, Label count, VisualElement underline)
        {
            Index = index;
            Button = button;
            Icon = icon;
            Label = label;
            Count = count;
            Underline = underline;
        }

        public static NavTab Create(string namePrefix, int index, bool withIcon, Action clicked)
        {
            var button = new TsPressable("nav-tabs__tab", clicked) { name = namePrefix + index };
            button.AddToClassList("nav-tabs__tab");
            VisualElement icon = null;
            if (withIcon)
            {
                button.AddToClassList("nav-tabs__tab--icon");
                icon = CardIconKeys.Slot();
                icon.AddToClassList("nav-tabs__icon");
                button.Add(icon);
            }
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList("nav-tabs__words");
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("nav-tabs__label");
            var count = NavCount.Create();
            words.Add(label);
            words.Add(count);
            var underline = new VisualElement { pickingMode = PickingMode.Ignore };
            underline.AddToClassList("nav-tabs__underline");
            button.Add(words);
            button.Add(underline);
            return new NavTab(index, button, icon, label, count, underline);
        }
    }

    public sealed class NavChip
    {
        public const string CurrentClass = "nav-chip--current";

        public readonly int Index;
        public readonly Button Button;
        public readonly VisualElement Dot;
        public readonly Label Label;
        public readonly Label Count;
        public CardNavModel.Kind Kind { get; set; }

        private NavChip(int index, Button button, VisualElement dot, Label label, Label count)
        {
            Index = index;
            Button = button;
            Dot = dot;
            Label = label;
            Count = count;
        }

        public static NavChip Create(string namePrefix, int index, Action clicked)
        {
            var button = new TsPressable("nav-chip", clicked) { name = namePrefix + index };
            button.AddToClassList("nav-chip");
            var pill = new VisualElement { pickingMode = PickingMode.Ignore };
            pill.AddToClassList("nav-chip__pill");
            var dot = new TsStatusDot("family");
            dot.AddToClassList("nav-chip__dot");
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("nav-chip__label");
            var count = NavCount.Create();
            pill.Add(dot);
            pill.Add(label);
            pill.Add(count);
            button.Add(pill);
            return new NavChip(index, button, dot, label, count);
        }
    }

    public static class NavCount
    {
        public static Label Create()
        {
            var count = new Label { pickingMode = PickingMode.Ignore };
            count.AddToClassList("nav-item__count");
            return count;
        }

        public static void Set(Label count, bool shown, int n)
        {
            count.text = shown ? n.ToString() : "";
            count.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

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
