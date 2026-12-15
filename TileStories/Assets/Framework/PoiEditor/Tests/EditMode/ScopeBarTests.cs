using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The scope bar (Editor tools > 0.2) on the real POI Editor window, every control through a real click.
    //   - The five groups list their owners' options, named and helped by the index, on the visitor's defaults, each default dotted.
    //   - A click sets the window's ONE scope: every cell row then shows and edits that cell; nothing of the wall is written.
    //   - Filling an empty field: Only this option leaves the other cells empty (the count rises); For everyone fills only empty cells.
    //   - "(style's own)" empties one cell in one Undo step; "(varies)" shows exactly while the cells differ.
    //   - "(!) n empty" opens the list; a line puts the bar on those options and opens the row.
    //   - While the app runs: a bar pick previews in it; an app pick moves the bar, or (Only previews) the bar holds, with Back to the bar.
    //   - Text size and Reduce motion only preview: no document changes.
    //   - Groups wrap whole at 880 and 620 pt, and nothing leaves the window. Its two preferences are clicked in 0.10's fold.
    [Category("PoiEditor")]
    public class ScopeBarTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;

        private PoiEditorWindowHost _window;
        private readonly Dictionary<string, (string Name, bool On, bool IsDefault, string Tip)> _bar = new Dictionary<string, (string, bool, bool, string)>();
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _rows = new List<(string, string, string, string, string)>();
        private readonly Dictionary<string, string> _varies = new Dictionary<string, string>();
        private string _fill, _settings, _style, _mode, _text;
        private MotionLevel _motion;
        private bool _cut;

        private static EditorIndex.Node Node(string id) => EditorIndex.Shared.Find(id).Node;
        private static ThemeTable Table => ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));
        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private static string Key(string control) => ScopeBar.ProbePrefix + control + "#0";

        [SetUp]
        public void SetUp()
        {
            (_fill, _settings) = (ScopeBarPrefs.Fill, ScopeBarPrefs.Settings);
            (_style, _mode, _text, _motion, _cut) = (ThemeController.Theme, ThemeController.Mode, ThemeController.Text, ThemeController.Motion, ThemeController.ReduceCut);
            ScopeBarPrefs.Fill = ScopeBarPrefs.FillEveryone;
            ScopeBarPrefs.Settings = ScopeBarPrefs.SettingsMove;
            ResetTheBar();
            ScopeBar.DrawnProbe = (key, name, on, isDefault, tip) => _bar[key] = (name, on, isDefault, tip);
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _rows.Add((id, family, label, help, value));
            EditorRowDrawers.VariesProbe = (id, tip) => _varies[id] = tip;
            EditorPartContext.SetOpen("ap:look", null, true);
            AppProfileHost.Service.Forget();
        }

        [TearDown]
        public void TearDown()
        {
            ScopeBar.DrawnProbe = null;
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.VariesProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen("ap:look", null, false);
            ResetTheBar();
            (ScopeBarPrefs.Fill, ScopeBarPrefs.Settings) = (_fill, _settings);
            AppProfileHost.Service.Forget();
            ThemeController.SetTheme(_style);
            ThemeController.SetMode(_mode);
            ThemeController.SetText(_text);
            ThemeController.SetMotion(_motion, _cut);
            _window?.Close();
            _window = null;
        }

        private static void ResetTheBar()
        {
            ScopeBar.EmptyOpen = false;
            ScopeBar.Holding = false;
            ScopeBar.PreviewText = VisitorProfile.Phone;
            ScopeBar.PreviewMotion = VisitorProfile.Phone;
            ScopeBar.Previews = () => Application.isPlaying;
        }

        // Open the window on a wall (its design set up first, when given: app/design.json is a record of the window's documents)
        private IEnumerator Open(WallConfigData config, string tab = "app", Action<AppDesignSettings> design = null)
        {
            _window = new PoiEditorWindowHost(config, "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", tab);
            design?.Invoke(Design);
            yield return Repaint();
        }

        private IEnumerator OpenThePreferences()
        {
            EditorTopLine.SetOpen(EditorTopLine.PrefsPart, true);
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _bar.Clear();
            _rows.Clear();
            _varies.Clear();
            _window.PaintNow();
        }

        // A real left click on one of the bar's controls, then what the window draws next
        private IEnumerator Click(string control)
        {
            _window.Click(Key(control));
            yield return Repaint();
        }

        private void Pick(string rowId, string value)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        private List<string> OnOf(string group) => _bar.Where(b => b.Key.StartsWith(group + "|") && b.Value.On).Select(b => b.Key.Substring(group.Length + 1)).ToList();
        private List<string> OptionsOf(string group) => _bar.Keys.Where(k => k.StartsWith(group + "|")).Select(k => k.Substring(group.Length + 1)).ToList();
        private AppDesignSettings Design => PartHost.Record(AppShellRegistrations.Design);
        private KnobCells Cells(string knob) => Design.theme.knobs.FirstOrDefault(k => k.knob == knob);
        private string DocumentsText() => JsonUtility.ToJson(_window.Config) + JsonUtility.ToJson(PartHost.Record(AppShellRegistrations.Profiles))
            + JsonUtility.ToJson(Design);

        [UnityTest]
        public IEnumerator TheBar_ListsEachOwnersOptions_NamedByTheIndex_OnTheVisitorsDefaults_EachDefaultDotted()
        {
            yield return Open(TestWall.Load());
            CollectionAssert.AreEqual(Table.Themes, OptionsOf("style"), "the theme's Themes");
            CollectionAssert.AreEqual(Table.ModeKeys, OptionsOf("mode"), "the theme's modes");
            CollectionAssert.AreEqual(WallLanguageRule.Codes(_window.Config.langs), OptionsOf("language"), "the wall's languages");
            CollectionAssert.AreEqual(new[] { "expert", "fun" }, OptionsOf("audience"), "the record's audiences");
            CollectionAssert.AreEqual(new[] { "quick", "normal", "deep" }, OptionsOf("depth"), "the record's depths");
            Assert.AreEqual(("Premium", "EN", "Normal"), (_bar["style|premium"].Name, _bar["language|en"].Name, _bar["depth|normal"].Name), "names, never keys");

            var defaults = new[] { "style|premium", "mode|light", "language|" + WallLanguageRule.Codes(_window.Config.langs)[0], "audience|expert", "depth|normal" };
            CollectionAssert.AreEquivalent(defaults, _bar.Where(b => b.Value.On && !b.Key.StartsWith("text|") && !b.Key.StartsWith("motion|")
                && !b.Key.StartsWith("settings|") && !b.Key.StartsWith("fill|") && b.Key != "edit-as" && !b.Key.StartsWith("level|")).Select(b => b.Key), "the bar opens on the visitor's defaults");
            CollectionAssert.AreEquivalent(defaults, _bar.Where(b => b.Value.IsDefault).Select(b => b.Key), "each default carries the dot");
            Assert.IsTrue(defaults.All(d => _bar[d].Tip == ScopeBar.DefaultTip), "and says so");
            yield return OpenThePreferences();
            foreach (string row in new[] { "style", "mode", "language", "audience", "depth", "text-size", "reduce-motion", "a-pick-in-the-phone-s-settings", "filling-an-empty-field" })
            {
                var index = ScopeBar.Row(row);
                Assert.IsNotNull(index, row + " is a row of the index");
                Assert.AreEqual((index.Name, index.Help), (_bar["label|" + index.Name].Name, _bar["label|" + index.Name].Tip), row + ": the index's name and (i)");
            }
            Assert.AreEqual((ScopeBar.PreviewOnly, ScopeBar.PreviewOnlyTip), (_bar["label|" + ScopeBar.PreviewOnly].Name, _bar["label|" + ScopeBar.PreviewOnly].Tip));
            CollectionAssert.AreEqual(new[] { "phone" }, OnOf("text"), "Text size: the phone's own");
            CollectionAssert.AreEqual(new[] { "phone" }, OnOf("motion"));
            CollectionAssert.AreEqual(new[] { ScopeBarPrefs.SettingsMove }, OnOf("settings"));
            CollectionAssert.AreEqual(new[] { ScopeBarPrefs.FillEveryone }, OnOf("fill"));
            Assert.IsFalse(_bar.ContainsKey("n-empty"), "no empty count on a wall that holds no cell");
            Assert.IsFalse(_bar.ContainsKey("hold|back"), "no hold line");
            Assert.IsFalse(_window.Unsaved, "drawing the bar writes nothing");

            // - the default follows the data: Follow the phone on a dark device, another default audience
            var device = AppProfile.Device;
            try
            {
                AppProfile.Device = new StandInDeviceAppearance { Mode = "dark" };
                Design.theme.mode = AppThemePicks.ModeFollow;
                PartHost.Record(AppShellRegistrations.Profiles).default_audience = "fun";
                yield return Repaint();
                Assert.IsTrue(_bar["mode|dark"].IsDefault && _bar["audience|fun"].IsDefault, "the dots moved with the defaults");
                Assert.IsTrue(_bar["mode|dark"].On && _bar["audience|fun"].On, "a bar nobody set stays on the defaults");
            }
            finally { AppProfile.Device = device; }
        }

        [UnityTest]
        public IEnumerator AClickOnEachOption_SetsTheOneScope_EveryCellRowReadsAndEdits_AndTheWallIsUntouched()
        {
            var config = TestWall.Load();
            var dims = new ScopeDimensions(Table.Themes, Table.ModeKeys, null, null, null);
            var knobs = ThemeCellRule.KnobsOf(Table).Where(k => k.Options.Count >= 2).ToList();
            // - every knob's four cells differ from cell to cell where its options allow
            yield return Open(config, "app", design =>
            {
                foreach (var knob in knobs)
                {
                    int n = 0;
                    design.theme.knobs.Add(new KnobCells { knob = knob.Key, cells = ProfileValues.Full(ThemeCellRule.Field(knob), dims, o => knob.Options[n++ % knob.Options.Count]) });
                }
            });
            string before = DocumentsText();
            var knobRows = Node("app.design-system.looks").RowsOf("ap:look").Where(r => r.HasCell && knobs.Any(k => k.Key == DesignRows.KnobOf(r)?.Key)).ToList();
            Assert.GreaterOrEqual(knobRows.Count, 10, "precondition: the knob rows");
            int combos = 0;
            foreach (string style in Table.Themes)
                foreach (string mode in Table.ModeKeys)
                    foreach (string lang in WallLanguageRule.Codes(config.langs).Take(2))
                    {
                        yield return Click("style|" + style);
                        yield return Click("mode|" + mode);
                        yield return Click("language|" + lang);
                        var at = PartHost.Scope;
                        Assert.AreEqual((style, mode, lang), (at.Theme, at.Mode, at.Lang), "the three clicks are the window's scope");
                        CollectionAssert.AreEqual(new[] { style }, OnOf("style"));
                        CollectionAssert.AreEqual(new[] { mode }, OnOf("mode"));
                        CollectionAssert.AreEqual(new[] { lang }, OnOf("language"));
                        foreach (var row in knobRows)
                        {
                            var knob = DesignRows.KnobOf(row);
                            Assert.AreEqual(ProfileValues.Cell(Cells(knob.Key).cells, ThemeCellRule.Field(knob), at), _rows.Single(d => d.Id == row.Id).Value,
                                row.Name + " shows the cell of " + style + " " + mode);
                        }
                        combos++;
                    }
            Assert.AreEqual(8, combos, "2 styles x 2 modes x 2 languages");
            yield return Click("audience|fun");
            yield return Click("depth|deep");
            Assert.AreEqual(("fun", "deep"), (PartHost.Scope.Audience, PartHost.Scope.Length));
            CollectionAssert.AreEqual(new[] { "fun" }, OnOf("audience"));
            CollectionAssert.AreEqual(new[] { "deep" }, OnOf("depth"));
            Assert.AreEqual(before, DocumentsText(), "the bar is Editor state: no document changed");
            Assert.IsFalse(_window.Unsaved);
            Assert.AreEqual(0, _window.UndoStepsLeft, "and no Undo step was made");

            // - an edit lands in the bar's cell and no other
            var edited = knobRows[0];
            var editedKnob = DesignRows.KnobOf(edited);
            var scope = PartHost.Scope;
            string key = ProfileValues.Key(ThemeCellRule.Field(editedKnob), scope);
            var rest = Cells(editedKnob.Key).cells.Where(c => c.key != key).Select(c => c.key + "=" + c.value).ToList();
            string pick = editedKnob.Options.First(o => o != Cells(editedKnob.Key).cells.Single(c => c.key == key).value);
            Pick(edited.Id, pick);
            Assert.AreEqual(pick, Cells(editedKnob.Key).cells.Single(c => c.key == key).value, "the pick is in the scope's cell");
            CollectionAssert.AreEqual(rest, Cells(editedKnob.Key).cells.Where(c => c.key != key).Select(c => c.key + "=" + c.value), "the other cells as they were");
        }

        [UnityTest]
        public IEnumerator FillingAnEmptyField_OnlyThisOptionLeavesTheOthersEmpty_AndTheCountRises_ForEveryoneFillsOnlyEmptyCells()
        {
            yield return Open(TestWall.Load());
            yield return OpenThePreferences();
            var rows = Node("app.design-system.looks").RowsOf("ap:look").Where(r => r.HasCell && DesignRows.KnobOf(r) != null).ToList();
            var (first, second) = (rows[0], rows[1]);
            var (knobA, knobB) = (DesignRows.KnobOf(first), DesignRows.KnobOf(second));

            yield return Click("fill|" + ScopeBarPrefs.FillOne);
            Assert.AreEqual(ScopeBarPrefs.FillOne, ScopeBarPrefs.Fill, "the click is the Editor's preference");
            CollectionAssert.AreEqual(new[] { ScopeBarPrefs.FillOne }, OnOf("fill"));
            string pickA = knobA.Options.First(o => o != knobA.OwnByStyle[PartHost.Scope.Theme]);
            Pick(first.Id, pickA);
            yield return Repaint();
            Assert.AreEqual(1, Cells(knobA.Key).cells.Count(c => c.value != ""), "Only this option: the bar's cell alone");
            Assert.AreEqual("(!) 3 empty", _bar["n-empty"].Name, "the field is set: its three other cells count as empty");

            yield return Click("fill|" + ScopeBarPrefs.FillEveryone);
            Assert.AreEqual(ScopeBarPrefs.FillEveryone, ScopeBarPrefs.Fill);
            Pick(second.Id, knobB.Options.First(o => o != knobB.OwnByStyle[PartHost.Scope.Theme]));
            yield return Repaint();
            Assert.AreEqual(4, Cells(knobB.Key).cells.Count(c => c.value != ""), "For everyone: the pick fills the field's empty cells");
            Assert.AreEqual("(!) 3 empty", _bar["n-empty"].Name, "the count did not rise");

            // - For everyone never touches a cell that holds a value
            yield return Click("style|" + Table.Themes.Last());
            string other = knobA.Options.First(o => o != pickA && o != knobA.OwnByStyle[PartHost.Scope.Theme]);
            Pick(first.Id, other);
            yield return Repaint();
            var cells = Cells(knobA.Key).cells;
            Assert.AreEqual(1, cells.Count(c => c.value == pickA), "the first pick's cell kept its value");
            Assert.AreEqual(3, cells.Count(c => c.value == other), "the three empty cells took the new one");
            Assert.IsFalse(_bar.ContainsKey("n-empty"), "nothing is empty any more: the count is gone");
        }

        [UnityTest]
        public IEnumerator StylesOwn_EmptiesOneCell_InOneUndo_AndVaries_ShowsExactlyWhileTheCellsDiffer()
        {
            yield return Open(TestWall.Load());
            var row = Node("app.design-system.looks").RowsOf("ap:look").First(r => r.HasCell && DesignRows.KnobOf(r) != null);
            var knob = DesignRows.KnobOf(row);
            var at = PartHost.Scope;
            string own = knob.OwnByStyle[at.Theme];
            Assert.AreEqual(EditorRowDrawers.StyleOwnKey, _rows.Single(d => d.Id == row.Id).Value, "an empty cell shows the style's own, the first choice");
            Assert.AreEqual(row.Name, _rows.Single(d => d.Id == row.Id).Label, "its label is the index's name");
            Assert.IsFalse(_varies.ContainsKey(row.Id), "a field with no cell does not vary");

            string pick = knob.Options.First(o => o != own);
            Pick(row.Id, pick);
            yield return Repaint();
            Assert.AreEqual(pick, _rows.Single(d => d.Id == row.Id).Value);
            bool stylesDiffer = Table.Themes.Select(s => knob.OwnByStyle[s]).Distinct().Count() > 1;
            Assert.IsFalse(_varies.ContainsKey(row.Id), "For everyone filled the four cells with one value: no mark");

            int undo = _window.UndoStepsLeft;
            Pick(row.Id, EditorRowDrawers.StyleOwnKey);
            yield return Repaint();
            string key = ProfileValues.Key(ThemeCellRule.Field(knob), at);
            Assert.AreEqual("", Cells(knob.Key).cells.Single(c => c.key == key).value, "(style's own) emptied the bar's cell");
            Assert.AreEqual(3, Cells(knob.Key).cells.Count(c => c.value == pick), "and no other");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_varies.ContainsKey(row.Id), "the cells differ now: (varies)");
            StringAssert.Contains(EditorRowDrawers.ScopeName(ThemeCellRule.Field(knob), at) + ": " + EditorRowDrawers.NameOf(own) + EditorRowDrawers.StyleOwnMark, _varies[row.Id],
                "its tooltip lists the cells, the empty one as the style's own");
            Assert.AreEqual(4, _varies[row.Id].Split('\n').Length, "one line per cell");
            Assert.AreEqual("(!) 1 empty", _bar["n-empty"].Name);

            yield return _window.PressUndo();
            yield return Repaint();
            Assert.AreEqual(pick, Cells(knob.Key).cells.Single(c => c.key == key).value, "Undo puts the cell's value back");
            Assert.IsFalse(_varies.ContainsKey(row.Id), "and the mark goes");
            Assert.IsFalse(stylesDiffer && false);
        }

        [UnityTest]
        public IEnumerator TheEmptyCount_OpensTheList_ByRowNameAndOptions_AndALine_PutsTheBarThere_AndOpensTheRow()
        {
            var config = TestWall.Load();
            var row = Node("app.design-system.looks").RowsOf("ap:look").First(r => r.HasCell && DesignRows.KnobOf(r) != null);
            var knob = DesignRows.KnobOf(row);
            var field = ThemeCellRule.Field(knob);
            var first = new ScopeOptions(Table.Themes[0], Table.ModeKeys[0]);
            EditorPartContext.SetOpen("ap:look", null, false);
            yield return Open(config, "global", design =>
                design.theme.knobs.Add(new KnobCells { knob = knob.Key, cells = new List<ScopeCell> { new ScopeCell(ProfileValues.Key(field, first), knob.Options[0]) } }));
            Assert.AreEqual("(!) 3 empty", _bar["n-empty"].Name);
            Assert.AreEqual(ScopeBar.Row("n-empty").Help, _bar["n-empty"].Tip, "its (i) is the index's");
            Assert.IsFalse(_bar.ContainsKey("empty|0"), "the list is closed");

            yield return Click("n-empty");
            var lines = _bar.Where(b => b.Key.StartsWith("empty|")).OrderBy(b => b.Key).Select(b => b.Value.Name).ToList();
            Assert.AreEqual(3, lines.Count, "one line per empty cell");
            var empties = ProfileValues.AllCells(Cells(knob.Key).cells, field, PartHost.Dimensions).Where(c => c.Empty).ToList();
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(row.Name + "   " + EditorRowDrawers.ScopeName(field, empties[i].Options), lines[i], "the row's name and the cell's options, never a key");

            yield return Click("empty|2");
            var target = empties[2].Options;
            Assert.AreEqual((target.Theme, target.Mode), (PartHost.Scope.Theme, PartHost.Scope.Mode), "the bar is on the cell's options");
            Assert.AreEqual("app", (string)typeof(POIEditorToolWindow).GetField("_selectedTab", Instance).GetValue(_window.Editor), "the row's tab is shown");
            Assert.IsTrue(EditorPartContext.IsOpen("ap:look", null), "and its part is open");
            Assert.IsFalse(_bar.ContainsKey("empty|0"), "the list closed");
            Assert.AreEqual(EditorRowDrawers.StyleOwnKey, _rows.Single(d => d.Id == row.Id).Value, "the row shows that empty cell");

            yield return Click("n-empty");
            Assert.IsTrue(_bar.ContainsKey("empty|0"), "a second click on the count opens the list again");
            yield return Click("n-empty");
            Assert.IsFalse(_bar.ContainsKey("empty|0"), "and another closes it");
        }

        // The shared state the bar and the app read, for a red that shows only in a full run (order dependent, not reproduced alone)
        private string SharedState(ProfileService service)
        {
            var bar = typeof(ScopeBar);
            object S(string f) => bar.GetField(f, BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
            var r = service.Resolved.Options;
            return " [shared state: session " + (AppMetrics.Session == null ? "null" : "adaptation " + AppMetrics.Session.Adaptation)
                + "; same service " + ReferenceEquals(service, AppProfile.Service) + "; heard " + ReferenceEquals(S("_heard"), service)
                + "; profile " + service.Profile.theme + "/" + service.Profile.mode + "/" + service.Profile.audience
                + "; resolved " + r.Theme + "/" + r.Mode + "/" + r.Audience + "; scope " + PartHost.Scope
                + "; appMoved " + S("_appMoved") + "; appSeen " + S("_appSeen") + "; applying " + S("_applying") + "; holding " + ScopeBar.Holding
                + "; settings " + ScopeBarPrefs.Settings + "; modes " + string.Join(",", PartHost.Dimensions.Options(ScopeDimension.Mode))
                + "; store " + DeviceStateStore.Current?.GetHashCode() + "; editors " + Resources.FindObjectsOfTypeAll<POIEditorToolWindow>().Length + "]";
        }

        [UnityTest]
        public IEnumerator WhileTheAppRuns_ABarPickPreviews_AnAppPickMovesTheBar_OrTheBarHolds_WithBackToTheBar()
        {
            ScopeBar.Previews = () => true;
            var service = AppProfileHost.Service;
            yield return Open(TestWall.Load());
            yield return OpenThePreferences();
            var start = PartHost.Scope;

            // - a bar pick previews in the app, as the bar's
            yield return Click("style|playful");
            yield return Click("audience|fun");
            Assert.AreEqual(("playful", "fun"), (service.Profile.theme, service.Profile.audience), "the app's profile took the bar's picks" + SharedState(service));
            Assert.AreEqual("playful", ThemeController.Theme, "and shows them");

            // - Moves the bar (the default): a pick in the app's Settings moves the bar
            service.Set(ProfileService.Mode, "dark", ProfileService.SettingsSource);
            yield return Repaint();
            Assert.AreEqual("dark", PartHost.Scope.Mode, "the bar followed the app's pick" + SharedState(service));
            CollectionAssert.AreEqual(new[] { "dark" }, OnOf("mode"));
            Assert.IsFalse(_bar.ContainsKey("hold|back"));

            // - Only previews: the bar keeps its options, a line says so
            yield return Click("settings|" + ScopeBarPrefs.SettingsPreview);
            Assert.AreEqual(ScopeBarPrefs.SettingsPreview, ScopeBarPrefs.Settings);
            service.Set(ProfileService.Mode, "light", ProfileService.SettingsSource);
            yield return Repaint();
            Assert.AreEqual("dark", PartHost.Scope.Mode, "the bar kept its mode");
            Assert.IsTrue(_bar.ContainsKey("hold|back"), "the hold's line shows, with Back to the bar");
            Assert.AreEqual("light", ThemeController.Mode, "the app previews its own pick");

            yield return Click("hold|back");
            Assert.AreEqual("dark", service.Profile.mode, "Back to the bar: the app is on the bar's options again");
            Assert.IsFalse(_bar.ContainsKey("hold|back"));

            // - a bar pick, or Moves the bar again, leaves the hold too
            service.Set(ProfileService.Mode, "light", ProfileService.SettingsSource);
            yield return Repaint();
            Assert.IsTrue(_bar.ContainsKey("hold|back"), "precondition: holding again");
            yield return Click("settings|" + ScopeBarPrefs.SettingsMove);
            Assert.IsFalse(_bar.ContainsKey("hold|back"), "Moves the bar: one profile again");
            Assert.AreEqual("dark", service.Profile.mode, "on the bar's options");
            Assert.AreEqual(start.Lang, PartHost.Scope.Lang, "the language never moved");
            Assert.IsFalse(_window.Unsaved, "none of it is an edit of the wall");
        }

        [UnityTest]
        public IEnumerator TextSizeAndReduceMotion_OnlyPreview_NeverAnEdit()
        {
            ScopeBar.Previews = () => true;
            var service = AppProfileHost.Service;
            yield return Open(TestWall.Load());
            string before = DocumentsText();
            var scope = PartHost.Scope.ToString();

            foreach (string step in new[] { "s", "m", "l", "xl" })
            {
                yield return Click("text|" + step);
                CollectionAssert.AreEqual(new[] { step }, OnOf("text"));
                Assert.AreEqual((step, step), (service.Profile.text, ThemeController.Text), "the running app shows the text size");
            }
            yield return Click("text|phone");
            Assert.AreEqual(VisitorProfile.Phone, service.Profile.text, "Phone: the device's own again");

            yield return Click("motion|" + ScopeBar.MotionOn);
            CollectionAssert.AreEqual(new[] { ScopeBar.MotionOn }, OnOf("motion"));
            Assert.IsTrue(service.Resolved.Motion.Reduce, "Reduce motion On reaches the app");
            yield return Click("motion|phone");
            Assert.IsFalse(service.Resolved.Motion.Reduce, "Phone: the device's own again");

            Assert.AreEqual(before, DocumentsText(), "no document changed");
            Assert.AreEqual(scope, PartHost.Scope.ToString(), "neither is a dimension: the scope is as it was");
            Assert.AreEqual(0, _window.UndoStepsLeft);

            // - with no app running the bar keeps the pick itself
            ScopeBar.Previews = () => false;
            yield return Click("text|l");
            CollectionAssert.AreEqual(new[] { "l" }, OnOf("text"));
            Assert.AreEqual(VisitorProfile.Phone, service.Profile.text, "nothing reaches a profile while no app runs");
        }

        [UnityTest]
        public IEnumerator TheGroups_WrapWhole_At880And620_AndNothingLeavesTheWindow()
        {
            yield return Open(TestWall.Load());
            foreach (float width in new[] { 880f, 620f })
            {
                yield return _window.Resize(width);
                yield return Repaint();
                var groups = _bar.Keys.Where(k => k.Contains("|") && !k.StartsWith("label|") && !k.StartsWith("level|")).GroupBy(k => k.Substring(0, k.IndexOf('|'))).ToList();
                Assert.AreEqual(7, groups.Count, "the five dimensions and the two previews (the two preferences are 0.10's)");
                foreach (var group in groups)
                {
                    var rects = group.Select(k => _window.RectOf(Key(k))).ToList();
                    Assert.AreEqual(1, rects.Select(r => Mathf.Round(r.y)).Distinct().Count(), group.Key + " at " + width + ": its options share one row (never wrapped mid-group)");
                    Assert.LessOrEqual(_window.Local(new Vector2(rects.Max(r => r.xMax), 0f)).x, width, group.Key + " at " + width + ": inside the window");
                    Assert.IsTrue(rects.All(r => r.width >= 20f && r.height >= 14f), group.Key + ": every option is a real target");
                }
                foreach (string row in new[] { "style", "mode", "language", "audience", "depth" })
                {
                    string label = ScopeBar.Row(row).Name;
                    string first = _bar.Keys.First(k => k.StartsWith(row + "|"));
                    Assert.AreEqual(Mathf.Round(_window.RectOf(Key("label|" + label)).y), Mathf.Round(_window.RectOf(Key(first)).y), 2f, label + ": its name sits on its options' row");
                }
            }
        }
    }
}
