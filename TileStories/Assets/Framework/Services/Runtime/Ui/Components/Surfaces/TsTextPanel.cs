using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The text panel (V12d item page, AT-255): a glass panel with its grab handle on its top edge, the eyebrow, the title and the body,
    // and the collapse chevron in its top right corner. The eyebrow and the title keep clear of the chevron, so a long title wraps
    // before it and never runs under it (G-A D24); Surfaces.uss draws it from --ts-textpanel-*.
    public class TsTextPanel : TsPanel
    {
        public new const string Block = "ts-textpanel";

        public TsTextPanel(string eyebrow, string title, string body) : base("glass")
        {
            AddToClassList(Block);
            Grabber = new TsGrabber { name = "textpanel-grabber" };
            Grabber.AddToClassList(Block + "__grabber");
            Add(Grabber);
            Eyebrow = Part(new TsText(eyebrow, "eyebrow") { name = "textpanel-eyebrow" }, "eyebrow");
            Title = Part(new TsText(title, "title") { name = "textpanel-title" }, "title");
            Body = Part(new TsText(body, "body") { name = "textpanel-body" }, "body");
            Chevron = new TsChevron(TsChevron.Down, TsChevron.Primary) { name = "textpanel-chevron" };
            Chevron.AddToClassList(Block + "__chevron");
            Add(Chevron);
        }

        public TsGrabber Grabber { get; }
        public TsText Eyebrow { get; }
        public TsText Title { get; }
        public TsText Body { get; }
        public TsChevron Chevron { get; }

        private TsText Part(TsText text, string part)
        {
            text.AddToClassList(Block + "__" + part);
            Add(text);
            return text;
        }
    }
}
