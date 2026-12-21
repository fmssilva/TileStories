// The Filters panel (KIT-U4A, D2; Media mockup panel): an eyebrow (caps, its lead rule; Titled off: none, as in the dock), then one inner box -- a head row (the client's segmented control and field
// button), a row of kinds, the body (the client's sub-row or time well), a foot (an order button, the count, the close chevron). The panel
// and its inner box wear their level-4 picks (--ts-cmp-filters-body, -inner); every part inside keeps its own level-3 pick. No domain rule.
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
            ComponentPicks.Wear(this, ComponentPicks.FiltersBody);
            Title = new TsText(title ?? "", "eyebrow") { name = "ts-filters-title", pickingMode = PickingMode.Ignore, Caps = true, LeadRule = true };
            Title.AddToClassList(Block + "__title");
            Add(Title);
            Inner = Part("inner");
            ComponentPicks.Wear(Inner, ComponentPicks.FiltersInner);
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
