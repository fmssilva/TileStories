// The sources block (family meta): where the card's content comes from.
// A TsList of TsListRows: each source's title, its author and licence on the row's line (an empty one takes no space).
// with_confidence: a TsBadge tag first: with the check when checked (Verified), plain when a draft, none while unset.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class SourcesBlockView : IBlockView
    {
        public sealed class Row
        {
            public TsListRow Box;
            public string Title = "";
            public string Author = "";
            public string Licence = "";
        }

        public const string MetaGap = "   ";

        public VisualElement Root { get; }
        public TsBadge Confidence { get; }
        public IReadOnlyList<Row> Rows => _rows;

        private readonly TsList _list = new();
        private readonly List<Row> _rows = new();

        public SourcesBlockView()
        {
            Root = new VisualElement { name = "card-sources" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-sources");
            Confidence = new TsBadge("") { name = "card-sources-confidence" };
            Root.Add(Confidence);
            Root.Add(_list);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            var read = new BlockFieldReader(instance, context.At);
            string status = read.Value(BuiltInBlocks.SourcesStatusField);
            bool verified = status == BuiltInBlocks.ContentVerified, draft = status == BuiltInBlocks.ContentDraft;
            bool chip = context.Variant == BuiltInBlocks.SourcesWithConfidence && (verified || draft);
            Confidence.Words = !chip ? "" : context.Strings?.Get(verified ? CardStrings.Keys.SourcesVerified : CardStrings.Keys.SourcesDraft) ?? "";
            Confidence.style.display = chip ? DisplayStyle.Flex : DisplayStyle.None;
            Confidence.Icon = verified ? TsIcons.Check : "";
            Confidence.Form = verified ? "strong" : "tag";
            foreach (var item in read.Items(BuiltInBlocks.SourcesItemsField))
            {
                string title = read.ItemText(item, BuiltInBlocks.SourcesTitleField);
                string author = read.ItemText(item, BuiltInBlocks.SourcesAuthorField);
                string licence = read.ItemText(item, BuiltInBlocks.SourcesLicenceField);
                if (title.Length == 0 && author.Length == 0 && licence.Length == 0) continue;
                string line = author.Length > 0 && licence.Length > 0 ? author + MetaGap + licence : author + licence;
                var box = new TsListRow(title, line) { focusable = false, pickingMode = PickingMode.Ignore };
                box.AddToClassList("card-sources__row");
                _list.Add(box);
                _rows.Add(new Row { Box = box, Title = title, Author = author, Licence = licence });
            }
        }

        public void Unbind()
        {
            foreach (var row in _rows) row.Box.RemoveFromHierarchy();
            _rows.Clear();
        }
    }
}
