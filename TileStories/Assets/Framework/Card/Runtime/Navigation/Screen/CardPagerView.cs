// The pages layout: a sideways drag slides and turns pages.
// A vertical drag never turns a page and a sideways one never scrolls it: SwipeGrab judges once.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardPagerView
    {
        public const string SwipeKey = "pages";
        public const string PagedClass = "poi-card--paged";
        public const string TeaserClass = "card-pager__peek--teaser";

        public VisualElement Peek => _next.Root;
        public System.Collections.Generic.IReadOnlyList<CompactRowView> NextRows => _next.Rows.Shown;
        public VisualElement PeekBack => _back.Root;
        public Label PeekWords => _next.Words;
        public bool IsOn { get; private set; }
        public float Offset { get; private set; }
        public float PageWidth { get; private set; }
        public bool Turning => _settle != null;

        private readonly VisualElement _sheetRoot;
        private readonly ScrollView _scroll;
        private readonly CardLayoutView _layout;
        private readonly NavController _nav;
        private readonly SwipeGrab _grab;
        private readonly Cue _next;
        private readonly Cue _back;
        private CardNavModel _model;
        private CardStrings _strings;
        private EffectHandle _settle;

        private sealed class Cue
        {
            public readonly VisualElement Root;
            public readonly VisualElement Icon;
            public readonly Label Words;
            public readonly NavTint Tint;
            public readonly ElementPool<CompactRowView> Rows;
            public int Section = -1;
            private readonly VisualElement _list;

            public Cue(string name, string sideClass)
            {
                // - the cue is the kit's Panel as it is (its default glass, U-KIT-ONE-LOOK-CLIENTS), its words the kit's Text
                Root = new TsPanel { name = name, pickingMode = PickingMode.Ignore };
                Root.AddToClassList("card-pager__peek");
                Root.AddToClassList(sideClass);
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.AddToClassList("card-pager__peek-row");
                Icon = CardIconKeys.Slot();
                Icon.pickingMode = PickingMode.Ignore;
                Icon.AddToClassList("card-pager__peek-icon");
                Words = new TsText { pickingMode = PickingMode.Ignore };
                Words.AddToClassList("card-pager__peek-words");
                row.Add(Icon);
                row.Add(Words);
                Root.Add(row);
                _list = new VisualElement { pickingMode = PickingMode.Ignore };
                _list.AddToClassList("card-pager__peek-list");
                Root.Add(_list);
                Tint = new NavTint(Root);
                Rows = new ElementPool<CompactRowView>(_ => NewLine(), line => line.Root.RemoveFromHierarchy());
            }

            private CompactRowView NewLine()
            {
                var line = new CompactRowView();
                line.Root.pickingMode = PickingMode.Ignore;
                line.Toggle.pickingMode = PickingMode.Ignore;
                line.Root.AddToClassList("card-pager__peek-line");
                return line;
            }

            public void ShowRows(System.Collections.Generic.IReadOnlyList<string> targets, System.Func<string, CompactRowRule.Row> rowOf, CardStrings strings)
            {
                ClearRows();
                Root.AddToClassList(TeaserClass);
                foreach (string target in targets)
                {
                    var line = Rows.Take();
                    _list.Add(line.Root);
                    line.Show(rowOf(target), strings, offersFullView: false);
                }
            }

            public void ClearRows()
            {
                Rows.ReleaseAll();
                Root.RemoveFromClassList(TeaserClass);
            }
        }

        public CardPagerView(VisualElement sheetRoot, ScrollView scroll, CardLayoutView layout, NavController nav)
        {
            _sheetRoot = sheetRoot;
            _scroll = scroll;
            _layout = layout;
            _nav = nav;
            _next = new Cue("card-pager-peek", "card-pager__peek--next");
            _back = new Cue("card-pager-peek-back", "card-pager__peek--back");
            var parent = scroll.parent;
            parent.Add(_back.Root);
            parent.Add(_next.Root);
            scroll.RegisterCallback<GeometryChangedEvent>(_ => Place());
            scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => Place());
            scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Place());
            _grab = new SwipeGrab(scroll.contentViewport, travel => IsOn && SwipeGrabRule.ClaimsPointer(travel), leavesToParts: true);
            _grab.Claimed += _ =>
            {
                StopSettling();
                ShowTeasers();
            };
            _grab.Moved += travel => DragTo(travel.x);
            _grab.Released += Release;
            _grab.Cancelled += () => SettleTo(0f, -1);
            _nav.CurrentChanged += _ => ShowCues();
            Apply(false);
        }

        public void Bind(CardNavModel model, BlockBindContext context)
        {
            _model = model;
            _strings = context?.Strings;
            StopSettling();
            Offset = 0f;
            Apply(CardLayoutRule.TurnsPages(_layout.Effective));
        }

        public void Unbind()
        {
            StopSettling();
            _model = null;
            _strings = null;
            Offset = 0f;
            Apply(false);
        }

        private void Apply(bool on)
        {
            IsOn = on;
            _sheetRoot.EnableInClassList(PagedClass, on);
            if (!on) _scroll.style.translate = StyleKeyword.Null;
            ShowCues();
            Place();
        }

        private void ShowCues()
        {
            int page = _layout.ShownSection;
            int count = _model?.Sections.Count ?? 0;
            Fill(_next, IsOn && page >= 0 && page + 1 < count ? page + 1 : -1);
            Fill(_back, IsOn && page > 0 && page - 1 < count ? page - 1 : -1);
            Place();
        }

        private void ShowTeasers()
        {
            foreach (var cue in new[] { _next, _back })
                if (cue.Section >= 0 && cue.Section < (_model?.Sections.Count ?? 0)) cue.ShowRows(_model.Sections[cue.Section].Targets, _nav.RowOf, _strings);
        }

        private void ClearTeasers()
        {
            _next.ClearRows();
            _back.ClearRows();
        }

        private void Fill(Cue cue, int section)
        {
            cue.ClearRows();
            cue.Section = section;
            cue.Root.style.display = section >= 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (section < 0) return;
            var s = _model.Sections[section];
            string words = s.LabelKey != null && _strings != null ? _strings.Get(s.LabelKey) : "";
            cue.Words.text = string.IsNullOrEmpty(words) ? s.Key : words;
            CardIconKeys.Set(cue.Icon, s.IconKey);
            cue.Icon.style.display = s.IconKey != null ? DisplayStyle.Flex : DisplayStyle.None;
            cue.Tint.Clear();
            cue.Tint.Icon(cue.Icon, s.ColorToken);
        }

        private void Place()
        {
            var box = _scroll.layout;
            float width = _scroll.contentViewport.layout.width;
            if (float.IsNaN(width) || width <= 0f || float.IsNaN(box.width)) return;
            float peek = IsOn ? _scroll.contentContainer.resolvedStyle.paddingRight : 0f;
            PageWidth = width - (float.IsNaN(peek) ? 0f : peek);
            if (!IsOn) return;
            _scroll.style.translate = new Translate(Offset, 0f);
            foreach (var cue in new[] { _next, _back })
            {
                cue.Root.style.top = box.y;
                cue.Root.style.height = box.height;
                cue.Root.style.width = PageWidth;
            }
            _next.Root.style.left = box.x + PageWidth + Offset;
            _back.Root.style.left = box.x + Offset - PageWidth;
        }

        private void DragTo(float travelX)
        {
            int page = _layout.ShownSection;
            int count = _model?.Sections.Count ?? 0;
            Offset = SwipePageRule.DragOffset(travelX, page > 0, page >= 0 && page < count - 1);
            Place();
        }

        private void Release(Vector2 travel)
        {
            int page = _layout.ShownSection;
            int count = _model?.Sections.Count ?? 0;
            int landing = SwipePageRule.Landing(page, count, SwipePageRule.Direction(travel, PageWidth));
            if (landing < 0 || landing == page) SettleTo(0f, -1);
            else SettleTo(landing > page ? -PageWidth : PageWidth, landing);
        }

        private void SettleTo(float offset, int landing)
        {
            StopSettling();
            _settle = TsScroll.GlidePage(_scroll, Offset, offset, x =>
            {
                Offset = x;
                Place();
            }, () => Finish(landing));
        }

        private void Finish(int landing)
        {
            _settle = null;
            Offset = 0f;
            ClearTeasers();
            if (landing >= 0) _nav.JumpTo(landing, SwipeKey, landsAtOnce: true);
            Place();
        }

        private void StopSettling()
        {
            if (_settle != null && UiEffects.Driver.HandleOf(_scroll.contentViewport, EffectSlot.Motion) == _settle)
                UiEffects.Driver.Cancel(_scroll.contentViewport, EffectSlot.Motion);
            _settle = null;
        }
    }
}
