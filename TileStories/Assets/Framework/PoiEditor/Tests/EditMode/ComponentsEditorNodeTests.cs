// App > 1.2.5 Level 4 · Components in the real POI Editor.
// Its rows are the index's (bar surface picks, sizes, options, references, demos); a pick writes its cell, a slider its size, a demo its one click;
// a look change wears every bar again; Helpers and 1.2.7 Celebration write app/helpers.json, their ▶ rows play on the running wall; 1.2.8 › Visitor position shows as Figure, its ▶ steps the demo's states; Off the wall › Wall plan after, its ▶ reaches Away.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class ComponentsEditorNodeTests
    {
        private PoiEditorWindowHost _window;
        private EditorWindow _bars;
        private ThemeAsset _copy;
        private string _mode;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _drawn = new();

        [SetUp]
        public void SetUp()
        {
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));
            BarRows.AssetForTest = _copy;
            MessageRows.AssetForTest = _copy;
            _mode = ThemeController.Mode;
            _drawn.Clear();
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(BarRows.Part, null, true);
            EditorPartContext.SetOpen(MessageRows.Part, null, true);
            EditorPartContext.SetOpen(HelperRows.Part, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(BarRows.Part, null, false);
            EditorPartContext.SetOpen(MessageRows.Part, null, false);
            EditorPartContext.SetOpen(HelperRows.Part, null, false);
            HelperRows.OpenForTest = null;
            BarRows.AssetForTest = null;
            BarRows.OpenForTest = null;
            MessageRows.AssetForTest = null;
            MessageRows.OpenForTest = null;
            if (ThemeController.Mode != _mode) ThemeController.SetMode(_mode);
            _window?.Close();
            _window = null;
            if (_bars != null) _bars.Close();
            _bars = null;
            Object.DestroyImmediate(_copy);
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private static Event InputEvent() => new() { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" };

        private static IEnumerable<string> PickRows() => BarRows.PickRows;
        private static IEnumerable<string> MeasureRows() => BarRows.MeasureOf.Keys;
        private static IEnumerable<string> MessagePickRows() => MessageRows.PickRows;

        private string ThemeOf(string style)
        {
            var table = _copy.ToTable();
            return table.Themes.First(t => table.StyleOf(t) == style);
        }

        private string SelectedTab() =>
            (string)typeof(POIEditorToolWindow).GetField("_selectedTab", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_window.Editor);

        private IEnumerator Open(string style)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            _window.SetWindowField("_scope", new ScopeOptions(theme: ThemeOf(style), mode: _copy.DefaultMode));
            yield return Repaint();
        }

        private bool Click(string rowId, string pick)
        {
            bool took = false;
            EditorRowDrawers.PickForTest = (row, shown) =>
            {
                if (row.Id != rowId) return null;
                took = true;
                return pick ?? shown;
            };
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;
            return took;
        }

        private static readonly string[] OptionRows =
        {
            "app.design-system.ui-components.components-navigation-bar-deformation", "app.design-system.ui-components.components-navigation-bar-highlight",
            "app.design-system.ui-components.components-navigation-bar-highlight-look", "app.design-system.ui-components.sub-row-well-look",
            "app.design-system.ui-components.sub-row-period-keys",
        };
        private static readonly string[] PlaceFloatSizes =
            { "-eyebrow-lines", "-eyebrow-share", "-body-cap", "-body-h", "-picture-top", "-portrait", "-sub-in", "-knot" };

        private static readonly string[] MessageOptionRows =
            { "app.design-system.components.app-state-notices", "app.design-system.materials.glass-aurora", "app.design-system.materials.live-light" };

        [UnityTest]
        public IEnumerator TheNode_DrawsItsRows_FromTheIndex()
        {
            yield return Open("glass");
            var node = EditorIndex.Shared.Find(BarRows.Node).Node;
            Assert.AreEqual(("1.2.5", "Level 4 · Components"), (node.Number, node.Name), "Bars and rows are 1.2.5's, level 4 (AT-270)");
            var rows = node.RowsOf(BarRows.Part).ToList();
            var want = PickRows().Concat(MeasureRows()).Concat(OptionRows)
                .Concat(new[] { BarRows.LabelGapRow, BarRows.SectionsRow, BarRows.DemoRow, BarRows.PageRow, BarRows.TopBarsRow });
            CollectionAssert.AreEquivalent(want, rows.Select(r => r.Id), "one row per part pick, the sizes, the bars' options, the references and the demos");
            CollectionAssert.AreEqual(new[] { BarRows.DemoRow, BarRows.PageRow, BarRows.TopBarsRow }, rows.TakeLast(3).Select(r => r.Id), "the three demos close the node");
            foreach (var row in rows)
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                Assert.AreEqual((row.Name, row.Help), (d.Label, d.Help), row.Id + ": the index's name and (i)");
            }
            foreach (string id in PickRows()) Assert.AreEqual("choice", _drawn.Single(x => x.Id == id).Family, id + ": a surface pick");
            foreach (string id in MeasureRows()) Assert.AreEqual("number", _drawn.Single(x => x.Id == id).Family, id + ": a slider");
        }

        [UnityTest]
        public IEnumerator OnePick_PerPartRow_WritesItsSurface_KeepsItsLines([ValueSource(nameof(PickRows))] string rowId)
        {
            yield return Open("balloons");
            string style = "balloons", mode = _copy.DefaultMode, token = BarRows.TokenOf(rowId);
            string before = ElementRows.OwnPick(_copy, style, mode, token);
            Assert.IsNotNull(before, rowId + ": the theme holds the pick");
            string want = ElementRows.SurfaceOf(before) == "sunk" ? "raised n3" : "sunk";
            string other = _copy.ModeKeys.First(m => m != mode);
            string otherBefore = ElementRows.OwnPick(_copy, style, other, token);

            Click(rowId, want);

            string now = ElementRows.OwnPick(_copy, style, mode, token);
            Assert.AreEqual(want, ElementRows.SurfaceOf(now), rowId + ": the pick wrote the scope's surface");
            Assert.AreEqual(ElementRows.MarksOf(before), ElementRows.MarksOf(now), rowId + ": its lines kept");
            Assert.AreEqual(otherBefore, ElementRows.OwnPick(_copy, style, other, token), rowId + ": the other mode's cell is untouched");
            var resolver = _copy.ResolverFor(mode, new[] { "style-" + style });
            Assert.IsTrue(resolver.TryPick(token, out string seen), rowId + ": the bars resolve the pick");
            Assert.IsTrue(ComponentPicks.IsPick(token), rowId + ": a level-4 pick the bars read");
            Assert.AreEqual(ElementPick.Parse(now).ToString(), ElementPick.Parse(seen).ToString(), rowId + ": what every bar reads is the edit");
            Undo.PerformUndo();
            Assert.AreEqual(before, ElementRows.OwnPick(_copy, style, mode, token), rowId + ": one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator OneSlide_PerSizeRow_WritesItsCell([ValueSource(nameof(MeasureRows))] string rowId)
        {
            yield return Open("glass");
            string style = "glass", mode = _copy.DefaultMode, token = BarRows.MeasureOf[rowId];
            float before = SurfaceRows.Own(_copy, style, mode, token).Value;
            var range = EditorIndex.Shared.Find(BarRows.Node).Node.RowsOf(BarRows.Part).Single(r => r.Id == rowId).Range;
            float want = (float)(before > (range.Min + range.Max) / 2 ? range.Min + (range.Max - range.Min) / 4 : range.Max - (range.Max - range.Min) / 4);
            want = (float)(range.Min + System.Math.Round((want - range.Min) / range.Step) * range.Step);

            Click(rowId, want.ToString(CultureInfo.InvariantCulture));

            Assert.AreEqual(want, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": the slide wrote the scope's cell");
            Undo.PerformUndo();
            Assert.AreEqual(before, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator CardBarSections_OneClick_ShowsTheCardsSections()
        {
            yield return Open("glass");
            var sections = EditorIndex.Shared.Find("card.sections").Node;
            StringAssert.Contains(sections.Number + " " + sections.Name, _drawn.Single(x => x.Id == BarRows.SectionsRow).Value, "the reference names its home");
            Assert.IsTrue(Click(BarRows.SectionsRow, null), "precondition: the reference took the click");
            Assert.AreEqual("card", SelectedTab(), "one click shows the card's tab, where the sections live");
        }

        [UnityTest]
        public IEnumerator LabelGap_OneClick_StaysOnElementsTab()
        {
            yield return Open("glass");
            var elements = EditorIndex.Shared.Find(ElementRows.Node).Node;
            StringAssert.Contains(elements.Number + " " + elements.Name, _drawn.Single(x => x.Id == BarRows.LabelGapRow).Value, "the label gap's one home is Elements");
            Assert.IsTrue(Click(BarRows.LabelGapRow, null), "the reference took the click");
            Assert.AreEqual("app", SelectedTab(), "Elements is on this tab: the click keeps the App tab");
        }

        [UnityTest]
        public IEnumerator DemoScreen_OnePick_OpensThatWall([Values("normal", "interior")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            BarRows.OpenForTest = opened.Add;
            yield return Open("balloons");
            var others = BarRows.DemoOf.Keys.Where(k => k != wall).ToList();
            foreach (var pick in new[] { wall }.Concat(others).Append(wall))
            {
                Click(BarRows.DemoRow, pick);
                yield return Repaint();
            }
            Assert.AreEqual(BarRows.DemoOf[others.Last()], opened[opened.Count - 2], "the wall picked before opens its demo screen");
            Assert.AreEqual(BarRows.DemoOf[wall], opened.Last(), wall + ": one pick opens that wall's level-4 demo screen");
        }

        [UnityTest]
        public IEnumerator ComponentsPage_OnePick_OpensIt()
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            BarRows.OpenForTest = opened.Add;
            yield return Open("glass");
            Assert.IsTrue(Click(BarRows.PageRow, null), "precondition: the row took the press");
            yield return Repaint();
            CollectionAssert.AreEqual(new[] { ComponentGalleryHarness.Page.DemoComponents }, opened, "one pick opens the components page");
        }

        [UnityTest]
        public IEnumerator TopBarsPage_OnePick_OpensIt()
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            BarRows.OpenForTest = opened.Add;
            yield return Open("glass");
            Assert.IsTrue(Click(BarRows.TopBarsRow, null), "precondition: the row took the press");
            yield return Repaint();
            CollectionAssert.AreEqual(new[] { ComponentGalleryHarness.Page.DemoTopBars }, opened, "one pick opens the top bars page, the top bar with its filters on it");
        }

        [UnityTest]
        public IEnumerator TheMessagesNode_DrawsItsRows_FromTheIndex()
        {
            yield return Open("glass");
            var node = EditorIndex.Shared.Find(MessageRows.Node).Node;
            Assert.AreEqual("1.2.5", node.Number, "Messages and Guide are 1.2.5's, level 4 (AT-270)");
            var rows = node.RowsOf(MessageRows.Part).ToList();
            CollectionAssert.AreEqual(ComponentPicks.MessageTokens.Select(MessageRows.RowOf).Concat(MessageOptionRows).Append(MessageRows.PageRow)
                .Append(MessageRows.FloatRow).Concat(PlaceFloatSizes.Select(size => MessageRows.FloatRow + size)), rows.Select(r => r.Id),
                "one row per level-4 message token, in the picks' order, the messages' options, the page, then the place float and its eight sizes");
            foreach (var row in rows)
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                Assert.AreEqual((row.Name, row.Help), (d.Label, d.Help), row.Id + ": the index's name and (i)");
            }
            foreach (string id in MessagePickRows())
            {
                Assert.AreEqual("choice", _drawn.Single(x => x.Id == id).Family, id + ": a surface pick");
                Assert.IsTrue(ComponentPicks.IsPick(MessageRows.TokenOf(id)), id + ": a level-4 pick the messages read");
            }
            Assert.AreEqual(ComponentPicks.PinFace, MessageRows.TokenOf(MessageRows.PinFaceRow), "the one row that is not a surface is the pin face");
        }

        [UnityTest]
        public IEnumerator OnePick_PerMessageRow_WritesItsSurface_KeepsItsLines([ValueSource(nameof(MessagePickRows))] string rowId)
        {
            yield return Open("balloons");
            string style = "balloons", mode = _copy.DefaultMode, token = MessageRows.TokenOf(rowId);
            string before = ElementRows.OwnPick(_copy, style, mode, token);
            Assert.IsNotNull(before, rowId + ": the theme holds the pick");
            string want = ElementRows.SurfaceOf(before) == "sunk" ? "raised n3" : "sunk";
            string other = _copy.ModeKeys.First(m => m != mode);
            string otherBefore = ElementRows.OwnPick(_copy, style, other, token);

            Assert.IsTrue(Click(rowId, want), rowId + ": precondition, the row took the pick");

            string now = ElementRows.OwnPick(_copy, style, mode, token);
            Assert.AreEqual(want, ElementRows.SurfaceOf(now), rowId + ": the pick wrote the scope's surface");
            Assert.AreEqual(ElementRows.MarksOf(before), ElementRows.MarksOf(now), rowId + ": its lines kept");
            Assert.AreEqual(otherBefore, ElementRows.OwnPick(_copy, style, other, token), rowId + ": the other mode's cell is untouched");
            var resolver = _copy.ResolverFor(mode, new[] { "style-" + style });
            Assert.IsTrue(resolver.TryPick(token, out string seen), rowId + ": the messages resolve the pick");
            Assert.AreEqual(ElementPick.Parse(now).ToString(), ElementPick.Parse(seen).ToString(), rowId + ": what every message reads is the edit");
            Undo.PerformUndo();
            Assert.AreEqual(before, ElementRows.OwnPick(_copy, style, mode, token), rowId + ": one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator PinFace_ShowsItsDerivedValue_PerLook([Values("glass", "balloons")] string style)
        {
            yield return Open(style);
            string own = ElementRows.OwnPick(_copy, style, _copy.DefaultMode, ComponentPicks.PinFace);
            StringAssert.StartsWith("hsv ", own, style + ": precondition, the theme holds the derived value");
            Assert.AreEqual(("passive", own), _drawn.Where(x => x.Id == MessageRows.PinFaceRow).Select(x => (x.Family, x.Value)).Single(),
                style + ": the pin face shows the scope's value, no surface popup");
        }

        [UnityTest]
        public IEnumerator MessagesPage_OnePick_OpensIt()
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            MessageRows.OpenForTest = opened.Add;
            yield return Open("glass");
            Assert.IsTrue(Click(MessageRows.PageRow, null), "precondition: the row took the press");
            yield return Repaint();
            CollectionAssert.AreEqual(new[] { ComponentGalleryHarness.Page.DemoMessages }, opened, "one pick opens the messages page");
        }

        [UnityTest]
        public IEnumerator APickEdit_OrALookChange_WearsEveryBarAgain()
        {
            _bars = ScriptableObject.CreateInstance<EditorWindow>();
            _bars.titleContent = new GUIContent("ComponentsEditorNodeTests");
            UnityBehind.ShowUtility(_bars);
            _bars.position = new Rect(120, 120, 420, 320);
            var root = new VisualElement();
            ThemeController.Apply(root);
            var bar = new TsNavBar();
            var filters = new TsFilterPanel("Media");
            root.Add(bar);
            root.Add(filters);
            _bars.rootVisualElement.Add(root);
            yield return null;
            var parts = new (VisualElement Part, string Token)[] { (bar.Body, ComponentPicks.NavBarBody), (filters, ComponentPicks.FiltersBody), (filters.Inner, ComponentPicks.FiltersInner) };
            foreach (var (part, token) in parts)
            {
                Assert.IsNotNull(part.panel, token + ": precondition, the bar is on a panel");
                Assert.AreEqual((SurfaceDepth?)ComponentPicks.Of(part, token).Depth, TsSurface.DepthOf(part), token + ": the part wears its theme pick");
                Assert.IsNotNull(TsSurface.LookOf(part), token + ": settled to a level-1 look, so a face edit in Surfaces reaches it");
            }

            foreach (var (part, _) in parts) TsSurface.Bare(part);
            ButtonStates.Restyle();
            foreach (var (part, token) in parts) Assert.IsTrue(TsSurface.Worn(part) && part.ClassListContains(TsSurface.Level), token + ": a pick cell's edit wears it again");

            foreach (var (part, _) in parts) TsSurface.Bare(part);
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            string shown = _mode.Length > 0 ? _mode : theme.DefaultMode;
            ThemeController.SetMode(theme.ModeKeys.First(m => m != shown));
            foreach (var (part, token) in parts) Assert.IsTrue(TsSurface.Worn(part) && part.ClassListContains(TsSurface.Level), token + ": a look change wears it again");
        }
        private AppHelpersSettings HelpersRecord =>
            ((IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_window.Editor))
            .Record(AppShellRegistrations.Helpers);

        [UnityTest]
        public IEnumerator TheHelpersGroup_DrawsItsRows_ASlideAndAPickWriteTheRecord_OneUndoEach()
        {
            yield return Open("glass");
            var rows = EditorIndex.Shared.Find(HelperRows.Node).Node.RowsOf(HelperRows.Part).Select(r => r.Id).ToList();
            CollectionAssert.AreEqual(new[] { HelperRows.RunLengthRow, HelperRows.EdgeLightRow, HelperRows.PageRow, HelperRows.PointerRow, HelperRows.FigureRow,
                HelperRows.FigureSizeRow, HelperRows.MoveRow, HelperRows.WallHighlightRow }, rows, "run length, edge light, the page, then the 3D helpers, the figure's size beside it, the wall highlight");
            var wall = EditorIndex.Shared.AllNodes().SelectMany(n => n.Rows).First(r => r.Id == HelperRows.WallHighlightRow);
            Assert.AreEqual(("row", 0), (wall.Kind, wall.Options.Count), "1.2.5 › Wall highlight: a ▶, no forms to pick");
            Assert.AreEqual(("press", WorldRows.PlayFirst), _drawn.Where(x => x.Id == HelperRows.WallHighlightRow).Select(x => (x.Family, x.Value)).Single(), "drawn as its ▶, greyed out of Play");
            StringAssert.Contains("nothing dims", wall.Help);
            var frame = EditorIndex.Shared.AllNodes().SelectMany(n => n.Rows).First(r => r.Id == "app.design-system.ui-components.show-frame");
            Assert.AreEqual("passive", frame.Kind, "1.2.7 › Show frame stays read only");
            StringAssert.Contains("nothing dims", frame.Help, "its help says the frame dims nothing");
            StringAssert.Contains("flies in from", DesignRows.ShowFrameLine(), "its line tells the entry run");
            Assert.AreEqual(("number", "2"), _drawn.Where(x => x.Id == HelperRows.RunLengthRow).Select(x => (x.Family, x.Value)).Single(), "a slider, default 2");
            Assert.AreEqual(("choice", "ellipse"), _drawn.Where(x => x.Id == HelperRows.EdgeLightRow).Select(x => (x.Family, x.Value)).Single(), "a pick, default ellipse");
            Assert.AreEqual(("choice", "m"), _drawn.Where(x => x.Id == HelperRows.FigureSizeRow).Select(x => (x.Family, x.Value)).Single(), "a pick, default m");

            int undo = _window.UndoStepsLeft;
            Assert.IsTrue(Click(HelperRows.RunLengthRow, "4"), "precondition: the slider took the slide");
            Assert.AreEqual(4, HelpersRecord.run_length, "the slide wrote app/helpers.json's run_length");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            yield return _window.PressUndo();
            Assert.AreEqual(2, HelpersRecord.run_length, "one Undo step restores it");

            Assert.IsTrue(Click(HelperRows.EdgeLightRow, "rim"), "precondition: the pick took the click");
            Assert.AreEqual("rim", HelpersRecord.edge_light, "the pick wrote edge_light");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            yield return _window.PressUndo();
            Assert.AreEqual("ellipse", HelpersRecord.edge_light, "one Undo step restores it");

            Assert.IsTrue(Click(HelperRows.FigureSizeRow, "l"), "precondition: the pick took the click");
            Assert.AreEqual("l", HelpersRecord.figure_size, "the pick wrote figure_size");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            yield return _window.PressUndo();
            Assert.AreEqual("m", HelpersRecord.figure_size, "one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator The3DHelpers_EachPlayRow_GreyOutOfPlay_InPlayEachPressShowsTheNextStep()
        {
            var steps = new List<(string Row, int At)>();
            HelperRows.StepForTest = (row, at) => steps.Add((row, at));
            try
            {
                yield return Open("glass");
                foreach (var id in new[] { HelperRows.PointerRow, HelperRows.FigureRow, HelperRows.MoveRow, HelperRows.WallHighlightRow })
                {
                    Assert.AreEqual(("press", WorldRows.PlayFirst), _drawn.Where(x => x.Id == id).Select(x => (x.Family, x.Value)).Single(), id + ": a greyed ▶ out of Play");
                    Click(id, null);
                }
                Assert.IsEmpty(steps, "out of Play: nothing shows");
                WorldRows.PlayingForTest = () => true;
                yield return Repaint();
                StringAssert.StartsWith(HelperRows.PointerWords, _drawn.Single(x => x.Id == HelperRows.PointerRow).Value);
                for (int i = 0; i <= HelperRows.FigureSteps; i++) { Click(HelperRows.FigureRow, null); yield return Repaint(); }
                for (int i = 0; i < 3; i++) { Click(HelperRows.MoveRow, null); yield return Repaint(); }
                Click(HelperRows.WallHighlightRow, null);
                StringAssert.StartsWith(HelperRows.HighlightWords, _drawn.Single(x => x.Id == HelperRows.WallHighlightRow).Value);
                Assert.AreEqual((HelperRows.WallHighlightRow, 0), steps.Last(), "the wall highlight shows on the wall");
                Click(HelperRows.PointerRow, null);
                var figure = steps.Where(x => x.Row == HelperRows.FigureRow).Select(x => x.At).ToList();
                Assert.AreEqual(HelperRows.FigureSteps + 1, figure.Count, "one step a press");
                for (int i = 1; i < figure.Count; i++) Assert.AreEqual((figure[i - 1] + 1) % HelperRows.FigureSteps, figure[i], "each press, the next way");
                CollectionAssert.AreEquivalent(Enumerable.Range(0, HelperRows.FigureSteps), figure.Distinct(), "every way and the arrival, then again");
                Assert.AreEqual("arrival", HelperRows.FigureStep(HelperRows.FigureSteps - 1), "the arrival last");
                var move = steps.Where(x => x.Row == HelperRows.MoveRow).Select(x => HelperRows.MoveViews[x.At]).ToList();
                Assert.AreEqual(3, move.Count);
                Assert.AreNotEqual(move[0], move[1], "the next press, the next view");
                Assert.AreEqual(move[0], move[2], "two views, then again");
                Assert.AreEqual((HelperRows.PointerRow, 0), steps.Last(), "the pointer shows its eight directions at once");
            }
            finally
            {
                HelperRows.StepForTest = null;
                WorldRows.PlayingForTest = null;
            }
        }

        [UnityTest]
        public IEnumerator TheNodesHelpLine_TooLongForItsLine_WrapsUnderIt_InsideTheWindow()
        {
            const string node = "app.design-system.ui-components";
            OutlineFolds.SetNodeOpen("app.design-system", true);
            yield return Open("glass");
            yield return _window.Resize(900f);
            yield return Repaint();
            yield return Repaint();
            string at = OutlineFolds.ProbePrefix + node;
            Assert.IsTrue(_window.ScreenRects.TryGetValue(at + "#0", out var title), "1.2.5's fold line drawn");
            Assert.IsTrue(_window.ScreenRects.TryGetValue(at + POIEditorToolWindow.SubProbe + "#0", out var sub), "its help line drawn");
            float right = _window.RootScreen.x + _window.Width;
            Assert.LessOrEqual(sub.xMax, right + 1f, "the help line inside the window: " + sub + " (window right " + right + ")");
            Assert.GreaterOrEqual(sub.yMin, title.yMax - 1f, "too long for its line: under the title");
            Assert.Greater(sub.height, EditorStyles.miniLabel.CalcSize(new GUIContent("x")).y * 1.5f, "wrapped onto more lines, never cut: " + sub.height);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TheHelpersGroup_WithItsWrappedHelpLine()
        {
            EditorPartContext.SetOpen(BarRows.Part, null, false);
            EditorPartContext.SetOpen(MessageRows.Part, null, false);
            OutlineFolds.SetNodeOpen("app.design-system", true);
            OutlineFolds.SetNodeOpen("app.design-system.ui-components", true);
            yield return Open("glass");
            yield return Repaint();
            yield return _window.ScrollTo(OutlineFolds.ProbePrefix + "app.design-system.ui-components#0");
            yield return Repaint();
            string to = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-HELPERS-5", "raw"));
            System.IO.Directory.CreateDirectory(to);
            _window.SavePrint(System.IO.Path.Combine(to, "editor.png"));
        }

        [UnityTest]
        public IEnumerator VisitorPosition_ShowsAsFigure_ReadOnly_ThePlayStepsEveryDemoState()
        {
            int walked = 0;
            var steps = new List<WorldStatesDemo.VisitorStep>();
            StandingRows.WalkForTest = () => { walked++; steps.Add(StandingRows.Step); return true; };
            const string node = "app.design-system.in-the-world", part = "ap:world";
            EditorPartContext.SetOpen(part, null, true);
            OutlineFolds.SetNodeOpen(node, true);
            try
            {
                yield return Open("glass");
                var shows = _drawn.Where(x => x.Id == StandingRows.ShowsRow).ToList();
                Assert.AreEqual(1, shows.Count, "Shows as drawn once");
                Assert.AreEqual(("passive", StandingRows.ShowsAs), (shows[0].Family, shows[0].Value), "Shows as: Figure, read only");
                Assert.AreEqual(("press", WorldRows.PlayFirst), _drawn.Where(x => x.Id == StandingRows.WhatRow).Select(x => (x.Family, x.Value)).Single(), "a greyed ▶ out of Play");
                Click(StandingRows.WhatRow, null);
                Assert.AreEqual(0, walked, "out of Play: nothing");
                WorldRows.PlayingForTest = () => true;
                yield return Repaint();
                Assert.AreEqual(StandingRows.WalkWords, _drawn.Single(x => x.Id == StandingRows.WhatRow).Value);
                int n = WorldStatesDemo.VisitorSteps.Length;
                for (int i = 0; i <= n; i++) { Click(StandingRows.WhatRow, null); yield return Repaint(); }
                Assert.AreEqual(n + 1, walked, "one state a press");
                CollectionAssert.AreEquivalent(WorldStatesDemo.VisitorSteps, steps.Take(n), "every state of the demo once: left, right, far, near, diagonal, arrival, Toward");
                Assert.AreEqual(steps[0], steps[n], "then again");
            }
            finally
            {
                StandingRows.WalkForTest = null;
                WorldRows.PlayingForTest = null;
                EditorPartContext.SetOpen(part, null, false);
                OutlineFolds.ForgetNode(node);
            }
        }

        private TileStories.Data.WorldDocument WorldRecord =>
            ((IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_window.Editor))
            .Record(WallRegistrations.AppWorld);

        [UnityTest]
        public IEnumerator OffTheWall_WallPlanAfter_OwnInSeconds_OneUndo_ThePlayReachesAway()
        {
            const string node = "app.design-system.in-the-world", part = "ap:world";
            var shown = typeof(WorldStatesDemo).GetProperty(nameof(WorldStatesDemo.OffWallShown));
            var was = WorldStatesDemo.OffWallShown;
            int played = 0;
            WorldRows.OffWallForTest = () => { played++; shown.SetValue(null, WorldStatesDemo.OffWallNext); return true; };
            EditorPartContext.SetOpen(part, null, true);
            OutlineFolds.SetNodeOpen(node, true);
            try
            {
                yield return Open("glass");
                Assert.AreEqual(1.0, WorldClassResolver.PlanAfterOf(null, WorldRecord), 1e-9, "empty: the framework's 1 s");
                int undo = _window.UndoStepsLeft;
                Inherit.PickForTest = l => l == "Wall plan after (s)" ? "2" : null;
                _window.Send(InputEvent());
                Inherit.PickForTest = null;
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "1.2.8 › Off the wall › Wall plan after (s) drawn and typed: one Undo step");
                Assert.AreEqual(2.0, WorldClassResolver.PlanAfterOf(null, WorldRecord), 1e-6, "the rule reads app/world.json › off_wall.plan_after_s");
                StringAssert.Contains("\"plan_after_s\":2", JsonUtility.ToJson(WorldRecord.off_wall));
                WorldRows.PlayingForTest = () => true;
                shown.SetValue(null, WorldStatesDemo.OffWallStage.Away);
                var names = new List<string>();
                int n = System.Enum.GetValues(typeof(WorldStatesDemo.OffWallStage)).Length;
                for (int i = 0; i < n; i++)
                {
                    yield return Repaint();
                    names.Add(_drawn.Single(x => x.Id == WorldRows.OffWallRow).Value);
                    Click(WorldRows.OffWallRow, null);
                }
                Assert.AreEqual(n, played, "one state a press");
                CollectionAssert.AreEqual(new[] { "Start", "Lost", "Continued", "Found", "Away" }.Select(x => "▶ " + x + " on the Game view"), names, "the ▶ steps Start, Lost, Continued, Found, then Away");
            }
            finally
            {
                Inherit.PickForTest = null;
                WorldRows.OffWallForTest = null;
                WorldRows.PlayingForTest = null;
                shown.SetValue(null, was);
                EditorPartContext.SetOpen(part, null, false);
                OutlineFolds.ForgetNode(node);
            }
        }

        [UnityTest]
        public IEnumerator HelpersPage_OnePick_OpensThatWall([Values("normal", "interior")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            HelperRows.OpenForTest = opened.Add;
            yield return Open("glass");
            var others = HelperRows.PageOf.Keys.Where(k => k != wall).ToList();
            foreach (var pick in new[] { wall }.Concat(others).Append(wall))
            {
                Click(HelperRows.PageRow, pick);
                yield return Repaint();
            }
            Assert.AreEqual(HelperRows.PageOf[wall], opened.Last(), wall + ": one pick opens that wall's helpers page");
        }

        private IEnumerator OpenItemPage()
        {
            ItemPageRows.AssetForTest = _copy;
            EditorPartContext.SetOpen(ItemPageRows.Part, null, true);
            OutlineFolds.SetNodeOpen(ItemPageRows.Node, true);
            yield return Open("glass");
        }

        private static void CloseItemPage()
        {
            ItemPageRows.AssetForTest = null;
            ItemPageRows.OpenForTest = null;
            EditorPartContext.SetOpen(ItemPageRows.Part, null, false);
            OutlineFolds.ForgetNode(ItemPageRows.Node);
        }

        [UnityTest]
        public IEnumerator TheItemPage_SlidersWriteTheSharedTokens_OneUndoEach_TheDemoOpensAtItsMoment()
        {
            var opened = new List<string>();
            ItemPageRows.OpenForTest = opened.Add;
            try
            {
                yield return OpenItemPage();
                var node = EditorIndex.Shared.Find(ItemPageRows.Node).Node;
                Assert.AreEqual("1.2.6", node.Number, "the item page is a level-5 skeleton: 1.2.6");
                CollectionAssert.AreEqual(new[] { ItemPageRows.BlockMinRow, ItemPageRows.HideRow, ItemPageRows.MagnetRow, ItemPageRows.FullRow, ItemPageRows.DemoRow, ItemPageRows.ScrollWorldRow },
                    node.RowsOf(ItemPageRows.Part).Select(r => r.Id), "the three sizes, the full view's seconds (a reference), the demo, then the scroll page in the world (U-MD11)");
                foreach (string rowId in ItemPageRows.TokenOf.Keys) Assert.AreEqual("number", _drawn.Single(x => x.Id == rowId).Family, rowId + ": a slider");
                foreach (var (rowId, token) in ItemPageRows.TokenOf)
                {
                    float before = ItemPageRows.Own(_copy, token).Value;
                    var range = node.RowsOf(ItemPageRows.Part).Single(r => r.Id == rowId).Range;
                    float want = (float)(before > (range.Min + range.Max) / 2 ? range.Min : range.Max);
                    Assert.IsTrue(Click(rowId, want.ToString(CultureInfo.InvariantCulture)), "precondition: the slider took the click");
                    Assert.AreEqual(want, ItemPageRows.Own(_copy, token).Value, 0.01f, rowId + ": the slide wrote the theme's shared " + token);
                    Undo.PerformUndo();
                    Assert.AreEqual(before, ItemPageRows.Own(_copy, token).Value, 0.01f, rowId + ": one Undo step restores it");
                }
                Assert.AreEqual("ref", node.RowsOf(ItemPageRows.Part).Single(r => r.Id == ItemPageRows.FullRow).Kind, "the seconds stay 1.2.9's Media row");
                Click(ItemPageRows.DemoRow, ComponentGalleryItemPage.Full);
                yield return Repaint();
                StringAssert.StartsWith(ItemPageRows.OpenWords, _drawn.Single(x => x.Id == ItemPageRows.DemoRow && x.Family == "press").Value, "a \u25b6 beside the pick");
                Click(ItemPageRows.DemoRow, null);
                CollectionAssert.Contains(opened, ComponentGalleryItemPage.Full, "\u25b6 opens the demo at the picked moment");
            }
            finally { CloseItemPage(); }
        }

        private IEnumerator OpenCelebration()
        {
            EditorPartContext.SetOpen(CelebrationRows.Part, null, true);
            OutlineFolds.SetNodeOpen(CelebrationRows.Node, true);
            yield return Open("glass");
        }

        private static void CloseCelebration()
        {
            CelebrationRows.PlayForTest = null;
            CelebrationRows.OpenForTest = null;
            WorldRows.PlayingForTest = null;
            EditorPartContext.SetOpen(CelebrationRows.Part, null, false);
            OutlineFolds.ForgetNode(CelebrationRows.Node);
        }

        [UnityTest]
        public IEnumerator TheCelebrationGroup_SnapAndGoalPicksWriteTheRecord_OneUndoEach()
        {
            try
            {
                yield return OpenCelebration();
                var node = EditorIndex.Shared.Find(CelebrationRows.Node).Node;
                Assert.AreEqual("1.2.7", node.Number, "Celebration sits in 1.2.7 Effects and motion");
                CollectionAssert.AreEqual(new[] { CelebrationRows.SnapRow, CelebrationRows.GoalRow, CelebrationRows.PageRow, CelebrationRows.PlayRow },
                    node.RowsOf(CelebrationRows.Part).Select(r => r.Id), "snap, goal, the page, then the play row");
                Assert.AreEqual(("choice", "rim"), _drawn.Where(x => x.Id == CelebrationRows.SnapRow).Select(x => (x.Family, x.Value)).Single(), "a pick, default rim");
                Assert.AreEqual(("choice", "stars"), _drawn.Where(x => x.Id == CelebrationRows.GoalRow).Select(x => (x.Family, x.Value)).Single(), "a pick, default stars");
                CollectionAssert.AreEqual(new[] { "rim", "seal", "burst", "off" }, node.RowsOf(CelebrationRows.Part).First().Options.Select(o => o.Key));

                int undo = _window.UndoStepsLeft;
                Assert.IsTrue(Click(CelebrationRows.SnapRow, "seal"), "precondition: the pick took the click");
                Assert.AreEqual("seal", HelpersRecord.celebrate.snap, "the pick wrote app/helpers.json's celebrate.snap");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
                yield return _window.PressUndo();
                Assert.AreEqual("rim", HelpersRecord.celebrate.snap, "one Undo step restores it");

                Assert.IsTrue(Click(CelebrationRows.GoalRow, "medal"), "precondition: the pick took the click");
                Assert.AreEqual("medal", HelpersRecord.celebrate.goal, "the pick wrote celebrate.goal");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
                yield return _window.PressUndo();
                Assert.AreEqual("stars", HelpersRecord.celebrate.goal, "one Undo step restores it");
            }
            finally { CloseCelebration(); }
        }

        [UnityTest]
        public IEnumerator TheCelebrationPlay_GreysOutOfPlay_InPlayEachFormPlaysWithItsCost()
        {
            var played = new List<int>();
            CelebrationRows.PlayForTest = played.Add;
            try
            {
                yield return OpenCelebration();
                Assert.AreEqual(WorldRows.PlayFirst, _drawn.Single(x => x.Id == CelebrationRows.PlayRow && x.Family == "press").Value, "a greyed \u25b6 out of Play");
                Click(CelebrationRows.PlayRow, CelebrateDemo.Forms[1].Name);
                Assert.IsEmpty(played, "out of Play: nothing plays");
                WorldRows.PlayingForTest = () => true;
                for (int at = 0; at < CelebrateDemo.Forms.Length; at++)
                {
                    Click(CelebrationRows.PlayRow, CelebrateDemo.Forms[at].Name);
                    yield return Repaint();
                    string words = _drawn.Single(x => x.Id == CelebrationRows.PlayRow && x.Family == "press").Value;
                    StringAssert.StartsWith(CelebrationRows.PlayWords + " " + CelebrateDemo.Forms[at].Name, words, "the picked form named on its \u25b6");
                    StringAssert.EndsWith("(" + CelebrationRows.Cost(at) + ")", words, "its particles against the budget beside it");
                }
                CollectionAssert.AreEqual(Enumerable.Range(0, CelebrateDemo.Forms.Length), played, "one click on a form plays that form");
                foreach (var f in CelebrateDemo.Forms)
                    Assert.LessOrEqual(CelebrateRule.Particles(f.Kind, f.Form, true, f.Stars), CelebrateRule.ParticleBudget, f.Name + ": within the budget");
            }
            finally { CloseCelebration(); }
        }

        [UnityTest]
        public IEnumerator CelebrationPage_OnePick_OpensThatWall([Values("normal", "interior")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            CelebrationRows.OpenForTest = opened.Add;
            try
            {
                yield return OpenCelebration();
                foreach (var pick in new[] { wall }.Concat(CelebrationRows.PageOf.Keys.Where(k => k != wall)).Append(wall))
                {
                    Click(CelebrationRows.PageRow, pick);
                    yield return Repaint();
                }
                Assert.AreEqual(CelebrationRows.PageOf[wall], opened.Last(), wall + ": one pick opens that wall's celebration page");
            }
            finally { CloseCelebration(); }
        }

        [UnityTest]
        public IEnumerator GesturesPage_InEffectsAndMotion_OnePressOpensIt()
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            GestureRows.OpenForTest = opened.Add;
            try
            {
                EditorPartContext.SetOpen(GestureRows.Part, null, true);
                OutlineFolds.SetNodeOpen(GestureRows.Node, true);
                yield return Open("glass");
                var node = EditorIndex.Shared.Find(GestureRows.Node).Node;
                Assert.AreEqual("1.2.7", node.Number, "Gestures sit in 1.2.7 Effects and motion");
                CollectionAssert.AreEqual(new[] { GestureRows.PageRow }, node.RowsOf(GestureRows.Part).Select(r => r.Id));
                Assert.AreEqual(("press", GestureRows.OpenWords), _drawn.Where(x => x.Id == GestureRows.PageRow).Select(x => (x.Family, x.Value)).Single(), "a \u25b6");
                Assert.IsEmpty(opened, "drawing opens nothing");
                Assert.IsTrue(Click(GestureRows.PageRow, null), "precondition: the press took the click");
                yield return Repaint();
                CollectionAssert.AreEqual(new[] { ComponentGalleryHarness.Page.Gestures }, opened, "one press opens the Gestures page");
            }
            finally
            {
                GestureRows.OpenForTest = null;
                EditorPartContext.SetOpen(GestureRows.Part, null, false);
                OutlineFolds.ForgetNode(GestureRows.Node);
            }
        }
    }
}
