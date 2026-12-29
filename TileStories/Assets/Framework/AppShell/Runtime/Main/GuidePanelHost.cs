// The guide's panel in three places: card, floating, over the Mini.
// Joins the card and the guide (neither names the other); each frame reads the tour, the card's view and guide.json's Ask
// into one GuidePanelState per panel; a block shown for the guide joins the place's conversation and folds the panel (DC-77).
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
            OnCard.RoomCap = () => _card()?.Sheet?.HeroPieceRoom ?? float.NaN;
        }

        public GuidePanelView Main { get; }
        public GuidePanelView OnCard { get; }
        public GuidePanelView Floating => _floating;
        public CardAskOfferView Offer { get; } = new CardAskOfferView();
        public bool ShowsMini => _mini;

        private static WallSession Wall => AppLaunchHost.Wall;
        private static AskSettings Ask => Wall?.Config?.guide?.ask ?? new AskSettings();
        private static GuideTourHost Tour => Wall != null ? GuideTourHost.Of(Wall) : null;

        public bool CardUp
        {
            get
            {
                var card = _card();
                return card != null && card.FlowOn && (card.FlowPlace == CardFlowRule.Place.Half || card.FlowPlace == CardFlowRule.Place.Full);
            }
        }

        public void Tick(bool panelOpen, bool mainShown)
        {
            var card = _card();
            Wire(card);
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
            if (sheet != null && card != null)
            {
                var player = Tour?.Voice?.Player;
                bool speaking = (player != null && player.Speaking) || Tour?.Runner?.Playing == true;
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
                _floating.TopLimit = () =>
                {
                    var s = _card()?.Sheet;
                    if (s == null || !s.IsOpen || s.Root.worldBound.yMin > s.Layer.worldBound.yMin + 1f) return float.NaN;
                    float buttons = s.ButtonsFoot();
                    return float.IsNaN(buttons) ? float.NaN : s.Root.worldBound.yMin + buttons;
                };
                sheet.Layer.Add(_floating);
                if (Tour?.Shows != null)
                    Tour.Shows.Stops = e => _floating != null && _floating.Collapsed && e != null && (_floating.Up == e || _floating.Up.Contains(e));
                UiEffects.Enter(_floating, EffectRoles.EnterPanel, pivot: ButtonPivot);
            }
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

        private VisualElement _cleared;
        private int _miniTicks;
        private float _lastOffset;

        private void ClearOfTheMini(PoiCardSheetView sheet)
        {
            var on = _card()?.ShowMark.On;
            if (on == null || on.panel == null || on == _cleared || !_floating.Collapsed) return;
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

        public System.Func<float?> ShowSide { get; set; }
        public System.Func<bool> AzuFlying { get; set; }

        public System.Func<TextElement> StripCaption { get; set; }

        public GuideMood? Pinned { get; set; }
        public float PinnedLevel { get; set; } = 0.5f;

        private GuidePanelState Moved(GuidePanelView view, GuidePanelState s)
        {
            var player = Tour?.Voice?.Player;
            var mark = _card()?.ShowMark;
            s.Paused = AzuFlying?.Invoke() == true;
            if (view.Recorder.Mode != RecorderMode.Idle) s.Mood = GuideMood.Listen;
            else if (mark?.On != null && mark.On.panel != null)
            {
                s.Mood = GuideMood.Show;
                s.ShowAt = ShowSide?.Invoke() ?? Side(view, mark.On);
            }
            else if (player != null && player.Speaking && !player.Paused)
            {
                s.Mood = GuideMood.Speak;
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

        public static float? Side(VisualElement view, VisualElement thing)
        {
            var a = view.worldBound.center;
            var b = thing.worldBound.center;
            if (float.IsNaN(a.x) || float.IsNaN(b.x)) return null;
            var d = b - a;
            float share = Mathf.Atan2(d.x, -d.y) / (2f * Mathf.PI);
            return share < 0f ? share + 1f : share;
        }

        private void Wire(PoiCardHost card)
        {
            if (card == _wiredCard) return;
            if (_wiredCard != null) _wiredCard.Showed -= OnShowed;
            _wiredCard = card;
            if (card == null) return;
            card.Showed += OnShowed;
        }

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
            view.Asked += words => Tour?.Threads.For(Place(_card()?.ShownPoiId)?.id ?? "").Asked(words);
        }

        private void OnHead(GuidePanelView view)
        {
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

        private static POIData Place(string id)
        {
            var pois = Wall?.Config?.pois;
            if (pois == null) return null;
            return id != null ? pois.FirstOrDefault(p => p != null && p.id == id) : TourPlanRule.FirstToured(pois);
        }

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

        private int Minutes(POIData place, string lang, string audience)
        {
            string id = place?.id ?? "";
            if (_minutes.Place == id && _minutes.Lang == lang && _minutes.Audience == audience) return _minutes.Minutes;
            _minutes = (id, lang, audience, Tour?.TourMinutes(place) ?? 0);
            return _minutes.Minutes;
        }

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
