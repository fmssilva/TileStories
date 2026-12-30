using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The look page's live preview: the wall's picture, a marker, a place's card.
    // The Lab's screen/choose.js choosePreview and start.css .chs-pv (round L3g): the picture as a band (16:5 on a portrait phone, 16:6
    // on a tablet, 16:9 beside the title on a landscape screen: its height from its width, ViewRatio), one marker (the page's accent
    // disc), and a card at its foot-right (the place's name, onb_sample_l; the line left out on a landscape phone). Everything on the
    // theme's tokens, so a style, a mode or a text size picked on the page redraws it at once. Playful: outlined, the card tilted.
    public sealed class EntryPreview : VisualElement
    {
        public const string Block = "chs-pv";
        // The band's height for its width, per format (the Lab's aspect-ratio rules)
        public const float PortraitPhone = 5f / 16f, Wide = 6f / 16f, Landscape = 9f / 16f;

        private readonly TsText _name, _line;

        public TsText Name => _name;
        public TsText Line => _line;

        public EntryPreview(Texture2D picture, string place)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            var pic = Part(this, "__pic");
            if (picture != null) pic.style.backgroundImage = new StyleBackground(picture);
            // the marker: the kit's Point marker as it is; the place's card: the kit's Panel as it is (the one glass)
            var mark = new TsPointMarker(1) { pickingMode = PickingMode.Ignore };
            mark.AddToClassList(Block + "__mk");
            Add(mark);
            var card = new TsPanel { pickingMode = PickingMode.Ignore };
            card.AddToClassList(Block + "__card");
            Add(card);
            _name = new TsText(place ?? "", "body");
            _name.AddToClassList(Block + "__t");
            card.Add(_name);
            _line = new TsText("", "caption");
            _line.AddToClassList(Block + "__l");
            card.Add(_line);
            card.EnableInClassList(Block + "__card--none", string.IsNullOrEmpty(place));
            RegisterCallback<GeometryChangedEvent>(e => style.height = e.newRect.width * Ratio());
        }

        private static VisualElement Part(VisualElement parent, string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            parent.Add(e);
            return e;
        }

        // The card's line in the visitor's language
        public void Fill(string line) => _line.Words = line ?? "";

        // The band's shape now: by the screen's format
        public static float Ratio()
        {
            var f = ThemeController.Format != null ? ThemeController.Format.Format : null;
            if (f == null) return PortraitPhone;
            return f.land ? Landscape : f.wide ? Wide : PortraitPhone;
        }
    }
}
