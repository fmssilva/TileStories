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
    // The guide shows (U-DC9; DC-77, DC-85): the card's show actions (CardShowActions) tell PoiCardHost.Showed; here the line joins the
    // place's conversation (GuideThread), the guide says the show's words, and GuideShowRule folds the panel into the guide's Mini (the
    // floating panel, its head alone) or leaves it; Up on the Mini opens the conversation again.
    public sealed class GuidePanelHost
    {
        private static readonly Vector2 ButtonPivot = new Vector2(0.12f, 1f);

        private readonly System.Func<PoiCardHost> _card;
        private readonly System.Func<ActionRegistry> _actions;
        private GuidePanelView _floating;
        private (string Place, string Lang, string Audience, int Minutes) _minutes;
        private PoiCardHost _wiredCard;
        private bool _mini;
        private string _saying = "";

        public GuidePanelHost(GuidePanelView main, System.Func<PoiCardHost> card, System.Func<ActionRegistry> actions)
        {
            Main = main;
            _card = card;
            _actions = actions;
            Wire(main);
            OnCard = new GuidePanelView(GuidePanelPlace.Card);
            Wire(OnCard);
            // - a phone held sideways: the card's panel gives way to the room the side sheet leaves it (LY2-17 order; the hero then follows)
            OnCard.RoomCap = () => _card()?.Sheet?.HeroPieceRoom ?? float.NaN;
        }

        // The panel over the Mini or the main bar (the main chrome's), the card's own, and the one floating over the card while open
        public GuidePanelView Main { get; }
        public GuidePanelView OnCard { get; }
        public GuidePanelView Floating => _floating;
        // The question over the Guide button (U-DC10)
        public CardAskOfferView Offer { get; } = new CardAskOfferView();
        // Folded into the guide's Mini while it shows (GuideShowRule)
        public bool ShowsMini => _mini;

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
            Wire(card);
            // - GuideShowRule: the card leaving Half and Full, or the panel opened again, ends the Mini
            if (_mini && (!CardUp || panelOpen)) _mini = false;
            var sheet = card?.Sheet;
            if (sheet != null)
            {
                string where = Ask.card_panel ?? AskOptions.OverHero;
                bool on = CardUp && where != AskOptions.Hidden && card.ShownPoiId != null;
                sheet.SetHeroPiece(on ? OnCard : null, OnCard.Head, OnCard.FocusAsk, where == AskOptions.OverHero);
                if (on)
                {
                    var rest = StateFor(card.ShownPoiId, true);
                    if (panelOpen && !_mini)
                    {
                        rest.Thread = new List<GuideThread.Line>();
                        rest.ThreadVersion = 0;
                    }
                    OnCard.Show(Moved(OnCard, rest));
                    OnCard.FitCard();
                }
            }
            SyncFloating((panelOpen || _mini) && CardUp, sheet);
            // - DC-48: the question over the Guide button; a tapped one waits for the panel it opened
            if (sheet != null && card != null)
            {
                var player = Tour?.Voice?.Player;
                bool speaking = (player != null && player.Speaking) || Tour?.Runner?.Playing == true;
                // - a card with no section in view yet is one section: the place
                string section = CardUp && card.ShownPoiId != null ? card.WhatIsInView().Section ?? card.ShownPoiId : "";
                Offer.Sync(sheet, AppUnprompted.Host, () => StateFor(card.ShownPoiId, true), section, CardUp, speaking, panelOpen, _mini);
                if (_floating != null) Offer.PutPending(_floating);
            }
            if (sheet != null)
            {
                sheet.GuideHeld = _mini && CardUp;
                sheet.GuideOver = (panelOpen || _mini) && CardUp;
            }
            if (mainShown) Main.Show(Moved(Main, StateFor(card != null && card.ShownPoiId != null ? card.ShownPoiId : null, false)));
            _chat = panelOpen && !_mini ? (_floating != null && CardUp ? _floating : mainShown ? Main : null) : null;
            var tour = Tour;
            if (tour != null) tour.ReadTarget = _readTarget ??= ReadTarget;
        }

        // Where the guide's line lights (DC-199; ReadAlongPlaceRule): the open chat's last guide bubble; else the block being read when it
        // is in view and shows the line; else the captions that show (the folded panel's sentence, the card's guide strip, the Mini's row,
        // the classic caption)
        private GuidePanelView _chat;
        private System.Func<TextElement> _readTarget;
        private string _shownBlock = "";

        private TextElement ReadTarget()
        {
            var tour = Tour;
            var player = tour?.Voice?.Player;
            if (player == null || !player.Speaking && !player.Ended) return null;
            var card = _card();
            string block = tour.ReadingBlock != "" ? tour.ReadingBlock : _shownBlock;
            var text = card != null && CardUp ? card.ReadTextOf(card.ShownPoiId, block) : null;
            bool blockShows = text != null && ReadAlongPlaceRule.Offset(player.Words, VoiceReadAlong.Split(TsReadAlong.Plain(text))) != null;
            TextElement captions = Shown(_floating?.SayingText) ?? Shown(StripCaption?.Invoke()) ?? (card?.Mini?.Mini != null && card.Mini.Mini.CaptionShown ? card.Mini.Mini.CaptionLabel : null)
                ?? (tour.Caption != null && tour.Caption.Shown ? tour.Caption.Text : null);
            switch (ReadAlongPlaceRule.Where(blockShows, captions != null, _chat != null))
            {
                case ReadAlongPlaceRule.Place.Bubble: return _chat.LastGuideBubble;
                case ReadAlongPlaceRule.Place.Block: return text;
                case ReadAlongPlaceRule.Place.Captions: return captions;
                default: return null;
            }
        }

        private static TextElement Shown(TextElement e) => e != null && e.panel != null && e.resolvedStyle.display != DisplayStyle.None ? e : null;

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
                // - LY2-03: over a card that reaches the screen's top (Full), the chat never covers the card's top row (X · Screen | Wall · Down)
                _floating.TopLimit = () =>
                {
                    var s = _card()?.Sheet;
                    if (s == null || !s.IsOpen || s.Root.worldBound.yMin > s.Layer.worldBound.yMin + 1f) return float.NaN;
                    float buttons = s.ButtonsFoot();
                    return float.IsNaN(buttons) ? float.NaN : s.Root.worldBound.yMin + buttons;
                };
                sheet.Layer.Add(_floating);
                // - DC-179: ⌃ on the guide's Mini while the hand shows the way stops it (back to the chat); any other press skips to the end
                if (Tour?.Shows != null)
                    Tour.Shows.Stops = e => _floating != null && _floating.Collapsed && e != null && (_floating.Up == e || _floating.Up.Contains(e));
                // - DC-20, DC-43: it grows from the button at the card's bottom left (the style's panel-enter role; Reduce motion: a fade)
                UiEffects.Enter(_floating, EffectRoles.EnterPanel, pivot: ButtonPivot);
            }
            // - low over the card's foot: on top of the bar where it stands, else over the floating button's place
            float foot = sheet.BottomArea.resolvedStyle.display != DisplayStyle.None && !float.IsNaN(sheet.BottomArea.worldBound.yMin) && sheet.BottomArea.worldBound.height > 0f
                ? Mathf.Max(0f, sheet.Layer.worldBound.yMax - sheet.BottomArea.worldBound.yMin) : 0f;
            var bar = sheet.Slots.Bar?.Root;
            if (bar != null && bar.panel != null && sheet.Chrome.BottomShown && bar.resolvedStyle.display == DisplayStyle.Flex && bar.resolvedStyle.visibility == Visibility.Visible
                && !float.IsNaN(bar.worldBound.yMin) && bar.worldBound.height > 0f)
                foot = Mathf.Max(foot, sheet.Layer.worldBound.yMax - bar.worldBound.yMin);
            _floating.style.bottom = foot;
            var state = StateFor(_card().ShownPoiId, true);
            if (_mini)
            {
                var player = Tour?.Voice?.Player;
                if (player != null && player.Speaking) _saying = GuideMiniRule.Sentence(player.Words, player.Head);
                state.Collapsed = true;
                state.Saying = _saying;
                state.Avatar = player != null && player.Speaking ? player.Paused ? AvatarState.Pause : AvatarState.Talk : AvatarState.Cta;
                if (state.Progress <= 0f && player != null && player.Speaking && player.Length > 0) state.Progress = (float)(player.Elapsed / player.Length);
            }
            _floating.Show(Moved(_floating, state));
            if (_mini) ClearOfTheMini(sheet);
            else
            {
                _cleared = null;
                _miniTicks = 0;
            }
        }

        // The block the guide shows clear of its Mini (ShowClearRule; phone landscape, where the Mini at the foot covered its last lines):
        // once per show, after the Mini is laid out
        private VisualElement _cleared;
        private int _miniTicks;
        private float _lastOffset;

        private void ClearOfTheMini(PoiCardSheetView sheet)
        {
            var on = _card()?.ShowMark.On;
            if (on == null || on.panel == null || on == _cleared || !_floating.Collapsed) return;
            // - the folded panel laid out and the card's jump to the block over (the scroll still for a few ticks)
            float offset = sheet.Stack.Scroll.scrollOffset.y;
            _miniTicks = Mathf.Abs(offset - _lastOffset) < 0.5f ? _miniTicks + 1 : 0;
            _lastOffset = offset;
            if (_miniTicks < 4) return;
            var mini = _floating.worldBound;
            var block = on.worldBound;
            if (float.IsNaN(mini.height) || mini.height <= 0f || float.IsNaN(block.height)) return;
            _cleared = on;
            if (mini.xMax <= block.xMin || mini.xMin >= block.xMax) return;
            float lift = ShowClearRule.Lift(block.yMin, block.yMax, _card().ShowView().bandBottom, mini.yMin);
            if (lift > 0f) sheet.Stack.Scroll.scrollOffset += new Vector2(0f, lift);
        }

        // The shown thing's side for the Live comet (DC-219, DC-268): Azu's look on the card when he looks at it (MainScreenHost), else
        // the side of the lit thing seen from the panel's centre
        public System.Func<float?> ShowSide { get; set; }
        // DC-199: Azu is flying between places now (the root hands the presence's jump): every Live rim stands still meanwhile
        public System.Func<bool> AzuFlying { get; set; }

        // The card's guide strip's line when it shows (MainScreenHost owns the strip): one of the captions the reading may light
        public System.Func<TextElement> StripCaption { get; set; }

        // A mood held on every panel whatever the guide does (the visual walk, the Editor's ▶; null = the guide's own), its voice level
        public GuideMood? Pinned { get; set; }
        public float PinnedLevel { get; set; } = 0.5f;

        // The guide's mood on `view` (DC-153, DC-199 order): its recorder open = listening; speaking = the voice's level; a show
        // running = showing (the comet stops on the thing's side, over its words); else resting. Thinking waits for the Ask (M15)
        private GuidePanelState Moved(GuidePanelView view, GuidePanelState s)
        {
            var player = Tour?.Voice?.Player;
            var mark = _card()?.ShowMark;
            s.Paused = AzuFlying?.Invoke() == true;
            if (view.Recorder.Mode != RecorderMode.Idle) s.Mood = GuideMood.Listen;
            // - a show running: the comet stands on the thing's side while the show's words are said (g4_live_mini)
            else if (mark?.On != null && mark.On.panel != null)
            {
                s.Mood = GuideMood.Show;
                s.ShowAt = ShowSide?.Invoke() ?? Side(view, mark.On);
            }
            else if (player != null && player.Speaking && !player.Paused)
            {
                s.Mood = GuideMood.Speak;
                // - the clip's own loudness (DC-108); the words alone (no clip yet) breathe on the wave's pattern
                float level = player.Level;
                s.Level = level > 0f ? level : TsVoiceWave.Level(Time.realtimeSinceStartup);
            }
            if (Pinned.HasValue)
            {
                s.Mood = Pinned.Value;
                s.Level = PinnedLevel;
                if (s.Mood == GuideMood.Show) s.ShowAt ??= mark?.On != null ? Side(view, mark.On) : 0.25f;
            }
            return s;
        }

        // The share of the turn (clockwise from the top) at which `thing` lies seen from `view`'s centre
        public static float? Side(VisualElement view, VisualElement thing)
        {
            var a = view.worldBound.center;
            var b = thing.worldBound.center;
            if (float.IsNaN(a.x) || float.IsNaN(b.x)) return null;
            var d = b - a;
            float share = Mathf.Atan2(d.x, -d.y) / (2f * Mathf.PI);
            return share < 0f ? share + 1f : share;
        }

        // The card's show actions: once per card (a wall loaded again brings a new one)
        private void Wire(PoiCardHost card)
        {
            if (card == _wiredCard) return;
            if (_wiredCard != null) _wiredCard.Showed -= OnShowed;
            _wiredCard = card;
            if (card == null) return;
            card.Showed += OnShowed;
            // - DC-174: a guide's zoom goes back once the show's words end (the card never names the guide)
            card.ShowMark.Speaking = () => Tour?.Voice?.Player != null && Tour.Voice.Player.Speaking;
        }

        // A block shown for the guide: its line in the place's conversation, the show's words said, the panel folded (or left: Stay)
        private void OnShowed(PoiCardHost.ShowFact fact)
        {
            var tour = Tour;
            if (tour == null) return;
            var thread = tour.Threads.For(fact.Place);
            thread.Showed(fact.Heading != "" ? fact.Heading : PlaceText.Name(Place(fact.Place)), fact.Picture);
            _shownBlock = fact.Block ?? "";
            if (fact.Says != "")
            {
                thread.Said(fact.Says);
                _saying = fact.Says;
                tour.Voice?.Say(fact.Says, AppWords.Language, SpeechKind.Answer);
            }
            var router = AppScreens.Router;
            bool open = router != null && router.IsOpen(GuideActions.Panel) && CardUp;
            var now = open ? GuideShowRule.Shows.Panel : _mini ? GuideShowRule.Shows.Mini : GuideShowRule.Shows.Closed;
            if (GuideShowRule.Next(now, GuideShowRule.Moment.Show, Ask.show_while_talking) != GuideShowRule.Shows.Mini) return;
            _mini = true;
            if (open) router.Close(GuideActions.Panel);
        }

        // Up on the guide's Mini: the conversation again, the light on the block put out
        private void OnUp()
        {
            _mini = false;
            _card()?.ShowMark.Clear();
            AppScreens.Router?.Open(GuideActions.Panel);
        }

        private void Wire(GuidePanelView view)
        {
            view.HeadTapped += () => OnHead(view);
            view.UpTapped += OnUp;
            view.Closed += () => AppScreens.Router?.Close(GuideActions.Panel);
            view.RowTapped += key => _actions()?.Run(key, new ActionContext { Host = "main", From = "the guide's panel" });
            // - the Ask (M15) answers; until then the question joins the place's conversation (Q4: no stand-in answer, no study event)
            view.Asked += words => Tour?.Threads.For(Place(_card()?.ShownPoiId)?.id ?? "").Asked(words);
        }

        // The head: pause or resume the visit it is telling, else start this place's visit (the guide on this place: its tour, on the
        // wall), else the wall's first; a place with no tour of its own puts the visitor in the ask field
        private void OnHead(GuidePanelView view)
        {
            // - the guide's Mini while it says a show's words: the head pauses or resumes them
            var player = Tour?.Voice?.Player;
            if (_mini && player != null && player.Speaking && (Tour.Runner == null || !Tour.Runner.Playing))
            {
                if (player.Paused) player.Resume();
                else player.Pause();
                return;
            }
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
                context.Here = CardShowTargets.Here(card);
            }
            context = AskContextRule.Of(context);
            var thread = tour?.Threads.For(place?.id ?? "");
            var asks = SuggestedAsksRule.For(context, place, ask.generic_asks,
                new[] { AppWords.Get(SuggestedAsksRule.GenericKey1), AppWords.Get(SuggestedAsksRule.GenericKey2) }, AskOptions.MostQuestions,
                thread?.Lines.Where(l => l.Kind == GuideThread.Kind.Visitor).Select(l => l.Words));
            return new GuidePanelState
            {
                PlaceName = context.PlaceName,
                Toured = place == null || Toured(place),
                Thread = thread?.Lines ?? new List<GuideThread.Line>(),
                ThreadVersion = thread?.Version ?? 0,
                Minutes = Minutes(place, lang, audience),
                Context = context,
                Asks = asks.Select(a => a.Words).ToList(),
                AsksMost = System.Math.Max(0, System.Math.Min(AskOptions.MostQuestions, ask.questions_shown)),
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
