// The story_chapters block: a story told one chapter at a time.
// A TsProgress segment per chapter, «Chapter n of m»; the chapters sit in a TsPager (as tall as the tallest, so Previous /
// Next never move, _3.2 step 14); which shows is view state. An incomplete row is left out (ItemIsComplete).
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class StoryChaptersBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public TsProgress Progress { get; }
        public TsText Counter { get; }
        public Label Title => _pages.Shown[Index].Title;
        public CardTextView Body => _pages.Shown[Index].Body;
        public TsPager Chapters { get; }
        public VisualElement Track => Chapters.Track;
        public VisualElement Nav => Chapters.Nav;
        public TsButton Previous => Chapters.Previous;
        public TsButton Next => Chapters.Next;
        public IReadOnlyList<VisualElement> Segments => Progress.Query(className: TsProgress.Block + "__seg").ToList();
        public int Index => Chapters.Index;
        public int Count => _chapters.Count;

        private readonly List<(string Title, IReadOnlyList<string> Body)> _chapters = new();

        private sealed class ChapterPage
        {
            public readonly VisualElement Root = new();
            public readonly TsText Title = new("", "title");
            public readonly CardTextView Body = new("card-story__paragraph", TsText.Block, TsText.Block + "--body");

            public ChapterPage()
            {
                Root.Add(Title);
                Root.Add(Body.Root);
            }
        }

        private readonly ElementPool<ChapterPage> _pages = new(_ => new ChapterPage(), page =>
        {
            page.Body.Clear();
            page.Root.RemoveFromHierarchy();
        });
        private CardStrings _strings;
        private string _variantClass;

        public StoryChaptersBlockView()
        {
            Root = new VisualElement { name = "card-story" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-story");
            Progress = new TsProgress(1, 1);
            Counter = new TsText("", "caption") { Quiet = true };
            Chapters = new TsPager();
            Chapters.Turned += _ => Mark();
            Root.Add(Progress);
            Root.Add(Counter);
            Root.Add(Chapters);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-story--" + context.Variant;
            Root.AddToClassList(_variantClass);
            _strings = context.Strings;
            var read = new BlockFieldReader(instance, context.At);
            var rowFields = BuiltInBlocks.StoryChapters.Field(BuiltInBlocks.StoryChaptersItemsField).ItemFields;
            foreach (var item in read.Items(BuiltInBlocks.StoryChaptersItemsField))
                if (BlockFieldReader.ItemIsComplete(item, rowFields))
                    _chapters.Add((read.ItemText(item, BuiltInBlocks.StoryChaptersTitleField),
                        GlossaryMarkup.Paragraphs(read.ItemText(item, BuiltInBlocks.StoryChaptersBodyField))));
            foreach (var chapter in _chapters)
            {
                var page = _pages.Take();
                page.Title.Words = chapter.Title;
                page.Body.Bind(chapter.Body, context.Glossary);
                Chapters.Put(page.Root);
            }
            Previous.Words = _strings?.Get(CardStrings.Keys.StoryPrevious) ?? "";
            Next.Words = _strings?.Get(CardStrings.Keys.StoryNext) ?? "";
            Show(0);
        }

        public void Unbind()
        {
            _pages.ReleaseAll();
            Chapters.ClearPages();
            _chapters.Clear();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void Show(int index)
        {
            if (_chapters.Count == 0) return;
            Chapters.Show(index);
            Mark();
        }

        private void Mark()
        {
            string format = _strings?.Get(CardStrings.Keys.StoryChapterOf) ?? "";
            Counter.Words = string.Format(System.Globalization.CultureInfo.InvariantCulture, format, Index + 1, _chapters.Count);
            Progress.Steps(Index + 1, _chapters.Count);
        }
    }
}
