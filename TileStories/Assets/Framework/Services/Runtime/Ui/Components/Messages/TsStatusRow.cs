// The status row: a state told on its own glass row.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public class TsStatusRow : VisualElement
    {
        public const string Block = "ts-statusrow";

        public TsStatusRow(string icon, string status, string eyebrow, string title, Action closed = null)
        {
            AddToClassList(Block);
            Disc = new TsIconButton(icon, "glass", "m") { name = "statusrow-disc", Status = status };
            Disc.AddToClassList(Block + "__disc");
            Add(Disc);
            var words = new VisualElement { name = "statusrow-words", pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            Eyebrow = new TsText(eyebrow, "key") { name = "statusrow-eyebrow", Weight = "bold" };
            Eyebrow.AddToClassList(Block + "__eyebrow");
            words.Add(Eyebrow);
            Title = new TsText(title, "label") { name = "statusrow-title" };
            Title.AddToClassList(Block + "__title");
            words.Add(Title);
            Add(words);
            Close = new TsIconButton(TsIcons.Close, "glass", "s", () => closed?.Invoke()) { name = "statusrow-close" };
            Close.AddToClassList(Block + "__close");
            Add(Close);
        }

        public TsIconButton Disc { get; }
        public TsText Eyebrow { get; }
        public TsText Title { get; }
        public TsIconButton Close { get; }
    }
}
