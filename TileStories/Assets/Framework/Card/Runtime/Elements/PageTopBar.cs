using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // A page's head over the card (the full view's pages: a block, a picture viewer, a term; AP1b prints ap1b_page_R, MD-95): ✕ at the left
    // (back to where the path started, NB-71), the page's name as its title on one line and the app's path under it (PathLineView, NB-79/81:
    // always shown, the whole line opens «Your path history», NB-70), and ‹ at the right (one page back, NB-69; a long press opens the list
    // too). The buttons draw no word: their tooltips are their accessible names. Host-agnostic (R15.2): the callbacks are the host's.
    // Styled by Components.uss (the bar) and Path.uss (the line).
    public sealed class PageTopBar : VisualElement
    {
        public const string RootClass = "ts-page-bar";

        public Button Close { get; }
        public Button Back { get; }
        public VisualElement Head { get; }
        public Label Title { get; }
        public PathLineView Path { get; }

        // The title as read, and the path under it ("Home › Ribeira Palace"; "" with no path)
        public string TitleText => Title.text;
        public string PathText => Path.Text;

        // `onClose` ✕, `onBack` ‹, `onList` the path's list (a tap on the line, a long press on ‹)
        public PageTopBar(Action onClose, Action onBack, Action onList)
        {
            name = "ts-page-bar";
            AddToClassList(RootClass);
            Close = Round("ts-page-close", "close", onClose);
            Func<bool> wasHeld = () => false;
            Back = Round("ts-page-back", "back", () => { if (!wasHeld()) onBack?.Invoke(); });
            wasHeld = LongPress.On(Back, () => onList?.Invoke());

            Head = new VisualElement { name = "ts-page-head" };
            Head.AddToClassList(RootClass + "__head");
            Title = new Label { name = "ts-page-title", pickingMode = PickingMode.Ignore };
            Title.AddToClassList(RootClass + "__title");
            Path = new PathLineView();
            Path.AddToClassList(RootClass + "__path");
            Path.Tapped += () => onList?.Invoke();
            Head.Add(Title);
            Head.Add(Path);
            Add(Close);
            Add(Head);
            Add(Back);
        }

        // The page's name (the title)
        public void SetTitle(string words) => Title.text = words ?? "";

        // The buttons' accessible names (and tooltips)
        public void SetNames(string close, string back)
        {
            Close.tooltip = close ?? "";
            Back.tooltip = back ?? "";
        }

        private Button Round(string id, string icon, Action clicked)
        {
            var button = new Button(() => clicked?.Invoke()) { name = id };
            button.AddToClassList(RootClass + "__button");
            var glyph = new TsIcon(icon) { pickingMode = PickingMode.Ignore };
            glyph.AddToClassList(RootClass + "__glyph");
            button.Add(glyph);
            return button;
        }
    }
}
