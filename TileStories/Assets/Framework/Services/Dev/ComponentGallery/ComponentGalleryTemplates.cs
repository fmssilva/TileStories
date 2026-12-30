// U-CL K4 page templates (1.2.6, AT-13/14): kit parts on TsScreen.
// Sheet (PageView's sheet form), Full with hero (picture backdrop, head, scroll, nav bar), List (a large head over a list), Form (paper form,
// controls, a button stack) and AR (over form, a dock with its filters open, U-KIT-DOCKHEAD).
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryTemplates
    {
        public const string Block = "cg-demo";
        private const string Dot = ComponentGalleryMediaControls.Dot;

        public static VisualElement Sheet(Texture2D backdrop)
        {
            var stage = Stage(backdrop, "tpl-sheet");
            var view = new PageView(stage, "tpl-sheet-page", "tpl-sheet-content", true);
            view.Open(null, null, "");
            view.Bar.SetTitle("Animate");
            view.HeadRow.Add(new TsSegmented(new[] { "All", "On the wall" }, 0));
            view.Page.Add(new TsListRow("The earthquake", "the whole wall" + Dot + "0:40") { Picture = backdrop, Trailing = TsChevron.Glyph(TsChevron.Right) });
            view.Page.Add(new TsListRow("The city rises again", "the wall around it" + Dot + "0:30") { Picture = backdrop, Trailing = TsChevron.Glyph(TsChevron.Right) });
            return stage;
        }

        public static VisualElement Full(Texture2D backdrop)
        {
            var screen = new TsScreen(TsScreen.PageForm) { name = "tpl-full", Backdrop = new TsBackdrop(TsBackdrop.Words, backdrop) };
            Wear(screen, Head("The Ribeira Palace", false, true));
            var body = screen.PageBody; // the page is the one glass: its content sits on it, no panel on the page's glass
            body.Add(new TsText("About", "eyebrow"));
            body.Add(new TsText("A royal home by the river", "display"));
            body.Add(new TsText("For about 250 years the kings lived here, until the earthquake of 1 November 1755.", "body"));
            body.Add(new TsListRow("Built", "From c. 1500"));
            body.Add(new TsListRow("Lost", "1 November 1755"));
            screen.PageFoot.Add(NavBar(0, -1));
            return screen;
        }

        public static VisualElement List(Texture2D backdrop)
        {
            var screen = new TsScreen(TsScreen.PageForm) { name = "tpl-list" };
            var head = Head("Explore", false, false);
            head.Form = TsTopBar.Large;
            Wear(screen, head);
            foreach (var (words, line) in new[] { ("The Ribeira Palace", "Royal home" + Dot + "1500-1755"), ("The Royal Opera", "Opened March 1755"), ("The square", "Today's Praça do Comércio"), ("The river front", "Ships and trade"), ("The earthquake", "1 November 1755") })
                screen.PageBody.Add(new TsListRow(words, line) { Picture = backdrop, Trailing = TsChevron.Glyph(TsChevron.Right) });
            return screen;
        }

        public static VisualElement Form(Texture2D backdrop)
        {
            var screen = new TsScreen(TsScreen.PaperForm) { name = "tpl-form" };
            Wear(screen, Head("Your visit", false, false));
            var body = screen.PageBody;
            body.Add(new TsText("Who's exploring", "eyebrow"));
            body.Add(new TsSegmented(new[] { "Expert", "Fun" }, 0));
            body.Add(new TsText("How long do you have", "eyebrow"));
            body.Add(new TsSegmented(new[] { "Quick", "Normal", "Deep" }, 1));
            body.Add(new TsListRow("Reduce motion", "Calm fades instead of moves", "sliders") { Trailing = new TsSwitch(false) });
            body.Add(new TsListRow("Sound", "", "sound") { Trailing = new TsSwitch(true) });
            var stack = new TsButtonStack { name = "tpl-form-stack" };
            stack.Add(new TsButton("Not now") { Act = TsButton.SecondaryAct, Full = true });
            stack.Add(new TsButton("Save") { Full = true });
            screen.PageFoot.Add(stack);
            return screen;
        }

        public static VisualElement Ar(Texture2D backdrop)
        {
            var stage = Stage(backdrop, "tpl-ar");
            var screen = new TsScreen(TsScreen.OverForm) { name = "tpl-ar-screen" };
            Wear(screen, Head("The Ribeira Palace", false, true));
            var dock = new TsSheet(true) { name = "tpl-ar-dock", BlockCm = _ => 6f };
            dock.Seat(new TsListRow("Lights on at dusk", "0:20" + Dot + "loops") { Picture = backdrop }, ComponentGallerySheet.MediaLine("tpl-ar"));
            screen.Dock = dock;
            stage.Add(screen);
            dock.Open("demo");
            dock.Panel(ComponentGallerySheet.Filters("tpl-ar"));
            return stage;
        }

        private static void Wear(TsScreen screen, TsTopBar bar)
        {
            screen.PageHead.Add(bar);
        }

        private static TsTopBar Head(string title, bool back, bool down)
        {
            var bar = new TsTopBar(() => { }, () => { }, () => { }) { name = "tpl-head" };
            bar.SetTitle(title);
            bar.SetEnd(back, down);
            return bar;
        }

        private static VisualElement Stage(Texture2D backdrop, string name)
        {
            var stage = new VisualElement { name = name };
            stage.AddToClassList(Block);
            stage.Add(ComponentGalleryHelpers.Wall(backdrop));
            return stage;
        }

        private static readonly (string words, string icon, string group)[] Groups =
            { ("About", "info", "about"), ("Stories", "bookOpen", "stories"), ("Media", "image", "media"), ("Games", "star", "play"), ("Visit", "pin", "visit") };

        internal static VisualElement NavBar(int chosen, int lit)
        {
            var bar = new TsNavBar { name = "demo-navbar" };
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(ComponentGalleryLevel4.CardItems(Groups));
                bar.Highlight(lit);
            });
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen + (chosen >= 0 ? 1 : 0) && chosen >= 0) bar.Choose(chosen + 1); });
            var nav = new VisualElement();
            nav.AddToClassList("cg-navbar");
            nav.AddToClassList(Block + "__nav");
            nav.Add(bar);
            return nav;
        }
    }
}
