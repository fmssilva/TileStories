// 2.7 On tap's rows on the real window: Recipe, Compose (greyed picks refused, Body's cascade), words in their items, the live applier
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Marker Config > 2.7 On tap (OnTapRows) on the real POI Editor window, its picks sent as the window's own test events: each edit lands
    // in app/on-tap.json (or the wall's wording) at the scope bar's cell, one Undo step; an option the parts above rule out is refused; a
    // Body pick puts back the overrides that no longer work, in the same step, and names them; Back to the recipe empties a part
    [Category("Wall")]
    public class OnTapRowsTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Node = "global.on-tap";
        private PoiEditorWindowHost _window;

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private OnTapSettings Tap => Host.Record(WallRegistrations.OnTap);
        private ScopeOptions At => Host.Scope;
        private string Cell(string part) =>
            ProfileValues.Cell(Tap.compose.FirstOrDefault(c => c.part == part)?.cells, new ScopeField("app.onTap.compose." + part, ScopeKind.Design), At);

        [SetUp]
        public void SetUp()
        {
            EditorPartContext.SetOpen("tap:looks", null, true);
            EditorPartContext.SetOpen("tap:looks", "compose", true);
            OutlineFolds.SetNodeOpen(Node, true);
            OnTapRows.CascadeNote = null;
        }

        [TearDown]
        public void TearDown()
        {
            POIEditorToolWindow.PopupPickForTest = null;
            OnTapRows.WordPickForTest = null;
            OnTapRows.CascadeNote = null;
            EditorPartContext.Forget("tap:looks");
            OutlineFolds.ForgetNode(Node);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "global");
            yield return _window.WaitForRepaint();
        }

        // A popup pick; the composer applies it after the event (OnTapRows.Later): the next editor ticks run it
        private IEnumerator Pick(string label, string key)
        {
            POIEditorToolWindow.PopupPickForTest = l => l == label ? key : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            yield return _window.WaitForRepaint();
        }

        private void Type(string label, string text)
        {
            OnTapRows.WordPickForTest = l => l == label ? text : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            OnTapRows.WordPickForTest = null;
        }

        [UnityTest]
        public IEnumerator ThePartRows_WriteTheScopesCell_OneUndoStep_ARuledOutPickIsRefused_BackToTheRecipeEmpties()
        {
            yield return Open();
            Assert.IsEmpty(Tap.compose.Where(c => c.cells.Count > 0), "precondition: the shipped wall overrides no part");
            string recipe = OnTapComposeRule.RecipeOf(Tap, OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey))),
                At.Get(ScopeDimension.Theme), At.Get(ScopeDimension.Mode));
            var plan = OnTapComposeRule.Resolve(recipe, null, new TapEnv(390, true));

            // - a part with an option its plan rules out and two it allows (found on the registry, so a new option keeps the test true)
            var part = OnTapComposeRule.Parts.First(p => p.Key != OnTapComposeRule.Body && !plan.IsUnused(p.Key)
                && p.Options.Count(o => OnTapComposeRule.OptionWhy(p.Key, o.Key, plan.Parts, new TapEnv(390, true)) == "") >= 2
                && p.Options.Any(o => OnTapComposeRule.OptionWhy(p.Key, o.Key, plan.Parts, new TapEnv(390, true)) != ""));
            string ok = part.Options.First(o => o.Key != plan[part.Key] && OnTapComposeRule.OptionWhy(part.Key, o.Key, plan.Parts, new TapEnv(390, true)) == "").Key;
            string no = part.Options.First(o => OnTapComposeRule.OptionWhy(part.Key, o.Key, plan.Parts, new TapEnv(390, true)) != "").Key;

            int undo = _window.UndoStepsLeft;
            yield return Pick(part.Name, no);
            Assert.AreEqual("", Cell(part.Key), part.Name + ": " + no + " is ruled out by the parts above: refused");
            Assert.AreEqual(undo, _window.UndoStepsLeft, "a refused pick makes no Undo step");
            yield return Pick(part.Name, ok);
            Assert.AreEqual(ok, Cell(part.Key), part.Name + ": the scope's cell holds the pick");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved);
            Assert.AreEqual(ok, OnTapComposeRule.OverridesOf(Tap, OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey))),
                At.Get(ScopeDimension.Theme), At.Get(ScopeDimension.Mode))[part.Key], "the phone's plan reads it as an override");
            yield return _window.WaitForRepaint();
            yield return Pick(part.Name, OnTapComposeRule.FromRecipe);
            Assert.AreEqual(OnTapComposeRule.FromRecipe, Cell(part.Key), "From the recipe: the part follows the recipe again");
            yield return _window.PressUndo();
            Assert.AreEqual(ok, Cell(part.Key), "Undo brings the override back");
        }

        [UnityTest]
        public IEnumerator ABodyPick_PutsBackTheOverridesItRulesOut_InTheSameUndoStep_AndNamesThem()
        {
            yield return Open();
            // - on Plaque (every part drawn), a part overridden with an option a Balloon body rules out: that override cannot stay
            var styles = OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey)));
            var plaque = OnTapComposeRule.Resolve("plaque", null, new TapEnv(390, true));
            var part = OnTapComposeRule.Parts.First(p => p.Key != OnTapComposeRule.Body && !plaque.IsUnused(p.Key)
                && p.Options.Any(o => o.Key != plaque[p.Key] && OnTapComposeRule.OptionWhy(p.Key, o.Key, plaque.Parts, new TapEnv(390, true)) == ""
                    && OnTapComposeRule.Cascade("plaque", new System.Collections.Generic.Dictionary<string, string> { [OnTapComposeRule.Body] = "balloon", [p.Key] = o.Key },
                        new TapEnv(390, true)).Changes.Any(c => c.Part == p.Key)));
            string over = part.Options.First(o => o.Key != plaque[part.Key] && OnTapComposeRule.OptionWhy(part.Key, o.Key, plaque.Parts, new TapEnv(390, true)) == ""
                && OnTapComposeRule.Cascade("plaque", new System.Collections.Generic.Dictionary<string, string> { [OnTapComposeRule.Body] = "balloon", [part.Key] = o.Key },
                    new TapEnv(390, true)).Changes.Any(c => c.Part == part.Key)).Key;
            // - set on the record before the picks under test (the author's earlier session): Plaque at this cell, the override
            Tap.recipe = ProfileValues.Set(Tap.recipe, new ScopeField("app.onTap.recipe", ScopeKind.Design), Host.Dimensions, At, "plaque", false);
            Tap.compose.Add(new TapComposeCells { part = part.Key, cells = ProfileValues.Set(null, new ScopeField("app.onTap.compose." + part.Key, ScopeKind.Design), Host.Dimensions, At, over, false) });
            yield return _window.WaitForRepaint();
            Assert.AreEqual(over, Cell(part.Key), "precondition: the override");

            int undo = _window.UndoStepsLeft;
            yield return Pick("Body", "balloon");
            Assert.AreEqual("balloon", Cell(OnTapComposeRule.Body));
            Assert.AreNotEqual(over, Cell(part.Key), part.Name + ": the Body pick put it back");
            StringAssert.Contains(part.Name + " became", OnTapRows.CascadeNote, "the note names the part moved");
            StringAssert.StartsWith("Body Balloon", OnTapRows.CascadeNote);
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "the Body pick and its cascade: one Undo step");
            Assert.AreEqual("balloon", OnTapComposeRule.PlanFor(Tap, styles, At.Get(ScopeDimension.Theme), At.Get(ScopeDimension.Mode), "", new TapEnv(390, true))[OnTapComposeRule.Body],
                "the phone's plan wears the Balloon body (OnTapHost: the bunch)");
            yield return _window.PressUndo();
            Assert.AreNotEqual("balloon", Cell(OnTapComposeRule.Body), "one Undo takes the Body pick back...");
            Assert.AreEqual(over, Cell(part.Key), "...and restores the override with it (one step)");
            Assert.AreEqual(undo, _window.UndoStepsLeft, "back where it started");
        }

        [UnityTest]
        public IEnumerator TheWordsInTheirItems_WriteTheWallsCell_AndTheFrameworksWordTypedBackInheritsAgain()
        {
            yield return Open();
            var list = _window.Config.card_settings.strings;
            string lang = At.Get(ScopeDimension.Lang);
            Assert.AreEqual("", OnTapRows.OwnWord(list, "tap_saved", lang), "precondition: the framework's Saved");
            int undo = _window.UndoStepsLeft;
            Type("Label when saved (" + lang.ToUpperInvariant() + ")", "Kept");
            Assert.AreEqual("Kept", OnTapRows.OwnWord(_window.Config.card_settings.strings, "tap_saved", lang), "Save's item: the wall's own Saved");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Type("Close (✕) (" + lang.ToUpperInvariant() + ")", "Shut");
            Assert.AreEqual("Shut", OnTapRows.OwnWord(_window.Config.card_settings.strings, "tap_close", lang), "From the search: the card's Close");
            Type("Coming soon badge (" + lang.ToUpperInvariant() + ")", "Soon");
            Assert.AreEqual("Soon", OnTapRows.OwnWord(_window.Config.card_settings.strings, "tap_soon", lang), "under Compose > Body");
            string framework = TileStories.AppShell.AppWordsHost.Framework.Get("tap_saved", lang, "");
            Type("Label when saved (" + lang.ToUpperInvariant() + ")", framework);
            Assert.AreEqual("", OnTapRows.OwnWord(_window.Config.card_settings.strings, "tap_saved", lang), "the framework's word typed back: the wall's cell goes");
        }

        // The live push: an edit to app/on-tap.json or to an On tap word moves the applier's fingerprint (the window then pushes it to
        // the running wall's OnTapHost.Use: OnTapFlowTests.ARowEdit_ReachesTheOpenOnTap)
        [Test]
        public void TheLiveApplier_ReadsOnTapsRecordAndItsWords_FoundByThePush()
        {
            var applier = new LivePlayModeOnTapApplier();
            CollectionAssert.Contains(applier.Families, WallRegistrations.OnTap.Id);
            CollectionAssert.Contains(applier.Families, "words");
            var config = TestWall.Load();
            string before = applier.Fingerprint(config);
            config.card_settings.strings.Add(new WordEntry { key = "tap_saved", cells = { new ScopeCell("en", "Kept") } });
            Assert.AreNotEqual(before, applier.Fingerprint(config), "an On tap word moves it");
            Assert.IsTrue(typeof(ILivePlayModeApplier).IsAssignableFrom(typeof(LivePlayModeOnTapApplier)) && !typeof(LivePlayModeOnTapApplier).IsAbstract
                && typeof(LivePlayModeOnTapApplier).GetConstructor(System.Type.EmptyTypes) != null, "the push finds it (a concrete applier, no-argument constructor)");
        }
    }
}
