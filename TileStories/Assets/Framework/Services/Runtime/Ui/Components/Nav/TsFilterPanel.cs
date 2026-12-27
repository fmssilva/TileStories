// The Filters panel (KIT-U4A, D2): an eyebrow, then one inner box.
// The eyebrow: caps, its lead rule (Titled off: none, as in the dock). The box: a head row (the client's segmented control and field button), a row of
// kinds, the body (sub-row or time well), a foot (order, count, close). Panel and box wear level-4 picks (--ts-cmp-filters-body, -inner), none when Flat (on a dock's surface).
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsFilterPanel : VisualElement
    {
        public const string Block = "ts-filters";

        public TsText Title { get; }
        public VisualElement Inner { get; }
        public VisualElement Head { get; }
        public VisualElement Kinds { get; }
        public VisualElement Body { get; }
        public VisualElement Foot { get; }
        public TsText Count { get; }
        public TsChevron Close { get; }

        public TsFilterPanel(string title, Action onClose = null)
        {
            name = "ts-filters";
            AddToClassList(Block);
            ComponentPicks.Wear(this, ComponentPicks.FiltersBody, worn: () => !Flat);
            Title = new TsText(title ?? "", "eyebrow") { name = "ts-filters-title", pickingMode = PickingMode.Ignore, Caps = true, LeadRule = true };
            Title.AddToClassList(Block + "__title");
            Add(Title);
            Inner = Part("inner");
            ComponentPicks.Wear(Inner, ComponentPicks.FiltersInner, worn: () => !Flat);
            Add(Inner);
            Head = Part("head");
            Kinds = Part("kinds");
            Body = Part("body");
            Foot = Part("foot");
            Inner.Add(Head);
            Inner.Add(Kinds);
            Inner.Add(Body);
            Inner.Add(Foot);
            Count = new TsText("", "small") { name = "ts-filters-count", pickingMode = PickingMode.Ignore };
            Count.AddToClassList(Block + "__count");
            Close = new TsChevron(TsChevron.Up, TsChevron.Secondary, () => onClose?.Invoke()) { name = "ts-filters-close" };
            Close.AddToClassList(Block + "__close");
            Foot.Add(Count);
            Foot.Add(Close);
            Kinds.style.display = Head.style.display = DisplayStyle.None;
        }

        public bool Flat
        {
            get => ClassListContains(Block + "--flat");
            set
            {
                if (Flat == value) return;
                EnableInClassList(Block + "--flat", value);
                if (panel == null) return;
                foreach (var (part, token) in new[] { ((VisualElement)this, ComponentPicks.FiltersBody), (Inner, ComponentPicks.FiltersInner) })
                    if (value) TsSurface.Bare(part); else TsSurface.Wear(part, ComponentPicks.Of(part, token), "l", null);
            }
        }

        public bool Titled { get => !ClassListContains(Block + "--untitled"); set => EnableInClassList(Block + "--untitled", !value); }

        public void SetHead(params VisualElement[] parts)
        {
            Head.Clear();
            foreach (var part in parts) if (part != null) Head.Add(part);
            Head.style.display = Head.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void AddKind(VisualElement kind)
        {
            Kinds.Add(kind);
            Kinds.style.display = DisplayStyle.Flex;
        }

        public void SetBody(VisualElement body)
        {
            Body.Clear();
            if (body != null) Body.Add(body);
        }

        public void SetFoot(VisualElement order, string count)
        {
            foreach (var child in Foot.Query(className: Block + "__order").ToList()) child.RemoveFromHierarchy();
            if (order != null)
            {
                order.AddToClassList(Block + "__order");
                Foot.Insert(0, order);
            }
            Count.Words = count ?? "";
        }

        private VisualElement Part(string part)
        {
            var el = new VisualElement { name = "ts-filters-" + part };
            el.AddToClassList(Block + "__" + part);
            return el;
        }
    }
}
