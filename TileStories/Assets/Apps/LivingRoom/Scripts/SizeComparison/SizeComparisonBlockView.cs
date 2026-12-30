using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.LivingRoom
{
    // The size_comparison block (_3.1 step 11): the point and a familiar object drawn to one scale on a shared ground line, a NAME under
    // each shape (the point's Point Label, else its card title; the object's name from the app's own card texts, step 11-fix -- so the two shapes are never told
    // apart by colour alone) and the caption (authored words, in the card's language) under them. The object's real size comes from the
    // app's IFamiliarObjects, asked through BlockBindContext.Service<T>() -- when the app registered none (or does not know the object)
    // the point is drawn alone. The pixel sizes are worked out by SizeComparisonRule once the stage has a size. Every look is a kit part's
    // default (each shape a TsPanel, each word a TsText); this view only lays them out, by the kit's tokens.
    public sealed class SizeComparisonBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public VisualElement Stage { get; }
        public VisualElement PoiSlot { get; }
        public VisualElement ObjectSlot { get; }
        public VisualElement PoiShape { get; }
        public VisualElement ObjectShape { get; }
        public VisualElement Names { get; }
        public TsText PoiName { get; }
        public TsText ObjectName { get; }
        public TsText Caption { get; }

        // Whether the app's service knew the chosen object (else only the point is drawn)
        public bool ObjectKnown { get; private set; }

        private Vector2 _poiCm;
        private Vector2 _objectCm;
        private string _variantClass;

        public SizeComparisonBlockView()
        {
            Root = new VisualElement { name = "card-size" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-size");
            Stage = new VisualElement { pickingMode = PickingMode.Ignore };
            Stage.AddToClassList("card-size__stage");
            PoiSlot = Slot("card-size__slot--poi");
            ObjectSlot = Slot("card-size__slot--object");
            PoiShape = Shape();
            ObjectShape = Shape();
            PoiSlot.Add(PoiShape);
            ObjectSlot.Add(ObjectShape);
            Stage.Add(PoiSlot);
            Stage.Add(ObjectSlot);
            // - the names sit in their own row under the ground line, one per slot and as wide as it, so each is centred under its shape
            Names = new VisualElement { pickingMode = PickingMode.Ignore };
            Names.AddToClassList("card-size__names");
            PoiName = Name();
            ObjectName = Name();
            Names.Add(PoiName);
            Names.Add(ObjectName);
            Caption = new TsText();
            Caption.AddToClassList("card-size__caption");
            Root.Add(Stage);
            Root.Add(Names);
            Root.Add(Caption);
            // - the stage only has a width once the card lays it out (and a new one when the phone turns): size the shapes then
            Stage.RegisterCallback<GeometryChangedEvent>(_ => Layout());
            // - a view bound before the stack attaches it measures its names only once it is on a panel
            Stage.RegisterCallback<AttachToPanelEvent>(_ => Layout());
        }

        // a slot is the column one shape stands in: as wide as the shape or its name, the shape centred in it, feet on the ground line
        private static VisualElement Slot(string variantClass)
        {
            var slot = new VisualElement { pickingMode = PickingMode.Ignore };
            slot.AddToClassList("card-size__slot");
            slot.AddToClassList(variantClass);
            return slot;
        }

        private static VisualElement Shape()
        {
            var shape = new TsPanel { pickingMode = PickingMode.Ignore };
            shape.AddToClassList("card-size__shape");
            return shape;
        }

        // one name per slot, the slot's width, centred under its own shape
        private static TsText Name()
        {
            var name = new TsText("", "caption") { pickingMode = PickingMode.Ignore };
            name.AddToClassList("card-size__name");
            return name;
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-size--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            var definition = SizeComparisonBlock.Definition;
            _poiCm = new Vector2(read.Number(definition.Field(SizeComparisonBlock.WidthField)), read.Number(definition.Field(SizeComparisonBlock.HeightField)));
            var familiar = default(FamiliarObject);
            var service = context.Service<IFamiliarObjects>();
            ObjectKnown = service != null && service.TryGet(read.Value(SizeComparisonBlock.ObjectField), out familiar);
            _objectCm = ObjectKnown ? new Vector2(familiar.WidthCm, familiar.HeightCm) : Vector2.zero;
            // - the slot, the shape in it and the name under it all go together (a hidden parent does not change a child's own display)
            var objectDisplay = ObjectKnown ? DisplayStyle.Flex : DisplayStyle.None;
            ObjectSlot.style.display = objectDisplay;
            ObjectShape.style.display = objectDisplay;
            ObjectName.style.display = objectDisplay;
            // - a round object (a coin) keeps its mark; the kit has no round shape yet, so it is drawn as the panel is
            ObjectShape.EnableInClassList("card-size__shape--round", ObjectKnown && familiar.Round);
            // - the block's own words for the drawing (what the box IS), else the card's title
            string poiLabel = read.Text(SizeComparisonBlock.PoiLabelField);
            PoiName.text = poiLabel.Length > 0 ? poiLabel : BlockStackBuilder.CardTitleOf(context.Poi, context.At);
            ObjectName.text = ObjectKnown ? context.Strings?.Get(familiar.NameKey) ?? "" : "";
            Caption.text = read.Text(SizeComparisonBlock.CaptionField);
            Layout();
        }

        public void Unbind()
        {
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
            ObjectKnown = false;
        }

        // Size the two shapes, their slots and their names for the stage as it is now (nothing to do before it has a size, nor off a panel,
        // where a text measure has no DPI to read: the geometry and attach events come back here)
        private void Layout()
        {
            if (Stage.panel == null) return;
            float gap = ObjectKnown ? ObjectSlot.resolvedStyle.marginLeft : 0f;
            if (!SizeComparisonRule.TryFit(Stage.contentRect.width, Stage.contentRect.height, gap, _poiCm, ObjectKnown ? _objectCm : (Vector2?)null,
                    NaturalWidth(PoiName), ObjectKnown ? NaturalWidth(ObjectName) : 0f, out var shapes)) return;
            PoiShape.style.width = shapes.Poi.x;
            PoiShape.style.height = shapes.Poi.y;
            ObjectShape.style.width = shapes.Object.x;
            ObjectShape.style.height = shapes.Object.y;
            PoiSlot.style.width = shapes.PoiSlotWidth;
            ObjectSlot.style.width = shapes.ObjectSlotWidth;
            PoiName.style.width = shapes.PoiSlotWidth;
            ObjectName.style.width = shapes.ObjectSlotWidth;
            // - the second name keeps the same gap the second slot has, so each name stays under its own shape
            ObjectName.style.marginLeft = gap;
        }

        // The width one line of this label's text takes at its resolved font (a label with no words asks for nothing)
        private static float NaturalWidth(Label label) =>
            string.IsNullOrEmpty(label.text) ? 0f
            : Mathf.Ceil(label.MeasureTextSize(label.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x);
    }
}
