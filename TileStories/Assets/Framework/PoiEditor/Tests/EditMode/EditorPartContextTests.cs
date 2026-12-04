using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // A static part drawer on the real window: 3.1.4 The wall's time through its EditorPartContext.
    // WallTimeEditorPart draws it.
    // The section title and axis titles as the window's old partial drew them; the foldouts' state is the part's, kept in SessionState
    // (a fresh context reads it back); the context hands the drawer the wall's record, languages, folder, edit scope and scope cell.
    // The part's rows themselves: WallTimeRowsTests.
    [Category("PoiEditor")]
    public class EditorPartContextTests
    {
        private const string Part = "wall:time";
        private PoiEditorWindowHost _window;
        private readonly Dictionary<string, string> _foldouts = new Dictionary<string, string>();

        [SetUp]
        public void SetUp()
        {
            _foldouts.Clear();
            EditorPartContext.FoldoutProbe = (key, title) => _foldouts[key] = title;
            ClearState();
        }

        [TearDown]
        public void TearDown()
        {
            EditorPartContext.FoldoutProbe = null;
            _window?.Close();
            _window = null;
            ClearState();
        }

        private static void ClearState()
        {
            EditorPartContext.SetOpen(Part, null, false);
            EditorPartContext.SetOpen(Part, "years", false);
            EditorPartContext.SetOpen("test:part", "item", false);
        }

        private static WallTimeDefinition ShippedTime() =>
            JsonUtility.FromJson<WallTimeDefinition>(File.ReadAllText(TestPaths.WallData + "/" + WallTimeRegistrations.Time.Path));

        private IEnumerator OpenPlaces()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "places");
            yield return _window.WaitForRepaint();
        }

        [UnityTest]
        public IEnumerator TheWallsTime_OnTheRealWindow_DrawsTheSameSectionAndAxisTitles_AndItsFoldoutStateIsThePartsOwn()
        {
            yield return OpenPlaces();
            Assert.AreEqual("The wall's time", _foldouts[Part], "the section's framed foldout, as before");
            Assert.IsFalse(_foldouts.ContainsKey(Part + "/years"), "collapsed by default: no axis is drawn");

            EditorPartContext.SetOpen(Part, null, true);
            _foldouts.Clear();
            yield return _window.WaitForRepaint();
            Assert.AreEqual("Through the years  (7 stops, home c. 1700  As painted)", _foldouts[Part + "/years"], "the Years axis's title, as before");
            Assert.AreEqual("The day  (4 stops, home Morning)", _foldouts[Part + "/day"], "the Day axis's title, as before");
            CollectionAssert.AreEquivalent(new[] { Part, Part + "/years", Part + "/day", Part + "/rules", Part + "/date-offers", Part + "/quick-acts" },
                _foldouts.Keys.Where(k => k == Part || k.StartsWith(Part + "/")),
                "the section, one foldout per axis, the rules and the two lists, all collapsed (the tab's other parts draw their own)");
        }

        [Test]
        public void AStopsWords_FollowTheScopesLanguageAndAudience_WithNoFallback()
        {
            var years = ShippedTime().axes.Single(a => a.id == "years");
            Assert.AreEqual("1147  The castle is taken", WallTimeEditorPart.StopLabel(years, "y1147", "en", "expert"));
            Assert.AreEqual("c. 1700  As painted", WallTimeEditorPart.StopLabel(years, years.home, "en", "expert"));
            Assert.AreEqual("1755 \u00b7 The earthquake \u00b7 importance 1", WallTimeAxisRows.StopTitle(years, TimeRule.Stop(years, "quake"), "en", "expert"),
                "a stop's collapsed row: its date, its name, its importance");
            StringAssert.EndsWith("\u00b7 home", WallTimeAxisRows.StopTitle(years, TimeRule.Stop(years, years.home), "en", "expert"));
            Assert.AreNotEqual(WallTimeEditorPart.AxisTitle(years, "en", "expert"), WallTimeEditorPart.AxisTitle(years, "pt", "expert"), "the scope's language picks the words");
            Assert.AreEqual("1755  The big shake", WallTimeEditorPart.StopLabel(years, "quake", "en", "fun"), "the scope's audience picks Fun's words");
            Assert.AreEqual("1755  quake", WallTimeEditorPart.StopLabel(years, "quake", "fr", "expert"), "a language the wall lacks shows no word (its id): no fallback across languages");
            Assert.AreEqual("gone (missing)", WallTimeEditorPart.StopLabel(years, "gone", "en", "expert"), "a stop the axis lacks is named missing");
        }

        // A host of the test's own: what a drawer reaches without a window
        private sealed class Host : IEditorPartHost
        {
            public int Edits, Repaints;
            public readonly WallTimeDefinition Time = new WallTimeDefinition();
            public T Record<T>(WallDocumentFamily<T> family) where T : class, new() => Time as T;
            public object Document(string familyId) => Time;
            public EditorField Field(string field) => null;
            public ScopeOptions Scope { get; set; } = new ScopeOptions(lang: "pt");
            public ScopeDimensions Dimensions => new ScopeDimensions(null, null, Languages, null, null);
            public void SelectNode(string idOrNumber) { }
            public IReadOnlyList<string> Languages { get; set; } = new[] { "pt", "en" };
            public string DataFolder => TestPaths.WallData;
            public void Edit(Action edit) { Edits++; edit(); }
            public bool FramedFoldout(bool expanded, string title, Action content) => expanded;
            public void Repaint() => Repaints++;
        }

        [Test]
        public void AFoldoutOpened_IsStillOpenForAFreshContext_AndTheContextHandsOverTheHosts()
        {
            var host = new Host();
            var first = new EditorPartContext("test:part", host);
            Assert.IsFalse(EditorPartContext.IsOpen("test:part", "item"), "collapsed by default");
            EditorPartContext.SetOpen(first.PartId, "item", true);
            var fresh = new EditorPartContext("test:part", new Host());
            Assert.IsTrue(EditorPartContext.IsOpen(fresh.PartId, "item"), "the state is kept by part id, not on a context or a window");
            Assert.IsFalse(EditorPartContext.IsOpen("other:part", "item"), "another part's foldout is its own");

            Assert.AreSame(host.Time, first.Record(WallTimeRegistrations.Time), "the record by family");
            Assert.AreEqual(TestPaths.WallData, first.DataFolder);
            Assert.AreEqual("pt", first.Scope.Lang, "the scope is the host's");
            first.Scope = new ScopeOptions(lang: "en", audience: "fun");
            Assert.AreEqual(("en", "fun"), (first.Scope.Lang, first.Scope.Audience), "a part sets it");
            Assert.AreEqual("en", new EditorPartContext("other:part", host).Scope.Lang, "one scope per host: another part's context reads the same");
            Assert.AreSame(host.Time, first.Document<WallTimeDefinition>("time"), "any family's document by its id");
            bool ran = false;
            first.Edit(() => ran = true);
            first.Repaint();
            Assert.AreEqual((true, 1, 1), (ran, host.Edits, host.Repaints), "the edit scope and repaint are the host's");
        }
    }
}
