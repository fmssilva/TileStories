using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // The guide's panel in its three places (U-DC8; DC-19, DC-20, DC-45), composed here because it joins the card and the guide (neither
    // names the other):
    //   - on the card, right after the hero (the sheet's hero piece; 4.3 > The guide on a card: over the hero's foot | after the hero |
    //     hidden), while the card stands at Half or Full in the card's flow;
    //   - floating, while the guide's panel (overlay "menu") is open over the card at Half or Full: it grows from the button that opened it
    //     (the floating Guide, the bar's Guide item) over the card's foot, the card staying where it was (DC-20, DC-43, DC-44);
    //   - over the Mini (or the main bar): the main chrome's panel, the same overlay off the card (DC-45).
    // Each frame the host reads the tour, the card's view and guide.json's Ask settings into one GuidePanelState per panel.
    public sealed class GuidePanelHost
    {
        private static readonly Vector2 ButtonPivot = new Vector2(0.12f, 1f);

        private readonly System.Func<PoiCardHost> _card;
        private readonly System.Func<ActionRegistry> _actions;
        private GuidePanelView _floating;
        private (string Place, string Lang, string Audience, int Minutes) _minutes;

        public GuidePanelHost(GuidePanelView main, System.Func<PoiCardHost> card, System.Func<ActionRegistry> actions)
        {
            Main = main;
            _card = card;
            _actions = actions;
            Wire(main);
            OnCard = new GuidePanelView(GuidePanelPlace.Card);
            Wire(OnCard);
        }

        // The panel over the Mini or the main bar (the main chrome's), the card's own, and the one floating over the card while open
        public GuidePanelView Main { get; }
        public GuidePanelView OnCard { get; }
        public GuidePanelView Floating => _floating;

        private static WallSession Wall => AppLaunchHost.Wall;
        private static AskSettings Ask => Wall?.Config?.guide?.ask ?? new AskSettings();
        private static GuideTourHost Tour => Wall != null ? GuideTourHost.Of(Wall) : null;

        // Whether the card stands on the screen in the card's flow (Half or Full)
        public bool CardUp
        {
            get
            {
                var card = _card();
                return card != null && card.FlowOn && (card.FlowPlace == CardFlowRule.Place.Half || card.FlowPlace == CardFlowRule.Place.Full);
            }
        }

        // One frame: the card's panel after its hero, the floating one while the overlay is open over the card, the main one's state
        public void Tick(bool panelOpen, bool mainShown)
        {
            var card = _card();
            var sheet = card?.Sheet;
            if (sheet != null)
            {
                string where = Ask.card_panel ?? AskOptions.OverHero;
                bool on = CardUp && where != AskOptions.Hidden && card.ShownPoiId != null;
                sheet.SetHeroPiece(on ? OnCard : null, OnCard.Head, OnCard.FocusAsk, where == AskOptions.OverHero);
                if (on) OnCard.Show(StateFor(card.ShownPoiId, true));
            }
            SyncFloating(panelOpen && CardUp, sheet);
            if (mainShown) Main.Show(StateFor(card != null && card.ShownPoiId != null ? card.ShownPoiId : null, false));
        }

        private void SyncFloating(bool shown, PoiCardSheetView sheet)
        {
            if (!shown)
            {
                if (_floating == null) return;
                var leaving = _floating;
                _floating = null;
                leaving.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
                if (leaving.panel == null) return;
                UiEffects.Leave(leaving, EffectRoles.EnterPanel, pivot: ButtonPivot, done: () =>
                {
                    UiEffects.Driver.Forget(leaving);
                    leaving.RemoveFromHierarchy();
                });
                return;
            }
            if (_floating == null)
            {
                _floating = new GuidePanelView(GuidePanelPlace.Floating);
                Wire(_floating);
                sheet.Layer.Add(_floating);
                // - DC-20, DC-43: it grows from the button at the card's bottom left (the style's panel-enter role; Reduce motion: a fade)
                UiEffects.Enter(_floating, EffectRoles.EnterPanel, pivot: ButtonPivot);
            }
            // - low over the card's foot: over the bar where it stands, else over the floating button's place
            float foot = sheet.BottomArea.resolvedStyle.display != DisplayStyle.None && !float.IsNaN(sheet.BottomArea.worldBound.yMin) && sheet.BottomArea.worldBound.height > 0f
                ? Mathf.Max(0f, sheet.Layer.worldBound.yMax - sheet.BottomArea.worldBound.yMin) : 0f;
            _floating.style.bottom = foot;
            _floating.Show(StateFor(_card().ShownPoiId, true));
        }

        private void Wire(GuidePanelView view)
        {
            view.HeadTapped += () => OnHead(view);
            view.Closed += () => AppScreens.Router?.Close(GuideActions.Panel);
            view.RowTapped += key => _actions()?.Run(key, new ActionContext { Host = "main", From = "the guide's panel" });
            // - the Ask (M15) takes the question; until then the field only empties (Q4: no stand-in answer, no study event)
            view.Asked += _ => { };
        }

        // The head: pause or resume the visit it is telling, else start this place's visit (the guide on this place: its tour, on the
        // wall), else the wall's first; a place with no tour of its own puts the visitor in the ask field
        private void OnHead(GuidePanelView view)
        {
            var runner = Tour?.Runner;
            if (runner != null && runner.Playing)
            {
                if (runner.Phase == TourPhase.Paused) runner.Resume();
                else runner.Pause();
                return;
            }
            var card = _card();
            var place = Place(card?.ShownPoiId);
            var ctx = new ActionContext { Host = "main", From = "the guide's panel", Place = place?.id ?? "" };
            if (card?.ShownPoiId != null && Toured(place)) { AppScreens.Router?.Close(GuideActions.Panel); _actions()?.Run(GuideActions.Here, ctx); }
            else if (card?.ShownPoiId == null && place != null) { AppScreens.Router?.Close(GuideActions.Panel); _actions()?.Run(GuideActions.Tour, ctx); }
            else view.FocusAsk();
        }

        private static bool Toured(POIData place) => place?.tour?.steps != null && place.tour.steps.Count > 0;

        // The card's place, else (off the card) the wall's first toured place
        private static POIData Place(string id)
        {
            var pois = Wall?.Config?.pois;
            if (pois == null) return null;
            return id != null ? pois.FirstOrDefault(p => p != null && p.id == id) : TourPlanRule.FirstToured(pois);
        }

        // What a panel shows now for `placeId` (null: off the card)
        public GuidePanelState StateFor(string placeId, bool onCard)
        {
            var place = Place(placeId);
            var ask = Ask;
            var tour = Tour;
            var runner = tour?.Runner;
            bool telling = runner != null && runner.Playing && (place == null || tour.Place == null || tour.Place.id == place.id);
            string lang = AppWords.Language, audience = AppProfile.Service?.Resolved.Options.Audience ?? "";
            var context = new AskContext
            {
                Screen = onCard ? AskContextRule.ScreenCard : AskContextRule.ScreenMain,
                Place = place?.id ?? "", PlaceName = place != null ? PlaceText.Name(place) : "",
                TourOn = telling, TourStep = telling ? runner.Step?.id ?? "" : "",
                Audience = audience, Language = lang,
            };
            var card = _card();
            if (onCard && card != null)
            {
                context.Stop = card.FlowPlace == CardFlowRule.Place.Full ? "full" : "half";
                var seen = card.WhatIsInView();
                context.Section = seen.Section;
                context.SectionName = seen.SectionName;
                context.SectionBlocks = seen.SectionBlocks.ToList();
                context.Block = seen.Block;
                context.BlockKind = seen.BlockKind;
                context.BlockTitle = seen.BlockTitle;
            }
            context = AskContextRule.Of(context);
            var asks = SuggestedAsksRule.For(context, place, ask.generic_asks,
                new[] { AppWords.Get(SuggestedAsksRule.GenericKey1), AppWords.Get(SuggestedAsksRule.GenericKey2) }, ask.questions_shown);
            return new GuidePanelState
            {
                PlaceName = context.PlaceName,
                Minutes = Minutes(place, lang, audience),
                Context = context,
                Asks = asks.Select(a => a.Words).ToList(),
                Avatar = !telling ? AvatarState.Cta : runner.Phase == TourPhase.Paused ? AvatarState.Pause : AvatarState.Talk,
                Progress = telling ? GuideMiniRule.Progress(runner.Index, runner.Steps.Count) : 0f,
                Lit = ask.look != AskOptions.Ink,
                Field = ask.field,
                Rows = Rows(),
            };
        }

        // The tour's minutes, made once per place, language and audience
        private int Minutes(POIData place, string lang, string audience)
        {
            string id = place?.id ?? "";
            if (_minutes.Place == id && _minutes.Lang == lang && _minutes.Audience == audience) return _minutes.Minutes;
            _minutes = (id, lang, audience, Tour?.TourMinutes(place) ?? 0);
            return _minutes.Minutes;
        }

        // The guide's other actions (the registry's Guide scope, offered here): Start the tour is the head's, never a row (Q1: none other today)
        private List<(string, string, string)> Rows()
        {
            var actions = _actions();
            var rows = new List<(string, string, string)>();
            if (actions == null) return rows;
            var ctx = new ActionContext { Host = "main" };
            foreach (var def in actions.All.Where(d => d.Scopes.Contains(ActionScope.Guide) && d.Key != GuideActions.Tour && actions.Offered(d.Key, ctx)))
                rows.Add((def.Key, AppWords.Get(def.Word), def.Icon));
            return rows;
        }
    }
}
