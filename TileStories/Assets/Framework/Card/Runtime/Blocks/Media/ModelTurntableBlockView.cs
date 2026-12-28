// The model_3d block: a model on a stage that a finger turns.
// PreviewBlockView holds the stage, teaser and takeover; a drag turns it (TurntableRule), a pinch zooms; Auto Spin turns it after an idle pause,
// only while motion plays the 3D auto-spin kind (Reduced and Calm stand still); a render only after a gesture or a tick that moved it.
using UnityEngine;
using TileStories.Services;
using TileStories.Media;

namespace TileStories.Card
{
    public sealed class ModelTurntableBlockView : PreviewBlockView
    {
        public TurntableState State { get; private set; } = TurntableState.Start;
        public bool ShowsModel => ShowsSubject;
        public ModelTurntableBlockView FullScreenView => (ModelTurntableBlockView)FullScreen;

        private const float DegreesPerPixel = 0.3f;

        private bool _autoSpin;
        public ModelFitMode Fit { get; private set; }

        public ModelTurntableBlockView(string modifierClass = null) : base("card-model3d", modifierClass) { }

        protected override BlockKindDefinition Kind => BuiltInBlocks.Model3D;
        protected override MediaKind SubjectKind => MediaKind.Model;
        protected override string SubjectField => BuiltInBlocks.Model3DModelField;
        protected override string FallbackField => BuiltInBlocks.Model3DFallbackField;
        protected override string TitleField => BuiltInBlocks.Model3DTitleField;
        protected override bool WantsTicks => _autoSpin && UiMotion.Plays(Root, MotionRule.AutoSpin);

        protected override void ResetState(BlockFieldReader read)
        {
            _autoSpin = read.Flag(BuiltInBlocks.Model3DAutoSpinField);
            State = TurntableState.Start;
            Fit = ModelFitRule.ModeOf(BlockLibraryRule.Choice(Context?.Settings, BuiltInBlocks.Model3D,
                BuiltInBlocks.Model3D.Field(BuiltInBlocks.Model3DFitField), read));
        }

        protected override void OnSlotRequested(ICardPreviewSlot slot) => slot?.SetFit(Fit);

        protected override string HintText(CardStrings strings) => strings?.Get(CardStrings.Keys.Model3DHint);
        protected override string LoadingText(CardStrings strings) => strings?.Get(CardStrings.Keys.Model3DLoading);
        protected override PreviewBlockView NewFullScreenView() => new ModelTurntableBlockView("card-preview--full");
        protected override void RenderSlot(ICardPreviewSlot slot) => slot.RenderNow(State, default);
        protected override void OnDrag(Vector2 delta) => State = TurntableRule.Drag(State, delta, DegreesPerPixel);
        protected override void OnPinch(float factor) => State = TurntableRule.Pinch(State, factor);

        protected override bool OnTick(float deltaSeconds)
        {
            if (IsTouched) return false;
            float before = State.Yaw;
            State = TurntableRule.Idle(State, deltaSeconds);
            return !Mathf.Approximately(before, State.Yaw);
        }
    }
}
