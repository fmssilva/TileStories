// The card's chapters in the scroll: one glass sheet per family run.
// Each run (SectionSheetRule) is wrapped in a sheet tinted with its family's glass, laid over the one before, its opener then its
// blocks, with its living light under them (_3.3 P4.4c1, R11, R10.7); a bare run is a plain wrapper.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Data;

namespace TileStories.Card
{
    public sealed class SectionSheets
    {
        public const string SheetClass = "card-section";
        public const string BareClass = "card-section--bare";
        public const string OverClass = "card-section--over";
        public const string ContinuesClass = "card-section--continues";
        public const string ShadowClass = "card-section__shadow";
        public const string EdgeClass = "card-section__edge";
        public const string LightClass = "card-section__light";
        public const string OpenClass = "card-section--open";
        public const string FirstOpenClass = "card-section--open-first";
        public const string FollowsClass = "card-block-slot--follows";

        public sealed class Sheet
        {
            public VisualElement Root;
            public VisualElement Shadow;
            public VisualElement Light;
            public SectionOpenerView Opener;
            public NavTint Tint;
            public SectionSheetRule.Run Run;
            public FamilyDefinition Family;
            public readonly List<VisualElement> Slots = new();
            public readonly List<int> Minutes = new();
            public readonly List<bool> Own = new();
            public SectionSheetRule.Look Look;
            public OpenSectionView Open;
            public int GroupIndex = -1;
            public NavBarRule.Item Group;
            public string Shown = "";
        }

        private readonly VisualElement _content;
        private readonly BlockRegistry _registry;
        private readonly TsLight _light;
        private readonly Stack<Sheet> _pool = new();
        private readonly List<Sheet> _sheets = new();
        private System.Func<string, string> _words;
        private readonly List<bool> _shown = new();
        private readonly List<bool> _owned = new();
        private readonly List<SectionSheetRule.Run> _runs = new();
        private BlockBindContext _context;
        private List<NavBarRule.Item> _groups = new();
        private List<CardNavBarItem> _groupRows = new();
        private string _dividerImagePath;
        private Texture2D _dividerImage;
        private const string GroupKeyPrefix = "group:";

        public bool IsOpen { get; private set; }

        public SectionSheets(VisualElement content, BlockRegistry registry, TsLight light)
        {
            _content = content;
            _registry = registry;
            _light = light;
        }

        public IReadOnlyList<Sheet> All => _sheets;

        public bool OpenerWords { get; set; } = true;

        public void Build(IReadOnlyList<VisualElement> slots, IReadOnlyList<BlockStackBuilder.Entry> entries, BlockBindContext context)
        {
            Release();
            _context = context;
            _words = context.Strings != null ? context.Strings.Get : null;
            IsOpen = SectionStyleRule.IsOpen(context.Settings?.container);
            var nav = context.Settings?.navigation;
            _groups = NavBarRule.Items(nav, _registry);
            _groupRows = nav?.bar?.items != null && nav.bar.items.Count > 0 ? nav.bar.items : NavBarRule.DefaultRows(nav, _registry);
            var keys = new List<string>(entries.Count);
            foreach (var entry in entries) keys.Add(SectionKeyOf(entry.Family));
            _runs.Clear();
            _runs.AddRange(SectionSheetRule.Runs(keys, key => GroupAt(key) >= 0 || !_registry.TryGetFamily(key, out var f) || f.OpensSection));
            foreach (var run in _runs)
            {
                var sheet = Take();
                sheet.Run = run;
                sheet.GroupIndex = GroupAt(run.Family);
                sheet.Group = sheet.GroupIndex >= 0 ? _groups[sheet.GroupIndex] : default;
                sheet.Family = null;
                _registry.TryGetFamily(sheet.GroupIndex >= 0 ? FirstFamily(sheet.Group) : run.Family, out sheet.Family);
                sheet.Shown = "";
                sheet.Root.EnableInClassList(BareClass, run.Bare);
                sheet.Root.EnableInClassList(OpenClass, IsOpen && !run.Bare);
                if (!IsOpen || run.Bare)
                    sheet.Open.Edge.style.display = sheet.Open.Eyebrow.style.display = sheet.Open.Ground.style.display = StyleKeyword.Null;
                for (int i = run.Start; i < run.Start + run.Count; i++)
                {
                    sheet.Slots.Add(slots[i]);
                    sheet.Minutes.Add(ReadingTimeRule.Minutes(entries[i].Definition, entries[i].Instance, context.At));
                    sheet.Own.Add(SectionKeyOf(entries[i].Definition?.Family ?? entries[i].Family) == run.Family);
                    sheet.Root.Add(slots[i]);
                }
                sheet.Tint.Clear();
                if (!IsOpen && !run.Bare && sheet.Family != null) sheet.Tint.Fill(sheet.Root, SectionSheetRule.GlassOf(sheet.Family.ColorToken));
                string family = run.Bare || IsOpen ? null : sheet.Family?.ColorToken;
                _light.Glass(sheet.Light, family == null ? null : SectionSheetRule.LightOf(family), family == null ? null : SectionSheetRule.Light2Of(family), _sheets.Count);
                _content.Add(sheet.Root);
                _sheets.Add(sheet);
            }
            Refresh();
        }

        public void Refresh()
        {
            _shown.Clear();
            _owned.Clear();
            foreach (var sheet in _sheets) _shown.Add(CountShown(sheet) > 0);
            foreach (var sheet in _sheets) _owned.Add(HoldsItsOwn(sheet));
            var looks = SectionSheetRule.Looks(_runs, _shown, _owned);
            int position = 0;
            for (int i = 0; i < _sheets.Count; i++)
            {
                var sheet = _sheets[i];
                sheet.Look = looks[i];
                sheet.Root.style.display = looks[i].Shown ? DisplayStyle.Flex : DisplayStyle.None;
                sheet.Root.EnableInClassList(OverClass, !IsOpen && looks[i].Overlaps);
                sheet.Root.EnableInClassList(ContinuesClass, looks[i].Continues);
                if (IsOpen)
                {
                    if (!looks[i].Shown) continue;
                    ShowOpen(sheet, looks[i], looks[i].Opener ? position++ : -1);
                    continue;
                }
                sheet.Opener.Root.style.display = looks[i].Opener ? DisplayStyle.Flex : DisplayStyle.None;
                if (!looks[i].Opener || sheet.Family == null) continue;
                int minutes = 0;
                for (int s = 0; s < sheet.Slots.Count; s++)
                    if (IsShown(sheet.Slots[s])) minutes += sheet.Minutes[s];
                string name = sheet.Family.LabelKey != null && _words != null ? _words(sheet.Family.LabelKey) : sheet.Family.Key;
                sheet.Opener.Show(sheet.Family.IconKey, sheet.Family.ColorToken, OpenerWords ? name : "",
                    OpenerWords ? SectionSheetRule.Meta(CountShown(sheet), minutes, _words) : "");
            }
        }

        public void OnScrolled(float offset, float viewport, float footInset, bool laidOut)
        {
            float margin = viewport * 0.5f;
            float startLine = viewport - Mathf.Max(0f, footInset), endLine = LookKit.RevealRule.EndLine(viewport, RevealShape);
            foreach (var sheet in _sheets)
            {
                var r = sheet.Root.layout;
                if (IsOpen)
                {
                    sheet.Light.style.display = DisplayStyle.None;
                    var edge = sheet.Open.Edge;
                    if (laidOut && sheet.Root.style.display != DisplayStyle.None && edge.style.display != DisplayStyle.None
                        && !float.IsNaN(r.height) && r.height > 0f && !float.IsNaN(edge.layout.yMax))
                    {
                        float rest = r.yMin + edge.layout.yMax;
                        sheet.Open.Scrolled(LookKit.RevealRule.Progress(rest - offset, rest, startLine, endLine));
                    }
                    continue;
                }
                bool near = !float.IsNaN(r.height) && r.yMax > offset - margin && r.yMin < offset + viewport + margin;
                sheet.Light.style.display = near ? StyleKeyword.Null : DisplayStyle.None;
            }
        }

        private static readonly LookKit.RevealOptions RevealShape = new();

        private void ShowOpen(Sheet sheet, SectionSheetRule.Look look, int position)
        {
            sheet.Opener.Root.style.display = DisplayStyle.None;
            bool parts = look.Opener;
            sheet.Open.Edge.style.display = parts ? DisplayStyle.Flex : DisplayStyle.None;
            sheet.Open.Eyebrow.style.display = parts ? DisplayStyle.Flex : DisplayStyle.None;
            sheet.Open.Ground.style.display = parts ? DisplayStyle.Flex : DisplayStyle.None;
            sheet.Root.EnableInClassList(FirstOpenClass, position == 0);
            bool first = true;
            foreach (var slot in sheet.Slots)
            {
                bool shown = IsShown(slot);
                slot.EnableInClassList(FollowsClass, shown && !first);
                if (shown) first = false;
            }
            if (!parts) return;
            string groupStart = sheet.GroupIndex >= 0 ? RowOf(sheet.Group.Key)?.section_style ?? "" : "";
            var style = SectionStyleRule.Of(_context?.Settings?.sections, position, Mathf.Max(0, sheet.GroupIndex), groupStart);
            string colour = sheet.GroupIndex >= 0 ? sheet.Group.ColorToken : sheet.Family?.ColorToken;
            string name = sheet.GroupIndex >= 0 ? NavBarRule.Words(sheet.Group, _context?.Strings)
                : sheet.Family?.LabelKey != null && _words != null ? _words(sheet.Family.LabelKey) : sheet.Run.Family;
            string shownNow = string.Join("|", style.Start, style.Divider, style.DividerPattern, style.Colour, style.Intensity, style.Motion, style.TintDepth, style.Once,
                position, colour, name, OpenerWords);
            var labels = new List<VisualElement>();
            foreach (var slot in sheet.Slots)
            {
                var label = slot.Q(className: "card-block-heading");
                if (label != null) labels.Add(label);
                labels.AddRange(slot.Query(className: "card-fun__heading").ToList());
            }
            sheet.Open.InkLabels(labels);
            if (shownNow == sheet.Shown) return;
            sheet.Shown = shownNow;
            sheet.Open.Show(sheet.Run, style, position, colour, name, DividerImage(style), OpenerWords);
        }

        private Texture2D DividerImage(SectionStyleRule.Style style)
        {
            if (style.Divider != TsDivider.Tiles || style.DividerPattern != null) return null;
            string path = _context?.Settings?.sections?.divider_image;
            if (string.IsNullOrEmpty(path) || _context?.Media == null) return null;
            if (_dividerImagePath != path)
            {
                if (_dividerImagePath != null) _context.Media.Release(_dividerImagePath);
                _dividerImagePath = path;
                _dividerImage = _context.Media.Load<Texture2D>(path);
            }
            return _dividerImage;
        }

        private string SectionKeyOf(string family)
        {
            int at = NavBarRule.ItemOfFamily(_groups, family);
            return at >= 0 ? GroupKeyPrefix + _groups[at].Key : family;
        }

        private int GroupAt(string sectionKey)
        {
            if (sectionKey == null || !sectionKey.StartsWith(GroupKeyPrefix)) return -1;
            string key = sectionKey.Substring(GroupKeyPrefix.Length);
            for (int i = 0; i < _groups.Count; i++)
                if (_groups[i].Key == key) return i;
            return -1;
        }

        private CardNavBarItem RowOf(string key)
        {
            foreach (var row in _groupRows)
                if (row != null && row.key == key) return row;
            return null;
        }

        private static string FirstFamily(NavBarRule.Item item) => item.Families != null && item.Families.Count > 0 ? item.Families[0] : null;

        public Sheet SheetOf(VisualElement slot)
        {
            foreach (var sheet in _sheets)
                if (slot != null && slot.parent == sheet.Root) return sheet;
            return null;
        }

        public bool IsFirstShown(VisualElement slot)
        {
            var sheet = SheetOf(slot);
            if (sheet == null) return false;
            foreach (var s in sheet.Slots)
                if (IsShown(s)) return s == slot;
            return false;
        }

        public void Release()
        {
            foreach (var sheet in _sheets)
            {
                foreach (var slot in sheet.Slots)
                    if (slot.parent == sheet.Root) slot.RemoveFromHierarchy();
                foreach (var slot in sheet.Slots) slot.RemoveFromClassList(FollowsClass);
                sheet.Slots.Clear();
                sheet.Minutes.Clear();
                sheet.Own.Clear();
                sheet.Open.Stop();
                sheet.Root.RemoveFromHierarchy();
                _pool.Push(sheet);
            }
            _sheets.Clear();
            _runs.Clear();
            if (_dividerImagePath != null) _context?.Media?.Release(_dividerImagePath);
            _dividerImagePath = null;
            _dividerImage = null;
        }

        private static bool IsShown(VisualElement slot) => slot.style.display.value != DisplayStyle.None;

        private static bool HoldsItsOwn(Sheet sheet)
        {
            for (int i = 0; i < sheet.Slots.Count; i++)
                if (sheet.Own[i] && IsShown(sheet.Slots[i])) return true;
            return false;
        }

        private static int CountShown(Sheet sheet)
        {
            int shown = 0;
            foreach (var slot in sheet.Slots)
                if (IsShown(slot)) shown++;
            return shown;
        }

        private Sheet Take()
        {
            if (_pool.Count > 0) return _pool.Pop();
            var root = new VisualElement { name = "card-section" };
            root.AddToClassList(SheetClass);
            var shadow = new VisualElement { name = "card-section-shadow", pickingMode = PickingMode.Ignore };
            shadow.AddToClassList(ShadowClass);
            var light = new VisualElement { name = "card-section-light", pickingMode = PickingMode.Ignore };
            light.AddToClassList(LightClass);
            var edge = new VisualElement { name = "card-section-edge", pickingMode = PickingMode.Ignore };
            edge.AddToClassList(EdgeClass);
            var opener = new SectionOpenerView();
            var open = new OpenSectionView(root);
            root.Add(shadow);
            root.Add(light);
            root.Add(edge);
            root.Add(open.Ground);
            root.Add(open.Edge);
            root.Add(opener.Root);
            root.Add(open.Eyebrow);
            return new Sheet { Root = root, Shadow = shadow, Light = light, Opener = opener, Open = open, Tint = new NavTint(root) };
        }
    }
}
