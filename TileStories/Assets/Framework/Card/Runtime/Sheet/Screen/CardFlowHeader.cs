// The card's one head: the kit Top bar, full width (U-CL-CARD-2).
// ✕, the title or the path, the menu, the other place's disc and ⌄ or ‹ all inside it; its own band (TsTopBar's curve) behind them.
// Shown whenever the sheet is; the flow's parts (disc, ⌄ / ‹, the path capsule at Half) only while the host runs the card's flow.
using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardFlowHeader
    {
        public const string Block = "poi-card-flow";
        public const string ShownClass = "poi-card--flow-head";
        public const string CloseName = "poi-card-close", WhereName = "poi-card-where", DownName = "poi-card-down", BackName = "poi-card-back",
            PathName = "poi-card-path";

        public TsTopBar Bar { get; }
        public VisualElement Root => Bar;
        public TsIconButton Close => Bar.Close;
        public TsIconButton Where => Bar.Where;
        public TsIconButton Down => Bar.Down;
        public TsIconButton Back => Bar.Back;
        public PathLineView Path => Bar.Path;
        public Label Title => Bar.Title;

        public event Action<CardFlowRule.Move> Moved;
        public event Action BackPressed, ListAsked;
        public Func<bool> WhereIntercept { get; set; }

        private CardFlowRule.Place _place = CardFlowRule.Place.Closed;
        private bool _on;

        public CardFlowHeader(VisualElement sheet, Action close)
        {
            Bar = new TsTopBar(close, () => BackPressed?.Invoke(), () => ListAsked?.Invoke(),
                () => { Where.Blur(); if (WhereIntercept?.Invoke() != true) Moved?.Invoke(CardFlowRule.Move.Wall); },
                () => Moved?.Invoke(CardFlowRule.Move.Down)) { name = Block };
            Bar.AddToClassList(Block);
            Close.name = CloseName;
            Where.name = WhereName;
            Down.name = DownName;
            Back.name = BackName;
            Path.name = PathName;
            TsTopBar.HostOn(sheet);
            sheet.AddToClassList(ShownClass);
            sheet.Add(Bar);
            Path.Drawn += () => { if (_on) Show(true, _place); };
            Show(false, CardFlowRule.Place.Closed);
        }

        public bool Shown => _on && CardFlowRule.WhereShown(_place);
        public bool PathShown => Shown && Path.Shown;

        public void Show(bool on, CardFlowRule.Place place)
        {
            _on = on;
            _place = place;
            bool flow = Shown;
            Where.style.display = flow ? DisplayStyle.Flex : DisplayStyle.None;
            bool half = flow && place == CardFlowRule.Place.Half;
            Bar.ShowTitle(!half);
            Bar.PathOnPicture = half;
            bool root = Path.Pages <= 1;
            Bar.SetEnd(flow && CardFlowRule.BackShown(place, root), flow && CardFlowRule.DownShown(place, root));
            Bar.BringToFront();
        }

        public void SetTitle(string words) => Bar.SetTitle(words);
        public void TitleIn(bool on) => Bar.TitleIn = on;

        public void Words(string wall, string down)
        {
            Where.Label = wall ?? "";
            Down.Label = down ?? "";
            Back.Label = AppWords.Get("path_back");
            Path.Refresh();
        }
    }
}
