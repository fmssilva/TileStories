using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The Guide button's question (U-DC10; DC-22, DC-48, DC-72): a TsBubble over the floating Guide button, else over the bar's lit Guide
    // item -- the guide's signature (gold star, ink name), a warm lead-in, the question as a chip, "Not now". It asks the visit's one slot
    // ("card.ask", the 7.4 pace) each frame, never shows while the guide speaks or the panel is open, once per section of a visit, and
    // folds by itself unanswered (GuideAskOfferRule.FoldSeconds). The chip puts the question in the opened panel's field.
    public sealed class CardAskOfferView
    {
        public const string BubbleName = "card-ask-offer", ChipName = "card-ask-offer-chip", NotNowName = "card-ask-offer-notnow";
        public const string BubbleClass = "ask-offer";

        private AppUnpromptedHost _host;
        private TsBubble _bubble;
        private string _question = "", _pending = "";
        private float _shownAt;

        // The clock of the fold (a test swaps it)
        public Func<float> Clock = () => Time.unscaledTime;

        public TsBubble Bubble => _bubble;
        public string Question => _question;
        // Why it is not drawn this frame ("" drawn or nothing held it back: the tests read it)
        public string Why { get; private set; } = "";
        // Was the section offered in this visit (the slot's memory)
        public bool WasOffered(string section) => _host != null && _host.State.Done.Contains(GuideAskOfferRule.Memory(section));

        // One frame. `state`: the panel's state for the card's place (its asks and the section's name), asked only when the offer may show
        public void Sync(PoiCardSheetView sheet, AppUnpromptedHost host, Func<GuidePanelState> state, string section, bool cardUp, bool speaking, bool panelOpen, bool mini)
        {
            if (!ReferenceEquals(host, _host))
            {
                _host = host;
                Remove();
            }
            if (sheet == null || host == null) { Remove(); return; }
            string why = GuideAskOfferRule.Why(cardUp, speaking, panelOpen, mini, section, _bubble != null ? null : host.State.Done, GuideAskOfferRule.Memory(section));
            if (_bubble != null)
            {
                // - drawn: it gives way to the guide, the panel or the clock (the section may change under it: it folds in seconds)
                bool anchored = Anchor(sheet) != null;
                if (why != "" || !anchored || Clock() - _shownAt >= GuideAskOfferRule.FoldSeconds)
                    Close(UnpromptedOutcome.Ignored);
                else Place(sheet);
                return;
            }
            Why = why != "" ? why : Anchor(sheet) == null ? "no Guide button or item" : host.Why(GuideAskOfferRule.Id).Why;
            if (why != "" || Anchor(sheet) == null || !host.May(GuideAskOfferRule.Id)) return;
            var panel = state();
            Why = panel == null || panel.Asks == null || panel.Asks.Count == 0 ? "no question" : "";
            if (Why != "") return;
            Open(sheet, host, panel, section);
        }

        // The question the visitor tapped waits for the panel's field (PutPending)
        public bool Pending => _pending != "";

        // The panel it asked to open is up: the question into its field
        public void PutPending(GuidePanelView panel)
        {
            if (_pending == "" || panel == null) return;
            panel.PutInField(_pending);
            _pending = "";
        }

        private void Open(PoiCardSheetView sheet, AppUnpromptedHost host, GuidePanelState state, string section)
        {
            host.State.Done.Add(GuideAskOfferRule.Memory(section));
            _question = state.Asks[0];
            string lead = AppWords.Get(GuideAskOfferRule.LeadKey(section));
            _bubble = new TsBubble(lead, "down", AppWords.Get(CardStrings.Keys.MascotCalled)) { name = BubbleName };
            _bubble.AddToClassList(BubbleClass);
            // - DC-150, DC-153: the offer is Live: one turn of the comet on entry, then still
            _bubble.Live = true;
            _bubble.LiveLayer.Mood = GuideMood.Offer;
            _bubble.style.position = Position.Absolute;
            _bubble.style.maxWidth = Length.Percent(80);
            _bubble.Add(new TsChip(_question, "suggestion", false, Taken) { name = ChipName });
            var notNow = new TsButton(AppWords.Get(GuideAskOfferRule.NotNowKey), clicked: () => Close(UnpromptedOutcome.NotNow)) { Act = TsButton.QuietAct, Minor = true, name = NotNowName };
            _bubble.Add(notNow);
            _bubble.style.visibility = Visibility.Hidden;
            sheet.Layer.Add(_bubble);
            _bubble.RegisterCallback<GeometryChangedEvent>(_ => Place(sheet));
            _shownAt = Clock();
            host.Drawing(GuideAskOfferRule.Id, () => _bubble != null && _bubble.panel != null);
            host.Show(GuideAskOfferRule.Id);
            Place(sheet);
        }

        // The Guide button when it floats, else the bar's lit Guide item
        private static VisualElement Anchor(PoiCardSheetView sheet)
        {
            if (sheet.Guide != null && sheet.Guide.IsShown && sheet.Guide.Button.panel != null) return sheet.Guide.Button;
            var guide = sheet.Slots?.Bar?.Guide;
            return guide != null && guide.panel != null && guide.resolvedStyle.display != DisplayStyle.None ? guide : null;
        }

        // Over the anchor: the tail's foot on its top, kept inside the card's layer
        private void Place(PoiCardSheetView sheet)
        {
            var anchor = Anchor(sheet);
            if (_bubble == null || anchor == null || float.IsNaN(anchor.worldBound.width) || anchor.worldBound.width <= 0f) return;
            var layer = sheet.Layer;
            var corner = layer.WorldToLocal(anchor.worldBound.position);
            float gap = KitTheme.Number("--ts-space-2");
            _bubble.style.left = Mathf.Max(gap, corner.x);
            _bubble.style.bottom = Mathf.Max(0f, layer.layout.height - corner.y) + gap;
            _bubble.style.visibility = Visibility.Visible;
        }

        private void Taken()
        {
            _pending = _question;
            Close(UnpromptedOutcome.Taken);
            AppScreens.Router?.Open(GuideActions.Panel);
        }

        private void Close(UnpromptedOutcome outcome)
        {
            Remove();
            _host?.Answer(GuideAskOfferRule.Id, outcome);
        }

        private void Remove()
        {
            _bubble?.RemoveFromHierarchy();
            _bubble = null;
        }
    }
}
