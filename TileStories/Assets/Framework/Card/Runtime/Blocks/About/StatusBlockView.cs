// The status block: the condition drawn the way its marker draws it.
// ring: a TsRingMark (the marker's line, the wall's colour, else a --ts-status tone) beside the heading and the condition's name;
// scale: every known Outline Types row as a small ring over its name in a TsGrid, with TsProgress segments up to this POI's row.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class StatusBlockView : IBlockView
    {
        public sealed class Step
        {
            public VisualElement Box;
            public TsRingMark Ring;
            public Label Name;
            public string Key;
            public bool Current;
        }

        public VisualElement Root { get; }
        public TsRingMark Ring { get; }
        public Label UnknownMark { get; }
        public Label Heading { get; }
        public Label Level { get; }
        public VisualElement ScaleRow { get; }
        public TsProgress ScaleBar { get; }
        public IReadOnlyList<Step> Steps => _steps;
        public CardStatusRule.Status Status { get; private set; }

        private readonly List<Step> _steps = new();
        private readonly TsGrid _scaleGrid = new(1);
        private string _variantClass;

        public StatusBlockView()
        {
            Root = new VisualElement { name = "card-status" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-status");
            Ring = new TsRingMark(RingMarkRule.Solid) { name = "card-status-ring" };
            UnknownMark = new TsText("", "heading");
            Ring.Add(UnknownMark);
            var main = new TsBeside(Ring, true);
            Heading = new TsText("", "caption") { Quiet = true };
            Level = new TsText("", "heading");
            main.Add(Heading);
            main.Add(Level);
            Root.Add(main);
            ScaleBar = new TsProgress(0, 1);
            ScaleRow = new VisualElement { name = "card-status-scale" };
            ScaleRow.Add(_scaleGrid);
            ScaleRow.Add(ScaleBar);
            Root.Add(ScaleRow);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-status--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var status = CardStatusRule.Resolve(context.Poi, context.MarkerLook, context.Taxonomy);
            Status = status;
            var read = new BlockFieldReader(instance, context.At);

            Heading.text = context.Strings?.Get(CardStrings.Keys.StatusHeading) ?? "";
            string label = read.Text(BuiltInBlocks.StatusLabelField);
            Level.text = label.Length > 0 ? label : NameOf(status, context.Strings);
            UnknownMark.text = status.Unknown ? context.Strings?.Get(CardStrings.Keys.StatusUnknownMark) ?? "" : "";
            UnknownMark.style.display = status.Unknown ? DisplayStyle.Flex : DisplayStyle.None;
            Paint(Ring, status);

            bool scale = context.Variant == BuiltInBlocks.StatusScale;
            Ring.style.display = scale ? DisplayStyle.None : DisplayStyle.Flex;
            ScaleRow.style.display = scale ? DisplayStyle.Flex : DisplayStyle.None;
            if (!scale) return;
            var rows = CardStatusRule.Scale(context.Poi, context.MarkerLook, context.Taxonomy);
            _scaleGrid.Columns = rows.Count;
            int at = 0;
            foreach (var (key, stepStatus) in rows)
            {
                var step = new Step { Box = new VisualElement(), Ring = new TsRingMark(RingMarkRule.Solid, "s"), Name = new TsText(stepStatus.LevelName, "caption") { Align = "center" }, Key = key };
                step.Box.AddToClassList("card-status__step");
                step.Box.Add(step.Ring);
                step.Box.Add(step.Name);
                Paint(step.Ring, stepStatus);
                step.Current = !status.Unknown && key == context.Poi.status_level_key;
                if (step.Current) at = _steps.Count + 1;
                ((TsText)step.Name).Weight = step.Current ? "bold" : "role";
                _scaleGrid.Put(step.Box);
                _steps.Add(step);
            }
            ScaleBar.Steps(at, rows.Count);
        }

        public void Unbind()
        {
            foreach (var step in _steps) step.Box.RemoveFromHierarchy();
            _steps.Clear();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        internal static void Paint(TsRingMark ring, CardStatusRule.Status status)
        {
            ring.Line = status.LineStyle;
            ring.Tone = status.FromWall ? "" : status.TokenStep.ToString();
            ring.Colour = status.FromWall ? status.Color : null;
        }

        internal static string NameOf(CardStatusRule.Status status, CardStrings strings)
        {
            if (status.LevelName.Length > 0) return status.LevelName;
            if (strings == null) return "";
            return status.Unknown
                ? strings.Get(CardStrings.Keys.StatusUnknown)
                : string.Format(strings.Get(CardStrings.Keys.StatusPercent), UnityEngine.Mathf.RoundToInt(status.Pct));
        }
    }
}
