using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The page scroller: vertical, no bars, its content at least the page's height.
    // The App tab's page scroller (U-CL K4): a vertical ScrollView with its bars hidden (a finger scrolls it). FillPage: the content is
    // at least as tall as the view, so its words can sit centred while they fit and scroll when they do not (off on a panel as tall as
    // its content: the floor would only ever grow it). Centre: the content sits in the middle of the view (Page.uss).
    [UxmlElement]
    public partial class TsScroll : ScrollView
    {
        public const string Block = "ts-scroll";
        public const string CentreClass = Block + "--centre";

        private bool _fill;

        public TsScroll() : base(ScrollViewMode.Vertical)
        {
            AddToClassList(Block);
            verticalScrollerVisibility = ScrollerVisibility.Hidden;
            horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            contentViewport.RegisterCallback<GeometryChangedEvent>(e => Floor(e.newRect.height));
        }

        [UxmlAttribute] public bool FillPage { get => _fill; set { _fill = value; Floor(contentViewport.layout.height); } }

        [UxmlAttribute] public bool Centre { get => ClassListContains(CentreClass); set => EnableInClassList(CentreClass, value); }

        private void Floor(float height)
        {
            if (!_fill) contentContainer.style.minHeight = StyleKeyword.Null;
            else if (!float.IsNaN(height)) contentContainer.style.minHeight = height;
        }
    }
}
