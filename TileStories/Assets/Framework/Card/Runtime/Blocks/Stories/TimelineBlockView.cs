using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The timeline block: dated events in the authored order, drawn by TsTimeline (MD-06).
    // The timeline block (_3.1 Tier 1 group B; MD-06: a client of the App tab's TsTimeline, its events look): dated events in the
    // authored order, each a dot on one line, its date, title and optional text (a CardTextView in the event's Body). vertical: down the
    // card; horizontal: side by side in the element's Track, the visitor swipes (a phone card is too narrow for more than two events), the
    // events sized by CardTrackFit. Highlight Now adds a last, highlighted "Now" point (CardStrings). A row with no date or title is left
    // out (ItemIsComplete).
    public sealed class TimelineBlockView : IBlockView
    {
        public sealed class Event
        {
            public VisualElement Box;
            public VisualElement Dot;
            public VisualElement Rail;
            public Label Date;
            public Label Title;
            public CardTextView Text;
            public bool IsNow;
        }

        public VisualElement Root => Timeline;
        public TsTimeline Timeline { get; }
        // The horizontal look's swipe track (the vertical look lays the events straight into Root)
        public ScrollView Track => Timeline.Track;
        public IReadOnlyList<Event> Events => _shown;

        private readonly List<Event> _shown = new();
        private readonly List<CardTextView> _texts = new();
        private string _variantClass;
        private bool _horizontal;
        // Peek Next Card (card_settings.container.peek_next_card), read at bind: a live edit rebinds the card
        private bool _peekNext = true;
        private readonly List<VisualElement> _cells = new();

        public TimelineBlockView()
        {
            Timeline = new TsTimeline(TsTimeline.Events) { name = "card-timeline" };
            Timeline.AddToClassList("card-block");
            Timeline.AddToClassList("card-timeline");
            Track.name = "card-timeline-track";
            BlockFrame.Bleed(Track);
            // - the strip only has a width once the card lays it out (and a new one when the sheet changes): fit the events then
            Track.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => FitEvents());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-timeline--" + context.Variant;
            Root.AddToClassList(_variantClass);
            bool horizontal = context.Variant == BuiltInBlocks.TimelineHorizontal;
            _horizontal = horizontal;
            Timeline.Direction = horizontal ? TsTimeline.Horizontal : TsTimeline.Vertical;
            _peekNext = context.Settings?.container?.peek_next_card ?? true;

            var read = new BlockFieldReader(instance, context.At);
            var rowFields = BuiltInBlocks.Timeline.Field(BuiltInBlocks.TimelineItemsField).ItemFields;
            foreach (var item in read.Items(BuiltInBlocks.TimelineItemsField))
            {
                if (!BlockFieldReader.ItemIsComplete(item, rowFields)) continue;
                var paragraphs = GlossaryMarkup.Paragraphs(read.ItemText(item, BuiltInBlocks.TimelineTextField));
                Show(read.ItemText(item, BuiltInBlocks.TimelineDateField), read.ItemText(item, BuiltInBlocks.TimelineTitleField), paragraphs, context.Glossary, isNow: false);
            }
            if (read.Flag(BuiltInBlocks.TimelineHighlightNowField) && _shown.Count > 0)
                Show(context.Strings?.Get(CardStrings.Keys.TimelineNow) ?? "", "", System.Array.Empty<string>(), context.Glossary, isNow: true);
            FitEvents();
        }

        // Size the events for the swipe strip (CardTrackFit): whole events only, or -- with Peek Next Card -- whole events and a slice of the
        // next at rest; the swipe always ends on a whole last event. The narrowest an event may be is its USS min-width (the cell token).
        private void FitEvents()
        {
            if (!_horizontal) return;
            _cells.Clear();
            foreach (var e in _shown) _cells.Add(e.Box);
            CardTrackFit.Apply(Track, _cells, _peekNext);
        }

        public void Unbind()
        {
            foreach (var text in _texts)
            {
                text.Clear();
                text.Root.RemoveFromHierarchy();
            }
            Timeline.ClearEvents();
            _shown.Clear();
            _horizontal = false;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private void Show(string date, string title, IReadOnlyList<string> paragraphs, CardGlossary glossary, bool isNow)
        {
            var e = Timeline.AddEvent(date, title, isNow);
            if (_texts.Count <= _shown.Count) _texts.Add(new CardTextView("card-timeline__paragraph"));
            var text = _texts[_shown.Count];
            text.Bind(paragraphs, glossary);
            text.Root.style.display = paragraphs.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            e.Body.Add(text.Root);
            _shown.Add(new Event { Box = e.Box, Dot = e.Dot, Rail = e.Rail, Date = e.Date, Title = e.Title, Text = text, IsNow = isNow });
        }
    }
}
