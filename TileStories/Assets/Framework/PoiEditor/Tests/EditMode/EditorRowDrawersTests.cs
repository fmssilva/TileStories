using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Rows drawn from the index in the real POI Editor window, and a planted index.
    // 1.2.1 Looks, 1.2.5 Motion, 1.2.3's passives and 1.5's one row.
    // Each row's label and (i) are the index's, in its order; a knob shows and edits the cell of the window's scope and nothing
    // else; the plain rows write their field; every edit is one Undo step, marks the wall unsaved and changes the live push's
    // fingerprint; drawing never writes. A planted index proves the switch, a nested group and a row not bound yet.
    // A popup's menu cannot be clicked from a test: the pick is handed in (EditorRowDrawers.PickForTest) on a real input event,
    // and everything after it is the window's own path.
    [Category("PoiEditor")]
    public class EditorRowDrawersTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string[] OpenParts = { "ap:look", "ap:motion", "ap:type", "ap:frames", "ap:fonts", "ap:icons", "ap:comp", "ap:defaults", "ap:fxdef", "pol:perf", "p:x" };

        private PoiEditorWindowHost _window;
        // Each row drawn on the last repaint, in order: id -> (family, label, help, value)
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _drawn = new List<(string, string, string, string, string)>();
        private readonly Dictionary<string, string> _foldouts = new Dictionary<string, string>();

        private static EditorIndex Index => EditorIndex.Shared;
        private static EditorIndex.Node Node(string id) => Index.Find(id).Node;
        private static ThemeTable Table => ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _foldouts.Clear();
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.FoldoutProbe = (key, title) => _foldouts[key] = title;
            foreach (string part in OpenParts) EditorPartContext.SetOpen(part, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.FoldoutProbe = null;
            foreach (string part in OpenParts) EditorPartContext.SetOpen(part, null, false);
            EditorPartContext.SetOpen("p:x", "r.more", false);
            EditorPartContext.SetOpen("ap:comp", "app.design-system.components", false);
            _window?.Close();
            _window = null;
            foreach (var left in Resources.FindObjectsOfTypeAll<PlantedWindow>()) left.Close();
        }

        private IEnumerator OpenApp(WallConfigData config)
        {
            _window = new PoiEditorWindowHost(config, "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        // Hand the row its pick on a real input event (the window compares the wall's documents around it)
        private void Pick(string rowId, string value)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? value : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;
        }

        // An input event every window takes, focused or not, that no control reacts to: the pick rides on it
        private static Event InputEvent() => new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" };

        private AppDesignSettings Design => PartHost.Record(AppShellRegistrations.Design);
        private string DesignText() => JsonUtility.ToJson(Design);
        private static string Fingerprint(WallConfigData config) => new LivePlayModeDesignApplier().Fingerprint(config);

        // The open wall's design with every knob's four cells filled (each style's own), so a pick can change one cell only
        private ScopeDimensions FillEveryKnob()
        {
            var dims = new ScopeDimensions(Table.Themes, Table.ModeKeys, null, null, null);
            foreach (var knob in ThemeCellRule.KnobsOf(Table))
                Design.theme.knobs.Add(new KnobCells { knob = knob.Key, cells = ThemeCellRule.Full(knob, dims) });
            return dims;
        }

        [UnityTest]
        public IEnumerator Looks_DrawsTheIndexsRows_InItsOrder_WithItsNamesAndHelp_AndNoSlider()
        {
            yield return OpenApp(TestWall.Load());
            Assert.AreEqual("Tokens", _foldouts["ap:look"], "the part's foldout is named by the index");
            var node = Node("app.design-system.looks");
            var rows = node.RowsOf("ap:look").ToList();
            var live = rows.Skip(1).Where(r => EditorRowDispatch.IsLive(Index, node, r)).ToList();
            // - the glass rows (U-AT1) are sliders on the theme asset, not knob choices; a read-only line (Gold ink, U-DC5) is no choice
            var choices = live.Take(live.Count - 1).Where(r => !GlassRows.TokenOf.ContainsKey(r.Id) && r.Kind != EditorIndex.KindPassive).ToList();
            Assert.AreEqual(("app.design-system.looks.styles", "app.design-system.looks.formats-the-tablet-layout"), (rows[0].Id, live.Last().Id),
                "precondition: Styles first, Formats the last built row");
            Assert.AreEqual(choices.Count - 1, choices.Count(r => DesignRows.KnobOf(r) != null), "precondition: the other built, bound rows are Bright light and the knobs");
            // - Styles is its own view (a foldout); every other row goes through a family drawer or the dimmed line
            Assert.AreEqual(rows[0].Name + " (" + Table.StyleDefs.Count + ")", _foldouts["ap:look/" + rows[0].Id]);
            var drawn = _drawn.Where(d => rows.Any(r => r.Id == d.Id)).ToList();
            CollectionAssert.AreEqual(rows.Skip(1).Select(r => r.Id), drawn.Select(d => d.Id), "the index's order");
            foreach (var row in choices)
            {
                var d = drawn.Single(x => x.Id == row.Id);
                Assert.AreEqual((row.Name, row.Help, "choice"), (d.Label, d.Help, d.Family), row.Id + ": the index's name and (i)");
            }
            foreach (var row in rows.Skip(1).Except(live))
                Assert.AreEqual(("planned", EditorRowDispatch.PlannedLine(node, row)), (drawn.Single(x => x.Id == row.Id).Family, drawn.Single(x => x.Id == row.Id).Label),
                    row.Id + ": a row not built or not bound is its dimmed line");
            var formats = drawn.Single(x => x.Id == live.Last().Id);
            Assert.AreEqual(("passive", live.Last().Name, DesignRows.FormatsLine(Table)), (formats.Family, formats.Label, formats.Value),
                "the Formats line is read only: the theme's four formats, each with its column and type factor");
            StringAssert.Contains("Tablet, portrait (column 640px, type 1.4)", formats.Value);
            var gold = drawn.Single(x => x.Id == "app.design-system.looks.gold-ink");
            Assert.AreEqual(("passive", "Gold ink"), (gold.Family, gold.Label), "Gold ink is a read-only line: the theme's --ts-gold-ink per look");
            CollectionAssert.AreEquivalent(GlassRows.TokenOf.Keys, drawn.Where(d => d.Family == "number").Select(d => d.Id),
                "1.2.1's only sliders are the glass rows");

            var perf = _drawn.Where(d => Node("app.policy").RowsOf("pol:perf").SelectMany(g => g.Rows).Any(r => r.Id == d.Id)).ToList();
            CollectionAssert.AreEqual(new[] { "Frame budget (ms)", "Over the budget for (s)", "Back after (s)", "Bright light from" },
                perf.Where(d => d.Family == "number").Select(d => d.Label).ToArray(), "1.5 shows four live rows: the frame guard's three (M3h) and Bright light from");
            Assert.AreEqual("passive", perf.Single(d => d.Id == "app.policy.performance.device-tier").Family, "the phone's tier: its read-only line (M2a4)");
            var dimmed = perf.Where(d => d.Family != "number" && d.Id != "app.policy.performance.device-tier").ToList();
            Assert.IsTrue(dimmed.Count > 0 && dimmed.All(d => d.Family == "planned"), "its other rows are dimmed");
            StringAssert.Contains("planned", dimmed.First().Label, "...each with its block");
        }

        [UnityTest]
        public IEnumerator AKnob_ShowsAndEditsTheScopesCell_AndNothingElse_InEachOfTheFourCells()
        {
            yield return OpenApp(TestWall.Load());
            var dims = FillEveryKnob();
            // - every built, bound cell row of 1.2.1 and 1.2.9: each a knob
            var knobRows = new[] { (Node("app.design-system.looks"), "ap:look"), (Node("app.design-system.effect-defaults"), "ap:fxdef") }
                .SelectMany(p => p.Item1.RowsOf(p.Item2).Where(r => r.HasCell && EditorRowDispatch.IsLive(Index, p.Item1, r) && !GlassRows.TokenOf.ContainsKey(r.Id))).ToList();
            Assert.AreEqual(ThemeCellRule.KnobsOf(Table).Count(k => knobRows.Any(r => DesignRows.KnobOf(r)?.Key == k.Key)), knobRows.Count,
                "precondition: the built, bound cell rows are the knob rows, one each");
            Assert.Greater(knobRows.Count, 0, "precondition: the index has knob rows");
            int cells = 0;
            foreach (var at in dims.Combos(new[] { ScopeDimension.Theme, ScopeDimension.Mode }))
            {
                PartHost.Scope = at;
                yield return Repaint();
                foreach (var row in knobRows)
                {
                    var knob = DesignRows.KnobOf(row);
                    var entry = Design.theme.knobs.Single(k => k.knob == knob.Key);
                    string shown = ThemeCellRule.Resolve(knob, entry.cells, null, at.Theme, at.Mode).Value;
                    Assert.AreEqual(shown, _drawn.Single(d => d.Id == row.Id).Value, row.Name + " shows the cell of " + at);
                    string pick = knob.Options.First(o => o != shown);
                    string key = ProfileValues.Key(ThemeCellRule.Field(knob), at);
                    var others = Design.theme.knobs.Where(k => k != entry).Select(k => JsonUtility.ToJson(k)).ToList();
                    var rest = entry.cells.Where(c => c.key != key).Select(c => c.key + "=" + c.value).ToList();
                    int undo = _window.UndoStepsLeft;
                    string print = Fingerprint(_window.Config);

                    Pick(row.Id, pick);

                    entry = Design.theme.knobs.Single(k => k.knob == knob.Key);
                    Assert.AreEqual(pick, entry.cells.Single(c => c.key == key).value, row.Name + ": the pick lands in " + key);
                    CollectionAssert.AreEqual(rest, entry.cells.Where(c => c.key != key).Select(c => c.key + "=" + c.value), "...its other three cells as they were");
                    CollectionAssert.AreEqual(others, Design.theme.knobs.Where(k => k.knob != knob.Key).Select(k => JsonUtility.ToJson(k)), "...every other knob too");
                    Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
                    Assert.IsTrue(_window.Unsaved, "the wall is unsaved");
                    Assert.AreNotEqual(print, Fingerprint(_window.Config), "the live push's fingerprint moved");
                }
                cells++;
                string after = DesignText();
                yield return _window.PressUndo();
                Assert.AreNotEqual(after, DesignText(), "one Undo takes the last pick back");
            }
            Assert.AreEqual(4, cells, "precondition: Style x Mode = four cells");
        }

        [UnityTest]
        public IEnumerator OnAnUnsetKnob_APickFillsItsEmptyCells_AndTheStylesOwnIsMarked()
        {
            yield return OpenApp(TestWall.Load());
            // - the first knob row (a planned cell row of a block not built, Glass opacity, is no knob)
            var row = Node("app.design-system.looks").RowsOf("ap:look").First(r => r.HasCell && DesignRows.KnobOf(r) != null);
            var knob = DesignRows.KnobOf(row);
            var at = PartHost.Scope;
            Assert.AreEqual(ThemeCellRule.StartLook(Table, "", Design.theme.mode).Theme, at.Theme, "a fresh window edits the start look");
            Assert.AreEqual(EditorRowDrawers.StyleOwnKey, _drawn.Single(d => d.Id == row.Id).Value, "an empty cell shows the style's own: the choice's first entry");
            Pick(row.Id, knob.Options.First(o => o != knob.OwnByStyle[at.Theme]));
            var cells = Design.theme.knobs.Single(k => k.knob == knob.Key).cells;
            Assert.AreEqual(4, cells.Count(c => c.value != ""), "the cell model's default: the pick also fills the field's empty cells");
        }

        [UnityTest]
        public IEnumerator ThePlainRows_WriteTheirField_OneUndoEach_AndUndoRestoresTheText()
        {
            yield return OpenApp(TestWall.Load());
            string otherTheme = Table.Themes.Last();
            string otherMode = Table.ModeKeys.First(m => m != Design.theme.mode);
            var edits = new (string Row, string Pick, Func<AppDesignSettings, string> Read, string Expected)[]
            {
                ("app.design-system.the-style-and-the-mode-a-new-visitor-starts-on", otherTheme, c => c.theme.theme, otherTheme),
                ("app.design-system.looks.mode-a-visitor-starts-on", otherMode, c => c.theme.mode, otherMode),
                ("app.design-system.looks.mode-a-visitor-starts-on", AppThemePicks.ModeFollow, c => c.theme.mode, AppThemePicks.ModeFollow),
                ("app.design-system.looks.bright-light", BrightLightRule.Off, c => c.bright_light.mode, BrightLightRule.Off),
                ("app.design-system.motion.under-reduce-motion", "cut", c => c.motion_reduced, "cut"),
                ("app.design-system.components.app-state-notices", "edge", c => c.components.notice, "edge"),
                // - 0.62 is not on the index's 0.05 step: the row snaps it inside its range
                ("app.policy.performance.bright-light-from", "0.62", c => c.bright_light.threshold.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), "0.60"),
            };
            foreach (var edit in edits)
            {
                yield return Repaint();
                Assert.IsTrue(_drawn.Any(d => d.Id == edit.Row), "precondition: " + edit.Row + " is drawn");
                string before = DesignText();
                int undo = _window.UndoStepsLeft;
                Pick(edit.Row, edit.Pick);
                Assert.AreEqual(edit.Expected, edit.Read(Design), edit.Row + " writes its field");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, edit.Row + ": one Undo step");
                Assert.IsTrue(_window.Unsaved);
                yield return _window.PressUndo();
                Assert.AreEqual(before, DesignText(), "Undo restores the design's text");
            }
        }

        [UnityTest]
        public IEnumerator DrawingWithEveryIndexPartOpen_NeverWrites_AndTheWallsFilesStayAsTheyAre()
        {
            var config = TestWall.Load();
            var atOpen = CanonicalJsonWriter.Texts(WallDataFiles.Split(config));
            yield return OpenApp(config);
            var family = AppShellRegistrations.Design;
            string fresh = CanonicalJsonWriter.RecordText(new AppDesignSettings(), family);
            Assert.AreEqual(fresh, CanonicalJsonWriter.RecordText(Design, family), "precondition: the LivingRoom's design is the framework's (no app/design.json)");
            _window.Send(InputEvent());
            yield return Repaint();
            var now = CanonicalJsonWriter.Texts(WallDataFiles.Split(_window.Config));
            CollectionAssert.AreEqual(atOpen.Keys, now.Keys, "no config file is born");
            Assert.AreEqual(atOpen["card.json"], now["card.json"], "card.json is byte-identical");
            Assert.AreEqual(fresh, CanonicalJsonWriter.RecordText(Design, family), "the design record is untouched: app/design.json stays absent");
            Assert.AreEqual((false, 0), (_window.Unsaved, _window.UndoStepsLeft), "nothing unsaved, no Undo step");
            Assert.AreSame(Design, PartHost.Document("app.design"), "the context hands a record family's live document");
            Assert.AreSame(_window.Config.card_settings, PartHost.Document("card"));
        }

        [UnityTest]
        public IEnumerator Motion_TheReferenceRow_ShowsItsNodesTab_AndThePassivesShowTheirOwnersValues()
        {
            yield return OpenApp(TestWall.Load());
            var reference = _drawn.Single(d => d.Id == "app.design-system.motion.cues-ref");
            Assert.AreEqual(("ref", "1.4 Sound and haptics"), (reference.Family, reference.Value), "its `to` resolves to the node");
            _window.SetWindowField("_selectedTab", "app");
            PartHost.SelectNode("places.the-wall.the-wall-s-time");
            Assert.AreEqual("places", typeof(POIEditorToolWindow).GetField("_selectedTab", Instance).GetValue(_window.Editor), "a node's tab is shown");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
            Pick("app.design-system.motion.cues-ref", "go");
            Assert.AreEqual("app", typeof(POIEditorToolWindow).GetField("_selectedTab", Instance).GetValue(_window.Editor), "1.4 is on the App tab");

            string Value(string id) => _drawn.Single(d => d.Id == id).Value;
            Assert.AreEqual(DesignRows.TextStepsLine(), Value("app.design-system.primitives.text-steps"));
            foreach (var step in TextStepRule.Steps) StringAssert.Contains(step.Key.ToUpperInvariant() + " x", Value("app.design-system.primitives.text-steps"));
            foreach (var motif in Table.Options("motif")) StringAssert.Contains(EditorRowDrawers.NameOf(motif.Option), Value("app.design-system.primitives.shapes"));
            var frames = DesignRows.FrameNames();
            Assert.Greater(frames.Count, 0, "precondition: the frames folder holds pictures");
            StringAssert.StartsWith(frames.Count + " pictures: " + frames[0], Value("app.design-system.primitives.playful-frames"));
            foreach (string role in TsText.Roles) StringAssert.Contains(EditorRowDrawers.NameOf(role), Value("app.design-system.primitives.type-roles"));
        }

        // The rows of a node the way the outline draws them: its parts in order, each part's rows in order; the components list is
        // drawn by its own drawer (a foldout), so its nested rows stand for it
        private static IEnumerable<EditorIndex.Row> DrawnOrder(EditorIndex.Node node) =>
            node.Parts.Where(p => p.Flag != EditorIndex.FlagLab).SelectMany(p => node.RowsOf(p.Id)).Where(r => r.Flag != EditorIndex.FlagLab)
                .SelectMany(r => r.Kind == EditorIndex.KindList && r.Rows.Count > 0 ? r.Rows : new List<EditorIndex.Row> { r });

        [UnityTest]
        public IEnumerator TheStudysRows_DrawTheirComposedRegistries_AndTheRestOfTheirPartIsDimmedWithItsBlock()
        {
            EditorPartContext.SetOpen("ap:feedback", null, true);
            yield return OpenApp(TestWall.Load());
            var live = new Dictionary<string, string>
            {
                ["app.feedback.the-event-s-fields"] = StudyRows.EventFieldsLine(),
                ["app.feedback.event-list"] = StudyRows.EventListLine(),
                ["app.feedback.session-file"] = StudyRows.SessionFileLine(),
            };
            int dimmed = 0;
            foreach (var (id, part) in new[] { ("app.feedback", "ap:feedback") })
            {
                var node = Node(id);
                Assert.AreEqual(node.Parts.Single(p => p.Id == part).Name, _foldouts[part], part + ": drawn from its rows, its foldout named by the index");
                foreach (var row in node.RowsOf(part).Where(r => r.Flag != EditorIndex.FlagLab))
                {
                    if (row.Kind == EditorIndex.KindGroup && EditorRowDispatch.IsLive(Index, node, row))
                    {
                        Assert.IsFalse(_drawn.Any(x => x.Id == row.Id && x.Family == "planned"), row.Id + ": a live group is a foldout, never dimmed");
                        continue;
                    }
                    if (!live.ContainsKey(row.Id) && EditorRowDispatch.IsBound(row))
                    {
                        Assert.IsFalse(_drawn.Any(x => x.Id == row.Id && x.Family == "planned"), row.Id + ": a bound row draws live (Feedback's own tests own its controls)");
                        continue;
                    }
                    var d = _drawn.Single(x => x.Id == row.Id);
                    if (live.TryGetValue(row.Id, out string value))
                        Assert.AreEqual((row.Name, row.Help, "passive", value), (d.Label, d.Help, d.Family, d.Value), row.Id + ": the index's name and (i), its registry's value");
                    else
                    {
                        Assert.AreEqual(("planned", EditorRowDispatch.PlannedLine(node, row)), (d.Family, d.Label), row.Id + ": dimmed with its block");
                        StringAssert.EndsWith(node.BlockOf(row), d.Label);
                        dimmed++;
                    }
                }
            }
            Assert.AreEqual(3, live.Keys.Count(id => _drawn.Any(d => d.Id == id)), "the three rows are drawn");
            // - 1.3.3's row has its drawer and its value; in the index it sits inside another part's item list, so its part draws no row yet
            Assert.IsTrue(EditorRowRegistry.Drawers.ContainsKey("app.screens.settings-and-you.what-the-app-remembers"));
            Assert.GreaterOrEqual(dimmed, 5, "precondition: the parts' other rows were checked (the later blocks' and the consent's words)");
            StringAssert.Contains("card open / close", live["app.feedback.event-list"]);
            StringAssert.Contains("build", live["app.feedback.the-event-s-fields"]);
            CollectionAssert.Contains(StudyRows.RemembersLines(), ("study", "Services . kept by New visitor"));
            CollectionAssert.Contains(StudyRows.RemembersLines(), ("find", "Find . cleared by New visitor"));
            Assert.AreEqual(TileStories.AppShell.AppSaveSlices.Build().All.Count, StudyRows.RemembersLines().Length, "one line per registered slice");
            EditorPartContext.SetOpen("ap:feedback", null, false);
        }

        [UnityTest]
        public IEnumerator PrimitivesAndComponents_DrawTheIndexsRows_InOrder_WithTheirOwnersValues_AndTheRefsJump()
        {
            yield return OpenApp(TestWall.Load());
            foreach (string part in new[] { "ap:fonts", "ap:icons", "ap:comp" })
                Assert.IsFalse(EditorPartRegistry.Drawers.ContainsKey(part), part + ": no hand drawer, drawn from its rows");
            var primitives = DrawnOrder(Node("app.design-system.primitives")).ToList();
            var components = DrawnOrder(Node("app.design-system.ui-components")).ToList();
            Assert.IsTrue(primitives.Any(r => EditorRowDispatch.IsLive(Index, Node("app.design-system.primitives"), r)) && components.Any(r => EditorRowDispatch.IsLive(Index, Node("app.design-system.ui-components"), r)),
                "precondition: 1.2.3 and 1.2.4 each hold built, bound rows (a list stands for its nested rows, or itself with none)");
            foreach (var (node, rows) in new[] { (Node("app.design-system.primitives"), primitives), (Node("app.design-system.ui-components"), components) })
            {
                var drawn = _drawn.Where(d => rows.Any(r => r.Id == d.Id)).ToList();
                CollectionAssert.AreEqual(rows.Select(r => r.Id), drawn.Select(d => d.Id), node.Number + ": every row, in the index's order");
                foreach (var row in rows)
                {
                    var d = drawn.Single(x => x.Id == row.Id);
                    if (d.Family == "planned")
                        Assert.AreEqual(EditorRowDispatch.PlannedLine(node, row), d.Label, row.Id + ": a dimmed line with its block");
                    else
                    {
                        // - a row named like its part stands under the part's title: no second name
                        bool flat = node.Parts.Any(p => p.Id == row.Part && p.Name == row.Name);
                        Assert.AreEqual((flat ? "" : row.Name, row.Help), (d.Label, d.Help), row.Id + ": the index's name and (i)");
                    }
                }
            }
            CollectionAssert.AreEquivalent(new[] { "app.design-system.fonts", "app.design-system.ui-icons" },
                _drawn.Where(d => d.Label == "" && d.Family == "passive").Select(d => d.Id).ToList(), "Fonts and UI icons draw no second title");
            Assert.IsFalse(_foldouts.ContainsKey("ap:comp/app.design-system.components"), "the Components list stands under its part's title, no second foldout");
            Assert.AreEqual("Fonts", _foldouts["ap:fonts"], "the part's foldout is named by the index");

            string Value(string id) => _drawn.Single(d => d.Id == id).Value;
            var type = Table.Type;
            Assert.AreEqual(DesignRows.FontsLine(), Value("app.design-system.fonts"));
            foreach (string face in new[] { type.DisplayFont, type.BodyFont, type.BodyMediumFont, type.BodyBoldFont })
                StringAssert.Contains(face, Value("app.design-system.fonts"), "every face of the theme's type");
            foreach (var style in Table.Options("style").Where(o => o.Type != null && !string.IsNullOrEmpty(o.Type.DisplayFont)))
                StringAssert.Contains(style.Type.DisplayFont, Value("app.design-system.fonts"), style.Option + "'s display face");
            Assert.Greater(UiIcons.All.Count, 0, "precondition: the icon set is not empty");
            StringAssert.StartsWith(UiIcons.All.Count + " line icons: ", Value("app.design-system.ui-icons"));
            foreach (string icon in UiIcons.All.Keys) StringAssert.Contains(icon, Value("app.design-system.ui-icons"));
            foreach (string doodles in new[] { "app.design-system.playful-s-doodles-in-ui-icons" })
                StringAssert.EndsWith("planned, " + Node("app.design-system.primitives").BlockOf(EditorIndex.AllRows(Node("app.design-system.primitives").Rows).Single(r => r.Id == doodles)), _drawn.Single(d => d.Id == doodles).Label);

            var lines = DesignRows.ComponentLines().ToDictionary(l => l.Family, l => l.Variants);
            void Has(string family, IEnumerable<string> variants) { foreach (string v in variants) StringAssert.Contains(EditorRowDrawers.NameOf(v), lines[family], family + " lists " + v); }
            Has("Button", TsButton.Kinds.Concat(TsButton.Roles));
            Has("Icon button", TsIconButton.Kinds);
            Has("Chip", TsChip.Kinds);
            Has("Notice", TsNotice.Kinds.Concat(TsNotice.Statuses));
            Has("Panel", TsPanel.Kinds);
            Has("Choice", TsChoice.Layouts);
            Has("Progress", TsProgress.Shapes);
            Has("Dots", TsDots.Shapes);
            Has("Status dot", TsStatusDot.Kinds.Concat(TsStatusDot.Statuses));
            Has("Badge", TsBadge.Forms.Concat(TsBadge.PillShapes));
            foreach (string size in TsButton.Sizes) StringAssert.Contains(size.ToUpperInvariant(), lines["Button"], "the button's sizes");

            // - the three references: each shows its node's tab on a real input event
            foreach (var (id, node, tab) in new[]
            {
                ("app.design-system.ui-components.components-navigation-bar", "4.6 Card Controls", "card"),
                ("app.design-system.ui-components.components-pointer", "1.3.4 Main AR screen", "app"),
                ("app.design-system.the-card-only-parts", "4.6 Card Controls", "card"),
            })
            {
                _window.SetWindowField("_selectedTab", "app");
                yield return Repaint();
                Assert.AreEqual(("ref", node), (_drawn.Single(d => d.Id == id).Family, _drawn.Single(d => d.Id == id).Value), id + ": its `to` resolves");
                Pick(id, "go");
                Assert.AreEqual(tab, typeof(POIEditorToolWindow).GetField("_selectedTab", Instance).GetValue(_window.Editor), id + ": it shows its node's tab");
            }
        }

        // ---- a planted index on a host of the test's own: a switch, a nested group over an item's field, a row not bound yet

        private sealed class PlantedRecord
        {
            public bool on = true;
            public PlantedInner inner = new PlantedInner();
        }

        private sealed class PlantedInner
        {
            public int count = 2;
        }

        private sealed class PlantedHost : IEditorPartHost
        {
            public readonly PlantedRecord Record0 = new PlantedRecord();
            public T Record<T>(WallDocumentFamily<T> family) where T : class, new() => null;
            public object Document(string familyId) => Record0;
            public EditorField Field(string field) => EditorField.On(Record0, field.Substring(field.IndexOf(':') + 1), out _);
            public IReadOnlyList<string> Languages => new[] { "en" };
            public string DataFolder => "";
            public ScopeOptions Scope { get; set; } = new ScopeOptions(lang: "en");
            public ScopeDimensions Dimensions => new ScopeDimensions(null, null, Languages, null, null);
            public void Edit(Action edit) => edit();
            public bool FramedFoldout(bool expanded, string title, Action content) { content(); return expanded; }
            public void SelectNode(string id) { }
            public void Repaint() { }
        }

        private sealed class PlantedWindow : EditorWindow
        {
            public Action Draw;
            private void OnGUI() => Draw?.Invoke();
        }

        [Test]
        public void APlantedIndex_DrawsASwitch_AFoldoutWithItsRow_AndADimmedLine_AndWritesOnlyOnAPick()
        {
            var index = EditorIndex.Parse("{\"builtBlocks\":[\"T\"],\"indexParts\":[\"p:x\"],\"tabs\":[{\"id\":\"t\",\"nodes\":[{\"id\":\"n\",\"number\":\"1.1\",\"name\":\"Node\","
                + "\"block\":\"T\",\"parts\":[{\"id\":\"p:x\",\"name\":\"Part\",\"status\":\"decided\"}],\"rows\":["
                + "{\"id\":\"r.on\",\"name\":\"Shown\",\"kind\":\"row\",\"status\":\"decided\",\"part\":\"p:x\",\"help\":\"Whether it shows.\",\"field\":\"doc:on\",\"cell\":\"none\"},"
                + "{\"id\":\"r.more\",\"name\":\"More\",\"kind\":\"group\",\"status\":\"decided\",\"part\":\"p:x\",\"rows\":["
                + "{\"id\":\"r.more.count\",\"name\":\"How many\",\"kind\":\"row\",\"status\":\"decided\",\"help\":\"A count.\",\"field\":\"doc:inner.count\",\"cell\":\"none\","
                + "\"range\":{\"min\":0,\"max\":5,\"step\":1}}]},"
                + "{\"id\":\"r.later\",\"name\":\"Not yet\",\"kind\":\"row\",\"status\":\"decided\",\"part\":\"p:x\",\"data\":\"D.app.later\",\"block\":\"T9\"},"
                + "{\"id\":\"r.part\",\"name\":\"Part\",\"kind\":\"passive\",\"status\":\"decided\",\"part\":\"p:x\",\"help\":\"Named like its part.\"},"
                + "{\"id\":\"r.other\",\"name\":\"Other\",\"kind\":\"passive\",\"status\":\"decided\",\"part\":\"p:x\",\"help\":\"Its own name.\"}]}]}]}");
            var node = index.AllNodes().Single();
            Assert.AreEqual("p:x", node.Rows[1].Rows[0].Part, "a nested row with no part is its parent's");
            var host = new PlantedHost();
            var context = new EditorPartContext("p:x", host);
            EditorPartContext.SetOpen("p:x", "r.more", true);
            var window = ScriptableObject.CreateInstance<PlantedWindow>();
            window.Draw = () => EditorRowDispatch.DrawRows(context, index, node, node.Parts[0]);
            window.ShowUtility();
            window.position = new Rect(60f, 60f, 500f, 300f);
            PoiEditorWindowHost.PaintNow(window);

            CollectionAssert.AreEqual(new[] { ("r.on", "switch", "Shown", "true"), ("r.more.count", "number", "How many", "2"), ("r.later", "planned", "Not yet  --  planned, T9", ""),
                    ("r.part", "passive", "", ""), ("r.other", "passive", "Other", "") },
                _drawn.Select(d => (d.Id, d.Family, d.Label, d.Value)), "a toggle, the group's row, a dimmed line with its block, a line named like its part with no second name, a line with its own");
            Assert.IsNull(EditorRowDrawers.FlatRowId, "the flat mark never outlives its row");
            Assert.AreEqual("More", _foldouts["p:x/r.more"], "a group is a plain foldout");
            Assert.AreEqual((true, 2), (host.Record0.on, host.Record0.inner.count), "drawing never writes");

            EditorRowDrawers.PickForTest = (row, shown) => row.Id == "r.on" ? "false" : row.Id == "r.more.count" ? "4" : null;
            window.SendEvent(InputEvent());
            Assert.AreEqual((false, 4), (host.Record0.on, host.Record0.inner.count), "a pick writes the bool and the nested item's number");
            window.Close();
        }
    }
}
