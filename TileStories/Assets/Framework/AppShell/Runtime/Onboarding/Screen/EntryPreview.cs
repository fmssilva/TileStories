using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The look page's live preview: the wall's picture, a marker, a place's card.
    // The Lab's screen/choose.js choosePreview and start.css .chs-pv (round L3g): the camera page's band of the wall (CameraPageView.BandPicture) (16:5 on a portrait phone, 16:6
    // on a tablet, 16:9 beside the title on a landscape screen: its height from its width, ViewRatio), one marker (the page's accent
    public sealed class EntryPreview : VisualElement
    {
        public const string Block = "chs-pv";
        public const float PortraitPhone = 5f / 16f, Wide = 6f / 16f, Landscape = 9f / 16f;

        private readonly TsText _name, _line;

        public TsText Name => _name;
        public TsText Line => _line;

        public EntryPreview(Texture2D picture, string place)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Add(CameraPageView.BandPicture(picture));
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

        public void Fill(string line) => _line.Words = line ?? "";

        public static float Ratio()
        {
            var f = ThemeController.Format != null ? ThemeController.Format.Format : null;
            if (f == null) return PortraitPhone;
            return f.land ? Landscape : f.wide ? Wide : PortraitPhone;
        }
    }
}
