using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The development build's on-screen frame time: one small line in the top corner (average ms, fps, the window's worst frame),
    // refreshed four times a second, on top of every panel. A tap opens the developer settings (DevSettingsPanel). It mounts on the
    // scene's own runtime panel (the PanelSettings the wall's UIDocuments use), so it adds no asset; a scene without a UIDocument
    // shows nothing until the next scene has one. Started on a device only (DeviceDevBoot); tests mount it themselves.
    public class FrameTimeReadout : MonoBehaviour
    {
        private const int WindowFrames = 60;
        private const float RefreshSeconds = 0.25f;
        private const int SortingOrder = 10000;

        private readonly FrameTimeWindow _window = new FrameTimeWindow(WindowFrames);
        private UIDocument _document;
        private float _sinceRefresh;

        // The store the settings write the Ask key to (DeviceSecrets unless a test sets its own before Mount)
        public ISecretStore Secrets { get; set; }
        // Where Export sessions hands the session files (the device's export unless a test sets its own before Mount)
        public ISessionExport Export { get; set; }
        public Label Label { get; private set; }
        public DevSettingsPanel Settings { get; private set; }
        public bool IsMounted => _document != null;

        // Mount on the first loaded scene's panel, and again whenever a scene loads while unmounted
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

        // Borrow the PanelSettings of any UIDocument the scene has
        private void TryMountOnScenePanel()
        {
            var any = FindAnyObjectByType<UIDocument>();
            if (any != null && any.panelSettings != null) Mount(any.panelSettings);
        }

        // Build the read-out and the settings on panelSettings, above every other document
        public void Mount(PanelSettings panelSettings)
        {
            if (IsMounted) return;
            var host = new GameObject("DevFrameTimeDocument");
            host.SetActive(false);
            host.transform.SetParent(transform, false);
            _document = host.AddComponent<UIDocument>();
            _document.panelSettings = panelSettings;
            _document.sortingOrder = SortingOrder;
            host.SetActive(true);

            var root = _document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;   // only the line and the panel take taps; the AR view keeps the rest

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

            // - keep the line below the notch: the safe area's top inset, in panel units
            root.RegisterCallback<GeometryChangedEvent>(_ => PlaceBelowTheNotch(root));
        }

        // Open or close the developer settings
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
