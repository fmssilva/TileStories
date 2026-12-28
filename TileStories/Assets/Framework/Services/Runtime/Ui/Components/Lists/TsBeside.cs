// The Beside: a mark (ring, number, sample, bar) beside its body.
// The mark keeps its size, the body takes the rest. Centred: the mark level with the body's middle, else at its top.
// Rail: a line under the mark down to the body's end; Level: the body's first line as tall as the mark, centred on it.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsBeside : VisualElement
    {
        public const string Block = "ts-beside";
        public const string MarkBoxClass = Block + "__mark-box", MarkClass = Block + "__mark", RailClass = Block + "__rail";
        public const string BodyClass = Block + "__body", CentredClass = Block + "--centred", LeadClass = Block + "__lead";

        private readonly VisualElement _markBox = new() { name = "mark-box", pickingMode = PickingMode.Ignore };
        private readonly TsDivider _rail = new(TsDivider.Track, true) { name = "rail", pickingMode = PickingMode.Ignore };
        private VisualElement _mark, _lead;
        private bool _level;

        public TsBeside() : this(null) { }

        public TsBeside(VisualElement mark, bool centred = false)
        {
            AddToClassList(Block);
            _markBox.AddToClassList(MarkBoxClass);
            _rail.AddToClassList(RailClass);
            Body = new VisualElement { name = "body" };
            Body.AddToClassList(BodyClass);
            hierarchy.Add(_markBox);
            hierarchy.Add(Body);
            _markBox.RegisterCallback<GeometryChangedEvent>(_ => FitLevel());
            Body.RegisterCallback<GeometryChangedEvent>(_ => FitLevel());
            Mark = mark;
            Centred = centred;
            Rail = false;
        }

        public VisualElement Body { get; }

        public override VisualElement contentContainer => Body;

        public VisualElement Mark
        {
            get => _mark;
            set
            {
                _mark?.RemoveFromHierarchy();
                _mark = value;
                if (value == null) return;
                value.AddToClassList(MarkClass);
                _markBox.Insert(0, value);
            }
        }

        [UxmlAttribute] public bool Centred { get => ClassListContains(CentredClass); set => EnableInClassList(CentredClass, value); }

        [UxmlAttribute] public bool Level { get => _level; set { _level = value; FitLevel(); } }

        private void FitLevel()
        {
            var first = _level && Body.childCount > 0 ? Body[0] : null;
            if (_lead != null && _lead != first)
            {
                _lead.RemoveFromClassList(LeadClass);
                _lead.style.minHeight = StyleKeyword.Null;
            }
            _lead = first;
            if (first == null) return;
            first.AddToClassList(LeadClass);
            float side = _mark != null ? _mark.layout.height : 0f;
            first.style.minHeight = side > 0f ? new StyleLength(side) : new StyleLength(StyleKeyword.Null);
        }

        [UxmlAttribute]
        public bool Rail
        {
            get => _rail.parent != null;
            set { if (value) _markBox.Add(_rail); else _rail.RemoveFromHierarchy(); }
        }
    }
}
