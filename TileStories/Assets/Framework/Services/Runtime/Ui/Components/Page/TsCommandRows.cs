// The Command rows: an item's two floors of commands (AT-208, MD-475/476).
// Row 1 this item's (a sunk tier, also for one control: sized to it, or the full width with Fill), row 2 the ones every item has. KIT-U4A: no divider, --ts-commands-* sizes;
// U-MD-B1 a1: the body paints nothing, the item tier its level-4 pick (sunk); One (Full, md-23) is one glass capsule, its keys named by their words (U-MD11; the item page drops them all when they do not fit); World (U-WC2-4): row 1 only, under a piece in the world; Folded (U-WC2-8a): the rows fade (motion gate) to one TsChevron tab that unfolds them; LendTo (U-MD10): both rows' commands, gaps left, move into another's item row (a piece's World bar) until given back; FitTo: whole keys leave (DroppedClass) so the rest fits, never clipped (One: the item keys first, then the row's, its last key, the way out, stays).
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsCommandRows : VisualElement
    {
        public const string Block = "ts-commands";
        public const string EmptyItemClass = Block + "--empty-item";
        public const string Floors = "floors", Banded = "banded", One = "one", World = "world";
        public static readonly string[] Forms = { Floors, Banded, One, World };
        private string _form = Floors;

        public TsCommandRows()
        {
            AddToClassList(Block);
            Item = Floor("item");
            All = Floor("all");
            ButtonStates.Hook(this, Capsule);
            RegisterCallback<PointerDownEvent>(_ => Touched?.Invoke(), TrickleDown.TrickleDown);
            Form = Floors;
        }

        public VisualElement Item { get; }
        public VisualElement All { get; }
        public VisualElement ItemFloor => Item.parent;
        public VisualElement AllFloor => All.parent;

        [UxmlAttribute] public string Form { get => _form; set { _form = value == One || value == World ? value : Floors;
 TsParts.Modifier(this, Block, Forms, _form); Capsule(); _well?.Invoke(); } }

        private Action _well;

        private void Capsule()
        {
            if (_form == One) TsSurface.Wear(this, ComponentPicks.Of(this, ComponentPicks.PagePanel), "l"); else TsSurface.Bare(this);
            EnableInClassList(TsIconButton.NoIconLabelsClass, _form == One);
            EnableInClassList(TsIconButton.NamedLabelsClass, _form == One);
            this.Query<TsIconButton>().ForEach(b => b.Reword());
        }

        public const string FillClass = Block + "--fill";
        public const string KeyClass = Block + "__key", MainKeyClass = KeyClass + "--main", GrowClass = Block + "__grow", TimeClass = Block + "__time",
            TimeRowClass = Block + "__item--time", RulerClass = Block + "__ruler";
        [UxmlAttribute] public bool Fill { get => ClassListContains(FillClass); set => EnableInClassList(FillClass, value); }

        public const string FoldedClass = Block + "--folded", FoldToken = "--ts-duration-bar-fold";
        private TsChevron _tab;
        private IVisualElementScheduledItem _fading;

        public event Action Unfolded, Touched;

        public TsChevron Tab
        {
            get
            {
                if (_tab != null) return _tab;
                _tab = new TsChevron(TsChevron.Down, TsChevron.Primary, () => { Fold(false); Unfolded?.Invoke(); }) { name = "fold-tab" };
                _tab.AddToClassList(Block + "__tab");
                _tab.style.alignSelf = Align.Center;
                _tab.style.display = DisplayStyle.None;
                Add(_tab);
                return _tab;
            }
        }

        [UxmlAttribute] public bool Folded { get => ClassListContains(FoldedClass); set => Fold(value); }

        public bool Folding => _fading != null;

        public void Fold(bool folded, bool animate = false)
        {
            _fading?.Pause();
            _fading = null;
            float seconds = (float)KitTheme.Number(FoldToken);
            if (folded && animate && !Folded && seconds > 0f && panel != null && UiMotion.Plays(this, MotionRule.Transition))
            {
                float from = Time.realtimeSinceStartup;
                _fading = schedule.Execute(() =>
                {
                    float k = (Time.realtimeSinceStartup - from) / seconds;
                    if (k < 1f) { Rows(1f - k); return; }
                    _fading?.Pause();
                    _fading = null;
                    Apply(true);
                }).Every(0);
                return;
            }
            Apply(folded);
        }

        private void Apply(bool folded)
        {
            EnableInClassList(FoldedClass, folded);
            Rows(1f);
            var hide = folded ? new StyleEnum<DisplayStyle>(DisplayStyle.None) : new StyleEnum<DisplayStyle>(StyleKeyword.Null);
            ItemFloor.style.display = hide;
            AllFloor.style.display = hide;
            if (Progress != null) Progress.style.display = hide;
            if (folded || _tab != null) Tab.style.display = folded ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Rows(float alpha)
        {
            var a = alpha >= 1f ? new StyleFloat(StyleKeyword.Null) : new StyleFloat(alpha);
            ItemFloor.style.opacity = a;
            AllFloor.style.opacity = a;
        }

        public TsProgress Progress { get; private set; }

        public TsProgress ShowProgress(float value)
        {
            if (Progress == null)
            {
                Progress = new TsProgress("bar", value) { name = "progress" };
                Progress.AddToClassList(Block + "__progress");
                Insert(IndexOf(ItemFloor), Progress);
            }
            Progress.Value = value;
            return Progress;
        }

        // The doors for a client's own command parts (a key, the main key, a time row, the part that grows, the time words): the rows
        // place them; no client puts the rows' inner classes by hand.
        public static T Key<T>(T key, bool main = false) where T : VisualElement { key.AddToClassList(KeyClass); key.EnableInClassList(MainKeyClass, main); return key; }
        public static T TimeRow<T>(T row, bool on = true) where T : VisualElement { row.EnableInClassList(TimeRowClass, on); return row; }
        public static T Grow<T>(T part) where T : VisualElement { part.AddToClassList(GrowClass); return part; }
        public static T TimeWords<T>(T words) where T : VisualElement { words.AddToClassList(TimeClass); return words; }

        public T AddSlot<T>(T command) where T : VisualElement
        {
            command.AddToClassList(Block + "__slot");
            All.Add(command);
            return command;
        }

        public VisualElement AddGap()
        {
            var gap = new VisualElement { name = "slot-gap", pickingMode = PickingMode.Ignore };
            gap.AddToClassList(Block + "__gap");
            All.Add(gap);
            return gap;
        }

        public IDisposable LendTo(TsCommandRows other)
        {
            var moved = new System.Collections.Generic.List<(VisualElement Child, VisualElement Row, int At)>();
            if (other == null || other == this) return new Lent(moved);
            foreach (var row in new[] { Item, All })
            {
                var children = new System.Collections.Generic.List<VisualElement>(row.Children());
                for (int i = 0; i < children.Count; i++)
                {
                    if (children[i].ClassListContains(Block + "__gap")) continue;
                    moved.Add((children[i], row, i));
                    other.Item.Add(children[i]);
                }
            }
            other.Item.style.display = DisplayStyle.Flex;
            return new Lent(moved);
        }

        private sealed class Lent : IDisposable
        {
            private System.Collections.Generic.List<(VisualElement Child, VisualElement Row, int At)> _moved;

            public Lent(System.Collections.Generic.List<(VisualElement Child, VisualElement Row, int At)> moved) => _moved = moved;

            public void Dispose()
            {
                if (_moved == null) return;
                foreach (var (child, row, at) in _moved)
                {
                    child.RemoveFromClassList(DroppedClass);
                    row.Insert(Mathf.Min(at, row.childCount), child);
                }
                _moved = null;
            }
        }

        public const string DroppedClass = KeyClass + "--dropped";
        private readonly System.Collections.Generic.Dictionary<VisualElement, float> _widths = new();

        public int FitTo(float room, float gap)
        {
            var keys = new System.Collections.Generic.List<VisualElement>();
            bool one = _form == One;
            float need = one ? Sides(Item) + Sides(All) : gap;
            void Measure(VisualElement row)
            {
                foreach (var c in row.Children())
                {
                    if (c.style.display == DisplayStyle.None) continue;
                    if (!c.ClassListContains(DroppedClass) && !float.IsNaN(c.layout.width) && c.layout.width > 0f)
                        _widths[c] = c.layout.width + (one ? c.resolvedStyle.marginLeft + c.resolvedStyle.marginRight : gap);
                    if (!_widths.TryGetValue(c, out float w)) continue;
                    keys.Add(c);
                    need += w;
                }
            }
            Measure(Item);
            int items = keys.Count;
            if (one) Measure(All);
            int dropped = 0;
            for (int i = 0; i < keys.Count; i++)
            {
                var k = keys[i];
                bool keep = k.ClassListContains(MainKeyClass) || k is TsIconButton b && b.Strong || i == keys.Count - 1 && i >= items;
                bool drop = need > room && !keep;
                if (drop) { need -= _widths[k]; dropped++; }
                k.EnableInClassList(DroppedClass, drop);
            }
            return dropped;
        }

        private static float Sides(VisualElement row)
        {
            var st = row.resolvedStyle;
            return st.paddingLeft + st.paddingRight + st.borderLeftWidth + st.borderRightWidth + st.marginLeft + st.marginRight;
        }

        private static int Shown(VisualElement row)
        {
            int shown = 0;
            foreach (var child in row.Children())
                if (child.resolvedStyle.display == DisplayStyle.Flex) shown++;
            return shown;
        }

        private VisualElement Floor(string name)
        {
            var floor = new VisualElement { name = name + "-floor" };
            floor.AddToClassList(Block + "__floor");
            floor.AddToClassList(Block + "__floor--" + name);
            var row = new VisualElement { name = name };
            row.AddToClassList(Block + "__" + name);
            floor.Add(row);
            if (name == "item")
            {
                void Well()
                {
                    int shown = Shown(row);
                    floor.EnableInClassList(Block + "__floor--lone", shown == 1);
                    EnableInClassList(EmptyItemClass, shown == 0);
                    if (shown > 0 && _form != One) TsSurface.Wear(floor, ComponentPicks.Of(floor, ComponentPicks.CommandsItem), "m"); else TsSurface.Bare(floor);
                }
                _well = Well;
                ButtonStates.Hook(floor, Well);
                row.RegisterCallback<GeometryChangedEvent>(_ => Well());
            }
            Add(floor);
            return row;
        }
    }
}
