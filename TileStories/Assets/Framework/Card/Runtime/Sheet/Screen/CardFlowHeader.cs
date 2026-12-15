using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's head on the X's line (WP-110, CA-01 as changed by NB-69 and MD-284; mockup ap1_card_root/link, ap1c_half_A_*): the ONE
    // page head (PageTopBar) beside the sheet's own X -- the card's name as its title at Full only (AP1c A: the hero says it at Half), the
    // app's path from the 3rd page on (NB-95; a glass capsule over the hero at Half, plain text under the title at Full, NB-97), ONE raised
    // disc to the other place (MD-284: on the screen it puts the card on the wall), and ⌄ at the path's root or ‹ off it (one page back; a
    // long press: the path's list). Half reaches Full by the sheet's own drag (the old Screen | Wall toggle is gone). Shown only while the
    // host runs the card's flow (the app's main screen); it raises the visitor's moves and holds no state (CardFlowRule decides).
    public sealed class CardFlowHeader
    {
        public const string Block = "poi-card-flow";
        // On the sheet while the head shows: the card's name is the head's title, so the sheet's own slim bar title stays out (one title)
        public const string ShownClass = "poi-card--flow-head";
        public const string WhereName = "poi-card-where", DownName = "poi-card-down", BackName = "poi-card-back", PathName = "poi-card-path";

        // The head (the row right of the X), its parts
        public PageTopBar Bar { get; }
        public VisualElement Root => Bar;
        public TsIconButton Where => Bar.Where;
        public TsIconButton Down => Bar.Down;
        public TsIconButton Back => Bar.Back;
        public PathLineView Path => Bar.Path;
        public Label Title => Bar.Title;

        public event Action<CardFlowRule.Move> Moved;
        // ‹ pressed (one page back), the path's list asked (the path tapped, ‹ held)
        public event Action BackPressed, ListAsked;
        // The head's say before the disc moves the card: true = a page over the card took it (its own Screen || Wall), no move; the disc left raised after a tap (the focus ring is the keyboard's, no decision shows it on the head)
        public Func<bool> WhereIntercept { get; set; }

        private readonly VisualElement _close, _sheet;
        private CardFlowRule.Place _place = CardFlowRule.Place.Closed;
        private bool _on;

        public CardFlowHeader(VisualElement sheet, VisualElement close)
        {
            _close = close;
            _sheet = sheet;
            Bar = new PageTopBar(null, () => BackPressed?.Invoke(), () => ListAsked?.Invoke(),
                () => { Where.Blur(); if (WhereIntercept?.Invoke() != true) Moved?.Invoke(CardFlowRule.Move.Wall); },
                () => Moved?.Invoke(CardFlowRule.Move.Down)) { name = Block };
            Bar.AddToClassList(Block);
            Where.name = WhereName;
            Down.name = DownName;
            Back.name = BackName;
            Path.name = PathName;
            sheet.Add(Bar);
            // - the path changed (a page visited, the list closed): ‹ or Down again
            Path.Drawn += () => { if (_on) Show(true, _place); };
            close.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            sheet.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            Show(false, CardFlowRule.Place.Closed);
        }

        public bool Shown => Bar.style.display == DisplayStyle.Flex;
        // The path shows in the head (Half, Full, from the 3rd page on)
        public bool PathShown => Shown && Path.Shown;

        // What the head shows in `place` (off: nothing, the sheet's own header as before)
        public void Show(bool on, CardFlowRule.Place place)
        {
            _on = on;
            _place = place;
            bool shown = on && CardFlowRule.WhereShown(place);
            Bar.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            _sheet.EnableInClassList(ShownClass, shown);
            if (!shown) return;
            bool full = place == CardFlowRule.Place.Full;
            Bar.SetLook(full, !full);
            bool root = Path.Pages <= 1;
            Bar.SetEnd(CardFlowRule.BackShown(place, root), CardFlowRule.DownShown(place, root));
            Bar.BringToFront();
            Lay();
        }

        // The card's name (the title at Full)
        public void SetTitle(string words) => Bar.SetTitle(words);
        public void TitleIn(bool on) => Bar.TitleIn = on;

        // The buttons' names for a screen reader (the card's language): the other place, ⌄, ‹; the path's words again
        public void Words(string wall, string down)
        {
            Where.tooltip = wall ?? "";
            Down.tooltip = down ?? "";
            Back.tooltip = AppWords.Get("path_back");
            Path.Refresh();
        }

        // The head on the X's line: from the X's right edge to the X's inset from the sheet's right side, centred on the X
        private void Lay()
        {
            var c = _close.layout;
            float width = _sheet.layout.width;
            if (float.IsNaN(c.width) || float.IsNaN(width) || c.width <= 0f) return;
            float height = Bar.resolvedStyle.height;
            if (float.IsNaN(height) || height <= 0f) height = c.height;
            Bar.style.top = c.center.y - height * 0.5f;
            Bar.style.left = c.xMax;
            Bar.style.width = Mathf.Max(0f, width - c.xMax - c.xMin);
        }
    }
}
