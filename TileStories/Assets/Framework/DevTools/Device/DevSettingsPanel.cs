using System;
using System.Collections.Generic;
using System.Globalization;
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
    //     sessions (the session files handed to the device's share sheet); End the visit and the surveys' status (StudySurveySection).
    //   - Network: the phone's reading, the stand-in (Phone's own, Wi-Fi, Mobile data, Slow, Offline: AppNetwork.Service.StandIn), the
    //     notice now and its tap (OK / the mark), what waits to be sent.
    //   - Packs: the visit pack's row as Settings shows it (DownloadsView), the source (every medium installed, or the stand-in download:
    //     its size and rate), the free space (the phone's or a stand-in short of room), the Wi-Fi rule now.
    //   - Device: the phone's tier, measured by the warm-up or from the phone's memory, and the warm-up's median frame time.
    //   - Wall session: lose and find the wall, a phone without AR, the AR session's state (WallSessionSection).
    //   - Tracking spike, Frame time, Contrast capture (the tablet session's measures, T4): TrackingSpikeSection, FrameRunSection,
    //     ContrastCaptureSection; each writes its lines to the log (adb logcat -s TileStories).
    //   - Logs: one switch per LogDomain (DevLog.Enabled: the detail lines, off by default).
    //   - Ask's Anthropic API key and the live voice's Azure key + region, each pasted once and kept in the device's secure storage
    //     (DeviceSecrets, SecretKeySection); a field never shows a stored key and the panel never logs one; Remove forgets it.
    //   - Media spike (M2a5 part 1, temporary): a video, a picture and a sound from Addressables groups, timed (MediaSpikeSection).
    //   - Start the tour: the wall's first written tour, from its start (GuideTourHost), until the hero's tour button is built.
    // Development builds only (TileStories.DevTools); a release build has no such panel. Developer English, no visitor words.
    public sealed class DevSettingsPanel : VisualElement
    {
        private static readonly Color Dim = new Color(1f, 1f, 1f, 0.6f);
        private static readonly Color Good = new Color(0.62f, 0.86f, 0.70f, 1f);

        private readonly ISecretStore _secrets;
        private readonly ISessionExport _export;
        private readonly Func<StudySession> _session;
        private readonly Func<IReadOnlyList<string>> _newVisitor;
        private readonly Func<NetworkService> _network;
        private readonly ScrollView _scroll;
        private readonly VisualElement _newVisitorRow, _confirmRow;

        public override VisualElement contentContainer => _scroll != null ? _scroll.contentContainer : this;

        // Ask's key (the first) and the live voice's Azure key + region
        public SecretKeySection AskKey { get; }
        public SecretKeySection VoiceKey { get; }
        public TextField KeyField => AskKey.KeyField;
        public Label Status => AskKey.Status;
        public Button SaveButton => AskKey.SaveButton;
        public Button RemoveButton => AskKey.RemoveButton;
        public Button CloseButton { get; }
        public Button TourButton { get; }
        // The Media spike section (M2a5 part 1): the video from an Addressables group, played on the tablet
        public MediaSpikeSection MediaSpike { get; }
        // The tablet session's measures (T4): the tracking log, the frame-time runs, the contrast capture
        public TrackingSpikeSection TrackingSpike { get; }
        // The wall's AR session: lose and find the wall, a phone without AR (M3c)
        public WallSessionSection ArSession { get; }
        public FrameRunSection FrameRun { get; }
        public ContrastCaptureSection ContrastCapture { get; }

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
        public StudySurveySection Surveys { get; }

        // The Network section's parts: the phone's reading, the stand-in's five buttons (Phone's own first), the notice and its tap,
        // the outbox's waiting count
        private static readonly (string Label, NetState? State)[] StandIns =
        {
            ("Phone's own", null), ("Wi-Fi", NetState.Wifi), ("Mobile data", NetState.Mobile), ("Slow", NetState.Slow), ("Offline", NetState.Offline),
        };
        public Label PhoneLine { get; }
        public Label NoticeLine { get; }
        public Label OutboxLine { get; }
        public Button TapButton { get; }
        public List<Button> StandInButtons { get; } = new List<Button>();

        // The Packs section: the visit pack's row, the source's and the free space's stand-ins, the lines saying them; the Device line
        public DownloadsView Downloads { get; }
        public Label PackSourceLine { get; }
        public Label PackSpaceLine { get; }
        public Label PackRuleLine { get; }
        public Button StandInOnButton { get; }
        public Button StandInOffButton { get; }
        public Button SpacePhoneButton { get; }
        public Button SpaceShortButton { get; }
        public Label TierLine { get; }
        // The 6 cm ruler (WP-122) and its line (the dpi read)
        public const int RulerCm = 6;
        public VisualElement Ruler { get; }
        public Label RulerLine { get; }

        // The free-space stand-in: short of room for a stand-in pack (20 MB free)
        public const long ShortSpaceBytes = 20L * 1024 * 1024;

        // The Logs section: one switch per LogDomain (DevLog.Enabled) and the line naming the ones on
        public Dictionary<LogDomain, Button> LogButtons { get; } = new Dictionary<LogDomain, Button>();
        public Label LogsLine { get; }

        // secrets: where the Ask key goes. export, session, newVisitor, network: the app's own unless a test hands its own
        public DevSettingsPanel(ISecretStore secrets, ISessionExport export = null, Func<StudySession> session = null,
            Func<IReadOnlyList<string>> newVisitor = null, Func<NetworkService> network = null)
        {
            _network = network ?? (() => AppNetwork.Service);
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

            Surveys = new StudySurveySection();
            Add(Surveys);

            var exportRow = Row("study-export-row", 8);
            ExportButton = Action("Export sessions", "study-export", ExportSessions);
            exportRow.Add(ExportButton);
            Add(exportRow);

            StudyStatus = Text("", 13, FontStyle.Normal, Good);
            StudyStatus.name = "study-status";
            StudyStatus.style.marginTop = 8;
            Add(StudyStatus);

            // ---- Network ----
            Add(Section("Network"));
            PhoneLine = Text("", 15, FontStyle.Normal, Color.white);
            PhoneLine.name = "net-phone";
            Add(PhoneLine);
            Add(Text("Stand-in (overrides the phone's reading, never the rule):", 12, FontStyle.Normal, Dim));
            var standIn = Row("net-stand-in", 6);
            standIn.style.flexWrap = Wrap.Wrap;
            foreach (var (label, state) in StandIns)
            {
                var button = Action(label, "net-stand-in-" + (state.HasValue ? state.Value.ToString().ToLowerInvariant() : "phone"), () => SetStandIn(state));
                button.style.flexBasis = new Length(30, LengthUnit.Percent);
                button.style.minWidth = 80;
                button.style.marginTop = 4;
                standIn.Add(button);
                StandInButtons.Add(button);
            }
            Add(standIn);
            var notice = Row("net-notice", 10);
            NoticeLine = RowLabel("net-notice-line");
            notice.Add(NoticeLine);
            TapButton = Action("Tap (OK / mark)", "net-tap", TapNotice);
            notice.Add(TapButton);
            Add(notice);
            Add(Text("The notice: None · Banner · Mark · Back online. Its look is M2a6's.", 12, FontStyle.Normal, Dim));
            OutboxLine = Text("", 15, FontStyle.Normal, Color.white);
            OutboxLine.name = "net-outbox";
            OutboxLine.style.marginTop = 8;
            Add(OutboxLine);

            // ---- Packs ----
            Add(Section("Packs"));
            Add(Text("The visit pack as Settings shows it:", 12, FontStyle.Normal, Dim));
            var plate = new VisualElement { name = "packs-plate" };
            plate.AddToClassList(DownloadsView.Block + "-plate");
            TsSurface.Wear(plate, "card");
            ThemeController.Apply(plate);
            Downloads = new DownloadsView() { First = true };
            plate.Add(Downloads);
            Add(plate);
            PackSourceLine = Text("", 15, FontStyle.Normal, Color.white);
            PackSourceLine.name = "packs-source";
            PackSourceLine.style.marginTop = 8;
            Add(PackSourceLine);
            var source = Row("packs-stand-in", 6);
            StandInOnButton = Action("Stand-in download", "packs-stand-in-on", () => SetPackStandIn(true));
            StandInOffButton = Action("Installed", "packs-stand-in-off", () => SetPackStandIn(false));
            source.Add(StandInOnButton); source.Add(StandInOffButton);
            Add(source);
            PackSpaceLine = Text("", 15, FontStyle.Normal, Color.white);
            PackSpaceLine.name = "packs-space";
            PackSpaceLine.style.marginTop = 8;
            Add(PackSpaceLine);
            var space = Row("packs-space-stand-in", 6);
            SpacePhoneButton = Action("Phone's free space", "packs-space-phone", () => SetFreeSpace(null));
            SpaceShortButton = Action("20 MB free", "packs-space-short", () => SetFreeSpace(ShortSpaceBytes));
            space.Add(SpacePhoneButton); space.Add(SpaceShortButton);
            Add(space);
            PackRuleLine = Text("", 15, FontStyle.Normal, Color.white);
            PackRuleLine.name = "packs-rule";
            PackRuleLine.style.marginTop = 8;
            Add(PackRuleLine);
            Add(Text("A release build keeps every medium installed: the pack reads On your phone and is never offered. The network: the stand-ins above.", 12,
                FontStyle.Normal, Dim));

            // ---- Device ----
            Add(Section("Device"));
            TierLine = Text("", 15, FontStyle.Normal, Color.white);
            TierLine.name = "device-tier";
            Add(TierLine);
            Add(Text("Measured from the frames' work in the first seconds; too few frames (the Editor), the phone's memory decides.", 12,
                FontStyle.Normal, Dim));
            // - the 6 cm ruler (WP-122): a bar 6 cm wide in dp (1 dp = 1/160 inch, AppFormatHost); measured with a real ruler on the tablet it
            //   proves Screen.dpi, which every size in cm on the screen reads (a wall panel opens at 6 cm)
            Ruler = new VisualElement { name = "device-ruler" };
            Ruler.style.width = (float)(RulerCm * AppFormatHost.DpPerInch / 2.54);
            Ruler.style.height = RulerCm * 2;
            Ruler.style.marginTop = RulerCm;
            Ruler.style.backgroundColor = Color.white;
            Add(Ruler);
            RulerLine = Text("", 12, FontStyle.Normal, Dim);
            RulerLine.name = "device-ruler-line";
            RulerLine.text = "This bar is " + RulerCm + " cm wide (Screen.dpi " + Screen.dpi.ToString("0", CultureInfo.InvariantCulture)
                + ", the app reads " + AppFormatHost.DpiNow.ToString("0", CultureInfo.InvariantCulture) + "): measure it with a real ruler.";
            Add(RulerLine);

            // ---- the wall's AR session (M3c): lose / find, a phone without AR ----
            Add(Section("Wall session"));
            ArSession = new WallSessionSection();
            Add(ArSession);

            // ---- the tablet session's measures (T4) ----
            Add(Section("Tracking spike"));
            TrackingSpike = new TrackingSpikeSection(() => parent, () => this);
            Add(TrackingSpike);
            Add(Section("Frame time"));
            FrameRun = new FrameRunSection(() => parent, () => this);
            Add(FrameRun);
            Add(Section("Contrast capture"));
            ContrastCapture = new ContrastCaptureSection(() => parent);
            Add(ContrastCapture);

            // ---- Logs ----
            Add(Section("Logs"));
            Add(Text("Detail lines per domain (adb logcat -s TileStories). Off by default; summaries, warnings and errors always show.", 12,
                FontStyle.Normal, Dim));
            var logs = Row("logs-domains", 6);
            logs.style.flexWrap = Wrap.Wrap;
            foreach (LogDomain domain in Enum.GetValues(typeof(LogDomain)))
            {
                if (domain == LogDomain.None) continue;
                var button = Action(domain == LogDomain.Lod ? "LOD" : domain.ToString(), "logs-" + domain.ToString().ToLowerInvariant(), () => ToggleLog(domain));
                button.style.flexBasis = new Length(30, LengthUnit.Percent);
                button.style.minWidth = 80;
                button.style.marginTop = 4;
                logs.Add(button);
                LogButtons[domain] = button;
            }
            Add(logs);
            LogsLine = Text("", 13, FontStyle.Normal, Color.white);
            LogsLine.name = "logs-line";
            LogsLine.style.marginTop = 6;
            Add(LogsLine);
            // - the notice's timers move it while the panel is open
            schedule.Execute(RefreshNetwork).Every(250);

            // ---- Ask ----
            Add(Section("Ask: Anthropic API key"));
            Add(Text("Kept encrypted in this device's keystore, never in the build, git or a log. Unused until the guide's Ask.", 12,
                FontStyle.Normal, Dim));

            AskKey = new SecretKeySection(_secrets, SecretNames.AskApiKey, "ask-key");
            Add(AskKey);

            // ---- the guide's live voice ----
            Add(Section("Guide: Azure speech key (the live voice)"));
            Add(Text("Says the lines the voice pack lacks, in the set's voice. Kept encrypted in this device's keystore, never in the build, " +
                "git or a log. Region: the Azure resource's, e.g. westeurope.", 12, FontStyle.Normal, Dim));
            VoiceKey = new SecretKeySection(_secrets, SecretNames.AzureSpeechKey, "voice-key", (SecretNames.AzureSpeechRegion, "Region"));
            Add(VoiceKey);

            // ---- Guide ----
            Add(Section("Guide: the tour"));
            Add(Text("Starts the wall's first written tour from its start: each step said by the guide's voice, its caption following the voice.", 12,
                FontStyle.Normal, Dim));
            TourButton = Action("Start the tour", "tour-start", StartTour);
            TourButton.style.marginTop = 8;
            Add(TourButton);
            // ---- Media spike (M2a5 part 1, temporary) ----
            Add(Section("Media spike"));
            MediaSpike = new MediaSpikeSection(() => parent);
            Add(MediaSpike);

            ShowConfirm(false);
            Refresh();
            RefreshNetwork();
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
            // - the path in the log too: `adb pull` reaches the files when the share sheet cannot
            TsLog.Info("[Study] export " + files.Count + " session file(s) from " + session.Sink.Folder);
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
            AskKey.Refresh();
            VoiceKey.Refresh();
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

        // ---- Packs and Device ----

        // The dev panel's stand-in download on (a development build) or every medium installed
        public void SetPackStandIn(bool on)
        {
            AppPacksHost.StandIn(on);
            Downloads.Draw();
            RefreshNetwork();
        }

        // The free space's stand-in (null: the phone's own)
        public void SetFreeSpace(long? bytes)
        {
            if (AppPacksHost.Space != null) AppPacksHost.Space.StandIn = bytes;
            Downloads.Draw();
            RefreshNetwork();
        }

        // The pack's source, the free space, the Wi-Fi rule and the tier as they are now
        public void RefreshPacks()
        {
            var pack = AppPacks.Service;
            var stand = pack != null ? pack.Source as StandInPackSource : null;
            PackSourceLine.text = pack == null ? "Source: no pack service"
                : stand != null ? "Source: stand-in, " + DownloadsView.Mb(stand.Bytes) + ", 10 % every " + stand.StepS.ToString("0.0#", CultureInfo.InvariantCulture) + " s"
                : "Source: every medium installed (On your phone)";
            Mark(StandInOnButton, stand != null);
            Mark(StandInOffButton, pack != null && stand == null);
            var space = AppPacksHost.Space;
            long? free = space != null ? space.FreeBytes : null;
            PackSpaceLine.text = "Free space: " + (free.HasValue ? DownloadsView.Mb(free.Value) : "not known") + (space != null && space.StandIn.HasValue ? " (stand-in)" : " (the phone's)");
            Mark(SpacePhoneButton, space != null && !space.StandIn.HasValue);
            Mark(SpaceShortButton, space != null && space.StandIn.HasValue);
            PackRuleLine.text = pack == null ? "" : "Wi-Fi rule: " + (pack.AnyNetwork ? "On any network" : "On Wi-Fi only") + " · now " + NetName(pack.Network)
                + (pack.MayLoad ? ": it may download" : ": it waits") + "\nState: " + PackRule.Name(pack.State) + " · " + PackRule.Percent(pack.Got) + " %";
            var tier = AppDevice.State;
            TierLine.text = "Tier: " + tier.Tier + (tier.Measured ? " (measured)" : " (from the phone's memory, " + AppDevice.Hint.RamMb + " MB)")
                + (AppDevice.Warming ? " · warming up"
                    : " · warm-up: " + AppDevice.WarmupFrames + " frames" + (AppDevice.WarmupFrames > 0 ? ", median " + AppDevice.WarmupMedianMs.ToString("0.0", CultureInfo.InvariantCulture) + " ms" : ""));
        }

        // ---- Network and Logs ----

        // The stand-in for the phone's network (null: the phone's own); the rule follows it at once
        public void SetStandIn(NetState? state)
        {
            var network = _network();
            if (network == null) return;
            network.StandIn = state;
            RefreshNetwork();
        }

        // The notice's tap: OK folds the banner to the mark, the mark opens the banner again
        public void TapNotice()
        {
            _network()?.Tap();
            RefreshNetwork();
        }

        // One domain's detail lines on or off
        public void ToggleLog(LogDomain domain)
        {
            DevLog.Enabled ^= domain;
            RefreshNetwork();
        }

        // The network, the notice, the outbox and the log switches as they are now
        public void RefreshNetwork()
        {
            var network = _network();
            PhoneLine.text = network == null ? "The phone: no network service"
                : "The phone: " + NetName(network.Phone) + (network.StandIn.HasValue ? "\nNow: " + NetName(network.State) + " (stand-in)" : "");
            NoticeLine.text = "Notice: " + (network == null ? "None" : NoticeName(network.Notice));
            for (int i = 0; i < StandIns.Length; i++) Mark(StandInButtons[i], network != null && network.StandIn == StandIns[i].State);
            var outbox = AppNetwork.Outbox;
            OutboxLine.text = "Waiting to send: " + (outbox != null ? outbox.Waiting.Count : 0);
            var on = new List<string>();
            foreach (var pair in LogButtons)
            {
                bool lit = DevLog.IsOn(pair.Key);
                Mark(pair.Value, lit);
                if (lit) on.Add(pair.Value.text);
            }
            LogsLine.text = "Detail on: " + (on.Count == 0 ? "none" : string.Join(", ", on));
            RefreshPacks();
        }

        private static string NetName(NetState state) =>
            state == NetState.Wifi ? "Wi-Fi" : state == NetState.Mobile ? "Mobile data" : state == NetState.Slow ? "Slow" : "Offline";

        private static string NoticeName(NetNotice notice) =>
            notice == NetNotice.Banner ? "Banner" : notice == NetNotice.Mark ? "Mark" : notice == NetNotice.Back ? "Back online" : "None";

        // ---- Guide and Ask ----

        // Close the panel and start the wall's first written tour (the scene's GuideTourHost); a scene without one says so
        public void StartTour()
        {
            var host = UnityEngine.Object.FindAnyObjectByType<GuideTourHost>();
            if (host == null) { Status.text = "This scene has no tour host."; return; }
            style.display = DisplayStyle.None;
            host.StartTour();
        }

        // Keep the pasted Ask key and empty the field; a blank field stores nothing
        public void SaveKey() => AskKey.Save();

        // Forget the stored Ask key
        public void RemoveKey() => AskKey.Remove();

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

        // The picked option: a thicker bright edge and a bold label (never colour alone; the line beside it says the value in words)
        private static void Mark(Button button, bool picked)
        {
            float w = picked ? 3f : 0f;
            button.style.borderTopWidth = w; button.style.borderBottomWidth = w; button.style.borderLeftWidth = w; button.style.borderRightWidth = w;
            var c = picked ? Good : Color.clear;
            button.style.borderTopColor = c; button.style.borderBottomColor = c; button.style.borderLeftColor = c; button.style.borderRightColor = c;
            button.style.unityFontStyleAndWeight = picked ? FontStyle.Bold : FontStyle.Normal;
        }

        private static void SetRadius(VisualElement e, float r)
        {
            e.style.borderTopLeftRadius = r; e.style.borderTopRightRadius = r;
            e.style.borderBottomLeftRadius = r; e.style.borderBottomRightRadius = r;
        }
    }
}
