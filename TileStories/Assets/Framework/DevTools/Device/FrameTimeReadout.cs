// The development build's frame time line and its developer settings tap.
// One small line in the top corner (average ms, fps, the window's worst frame), refreshed four times a second, on ScreenStack.Dev over every panel; a tap opens DevSettingsPanel.
// It borrows the scene's own runtime PanelSettings (no asset), mounts again when a scene loads while unmounted; Secrets and Export are a test's own when set before Mount (else DeviceSecrets, the device's export); started on a device only (DeviceDevBoot).
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public class FrameTimeReadout : MonoBehaviour
    {
        private const int WindowFrames = 60;
        private const float RefreshSeconds = 0.25f;

        private readonly FrameTimeWindow _window = new FrameTimeWindow(WindowFrames);
        private UIDocument _document;
        private float _sinceRefresh;

        public ISecretStore Secrets { get; set; }
        public ISessionExport Export { get; set; }
        public Label Label { get; private set; }
        public DevSettingsPanel Settings { get; private set; }
        public bool IsMounted => _document != null;

        private void Start()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryMountOnScenePanel();
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!IsMounted) TryMountOnScenePanel();
        }

        private void TryMountOnScenePanel()
        {
            var any = FindAnyObjectByType<UIDocument>();
            if (any != null && any.panelSettings != null) Mount(any.panelSettings);
        }

        public void Mount(PanelSettings panelSettings)
        {
            if (IsMounted) return;
            var host = new GameObject("DevFrameTimeDocument");
            host.SetActive(false);
            host.transform.SetParent(transform, false);
            _document = host.AddComponent<UIDocument>();
            _document.panelSettings = panelSettings;
            ScreenStack.Seat(_document, ScreenStackId.Dev);
            host.SetActive(true);

            var root = _document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;

            Label = new Label(_window.Text()) { name = "dev-frame-time" };
            Label.style.position = Position.Absolute;
            Label.style.right = 8;
            Label.style.top = 8;
            Label.style.paddingLeft = 8; Label.style.paddingRight = 8; Label.style.paddingTop = 3; Label.style.paddingBottom = 3;
            Label.style.fontSize = 12;
            Label.style.color = Color.white;
            Label.style.backgroundColor = new Color(0f, 0f, 0f, 0.55f);
            Label.style.borderTopLeftRadius = 8; Label.style.borderTopRightRadius = 8;
            Label.style.borderBottomLeftRadius = 8; Label.style.borderBottomRightRadius = 8;
            Label.RegisterCallback<ClickEvent>(_ => ToggleSettings());
            root.Add(Label);

            Settings = new DevSettingsPanel(Secrets ?? DeviceSecrets.Open(), Export);
            Settings.style.display = DisplayStyle.None;
            root.Add(Settings);

            root.RegisterCallback<GeometryChangedEvent>(_ => PlaceBelowTheNotch(root));
        }

        public void ToggleSettings()
        {
            if (Settings == null) return;
            bool open = Settings.style.display == DisplayStyle.None;
            Settings.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            if (open) Settings.Refresh();
        }

        private void Update()
        {
            _window.Add(Time.unscaledDeltaTime);
            _sinceRefresh += Time.unscaledDeltaTime;
            if (Label == null || _sinceRefresh < RefreshSeconds) return;
            _sinceRefresh = 0f;
            Label.text = _window.Text();
        }

        private void PlaceBelowTheNotch(VisualElement root)
        {
            if (Screen.height <= 0 || root.layout.height <= 0f) return;
            float panelPerPixel = root.layout.height / Screen.height;
            float topInset = (Screen.height - Screen.safeArea.yMax) * panelPerPixel;
            Label.style.top = 8 + topInset;
            Settings.style.top = 44 + topInset;
        }
    }
}
