using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    // The tour's first step, said (M1's walking skeleton; the Guide kit README section 3 "The voice"): the first place with a written
    // tour, its first step's words in the wall's language and the visitor's audience (their profile), the clip from the guide's voice set (Addressables),
    // and the classic caption whose words light as the voice says them. Thin: TourLineRule picks the words, VoicePackLoader the clip,
    // TourStepPlayer the read-along head; this component only mounts the caption and ticks the player.
    // Started from the development build's developer settings (Play the tour's first step) until the hero's tour button is built
    // with the guide's block.
    public sealed class TourStepVoice : MonoBehaviour
    {
        public const string RootName = "ts-guide-root";
        // The caption stays this long once the line has ended, then hides
        public const float CaptionAfterEndSeconds = 1.5f;

        [Tooltip("UIDocument the caption mounts into (the Shared PanelSettings).")]
        [SerializeField] private UIDocument document;
        [Tooltip("The wall whose tour plays.")]
        [SerializeField] private WallSession wallSession;
        [Tooltip("The framework's words table (CardStrings): the mascot's name.")]
        [SerializeField] private CardStringTable words;
        [Tooltip("The caption's look, written with the theme's --ts-* tokens.")]
        [SerializeField] private StyleSheet styleSheet;
        [Tooltip("The source the guide's voice plays through.")]
        [SerializeField] private AudioSource voiceSource;

        private IAudioOutput _output;
        private TourStepPlayer _player;
        private readonly VoicePackLoader _pack = new VoicePackLoader();
        private VisualElement _root;
        private float _endedAt = -1f;

        public TourCaption Caption { get; private set; }
        public TourStepPlayer Player => _player;
        public VoicePackLoader Pack => _pack;
        // The words the step says now ("" before it plays)
        public string Line { get; private set; } = "";

        // Use another sound device (tests: a ManualAudioOutput whose time they set)
        public void UseOutput(IAudioOutput output)
        {
            _player?.Stop();
            _output = output;
            _player = new TourStepPlayer(output);
        }

        // Say the first step of the wall's first written tour; the coroutine ends once the clip has started (or failed)
        public Coroutine PlayFirstStep() => StartCoroutine(PlayFirst());

        private IEnumerator PlayFirst()
        {
            var config = wallSession != null ? wallSession.Config : null;
            var place = TourLineRule.FirstToured(config?.pois);
            if (place == null) yield break;
            if (_player == null) UseOutput(new UnityAudioOutput(voiceSource != null ? voiceSource : gameObject.AddComponent<AudioSource>()));
            _player.Stop();

            // - the visitor's language (no profile service: the wall's fallback)
            string lang = AppProfile.Service?.Language.Lang;
            if (string.IsNullOrEmpty(lang)) lang = WallLanguageRule.Fallback(config.card_settings.langs);
            string name = new CardStrings(words != null ? words.Entries() : null, null, config.card_settings.strings, lang, "en")
                .Get(CardStrings.Keys.MascotCalled);
            Line = TourLineRule.Says(place.tour.steps[0], lang, AppProfile.Service?.Resolved.Options.Audience ?? "", name);
            MountCaption();
            Caption.Show(Line.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries));
            _endedAt = -1f;

            yield return _pack.Load(config.guide.voice.set, lang, Line);
            if (_pack.Clip == null)
            {
                Debug.LogWarning("[Guide] the tour's first step is silent: " + _pack.Failure);
                yield break;
            }
            _player.Start(_pack.Clip, _pack.Found.Entry);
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
            if (_player == null || Caption == null) return;
            if (_player.IsSpeaking)
            {
                foreach (int k in _player.Tick()) Caption.Light(k);
                if (_player.Ended)
                {
                    Caption.Finish();
                    _endedAt = Time.realtimeSinceStartup;
                }
            }
            else if (_endedAt >= 0f && Time.realtimeSinceStartup - _endedAt > CaptionAfterEndSeconds)
            {
                Caption.Hide();
                _endedAt = -1f;
            }
        }

        private void OnDestroy()
        {
            _player?.Stop();
            _pack.Release();
            _root?.RemoveFromHierarchy();
        }
    }
}
