using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The screen's one marked line over its style's Highlight (Playful: a brush stroke).
    [UxmlElement]
    public partial class TsMark : VisualElement
    {
        public const string Block = "ts-mark";

        public TsMark() : this("", "title") { }

        public TsMark(string words, string role = "title")
        {
            AddToClassList(Block);
            Add(TsParts.Frame());
            Text = new TsText(words, role);
            Text.AddToClassList(Block + "__words");
            Add(Text);
        }

        public TsText Text { get; }
    }
}
