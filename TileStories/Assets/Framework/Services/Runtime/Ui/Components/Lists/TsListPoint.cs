// The List point: one reading-list line, its bullet or number, then words.
// Its list's Marker shows the bullet or the number; the words are TsText body (Size steps them); Ink names the bullet's colour token.
// The bullet is painted from Ink on every repaint and again on a mode switch, so a tone or family colour follows the look.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsListPoint : VisualElement
    {
        public const string Block = "ts-list-point";
        public const string DefaultInk = "--ts-ink";

        public VisualElement Bullet { get; } = new() { name = "bullet", pickingMode = PickingMode.Ignore };
        public TsText Number { get; } = new("", "body") { name = "number", pickingMode = PickingMode.Ignore, Weight = "bold" };
        public TsText Words { get; } = new("", "body") { name = "words", pickingMode = PickingMode.Ignore, enableRichText = true };

        private string _ink = DefaultInk;

        public TsListPoint()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Bullet.AddToClassList(Block + "__bullet");
            Number.AddToClassList(Block + "__number");
            Words.AddToClassList(Block + "__words");
            Add(Bullet);
            Add(Number);
            Add(Words);
            Bullet.generateVisualContent += PaintBullet;
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Repaint; ThemeController.ModeChanged += Repaint; });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Repaint);
        }

        public string Ink { get => _ink; set { _ink = string.IsNullOrEmpty(value) ? DefaultInk : value; Repaint(); } }

        public string Size { get => Words.Size; set { Words.Size = value; Number.Size = value; } }

        public void Show(int number, string words)
        {
            Number.Words = number.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
            Words.Words = words ?? "";
        }

        private void Repaint() => Bullet.MarkDirtyRepaint();

        private void PaintBullet(MeshGenerationContext context)
        {
            var box = Bullet.contentRect;
            if (box.width <= 0f || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(_ink, out var ink)) return;
            var paint = context.painter2D;
            paint.fillColor = ink;
            paint.BeginPath();
            paint.Arc(box.center, Mathf.Min(box.width, box.height) * 0.5f, 0f, 360f);
            paint.Fill();
        }
    }
}
