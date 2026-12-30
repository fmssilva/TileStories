// The world's depth has one owner: WorldDepth, and the order reads it.
// Every offset along the wall's normal a runtime file of the wall writes is WorldDepth's, WorldPiece's seat or PieceTransformRule's, or on Allowed with its reason; WorldStackRule sorts by distance from the wall, bands only where depth ties or lies (U-WC2-DEPTH, §20g A).
// The wall frame a world drawer stands in front of is its face (WallFaces, U-WORLD-FACES): no drawer reads the spawn root's axes (forward, right, up, rotation) itself, but the owners and FrameAllowed with its reason. 1.2.8 on the real window: Classes › Marker and Classes › Wall panel › In front of the wall (5 / 10 cm, empty = the level under, one Undo) and the read-only World layers with its ▶ and its columns.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldDepthGuardTests
    {
        private const string Root = "Assets/Framework/Wall/Runtime";
        private static readonly string[] Owners =
        {
            Root + "/Rules/World/WorldDepth.cs", Root + "/Panel/World/WorldPiece.cs", Root + "/Rules/World/PieceTransformRule.cs",
        };
        private static readonly Dictionary<string, string> Allowed = new()
        {
            [Root + "/Tracking/MockLocalizationProvider.cs"] = "the Editor's mock camera walks along its own forward, not the wall's",
        };
        private const string Dev = "Assets/Framework/Wall/Dev";
        public static readonly string[] FrameScopes =
        {
            Root + "/Markers/", Root + "/Panel/", Root + "/Lines/", Root + "/OnTap/", Root + "/Show/", Root + "/Session/", Root + "/WallLife/", Dev + "/WorldStatesDemo.cs", Dev + "/WallPrintsBackdrop.cs", Dev + "/WallLifeKitDemo.cs",
        };
        private static readonly string[] FrameOwners = { Root + "/Session/WallFaces.cs", Root + "/Rules/World/WorldDepth.cs" };
        private static readonly Dictionary<string, string> FrameAllowed = new()
        {
            [Root + "/Panel/World/AzuWorldView.cs"] = "Azu's size on screen: the root's scale at its origin (PtPerCm), no distance from a face",
        };
        private static readonly Regex Taken = new(@"\b(\w+)\s*=(?![=>])[^;]*\bMarkerSpawnRoot\b");
        private const string Axis = @"\s*\.\s*(?:forward|right|up|rotation)\b";
        private static readonly Regex Spelled = new(@"(?<![\w.])transform\s*\.\s*forward\b|\bFaces\s*\.\s*Root" + Axis + @"|\bnew\s+WallPanelFrame\s*\([^;]*\bMarkerSpawnRoot\b");

        public static List<string> FrameStrays(string path, string code)
        {
            var o = new List<string>();
            if (!FrameScopes.Any(path.StartsWith) || FrameOwners.Contains(path) || FrameAllowed.ContainsKey(path)) return o;
            code = Comment.Replace(code, "");
            foreach (var line in code.Split('\n'))
                if (Spelled.IsMatch(line)) o.Add(line.Trim());
            var names = new HashSet<string> { "MarkerSpawnRoot" };
            foreach (Match m in Taken.Matches(code)) names.Add(m.Groups[1].Value);
            var read = new Regex(@"\b(?:" + string.Join("|", names.Select(Regex.Escape)) + ")" + Axis);
            foreach (var line in code.Split('\n'))
                if (read.IsMatch(line) && !o.Contains(line.Trim())) o.Add(line.Trim());
            return o;
        }

        private static readonly Regex Normal = new(@"(?<!Vector3)\.forward\s*\*|\*\s*(?!Vector3\.)[\w\.]*\.forward\b");
        private static readonly Regex Comment = new(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline);

        public static List<string> Strays(string path, string code)
        {
            var o = new List<string>();
            if (Owners.Contains(path) || Allowed.ContainsKey(path)) return o;
            foreach (var line in Comment.Replace(code, "").Split('\n'))
                if (Normal.IsMatch(line)) o.Add(line.Trim());
            return o;
        }

        [Test]
        public void EveryOffsetAlongTheWallsNormal_IsWorldDepths_OrAnOwnersOrAllowed()
        {
            var errors = new List<string>();
            foreach (string file in Directory.GetFiles(Root, "*.cs", SearchOption.AllDirectories))
            {
                string p = file.Replace('\\', '/');
                foreach (var s in Strays(p, File.ReadAllText(p))) errors.Add(p + ": " + s + ": use WorldDepth (Off, OnWall, Cm)");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void TheWallFrame_IsItsFace_NoDrawerReadsTheSpawnRootsAxes()
        {
            var errors = new List<string>();
            foreach (string dir in new[] { Root, Dev })
                foreach (string file in Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    foreach (var s in FrameStrays(p, File.ReadAllText(p))) errors.Add(p + ": " + s + ": stand on the face (MarkerView.Face, WorldPiece.Wall, WallFaces)");
                }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void APlantedRootFrame_IsRed_TheFaceAndTheParent_AreNot()
        {
            string planted = Root + "/Panel/World/Planted.cs";
            Assert.AreEqual(2, FrameStrays(planted, "var wall = _layer.Session.MarkerSpawnRoot;\nfloat cm = WorldDepth.Cm(p, wall.position, wall.forward);\nq = session.MarkerSpawnRoot.rotation;").Count,
                "a frame taken from the spawn root, and the root's own axis: red");
            Assert.AreEqual(0, FrameStrays(planted, "var wall = m.Face;\nfloat cm = WorldDepth.Cm(p, wall.position, wall.forward);\ngo.transform.SetParent(session.MarkerSpawnRoot, false);\nif (Session.MarkerSpawnRoot == null) return;").Count,
                "the marker's face, parenting and a null check: green");
            Assert.AreEqual(3, FrameStrays(planted, "var fr = new WallPanelFrame(cam, _session.MarkerSpawnRoot, at, f);\np = c - WorldDepth.Off(transform.forward, 5f);\nn = session.Faces.Root.forward;").Count,
                "the old spellings: the panel's frame on the root, the drawer's own forward, the faces' root axis: red");
            Assert.AreEqual(0, FrameStrays(planted, "var look = cam.transform.forward;\nvar fr = new WallPanelFrame(cam, _anchor.Face, at, f);").Count, "a camera's forward, the panel on its anchor's face: green");
            Assert.AreEqual(1, FrameStrays(Root + "/Session/WallSession.cs", "var wall = MarkerSpawnRoot; q = wall.forward;").Count, "the session is a drawer too");
            Assert.AreEqual(0, FrameStrays(Root + "/Session/WallFaces.cs", "var root = s.MarkerSpawnRoot; var r = root.rotation;").Count, "the owner");
            Assert.AreEqual(0, FrameStrays(Root + "/Tracking/WallArSurface.cs", "var root = s.MarkerSpawnRoot; var r = root.rotation;").Count, "outside the world drawers (tracking: the root is its frame)");
        }

        [Test]
        public void APlantedOffset_IsRed_WorldDepthAndTheOwners_AreNot()
        {
            string planted = Root + "/Markers/World/Planted.cs";
            Assert.AreEqual(2, Strays(planted, "p = c - wall.forward * 0.05f;\nq = 0.02f * root.forward + c;").Count, "an own offset along the normal, either side of the product: red");
            Assert.AreEqual(0, Strays(planted, "p = c + WorldDepth.Off(wall.forward, WorldDepth.MarkerCm);\nvar n = wall.forward;\nvar f = turn * Vector3.forward;").Count, "through WorldDepth, the normal read, or a turned axis: green");
            Assert.AreEqual(0, Strays(Owners[1], "p = c - wall.forward * SeatDepth;").Count, "the piece's seat is an owner");
            Assert.AreEqual(1, Strays(Root + "/Panel/World/PlaceWorldGroup.cs", "c -= root.forward * Vector3.Dot(c - root.position, root.forward);").Count, "the old projection is red now: WorldDepth.OnWall");
        }

        [Test]
        public void TheOrder_ByDistanceFromTheWall_MarksUnderFloats_SkinOverMarks_PushedBackUnder()
        {
            int mark = WorldStackRule.Mark(WorldDepth.MarkerCm);
            foreach (float cm in new[] { 10f, 15f, 20f })
                Assert.Greater(WorldStackRule.Piece(new StackPiece(1, false, false, cm), 0) - 1, mark, "a piece's shadow at " + cm + " cm over a marker at 5 cm");
            int skin = WorldStackRule.Piece(new StackPiece(1, true, false, WorldDepth.LiftCm), 0);
            Assert.Greater(skin - 1, mark, "a snapped piece (1 cm) sorts as the wall's skin: over the markers");
            Assert.Less(skin, WorldStackRule.Piece(new StackPiece(2, false, false, WorldDepth.FrontCm), 0) - 1, "and under the first floating layer");
            Assert.Less(WorldStackRule.Piece(new StackPiece(1, false, false, 3f), 4), mark, "a float pushed back to 3 cm goes under the markers, whatever its rank");
            Assert.Greater(WorldStackRule.Mark(30f), WorldStackRule.Piece(new StackPiece(1, false, false, 20f), 4), "a marker nearer than a piece draws over it (a room's place)");
            Assert.Greater(WorldStackRule.Piece(new StackPiece(1, false, false, 5f), 0), mark, "the same step: the piece over the mark");
            Assert.Greater(WorldStackRule.Depth(DepthKind.Piece, 10.5f, 0), WorldStackRule.Depth(DepthKind.Piece, 10f, WorldStackRule.Ranks - 1), "every 0.5 cm a step over every rank of the one below");
            int far = WorldStackRule.Piece(new StackPiece(1, false, false, 500f), WorldStackRule.Ranks - 1);
            Assert.Less(far, WorldStackRule.Held, "past MaxCm a piece stays under the held band");
            Assert.Less(WorldStackRule.Piece(new StackPiece(1, false, true, 0f), WorldStackRule.Ranks - 1), WorldStackRule.Panel, "the held piece under the panel");
            Assert.Greater(WorldStackRule.Piece(new StackPiece(1, true, true, 0f), 0) - 1, far, "held: over every piece, at any depth");
            Assert.Less(WorldStackRule.Panel, WorldStackRule.Controls, "the controls over the panel");
            Assert.Less(WorldStackRule.Controls, short.MaxValue, "every order fits a sorting order (int16)");
            Assert.Less(WorldStackRule.LineCore, WorldStackRule.Mark(-3f), "the lines under any mark, even one behind the wall");
            Assert.Less(WorldStackRule.Wall, WorldStackRule.LineHalo, "the wall's photo at the back");
        }

        [Test]
        public void WorldDepth_MeasuresFromTheWallPlane_AnyTurn_AndLiftsOnlyAWallPlanePlace()
        {
            var turn = Quaternion.Euler(10f, 35f, 0f);
            Vector3 at = new(1f, 2f, 3f), fwd = turn * Vector3.forward;
            var p = at + turn * new Vector3(0.4f, -0.2f, 0f) + WorldDepth.Off(fwd, 5f);
            Assert.AreEqual(5f, WorldDepth.Cm(p, at, fwd), 1e-3f, "5 cm toward the visitor (against the wall's forward)");
            Assert.AreEqual(0f, WorldDepth.Cm(WorldDepth.OnWall(p, at, fwd), at, fwd), 1e-3f, "OnWall: back on the plane");
            Assert.AreEqual(new Vector3(0.2f, 0.1f, -0.05f), WorldDepth.Lifted(new Vector3(0.2f, 0.1f, 0f), true), "a place on a flat wall: MarkerCm in front");
            Assert.AreEqual(new Vector3(0.2f, 0.1f, 1.5f), WorldDepth.Lifted(new Vector3(0.2f, 0.1f, 1.5f), true), "a place with its own z keeps it");
            Assert.AreEqual(new Vector3(0.2f, 0.1f, 0f), WorldDepth.Lifted(new Vector3(0.2f, 0.1f, 0f), false), "a wall without a plane (a 3D room) keeps its points");
            Assert.AreEqual(WorldDepth.FrontCm, (WorldDepth.FloatM(0) + WorldPiece.LiftM) * 100f, 1e-4f, "the first floating layer's body at FrontCm");
        }

        [Test]
        public void TheLayersTable_SeventeenTypedRows_DepthOnlyForPiecesAndMarks_OneOwner()
        {
            Assert.AreEqual(17, WorldStackRule.Layers.Count);
            CollectionAssert.AreEqual(System.Enum.GetValues(typeof(WorldLayerId)), WorldStackRule.Layers.Select(l => l.Id).ToArray(), "one row a layer id, in the id's order");
            CollectionAssert.AreEquivalent(new[] { WorldLayerId.Surface }, WorldStackRule.Layers.Where(l => l.Reserved).Select(l => l.Id), "the reserved rows");
            CollectionAssert.AreEqual(new[] { "Floating pieces", "Laid piece (snapped)", "Markers, clusters, labels" },
                WorldStackRule.Layers.Where(l => l.By == LayerBy.Depth).Select(l => l.Name).ToArray(), "by depth: the floats, the skin and the marks, front to back");
            Assert.AreEqual(5, WorldStackRule.Layers.TakeWhile(l => l.By == LayerBy.Screen).Count(), "the screen first: always over the world");
            StringAssert.Contains("In front of the wall", WorldStackRule.Layers.Single(l => l.Name.StartsWith("Markers")).Row, "the marks' number lives in its class row");
        }

        [Test]
        public void TheMarkerCm_Empty_TheFrameworks_TheAppTab_ThenTheWallWins()
        {
            Assert.AreEqual(WorldDepth.MarkerCm, WorldClassResolver.MarkerCmOf(null, null), "empty: 5 cm, no migration");
            var app = new AppWorldDocument();
            var wall = new WorldDocument();
            Assert.AreEqual(5f, WorldClassResolver.MarkerCmOf(wall, app), "a shipped document without the cell: 5 cm");
            app.classes.marker.lift_cm = 7f;
            Assert.AreEqual(7f, WorldClassResolver.MarkerCmOf(wall, app), "the App tab's");
            wall.classes.marker.lift_cm = 0f;
            Assert.AreEqual(0f, WorldClassResolver.MarkerCmOf(wall, app), "the wall's wins, 0 = on the wall");
            Assert.IsFalse(new WorldCell { lift_cm = 2f }.IsEmpty, "a set cell is saved");
            Assert.IsTrue(JsonUtility.FromJson<WorldCell>("{\"size_cm\":-1}").lift_cm < 0f, "an old file reads empty");
            CollectionAssert.Contains(WorldClassResolver.Changed(WorldClasses.Marker, app.classes.marker), "7 cm in front of the wall", "the collapsed row names it");
        }

        private const string Node = "app.design-system.in-the-world", Part = "ap:world", WallNode = "global.orientation-lod-zoom-displacement", WallPart = "g:world";
        private const string AppMarkerRow = WorldRows.AppPrefix + "class-marker", WallMarkerRow = WorldRows.WallPrefix + "class-marker";
        private const string AppPanelRow = WorldRows.AppPrefix + "class-panel", WallPanelRow = WorldRows.WallPrefix + "class-panel";
        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_window.Editor);
        private readonly List<(string id, string family, string label, string help, string value)> _drawn = new();
        private PoiEditorWindowHost _window;

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            WorldRows.LayersStep = 0;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            WorldRows.PlayingForTest = null;
            WorldRows.LayersForTest = null;
            Inherit.PickForTest = null;
            SessionState.EraseBool("TileStories.WorldRows." + AppMarkerRow);
            SessionState.EraseBool("TileStories.WorldRows." + WallMarkerRow);
            SessionState.EraseBool("TileStories.WorldRows." + AppPanelRow);
            SessionState.EraseBool("TileStories.WorldRows." + WallPanelRow);
            EditorPartContext.SetOpen(Part, null, false);
            EditorPartContext.SetOpen(WallPart, null, false);
            OutlineFolds.ForgetNode(Node);
            OutlineFolds.ForgetNode(WallNode);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open(bool wall, bool panel = false)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            EditorPartContext.SetOpen(wall ? WallPart : Part, null, true);
            OutlineFolds.SetNodeOpen(wall ? WallNode : Node, true);
            SessionState.SetBool("TileStories.WorldRows." + (panel ? wall ? WallPanelRow : AppPanelRow : wall ? WallMarkerRow : AppMarkerRow), true);
            _window.SetWindowField("_selectedTab", wall ? "global" : "app");
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private void Send() => _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });

        private void Pick(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            Send();
            Inherit.PickForTest = null;
        }

        private void Press(string rowId)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? shown : null;
            Send();
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator Marker_InFrontOfTheWall_TypedOnTheAppTab_OneUndo_SavedInItsCell()
        {
            yield return Open(false);
            var app = Host.Record(WallRegistrations.AppWorld);
            Assert.IsFalse(WorldCell.IsSet(app.classes.marker.lift_cm), "precondition: the app ships the framework's 5 cm");
            int undo = _window.UndoStepsLeft;
            Pick(WorldRows.MarkerLiftName, "7");
            Assert.AreEqual(7f, Host.Record(WallRegistrations.AppWorld).classes.marker.lift_cm, 1e-6, "app/world.json › classes.marker.lift_cm");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(7f, WorldClassResolver.MarkerCmOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "the runtime reads it");
            Pick(WorldRows.MarkerLiftName, "reset");
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.AppWorld).classes.marker.lift_cm), "reset: empty again, the framework's 5 cm");
        }

        [UnityTest]
        public IEnumerator Marker_InFrontOfTheWall_OnThe25_InheritsTheApps_ItsOwnWins()
        {
            yield return Open(true);
            Host.Record(WallRegistrations.AppWorld).classes.marker.lift_cm = 8f;
            yield return Repaint();
            Assert.AreEqual(8f, WorldClassResolver.MarkerCmOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "empty: the App tab's");
            Pick(WorldRows.MarkerLiftName, "3");
            Assert.AreEqual(3f, Host.Record(WallRegistrations.World).classes.marker.lift_cm, 1e-6, "world.json › classes.marker.lift_cm");
            Assert.AreEqual(3f, WorldClassResolver.MarkerCmOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "the wall wins");
        }

        [UnityTest]
        public IEnumerator Panel_InFrontOfTheWall_TypedOnTheAppTab_OneUndo_TheRuntimeReadsIt_ResetEmpty()
        {
            yield return Open(false, panel: true);
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.AppWorld).classes.panel.lift_cm), "precondition: the app ships the framework's 10 cm");
            Assert.AreEqual(WorldDepth.PanelCm, WorldClassResolver.PanelCmOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "empty: 10 cm");
            int undo = _window.UndoStepsLeft;
            Pick(WorldRows.PanelLiftName, "14");
            Assert.AreEqual(14f, Host.Record(WallRegistrations.AppWorld).classes.panel.lift_cm, 1e-6, "app/world.json › classes.panel.lift_cm");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(14f, WorldClassResolver.PanelCmOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "the runtime reads it");
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.AppWorld).classes.marker.lift_cm), "the marker's cell untouched");
            Pick(WorldRows.PanelLiftName, "reset");
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.AppWorld).classes.panel.lift_cm), "reset: empty again, 10 cm");
        }

        [UnityTest]
        public IEnumerator Panel_InFrontOfTheWall_OnThe25_InheritsTheApps_ItsOwnWins()
        {
            yield return Open(true, panel: true);
            Host.Record(WallRegistrations.AppWorld).classes.panel.lift_cm = 12f;
            yield return Repaint();
            Assert.AreEqual(12f, WorldClassResolver.PanelCmOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "empty: the App tab's");
            Pick(WorldRows.PanelLiftName, "6");
            Assert.AreEqual(6f, Host.Record(WallRegistrations.World).classes.panel.lift_cm, 1e-6, "world.json › classes.panel.lift_cm");
            Assert.AreEqual(6f, WorldClassResolver.PanelCmOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "the wall wins");
        }

        [UnityTest]
        public IEnumerator WorldLayers_ReadOnly_EveryLayerFrontToBack_ThePlayGreyedUntilPlay_ThenItsSteps()
        {
            yield return Open(false);
            var row = _drawn.FirstOrDefault(d => d.id == WorldRows.LayersRow && d.family == "press");
            Assert.AreEqual(WorldRows.PlayFirst, row.value, "out of Play: Press Play first");
            Assert.AreEqual("passive", _drawn.First(d => d.id == WorldRows.LayersRow).family, "the row itself is read only");
            foreach (var l in WorldStackRule.Layers)
            {
                StringAssert.Contains(l.Who, WorldRows.LayerLine(l), l.Name + ": its line names who draws it, from the rule");
                if (l.Setting != "") StringAssert.Contains("hidden by: " + l.Setting, WorldRows.LayerLine(l), l.Name + ": what hides it");
                if (l.LostWall != "") StringAssert.Contains("lost wall: " + l.LostWall, WorldRows.LayerLine(l), l.Name + ": the lost wall");
                if (l.GivesWay != "") StringAssert.Contains("gives way: " + l.GivesWay, WorldRows.LayerLine(l), l.Name + ": who gives way");
                if (l.Reserved) StringAssert.Contains("(reserved)", WorldRows.LayerLine(l), l.Name);
            }
            var steps = new List<int>();
            WorldRows.LayersForTest = i => { steps.Add(i); return true; };
            Press(WorldRows.LayersRow);
            Assert.AreEqual(0, steps.Count, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            for (int i = 0; i < WorldRows.LayerSteps.Length + 1; i++)
            {
                yield return Repaint();
                int want = i % WorldRows.LayerSteps.Length;
                StringAssert.Contains(WorldRows.LayerSteps[want], _drawn.First(d => d.id == WorldRows.LayersRow && d.family == "press").value, "the ▶ names its step");
                Press(WorldRows.LayersRow);
                Assert.AreEqual(want, steps[steps.Count - 1], "one step a press, then round again");
            }
        }
    }
}
