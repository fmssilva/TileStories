using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The ONE blocking popup kind: EditorDecision (a question the caller must wait for).
    // A real dialog cannot be clicked by a test, so every test here sets EditorDecision.Responder:
    // it receives the exact question and "clicks" one button. Everything else is REAL: a real
    // POIEditorToolWindow, a real rig of GameObjects in the test scene, real config files on disk
    // (under the project's Temp/ folder, never the shipped config), the real Clear Rig /
    // Load & Populate / Delete POI / unverify / Play / Build gate code. Rule under test: EVERY
    // button of EVERY question does exactly what its label says -- one test per button.
    [Category("PoiEditor")]
    public class EditorDecisionTests
    {
        // The generic tests' own question (the registered ones are the framework's: EditorQuestions.All)
        [EditorQuestion] internal const string TestQuestion = "test-question";

        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string TempDir = Path.GetFullPath("Temp/__EditorDecisionTests");

        private readonly List<DecisionRequest> _asked = new List<DecisionRequest>();
        private DecisionAnswer _answer;
        private POIEditorToolWindow _window;
        private GameObject _anchor;
        private bool _unverifyWasHidden;

        [SetUp]
        public void SetUp()
        {
            _asked.Clear();
            _answer = DecisionAnswer.Cancel;
            EditorDecision.Responder = request => { _asked.Add(request); return _answer; };
            _unverifyWasHidden = EditorNotice.IsHidden(NoticeKeys.UnverifyPosition);
            EditorNotice.Unhide(NoticeKeys.UnverifyPosition);
            EditorNotice.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            EditorDecision.Responder = null;
            if (_unverifyWasHidden) EditorNotice.Hide(NoticeKeys.UnverifyPosition);
            else EditorNotice.Unhide(NoticeKeys.UnverifyPosition);
            EditorNotice.Clear();
            if (_window != null) UnityEngine.Object.DestroyImmediate(_window);
            if (_anchor != null) UnityEngine.Object.DestroyImmediate(_anchor);
            if (Directory.Exists(TempDir)) Directory.Delete(TempDir, true);
        }

        // ---------- the one mapping ----------

        // Unity returns 1 for the Cancel button AND for Esc / closing the dialog, so slot 1 is
        // Cancel for every question: pressing Esc must never discard work or start a build.
        [Test]
        public void Resolve_EscAndAnythingUnexpected_Cancel_AndSlot2OnlyWhenOffered()
        {
            Assert.AreEqual(DecisionAnswer.Confirm, EditorDecision.Resolve(0, hasAlternative: true));
            Assert.AreEqual(DecisionAnswer.Cancel, EditorDecision.Resolve(1, hasAlternative: true), "slot 1 = Cancel button / Esc / X");
            Assert.AreEqual(DecisionAnswer.Alternative, EditorDecision.Resolve(2, hasAlternative: true));
            Assert.AreEqual(DecisionAnswer.Cancel, EditorDecision.Resolve(2, hasAlternative: false),
                "a stray slot 2 on a two-button question (the build gate) must never let the action go on");
            Assert.AreEqual(DecisionAnswer.Cancel, EditorDecision.Resolve(-1, hasAlternative: true), "anything unexpected cancels");
        }

        [Test]
        public void Ask_HandsTheResponderTheExactQuestion_AndReturnsItsAnswer()
        {
            _answer = DecisionAnswer.Alternative;
            var answer = EditorDecision.Ask(TestQuestion, "Title", "Message", "Do it", alternativeLabel: "Other way");

            Assert.AreEqual(DecisionAnswer.Alternative, answer);
            Assert.AreEqual(1, _asked.Count);
            Assert.AreEqual("Title", _asked[0].Title);
            Assert.AreEqual("Message", _asked[0].Message);
            Assert.AreEqual("Do it", _asked[0].ConfirmLabel);
            Assert.AreEqual("Other way", _asked[0].AlternativeLabel);
        }

        [Test]
        public void AScriptedClickOnAButtonThatWasNotOffered_IsACancel()
        {
            _answer = DecisionAnswer.Alternative;
            Assert.AreEqual(DecisionAnswer.Cancel, EditorDecision.Ask(TestQuestion, "t", "m", "Do it"),
                "a two-button question has no Alternative: the seam can do no more than a real click");
        }

        [Test]
        public void AHiddenQuestion_AnswersConfirm_WithoutBeingAsked_AndTheResetMenuBringsItBack()
        {
            EditorNotice.Hide(NoticeKeys.UnverifyPosition);
            Assert.AreEqual(DecisionAnswer.Confirm,
                EditorDecision.Ask(TestQuestion, "t", "m", "Yes", dontAskAgainKey: NoticeKeys.UnverifyPosition));
            Assert.IsEmpty(_asked, "a question the developer chose never to see again must not be shown");

            typeof(EditorNotice).GetMethod("ResetHiddenMessages", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
            EditorDecision.Ask(TestQuestion, "t", "m", "Yes", dontAskAgainKey: NoticeKeys.UnverifyPosition);
            Assert.AreEqual(1, _asked.Count, "after TileStories > Reset Hidden Messages it is asked again");
        }


        // ---------- unattended: every question answers its safe default ----------

        // Every registered question (D1-D10, by id), unattended and with no Responder: nothing is saved, deleted, cleared, unlocked,
        // reloaded or built -- the files and the scene stay as they were -- and exactly one log line names the question
        [Test]
        public void Unattended_EveryDecisionReturnsItsSafeDefault()
        {
            Assert.IsTrue(EditorAutomation.Unattended, "precondition: the run hook armed this run (TestRunBoundary)");
            EditorDecision.Responder = null;
            var scenarios = new Dictionary<string, Action>
            {
                [POIEditorToolWindow.PlayGateQuestion] = () =>
                {
                    WindowOnTempFiles();
                    var rig = RigWithMovedMarkerAndUnsavedEdit();
                    string before = FolderText(SourcePath);
                    Assert.IsFalse(POIEditorToolWindow.PromptBeforePlayOrBuild(false, _window), "Play is not entered");
                    Assert.AreEqual(2, rig.childCount, "no stand-in cleared");
                    Assert.AreEqual(before, FolderText(SourcePath), "nothing saved");
                    Assert.IsTrue(Unsaved, "the unsaved edit is still unsaved");
                },
                [POIEditorToolWindow.BuildGateQuestion] = () =>
                {
                    WindowOnTempFiles();
                    var rig = RigWithMovedMarkerAndUnsavedEdit();
                    string before = FolderText(SourcePath);
                    var e = Assert.Throws<BuildFailedException>(POIEditorRigBuildCheck.StopIfRigHoldsMarkers, "the build fails");
                    StringAssert.Contains("2 POI Editor stand-in marker(s)", e.Message, "the reason names the count");
                    Assert.AreEqual(2, rig.childCount, "a build never clears the rig by itself");
                    Assert.AreEqual(before, FolderText(SourcePath), "nothing saved");
                },
                [DevFeatureBuildCheck.DevSwitchBuildQuestion] = () =>
                {
                    var e = Assert.Throws<BuildFailedException>(() => DevFeatureBuildCheck.ConfirmOrStopBuild(
                        new List<string> { "LivingRoom: Add effects demo grid is ON" }, allowDevSwitches: false), "the build fails");
                    StringAssert.Contains("Add effects demo grid is ON", e.Message, "the reason names the switch");
                },
                [POIEditorToolWindow.ClearRigQuestion] = () =>
                {
                    var rig = Rig("poi_moved");
                    Window(new POIData { id = "poi_moved", position = new PositionData { x = 5f } });
                    Call("ClearRig");
                    Assert.AreEqual(1, rig.childCount, "no marker cleared");
                },
                [POIEditorToolWindow.ReloadQuestion] = () =>
                {
                    WindowOnTempFiles();
                    var rig = RigWithMovedMarkerAndUnsavedEdit();
                    string before = FolderText(SourcePath);
                    var configBefore = Config;
                    Call("LoadAndPopulateRig");
                    Assert.AreEqual(before, FolderText(SourcePath), "nothing saved");
                    Assert.AreSame(configBefore, Config, "nothing reloaded");
                    Assert.AreEqual(5f, rig.Find("poi_a").localPosition.x, 1e-4f, "the moved marker stays");
                },
                [POIEditorToolWindow.DeletePoiQuestion] = () =>
                {
                    var rig = Rig("poi_a");
                    var poi = new POIData { id = "poi_a", name = PlaceText.Words("Lamp") };
                    Window(poi);
                    Call("TryDeletePoiAt", 0, poi);
                    Assert.AreEqual(1, Config.pois.Count, "the POI stays");
                    Assert.AreEqual(1, rig.childCount, "its marker stays");
                },
                [POIEditorToolWindow.UnlockVerifiedQuestion] = () =>
                {
                    var poi = new POIData { id = "poi_a", name = PlaceText.Words("Lamp"), position = new PositionData(), position_verified = true };
                    Window(poi);
                    _window.TogglePoiVerification(poi);
                    Assert.IsTrue(Config.pois[0].position_verified, "it stays verified");
                },
                [IdentityDeleteGuard.DeleteUsedRowQuestion] = () =>
                    Assert.IsFalse(IdentityDeleteGuard.Confirm("Category", "religious", 3), "the row is kept"),
                [MediaRecordRows.DropMissingQuestion] = () =>
                {
                    var poi = new POIData { id = "poi_a", media = new PlaceMediaSet { items = new List<string> { "m_poi_a_9" } } };
                    Assert.IsFalse(MediaRecordRows.MakeOwn(poi, new List<MediaRecord>(), new List<TileStories.Media.MediaFile>()), "nothing written");
                    CollectionAssert.AreEqual(new[] { "m_poi_a_9" }, poi.media.items, "the list stays");
                },
                [POIEditorToolWindow.DeleteTemplateQuestion] = () =>
                {
                    var config = new WallConfigData();
                    var template = new BlockTemplateData { key = "template_1", name = "Two pictures" };
                    config.card_settings.block_templates.Add(template);
                    WindowOn(config);
                    Call("DeleteBlockTemplate", template);
                    Assert.AreEqual(1, Config.card_settings.block_templates.Count, "the template stays");
                },
                [POIEditorToolWindow.ApplyCardStarterQuestion] = () =>
                {
                    var poi = new POIData { id = "poi_a", name = PlaceText.Words("Lamp") };
                    poi.card.blocks.Add(new BlockInstanceData { key = "block_1", kind = "rich_text" });
                    Window(poi);
                    _window.ApplyCardStarter("poi_a", CardStarters.All[0]);
                    Assert.AreEqual(1, Config.pois[0].card.blocks.Count, "the blocks stay");
                    Assert.AreEqual("block_1", Config.pois[0].card.blocks[0].key);
                },
            };
            var ids = EditorQuestions.All();
            Assert.GreaterOrEqual(ids.Count, 10, "precondition: the ten questions are registered");
            CollectionAssert.AreEquivalent(ids, scenarios.Keys, "one scenario per registered question (a new question needs one here)");

            var lines = new List<string>();
            void Collect(string message, string stack, LogType type) { if (message.StartsWith("[EditorDecision] unattended:")) lines.Add(message); }
            Application.logMessageReceived += Collect;
            try
            {
                foreach (var scenario in scenarios)
                {
                    lines.Clear();
                    Fresh();
                    scenario.Value();
                    Assert.AreEqual(1, lines.Count, scenario.Key + ": exactly one log line, got " + string.Join(" / ", lines));
                    StringAssert.EndsWith("-> Cancel", lines[0], scenario.Key + ": the safe default is Cancel");
                }
            }
            finally { Application.logMessageReceived -= Collect; }
        }

        // A question the developer chose never to see again ("don't ask again" = Confirm) is still asked as Cancel when nobody is there
        [Test]
        public void Unattended_IgnoresDontAskAgain_AndAnswersTheSafeDefault()
        {
            EditorDecision.Responder = null;
            EditorNotice.Hide(NoticeKeys.UnverifyPosition);
            var poi = new POIData { id = "poi_a", name = PlaceText.Words("Lamp"), position = new PositionData(), position_verified = true };
            Window(poi);
            _window.TogglePoiVerification(poi);
            Assert.IsTrue(Config.pois[0].position_verified, "an unattended run never unlocks a verified place");
        }

        // The tests' Responder wins over Unattended: a scripted click still runs the real button
        [Test]
        public void Unattended_AResponderStillWins()
        {
            Assert.IsTrue(EditorAutomation.Unattended, "precondition: unattended");
            _answer = DecisionAnswer.Confirm;
            Assert.AreEqual(DecisionAnswer.Confirm, EditorDecision.Ask(TestQuestion, "t", "m", "Do it"));
            Assert.AreEqual(1, _asked.Count, "the Responder was asked");
        }

        // Back to a clean test state between scenarios of one test
        private void Fresh()
        {
            if (_window != null) UnityEngine.Object.DestroyImmediate(_window);
            if (_anchor != null) UnityEngine.Object.DestroyImmediate(_anchor);
            _window = null;
            _anchor = null;
            if (Directory.Exists(TempDir)) Directory.Delete(TempDir, true);
        }

        // ---------- fixtures: a real window, a real rig, real files ----------

        private POIEditorToolWindow WindowOn(WallConfigData config)
        {
            _window = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            typeof(POIEditorToolWindow).GetField("_config", Instance).SetValue(_window, config);
            typeof(POIEditorToolWindow).GetMethod("InitializeConfigHistory", Instance).Invoke(_window, null);
            return _window;
        }

        private POIEditorToolWindow Window(params POIData[] pois) => WindowOn(new WallConfigData { pois = pois.ToList() });

        private WallConfigData Config => (WallConfigData)typeof(POIEditorToolWindow).GetField("_config", Instance).GetValue(_window);
        private bool Unsaved => (bool)typeof(POIEditorToolWindow).GetField("_hasUnsavedChanges", Instance).GetValue(_window);

        private void SetUnsaved(bool value) =>
            typeof(POIEditorToolWindow).GetField("_hasUnsavedChanges", Instance).SetValue(_window, value);

        // A real rig in the test scene: PlacementCorrectionAnchor / POIEditorRig / one child per id
        private Transform Rig(params string[] childIds)
        {
            Assert.IsNull(GameObject.Find("POIEditorRig"), "Premise: no rig in the scene before the test.");
            _anchor = new GameObject("PlacementCorrectionAnchor");
            var rig = new GameObject("POIEditorRig").transform;
            rig.SetParent(_anchor.transform, false);
            foreach (string id in childIds)
                new GameObject(id).transform.SetParent(rig, false);
            return rig;
        }

        private void Call(string method, params object[] args) =>
            typeof(POIEditorToolWindow).GetMethod(method, Instance).Invoke(_window, args);

        // Two POIs saved at x = 1 and x = 2 in a real data folder under Temp/; the window reads,
        // saves and copies ONLY these files (its paths point at them).
        // - the wall's data folder, and where a build bakes it (the old StreamingAssets copy is the bake's now)
        private string SourcePath => Path.Combine(TempDir, "Data");
        private string StreamingPath => Path.Combine(TempDir, "streaming");

        private POIEditorToolWindow WindowOnTempFiles()
        {
            Directory.CreateDirectory(TempDir);
            var saved = new WallConfigData
            {
                pois = new List<POIData>
                {
                    new POIData { id = "poi_a", name = PlaceText.Words("A"), position = new PositionData { x = 1f } },
                    new POIData { id = "poi_b", name = PlaceText.Words("B"), position = new PositionData { x = 2f } },
                }
            };
            WallDataStore.WriteFolder(SourcePath, saved);
            Window();
            typeof(POIEditorToolWindow).GetField("_wallDataFolder", Instance).SetValue(_window, SourcePath);
            Call("LoadConfig");
            return _window;
        }

        private static WallConfigData Read(string dataFolder) => AuthoringWallDataSource.LoadFolder(dataFolder);

        // Every data file of the folder, path and text (what "no file written" compares)
        private static string FolderText(string folder) => string.Join("\n", Directory.GetFiles(folder, "*.json", SearchOption.AllDirectories)
            .OrderBy(p => p, StringComparer.Ordinal).Select(p => p + "\n" + File.ReadAllText(p)));

        // The newest write time among the folder's files
        private static DateTime Written(string folder) => Directory.GetFiles(folder, "*.json", SearchOption.AllDirectories).Max(File.GetLastWriteTimeUtc);

        // The saved folder baked as a build bakes it (what Play on a device and the build read), read back
        private WallConfigData Baked()
        {
            var result = WallDataBaker.Bake(SourcePath, "TempWall", StreamingPath);
            Assert.IsFalse(result.Refused, string.Join(" | ", WallDataValidator.Errors(result.Findings)));
            return JsonUtility.FromJson<WallConfigData>(File.ReadAllText(result.IndexPath));
        }

        // Put the rig in step with the saved config, then move poi_a to x = 5 and edit poi_b's name
        // without saving: the two kinds of work a reload or a Play would drop.
        private Transform RigWithMovedMarkerAndUnsavedEdit()
        {
            var rig = Rig("poi_a", "poi_b");
            rig.Find("poi_a").localPosition = new Vector3(5f, 0f, 0f);
            rig.Find("poi_b").localPosition = new Vector3(2f, 0f, 0f);
            Config.pois[1].name = PlaceText.Words("B edited");
            SetUnsaved(true);
            return rig;
        }

        // ---------- Clear Rig ----------

        [Test]
        public void ClearRig_ClearAnyway_ClearsTheRig()
        {
            var rig = Rig("poi_moved", "poi_never_captured");
            Window(new POIData { id = "poi_moved", position = new PositionData { x = 5f } });   // rig child sits at 0: moved

            _answer = DecisionAnswer.Confirm;
            Call("ClearRig");
            Assert.AreEqual(1, _asked.Count, "out-of-sync markers: Clear Rig must ask first");
            StringAssert.Contains("2 marker(s)", _asked[0].Message, "the question says how many markers would be lost");
            Assert.AreEqual("Clear anyway", _asked[0].ConfirmLabel);
            Assert.AreEqual(0, rig.childCount, "Clear anyway clears the rig");
        }

        [Test]
        public void ClearRig_Cancel_KeepsEveryMarker()
        {
            var rig = Rig("poi_moved");
            Window(new POIData { id = "poi_moved", position = new PositionData { x = 5f } });
            Call("ClearRig");
            Assert.AreEqual(1, rig.childCount, "Cancel keeps every marker");
        }

        [Test]
        public void ClearRig_InSync_NeverAsks()
        {
            var rig = Rig("poi_a");
            Window(new POIData { id = "poi_a", position = new PositionData() });
            Call("ClearRig");
            Assert.IsEmpty(_asked, "nothing would be lost: no question");
            Assert.AreEqual(0, rig.childCount);
        }

        // ---------- Load & Populate Rig: one question, three buttons ----------

        [Test]
        public void Reload_Question_ListsExactlyWhatWouldBeDropped()
        {
            var both = POIEditorToolWindow.BuildReloadQuestion(3, true);
            Assert.AreEqual("Save & Reload", both.ConfirmLabel);
            Assert.AreEqual("Discard & Reload", both.AlternativeLabel);
            StringAssert.Contains("3 rig marker(s) moved since the last save", both.Message);
            StringAssert.Contains("unsaved config edits", both.Message);

            var movesOnly = POIEditorToolWindow.BuildReloadQuestion(1, false);
            StringAssert.DoesNotContain("unsaved config edits", movesOnly.Message, "only what is really at stake is listed");
            var editsOnly = POIEditorToolWindow.BuildReloadQuestion(0, true);
            StringAssert.DoesNotContain("moved since", editsOnly.Message);
        }

        [Test]
        public void Reload_NothingToLose_AsksNothing_AndRebuildsTheRigFromTheFile()
        {
            WindowOnTempFiles();
            var rig = Rig("poi_a", "poi_b");
            rig.Find("poi_a").localPosition = new Vector3(1f, 0f, 0f);
            rig.Find("poi_b").localPosition = new Vector3(2f, 0f, 0f);
            var oldMarker = rig.Find("poi_a").gameObject;

            Call("LoadAndPopulateRig");

            Assert.IsEmpty(_asked, "in sync and saved: Load & Populate needs no question (no 'Clear existing rig first?' either)");
            CollectionAssert.AreEquivalent(new[] { "poi_a", "poi_b" }, rig.Cast<Transform>().Select(t => t.name).ToArray(),
                "the rig is rebuilt: one marker per POI");
            Assert.IsTrue(oldMarker == null, "the old stand-ins were replaced, not kept next to the new ones");
        }

        [Test]
        public void Reload_SaveAndReload_SavesTheMoveAndTheEdit_ThenReloadsThem()
        {
            WindowOnTempFiles();
            var rig = RigWithMovedMarkerAndUnsavedEdit();

            _answer = DecisionAnswer.Confirm;
            Call("LoadAndPopulateRig");

            Assert.AreEqual(1, _asked.Count, "ONE question, not a chain of them");
            Assert.AreEqual("Save & Reload", _asked[0].ConfirmLabel);
            var onDisk = Read(SourcePath);
            Assert.AreEqual(5f, onDisk.pois[0].position.x, 1e-4f, "Save: the moved marker's place is in the saved data");
            Assert.AreEqual("B edited", PlaceText.Editor(onDisk.pois[1].name), "Save: the unsaved edit is in the saved data");
            Assert.AreEqual("B edited", PlaceText.Editor(Config.pois[1].name), "Reload: the window shows what was saved");
            Assert.IsFalse(Unsaved, "Reload: nothing unsaved any more");
            Assert.AreEqual(5f, rig.Find("poi_a").localPosition.x, 1e-4f, "Reload: the rebuilt marker stands at the saved place");
        }

        [Test]
        public void Reload_DiscardAndReload_DropsTheMoveAndTheEdit_AndLeavesTheFileAlone()
        {
            WindowOnTempFiles();
            var rig = RigWithMovedMarkerAndUnsavedEdit();
            string before = FolderText(SourcePath);

            _answer = DecisionAnswer.Alternative;
            Call("LoadAndPopulateRig");

            Assert.AreEqual(before, FolderText(SourcePath), "Discard: no data file is written");
            Assert.AreEqual("B", PlaceText.Editor(Config.pois[1].name), "Discard: the unsaved edit is gone");
            Assert.IsFalse(Unsaved);
            Assert.AreEqual(1f, rig.Find("poi_a").localPosition.x, 1e-4f, "Discard: the marker is back at its saved place");
        }

        [Test]
        public void Reload_Cancel_ChangesNothing()
        {
            WindowOnTempFiles();
            var rig = RigWithMovedMarkerAndUnsavedEdit();
            string before = FolderText(SourcePath);
            var configBefore = Config;

            Call("LoadAndPopulateRig");

            Assert.AreEqual(before, FolderText(SourcePath), "Cancel: no file written");
            Assert.AreSame(configBefore, Config, "Cancel: nothing reloaded");
            Assert.AreEqual("B edited", PlaceText.Editor(Config.pois[1].name), "Cancel: the unsaved edit survives");
            Assert.IsTrue(Unsaved);
            Assert.AreEqual(5f, rig.Find("poi_a").localPosition.x, 1e-4f, "Cancel: the moved marker stays where it was moved");
        }

        // ---------- Delete POI / delete a row still in use / unverify ----------

        [Test]
        public void DeletePoi_Delete_RemovesItFromConfigAndRig_Cancel_KeepsIt()
        {
            var rig = Rig("poi_a");
            var poi = new POIData { id = "poi_a", name = PlaceText.Words("Lamp") };
            Window(poi);

            _answer = DecisionAnswer.Cancel;
            Call("TryDeletePoiAt", 0, poi);
            Assert.AreEqual(1, _asked.Count);
            StringAssert.Contains("\"1. Lamp\"", _asked[0].Message, "the place by its list title");
            Assert.AreEqual("Delete", _asked[0].ConfirmLabel);
            Assert.AreEqual(1, Config.pois.Count, "Cancel keeps the POI");
            Assert.AreEqual(1, rig.childCount);

            _answer = DecisionAnswer.Confirm;
            Call("TryDeletePoiAt", 0, poi);
            Assert.AreEqual(0, Config.pois.Count, "Delete removes it from the config");
            Assert.AreEqual(0, rig.childCount, "and from the Scene rig");
        }

        [Test]
        public void IdentityDeleteGuard_AsksOnlyWhenPoisStillUseTheRow_AndSaysHowMany()
        {
            Assert.IsTrue(IdentityDeleteGuard.Confirm("Category", "unused", 0));
            Assert.IsEmpty(_asked, "an unused row deletes with one click");

            _answer = DecisionAnswer.Cancel;
            Assert.IsFalse(IdentityDeleteGuard.Confirm("Category", "religious", 3));
            StringAssert.Contains("3 POI(s) still reference 'religious'", _asked[0].Message);
            Assert.AreEqual("Category still in use", _asked[0].Title);
            Assert.AreEqual("Delete anyway", _asked[0].ConfirmLabel);

            _answer = DecisionAnswer.Confirm;
            Assert.IsTrue(IdentityDeleteGuard.Confirm("Category", "religious", 3));
        }

        [Test]
        public void Unverify_Unlock_Unlocks_Cancel_StaysLocked_AndOffersDontAskAgain()
        {
            var poi = new POIData { id = "poi_a", name = PlaceText.Words("Lamp"), position = new PositionData(), position_verified = true };
            Window(poi);

            _answer = DecisionAnswer.Cancel;
            _window.TogglePoiVerification(poi);
            Assert.AreEqual(1, _asked.Count);
            Assert.AreEqual("Unlock", _asked[0].ConfirmLabel);
            StringAssert.Contains("\"1. Lamp\"", _asked[0].Message, "the place by its list title");
            Assert.AreEqual(NoticeKeys.UnverifyPosition, _asked[0].DontAskAgainKey, "the native 'do not show again' box is offered");
            Assert.IsNull(_asked[0].AlternativeLabel, "no home-made third button any more");
            Assert.IsTrue(Config.pois[0].position_verified, "Cancel keeps it verified");

            _answer = DecisionAnswer.Confirm;
            _window.TogglePoiVerification(Config.pois[0]);
            Assert.IsFalse(Config.pois[0].position_verified, "Unlock unverifies it");
        }

        // ---------- Play / Build gate: the labels follow the real state ----------

        [Test]
        public void Gate_Labels_SaySaveOnlyWhenThereIsSomethingToSave_AndAWindowToSaveIt()
        {
            var moved = POIEditorToolWindow.BuildRigSafetyQuestion(26, isBuild: false, canSave: true, movedCount: 3, hasUnsavedEdits: false);
            Assert.AreEqual("Save, Clear & Play", moved.ConfirmLabel);
            Assert.AreEqual("Play With Duplicates", moved.AlternativeLabel);
            StringAssert.Contains("26 POI Editor stand-in marker(s)", moved.Message);
            StringAssert.Contains("3 of them were moved since the last save", moved.Message);
            StringAssert.Contains("data files (what Play reads)", moved.Message, "the message says the save reaches what Play reads");
            StringAssert.Contains("show twice", moved.Message, "the consequence of Play With Duplicates is stated");

            var edits = POIEditorToolWindow.BuildRigSafetyQuestion(26, false, true, 0, hasUnsavedEdits: true);
            Assert.AreEqual("Save, Clear & Play", edits.ConfirmLabel);
            StringAssert.Contains("unsaved edits", edits.Message);

            var saved = POIEditorToolWindow.BuildRigSafetyQuestion(26, false, true, 0, false);
            Assert.AreEqual("Clear & Play", saved.ConfirmLabel, "nothing to save: the label must not promise a save");
            StringAssert.Contains("already saved", saved.Message);

            var noWindow = POIEditorToolWindow.BuildRigSafetyQuestion(26, false, canSave: false, 0, false);
            Assert.AreEqual("Clear & Play", noWindow.ConfirmLabel, "no POI Editor open: nothing CAN be saved");
            StringAssert.Contains("loses its new place", noWindow.Message, "and the message says what is lost");

            var build = POIEditorToolWindow.BuildRigSafetyQuestion(26, isBuild: true, true, 3, false);
            Assert.AreEqual("Save, Clear & Build", build.ConfirmLabel);
            Assert.IsNull(build.AlternativeLabel, "a build never goes on with the stand-ins in it");
            StringAssert.DoesNotContain("Duplicates", build.Message);
        }

        [Test]
        public void PlayGate_SaveClearAndPlay_SavesToConfigAndStreamingAssets_ClearsTheRig_AndPlays()
        {
            WindowOnTempFiles();
            var rig = RigWithMovedMarkerAndUnsavedEdit();

            _answer = DecisionAnswer.Confirm;
            bool play = POIEditorToolWindow.PromptBeforePlayOrBuild(isBuild: false, _window);

            Assert.AreEqual("Save, Clear & Play", _asked[0].ConfirmLabel);
            Assert.IsTrue(play, "Play goes on");
            Assert.AreEqual(0, rig.childCount, "Clear: every stand-in is gone");
            Assert.AreEqual(5f, Read(SourcePath).pois[0].position.x, 1e-4f, "Save: the moved marker's place is in the saved data");
            Assert.AreEqual("B edited", PlaceText.Editor(Read(SourcePath).pois[1].name), "Save: the unsaved edit is in the saved data");
            Assert.AreEqual(5f, Baked().pois[0].position.x, 1e-4f, "Save: the device copy a build bakes holds the saved work too");
        }

        [Test]
        public void PlayGate_ClearAndPlay_WhenAllIsSaved_WritesNoFile_ClearsTheRig()
        {
            WindowOnTempFiles();
            var rig = Rig("poi_a", "poi_b");
            rig.Find("poi_a").localPosition = new Vector3(1f, 0f, 0f);
            rig.Find("poi_b").localPosition = new Vector3(2f, 0f, 0f);
            DateTime written = Written(SourcePath);

            _answer = DecisionAnswer.Confirm;
            Assert.IsTrue(POIEditorToolWindow.PromptBeforePlayOrBuild(false, _window));

            Assert.AreEqual("Clear & Play", _asked[0].ConfirmLabel);
            Assert.AreEqual(0, rig.childCount, "Clear: every stand-in is gone");
            Assert.AreEqual(written, Written(SourcePath), "no save promised, none done");
            Assert.IsFalse(Directory.Exists(StreamingPath), "nothing baked or copied");
        }

        [Test]
        public void PlayGate_ClearAndPlay_WithNoEditorOpen_ClearsTheRig()
        {
            var rig = Rig("poi_a", "poi_b");
            _answer = DecisionAnswer.Confirm;
            Assert.IsTrue(POIEditorToolWindow.PromptBeforePlayOrBuild(false, null));
            Assert.AreEqual("Clear & Play", _asked[0].ConfirmLabel);
            Assert.AreEqual(0, rig.childCount);
        }

        [Test]
        public void PlayGate_PlayWithDuplicates_LeavesTheRigAndTheFiles()
        {
            WindowOnTempFiles();
            var rig = RigWithMovedMarkerAndUnsavedEdit();
            string before = FolderText(SourcePath);

            _answer = DecisionAnswer.Alternative;
            Assert.IsTrue(POIEditorToolWindow.PromptBeforePlayOrBuild(false, _window), "Play goes on");

            Assert.AreEqual("Play With Duplicates", _asked[0].AlternativeLabel);
            Assert.AreEqual(2, rig.childCount, "the stand-ins stay in the scene");
            Assert.AreEqual(before, FolderText(SourcePath), "nothing saved");
            Assert.IsTrue(Unsaved, "the unsaved edit is still unsaved");
        }

        [Test]
        public void PlayGate_Cancel_StopsPlay_AndChangesNothing()
        {
            WindowOnTempFiles();
            var rig = RigWithMovedMarkerAndUnsavedEdit();
            string before = FolderText(SourcePath);

            Assert.IsFalse(POIEditorToolWindow.PromptBeforePlayOrBuild(false, _window), "Cancel (= Esc) stops Play");
            Assert.AreEqual(2, rig.childCount);
            Assert.AreEqual(before, FolderText(SourcePath));
        }

        [Test]
        public void BuildGate_SaveClearAndBuild_SavesBothCopies_ClearsTheRig()
        {
            WindowOnTempFiles();
            var rig = RigWithMovedMarkerAndUnsavedEdit();

            _answer = DecisionAnswer.Confirm;
            Assert.IsTrue(POIEditorToolWindow.PromptBeforePlayOrBuild(isBuild: true, _window));

            Assert.AreEqual("Save, Clear & Build", _asked[0].ConfirmLabel);
            Assert.AreEqual(0, rig.childCount);
            Assert.AreEqual(5f, Baked().pois[0].position.x, 1e-4f, "the build bakes the saved data: it holds the saved work");
        }

        [Test]
        public void BuildGate_Cancel_OrEvenAStrayAlternative_StopsTheBuild()
        {
            var rig = Rig("poi_a");
            Assert.IsFalse(POIEditorToolWindow.PromptBeforePlayOrBuild(true, null), "Cancel stops the build");
            _answer = DecisionAnswer.Alternative;
            Assert.IsFalse(POIEditorToolWindow.PromptBeforePlayOrBuild(true, null), "a build never continues uncleared");
            Assert.IsNull(_asked[1].AlternativeLabel, "the build question has no 'continue' button at all");
            Assert.AreEqual(1, rig.childCount);
        }

        [Test]
        public void RigSafety_HasNoOptOut_NoSettingAndNoMenuItem()
        {
            // The old "Rig Safety Prompt on Play/Build" toggle let a build skip the prompt and
            // ship the editor rig's markers. It (and its EditorPrefs key) must stay gone.
            const BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            Assert.IsNull(typeof(POIEditorToolWindow).GetField("SkipPromptPrefKey", all), "The skip setting must not exist.");

            foreach (var method in typeof(POIEditorToolWindow).GetMethods(all))
                foreach (var attribute in method.GetCustomAttributes(typeof(MenuItem), false))
                    StringAssert.DoesNotContain("Rig Safety", ((MenuItem)attribute).menuItem, method.Name);
        }

        [Test]
        public void RigSafety_WithNoRigInTheScene_NeverAsks_ForPlayOrBuild()
        {
            Assert.IsNull(GameObject.Find("POIEditorRig"), "Premise: no rig in the scene.");
            Assert.IsTrue(POIEditorToolWindow.PromptBeforePlayOrBuild(false));
            Assert.IsTrue(POIEditorToolWindow.PromptBeforePlayOrBuild(true));
            Assert.IsEmpty(_asked);
        }

        // ---------- developer-only switch before a build ----------

        [Test]
        public void DevSwitchBuildCheck_BuildAnyway_LetsTheBuildGoOn_Cancel_StopsIt()
        {
            var findings = new List<string> { "LivingRoom: Add effects demo grid is ON" };

            _answer = DecisionAnswer.Confirm;
            Assert.DoesNotThrow(() => DevFeatureBuildCheck.ConfirmOrStopBuild(findings, allowDevSwitches: false), "Build anyway: the build goes on");
            Assert.AreEqual("Build anyway", _asked[0].ConfirmLabel);
            StringAssert.Contains("Add effects demo grid is ON", _asked[0].Message, "the question names the switch");

            _answer = DecisionAnswer.Cancel;
            Assert.Throws<BuildFailedException>(() => DevFeatureBuildCheck.ConfirmOrStopBuild(findings, false), "Cancel stops the build");
        }

        [Test]
        public void DevSwitchBuildCheck_NoFindingsOrTheArgument_AsksNothing()
        {
            DevFeatureBuildCheck.ConfirmOrStopBuild(new List<string>(), false);
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new Regex(@"\[DevFeatureBuildCheck\] built with -allowDevSwitches: x: y is ON"));
            Assert.DoesNotThrow(() => DevFeatureBuildCheck.ConfirmOrStopBuild(new List<string> { "x: y is ON" }, allowDevSwitches: true));
            Assert.IsEmpty(_asked, "-allowDevSwitches: a warning, the build goes on, nothing asked");
        }
    }
}
