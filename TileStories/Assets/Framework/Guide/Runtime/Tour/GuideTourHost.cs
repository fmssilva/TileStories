// The tour's host on a wall: runner, voice, caption, places, events.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    [DisallowMultipleComponent]
    public sealed class GuideTourHost : MonoBehaviour
    {
        public const string RootName = "ts-guide-root";
        public const string EventFeature = "tour";
        public const string EvStart = "start", EvStep = "step", EvSkip = "skip", EvStop = "stop", EvComplete = "complete", EvAnswer = "answer";

        public const float CaptionAfterEndSeconds = 1.5f;

        private static readonly string RunVisit = Guid.NewGuid().ToString("N").Substring(0, 8);

        [Tooltip("UIDocument the caption mounts into (the Shared PanelSettings).")]
        [SerializeField] private UIDocument document;

        [Tooltip("The caption's look, written with the theme's --ts-* tokens.")]
        [SerializeField] private StyleSheet styleSheet;

        [Tooltip("The source the guide's voice plays through.")]
        [SerializeField] private AudioSource voiceSource;

        private WallSession _session;
        private VisualElement _root;
        private float _endedAt = -1f;
        private string _source = "";
        private (string Place, string Step, int Word, string Visit)? _stop;

        public Func<long> NowMs = () => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        public Func<string> Visit = () => AppVisit.Clock != null && AppVisit.Clock.T0 > 0 ? AppVisit.Clock.T0.ToString() : RunVisit;

        public TourCaption Caption { get; private set; }

        public event Action<POIData> TourEnded;

        public GuideVoiceService Voice { get; private set; }
        public GuideThreads Threads { get; } = new GuideThreads();
        public TourRunner Runner { get; private set; }

        public GuideShowDirector Shows { get; private set; }

        public POIData Place { get; private set; }
        public string Line { get; private set; } = "";

        public static GuideTourHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<GuideTourHost>();
            if (host == null) host = session.gameObject.AddComponent<GuideTourHost>();
            host._session = session;
            return host;
        }

        private WallSession Session => _session != null ? _session : _session = GetComponent<WallSession>();
        private WallConfigData Config => Session != null ? Session.Config : null;

        public void UseOutput(IAudioOutput output)
        {
            Runner?.Stop();
            Voice?.Dispose();
            Voice = new GuideVoiceService(this, output, () => Config != null ? Config.guide.voice : null);
            Reading?.Dispose();
            Reading = new VoiceReadAlong(Voice.Player, () => Config?.guide?.speech);
            Voice.Player.Finished += () => _endedAt = Time.realtimeSinceStartup;
            Runner = new TourRunner(Voice.Player, () => Time.realtimeSinceStartupAsDouble, LineOf, Say, () => Voice.Stop());
            Runner.Started += i => { _walkedFrom = -1; Log(EvStart, i); };
            Runner.StepStarted += OnStep;
            Runner.StepLeft += (i, skipped) => { if (skipped) Log(EvSkip, i); };
            Runner.Stopped += OnStopped;
            Runner.Ended += OnEnded;
            Runner.Audience = () => AppWords.Audience;
            Runner.CueFired += ShowCue;
        }

        private void ShowCue(GuideStep step, GuideCue cue)
        {
            if (GuideActions.ShowPath(cue.target, Line, out string why)) return;
            var at = new WordAt(AppWords.Language, AppWords.Audience);
            Debug.LogWarning("[Guide] " + Place?.id + " step " + step?.id + ": " + (string.IsNullOrEmpty(why)
                ? "the cue " + CueRule.NameOf(cue, at) + " could not be shown now (" + cue.target + ")"
                : CueRule.MissingWarning(cue, at, why)));
        }

        public void StartTour(POIData place = null)
        {
            place = place ?? TourPlanRule.FirstToured(Config?.pois);
            if (place?.tour?.steps == null || place.tour.steps.Count == 0) return;
            var offer = OfferFor(place);
            Forget(place);
            _stop = null;
            var steps = Told(place);
            if (offer.Kind == TourOfferKind.Changed) steps.Insert(0, WordsStep("sv_changed", place, AppWords.Get("sv_changed")));
            Play(place, steps, 0, 0);
        }

        public void Continue(POIData place)
        {
            var offer = OfferFor(place);
            if (!offer.Offered) { StartTour(place); return; }
            var steps = Told(place);
            int from = Math.Max(0, steps.FindIndex(s => s.id == offer.Step));
            if (offer.Kind == TourOfferKind.ThisVisit)
            {
                _stop = null;
                Play(place, steps, from, offer.Word);
                return;
            }
            string lang = Lang(), audience = Audience(), name = MascotName(lang, audience);
            string recap = TourPlaceRule.Recap(AtRest(place), offer.Step, s => TourPlanRule.Says(s, lang, audience, name, BlockWords(place, s)),
                AppWords.Get("sv_recap"), lang);
            if (recap != "") steps.Insert(from, WordsStep("recap", place, recap));
            Play(place, steps, from, 0);
        }

        public TourOffer OfferFor(POIData place)
        {
            if (place == null) return new TourOffer(TourOfferKind.None, "", 0, 1, 0);
            var stop = _stop.HasValue && _stop.Value.Place == place.id && _stop.Value.Visit == Visit() ? (_stop.Value.Step, _stop.Value.Word) : ((string, int)?)null;
            var tour = Config?.guide?.tour ?? new TourSettings();
            return TourPlaceRule.Offer(AtRest(place), place.tour?.source ?? "", stop, Kept(place), Visit(), NowMs(), tour.resume, tour.forget);
        }

        public bool Answer(string questionId, string optionId)
        {
            var q = Place?.tour?.questions?.FirstOrDefault(x => x != null && x.id == questionId);
            if (q == null || q.options == null || !q.options.Any(o => o != null && o.id == optionId)) return false;
            AppMetrics.Log(EventFeature, EvAnswer, questionId + "=" + optionId);
            return true;
        }

        private void Play(POIData place, List<GuideStep> steps, int from, int word)
        {
            if (Voice == null) UseOutput(new UnityAudioOutput(voiceSource != null ? voiceSource : gameObject.AddComponent<AudioSource>()));
            Place = place;
            _source = place.tour?.source ?? "";
            MountCaption();
            Runner.Start(steps, from, word);
        }

        private List<GuideStep> Told(POIData place)
        {
            var options = AppProfile.Service?.Scope ?? new ScopeOptions(lang: Lang(), audience: Audience());
            return TourPlanRule.Told(place.tour.steps, r => BlockTags(place, r), options);
        }

        public int TourMinutes() => TourMinutes(TourPlanRule.FirstToured(Config?.pois));

        public int TourMinutes(POIData place)
        {
            if (place?.tour?.steps == null || place.tour.steps.Count == 0) return 0;
            string lang = Lang(), audience = Audience(), name = MascotName(lang, audience);
            var texts = Told(place).Select(s => TourPlanRule.Says(s, lang, audience, name, BlockWords(place, s)));
            return TourPlanRule.Minutes(VoiceLineKey.LinesSecs(texts, 1, null));
        }

        private static List<GuideStep> AtRest(POIData place) =>
            TourPlaceRule.AtRest(place?.tour?.steps, t => t == null || t.len != ShownRule.Never);

        private TourLine LineOf(GuideStep step)
        {
            string lang = Lang(), audience = Audience();
            return new TourLine(TourPlanRule.Says(step, lang, audience, MascotName(lang, audience), BlockWords(Place, step)), lang, step?.recipe ?? "");
        }

        private void Say(TourLine line)
        {
            Line = line.Text;
            Caption?.Show(line.Text);
            _endedAt = -1f;
            Voice.Say(line.Text, line.Lang, SpeechKind.Line, line.Recipe);
        }

        private void OnStep(int i)
        {
            var step = Runner.Steps[i];
            SetTold(Place.id);
            if (step.act == "recap") return;
            Log(EvStep, i);
            WalkTo(i);
            var tour = Config?.guide?.tour ?? new TourSettings();
            if (tour.resume && TourPlaceRule.Keeps(step))
                DeviceStateStore.Current?.Set(GuideRegistrations.TourPlaceKey(Place.id), JsonUtility.ToJson(TourPlaceRule.Keep(step, _source, Visit(), NowMs())));
        }

        private int _walkedFrom = -1;
        private void WalkTo(int i)
        {
            bool follows = _walkedFrom >= 0 && i == _walkedFrom + 1;
            _walkedFrom = i;
            var step = Runner.Steps[i];
            string here = GuideActions.ShownPath?.Invoke() ?? "";
            var targets = GuideActions.Targets?.Invoke();
            if (!follows || Shows == null || targets == null || string.IsNullOrEmpty(step.@ref) || Place == null
                || !here.StartsWith(ShowTarget.Place + ":" + Place.id)) return;
            var target = targets.Resolve(ShowTarget.Relative(step.@ref, Place.id), here, out _);
            if (target == null) return;
            Shows.Play(targets.Resolve(here, "", out _), targets.Expand(target), "", showIt: false);
        }

        private void OnStopped(int i, int word)
        {
            Log(EvStop, i);
            SetTold("");
            Caption?.Hide();
            var step = Runner.Steps[i];
            bool lead = step.act == "intro" || step.act == "recap" || step.id == "sv_changed";
            var at = lead && i + 1 < Runner.Steps.Count ? Runner.Steps[i + 1] : step;
            _stop = at.act == "end" ? null : (Place.id, at.id, lead ? 0 : word, Visit());
        }

        private void OnEnded()
        {
            Log(EvComplete, Runner.Steps.Count - 1);
            SetTold("");
            _stop = null;
            Forget(Place);
            TourEnded?.Invoke(Place);
        }

        private void Forget(POIData place) => DeviceStateStore.Current?.Remove(GuideRegistrations.TourPlaceKey(place.id));

        private static TourPlace Kept(POIData place)
        {
            var store = DeviceStateStore.Current;
            if (store == null || !store.TryGet(GuideRegistrations.TourPlaceKey(place.id), out string json) || string.IsNullOrEmpty(json)) return null;
            try { return JsonUtility.FromJson<TourPlace>(json); }
            catch (ArgumentException) { return null; }
        }

        private void SetTold(string place)
        {
            var director = EffectDirector.Of(Session);
            if (director != null) director.Told = place ?? "";
        }

        private void Log(string ev, int i)
        {
            var step = Runner != null && i >= 0 && i < Runner.Steps.Count ? Runner.Steps[i] : null;
            AppMetrics.Log(EventFeature, ev, (Place?.id ?? "") + "/" + (step?.id ?? ""));
        }

        private GuideStep WordsStep(string id, POIData place, string words) => new GuideStep
        {
            id = id, act = "recap", @ref = "hero", text = new List<ScopeCell> { new ScopeCell(Lang(), words) },
        };

        private string Lang()
        {
            string lang = AppProfile.Service?.Language.Lang;
            return string.IsNullOrEmpty(lang) ? WallLanguageRule.Fallback(Config?.langs) : lang;
        }

        private static string Audience() => AppProfile.Service?.Resolved.Options.Audience ?? "";

        private string MascotName(string lang, string audience) =>
            Config != null ? MascotProfile.Name(AppWords.Table.WithWall(Config.card_settings.strings), lang, audience) : "";

        private static ShownTags BlockTags(POIData place, string @ref) => Block(place, @ref)?.tags;

        private static IReadOnlyList<ScopeCell> BlockWords(POIData place, GuideStep step)
        {
            var block = Block(place, step?.@ref);
            return block?.fields?.FirstOrDefault(f => f?.text != null && f.text.Count > 0)?.text;
        }

        private static BlockInstanceData Block(POIData place, string @ref) =>
            @ref != null && @ref.StartsWith("b:") ? place?.card?.blocks?.FirstOrDefault(b => b != null && b.key == @ref.Substring(2)) : null;

        public Func<TextElement> ReadTarget { get; set; }

        public string ReadingBlock
        {
            get
            {
                var r = Runner;
                if (r == null || r.Phase == TourPhase.Ended || r.Index < 0 || r.Index >= r.Steps.Count) return "";
                string at = r.Steps[r.Index]?.@ref ?? "";
                return at.StartsWith("b:") ? at.Substring(2) : "";
            }
        }

        public VoiceReadAlong Reading { get; private set; }

        private void Read()
        {
            if (Reading == null) return;
            Reading.LightOn(ReadTarget != null ? ReadTarget() : Caption != null && Caption.Shown ? Caption.Text : null);
        }

        private void Start()
        {
            MountCaption();
            Caption?.Hide();
        }

        private void MountCaption()
        {
            if (_root != null || document == null) return;
            _root = new VisualElement { name = RootName, pickingMode = PickingMode.Ignore };
            _root.AddToClassList("ts-guide-root");
            if (styleSheet != null) _root.styleSheets.Add(styleSheet);
            Caption = new TourCaption();
            _root.Add(Caption);
            document.rootVisualElement.Add(_root);
            ThemeController.Apply(document.rootVisualElement);
        }

        private void Awake()
        {
            Shows = new GuideShowDirector
            {
                HandOn = () => Config?.guide?.focus?.hand ?? true,
                HandMotion = () => UiMotion.Of(document != null ? document.rootVisualElement : null, MotionRule.Hand),
            };
        }

        private void Update()
        {
            Shows?.Tick();
            Runner?.Tick();
            if (_endedAt >= 0f && Time.realtimeSinceStartup - _endedAt > CaptionAfterEndSeconds)
            {
                Caption?.Hide();
                _endedAt = -1f;
            }
        }

        private void LateUpdate() => Read();

        private void OnDestroy()
        {
            Runner?.Stop();
            Shows?.Stop();
            Reading?.Dispose();
            Voice?.Dispose();
            _root?.RemoveFromHierarchy();
        }
    }
}
