using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The development build's developer settings, opened by a tap on the frame-time read-out.
    //   - Study (the researcher's controls): the session id and the version stamp, the consent (Yes starts a session and its file, No
    //     writes nothing), Adaptive On / Off (recorded on every event), New visitor (one confirm: Start again / Cancel) and Export
    //     sessions (the session files handed to the device's share sheet).
    //   - Ask's Anthropic API key, pasted once and kept in the device's secure storage (DeviceSecrets); the field never shows a
    //     stored key and the panel never logs one; Remove forgets it.
    //   - Play the tour's first step (the walking skeleton's voiced step, TourStepVoice, until the hero's tour button is built).
    // Development builds only (TileStories.DevTools); a release build has no such panel. Developer English, no visitor words.
    public sealed class DevSettingsPanel : VisualElement
    {
        private static readonly Color Dim = new Color(1f, 1f, 1f, 0.6f);
        private static readonly Color Good = new Color(0.62f, 0.86f, 0.70f, 1f);

        private readonly ISecretStore _secrets;
        private readonly ISessionExport _export;
        private readonly Func<StudySession> _session;
        private readonly Func<IReadOnlyList<string>> _newVisitor;
        private readonly ScrollView _scroll;
        private readonly TextField _keyField;
        private readonly Label _status;
        private readonly VisualElement _newVisitorRow, _confirmRow;

        public override VisualElement contentContainer => _scroll != null ? _scroll.contentContainer : this;

        public TextField KeyField => _keyField;
        public Label Status => _status;
        public Button SaveButton { get; }
        public Button RemoveButton { get; }
        public Button CloseButton { get; }
        public Button TourStepButton { get; }

        // The Study section's parts
        public Label SessionLine { get; }
        public Label ConsentLine { get; }
        public Label AdaptiveLine { get; }
        public Label StudyStatus { get; }
        public Button ConsentYesButton { get; }
        public Button ConsentNoButton { get; }
        public Button AdaptiveOnButton { get; }
        public Button AdaptiveOffButton { get; }
        public Button NewVisitorButton { get; }
        public Button StartAgainButton { get; }
        public Button CancelButton { get; }
        public Button ExportButton { get; }

        // secrets: where the Ask key goes. export, session, newVisitor: the app's own unless a test hands its own
        public DevSettingsPanel(ISecretStore secrets, ISessionExport export = null, Func<StudySession> session = null,
            Func<IReadOnlyList<string>> newVisitor = null)
        {
            _secrets = secrets;
            _export = export ?? SessionExports.Open();
            _session = session ?? (() => AppMetrics.Session);
            _newVisitor = newVisitor ?? AppStudy.NewVisitor;
            name = "dev-settings";
            style.position = Position.Absolute;
            style.left = 12; style.right = 12; style.top = 72;
            // - taller than a phone in landscape: the panel never passes the screen, its content scrolls
            RegisterCallback<AttachToPanelEvent>(_ => parent?.RegisterCallback<GeometryChangedEvent>(__ => FitTheScreen()));
            RegisterCallback<GeometryChangedEvent>(_ => FitTheScreen());
            style.backgroundColor = new Color(0.08f, 0.09f, 0.12f, 1f);   // opaque: the wall's labels never read through the settings
            SetRadius(this, 14);
            var scroll = new ScrollView(ScrollViewMode.Vertical) { name = "dev-settings-scroll" };
            scroll.contentContainer.style.paddingLeft = 16; scroll.contentContainer.style.paddingRight = 16;
            scroll.contentContainer.style.paddingTop = 14; scroll.contentContainer.style.paddingBottom = 14;
            hierarchy.Add(scroll);
            _scroll = scroll;

            var head = Row("dev-settings-head", 0);
            var title = Text("Developer settings", 17, FontStyle.Bold, Color.white);
            title.style.flexGrow = 1;
            head.Add(title);
            CloseButton = Action("Close", "dev-settings-close", () => style.display = DisplayStyle.None);
            CloseButton.style.flexGrow = 0; CloseButton.style.minWidth = 88;
            head.Add(CloseButton);
            Add(head);
            Add(Text("Development builds only. A release build has no such panel.", 12, FontStyle.Normal, Dim));

            // ---- Study ----
            Add(Section("Study"));
            SessionLine = Text("", 20, FontStyle.Bold, Color.white);
            SessionLine.name = "study-session";
            Add(SessionLine);

            var consent = Row("study-consent", 10);
            ConsentLine = RowLabel("study-consent-line");
            consent.Add(ConsentLine);
            ConsentYesButton = Action("Yes", "study-consent-yes", () => AnswerConsent(true));
            ConsentNoButton = Action("No", "study-consent-no", () => AnswerConsent(false));
            consent.Add(ConsentYesButton); consent.Add(ConsentNoButton);
            Add(consent);
            Add(Text("Yes starts a session and its file. No writes nothing.", 12, FontStyle.Normal, Dim));

            var adaptive = Row("study-adaptive", 10);
            AdaptiveLine = RowLabel("study-adaptive-line");
            adaptive.Add(AdaptiveLine);
            AdaptiveOnButton = Action("On", "study-adaptive-on", () => SetAdaptive(true));
            AdaptiveOffButton = Action("Off", "study-adaptive-off", () => SetAdaptive(false));
            adaptive.Add(AdaptiveOnButton); adaptive.Add(AdaptiveOffButton);
            Add(adaptive);
            Add(Text("Recorded on every event. Kept by New visitor.", 12, FontStyle.Normal, Dim));

            _newVisitorRow = Row("study-new-visitor-row", 12);
            NewVisitorButton = Action("New visitor", "study-new-visitor", AskNewVisitor);
            _newVisitorRow.Add(NewVisitorButton);
            Add(_newVisitorRow);

            _confirmRow = new VisualElement { name = "study-confirm" };
            _confirmRow.style.marginTop = 12;
            _confirmRow.Add(Text("Start again? This visitor's answers, searches, picks and consent are cleared. Downloads and session files stay.", 13,
                FontStyle.Normal, Color.white));
            var confirmButtons = Row("study-confirm-buttons", 8);
            StartAgainButton = Action("Start again", "study-start-again", StartAgain);
            CancelButton = Action("Cancel", "study-cancel", () => ShowConfirm(false));
            confirmButtons.Add(StartAgainButton); confirmButtons.Add(CancelButton);
            _confirmRow.Add(confirmButtons);
            Add(_confirmRow);

            var exportRow = Row("study-export-row", 8);
            ExportButton = Action("Export sessions", "study-export", ExportSessions);
            exportRow.Add(ExportButton);
            Add(exportRow);

            StudyStatus = Text("", 13, FontStyle.Normal, Good);
            StudyStatus.name = "study-status";
            StudyStatus.style.marginTop = 8;
            Add(StudyStatus);

            // ---- Ask ----
            Add(Section("Ask: Anthropic API key"));
            Add(Text("Kept encrypted in this device's keystore, never in the build, git or a log. Unused until the guide's Ask.", 12,
                FontStyle.Normal, Dim));

            _keyField = new TextField { name = "ask-key-field", isPasswordField = true, maskChar = '*' };
            _keyField.style.marginTop = 8; _keyField.style.marginLeft = 0; _keyField.style.marginRight = 0;
            Add(_keyField);

            var row = Row("ask-key-buttons", 8);
            SaveButton = Action("Save key", "ask-key-save", SaveKey);
            RemoveButton = Action("Remove key", "ask-key-remove", RemoveKey);
            row.Add(SaveButton); row.Add(RemoveButton);
            Add(row);

            _status = Text("", 13, FontStyle.Normal, Good);
            _status.name = "ask-key-status";
            _status.style.marginTop = 10;
            Add(_status);

            // ---- Guide ----
            Add(Section("Guide: the tour's first step"));
            Add(Text("Says the first step of the wall's first written tour from the voice pack, its caption following the voice.", 12,
                FontStyle.Normal, Dim));
            TourStepButton = Action("Play the tour's first step", "tour-step-play", PlayTourStep);
            TourStepButton.style.marginTop = 8;
            Add(TourStepButton);
            ShowConfirm(false);
            Refresh();
        }

        // The room below the panel's top, less a margin: its tallest
        private void FitTheScreen()
        {
            if (parent == null) return;
            float room = parent.layout.height - resolvedStyle.top - ScreenMargin;
            if (room > 0f && !Mathf.Approximately(room, style.maxHeight.value.value)) style.maxHeight = room;
        }
        private const float ScreenMargin = 12f;

        // ---- Study ----

        // Answer the consent for the participant: Yes opens the session and its file, No writes nothing
        public void AnswerConsent(bool yes)
        {
            var session = _session();
            if (session == null) return;
            session.Answer(yes);
            StudyStatus.text = yes ? "Session " + session.SessionId + " is recording." : "Consent declined: nothing is recorded.";
            Refresh();
        }

        // Set the researcher's adaptation switch (read at each event)
        public void SetAdaptive(bool on)
        {
            var session = _session();
            if (session == null) return;
            session.Adaptation = on;
            StudyStatus.text = "Adaptive " + (on ? "On" : "Off") + ".";
            Refresh();
        }

        // New visitor asks once before it clears anything
        public void AskNewVisitor()
        {
            StudyStatus.text = "";
            ShowConfirm(true);
        }

        // The confirm's Start again: forget the visitor (VisitorReset through the app's slices)
        public void StartAgain()
        {
            ShowConfirm(false);
            _newVisitor();
            StudyStatus.text = "New visitor: the last visitor's state is cleared.";
            Refresh();
        }

        // Hand every session file to the device's share sheet (the Editor logs the folder)
        public void ExportSessions()
        {
            var session = _session();
            if (session == null) return;
            var files = SessionExportRule.Files(session.Sink.Listing());
            if (files.Count == 0) { StudyStatus.text = "No session file yet."; return; }
            bool shared = _export.Share(session.Sink.Folder, files);
            StudyStatus.text = shared ? files.Count + (files.Count == 1 ? " session file" : " session files") + " handed to share."
                : "This device could not share the files.";
        }

        private void ShowConfirm(bool confirm)
        {
            _confirmRow.style.display = confirm ? DisplayStyle.Flex : DisplayStyle.None;
            _newVisitorRow.style.display = confirm ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // Show the session, the consent, the switch and the files as they are now; and whether a key is stored (never the key)
        public void Refresh()
        {
            _status.text = _secrets.Has(SecretNames.AskApiKey) ? "A key is stored on this device." : "No key stored.";
            var session = _session();
            if (session == null)
            {
                SessionLine.text = "no session";
                ConsentLine.text = "Consent";
                AdaptiveLine.text = "Adaptive";
                ExportButton.text = "Export sessions";
                return;
            }
            SessionLine.text = (session.SessionId == "" ? "no session" : session.SessionId) + "   ·   " + session.Stamp;
            ConsentLine.text = "Consent: " + (session.Consent == ConsentAnswer.Yes ? "Yes" : session.Consent == ConsentAnswer.No ? "No" : "Not asked");
            AdaptiveLine.text = "Adaptive: " + (session.Adaptation ? "On" : "Off");
            int files = SessionExportRule.Files(session.Sink.Listing()).Count;
            ExportButton.text = "Export sessions (" + files + (files == 1 ? " file)" : " files)");
            Mark(ConsentYesButton, session.Consent == ConsentAnswer.Yes);
            Mark(ConsentNoButton, session.Consent == ConsentAnswer.No);
            Mark(AdaptiveOnButton, session.Adaptation);
            Mark(AdaptiveOffButton, !session.Adaptation);
        }

        // ---- Guide and Ask ----

        // Close the panel and say the tour's first step (the scene's TourStepVoice); a scene without one says so
        public void PlayTourStep()
        {
            var voice = UnityEngine.Object.FindAnyObjectByType<TourStepVoice>();
            if (voice == null) { _status.text = "This scene has no tour step."; return; }
            style.display = DisplayStyle.None;
            voice.PlayFirstStep();
        }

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

        // ---- the panel's parts ----

        private static Label Text(string text, int size, FontStyle weight, Color colour)
        {
            var label = new Label(text);
            label.style.fontSize = size;
            label.style.unityFontStyleAndWeight = weight;
            label.style.color = colour;
            label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }

        private static Label Section(string text)
        {
            var title = Text(text, 14, FontStyle.Bold, Color.white);
            title.style.marginTop = 18;
            title.style.paddingTop = 12;
            title.style.borderTopWidth = 1;
            title.style.borderTopColor = new Color(1f, 1f, 1f, 0.16f);
            return title;
        }

        private static VisualElement Row(string id, float marginTop)
        {
            var row = new VisualElement { name = id };
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginTop = marginTop;
            return row;
        }

        private static Label RowLabel(string id)
        {
            var label = Text("", 15, FontStyle.Normal, Color.white);
            label.name = id;
            label.style.flexGrow = 2;
            label.style.flexBasis = 0;
            return label;
        }

        private static Button Action(string text, string id, System.Action onClick)
        {
            var button = new Button(onClick) { text = text, name = id };
            button.style.flexGrow = 1;
            button.style.flexBasis = 0;
            button.style.height = 44;
            return button;
        }

        // The picked option of a pair: a brighter edge (never colour alone: the line beside it says the value in words)
        private static void Mark(Button button, bool picked)
        {
            float w = picked ? 2f : 0f;
            button.style.borderTopWidth = w; button.style.borderBottomWidth = w; button.style.borderLeftWidth = w; button.style.borderRightWidth = w;
            var c = picked ? Good : Color.clear;
            button.style.borderTopColor = c; button.style.borderBottomColor = c; button.style.borderLeftColor = c; button.style.borderRightColor = c;
        }

        private static void SetRadius(VisualElement e, float r)
        {
            e.style.borderTopLeftRadius = r; e.style.borderTopRightRadius = r;
            e.style.borderBottomLeftRadius = r; e.style.borderBottomRightRadius = r;
        }
    }
}
