using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The development build's developer settings, opened by a tap on the frame-time read-out: Ask's Anthropic API key, pasted once
    // and kept in the device's secure storage (DeviceSecrets), and Play the tour's first step (the walking skeleton's voiced step,
    // TourStepVoice, until the hero's tour button is built). The field never shows a stored key and the panel never logs one; Remove
    // forgets it. Development builds only (TileStories.DevTools); a release build has no such panel.
    public sealed class DevSettingsPanel : VisualElement
    {
        private readonly ISecretStore _secrets;
        private readonly TextField _keyField;
        private readonly Label _status;

        public TextField KeyField => _keyField;
        public Label Status => _status;
        public Button SaveButton { get; }
        public Button RemoveButton { get; }
        public Button CloseButton { get; }
        public Button TourStepButton { get; }

        public DevSettingsPanel(ISecretStore secrets)
        {
            _secrets = secrets;
            name = "dev-settings";
            style.position = Position.Absolute;
            style.left = 12; style.right = 12; style.top = 72;
            style.paddingLeft = 16; style.paddingRight = 16; style.paddingTop = 14; style.paddingBottom = 14;
            style.backgroundColor = new Color(0.08f, 0.09f, 0.12f, 0.96f);
            SetRadius(this, 14);

            Add(Text("Developer settings", 17, FontStyle.Bold, Color.white));
            Add(Text("Development builds only. A release build has no such panel.", 12, FontStyle.Normal, new Color(1f, 1f, 1f, 0.6f)));

            var fieldTitle = Text("Ask: Anthropic API key", 14, FontStyle.Bold, Color.white);
            fieldTitle.style.marginTop = 14;
            Add(fieldTitle);
            Add(Text("Kept encrypted in this device's keystore, never in the build, git or a log. Unused until the guide's Ask.", 12,
                FontStyle.Normal, new Color(1f, 1f, 1f, 0.6f)));

            _keyField = new TextField { name = "ask-key-field", isPasswordField = true, maskChar = '*' };
            _keyField.style.marginTop = 8; _keyField.style.marginLeft = 0; _keyField.style.marginRight = 0;
            Add(_keyField);

            var row = new VisualElement { name = "ask-key-buttons" };
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 8;
            SaveButton = Action("Save key", "ask-key-save", SaveKey);
            RemoveButton = Action("Remove key", "ask-key-remove", RemoveKey);
            CloseButton = Action("Close", "dev-settings-close", () => style.display = DisplayStyle.None);
            row.Add(SaveButton); row.Add(RemoveButton); row.Add(CloseButton);
            Add(row);

            _status = Text("", 13, FontStyle.Normal, new Color(0.62f, 0.86f, 0.70f, 1f));
            _status.name = "ask-key-status";
            _status.style.marginTop = 10;
            Add(_status);

            var tourTitle = Text("Guide: the tour's first step", 14, FontStyle.Bold, Color.white);
            tourTitle.style.marginTop = 14;
            Add(tourTitle);
            Add(Text("Says the first step of the wall's first written tour from the voice pack, its caption following the voice.", 12,
                FontStyle.Normal, new Color(1f, 1f, 1f, 0.6f)));
            TourStepButton = Action("Play the tour's first step", "tour-step-play", PlayTourStep);
            TourStepButton.style.marginTop = 8;
            Add(TourStepButton);
            Refresh();
        }

        // Close the panel and say the tour's first step (the scene's TourStepVoice); a scene without one says so
        public void PlayTourStep()
        {
            var voice = Object.FindAnyObjectByType<TourStepVoice>();
            if (voice == null) { _status.text = "This scene has no tour step."; return; }
            style.display = DisplayStyle.None;
            voice.PlayFirstStep();
        }

        // Show whether a key is stored (never the key)
        public void Refresh() =>
            _status.text = _secrets.Has(SecretNames.AskApiKey) ? "A key is stored on this device." : "No key stored.";

        // Keep the pasted key and empty the field; a blank field stores nothing
        public void SaveKey()
        {
            string key = (_keyField.value ?? "").Trim();
            if (key.Length == 0) { _status.text = "Paste a key first."; return; }
            bool kept = _secrets.Put(SecretNames.AskApiKey, key);
            _keyField.SetValueWithoutNotify("");
            if (kept) Refresh();
            else _status.text = "The device refused to store the key.";
        }

        // Forget the stored key
        public void RemoveKey()
        {
            _secrets.Remove(SecretNames.AskApiKey);
            _keyField.SetValueWithoutNotify("");
            Refresh();
        }

        private static Label Text(string text, int size, FontStyle weight, Color colour)
        {
            var label = new Label(text);
            label.style.fontSize = size;
            label.style.unityFontStyleAndWeight = weight;
            label.style.color = colour;
            label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }

        private static Button Action(string text, string id, System.Action onClick)
        {
            var button = new Button(onClick) { text = text, name = id };
            button.style.flexGrow = 1;
            button.style.height = 44;
            return button;
        }

        private static void SetRadius(VisualElement e, float r)
        {
            e.style.borderTopLeftRadius = r; e.style.borderTopRightRadius = r;
            e.style.borderBottomLeftRadius = r; e.style.borderBottomRightRadius = r;
        }
    }
}
