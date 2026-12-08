using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's flow controls in its header (WP-110; the Lab's card/chrome.js topBar: lead close, mid the Screen | Wall toggle, trail down):
    // between the sheet's X (left) and its settings (right), the App tab's Segmented "Screen | Wall" (none chosen at Half, NB-02; Screen at
    // Full) centred on the screen, and the chevron Down (an App tab icon button) at the right. Shown only while the host runs the card's flow
    // (the app's main screen); it raises the visitor's moves and holds no state (CardFlowRule decides).
    public sealed class CardFlowHeader
    {
        public const string Block = "poi-card-flow";
        public const string ToggleName = "poi-card-where", DownName = "poi-card-down";

        public VisualElement Root { get; }
        public TsSegmented Toggle { get; }
        public TsIconButton Down { get; }

        public event Action<CardFlowRule.Move> Moved;

        private readonly VisualElement _close, _settings;

        public CardFlowHeader(VisualElement sheet, VisualElement close, VisualElement settings)
        {
            _close = close;
            _settings = settings;
            Root = new VisualElement { name = Block, pickingMode = PickingMode.Ignore };
            Root.AddToClassList(Block);
            Toggle = new TsSegmented(new[] { "Screen", "Wall" }, CardFlowRule.NoSegment, "thumb") { name = ToggleName };
            Toggle.AddToClassList(Block + "__where");
            Toggle.Picked += i => Moved?.Invoke(i == CardFlowRule.WallSegment ? CardFlowRule.Move.Wall : CardFlowRule.Move.Screen);
            Root.Add(Toggle);
            Down = new TsIconButton("down", "glass", "s", () => Moved?.Invoke(CardFlowRule.Move.Down)) { name = DownName };
            Down.AddToClassList(Block + "__down");
            Root.Add(Down);
            sheet.Add(Root);
            close.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            settings.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            sheet.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            Show(false, CardFlowRule.Place.Closed);
        }

        public bool Shown => Root.style.display == DisplayStyle.Flex;

        // What the header shows in `place` (off: nothing, the sheet's own header as before)
        public void Show(bool on, CardFlowRule.Place place)
        {
            bool shown = on && CardFlowRule.ToggleShown(place);
            Root.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown) return;
            Toggle.Choose(CardFlowRule.ToggleChosen(place));
            Down.style.display = CardFlowRule.DownShown(place) ? DisplayStyle.Flex : DisplayStyle.None;
            Root.BringToFront();
            Lay();
        }

        // The words of the two places (the card's language) and the chevron's name for a screen reader
        public void Words(string screen, string wall, string down)
        {
            SetWords(0, screen);
            SetWords(1, wall);
            Down.tooltip = down ?? "";
        }

        private void SetWords(int i, string words)
        {
            if (string.IsNullOrEmpty(words) || i >= Toggle.Items.Count) return;
            var label = Toggle.Items[i].Q<Label>("words");
            if (label != null) label.text = words;
            Toggle.Items[i].tooltip = words;
        }

        // The row on the X's line, from the X's right to the settings' left; the toggle centred on the screen, Down at the row's right
        private void Lay()
        {
            var c = _close.layout;
            var s = _settings.layout;
            if (float.IsNaN(c.width) || float.IsNaN(s.width) || c.width <= 0f) return;
            float gap = 8f;
            bool settings = _settings.resolvedStyle.display != DisplayStyle.None && s.width > 0f;
            float right = settings ? s.xMin - gap : s.xMax;
            Root.style.top = c.yMin;
            Root.style.height = c.height;
            Root.style.left = c.xMax + gap;
            Root.style.width = Mathf.Max(0f, right - (c.xMax + gap));
        }
    }
}
