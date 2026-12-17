// U-CL VOL (AT-240), dev only: the decided V8 page's demo frame (design_examples/glass_panels/v8_mock/mock.html r=3, scrDemo) built
// from kit parts only over the page's own wall photo: a glass panel with a panel on it, the disc row with the lit CTA, the main,
// secondary and back buttons; 390 x 540 pt at the top of the phone, every look value the theme's.
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryV8Page
    {
        public const float Width = 390f, Height = 540f, WallHeight = 1180f;
        private const string Dot = " · ";

        private static Texture2D _wall;

        public static Texture2D Wall()
        {
            if (_wall != null) return _wall;
            string file = Path.Combine(Application.dataPath, "..", "..", "proj_guides", "design_examples", "glass_panels", "v8_mock", "wall.jpg");
            if (!File.Exists(file)) return null;
            _wall = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = "v8-wall" };
            _wall.LoadImage(File.ReadAllBytes(file));
            return _wall;
        }

        public static VisualElement Build(Texture2D fallback)
        {
            var wall = Wall() ?? fallback;
            var phone = Box("v8-phone", 0f, 0f, Width, Height);
            phone.style.overflow = Overflow.Hidden;
            phone.Add(Photo(wall, Width, Height, 0.36f, 0.46f, WallHeight));

            var top = new TsPanel("glass") { name = "v8-panel" };
            Place(top, 16f, 24f, Width - 32f, 296f);
            top.style.paddingLeft = top.style.paddingRight = top.style.paddingTop = top.style.paddingBottom = 18f;
            var chevron = new TsChevron(TsChevron.Down, TsChevron.Primary) { name = "v8-chevron" };
            chevron.style.position = Position.Absolute;
            chevron.style.right = 12f;
            chevron.style.top = 12f;
            top.Add(new TsText("Panel" + Dot + "1662" + Dot + "A print", "eyebrow"));
            var title = new TsText("The royal procession crosses the square", "title") { name = "v8-title" };
            title.style.marginRight = 44f;
            title.style.marginTop = 6f;
            title.style.marginBottom = 8f;
            top.Add(title);
            top.Add(new TsText("The twin-tower church closes the square on the left.", "body"));
            var nested = new TsPanel("raised") { Nested = true, name = "v8-nested" };
            nested.style.marginTop = 18f;
            nested.Add(new TsListRow("Lights on at dusk", "Panel on a panel" + Dot + "0:20") { Bare = true, Picture = wall, Trailing = new TsIconButton("animate", "glass", "m") { name = "v8-nested-disc" } });
            top.Add(nested);
            top.Add(chevron);
            phone.Add(top);

            var row = new TsPanel("glass") { name = "v8-row" };
            Place(row, 16f, 342f, Width - 32f, 96f);
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceAround;
            row.style.alignItems = Align.Center;
            foreach (var (glyph, words, cta) in new[] { ("eye", "See through", false), ("compose", "Compose", false), ("map", "On the wall", true), ("expand", "Full", false) })
                row.Add(new TsIconButton(glyph, "glass", "m") { Label = words, Cta = cta, name = "v8-key-" + glyph });
            phone.Add(row);

            var foot = Box("v8-foot", 16f, 466f, Width - 32f, 48f);
            foot.style.flexDirection = FlexDirection.Row;
            foot.style.alignItems = Align.Center;
            var open = new TsButton("Open the story", "main") { name = "v8-main" };
            var save = new TsButton("Save", "tonal") { name = "v8-secondary" };
            save.style.marginLeft = 10f;
            var back = new TsIconButton("back", "glass", "m") { name = "v8-back" };
            back.style.marginLeft = StyleKeyword.Auto;
            foot.Add(open);
            foot.Add(save);
            foot.Add(back);
            phone.Add(foot);
            return phone;
        }

        private static VisualElement Box(string name, float x, float y, float w, float h)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            Place(e, x, y, w, h);
            return e;
        }

        private static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = w;
            e.style.height = h;
        }

        private static VisualElement Photo(Texture2D wall, float boxW, float boxH, float px, float py, float height)
        {
            float width = wall != null ? height * wall.width / wall.height : boxW;
            var photo = Box("v8-wall", (boxW - width) * px, (boxH - height) * py, width, height);
            if (wall != null) photo.style.backgroundImage = wall;
            return photo;
        }
    }
}
