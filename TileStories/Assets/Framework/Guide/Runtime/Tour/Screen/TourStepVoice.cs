using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    // The tour's first step, said (M1's walking skeleton; the Guide kit README section 3 "The voice"): the first place with a written
    // tour, its first step's words in the wall's language and the visitor's audience (their profile), said by the guide's one voice
    // (GuideVoiceService: the voice set's clip, else Azure live, else the words alone), and the classic caption whose words light as
    // the voice says them. Thin: TourLineRule picks the words, the voice service says them; this component only mounts the caption.
    // Started from the development build's developer settings (Play the tour's first step) until the tour runner (M5a2).
    public sealed class TourStepVoice : MonoBehaviour
    {
        public const string RootName = "ts-guide-root";

        // The caption stays this long once the line has ended, then hides
        public const float CaptionAfterEndSeconds = 1.5f;

        [Tooltip("UIDocument the caption mounts into (the Shared PanelSettings).")]
        [SerializeField] private UIDocument document;

        [Tooltip("The wall whose tour plays.")]
        [SerializeField] private WallSession wallSession;

        [Tooltip("The caption's look, written with the theme's --ts-* tokens.")]
        [SerializeField] private StyleSheet styleSheet;

        [Tooltip("The source the guide's voice plays through.")]
        [SerializeField] private AudioSource voiceSource;

        private VisualElement _root;
        private float _endedAt = -1f;

        public TourCaption Caption { get; private set; }

        // The guide's voice saying the step (null until the first line or UseOutput)
        public GuideVoiceService Voice { get; private set; }

        // The words the step says now ("" before it plays)
        public string Line { get; private set; } = "";

        // Use another sound device (tests: a ManualAudioOutput whose time they set)
        public void UseOutput(IAudioOutput output)
        {
            Voice?.Dispose();
            Voice = new GuideVoiceService(this, output, () => wallSession != null && wallSession.Config != null ? wallSession.Config.guide.voice : null);
            Voice.Player.Word += k => Caption?.Light(k);
            Voice.Player.Finished += () =>
            {
                Caption?.Finish();
                _endedAt = Time.realtimeSinceStartup;
            };
        }

        // Say the first step of the wall's first written tour; the coroutine ends once the line has started (or failed)
        public Coroutine PlayFirstStep() => StartCoroutine(PlayFirst());

        private IEnumerator PlayFirst()
        {
            var config = wallSession != null ? wallSession.Config : null;
            var place = TourLineRule.FirstToured(config?.pois);
            if (place == null) yield break;
            if (Voice == null) UseOutput(new UnityAudioOutput(voiceSource != null ? voiceSource : gameObject.AddComponent<AudioSource>()));
            // - the visitor's language (no profile service: the wall's fallback)
            string lang = AppProfile.Service?.Language.Lang;
            if (string.IsNullOrEmpty(lang)) lang = WallLanguageRule.Fallback(config.langs);
            string audience = AppProfile.Service?.Resolved.Options.Audience ?? "";
            string name = AppWords.Table.WithWall(config.card_settings.strings).Get(CardStrings.Keys.MascotCalled, lang, audience);
            Line = TourLineRule.Says(place.tour.steps[0], lang, audience, name);
            MountCaption();
            Caption.Show(Line.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries));
            _endedAt = -1f;
            Voice.Say(Line, lang);
            while (Voice.Speaking && !Voice.Player.Speaking) yield return null;
        }

        // The caption's root goes on the shared panel at once, hidden, so the panel is themed like every screen on it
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

        private void Update()
        {
            if (_endedAt >= 0f && Time.realtimeSinceStartup - _endedAt > CaptionAfterEndSeconds)
            {
                Caption?.Hide();
                _endedAt = -1f;
            }
        }

        private void OnDestroy()
        {
            Voice?.Dispose();
            _root?.RemoveFromHierarchy();
        }
    }
}
