using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The status row (V12d settings, AT-255, G-A D42): a state told on its own glass row -- the state's disc with its status badge, the
    // eyebrow (what it tells), the title (the state now) and the close disc. Messages.uss draws it from --ts-statusrow-*.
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
            Close = new TsIconButton("close", "glass", "s", () => closed?.Invoke()) { name = "statusrow-close" };
            Close.AddToClassList(Block + "__close");
            Add(Close);
        }

        public TsIconButton Disc { get; }
        public TsText Eyebrow { get; }
        public TsText Title { get; }
        public TsIconButton Close { get; }
    }
}
