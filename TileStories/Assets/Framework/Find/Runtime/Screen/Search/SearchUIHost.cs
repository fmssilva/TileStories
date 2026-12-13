using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Find
{
    // The visitor's search, filter and select UI in a wall scene (spec _2.6): the ONE place its views are
    // composed. It builds the search bar, the filter tray, the view switch, the results list and the minimap
    // into its own UIDocument (the POI Detail Card is its own scene object, PoiCardHost), rebuilds them
    // whenever the wall's searchable data changes (FindHost.Of(WallSession).SearchDataChanged) and pushes the one result
    // set to all of them and to the markers (SelectionHighlightController). Every decision is a pure rule (ResultSetCoordinator,
    // SearchPanelsRule, FilterTrayView.BuildOptions); this class only wires and applies them.
    [RequireComponent(typeof(UIDocument))]
    public sealed class SearchUIHost : MonoBehaviour
    {
        [Tooltip("The wall whose POIs this UI searches")]
        [SerializeField] private WallSession wallSession;

        [Tooltip("SearchUI.uss: every layout and colour of the search UI")]
        [SerializeField] private StyleSheet styleSheet;

        private UIDocument _document;
        private VisualElement _root;
        private VisualElement _top;
        private bool _topCovered;
        private bool _subscribed;

        public SearchOverlayView SearchBar { get; private set; }
        public FilterTrayView Tray { get; private set; }
        public ViewModeControl ViewModes { get; private set; }
        public ResultsListView List { get; private set; }
        public MinimapView Minimap { get; private set; }

        // The last computed result set (what every surface shows)
        public ResultSetState State { get; private set; } = new();
        public string Query { get; private set; } = "";
        public SearchPanels Panels { get; private set; }
        public bool MinimapToggledOpen { get; private set; }
        public VoiceSearchController Voice { get; private set; }
        public static System.Action VoiceElsewhere { get; set; }
        public VisualElement TopTrailing { get; private set; }
        private VisualElement _row;
        private System.Action _unrow;

        // The UI's root element (null before it is built), for tests and screenshots
        public VisualElement Root => _root;

        // Wire to a wall (scene setup, tests)
        public void Bind(WallSession session, StyleSheet sheet = null)
        {
            Unsubscribe();
            wallSession = session;
            if (sheet != null) styleSheet = sheet;
            if (isActiveAndEnabled) Subscribe();
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (_subscribed || wallSession == null) return;
            _subscribed = true;
            FindHost.Of(wallSession).SearchDataChanged += Rebuild;
            SelectionEventBus.OnMarkerSelected += OnSelectionChanged;
            SelectionEventBus.OnSelectionCleared += OnSelectionCleared;
            VisitorReset.Done += OnNewVisitor;
            // - the rows read each place's name in the visitor's language: a switch writes them again
            AppWords.Changed += OnWordsChanged;
            if (FindHost.Of(wallSession).SearchIndex != null) Rebuild();
            // - the search row bounds the wall's world from above (the wall panels, the names keep under it)
            _unrow = WorldLayer.Of(wallSession).Add(WorldRow.Top, () => ScreenFrame.RectOf(_row));
        }

        private void Unsubscribe()
        {
            if (!_subscribed) return;
            _subscribed = false;
            if (wallSession != null) FindHost.Of(wallSession).SearchDataChanged -= Rebuild;
            _unrow?.Invoke();
            _unrow = null;
            SelectionEventBus.OnMarkerSelected -= OnSelectionChanged;
            SelectionEventBus.OnSelectionCleared -= OnSelectionCleared;
            VisitorReset.Done -= OnNewVisitor;
            AppWords.Changed -= OnWordsChanged;
            List?.Dispose();
            Minimap?.Dispose();
            Voice?.Dispose();
            _root?.RemoveFromHierarchy();
            _root = null;
            _top = null;
            _row = null;
            TopTrailing = null;
            SearchBar = null;
        }

        // Search a query as if the visitor typed it (suggestions, voice, the Editor's "Try a query")
        public void SetQuery(string query)
        {
            if (SearchBar == null) return;
            SearchBar.SetQuery(query);
        }

        // Rebuild every view for the wall's current searchable data and settings
        public void Rebuild()
        {
            if (wallSession == null) return;
            BuildOnce();
            var settings = wallSession.SelectFilterSearch ?? new SelectFilterSearchSettings();
            SearchBar.Root.style.display = settings.enabled ? DisplayStyle.Flex : DisplayStyle.None;
            if (!settings.enabled)
            {
                Tray.SetOpen(false);
                List.SetShown(false);
                Minimap.SetShown(false);
                return;
            }

            var config = FindHost.Of(wallSession).SearchConfig;
            Tray.Rebuild(FilterTrayView.BuildOptions(config, settings.filter));
            Minimap.Rebuild(MarkerPoints(), settings.minimap, wallSession.WallIconLibrary, wallSession.MarkerStyle);
            ViewModes.Configure(settings.results, settings.minimap.enabled);

            Voice?.Dispose();
            Voice = settings.voice.enabled
                ? new VoiceSearchController(TranscriberFactory.Create(Application.isEditor), SetQuery)
                : null;
            var indicator = new VoiceActivityIndicatorView(settings.voice.indicator_style);
            if (Voice != null) Voice.StateChanged += s => SearchBar.ShowVoiceState(indicator, s);
            SearchBar.Configure(settings.search, Voice != null && Voice.IsAvailable || VoiceElsewhere != null);

            _recent = new RecentSearchesManager(settings.results.recent_count);
            var suggestions = new SuggestedSearchesManager { Source = SuggestedSearchesManager.ParseSource(settings.results.suggestion_source) };
            SearchBar.SetSuggestions(settings.results.suggestions_enabled
                ? suggestions.BuildSuggestions(config, _recent)
                : new List<string>());

            Refresh();
        }

        private RecentSearchesManager _recent;

        private void BuildOnce()
        {
            if (_root != null) return;
            _document = GetComponent<UIDocument>();
            _root = new VisualElement { name = "search-ui", pickingMode = PickingMode.Ignore };
            _root.AddToClassList("search-ui");
            if (styleSheet != null) _root.styleSheets.Add(styleSheet);

            var top = _top = new VisualElement { name = "search-top", pickingMode = PickingMode.Ignore };
            top.AddToClassList("search-top");
            var bottom = new VisualElement { name = "search-bottom", pickingMode = PickingMode.Ignore };
            bottom.AddToClassList("search-bottom");

            // - draw order = child order: the map under the bottom panels,
            //   the top bar (and its filter tray) over everything
            Minimap = new MinimapView(_root);
            _root.Add(bottom);
            _root.Add(top);

            var row = _row = new VisualElement { name = "search-row", pickingMode = PickingMode.Ignore };
            row.AddToClassList("search-row");
            top.Add(row);
            SearchBar = new SearchOverlayView(row);
            TopTrailing = new VisualElement { name = "search-trailing", pickingMode = PickingMode.Ignore };
            TopTrailing.AddToClassList("search-trailing");
            row.Add(TopTrailing);
            ViewModes = new ViewModeControl(top);
            Tray = new FilterTrayView(top);
            // - the results under the field and its view switch, in the top column (drawn over the wall and the bar's pills)
            List = new ResultsListView(top);

            SearchBar.QueryChanged += q => { Query = q; Refresh(); };
            SearchBar.Submitted += q => { _recent?.Add(q); LogTextSearch(q); };
            SearchBar.FiltersPressed += () => Tray.SetOpen(!Tray.IsOpen);
            SearchBar.MicPressed += () => { if (Voice != null && Voice.IsAvailable) Voice.StartVoiceSearch(); else VoiceElsewhere?.Invoke(); };
            Tray.Changed += () => { AppMetrics.Log("search", "use", "filter"); Refresh(); };
            ViewModes.Changed += _ => ApplyPanels();

            ThemeController.Apply(_document.rootVisualElement);
            _document.rootVisualElement.Add(_root);
            _root.RegisterCallback<GeometryChangedEvent>(_ => SafeAreaHelper.ApplyAsOffsets(_root));
        }

        private void OnWordsChanged()
        {
            if (wallSession != null && FindHost.Of(wallSession).SearchIndex != null) Refresh();
        }


        public void ToggleMinimap()
        {
            MinimapToggledOpen = !MinimapToggledOpen;
            ApplyPanels();
        }

        // Recompute the one result set and push it to every surface
        public void Refresh()
        {
            if (_root == null || wallSession == null) return;
            var settings = wallSession.SelectFilterSearch ?? new SelectFilterSearchSettings();
            State = ResultSetCoordinator.Compute(FindHost.Of(wallSession).SearchIndex, FindHost.Of(wallSession).SearchPois, Query, Tray.Selection, settings);

            wallSession.SelectionHighlight?.SetResultSet(State.Active ? State.Ids : null);
            Minimap.SetVisibleIds(State.Active ? State.Ids : null);
            SearchBar.SetFilterCount(Tray.Selection.Count);

            var rows = new List<ResultsListView.Row>();
            foreach (var r in State.Results)
                rows.Add(new ResultsListView.Row { PoiId = r.PoiId, Name = PlaceText.Name(r.Poi), Subtitle = PoiSubtitle.Of(r.Poi, FindHost.Of(wallSession).SearchConfig) });
            string relaxText = null;
            System.Action relaxAction = null;
            if (State.Relax.HasValue)
            {
                var s = State.Relax.Value;
                relaxText = ResultSetCoordinator.RelaxText(s, FilterTrayView.BuildOptions(FindHost.Of(wallSession).SearchConfig, settings.filter));
                relaxAction = () => Tray.SetFacet(s.Group, s.Key, false);
            }
            List.ShowRows(rows, State.EmptyMessage, relaxText, relaxAction);
            ApplyPanels();
        }

        // Something covers the top of the screen (the POI Detail Card at its full stop): the bar, the filter tray and the
        // view switch step aside until it moves away. The search keeps its query and filters meanwhile.
        public void SetTopCoveredByCard(bool covered)
        {
            if (_topCovered == covered) return;
            _topCovered = covered;
            ApplyPanels();
        }

        // The top row's right edge this far in from the screen's (pt; 0 = its own margin): the room a landscape's rail or a tablet's side
        // card takes at the right (LY-05, LY-18); the row centres in what is left
        public void SetRightInset(float right)
        {
            if (_top == null) return;
            var value = right > 0f && !float.IsNaN(right) ? new StyleLength(right) : new StyleLength(StyleKeyword.Null);
            if (_top.style.right != value) _top.style.right = value;
        }

        // Whether the top (bar, tray, view switch) is on screen now
        public bool TopShown => _top != null && _top.resolvedStyle.display != DisplayStyle.None;

        private void ApplyPanels()
        {
            if (_root == null) return;
            var minimap = wallSession.SelectFilterSearch?.minimap ?? new MinimapSettings();
            Panels = SearchPanelsRule.Resolve(State.Active, ViewModes.Mode, SelectionEventBus.CurrentPoiId != null,
                minimap.enabled, minimap.visibility == SelectFilterSearchOptions.VisibilityAlways, MinimapToggledOpen, _topCovered);
            _top.style.display = Panels.Top ? DisplayStyle.Flex : DisplayStyle.None;
            ViewModes.SetShown(Panels.ViewModes);
            List.SetShown(Panels.List);
            Minimap.SetShown(Panels.Minimap);
        }

        private void OnSelectionChanged(string poiId)
        {
            // - picking a result while searching is the moment a query proved useful: remember it
            if (!string.IsNullOrEmpty(Query))
            {
                _recent?.Add(Query);
                LogTextSearch(Query);
            }
            ApplyPanels();
        }

        // The study's `search use` for a text search: once per query (compared here, never written)
        private void LogTextSearch(string query)
        {
            if (!StudyEventRule.SearchTextDue(query, _loggedQuery)) return;
            _loggedQuery = query;
            AppMetrics.Log("search", "use", "text");
        }
        private string _loggedQuery;

        // New visitor: the recent searches and the last view are read again from the visitor's store (now empty)
        private void OnNewVisitor()
        {
            _loggedQuery = null;
            if (wallSession != null && FindHost.Of(wallSession).SearchIndex != null) Rebuild();
        }

        private void OnSelectionCleared() => ApplyPanels();

        // Every running marker's POI and where the marker really stands (its true place, before any
        // displacement nudge): the minimap draws what is on the wall, a demo's stage included
        private List<(POIData, Vector3)> MarkerPoints()
        {
            var points = new List<(POIData, Vector3)>();
            foreach (var marker in wallSession.SpawnedMarkers)
            {
                var poi = marker != null ? marker.GetComponentInParent<POIAnchor>()?.Data : null;
                if (poi != null) points.Add((poi, marker.UndisplacedWorldPosition));
            }
            return points;
        }
    }
}
