using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Select, Filter & Search in the REAL wall scene (spec _2.6): the search UI a visitor sees, composed by the
    // scene's SearchUIHost over the wall's real markers and shipped config. Every test acts like a visitor
    // (typing, pressing a filter chip, tapping a marker through the EventSystem) or like the Editor's live push
    // (FindHost.Of(WallSession).ApplySearchSettings) and checks that the results list, the minimap dots and the markers all
    // show the SAME set -- the composition that was never wired before this review (the views existed, green,
    // but no scene contained them).
    [Category("Find")]
    public class SearchSceneTests : SearchSceneFixture
    {
        // A fresh wall before every test: the search UI keeps its field, filters, results and highlight between tests, no reset seam (red on a shared wall)
        // the search's military set holds two dev test places
        protected override bool ShowsDevTestPlaces => true;
        protected override string ReloadsEachTest => "the search UI keeps its field, filters, results and highlight between tests, no reset seam (red on a shared wall)";

        private static bool Shown(VisualElement e) => e.style.display != DisplayStyle.None;

        private static readonly string[] Military = { "lamp_military", "painting_military", "camera_military", "dev_disp_eq_mil", "dev_marker_custom_symbol" };

        [UnityTest]
        public IEnumerator TheWallScene_ComposesTheSearchUi_OverItsRunningMarkers()
        {
            Assert.AreEqual(Session.SpawnedMarkers.Count, FindHost.Of(Session).SearchPois.Count, "every running marker is searchable");
            Assert.AreEqual(FindHost.Of(Session).SearchPois.Count, FindHost.Of(Session).SearchIndex.PoiCount, "the index holds exactly those POIs");
            Assert.AreEqual(Session.SpawnedMarkers.Count, Host.Minimap.Positions.Count, "one map dot per running marker");
            Assert.IsNotNull(Session.SelectionHighlight, "the selection highlight runs");
            Assert.IsNotNull(Session.ZoomOnSelect, "zoom-on-select runs (the scene has a zoom rig)");
            Assert.Greater(Host.SearchBar.SuggestionTerms.Count, 0, "suggestions under the empty field");

            // idle: the camera view stays clear
            Assert.IsFalse(Host.State.Active);
            Assert.IsFalse(Host.List.IsShown || Host.ViewModes.IsShown || Host.Minimap.IsShown || Card.Sheet.IsOpen, "no list, map or card");
            Assert.AreEqual(Session.SpawnedMarkers.Count, MarkersAt(1f).Count, "no marker dimmed");
            yield return Capture("Idle");
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator ATypedQuery_ListMapAndMarkersShowTheSameSet()
        {
            Host.SetQuery("military");
            yield return Wait(0.5f);
            var ids = new HashSet<string>(Host.State.Ids);
            CollectionAssert.AreEquivalent(Military, ids, "the category word finds every military POI");
            CollectionAssert.AreEquivalent(ids, ListIds(), "the list shows the set");
            CollectionAssert.AreEquivalent(ids, DotIds(), "the map shows the set");
            CollectionAssert.AreEquivalent(ids, MarkersAt(1f), "only the set's markers stay");
            Assert.AreEqual(Session.SpawnedMarkers.Count - ids.Count, MarkersAt(0f).Count, "Filtered-Out Markers = Hide: the rest are gone");
            Assert.IsTrue(Host.List.IsShown && Host.ViewModes.IsShown);
            yield return Capture("Query_List");

            Host.SetQuery("");
            yield return null;
            Assert.IsFalse(Host.State.Active, "clearing the field clears the search (it once kept the old results)");
            Assert.AreEqual(Session.SpawnedMarkers.Count, MarkersAt(1f).Count, "every marker back");
        }

        // The wall's own words, read from the running config (never re-typed): a point, and the words its name and keywords hold
        private POIData PoiOf(string id) => ConfigCopy().pois.Single(p => p.id == id);

        private static string LastWordOf(string text) => text.Split(' ').Last().ToLowerInvariant();

        // The same word without its accents, the way a visitor types it on a keyboard without them
        private static string Unaccented(string text) =>
            new string(text.Normalize(System.Text.NormalizationForm.FormD)
                .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray());

        [UnityTest]
        public IEnumerator ANameWord_AndAPortugueseKeyword_FindTheirPointFirst_WithOrWithoutAccents()
        {
            var painting = PoiOf("painting");
            Host.SetQuery(LastWordOf(PlaceText.Editor(painting.name)));
            yield return Wait(0.3f);
            Assert.IsNotEmpty(Host.List.Rows, "the last word of the name finds something");
            Assert.AreEqual("painting", Host.List.Rows[0].PoiId, "a name match ranks first: '" + LastWordOf(PlaceText.Editor(painting.name)) + "' -> " + Host.List.Rows[0].Name);
            Assert.AreEqual(PlaceText.EditorName(painting), Host.List.Rows[0].Name, "the row is named by the POI name, the marker's label");
            yield return Capture("Query_PalaceByName");

            // - the Portuguese names are keywords (a POI name has no per-language form yet): first word, with and without accents
            foreach (var id in new[] { "lamp", "painting" })
            {
                var poi = PoiOf(id);
                Assert.IsNotEmpty(poi.search_keywords, "precondition: " + id + " carries its Portuguese name as a keyword");
                string word = poi.search_keywords[0].Split(' ')[0];
                foreach (var typed in new[] { word.ToLowerInvariant(), Unaccented(word).ToLowerInvariant() })
                {
                    Host.SetQuery(typed);
                    yield return Wait(0.3f);
                    Assert.IsNotEmpty(Host.List.Rows, "'" + typed + "' finds something");
                    Assert.AreEqual(id, Host.List.Rows[0].PoiId, "the keyword '" + typed + "' finds its own point first");
                }
                if (id == "lamp") yield return Capture("Query_CasteloByKeyword");
            }
        }

        // A language switch while the wall runs: the marker's label and the result row read the place's name in the new language at
        // once, with no reload (both listen to AppWords.Changed). The painting is given a Portuguese name of its own in the running
        // wall (the LivingRoom's names hold one text in both languages).
        [UnityTest]
        public IEnumerator ALanguageSwitch_RenamesTheMarkersLabel_AndTheResultRow_WithNoReload()
        {
            const string ptName = "Paco da Ribeira";
            var painting = Session.Config.pois.Single(p => p.id == "painting");
            var service = AppProfile.Service;
            Assert.IsNotNull(service, "precondition: the profile service");
            var label = Marker("painting");
            service.Set(ProfileService.Lang, "en", ProfileService.SettingsSource);
            painting.name.RemoveAll(c => c.key == "pt");
            painting.name.Add(new ScopeCell("pt", ptName));
            string enName = PlaceText.Name(painting, new WordAt("en", ""));
            Assert.AreNotEqual(ptName, enName, "precondition: the English name differs");
            Host.SetQuery(LastWordOf(enName));
            yield return Wait(0.3f);
            Assert.AreEqual("painting", Host.List.Rows.FirstOrDefault()?.PoiId, "precondition: the painting's row");
            Assert.AreEqual(enName, label.LabelWords, "precondition: the label reads English");
            try
            {
                service.Set(ProfileService.Lang, "pt", ProfileService.SettingsSource);
                yield return null;
                Assert.AreEqual(ptName, label.LabelWords, "the label reads the Portuguese name, with no reload");
                Assert.AreEqual(ptName, Host.List.Rows.Single(r => r.PoiId == "painting").Name, "the result row too");
                yield return Capture("Language_EN_to_PT");
            }
            finally { service.Set(ProfileService.Lang, "", ProfileService.SettingsSource); }
        }

        [UnityTest]
        public IEnumerator FilterChips_NarrowTheSet_AndTheRelaxButtonBringsResultsBack()
        {
            Press(Host.Root.Q<Button>("search-filters"));
            yield return null;
            Assert.IsTrue(Host.Tray.IsOpen, "Filters opens the tray");
            yield return Capture("FilterTray");

            Press(Host.Tray.Root.Q<Toggle>("facet-Category-military"));   // a real chip tap on the live panel
            yield return null;
            CollectionAssert.AreEquivalent(Military, Host.State.Ids, "a category chip alone");
            CollectionAssert.AreEquivalent(Military, MarkersAt(1f));
            Assert.IsTrue(Host.SearchBar.FiltersOn && Host.SearchBar.FilterCount == 1, "the Filters tool is on while a filter is");

            Press(Host.Tray.Root.Q<Toggle>("facet-Badge-intact"));        // military AND intact: none of them
            yield return null;
            CollectionAssert.IsEmpty(Host.State.Ids, "an empty intersection shows nothing");
            Assert.IsTrue(Host.List.EmptyShown);
            // - filters alone, no text: the filters message, never the query one with an empty ""
            Assert.AreEqual(ConfigCopy().select_filter_search.search.no_results_filters_message, Host.List.EmptyMessage);
            StringAssert.StartsWith("Remove filter: Military", Host.List.RelaxText, "dropping the category gives the most results -- named by its label, never its key");
            yield return Capture("NoResults_Relax");

            Press(Host.List.Root.Q<Button>("results-relax"));
            yield return null;
            Assert.IsFalse(Host.Tray.Selection.IsActive(FacetGroup.Category, "military"), "the relax button removed that filter");
            Assert.IsFalse(Host.Tray.Root.Q<Toggle>("facet-Category-military").value, "its chip shows it");
            Assert.Greater(Host.State.Ids.Count, 0, "results are back");
            Assert.IsTrue(Host.State.Results.All(r => r.Poi.badge_category == "intact"), "only the Badge filter remains");

            Press(Host.Tray.Root.Q<Button>("filter-clear-all"));
            yield return null;
            Assert.IsFalse(Host.State.Active, "Clear filters: back to the whole wall");
        }

        [UnityTest]
        public IEnumerator TheViewSwitch_MovesTheResults_ButTheMarkersKeepShowingThem()
        {
            Host.SetQuery("religious");
            yield return null;
            var ids = new HashSet<string>(Host.State.Ids);
            Assert.Greater(ids.Count, 0);

            Press(Host.ViewModes.Root.Q<Button>("view-mode-Minimap"));
            yield return null;
            Assert.IsTrue(Host.Minimap.IsShown && !Host.List.IsShown, "Map view: the results on the minimap");
            CollectionAssert.AreEquivalent(ids, DotIds());
            yield return Capture("View_Map");

            Press(Host.ViewModes.Root.Q<Button>("view-mode-CameraHighlight"));
            yield return null;
            Assert.IsFalse(Host.Minimap.IsShown || Host.List.IsShown, "Highlight view: no panel");
            CollectionAssert.AreEquivalent(ids, MarkersAt(1f), "the markers alone show the results");
            yield return Capture("View_Highlight");
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator ARealMarkerTap_Selects_DimsTheOthers_OpensTheCard_AndASecondTapClears()
        {
            var target = Session.SpawnedMarkers.Where(m => m != null && m.IsVisible && HasCard(m))
                .Select(m => (m, p: ScreenPointOf(m)))
                .FirstOrDefault(x => x.p.HasValue && x.p.Value.y < Screen.height * 0.72f && x.p.Value.y > Screen.height * 0.4f);
            Assert.IsNotNull(target.m, "precondition: a place with a card is on screen, clear of the search bar and of where the card opens");

            // - the marker's tap opens its On tap (OT-21), About selects the place
            var hit = TapScreen(target.p.Value);
            // - what the tap reached, said in the failure message (this test once failed twice, then never again)
            string reached = $"aimed at '{target.m.PoiId}', hit '{(hit != null ? hit.transform.parent.name + "/" + hit.name : "nothing")}', " +
                $"On tap open on: '{OnTap.OpenPoiId}'";
            Assert.IsNotNull(hit, "the tap hit something");
            Assert.AreEqual(target.m.PoiId, OnTap.OpenPoiId, "the tap opened the place's On tap -- " + reached);
            yield return AboutThroughOnTap(target.m);
            yield return Wait(0.6f);
            Assert.IsNotNull(SelectionEventBus.CurrentPoiId, "About selected the place");
            string selected = SelectionEventBus.CurrentPoiId;
            Assert.AreEqual(1f, Marker(selected).SelectionAlpha, 1e-3, "the selected marker stays full");
            Assert.AreEqual(Session.SpawnedMarkers.Count - 1, MarkersAt(0.3f).Count, "Highlight Selection: every other marker at Dim Others To");
            Assert.IsTrue(Card.Sheet.IsOpen, "the card opens");
            Assert.AreEqual(selected, Card.ShownPoiId, "for the tapped marker's POI");
            yield return Capture("Selected_Card");

            // - its marker tapped again: the card gives way to its On tap (one look open at a time)
            TapScreen(ScreenPointOf(Marker(selected)).Value);
            yield return Wait(0.6f);
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "tapping it again clears the selection");
            Assert.AreEqual(selected, OnTap.OpenPoiId, "and opens its On tap");
            Assert.AreEqual(Session.SpawnedMarkers.Count, MarkersAt(1f).Count, "every marker back to full");
            Assert.IsFalse(Card.Sheet.IsOpen, "the card closes");
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator SelectingAndFiltering_NeverUndoEachOther()
        {
            Host.SetQuery("military");
            yield return null;
            var hidden = MarkersAt(0f);
            Assert.Greater(hidden.Count, 0);

            SelectionEventBus.Select("lamp_military");
            yield return null;
            CollectionAssert.AreEquivalent(hidden, MarkersAt(0f),
                "a selection must not bring filtered-out markers back (it used to set them to the dim alpha)");
            Assert.AreEqual(1f, Marker("lamp_military").SelectionAlpha, 1e-3);
            CollectionAssert.AreEquivalent(Military.Where(id => id != "lamp_military"), MarkersAt(0.3f), "the other results dim");

            Press(Card.Sheet.CloseButton);
            yield return null;
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "the card's X clears the selection");
            CollectionAssert.AreEquivalent(hidden, MarkersAt(0f), "clearing the selection keeps the filter (it used to reset every marker)");
            CollectionAssert.AreEquivalent(Military, MarkersAt(1f));
        }

        [UnityTest]
        public IEnumerator EverySetting_PushedLive_ReachesTheRunningUi()
        {
            Host.SetQuery("military");
            yield return ApplySearch(s => { s.filter.mismatch = "dim"; s.filter.dim_alpha = 0.2f; });
            Host.Refresh();
            Assert.AreEqual(Session.SpawnedMarkers.Count - 5, MarkersAt(0.2f).Count, "Filtered-Out Markers = Dim at Dim Filtered To");

            yield return ApplySearch(s => s.search.typo_tolerance = 0);
            Host.SetQuery("militray");
            Assert.IsEmpty(Host.State.Ids, "Typo Tolerance 0: a typo finds nothing");
            yield return ApplySearch(s => s.search.typo_tolerance = 1);
            Host.SetQuery("militray");
            Assert.IsNotEmpty(Host.State.Ids, "Typo Tolerance 1: the swapped letters are forgiven");

            yield return ApplySearch(s => s.search.prefix_matching = "off");
            Host.SetQuery("milit");
            Assert.IsEmpty(Host.State.Ids, "Partial Words Off");
            yield return ApplySearch(s => s.search.prefix_matching = "all_fields");
            Host.SetQuery("milit");
            Assert.IsNotEmpty(Host.State.Ids, "Partial Words All fields");

            // - two category words: no point is in both categories, so Every word finds none and Any word finds the union
            yield return ApplySearch(s => s.search.match_mode = "all");
            Host.SetQuery("military religious");
            Assert.IsEmpty(Host.State.Ids, "Every word: nothing is both");
            yield return ApplySearch(s => s.search.match_mode = "any");
            Host.SetQuery("military religious");
            var either = ConfigCopy().pois.Where(p => p.category == "military" || p.category == "religious").Select(p => p.id).ToList();
            Assert.Greater(either.Count, 5, "precondition: the wall holds many points of the two categories");
            CollectionAssert.AreEquivalent(either, Host.State.Ids, "Any word: the points of both categories");

            yield return ApplySearch(s => s.filter.status_facet = false);
            Assert.IsNull(Host.Tray.Root.Q("facet-group-Status"), "Status Filter off: its group leaves the tray");

            Host.SetQuery("");
            yield return ApplySearch(s => s.minimap.visibility = "always");
            Assert.IsTrue(Host.Minimap.IsShown, "Visibility Always: the map shows with no search");
            Assert.IsFalse(Host.Panels.MinimapButton, "the map action is not offered");
            yield return ApplySearch(s => s.minimap.visibility = "toggle");
            Assert.IsFalse(Host.Minimap.IsShown);
            Host.ToggleMinimap();
            Assert.IsTrue(Host.Minimap.IsShown, "the map action opens it");
            yield return ApplySearch(s => s.minimap.enabled = false);
            Assert.IsFalse(Host.Minimap.IsShown || Host.Panels.MinimapButton, "Enable Minimap off");
            Assert.IsFalse(Host.ViewModes.MapOffered, "no Map view without a minimap");

            yield return ApplySearch(s => s.selection.highlight_enabled = false);
            SelectionEventBus.Select("lamp");
            Assert.AreEqual(Session.SpawnedMarkers.Count, MarkersAt(1f).Count, "Highlight Selection off: no dim");
            SelectionEventBus.Clear();

            yield return ApplySearch(s => s.enabled = false);
            Assert.IsFalse(Shown(Host.SearchBar.Root), "Enable Select & Search off: no search field");
            Assert.IsNull(Session.SelectionHighlight, "and no selection responders");
            yield return ApplySearch(s => s.enabled = true);
            Assert.IsTrue(Shown(Host.SearchBar.Root));
            Assert.IsNotNull(Session.SelectionHighlight, "switched back on live");
        }

        [UnityTest]
        public IEnumerator TheMinimap_DrawsTheRoomFromAbove_AndATapOnADotSelects()
        {
            var layout = MinimapLayout.Compute(Session.SpawnedMarkers.Select(m => m.UndisplacedWorldPosition).ToList(),
                ConfigCopy().select_filter_search.minimap);
            Assert.IsTrue(layout.Floor, "Projection Auto: the wall's POIs spread over a room, so the floor plan");
            Host.ToggleMinimap();
            yield return null;
            Host.Minimap.TapAt(Host.Minimap.Positions["camera"]);
            Assert.AreEqual("camera", SelectionEventBus.CurrentPoiId, "a dot tap selects its POI like a marker tap");
            yield return Capture("Minimap_Selected");
        }

        [UnityTest]
        public IEnumerator VoiceSearch_InTheEditor_SearchesTheTestPhrase()
        {
            Assert.AreEqual(SearchUIHost.VoiceElsewhere != null, Host.SearchBar.MicShown, "voice off: the mic only where the app opens the guide for it (DC-314)");
            yield return ApplySearch(s => { s.voice.enabled = true; s.voice.indicator_style = "mic_text"; });
            Assert.IsTrue(Host.SearchBar.MicShown, "Enable Voice Search: the mic (the Editor has a test backend)");
            Press(Host.Root.Q<Button>("search-mic"));
            yield return null;
            Assert.AreEqual(new DebugTranscriber().PresetTranscript, Host.Query, "the heard phrase is searched like typed text");
            Assert.AreEqual(VoiceSearchState.Result, Host.Voice.State);
        }

        // The study's `search use` (consent Yes; the session's file under the test's own temp folder): a query typed in the real field
        // and sent with Return writes one line, the same query again none, a filter chip one; never the words typed
        [UnityTest]
        public IEnumerator ATypedSearchAndAFilterChip_ThroughTheRealControls_EachWriteOneSearchUseLine()
        {
            TileStories.AppShell.AppStudy.Compose();
            var study = AppMetrics.Session;
            study.Answer(true);
            string file = study.Sink.PathOf(study.SessionId);
            StringAssert.StartsWith(System.IO.Path.GetTempPath().Replace('\\', '/'), file.Replace('\\', '/'), "the session's file is under the run's temp folder");

            var field = Host.Root.Q<TextField>("search-field");
            field.value = "military";
            yield return null;
            PressReturn(field);
            yield return null;
            PressReturn(field);
            yield return null;
            Press(Host.Root.Q<Button>("search-filters"));
            yield return null;
            Press(Host.Tray.Root.Q<Toggle>("facet-Category-military"));
            yield return null;

            string text = System.IO.File.ReadAllText(file);
            var uses = SessionLineRule.Events(text, out int broken).Select(e => e.ToDictionary(p => p.Key, p => p.Value))
                .Where(l => (string)l["feature"] == "search" && (string)l["ev"] == "use").Select(l => (string)l["what"]).ToList();
            Assert.AreEqual(0, broken);
            CollectionAssert.AreEqual(new[] { "text", "filter" }, uses, "one line for the typed search (the same query twice is one), one for the chip");
            StringAssert.DoesNotContain("military", text, "the words typed are never written");
        }

        // Return in the search field, as the keyboard sends it
        private static void PressReturn(TextField field)
        {
            using var e = KeyDownEvent.GetPooled('\n', KeyCode.Return, EventModifiers.None);
            e.target = field;
            field.SendEvent(e);
        }

        [UnityTest]
        public IEnumerator ARememberedSearch_BecomesASuggestion()
        {
            yield return ApplySearch(s => { s.results.suggestion_source = "recent_first"; s.results.recent_count = 3; });
            string remembered = LastWordOf(PlaceText.Editor(PoiOf("painting").name));
            Host.SetQuery(remembered);
            SelectionEventBus.Select("painting");       // picking a result remembers the query
            SelectionEventBus.Clear();
            yield return ApplySearch(s => { });          // any rebuild re-reads the suggestions
            Assert.AreEqual(remembered, Host.SearchBar.SuggestionTerms[0], "Recent first: the device's last search first");
            yield return ApplySearch(s => s.results.suggestions_enabled = false);
            CollectionAssert.IsEmpty(Host.SearchBar.SuggestionTerms, "Suggestions off");
        }

        [UnityTest]
        public IEnumerator TheRenderedUi_IsReadable_AndEveryControlIsBigEnoughToTap()
        {
            Host.SetQuery("military");
            Press(Host.Root.Q<Button>("search-filters"));
            yield return Wait(0.3f);

            var panel = Host.List.Root;
            var name = Host.List.Root.Q<Label>(className: TsListRow.Block + "__words");
            Assert.IsNotNull(name, "a result row is drawn");
            foreach (var backdrop in new[] { Color.black, Color.white })
            {
                Color surface = panel.resolvedStyle.backgroundColor;
                Color composed = Color.Lerp(backdrop, new Color(surface.r, surface.g, surface.b), surface.a);
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(name.resolvedStyle.color, composed), UIAccessibility.MinRatioNormalText,
                    "result text on the panel over a " + (backdrop == Color.black ? "dark" : "bright") + " camera image");
            }

            var controls = new List<VisualElement>
            {
                Host.Root.Q<Button>("search-filters"),
                Host.ViewModes.Root.Q<Button>("view-mode-List"), Host.Tray.Root.Q<Toggle>("facet-Category-military"),
                Host.Root.Q("result-row-" + Host.List.Rows[0].PoiId),
            };
            foreach (var c in controls)
            {
                Assert.IsNotNull(c, "control drawn");
                Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(c.worldBound.width, c.worldBound.height),
                    c.name + " is " + c.worldBound.width + "x" + c.worldBound.height + " (panel units), below 44x44");
            }
            SelectionEventBus.Select("lamp");
            yield return Wait(0.2f);
            var close = Card.Sheet.CloseButton;
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(close.worldBound.width, close.worldBound.height), "the card's X");
        }
    }
}
