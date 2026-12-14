using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The wall's time rows in the real POI Editor window: 3.1.4, 3.3.1 and 2.4.
    // On the shipped wall's copy: 3.1.4 The wall's time (an axis's Home, a stop's Name cell, Importance, a Day stop's sun and bell, Home after a pause, the date offers and the quick acts), 3.3.1 a place's Built, Lost
    // in and Today, and 2.4 Through time. Each edit changes its record and nothing beside it, is one Undo step and marks the wall unsaved;
    // each control family gets one real input: typing into a text box, a click on a checkbox and on a button. A popup's menu cannot be
    // clicked from a test: its pick rides on a real input event (POIEditorToolWindow.PopupPickForTest), everything after it is the
    // window's own path.
    [Category("WallTime")]
    public class WallTimeRowsTests
    {
        private const string Part = "wall:time";
        private static readonly string[] Opened = { null, "years", "years/quake", "day", "day/dusk", "rules", "date-offers", "date-offers/0", "quick-acts" };
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            POIEditorToolWindow.PopupPickForTest = null;
            foreach (string key in Opened) EditorPartContext.SetOpen(Part, key, false);
            EditorPartContext.SetOpen("mk:time", null, false);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open(string tab, params string[] keys)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", tab);
            foreach (string key in keys) EditorPartContext.SetOpen(Part, key, true);
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private WallTimeDefinition Time => _window.Record(WallTimeRegistrations.Time);
        // The window's scope: the cell every word row edits
        private ScopeOptions Scope => ((IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", BindingFlags.NonPublic | BindingFlags.Instance)
            .GetValue(_window.Editor)).Scope;
        private TimeStop Stop(string axis, string id) => Time.axes.Single(a => a.id == axis).stops.Single(s => s.id == id);

        // Hand a popup row its pick on a real input event every window takes, focused or not
        private IEnumerator Pick(string label, string key)
        {
            POIEditorToolWindow.PopupPickForTest = l => l == label ? key : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            yield return _window.WaitForRepaint();
        }

        private IEnumerator Click(string probe)
        {
            _window.Click(probe);
            yield return _window.WaitForRepaint();
        }

        // One edit: the record changed as asked, one more Undo step, the wall unsaved; Undo brings the record back
        private IEnumerator OneStep(IEnumerator edit, System.Func<string> read, string after, string what)
        {
            string before = read();
            int steps = _window.UndoStepsLeft;
            yield return edit;
            Assert.AreEqual(after, read(), what);
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, what + ": one Undo step");
            Assert.IsTrue(_window.Unsaved, what + ": the wall is unsaved");
            yield return _window.PressUndo();
            Assert.AreEqual(before, read(), what + ": Undo brings it back");
        }

        [UnityTest]
        public IEnumerator TheWallsTime_AxisHome_StopName_Importance_DaySunAndBell_HomeAfterAPause()
        {
            yield return Open("places", null, "years", "years/quake", "rules");
            Assert.AreEqual("c1700", Time.axes[0].home, "precondition: the shipped home");
            yield return OneStep(Pick("Home", "quake"), () => Time.axes[0].home, "quake", "an axis's Home");
            yield return OneStep(Pick("Importance", "3"), () => Stop("years", "quake").imp.ToString(), "3", "a stop's Importance");
            yield return OneStep(Pick("Home after a pause", "60"), () => Time.rules.home_min.ToString(), "60", "Home after a pause");

            // - a word: the scope's cell (its language and audience) and no other
            var at = Scope;
            Assert.AreEqual("en", at.Lang, "precondition: the window edits the wall's first language");
            string other = at.Audience == "fun" ? "expert" : "fun";
            string name = EditorRowDrawers.WordCellLabel("Name", WallTimeAxisRows.StopName, at);
            string Word(string lang, string audience) => TimeWords.Name(Stop("years", "quake").name, lang, audience);
            string otherBefore = Word("en", other), ptBefore = Word("pt", at.Audience);
            Assert.AreNotEqual("", otherBefore, "precondition: the other audience's own word");
            yield return _window.ReplaceText(name, "The great earthquake");
            yield return _window.ClickAway();
            Assert.AreEqual("The great earthquake", Word("en", at.Audience), "typed into the scope's cell");
            Assert.AreEqual(otherBefore, Word("en", other), "the other audience's cell untouched");
            Assert.AreEqual(ptBefore, Word("pt", at.Audience), "the other language untouched");

            _window.Close();
            yield return Open("places", null, "day", "day/dusk");
            yield return OneStep(Pick("Its sun", TimeSunPhases.Night), () => Stop("day", "dusk").sun, TimeSunPhases.Night, "a Day stop's sun");
            string bell = EditorRowDrawers.WordCellLabel("Its bell", WallTimeAxisRows.StopBell, Scope);
            yield return _window.ReplaceText(bell, "Vespers");
            yield return _window.ClickAway();
            Assert.AreEqual("Vespers", TimeWords.Ui(Stop("day", "dusk").bell, "en"), "the bell's language cell");
        }

        [UnityTest]
        public IEnumerator DateOffers_AndQuickActs_ARealClickOnEachButtonAndCheckbox()
        {
            yield return Open("places", null, "date-offers", "date-offers/0", "quick-acts");
            Assert.AreEqual(1, Time.date_offers.Count, "precondition: the shipped 1 November");
            Assert.IsFalse(Time.date_offers[0].aud.Contains("fun"), "precondition: Expert only");
            _window.BringIntoView("For Fun");
            _window.ClickAt(_window.RectOf("For Fun").center);
            yield return _window.WaitForRepaint();
            CollectionAssert.AreEqual(new[] { "expert", "fun" }, Time.date_offers[0].aud, "a real click on For Fun");
            yield return _window.PressUndo();
            CollectionAssert.AreEqual(new[] { "expert" }, Time.date_offers[0].aud, "Undo");

            yield return OneStep(Click(WallTimeOfferRows.OffersProbe + "|1|add#0"), () => Time.date_offers.Count.ToString(), "2", "+ Add a date offer");
            yield return OneStep(Click(WallTimeOfferRows.OffersProbe + "|0|remove#0"), () => Time.date_offers.Count.ToString(), "0", "Remove this date offer");

            string Acts() => string.Join(",", Time.quick_acts);
            Assert.AreEqual("c1700,quake,rebuild", Acts(), "precondition: the shipped quick acts");
            yield return OneStep(Click(WallTimeOfferRows.ActsProbe + "|0|later#0"), Acts, "quake,c1700,rebuild", "Move later");
            yield return OneStep(Click(WallTimeOfferRows.ActsProbe + "|2|remove#0"), Acts, "c1700,quake", "Remove");
            yield return OneStep(Click(WallTimeOfferRows.ActsProbe + "|3|add#0"), Acts, "c1700,quake,rebuild,y1147", "+ Add a quick act: the first stop not listed");
            yield return OneStep(Pick("Act 2", "today"), Acts, "c1700,today,rebuild", "an act's stop");
        }

        [UnityTest]
        public IEnumerator APlace_BuiltLostInAndToday_OnItsPoi_AndItsPresenceLine()
        {
            yield return Open("places");
            var poi = _window.Config.pois.First(p => p != null);
            var foldouts = (Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_poiFoldouts", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_window.Editor);
            foldouts[poi.id] = true;
            _window.SetWindowField("_showPoiMarkerStyle", true);
            yield return _window.WaitForRepaint();
            _window.PaintNow();
            Assert.IsEmpty(poi.built, "precondition: no Built years");

            string id = poi.id;
            POIData Poi() => _window.Config.pois.Single(p => p != null && p.id == id);
            yield return _window.ReplaceText("Built", "1147, 1580");
            yield return _window.ClickAway();
            CollectionAssert.AreEqual(new[] { 1147, 1580 }, Poi().built, "typed years");
            yield return OneStep(Pick("Today", PlaceTodayStates.Gone), () => Poi().today.state, PlaceTodayStates.Gone, "Today");
            yield return Pick("Today", PlaceTodayStates.Gone);
            var time = new TimeRule(Time, System.DateTime.UtcNow.Year);
            Assert.AreEqual("built 1147 · lost 1755 (proposed) · today: gone", PlaceTimeRows.PresenceLine(time, PlaceTimeRule.FactsOf(Poi(), null)),
                "Gone with no Lost year: the scene's year proposed");
            yield return _window.ReplaceText("Lost in", "1760");
            yield return _window.ClickAway();
            Assert.AreEqual(1760, Poi().lost_in, "typed");
            StringAssert.Contains("lost 1760 ·", PlaceTimeRows.PresenceLine(time, PlaceTimeRule.FactsOf(Poi(), null)), "its own year, no longer proposed");
        }

        [UnityTest]
        public IEnumerator Markers_ThroughTime_EachOfItsThreeChoices()
        {
            EditorPartContext.SetOpen("mk:time", null, true);
            yield return Open("global");
            var m = _window.Config.time_markers;
            Assert.AreEqual((TimeMarkerModes.Hide, TimeMarkerModes.Hollow, TimeMarkerModes.Short), (m.mode, m.after, m.tag), "precondition: the defaults");
            yield return OneStep(Pick("Before it was built", TimeMarkerModes.Ghost), () => _window.Config.time_markers.mode, TimeMarkerModes.Ghost, "Before it was built");
            yield return OneStep(Pick("Once it is gone", TimeMarkerModes.Faded), () => _window.Config.time_markers.after, TimeMarkerModes.Faded, "Once it is gone");
            yield return OneStep(Pick("Its year by the name", TimeMarkerModes.OnFocus), () => _window.Config.time_markers.tag, TimeMarkerModes.OnFocus, "Its year by the name");
        }

        [Test]
        public void TheLivePush_FingerprintFollowsTheTimeRecord_AndAPushWithoutItChangesNothing()
        {
            var applier = new LivePlayModeTimeApplier();
            var was = LivePlayModeConfigPush.Records;
            try
            {
                LivePlayModeConfigPush.Records = null;
                Assert.AreEqual("", applier.Fingerprint(null), "no documents: nothing to push");
                Assert.DoesNotThrow(() => applier.Apply(null, null));
                var load = new WallDocumentSet();
                LivePlayModeConfigPush.Records = load;
                string before = applier.Fingerprint(null);
                load.Record(WallTimeRegistrations.Time).rules.home_min = 10;
                Assert.AreNotEqual(before, applier.Fingerprint(null), "an edit of time.json changes it");
                CollectionAssert.AreEqual(new[] { "time", "eras" }, applier.Families, "only time.json's and eras.json's edits reach it");
            }
            finally { LivePlayModeConfigPush.Records = was; }
        }
    }
}
