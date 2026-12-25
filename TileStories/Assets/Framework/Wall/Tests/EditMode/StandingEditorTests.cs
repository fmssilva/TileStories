// Visitor position rows on the real window: one pick per row type.
// 1.2.8 › Visitor position (fill, ▶ greyed until Play, the words) and 2.5's fill; 3.1.3 Standing (+ Add a spot, Remove, Too close, the show's spot, ▶ stands there);
// 5.1 Best seen from (Auto, own value, Reset, Stand here), Size in the world and Frame in the world (greyed default, own, Reset), In the world's one ▶ lays it. One Undo step an edit; wall.json › standing and media world round trip.
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class StandingEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string AppNode = "app.design-system.in-the-world", AppPart = "ap:world", WallNode = "global.orientation-lod-zoom-displacement", WallPart = "g:world";
        private const string InTheWorldRow = "library.all-media.in-the-world";
        private const string PlacesNode = "places.the-wall", StandingNode = "places.the-wall.standing", SpotsPart = "wall:spots", LeashPart = "wall:leash";
        private readonly System.Collections.Generic.List<(string id, string family, string label, string help, string value)> _drawn = new();
        private PoiEditorWindowHost _window;
        private int _walked, _stood;

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _walked = _stood = 0;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            StandingRows.WalkForTest = () => { _walked++; return true; };
            StandingRows.StandForTest = () => { _stood++; return true; };
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            Inherit.PickForTest = null;
            StandingRows.PickForTest = null;
            StandingRows.WalkForTest = StandingRows.StandForTest = null;
            StandingRows.StandHereForTest = null;
            PieceRows.LayForTest = null;
            POIEditorToolWindow.PopupPickForTest = null;
            WorldRows.PlayingForTest = null;
            foreach (var p in new[] { AppPart, WallPart, SpotsPart, LeashPart }) EditorPartContext.SetOpen(p, null, false);
            EditorPartContext.Forget(SpotsPart);
            EditorPartContext.Forget(MediaRecordRows.RecordsPart);
            foreach (var n in new[] { AppNode, WallNode, PlacesNode, StandingNode, "library.all-media" }) OutlineFolds.ForgetNode(n);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open(string tab, string[] nodes, string[] parts)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            foreach (var p in parts) EditorPartContext.SetOpen(p, null, true);
            foreach (var n in nodes) OutlineFolds.SetNodeOpen(n, true);
            _window.SetWindowField("_selectedTab", tab);
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private void Send()
        {
            var history = typeof(POIEditorToolWindow).GetField("_history", Instance).GetValue(_window.Editor);
            history.GetType().GetMethod("EndGesture").Invoke(history, null);
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
        }

        private void Type(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            Send();
            Inherit.PickForTest = null;
        }

        private void Pick(string label, string value)
        {
            StandingRows.PickForTest = l => l == label ? value : null;
            Send();
            StandingRows.PickForTest = null;
        }

        private void Press(string rowId)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? shown : null;
            Send();
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator AppTab_Fill_OwnInPercent_OneUndo_Reset_ThePlayWalksTheHints_TheWordsReadOnly()
        {
            yield return Open("app", new[] { AppNode }, new[] { AppPart });
            Assert.AreEqual(StandingRule.FillDefault, WorldClassResolver.FillOf(null, Host.Record(WallRegistrations.AppWorld)), 1e-9, "precondition: the framework's 50 %");
            int undo = _window.UndoStepsLeft;
            Type(StandingRows.FillLabel, "55");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(0.55, WorldClassResolver.FillOf(null, Host.Record(WallRegistrations.AppWorld)), 1e-6, "typed in %, kept as a share; FillOf reads it");
            Type(StandingRows.FillLabel, "reset");
            Assert.AreEqual(StandingRule.FillDefault, WorldClassResolver.FillOf(null, Host.Record(WallRegistrations.AppWorld)), 1e-6, "Reset: the framework's again");

            yield return Repaint();
            var what = _drawn.FirstOrDefault(d => d.id == StandingRows.WhatRow);
            Assert.AreEqual("press", what.family, "What happens draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, what.value, "out of Play: Press Play first");
            Press(StandingRows.WhatRow);
            Assert.AreEqual(0, _walked, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Assert.AreEqual(StandingRows.WalkWords, _drawn.First(d => d.id == StandingRows.WhatRow).value);
            Press(StandingRows.WhatRow);
            Assert.AreEqual(1, _walked, "in Play the ▶ walks a visitor through the hints, once a press");

            var words = _drawn.FirstOrDefault(d => d.id == StandingRows.WordsRow);
            Assert.AreEqual("passive", words.family, "the words are read only here");
            foreach (var k in StandingRule.Words) StringAssert.Contains(AppWords.Get(k), words.value, k);
        }

        [UnityTest]
        public IEnumerator Wall_25_OverridesTheAppsFill_SameShape_EmptyInheritsIt()
        {
            yield return Open("global", new[] { WallNode }, new[] { WallPart });
            Host.Record(WallRegistrations.AppWorld).standing = new WorldStanding { fill = 0.45f };
            yield return Repaint();
            Assert.AreEqual(0.45, WorldClassResolver.FillOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "empty: the App tab's");
            int undo = _window.UndoStepsLeft;
            Type(StandingRows.FillLabel, "60");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(0.6, WorldClassResolver.FillOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "the wall wins");
            var json = JsonUtility.ToJson(Host.Record(WallRegistrations.World));
            StringAssert.Contains("\"standing\":{\"fill\":0.6", json, "world.json › standing.fill");
            Assert.AreEqual(0.6f, JsonUtility.FromJson<WorldDocument>(json).standing.fill, 1e-6, "round trip");
        }

        [UnityTest]
        public IEnumerator Places_313_AddASpot_TooClose_TheShowsSpot_Remove_EachOneUndo_ThePlayStandsThere()
        {
            yield return Open("places", new[] { PlacesNode, StandingNode }, new[] { SpotsPart, LeashPart });
            var standing = Host.Documents.Config.standing ??= new WallStanding();
            Assert.AreEqual(0, standing.spots?.Count ?? 0, "precondition: the test wall ships no spots");
            var spots = _drawn.FirstOrDefault(d => d.id == StandingRows.SpotsRow);
            Assert.AreEqual("press", spots.family, "Safe standing spots draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, spots.value);

            int undo = _window.UndoStepsLeft;
            Pick(StandingRows.AddSpot, "1");
            standing = Host.Documents.Config.standing;
            Assert.AreEqual(1, standing.spots.Count, "+ Add a spot");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            var spot = standing.spots[0];
            Assert.Greater(spot.back_m, WallStanding.TooCloseDefaultM, "a new spot stands outside Too close");
            Assert.Less(spot.reach_from_m, spot.reach_to_m, "with its reach");

            Assert.IsFalse(Host.Documents.Config.standing.show_spot.has_spot, "precondition: no show spot");
            Pick(StandingRows.ShowSpotOn, "true");
            Assert.IsTrue(Host.Documents.Config.standing.show_spot.has_spot, "the show's spot on");

            var json = JsonUtility.ToJson(Host.Documents.Config);
            var back = JsonUtility.FromJson<WallConfigData>(json).standing;
            Assert.AreEqual(1, back.spots.Count, "wall.json › standing round trip");
            Assert.AreEqual(spot.x_m, back.spots[0].x_m, 1e-6);
            Assert.IsTrue(back.show_spot.has_spot);

            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Assert.AreEqual(StandingRows.StandWords, _drawn.First(d => d.id == StandingRows.SpotsRow).value);
            Press(StandingRows.SpotsRow);
            Assert.AreEqual(1, _stood, "in Play the ▶ stands at the first spot");

            EditorPartContext.SetOpen(SpotsPart, StandingRows.SpotsRow + "/" + spot.id, true);
            yield return Repaint();
            undo = _window.UndoStepsLeft;
            Pick(StandingRows.RemoveSpot + " 1", "1");
            Assert.AreEqual(0, Host.Documents.Config.standing.spots.Count, "Remove");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");

            undo = _window.UndoStepsLeft;
            Type(StandingRows.TooCloseLabel, "1.5");
            Assert.AreEqual(1.5f, Host.Documents.Config.standing.too_close_m, 1e-6, "Too close: its own");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");

            Assert.AreEqual(1.5f, JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(Host.Documents.Config)).standing.too_close_m, 1e-6, "round trip");
        }

        [UnityTest]
        public IEnumerator Library_51_BestSeenFrom_AutoUntilOwn_OneUndo_Reset_StandHereLooksFromTheSpot()
        {
            var config = TestWall.Load();
            var records = WallDataStore.LoadAuthoring(TestPaths.WallData, null).Documents.Items(WallRegistrations.Media);
            string file = MediaRecordRows.Listed(config, records).Select(x => x.Record).FirstOrDefault(r => r.id == "" && r.kind == MediaRecordKinds.Picture)?.file;
            Assert.IsNotNull(file, "precondition: a card picture with no record yet");
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            OutlineFolds.SetNodeOpen("library.all-media", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, "file:" + file, true);
            _window.SetWindowField("_selectedTab", "library");
            yield return Repaint();

            POIEditorToolWindow.PopupPickForTest = label => label == "Its place on the wall" ? WorldMediaRule.Address("painting") : null;
            Send();
            POIEditorToolWindow.PopupPickForTest = null;
            yield return Repaint();
            MediaRecord Made() => Host.Documents.Items(WallRegistrations.Media).Single(r => r.file == file);
            Assert.LessOrEqual(Made().world.stand_m, 0f, "no own value: Auto");
            var size = StandingRows.SizeOf(Made(), Host.Documents.Config);
            var picture = POIEditorToolWindow.MediaAssetFor(file, Host.Documents.Config.card_settings?.media_resources_path, MediaKind.Image,
                Host.Documents.Config.card_settings?.default_media_library_resources_path) as Texture;
            Assert.IsNotNull(picture, "precondition: the record's picture resolves");
            Assert.AreEqual((float)picture.height / picture.width, size.y / size.x, 1e-3, "Auto measures the record's own picture, not a default 4:3");
            double auto = StandingRows.AutoOf(Host.Documents.Config.standing, Host.Record(WallRegistrations.AppWorld), Host.Record(WallRegistrations.World), size);
            Assert.Greater(auto, WallStanding.TooCloseDefaultM, "Auto from StandingRule, outside Too close");

            int undo = _window.UndoStepsLeft;
            Type(StandingRows.BestLabel, "3.5");
            Assert.AreEqual(3.5f, Made().world.stand_m, 1e-5, "its own distance");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            var json = JsonUtility.ToJson(Made().world);
            Assert.AreEqual(3.5f, JsonUtility.FromJson<MediaWorld>(json).stand_m, 1e-5, "media › world.stand_m round trip");

            Vector3? eye = null, at = null;
            StandingRows.StandHereForTest = (e, a) => { eye = e; at = a; };
            Pick(StandingRows.StandHere, "1");
            Assert.IsTrue(eye.HasValue, "Stand here moves the Scene view's camera");
            Assert.AreEqual(3.5, Vector3.Distance(eye.Value, at.Value), 0.05, "to the own distance from the place");

            Type(StandingRows.BestLabel, "reset");
            Assert.LessOrEqual(Made().world.stand_m, 0f, "Reset: Auto again");
        }

        [UnityTest]
        public IEnumerator Library_51_SizeAndFrameInTheWorld_GreyedDefault_Own_OneUndo_Reset_ThePlayLaysIt()
        {
            var config = TestWall.Load();
            var records = WallDataStore.LoadAuthoring(TestPaths.WallData, null).Documents.Items(WallRegistrations.Media);
            string file = MediaRecordRows.Listed(config, records).Select(x => x.Record).FirstOrDefault(r => r.id == "" && r.kind == MediaRecordKinds.Picture)?.file;
            Assert.IsNotNull(file, "precondition: a card picture with no record yet");
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            OutlineFolds.SetNodeOpen("library.all-media", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, "file:" + file, true);
            _window.SetWindowField("_selectedTab", "library");
            yield return Repaint();
            POIEditorToolWindow.PopupPickForTest = label => label == "Its place on the wall" ? WorldMediaRule.Address("painting") : null;
            Send();
            POIEditorToolWindow.PopupPickForTest = null;
            yield return Repaint();
            MediaRecord Made() => Host.Documents.Items(WallRegistrations.Media).Single(r => r.file == file);
            Assert.AreEqual(PieceRows.FromPlace, _drawn.First(d => d.id == PieceRows.SizeRow).value, "fitting its place: the place's size, read only");

            Made().world.w = "";
            yield return Repaint();
            Assert.LessOrEqual(Made().world.width_cm, 0f, "no own size");
            Assert.AreEqual(WorldItem.DefaultWidthM, new WorldItem { World = Made().world }.WidthM, 1e-6, "empty: the 40 cm default");
            int undo = _window.UndoStepsLeft;
            Type(PieceRows.SizeLabel, "55");
            Assert.AreEqual(55f, Made().world.width_cm, 1e-5, "its own size");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(0.55f, StandingRows.SizeOf(Made(), Host.Documents.Config).x, 1e-5, "Best seen from's Auto measures the own size");
            Type(PieceRows.SizeLabel, "reset");
            Assert.LessOrEqual(Made().world.width_cm, 0f, "Reset: the default again");

            Assert.AreEqual(PieceRows.ByKind(Made()), "On", "a picture: framed by its kind");
            undo = _window.UndoStepsLeft;
            Type(PieceRows.FrameLabel, MediaFrames.Off);
            Assert.AreEqual(MediaFrames.Off, Made().world.frame, "its own: off");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsFalse(new WorldItem { World = Made().world }.Framed);
            Assert.AreEqual(MediaFrames.Off, JsonUtility.FromJson<MediaWorld>(JsonUtility.ToJson(Made().world)).frame, "media › world.frame round trip");
            Type(PieceRows.FrameLabel, "reset");
            Assert.AreEqual(MediaFrames.ByKind, Made().world.frame, "Reset: by its kind");

            var laid = new System.Collections.Generic.List<MediaRecord>();
            PieceRows.LayForTest = r => { laid.Add(r); return true; };
            yield return Repaint();
            Assert.AreEqual(WorldRows.PlayFirst, _drawn.First(d => d.id == InTheWorldRow && d.family == "press").value, "out of Play: Press Play first");
            Press(InTheWorldRow);
            Assert.AreEqual(0, laid.Count, "greyed out of Play");
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Press(InTheWorldRow);
            Assert.AreEqual(1, laid.Count, "in Play the ▶ lays the record");
            Assert.AreSame(Made(), laid[0]);
        }
    }
}
