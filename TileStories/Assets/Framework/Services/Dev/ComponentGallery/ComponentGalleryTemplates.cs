// U-CL K4 page templates: the App tab's five page forms on TsScreen.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The App tab's five page templates from kit parts on the page frame.
    // The App tab's Pages templates (1.2.8, AT-13/14): Sheet page (PageView's sheet form), Full page with hero (page form, the picture
    // backdrop, the head, a scroll, the nav bar at the foot), List page (page form, a large head over a list), Form page (paper form,
    // the head, rows of controls, a button stack at the foot) and AR screen (over form on the camera, a dock at the foot). Words are
    // placeholders; every part is the kit's.
    public static class ComponentGalleryTemplates
    {
        private const string Dot = ComponentGalleryMediaControls.Dot;

        public static VisualElement Sheet(Texture2D backdrop)
        {
            var stage = Stage(backdrop, "tpl-sheet");
            var view = new PageView(stage, "tpl-sheet-page", "tpl-sheet-content", true);
            view.Open(null, null, "");
            view.Bar.SetTitle("Animate");
            view.Bar.SetDiscs("m");
            view.HeadRow.Add(new TsSegmented(new[] { "All", "On the wall" }, 0, "auto") { Size = "compact" });
            view.Page.Add(new TsListRow("The earthquake", "the whole wall" + Dot + "0:40") { Picture = backdrop, Trailing = new TsChevron(TsChevron.Right, TsChevron.Secondary) });
            view.Page.Add(new TsListRow("The city rises again", "the wall around it" + Dot + "0:30") { Picture = backdrop, Trailing = new TsChevron(TsChevron.Right, TsChevron.Secondary) });
            return stage;
        }

        public static VisualElement Full(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var screen = new TsScreen(TsScreen.PageForm) { name = "tpl-full", Backdrop = new TsBackdrop(TsBackdrop.Words, backdrop) };
            screen.PageHead.Add(Head("The Ribeira Palace", false, true));
            var body = screen.PageBody;
            var col = new TsPanel("glass") { name = "tpl-full-panel" };
            col.Add(new TsText("About", "eyebrow"));
            col.Add(new TsText("A royal home by the river", "display"));
            col.Add(new TsText("For about 250 years the kings lived here, until the earthquake of 1 November 1755.", "body"));
            col.Add(new TsListRow("Built", "From c. 1500"));
            col.Add(new TsListRow("Lost", "1 November 1755"));
            body.Add(col);
            screen.PageFoot.Add(ComponentGalleryDemoPages.NavBar(0, -1, study));
            return screen;
        }

        public static VisualElement List(Texture2D backdrop)
        {
            var screen = new TsScreen(TsScreen.PageForm) { name = "tpl-list" };
            var head = Head("Explore", false, false);
            head.Form = TsTopBar.Large;
            screen.PageHead.Add(head);
            foreach (var (words, line) in new[] { ("The Ribeira Palace", "Royal home" + Dot + "1500-1755"), ("The Royal Opera", "Opened March 1755"), ("The square", "Today's Praça do Comércio"), ("The river front", "Ships and trade"), ("The earthquake", "1 November 1755") })
                screen.PageBody.Add(new TsListRow(words, line) { Picture = backdrop, Trailing = new TsChevron(TsChevron.Right, TsChevron.Secondary) });
            return screen;
        }

        public static VisualElement Form(Texture2D backdrop)
        {
            var screen = new TsScreen(TsScreen.PaperForm) { name = "tpl-form" };
            screen.PageHead.Add(Head("Your visit", false, false));
            var body = screen.PageBody;
            body.Add(new TsText("Who's exploring", "eyebrow"));
            body.Add(new TsSegmented(new[] { "Expert", "Fun" }, 0, "auto"));
            body.Add(new TsText("How long do you have", "eyebrow"));
            body.Add(new TsSegmented(new[] { "Quick", "Normal", "Deep" }, 1, "auto"));
            body.Add(new TsListRow("Reduce motion", "Calm fades instead of moves", "sliders") { Trailing = new TsSwitch(false) });
            body.Add(new TsListRow("Sound", "", "sound") { Trailing = new TsSwitch(true) });
            var stack = new TsButtonStack { name = "tpl-form-stack" };
            stack.Add(new TsButton("Not now", "outline-bold") { Full = true });
            stack.Add(new TsButton("Save", "main") { Full = true });
            screen.PageFoot.Add(stack);
            return screen;
        }

        public static VisualElement Ar(Texture2D backdrop)
        {
            var stage = Stage(backdrop, "tpl-ar");
            var screen = new TsScreen(TsScreen.OverForm) { name = "tpl-ar-screen" };
            screen.PageHead.Add(Head("The Ribeira Palace", false, true));
            var dock = new TsSheet(true) { name = "tpl-ar-dock", Head = DockHead.FilterRow, BlockCm = _ => 6f };
            dock.FilterRow.Add(new TsSegmented(new[] { "Grid", "Timeline" }, 0, "auto") { Size = "compact" });
            dock.Add(new TsListRow("Lights on at dusk", "0:20" + Dot + "loops") { Picture = backdrop });
            screen.Dock = dock;
            stage.Add(screen);
            dock.Open("demo");
            return stage;
        }

        private static TsTopBar Head(string title, bool back, bool down)
        {
            var bar = new TsTopBar(() => { }, () => { }, () => { }) { name = "tpl-head" };
            bar.SetTitle(title);
            bar.SetEnd(back, down);
            bar.SetDiscs("m");
            return bar;
        }

        // The camera's stand-in: the wall's picture full-bleed under the page
        private static VisualElement Stage(Texture2D backdrop, string name)
        {
            var stage = new VisualElement { name = name };
            stage.AddToClassList(ComponentGalleryDemoPages.Block);
            var pic = new VisualElement();
            pic.AddToClassList("cg-pic");
            if (backdrop != null) pic.style.backgroundImage = backdrop;
            stage.Add(pic);
            return stage;
        }
    }
}
