using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's flow controls in its header (WP-110; the Lab's card/chrome.js topBar: lead close, mid the Screen | Wall toggle, trail down):
    // on the sheet's X row (WP-112: only X · Screen | Wall · chevron), the App tab's Segmented "Screen | Wall" (none chosen at Half, NB-02;
    // Screen at Full) centred on the screen, and the chevron Down (an App tab icon button) at the right, the X's inset from the edge. Shown only while the host runs the card's flow
    // (the app's main screen); it raises the visitor's moves and holds no state (CardFlowRule decides).
    // The app's path (AP1b, NB-89): a row right under the X's line, at the X's inset (PathLineView: «Home» on the root card, «Home › … ›
    // <previous>» on a card reached from another page); off the root ‹ (one page back, a long press: the path's list) stands where Down
    // stood (CardFlowRule.BackShown). The row is part of the head: the top strip reaches its foot.
    public sealed class CardFlowHeader
    {
        public const string Block = "poi-card-flow";
        public const string ToggleName = "poi-card-where", DownName = "poi-card-down", BackName = "poi-card-back", PathName = "poi-card-path";

        public VisualElement Root { get; }
        public TsSegmented Toggle { get; }
        public TsIconButton Down { get; }
        public TsIconButton Back { get; }
        public PathLineView Path { get; }

        public event Action<CardFlowRule.Move> Moved;
        // ‹ pressed (one page back), the path's list asked (the path row tapped, ‹ held)
        public event Action BackPressed, ListAsked;

        private readonly VisualElement _close, _sheet;
        private CardFlowRule.Place _place = CardFlowRule.Place.Closed;
        private bool _on;

        public CardFlowHeader(VisualElement sheet, VisualElement close)
        {
            _close = close;
            _sheet = sheet;
            Root = new VisualElement { name = Block, pickingMode = PickingMode.Ignore };
            Root.AddToClassList(Block);
            Toggle = new TsSegmented(new[] { "Screen", "Wall" }, CardFlowRule.NoSegment, "thumb") { name = ToggleName };
            Toggle.AddToClassList(Block + "__where");
            Toggle.Picked += i => Moved?.Invoke(i == CardFlowRule.WallSegment ? CardFlowRule.Move.Wall : CardFlowRule.Move.Screen);
            Root.Add(Toggle);
            Down = new TsIconButton("down", "glass", "s", () => Moved?.Invoke(CardFlowRule.Move.Down)) { name = DownName };
            Down.AddToClassList(Block + "__down");
            Root.Add(Down);
            Func<bool> wasHeld = () => false;
            Back = new TsIconButton("back", "glass", "s", () => { if (!wasHeld()) BackPressed?.Invoke(); }) { name = BackName };
            Back.AddToClassList(Block + "__down");
            wasHeld = LongPress.On(Back, () => ListAsked?.Invoke());
            Root.Add(Back);
            sheet.Add(Root);
            Path = new PathLineView { name = PathName };
            Path.AddToClassList(Block + "__path");
            Path.Tapped += () => ListAsked?.Invoke();
            // - the path changed (a page visited, the list closed): ‹ or Down again
            Path.Drawn += () => { if (_on) Show(true, _place); };
            sheet.Add(Path);
            close.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            sheet.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            Show(false, CardFlowRule.Place.Closed);
        }

        public bool Shown => Root.style.display == DisplayStyle.Flex;
        // The path row shows (Half, Full, with a path)
        public bool PathShown => Shown && Path.style.display == DisplayStyle.Flex;

        // What the header shows in `place` (off: nothing, the sheet's own header as before)
        public void Show(bool on, CardFlowRule.Place place)
        {
            _on = on;
            _place = place;
            bool shown = on && CardFlowRule.ToggleShown(place);
            Root.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            Path.visible = shown;
            if (!shown) return;
            Toggle.Choose(CardFlowRule.ToggleChosen(place));
            bool root = Path.Pages <= 1;
            Down.style.display = CardFlowRule.DownShown(place, root) ? DisplayStyle.Flex : DisplayStyle.None;
            Back.style.display = CardFlowRule.BackShown(place, root) ? DisplayStyle.Flex : DisplayStyle.None;
            Root.BringToFront();
            Path.BringToFront();
            Lay();
        }

        // The words of the two places (the card's language), the chevrons' names for a screen reader; the path's words again
        public void Words(string screen, string wall, string down)
        {
            SetWords(0, screen);
            SetWords(1, wall);
            Down.tooltip = down ?? "";
            Back.tooltip = AppWords.Get("path_back");
            Path.Refresh();
        }

        private void SetWords(int i, string words)
        {
            if (string.IsNullOrEmpty(words) || i >= Toggle.Items.Count) return;
            var label = Toggle.Items[i].Q<Label>("words");
            if (label != null) label.text = words;
            Toggle.Items[i].tooltip = words;
        }

        // The row on the X's line, symmetric on the sheet (the X's inset at both ends): the toggle centred on the screen, Down at its right end;
        // the path row right under it at the same insets
        private void Lay()
        {
            var c = _close.layout;
            float width = _sheet.layout.width;
            if (float.IsNaN(c.width) || float.IsNaN(width) || c.width <= 0f) return;
            Root.style.top = c.yMin;
            Root.style.height = c.height;
            Root.style.left = c.xMin;
            Root.style.width = Mathf.Max(0f, width - 2f * c.xMin);
            Path.style.top = c.yMax;
            Path.style.left = c.xMin;
            Path.style.maxWidth = Mathf.Max(0f, width - 2f * c.xMin);
        }
    }
}
