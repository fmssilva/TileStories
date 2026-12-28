// One picture of a media element in a clipped frame.
// A CardImage rectangle or arch following its picture's proportion; a moving picture overhangs its frame so no edge shows.
// MediaCaption: the words under a media item, caption (TsText body s) then credit (TsText small), each hidden when empty.
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class MediaFrame
    {
        public const string RootClass = "ts-el-media__frame";
        public const string ArchClass = "ts-el-media__frame--arch";

        public CardImage Image { get; }
        public VisualElement Root => Image.Root;
        public VisualElement Picture => Image.Picture;
        public float Aspect { get; private set; } = ElementMediaRule.FallbackAspect;
        public bool IsArch { get; private set; }

        public MediaFrame()
        {
            Image = new CardImage(RootClass);
            Root.RegisterCallback<GeometryChangedEvent>(_ => ShapeTop());
        }

        public bool Show(IMediaSource media, string path, CardStrings strings, bool arch, float fixedAspect = float.NaN)
        {
            IsArch = arch;
            Root.EnableInClassList(ArchClass, arch);
            bool shown = Image.Show(media, path, strings);
            Aspect = float.IsNaN(fixedAspect) ? ElementMediaRule.FrameAspect(shown ? Image.Aspect : float.NaN) : fixedAspect;
            Root.style.aspectRatio = new StyleRatio(Aspect);
            ShapeTop();
            return shown;
        }

        public void Clear()
        {
            Image.Clear(null);
            IsArch = false;
            Root.RemoveFromClassList(ArchClass);
            Root.style.aspectRatio = StyleKeyword.Null;
            ShapeTop();
        }

        public static (string Caption, string Credit) WordsOf(ElementMedia item, ElementBindContext context) =>
            (item.Caption(context.At) ?? "", item.Credit ?? "");

        private void ShapeTop()
        {
            if (!IsArch)
            {
                Root.style.borderTopLeftRadius = StyleKeyword.Null;
                Root.style.borderTopRightRadius = StyleKeyword.Null;
                return;
            }
            float radius = ElementMediaRule.ArchRadius(Root.layout.width, Root.layout.height);
            Root.style.borderTopLeftRadius = radius;
            Root.style.borderTopRightRadius = radius;
        }
    }

    public sealed class MediaCaption
    {
        public VisualElement Root { get; }
        public TileStories.Services.TsText Caption { get; }
        public TileStories.Services.TsText Credit { get; }

        public MediaCaption()
        {
            Root = new VisualElement { pickingMode = PickingMode.Ignore };
            Root.AddToClassList("ts-el-media__words");
            Caption = new TileStories.Services.TsText("", "body") { name = "ts-el-media-caption", pickingMode = PickingMode.Ignore, Size = "s", Quiet = true };
            Caption.AddToClassList("ts-el-media__caption");
            Credit = new TileStories.Services.TsText("", "small") { name = "ts-el-media-credit", pickingMode = PickingMode.Ignore, Quiet = true };
            Credit.AddToClassList("ts-el-media__credit");
            Root.Add(Caption);
            Root.Add(Credit);
        }

        public void Show(string caption, string credit)
        {
            Caption.text = caption ?? "";
            Credit.text = credit ?? "";
            Caption.style.display = Caption.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Credit.style.display = Credit.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Root.style.display = Caption.text.Length + Credit.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
