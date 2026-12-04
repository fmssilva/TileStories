using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.DevTools
{
    // The parts the dev panel's measuring sections are built of.
    // The parts the dev panel's measuring sections are built of (tracking, frame time, contrast): words, rows, 44 pt buttons, the
    // picked mark, an overlay line over the camera. Developer English; the dev panel's own look (no theme tokens: never shipped).
    public static class DevPanelParts
    {
        public static readonly Color Dim = new Color(1f, 1f, 1f, 0.6f);
        public static readonly Color Good = new Color(0.62f, 0.86f, 0.70f, 1f);

        public static Label Text(string text, int size, Color colour, string name = null)
        {
            var label = new Label(text) { name = name };
            label.style.fontSize = size;
            label.style.color = colour;
            label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }

        public static VisualElement Row(float marginTop, bool wrap = false)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginTop = marginTop;
            if (wrap) row.style.flexWrap = Wrap.Wrap;
            return row;
        }

        // A 44 pt button that shares its row with its siblings
        public static Button Action(string text, string id, System.Action onClick)
        {
            var button = new Button(onClick) { text = text, name = id };
            button.style.flexGrow = 1;
            button.style.flexBasis = 0;
            button.style.height = 44;
            return button;
        }

        // A row of buttons that wraps on a narrow screen (each at least minWidth)
        public static VisualElement Buttons(float marginTop, float minWidth, params Button[] buttons)
        {
            var row = Row(marginTop, wrap: true);
            foreach (var b in buttons)
            {
                b.style.minWidth = minWidth;
                b.style.flexBasis = new Length(30, LengthUnit.Percent);
                b.style.marginTop = 4;
                row.Add(b);
            }
            return row;
        }

        // The picked option: a thicker bright edge and a bold label (never colour alone)
        public static void Mark(Button button, bool picked)
        {
            float w = picked ? 3f : 0f;
            button.style.borderTopWidth = w; button.style.borderBottomWidth = w; button.style.borderLeftWidth = w; button.style.borderRightWidth = w;
            var c = picked ? Good : Color.clear;
            button.style.borderTopColor = c; button.style.borderBottomColor = c; button.style.borderLeftColor = c; button.style.borderRightColor = c;
            button.style.unityFontStyleAndWeight = picked ? FontStyle.Bold : FontStyle.Normal;
        }

        // A box over the camera view (a dark rounded plate, words in it), absolutely placed by the caller
        public static VisualElement Plate(string name)
        {
            var plate = new VisualElement { name = name };
            plate.style.position = Position.Absolute;
            plate.style.backgroundColor = new Color(0f, 0f, 0f, 0.86f);   // dense: the wall's words never read through
            plate.style.paddingLeft = 10; plate.style.paddingRight = 10; plate.style.paddingTop = 6; plate.style.paddingBottom = 6;
            plate.style.borderTopLeftRadius = 10; plate.style.borderTopRightRadius = 10;
            plate.style.borderBottomLeftRadius = 10; plate.style.borderBottomRightRadius = 10;
            return plate;
        }

        // The safe area's top inset in the root's units (below the notch)
        public static float TopInset(VisualElement root)
        {
            if (root == null || Screen.height <= 0 || root.layout.height <= 0f) return 0f;
            return (Screen.height - Screen.safeArea.yMax) * root.layout.height / Screen.height;
        }
    }
}
